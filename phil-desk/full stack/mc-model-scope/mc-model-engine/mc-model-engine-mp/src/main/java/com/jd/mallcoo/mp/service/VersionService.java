package com.jd.mallcoo.mp.service;

import cn.hutool.core.collection.CollUtil;
import cn.hutool.core.util.IdUtil;
import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.model.*;
import com.jd.mallcoo.common.exception.BizException;
import com.jd.mallcoo.common.utils.ImageUtil;
import com.jd.mallcoo.mp.client.InferenceApi;
import com.jd.mallcoo.mp.contract.InferenceRequest;
import com.jd.mallcoo.mp.contract.VersionPageListRequest;
import com.jd.mallcoo.mp.contract.VersionSaveRequest;
import com.jd.mallcoo.mp.contract.VersionTestRequest;
import com.jd.mallcoo.mp.contract.dto.FieldResult;
import com.jd.mallcoo.mp.contract.dto.InferenceResponse;
import com.jd.mallcoo.mp.contract.vo.VersionTestField;
import com.jd.mallcoo.mp.contract.vo.VersionTestVo;
import com.jd.mallcoo.mp.contract.vo.VersionVo;
import com.jd.mallcoo.mp.objmapping.VersionMapping;
import com.jd.mallcoo.mp.repository.CapabilityRepository;
import com.jd.mallcoo.mp.repository.RouteRepository;
import com.jd.mallcoo.mp.repository.VersionRepository;
import com.jd.mallcoo.mp.utils.AuthRepUtil;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineCapability;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineRoute;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

import java.util.*;



/**
 * 模型版本服务
 *
 * @author mallcoo
 */
@Service
public class VersionService {
    private static final Logger logger = LoggerFactory.getLogger(VersionService.class);

    @Autowired
    private VersionRepository versionRepository;
    @Autowired
    private ChangeLogService changeLogService;
    @Autowired
    private CacheInvalidationService cacheInvalidationService;
    @Autowired
    private InferenceApi inferenceApi;
    @Autowired
    private CapabilityRepository capabilityRepository;
    @Autowired
    private RouteRepository routeRepository;

    @Value("${modelengine.service.url}")
    private String modelEngineServiceUrl;

    /**
     * 分页查询版本列表
     */
    public Pager<VersionVo> getPageList(VersionPageListRequest request) {
        Pager<VersionVo> voPager = new Pager<>(request.getPageIndex(), request.getPageSize());
        Pager<ModelEngineVersion> pager = versionRepository.getPageList(
                request.getStatus(), request.getModelName(), request.getCapabilityId(),
                request.getPageIndex(), request.getPageSize());
        if (pager.getTotalCount() > 0) {
            List<VersionVo> voList = VersionMapping.INSTANCE.toVoList(pager.getData());
            voPager.setData(voList);
            voPager.setTotalCount(pager.getTotalCount());
        }
        return voPager;
    }

