package com.jd.mallcoo.service.service.inference.invoker;

import cn.hutool.core.collection.CollUtil;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.model.VersionStatusEnum;
import com.jd.mallcoo.common.exception.BizException;
import com.jd.mallcoo.common.utils.AsyncUtil;
import com.jd.mallcoo.common.utils.BaseEntityUtil;
import com.jd.mallcoo.pojo.mongo.model.FieldDTO;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import com.jd.mallcoo.service.contract.InferenceRequest;
import com.jd.mallcoo.service.service.inference.ratelimiter.ModelVersionRateLimiter;
import com.jd.mallcoo.service.service.inference.router.PlanRouting;
import com.jd.mallcoo.service.service.inference.router.RoutingDomain;
import com.jd.mallcoo.service.service.inference.router.RoutingField;
import com.jd.mallcoo.service.service.inference.router.VersionSnapshot;
import jakarta.annotation.PostConstruct;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.concurrent.CompletableFuture;
import java.util.concurrent.Executor;

/**
 * 按 model_version_id 分组并发调用模型（fail-soft：单版本失败仅标记该版本，不中断其他版本）。
 * 调用分发按 version.apiClientType 选择 ModelInvoker 实现。
 *
 * <p>性能优化：在线判定与调用配置全部取自 RoutingField 快照（随 plan_routing 缓存冗余），
 * 热路径不再回查 model_engine_version（原 getOnlineByIds 每请求一次 Mongo）。
 * 上下线/配置变更由 mp 侧 evictPlansByVersionId 失效缓存保证一致。</p>
 *
 * @author mallcoo
 */
@Component
public class ModelInvokerService {

    private static final Logger logger = LoggerFactory.getLogger(ModelInvokerService.class);

    @Autowired
    @Qualifier("modelInvokeExecutor")
    private Executor modelInvokeExecutor;
    @Autowired
    private ModelVersionRateLimiter modelVersionRateLimiter;
    @Autowired
    private List<ModelInvoker> invokers;

    /** 调用器索引：apiClientType.code → ModelInvoker，@PostConstruct 构建后只读 */
    private Map<Integer, ModelInvoker> invokerIndex;

    @PostConstruct
    private void initInvokerIndex() {
        Map<Integer, ModelInvoker> index = new HashMap<>();
        if (invokers != null) {
            for (ModelInvoker invoker : invokers) {
                index.put(invoker.apiClientType().getCode(), invoker);
            }
        }
        this.invokerIndex = index;
    }

    /**
     * 按 model_version_id 分组并发调用模型（fail-soft）。
     * 返回 modelVersionId → VersionInvokeResult（成功携带 content，失败携带 errorCode）。
     */
    public Map<Long, VersionInvokeResult> invoke(PlanRouting planRouting, Long capabilityId,
                                                  String capabilityCode, InferenceRequest request) {
        // 1. 收集本能力域全部字段并按 model_version_id 分组
        List<RoutingField> fields = new ArrayList<>();
        for (RoutingDomain domain : planRouting.getDomains()) {
            fields.addAll(domain.getFields());
        }
        if (CollUtil.isEmpty(fields)) {
            throw new BizException(CodeEnum.MODEL_PLAN_ROUTING_EMPTY);
        }
        Map<Long, List<RoutingField>> groupByVersion = BaseEntityUtil.groupingBy(fields, f -> f.getSnapshot().getModelVersionId());

        // 2. 并发提交：在线判定与调用配置取自 VersionSnapshot 快照（不回查 Mongo）。
        // 离线/调用器缺失版本直接置失败，在线版本在异步线程内 acquire → invoke。
        Map<Long, VersionInvokeResult> results = new LinkedHashMap<>();
        List<Long> onlineVersionIds = new ArrayList<>();
        List<CompletableFuture<VersionInvokeResult>> futures = new ArrayList<>();
        for (Map.Entry<Long, List<RoutingField>> entry : groupByVersion.entrySet()) {
            Long modelVersionId = entry.getKey();
            List<RoutingField> groupFields = entry.getValue();
            RoutingField head = groupFields.get(0);
            VersionSnapshot snapshot = head.getSnapshot();
            // 版本停用判定（快照 status，按版本级 fail-soft）
            if (!VersionStatusEnum.ONLINE.getCode().equals(snapshot.getStatus())) {
                logger.warn("模型版本未上线 modelVersionId={}, capabilityId={}, status={}", modelVersionId, capabilityId, snapshot.getStatus());
                results.put(modelVersionId, VersionInvokeResult.fail(CodeEnum.MODEL_VERSION_NOT_ONLINE.getCode()));
                continue;
            }
            ModelInvoker invoker;
            try {
                invoker = selectInvoker(snapshot.getApiClientType());
            } catch (BizException e) {
                logger.warn("调用器未找到 modelVersionId={}, apiClientType={}", modelVersionId, snapshot.getApiClientType());
                results.put(modelVersionId, VersionInvokeResult.fail(e.getCode()));
                continue;
            }
            // 从快照重建调用所需 version（避免热路径回查 model_engine_version）
            ModelEngineVersion version = buildVersionFromSnapshot(snapshot, groupFields);
            Integer rateLimit = snapshot.getInvokeConfig() != null ? snapshot.getInvokeConfig().getRateLimit() : null;
            onlineVersionIds.add(modelVersionId);
            // 限流在异步线程内执行，避免主线程串行阻塞（acquire 最长 3s×N 版本）
            futures.add(AsyncUtil.supply(() -> invokeWithRateLimit(modelVersionId, rateLimit, invoker, version, request, capabilityCode), modelInvokeExecutor));
        }
        // 3. 等全部完成
        AsyncUtil.allOfJoin(futures.toArray(new CompletableFuture[0]));
        // 4. 收集在线版本结果（保持分组顺序）
        for (int i = 0; i < onlineVersionIds.size(); i++) {
            results.put(onlineVersionIds.get(i), futures.get(i).join());
        }
        return results;
    }

