package com.jd.mallcoo.mp.objmapping;

import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.mp.contract.response.EvaluationTaskDto;
import com.jd.mallcoo.mp.contract.response.EvaluationTaskSampleDto;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationTask;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationTaskSample;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

/** 评估任务资源映射。 */
@Mapper
public interface EvaluationTaskMapping {
    EvaluationTaskMapping INSTANCE = Mappers.getMapper(EvaluationTaskMapping.class);

    EvaluationTaskDto toDto(EvaluationTask source);
    Pager<EvaluationTaskDto> toDtoPager(Pager<EvaluationTask> source);
    EvaluationTaskSampleDto toSampleDto(EvaluationTaskSample source);
    Pager<EvaluationTaskSampleDto> toSampleDtoPager(Pager<EvaluationTaskSample> source);
}
