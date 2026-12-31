package com.jd.mallcoo.crm.mp.objmapping;

import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.crm.mp.contract.request.MemberInsertOfRegionRequest;
import com.jd.mallcoo.crm.mp.contract.request.UserInfoUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.UserInfoDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.UserLogoutHistoryDTO;
import com.jd.mallcoo.crm.mp.domain.MemberInsertParam;
import com.jd.mallcoo.crm.mp.domain.UserInfoUpdateParam;
import com.jd.mallcoo.crm.pojo.UserInfo;
import com.jd.mallcoo.crm.pojo.UserLogoutHistory;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-02
 */
@Mapper
public interface UserLogoutHistoryMapping {

    UserLogoutHistoryMapping INSTANCE = Mappers.getMapper(UserLogoutHistoryMapping.class);

    List<UserLogoutHistoryDTO> toDTOList(List<UserLogoutHistory> list);

    UserLogoutHistoryDTO toDTO(UserLogoutHistory entity);


}
