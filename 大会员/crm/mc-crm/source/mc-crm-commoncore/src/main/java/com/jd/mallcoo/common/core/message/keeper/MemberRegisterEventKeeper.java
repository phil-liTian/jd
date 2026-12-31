package com.jd.mallcoo.common.core.message.keeper;

import com.jd.mallcoo.common.core.objmapping.EventMapping;
import com.jd.mallcoo.crm.common.converter.ConvertDirectionEnum;
import com.jd.mallcoo.crm.common.converter.EnableEnumValueConvert;
import com.jd.mallcoo.crm.common.encode.UrlEncode;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.message.api.MemberRegisterApiEvent;
import com.jd.mallcoo.crm.message.api.UserInfoUpdateApiEvent;
import com.jd.mallcoo.crm.message.model.MemberRegisterEvent;
import com.jd.mallcoo.crm.message.mq.MemberRegisterMqEvent;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.springframework.stereotype.Component;

import java.util.HashMap;
import java.util.Map;

/**
 * 会员注册事件处理者
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
@Component
public class MemberRegisterEventKeeper extends AbstractMessageKeeper<MemberRegisterEvent, MemberRegisterMqEvent, MemberRegisterApiEvent> {

    @Override
    public MessageTypeEnum getMessageType() {
        return MessageTypeEnum.MEMBER_REGISTER_EVENT;
    }

    @Override
    public MemberRegisterMqEvent toMqMsg(MemberRegisterEvent event) {
        MemberRegisterMqEvent mqEvent = EventMapping.INSTANCE.toMemberRegisterMqEvent(event);
        if (mqEvent != null) {
            mqEvent.setUserRefId(getUserRefId(mqEvent.getUserId()));
        }
        return mqEvent;
    }

    @Override
    @UrlEncode
    @EnableEnumValueConvert(ConvertDirectionEnum.USER_CENTER)
    public MemberRegisterApiEvent toApiMsg(MemberRegisterEvent event) {
        UserInfoUpdateApiEvent apiEvent = EventMapping.INSTANCE.toUserInfoUpdateApiEvent(event.getUserInfo());
        apiEvent.setUserId(event.getUserId());
        apiEvent.setMobile(event.getMobile());
        // open平台下面三个字段名称为 ChildrenBirthday1, ChildrenBirthday2, ChildrenBirthday3
        apiEvent.setChildBirthday1(event.getUserInfo().getChildBirthday1());
        apiEvent.setChildBirthday2(event.getUserInfo().getChildBirthday2());
        apiEvent.setChildBirthday3(event.getUserInfo().getChildBirthday3());

        Map<String, Object> areasMap = new HashMap<>();
        areasMap.put("ProvinceID", event.getUserInfo().getProvinceId());
        areasMap.put("Province", event.getUserInfo().getProvince());
        areasMap.put("CityID", event.getUserInfo().getCityId());
        areasMap.put("City", event.getUserInfo().getCity());
        areasMap.put("DistrictsID", event.getUserInfo().getDistrictsId());
        areasMap.put("Districts", event.getUserInfo().getDistricts());
        apiEvent.setProvincialAreas(JsonUtil.serialize(areasMap));

        MemberRegisterApiEvent api = EventMapping.INSTANCE.toMemberRegisterApiEvent(event);
        api.setUserInfo(apiEvent);

        return api;
    }
}
