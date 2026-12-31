package com.jd.mallcoo.crm.objmapping;

import com.jd.mallcoo.crm.contract.response.dto.MemberPoolConfigDTO;
import com.jd.mallcoo.crm.pojo.MemberPoolConfig;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

/**
 * @author yuanchengman
 * @date 2022-03-15
 */
@Mapper
public interface MemberPoolConfigMapping {
    MemberPoolConfigMapping INSTANCE = Mappers.getMapper(MemberPoolConfigMapping.class);

    MemberPoolConfigDTO toDTO(MemberPoolConfig memberPoolConfig);
}
