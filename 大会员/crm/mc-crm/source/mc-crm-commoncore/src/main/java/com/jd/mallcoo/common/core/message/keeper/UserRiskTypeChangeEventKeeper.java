package com.jd.mallcoo.common.core.message.keeper;

import com.jd.mallcoo.common.core.objmapping.EventMapping;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.message.api.UserRiskTypeChangeApiEvent;
import com.jd.mallcoo.crm.message.model.UserRiskTypeChangeEvent;
import com.jd.mallcoo.crm.message.mq.UserRiskTypeChangeMqEvent;
import org.springframework.stereotype.Component;

/**
 * 用户黑白名单变更事件处理者。
 *
 * @author yuanchengman
 * @date 2021-08-02
 */
@Component
public class UserRiskTypeChangeEventKeeper extends AbstractMessageKeeper<UserRiskTypeChangeEvent, UserRiskTypeChangeMqEvent, UserRiskTypeChangeApiEvent> {

    @Override
    public MessageTypeEnum getMessageType() {
        return MessageTypeEnum.USER_RISK_TYPE_CHANGE_EVENT;
    }

    @Override
    public UserRiskTypeChangeMqEvent toMqMsg(UserRiskTypeChangeEvent event) {
        UserRiskTypeChangeMqEvent mqEvent = EventMapping.INSTANCE.toUserRiskTypeChangeMqEvent(event);
        if (mqEvent != null) {
            mqEvent.setUserRefId(getUserRefId(mqEvent.getUserId()));
        }
        return mqEvent;
    }

    @Override
    public UserRiskTypeChangeApiEvent toApiMsg(UserRiskTypeChangeEvent event) {
        return EventMapping.INSTANCE.toUserRiskTypeChangeApiEvent(event);
    }
}
