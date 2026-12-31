package com.jd.mallcoo.crm.objmapping;

import com.jd.mallcoo.crm.contract.response.dto.ConsumeDTO;
import com.jd.mallcoo.crm.domain.GetConsumeBonusREntity;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

@Mapper
public interface GetConsumeBonusREntityMapping {
    GetConsumeBonusREntityMapping INSTANCE = Mappers.getMapper(GetConsumeBonusREntityMapping.class);

    ConsumeDTO toDTO(GetConsumeBonusREntity sourceList);
}
