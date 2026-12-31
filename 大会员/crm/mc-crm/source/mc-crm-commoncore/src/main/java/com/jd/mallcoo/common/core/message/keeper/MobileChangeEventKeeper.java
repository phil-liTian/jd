package com.jd.mallcoo.common.core.message.keeper;

import com.jd.mallcoo.common.core.objmapping.EventMapping;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.message.api.MobileChangeApiEvent;
import com.jd.mallcoo.crm.message.model.MobileChangeEvent;
import com.jd.mallcoo.crm.message.mq.MobileChangeMqEvent;
import org.springframework.stereotype.Component;

/**
 * 手机号变更事件处理者
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
@Component
public class MobileChangeEventKeeper extends AbstractMessageKeeper<MobileChangeEvent, MobileChangeMqEvent, MobileChangeApiEvent> {

    @Override
    public MessageTypeEnum getMessageType() {
        return MessageTypeEnum.MOBILE_CHANGE_EVENT;
    }

    @Override
    public MobileChangeMqEvent toMqMsg(MobileChangeEvent event) {
        MobileChangeMqEvent mqEvent = EventMapping.INSTANCE.toMobileChangeMqEvent(event);
        if (mqEvent != null) {
            mqEvent.setUserRefId(getUserRefId(mqEvent.getUserId()));
        }
        return mqEvent;
    }

    @Override
    public MobileChangeApiEvent toApiMsg(MobileChangeEvent event) {
        return EventMapping.INSTANCE.toMobileChangeApiEvent(event);
    }
}
