package com.jd.mallcoo.service.service.inference.metadata;

import cn.hutool.core.collection.CollUtil;
import cn.hutool.core.convert.Convert;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.exception.BizException;
import com.jd.mallcoo.pojo.mongo.model.CapabilitySnapshot;
import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadata;
import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadataField;
import com.jd.mallcoo.service.contract.FieldResult;
import com.jd.mallcoo.service.contract.InferenceRequest;
import com.jd.mallcoo.service.repository.MRecognitionMetadataFieldRepository;
import com.jd.mallcoo.service.repository.MRecognitionMetadataRepository;
import com.jd.mallcoo.service.utils.StatusAggregatorUtil;
import com.jd.mallcoo.service.service.inference.router.PlanRouting;
import com.jd.mallcoo.service.service.inference.router.RoutingDomain;
import com.jd.mallcoo.service.service.inference.router.RoutingField;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.dao.DuplicateKeyException;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;

/**
 * 识别元数据落库（一订单一主表：find-or-create + 能力域快照/字段追加 + 整笔状态重算）
 *
 * @author mallcoo
 */
@Service
public class MetadataPersistenceService {
    private static final Logger logger = LoggerFactory.getLogger(MetadataPersistenceService.class);

    @Autowired
    private MRecognitionMetadataRepository metadataRepository;
    @Autowired
    private MRecognitionMetadataFieldRepository metadataFieldRepository;

    /**
     * 识别完成后写入主表 + 字段表（一订单一主表，返回主表自增 id）。
     * 首到能力域创建主表，后到能力域追加 snapshot + 替换本能力域字段并重算整笔状态。
     *
     * @param planRouting 路由（提供 planId/planVersion/domains）
     * @param capabilityId 当前能力域
     * @param fields 解析结果（key=out_field，含字段级 status/error_code）
     * @param request 原始请求（orderNo/mallId/imageUrl）
     * @param status 本次能力域聚合状态（RecognitionStatusEnum 码）
     * @param errorCode 本次代表性错误码（SUCCESS 为 null）
     */
    public Long save(PlanRouting planRouting, Long capabilityId,
                     Map<String, FieldResult> fields, InferenceRequest request,
                     Integer status, String errorCode) {
        try {
            // 1. 定位本能力域所在域（主表快照 + 字段表 route_id 来源）
            RoutingDomain domain = findDomain(planRouting, capabilityId);
            if (domain == null) {
                throw new BizException(CodeEnum.MODEL_PLAN_ROUTING_EMPTY);
            }
            // 2. 主表 find-or-create（首到者创建，后到者命中已有）
            CapabilitySnapshot snapshot = buildSnapshot(capabilityId, domain);
            Long metadataId = findOrCreateMain(request, planRouting, snapshot, status, errorCode);
            // 3. 追加 snapshot + 替换本能力域字段 + 重算整笔状态
            appendFieldsAndRecompute(metadataId, domain, snapshot, planRouting, fields, request);
            logger.info("识别元数据落库完成 metadataId={}, orderNo={}, capabilityId={}",
                    metadataId, request.getOrderNo(), capabilityId);
            return metadataId;
        } catch (BizException e) {
            // 业务异常原样上抛，保留精确错误码（如 MODEL_PLAN_ROUTING_EMPTY）
            throw e;
        } catch (Exception e) {
            logger.error("识别元数据落库失败 orderNo={}, capabilityId={}",
                    request.getOrderNo(), capabilityId, e);
            throw new BizException(CodeEnum.MODEL_METADATA_PERSIST_ERROR.getCode(), "识别元数据落库失败");
        }
    }

    /**
     * 主表 find-or-create：按 orderNo + sourceType 查已有，命中返回 id；未命中则 insert，
     * 撞唯一键（并发竞态）退化为重新查已有走追加路径。
     */
    private Long findOrCreateMain(InferenceRequest request, PlanRouting planRouting,
                                  CapabilitySnapshot snapshot, Integer status, String errorCode) {
        MRecognitionMetadata existing = metadataRepository.getByOrderNoAndSourceType(
                request.getOrderNo(), request.getSourceType());
        if (existing != null) {
            return existing.getId();
        }
        MRecognitionMetadata metadata = new MRecognitionMetadata();
        metadata.setOrderNo(request.getOrderNo());
        metadata.setMallId(request.getMallId());
        metadata.setSourceType(request.getSourceType());
        metadata.setImageUrl(request.getImageUrl());
        metadata.setPlanId(planRouting.getPlanId());
        metadata.setPlanVersion(planRouting.getPlanVersion());
        metadata.setCapabilitySnapshots(List.of(snapshot));
        metadata.setStatus(status);
        metadata.setErrorCode(errorCode);
        metadata.setCreateTime(LocalDateTime.now());
        metadata.setUpdateTime(LocalDateTime.now());
        try {
            metadataRepository.insert(metadata);
            return metadata.getId();
        } catch (DuplicateKeyException e) {
            // 并发下输竞态：他方已 insert 同 orderNo + sourceType，退化为查已有走追加
            MRecognitionMetadata raced = metadataRepository.getByOrderNoAndSourceType(
                    request.getOrderNo(), request.getSourceType());
            if (raced == null) {
                throw new BizException(CodeEnum.MODEL_METADATA_PERSIST_ERROR.getCode(), "识别主表创建冲突且重查为空");
            }
            return raced.getId();
        }
    }

