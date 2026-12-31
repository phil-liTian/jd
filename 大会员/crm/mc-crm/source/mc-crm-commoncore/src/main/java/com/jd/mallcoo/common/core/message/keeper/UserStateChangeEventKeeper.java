package com.jd.mallcoo.common.core.message.keeper;

import com.jd.mallcoo.common.core.objmapping.EventMapping;
import com.jd.mallcoo.crm.common.converter.ConvertDirectionEnum;
import com.jd.mallcoo.crm.common.converter.EnableEnumValueConvert;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.message.api.UserStateChangeApiEvent;
import com.jd.mallcoo.crm.message.model.UserStateChangeEvent;
import com.jd.mallcoo.crm.message.mq.UserStateChangeMqEvent;
import org.springframework.stereotype.Component;

/**
 * 用户状态变更事件处理者。
 *
 * @author yuanchengman
 * @date 2021-08-02
 */
@Component
public class UserStateChangeEventKeeper extends AbstractMessageKeeper<UserStateChangeEvent, UserStateChangeMqEvent, UserStateChangeApiEvent> {

    @Override
    public MessageTypeEnum getMessageType() {
        return MessageTypeEnum.USER_STATE_CHANGE_EVENT;
    }

    @Override
    public UserStateChangeMqEvent toMqMsg(UserStateChangeEvent event) {
        UserStateChangeMqEvent mqEvent = EventMapping.INSTANCE.toUserStateChangeMqEvent(event);
        if (mqEvent != null) {
            mqEvent.setUserRefId(getUserRefId(mqEvent.getUserId()));
        }
        return mqEvent;
    }

    @Override
    @EnableEnumValueConvert(ConvertDirectionEnum.USER_CENTER)
    public UserStateChangeApiEvent toApiMsg(UserStateChangeEvent event) {
        return EventMapping.INSTANCE.toUserStateChangeApiEvent(event);
    }
}