    /**
     * 保存版本（新增或更新），新增时状态设为草稿
     */
    public void save(VersionSaveRequest request) {
        // 1. 新增
        if (request.getId() == null || request.getId() == 0L) {
            ModelEngineVersion entity = AuthRepUtil.initializeCreate(() -> {
                ModelEngineVersion e = VersionMapping.INSTANCE.toEntity(request);
                e.setStatus(VersionStatusEnum.DRAFT.getCode());
                return e;
            });
            versionRepository.insert(entity);
            changeLogService.record(EntityTypeEnum.VERSION.getCode(), entity.getId(),
                    ChangeTypeEnum.CREATE.getCode(), null, entity, null);
            return;
        }
        // 2. 更新
        ModelEngineVersion before = versionRepository.getById(request.getId());
        if (before == null) {
            throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST);
        }
        versionRepository.updateVersion(request);
        ModelEngineVersion after = versionRepository.getById(request.getId());
        // rate_limit 变更记 log（从 invokeConfig 取值）
        List<String> changedFields = new ArrayList<>();
        Integer beforeRate = before.getInvokeConfig() != null ? before.getInvokeConfig().getRateLimit() : null;
        Integer afterRate = request.getInvokeConfig() != null ? request.getInvokeConfig().getRateLimit() : null;
        if (!Objects.equals(beforeRate, afterRate)) {
            changedFields.add("rate_limit");
        }
        changeLogService.record(EntityTypeEnum.VERSION.getCode(), request.getId(),
                ChangeTypeEnum.UPDATE.getCode(), before, after, changedFields);
        cacheInvalidationService.evictPlansByVersionId(request.getId());
        // rate_limit 变更联动：删 Redis 限流状态 key（service 侧下次 acquire 重建）
        if (!Objects.equals(beforeRate, afterRate)) {
            cacheInvalidationService.evictRateLimitState(request.getId());
        }
    }

    /**
     * 上线：status 须为草稿或停用
     */
    public void online(Long id) {
        ModelEngineVersion version = versionRepository.getById(id);
        if (version == null) {
            throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST);
        }
        if (version.getStatus() != VersionStatusEnum.DRAFT.getCode()
                && version.getStatus() != VersionStatusEnum.OFFLINE.getCode()) {
            throw new BizException(CodeEnum.MODEL_STATUS_TRANSITION_INVALID);
        }
        versionRepository.updateStatus(id, VersionStatusEnum.ONLINE.getCode());
        ModelEngineVersion after = versionRepository.getById(id);
        changeLogService.record(EntityTypeEnum.VERSION.getCode(), id,
                ChangeTypeEnum.ONLINE.getCode(), version, after, List.of("status"));
        cacheInvalidationService.evictPlansByVersionId(id);
    }

    /**
     * 停用：status 须为上线；被上线路由引用时不可停用
     */
    public void offline(Long id) {
        ModelEngineVersion version = versionRepository.getById(id);
        if (version == null) {
            throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST);
        }
        if (version.getStatus() != VersionStatusEnum.ONLINE.getCode()) {
            throw new BizException(CodeEnum.MODEL_STATUS_TRANSITION_INVALID);
        }
        // 版本被上线路由引用时不可停用
        List<ModelEngineRoute> refRoutes = routeRepository.getRoutesReferencingVersion(id);
        boolean hasOnlineRoute = refRoutes.stream()
                .anyMatch(r -> r.getStatus() == RouteStatusEnum.ONLINE.getCode());
        if (hasOnlineRoute) {
            throw new BizException(CodeEnum.MODEL_VERSION_IN_USE);
        }
        versionRepository.updateStatus(id, VersionStatusEnum.OFFLINE.getCode());
        ModelEngineVersion after = versionRepository.getById(id);
        changeLogService.record(EntityTypeEnum.VERSION.getCode(), id,
                ChangeTypeEnum.OFFLINE.getCode(), version, after, List.of("status"));
        cacheInvalidationService.evictPlansByVersionId(id);
    }

    /**
     * 删除：status 不可为上线；被任意路由引用时不可删除
     */
    public void delete(Long id) {
        ModelEngineVersion version = versionRepository.getById(id);
        if (version == null) {
            throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST);
        }
        if (version.getStatus() == VersionStatusEnum.ONLINE.getCode()) {
            throw new BizException(CodeEnum.MODEL_VERSION_ONLINE_DELETE_FORBIDDEN);
        }
        // 版本被任意路由引用时不可删除
        List<ModelEngineRoute> refRoutes = routeRepository.getRoutesReferencingVersion(id);
        if (CollUtil.isNotEmpty(refRoutes)) {
            throw new BizException(CodeEnum.MODEL_VERSION_IN_USE);
        }
        versionRepository.deleteLogic(id);
        ModelEngineVersion after = new ModelEngineVersion();
        after.setId(id);
        changeLogService.record(EntityTypeEnum.VERSION.getCode(), id,
                ChangeTypeEnum.DELETE.getCode(), version, after, List.of("biz_status"));
        cacheInvalidationService.evictPlansByVersionId(id);
    }

    /**
     * 测试模型版本（校验版本 + 构造请求 + 调用识别 + 转换结果）
     *
     * @param request 测试请求
     * @return 测试结果
     */
    public VersionTestVo test(VersionTestRequest request) {
        // 1. 校验版本
        ModelEngineVersion version = versionRepository.getById(request.getModelVersionId());
        if (version == null) {
            throw new BizException(CodeEnum.MODEL_ENTITY_NOT_EXIST);
        }

        // 2. 构造请求参数
        String orderNo = "mvt_" + request.getModelVersionId() + "_" + IdUtil.getSnowflakeNextIdStr();
        InferenceRequest req = new InferenceRequest();
        req.setSourceType(SourceTypeEnum.MODEL_TEST.getCode());
        req.setMallId(0L);
        req.setModelVersionId(request.getModelVersionId());
        req.setOrderNo(orderNo);
        req.setImageUrl(request.getImageUrl());
        req.setImageByteData(ImageUtil.ConvertToByteByUrl(request.getImageUrl()));
        req.setCompareImageUrl(request.getImageUrl());
        req.setCompareImageByteData(ImageUtil.ConvertToByteByUrl(request.getImageUrl()));
        req.setManualRotateAngle(0);
        req.setRotateAngle(0);

        // 3. 调用识别接口
        BizResult<InferenceResponse> bizResult = getBizResult(req, version);
        logger.info("版本测试完成, versionId={}, orderNo={}", request.getModelVersionId(), orderNo);

        // 4. 转换结果
        VersionTestVo vo = new VersionTestVo();
        vo.setFields(new ArrayList<>());
        if (bizResult != null && bizResult.getData() != null) {
            InferenceResponse response = bizResult.getData();
            vo.setStatus(response.getStatus());
            vo.setMessage("测试成功");
            if (response.getFields() != null) {
                for (Map.Entry<String, FieldResult> entry : response.getFields().entrySet()) {
                    VersionTestField field = new VersionTestField();
                    field.setFieldName(entry.getKey());
                    field.setValue(entry.getValue().getValue());
                    field.setFieldStatus(entry.getValue().getStatus());
                    field.setErrorCode(entry.getValue().getErrorCode());
                    vo.getFields().add(field);
                }
            }
        } else {
            vo.setStatus(RecognitionStatusEnum.FAILED.getCode());
            vo.setMessage("测试失败");
            if (bizResult != null) {
                vo.setMessage("测试失败，原因：" + bizResult.msg);
            }
        }
        vo.setOrderNo(orderNo);
        return vo;
    }

    private BizResult<InferenceResponse> getBizResult(InferenceRequest req, ModelEngineVersion version) {
        List<Long> capabilityIds = version.getCapabilityIds();
        List<ModelEngineCapability> capabilities = capabilityRepository.getByIds(capabilityIds);
        String code = capabilities.get(0).getCode();
        String endpoint = CapabilityEnum.byCode(code).getEndpoint();
        String url = modelEngineServiceUrl + "/inference/" + endpoint;

        return inferenceApi.modelTest(url, req);
    }
}
