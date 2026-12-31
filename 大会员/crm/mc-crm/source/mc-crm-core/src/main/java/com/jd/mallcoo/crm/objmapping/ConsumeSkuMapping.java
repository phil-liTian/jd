package com.jd.mallcoo.crm.objmapping;

import com.jd.mallcoo.crm.common.utils.BooleanIntegerMapper;
import com.jd.mallcoo.crm.contract.response.dto.ConsumeSkuDTO;
import com.jd.mallcoo.crm.pojo.ConsumeSku;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

@Mapper(uses = BooleanIntegerMapper.class)
public interface ConsumeSkuMapping {
    ConsumeSkuMapping INSTANCE = Mappers.getMapper(ConsumeSkuMapping.class);

    List<ConsumeSkuDTO> toDTO(List<ConsumeSku> sourceList);
}
