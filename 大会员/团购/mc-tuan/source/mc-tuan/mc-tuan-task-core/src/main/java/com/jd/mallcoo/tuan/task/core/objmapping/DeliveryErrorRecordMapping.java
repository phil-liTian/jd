package com.jd.mallcoo.tuan.task.core.objmapping;

import com.jd.mallcoo.tuan.pojo.mongo.model.DeliveryErrorRecord;
import com.jd.mallcoo.tuan.service.contract.dto.DeliveryErrorRecordDto;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface DeliveryErrorRecordMapping {
    DeliveryErrorRecordMapping INSTANCE = getMapper(DeliveryErrorRecordMapping.class);

    DeliveryErrorRecord toPojo(DeliveryErrorRecordDto data);
    List<DeliveryErrorRecord> toPojo(List<DeliveryErrorRecordDto> data);
}
