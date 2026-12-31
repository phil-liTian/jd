package com.jd.mallcoo.crm.mp.objmapping;

import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.crm.mp.contract.request.MemberInsertOfRegionRequest;
import com.jd.mallcoo.crm.mp.contract.request.UserInfoUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.UserInfoDTO;
import com.jd.mallcoo.crm.mp.domain.MemberInsertParam;
import com.jd.mallcoo.crm.mp.domain.UserInfoUpdateParam;
import com.jd.mallcoo.crm.pojo.UserInfo;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-02
 */
@Mapper
public interface UserInfoMapping {

    UserInfoMapping INSTANCE = Mappers.getMapper(UserInfoMapping.class);

    UserInfoDTO toDTO(UserInfo userInfo);

    UserInfo toUserInfo(MemberInsertParam param);

    UserInfo toUserInfo(UserInfoUpdateParam param);

    UserInfoUpdateParam  toParam(UserInfoUpdateRequest request);

    default String listInt2Json(List<Integer> list){
        return JSON.toJSONString(list);
    }

    default List<Integer> json2ListInt(String json){
        return JSON.parseArray(json, Integer.class);
    }

    default String Object2Json(MemberInsertOfRegionRequest request){
        return JsonUtil.serialize(request);
    }
}
