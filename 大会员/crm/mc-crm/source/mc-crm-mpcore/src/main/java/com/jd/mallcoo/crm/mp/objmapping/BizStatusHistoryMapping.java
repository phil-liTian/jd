package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.request.MemberBizStatusHistoryPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.request.UserBizStatusHistoryPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberBizStatusHistoryDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.contract.response.dto.UserBizStatusHistoryDTO;
import com.jd.mallcoo.crm.mp.domain.MemberBizStatusHistory;
import com.jd.mallcoo.crm.mp.domain.MemberBizStatusHistoryPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.UserBizStatusHistory;
import com.jd.mallcoo.crm.mp.domain.UserBizStatusHistoryPageQueryParam;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-14
 */
@Mapper
public interface BizStatusHistoryMapping {

    BizStatusHistoryMapping INSTANCE = Mappers.getMapper(BizStatusHistoryMapping.class);

    UserBizStatusHistoryPageQueryParam toParam(UserBizStatusHistoryPageQueryRequest request);

    Page<UserBizStatusHistoryDTO> toPageDTO(Page<UserBizStatusHistory> data);

    UserBizStatusHistoryDTO toPageDTO(UserBizStatusHistory data);

    MemberBizStatusHistoryPageQueryParam toMemberParam(MemberBizStatusHistoryPageQueryRequest request);

    Page<MemberBizStatusHistoryDTO> toMemberPageDTO(Page<MemberBizStatusHistory> data);

    MemberBizStatusHistoryDTO toMemberPageDTO(MemberBizStatusHistory data);
}
