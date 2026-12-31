package com.jd.mallcoo.common.core.message.keeper;

import com.jd.mallcoo.common.core.objmapping.EventMapping;
import com.jd.mallcoo.crm.common.converter.ConvertDirectionEnum;
import com.jd.mallcoo.crm.common.converter.EnableEnumValueConvert;
import com.jd.mallcoo.crm.common.encode.UrlEncode;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.message.api.MemberStateChangeApiEvent;
import com.jd.mallcoo.crm.message.model.MemberStateChangeEvent;
import com.jd.mallcoo.crm.message.mq.MemberStateChangeMqEvent;
import org.springframework.stereotype.Component;

/**
 * 会员状态变更事件处理者。
 *
 * @author yuanchengman
 * @date 2021-08-02
 */
@Component
public class MemberStateChangeEventKeeper extends AbstractMessageKeeper<MemberStateChangeEvent, MemberStateChangeMqEvent, MemberStateChangeApiEvent> {

    @Override
    public MessageTypeEnum getMessageType() {
        return MessageTypeEnum.MEMBER_STATE_CHANGE_EVENT;
    }

    @Override
    public MemberStateChangeMqEvent toMqMsg(MemberStateChangeEvent event) {
        MemberStateChangeMqEvent mqEvent = EventMapping.INSTANCE.toMemberStateChangeMqEvent(event);
        if (mqEvent != null) {
            mqEvent.setUserRefId(getUserRefId(mqEvent.getUserId()));
        }
        return mqEvent;
    }

    @Override
    @UrlEncode
    @EnableEnumValueConvert(ConvertDirectionEnum.USER_CENTER)
    public MemberStateChangeApiEvent toApiMsg(MemberStateChangeEvent event) {
        return EventMapping.INSTANCE.toMemberStateChangeApiEvent(event);
    }
}
