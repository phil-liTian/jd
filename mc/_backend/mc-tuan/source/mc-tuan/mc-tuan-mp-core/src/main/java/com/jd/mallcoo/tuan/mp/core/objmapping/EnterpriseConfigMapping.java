package com.jd.mallcoo.tuan.mp.core.objmapping;

import com.jd.mallcoo.tuan.mp.contract.response.EnterpriseConfigDTO;
import com.jd.mallcoo.tuan.pojo.mongo.EnterpriseConfig;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface EnterpriseConfigMapping {
    EnterpriseConfigMapping INSTANCE = getMapper(EnterpriseConfigMapping.class);

    EnterpriseConfigDTO toDto(EnterpriseConfig data);

    EnterpriseConfig toPojo(EnterpriseConfigDTO data);

    List<EnterpriseConfigDTO> toDto(List<EnterpriseConfig> data);
}
