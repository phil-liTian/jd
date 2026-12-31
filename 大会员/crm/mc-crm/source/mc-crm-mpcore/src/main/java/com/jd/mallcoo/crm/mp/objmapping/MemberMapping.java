package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.request.*;
import com.jd.mallcoo.crm.mp.contract.response.dto.*;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.mp.es.entity.ESMember;
import com.jd.mallcoo.crm.mp.export.MemberGroupExport;
import com.jd.mallcoo.crm.mp.export.MemberProjectExport;
import com.jd.mallcoo.crm.pojo.Member;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-02
 */
@Mapper
public interface MemberMapping {
    MemberMapping INSTANCE = Mappers.getMapper(MemberMapping.class);

    MemberPageQueryParam toParam(MemberPageQueryRequest request);

    MemberInsertParam toParam(MemberInsertRequest request);

    MemberInsertParam toParam(MemberInsertWithCardNoRequest request);

    MemberWrapperDTO toDTO(MemberWrapper wrapper);

    List<MemberWrapperDTO> toDTO(List<MemberWrapper> wrappers);

    MemberDetailDTO toDetail(MemberDetail memberDetail);

    MemberPageQueryParam toParamOfProject(MemberOfProjectPageQueryRequest request);

    MemberSimpleDTO toSimpleDTO(MemberSimple member);

    MemberSimple toSimple(Member member);

    MemberStateDTO toMemberStateDTO(MemberState memberState);

    MemberProjectExport toProject(MemberGroupExport data);

    List<MemberProjectExport> toProjectList(List<MemberGroupExport> list);

    MemberPageQueryParamV2 toParam(MemberPageQueryRequestV2 request);

    MemberPageQueryParamV2 toParamOfProject(MemberOfProjectPageQueryRequestV2 request);

    MemberWrapper toMemberWrapper(ESMember member);

    MemberDTO toMemberDTO(Member member);
}
