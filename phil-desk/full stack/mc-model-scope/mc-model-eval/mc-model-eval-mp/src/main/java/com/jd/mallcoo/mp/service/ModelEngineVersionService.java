package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.common.enums.EvaluationTypeEnum;
import com.jd.mallcoo.common.enums.ModelCapabilityEnum;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.mp.contract.request.ModelEngineVersionListRequest;
import com.jd.mallcoo.mp.contract.response.ModelEngineVersionDto;
import com.jd.mallcoo.mp.objmapping.ModelEngineVersionMapping;
import com.jd.mallcoo.mp.repository.ModelEngineVersionRepository;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import jakarta.annotation.Resource;
import org.springframework.stereotype.Service;

import java.util.List;

/** 模型选择项查询服务。 */
@Service
public class ModelEngineVersionService {
    @Resource
    private ModelEngineVersionRepository modelEngineVersionRepository;

    public BizResult<List<ModelEngineVersionDto>> getAll(ModelEngineVersionListRequest request) {
        return BizResultUtil.success(ModelEngineVersionMapping.INSTANCE.toDtoList(
                modelEngineVersionRepository.getAll(
                        request.getModelName(), capabilityIds(request.getEvaluationType()))));
    }

    /** 查询并校验模型版本是否支持指定评估类型。 */
    public ModelEngineVersion getMatchingVersion(Long modelVersionId, EvaluationTypeEnum evaluationType) {
        if (modelVersionId == null || evaluationType == null) {
            return null;
        }
        var version = modelEngineVersionRepository.getById(modelVersionId);
        if (version == null || version.getCapabilityIds() == null) {
            return null;
        }
        var supportedCapabilityIds = capabilityIds(evaluationType);
        for (Long capabilityId : version.getCapabilityIds()) {
            if (supportedCapabilityIds.contains(capabilityId)) {
                return version;
            }
        }
        return null;
    }

    private List<Long> capabilityIds(EvaluationTypeEnum evaluationType) {
        if (evaluationType == null) {
            return List.of();
        }
        switch (evaluationType) {
            case EXTRACTION:
                return List.of(ModelCapabilityEnum.RECEIPT_RECOGNITION.getCode().longValue());
            case CLASSIFICATION:
                return List.of(
                        ModelCapabilityEnum.CATEGORY_RECOGNITION.getCode().longValue(),
                        ModelCapabilityEnum.CHECK_RECOGNITION.getCode().longValue());
            case FULL_TEXT:
                return List.of(ModelCapabilityEnum.SCANNER_RECOGNITION.getCode().longValue());
            default:
                return List.of();
        }
    }
}
