package com.jd.mallcoo.mp.objmapping;

import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.mp.contract.response.EvaluationSetDto;
import com.jd.mallcoo.mp.contract.response.EvaluationSetItemDto;
import com.jd.mallcoo.mp.contract.response.FieldValueDto;
import com.jd.mallcoo.mp.contract.request.EvaluationSetCreateRequest;
import com.jd.mallcoo.mp.contract.request.EvaluationSetItemImportRequest;
import com.jd.mallcoo.mp.contract.request.FieldValueRequest;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationSet;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationSetItem;
import com.jd.mallcoo.pojo.mongo.eval.FieldValue;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * 评测集实体与接口对象映射。
 */
@Mapper
public interface EvaluationSetMapping {

    /** 映射器单例。 */
    EvaluationSetMapping INSTANCE = Mappers.getMapper(EvaluationSetMapping.class);

    @Mapping(target = "sourceType", ignore = true)
    @Mapping(target = "ossUrl", ignore = true)
    @Mapping(target = "sourceTaskId", ignore = true)
    @Mapping(target = "sourceSetId", ignore = true)
    @Mapping(target = "baselineDerivationType", ignore = true)
    @Mapping(target = "baselineModelId", ignore = true)
    @Mapping(target = "evaluationType", ignore = true)
    EvaluationSet toEntity(EvaluationSetCreateRequest source);

    @Mapping(target = "setId", source = "setId")
    EvaluationSetItem toItemEntity(EvaluationSetItemImportRequest source, Long setId);

    FieldValue toFieldValue(FieldValueRequest source);

    EvaluationSetDto toDto(EvaluationSet source);

    List<EvaluationSetDto> toDtoList(List<EvaluationSet> source);

    Pager<EvaluationSetDto> toDtoPager(Pager<EvaluationSet> source);

    EvaluationSetItemDto toItemDto(EvaluationSetItem source);

    List<EvaluationSetItemDto> toItemDtoList(List<EvaluationSetItem> source);

    Pager<EvaluationSetItemDto> toItemDtoPager(Pager<EvaluationSetItem> source);

    FieldValueDto toFieldValueDto(FieldValue source);

    List<FieldValueDto> toFieldValueDtoList(List<FieldValue> source);
}
