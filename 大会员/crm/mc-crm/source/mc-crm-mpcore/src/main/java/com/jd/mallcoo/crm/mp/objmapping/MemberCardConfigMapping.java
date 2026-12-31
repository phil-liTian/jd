package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.request.MemberCardConfigInsertRequest;
import com.jd.mallcoo.crm.mp.contract.request.MemberCardConfigUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberCardConfigDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberCardConfigSimpleDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberCardConfigWrapperDTO;
import com.jd.mallcoo.crm.mp.domain.MemberCardConfigInsertParam;
import com.jd.mallcoo.crm.mp.domain.MemberCardConfigSimple;
import com.jd.mallcoo.crm.mp.domain.MemberCardConfigUpdateParam;
import com.jd.mallcoo.crm.mp.domain.MemberCardConfigWrapper;
import com.jd.mallcoo.crm.pojo.MemberCardConfig;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-03
 */
@Mapper
public interface MemberCardConfigMapping {

    MemberCardConfigMapping INSTANCE = Mappers.getMapper(MemberCardConfigMapping.class);

    MemberCardConfigInsertParam toParam(MemberCardConfigInsertRequest request);

    MemberCardConfigUpdateParam toParam(MemberCardConfigUpdateRequest request);

    MemberCardConfigDTO toDTO(MemberCardConfig config);

    List<MemberCardConfigDTO> toDTO(List<MemberCardConfig> configs);

    List<MemberCardConfigWrapperDTO> toWrapperDTO(List<MemberCardConfigWrapper> configs);

    MemberCardConfigSimpleDTO toDTO(MemberCardConfigSimple simple);
}
