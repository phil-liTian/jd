package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.response.dto.MemberFreezeReasonConfigDTO;
import com.jd.mallcoo.crm.pojo.MemberFreezeReasonConfig;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2021-12-02
 */
@Mapper
public interface MemberFreezeReasonConfigMapping {
    MemberFreezeReasonConfigMapping INSTANCE = Mappers.getMapper(MemberFreezeReasonConfigMapping.class);

    List<MemberFreezeReasonConfigDTO> toDTOList(List<MemberFreezeReasonConfig> list);
}
