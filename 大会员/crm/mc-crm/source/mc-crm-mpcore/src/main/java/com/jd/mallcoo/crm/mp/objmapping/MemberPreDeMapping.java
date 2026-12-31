package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.request.MemberPreDePageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberPreDeWrapperDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.MemberPreDePageQueryParam;
import com.jd.mallcoo.crm.mp.domain.MemberPreDeWrapper;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-17
 */
@Mapper
public interface MemberPreDeMapping {

    MemberPreDeMapping INSTANCE = Mappers.getMapper(MemberPreDeMapping.class);

    MemberPreDePageQueryParam toParam(MemberPreDePageQueryRequest request);

    Page<MemberPreDeWrapperDTO> toPageDTO(Page<MemberPreDeWrapper> data);

    MemberPreDeWrapperDTO toPageDTO(MemberPreDeWrapper wrapper);
}