    /**
     * 从 VersionSnapshot 重建调用所需的 ModelEngineVersion（字段级 fieldCodes 按分组重建）。
     * 版本级配置集中在 snapshot 内一次性回填，消除散落的三段字段搬运。
     */
    private ModelEngineVersion buildVersionFromSnapshot(VersionSnapshot snapshot, List<RoutingField> groupFields) {
        ModelEngineVersion version = new ModelEngineVersion();
        version.setId(snapshot.getModelVersionId());
        version.setVersion(snapshot.getModelVersion());
        version.setModelName(snapshot.getModelName());
        version.setApiUrl(snapshot.getApiUrl());
        version.setApiKey(snapshot.getApiKey());
        version.setInvokeConfig(snapshot.getInvokeConfig());
        version.setStatus(snapshot.getStatus());
        version.setApiClientType(snapshot.getApiClientType());
        version.setModelKey(snapshot.getModelKey());
        version.setUserMessage(snapshot.getUserMessage());
        version.setSystemMessage(snapshot.getSystemMessage());
        version.setValueExtractType(snapshot.getValueExtractType());
        List<FieldDTO> fieldCodes = BaseEntityUtil.toList(groupFields, f -> {
            FieldDTO dto = new FieldDTO();
            dto.setCode(f.getFieldCode());
            dto.setMappingField(f.getMappingField());
            dto.setOutField(f.getOutField());
            return dto;
        });
        version.setFieldCodes(fieldCodes);
        return version;
    }

    /**
     * 异步任务体：先限流获取（失败标记 MODEL_RATE_LIMITED），成功再调用模型。
     */
    private VersionInvokeResult invokeWithRateLimit(Long modelVersionId, Integer rateLimit,
                                                     ModelInvoker invoker, ModelEngineVersion version,
                                                     InferenceRequest request, String capabilityCode) {
        if (!modelVersionRateLimiter.acquire(modelVersionId, rateLimit)) {
            logger.warn("限流排队超时 modelVersionId={}, rateLimit={}", modelVersionId, rateLimit);
            return VersionInvokeResult.fail(CodeEnum.MODEL_RATE_LIMITED.getCode());
        }
        return invoker.invoke(version, request, capabilityCode);
    }

    /**
     * 按 apiClientType 选择调用器，找不到抛 BizException。
     */
    ModelInvoker selectInvoker(Integer apiClientType) {
        if (apiClientType == null) {
            throw new BizException(CodeEnum.MODEL_INVOKER_NOT_FOUND);
        }
        if (invokerIndex == null) {
            throw new BizException(CodeEnum.MODEL_INVOKER_NOT_FOUND);
        }
        ModelInvoker invoker = invokerIndex.get(apiClientType);
        if (invoker == null) {
            throw new BizException(CodeEnum.MODEL_INVOKER_NOT_FOUND);
        }
        return invoker;
    }
}
