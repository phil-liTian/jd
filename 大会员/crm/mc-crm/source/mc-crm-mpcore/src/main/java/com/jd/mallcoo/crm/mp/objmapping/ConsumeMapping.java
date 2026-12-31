package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.contract.response.dto.Consume2DTO;
import com.jd.mallcoo.crm.pojo.Consume;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

/**
 * @author yuanchengman
 * @date 2021-09-07
 */
@Mapper
public interface ConsumeMapping {
    ConsumeMapping INSTANCE = Mappers.getMapper(ConsumeMapping.class);

    Consume2DTO toDTO(Consume consume);
}
