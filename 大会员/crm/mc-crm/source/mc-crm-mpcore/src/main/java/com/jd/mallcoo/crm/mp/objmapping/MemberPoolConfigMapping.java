package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.response.dto.MemberPoolConfigDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberPoolConfigUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberPoolConfigWrapperDTO;
import com.jd.mallcoo.crm.mp.domain.MemberPoolConfigUpdateParam;
import com.jd.mallcoo.crm.mp.domain.MemberPoolConfigWrapper;
import com.jd.mallcoo.crm.pojo.MemberPoolConfig;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-02
 */
@Mapper
public interface MemberPoolConfigMapping {
    MemberPoolConfigMapping INSTANCE = Mappers.getMapper(MemberPoolConfigMapping.class);

    MemberPoolConfig toMemberPoolConfig(MemberPoolConfigUpdateParam param);

    MemberPoolConfigWrapperDTO toDTO(MemberPoolConfigWrapper wrapper);

    MemberPoolConfigUpdateParam toUpdateParam(MemberPoolConfigUpdateRequest request);

    MemberPoolConfigWrapper toWrapper(MemberPoolConfig memberPoolConfig);

    MemberPoolConfigDTO toDTO(MemberPoolConfig memberPoolConfig);
}