    /**
     * 追加能力域快照 + 替换本能力域字段（先删后插）+ 读全量字段重算整笔状态。
     */
    private void appendFieldsAndRecompute(Long metadataId, RoutingDomain domain, CapabilitySnapshot snapshot,
                                          PlanRouting planRouting, Map<String, FieldResult> fields, InferenceRequest request) {
        // 1. 追加 snapshot（$addToSet 幂等，首到者已含亦无害）
        metadataRepository.appendSnapshot(metadataId, snapshot);
        // 2. 清本能力域旧字段（重试安全：只删本 route_id 下记录，不碰其他能力域）
        metadataFieldRepository.deleteByMetadataIdAndRouteId(metadataId, domain.getRouteId());
        // 3. 插入本能力域字段
        List<MRecognitionMetadataField> fieldRecords = buildFieldRecords(planRouting, domain, fields, request, metadataId);
        if (CollUtil.isNotEmpty(fieldRecords)) {
            metadataFieldRepository.insertBatch(fieldRecords);
        }
        // 4. 读全量字段重算整笔状态（最终一致：字段只增、每能力域单次写入，最后写入者看到最全字段集）
        recomputeAndApplyStatus(metadataId);
    }

    /**
     * 读全量字段重算 status/errorCode 并落回主表。
     */
    private void recomputeAndApplyStatus(Long metadataId) {
        List<MRecognitionMetadataField> allFields = metadataFieldRepository.getByMetadataId(metadataId);
        StatusAggregatorUtil.Result result = StatusAggregatorUtil.aggregate(
                allFields.stream().map(MRecognitionMetadataField::getStatus).toList(),
                allFields.stream().map(MRecognitionMetadataField::getErrorCode).toList());
        metadataRepository.updateStatusAndErrorCode(metadataId, result.getStatus(), result.getErrorCode());
    }

    /**
     * 按 capabilityId 定位路由域
     */
    private RoutingDomain findDomain(PlanRouting planRouting, Long capabilityId) {
        if (planRouting == null || CollUtil.isEmpty(planRouting.getDomains())) {
            return null;
        }
        for (RoutingDomain domain : planRouting.getDomains()) {
            if (domain.getCapabilityId() != null && domain.getCapabilityId().equals(capabilityId)) {
                return domain;
            }
        }
        return null;
    }

    /**
     * 组装单能力域快照
     */
    private CapabilitySnapshot buildSnapshot(Long capabilityId, RoutingDomain domain) {
        CapabilitySnapshot snapshot = new CapabilitySnapshot();
        snapshot.setCapabilityId(capabilityId);
        snapshot.setRouteId(domain.getRouteId());
        snapshot.setRouteVersion(domain.getRouteVersion());
        return snapshot;
    }

    /**
     * 组装字段表记录（value 用 Convert.toStr 转 String，null 原样）
     */
    private List<MRecognitionMetadataField> buildFieldRecords(
            PlanRouting planRouting, RoutingDomain domain, Map<String, FieldResult> fields,
            InferenceRequest request, Long metadataId) {
        List<MRecognitionMetadataField> records = new ArrayList<>();
        if (CollUtil.isEmpty(domain.getFields())) {
            return records;
        }
        for (RoutingField rf : domain.getFields()) {
            MRecognitionMetadataField record = new MRecognitionMetadataField();
            record.setMetadataId(metadataId);
            record.setOrderNo(request.getOrderNo());
            record.setPlanId(planRouting.getPlanId());
            record.setRouteId(domain.getRouteId());          // 只存 id
            record.setModelVersionId(rf.getSnapshot().getModelVersionId());
            record.setFieldCode(rf.getFieldCode());
            FieldResult fieldResult = fields == null ? null : fields.get(rf.getOutField());
            record.setValue(fieldResult == null ? null : Convert.toStr(fieldResult.getValue()));
            record.setCleanValue(fieldResult == null ? null : Convert.toStr(fieldResult.getCleanValue()));
            record.setStatus(fieldResult == null ? null : fieldResult.getStatus());
            record.setErrorCode(fieldResult == null ? null : fieldResult.getErrorCode());
            records.add(record);
        }
        return records;
    }
}
