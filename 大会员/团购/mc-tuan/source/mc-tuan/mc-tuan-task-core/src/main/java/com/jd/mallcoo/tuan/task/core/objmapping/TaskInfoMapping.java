package com.jd.mallcoo.tuan.task.core.objmapping;

import com.jd.mallcoo.tuan.common.task.TaskRunInfo;
import com.jd.mallcoo.tuan.pojo.mongo.TaskEntity;
import com.jd.mallcoo.tuan.pojo.mongo.model.DeliveryErrorRecord;
import com.jd.mallcoo.tuan.service.contract.dto.DeliveryErrorRecordDto;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface TaskInfoMapping {
    TaskInfoMapping INSTANCE = getMapper(TaskInfoMapping.class);

    TaskEntity toPojo(TaskRunInfo data);
    TaskRunInfo toDto(TaskEntity data);
}
