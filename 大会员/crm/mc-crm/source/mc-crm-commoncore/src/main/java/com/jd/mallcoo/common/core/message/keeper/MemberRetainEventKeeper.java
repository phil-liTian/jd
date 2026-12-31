package com.jd.mallcoo.common.core.message.keeper;

import com.jd.mallcoo.common.core.objmapping.EventMapping;
import com.jd.mallcoo.crm.common.encode.UrlEncode;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.message.api.MemberRetainApiEvent;
import com.jd.mallcoo.crm.message.model.MemberRetainEvent;
import com.jd.mallcoo.crm.message.mq.MemberRetainMqEvent;
import org.springframework.stereotype.Component;

/**
 * 保级事件
 */
@Component
public class MemberRetainEventKeeper extends AbstractMessageKeeper<MemberRetainEvent, MemberRetainMqEvent, MemberRetainApiEvent> {

    @Override
    public MessageTypeEnum getMessageType() {
        return MessageTypeEnum.MEMBER_RETAIN_MSG;
    }

    @Override
    protected MemberRetainMqEvent toMqMsg(MemberRetainEvent event) {
        MemberRetainMqEvent mqEvent = EventMapping.INSTANCE.toMemberRetainMqEvent(event);
        if (mqEvent != null) {
            mqEvent.setUserRefId(getUserRefId(mqEvent.getUserId()));
        }
        return mqEvent;
    }

    @Override
    @UrlEncode
    protected MemberRetainApiEvent toApiMsg(MemberRetainEvent event) {
        return EventMapping.INSTANCE.toMemberRetainApiEvent(event);
    }
}
