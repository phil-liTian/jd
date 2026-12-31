package com.jd.mallcoo.common.core.message.keeper;

import com.jd.mallcoo.common.core.objmapping.EventMapping;
import com.jd.mallcoo.crm.common.encode.UrlEncode;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.message.api.BonusChangeApiEvent;
import com.jd.mallcoo.crm.message.model.BonusChangeEvent;
import com.jd.mallcoo.crm.message.mq.BonusChangeMqEvent;
import org.springframework.stereotype.Component;

/**
 * 积分变更事件处理者。
 *
 * @author yuanchengman
 * @date 2021-08-02
 */
@Component
public class BonusChangeEventKeeper extends AbstractMessageKeeper<BonusChangeEvent, BonusChangeMqEvent, BonusChangeApiEvent> {

    @Override
    public MessageTypeEnum getMessageType() {
        return MessageTypeEnum.BONUS_CHANGE_EVENT;
    }

    @Override
    public BonusChangeMqEvent toMqMsg(BonusChangeEvent event) {
        BonusChangeMqEvent mqEvent = EventMapping.INSTANCE.toBonusChangeMqEvent(event);
        if (mqEvent != null) {
            mqEvent.setUserRefId(getUserRefId(mqEvent.getUserId()));
        }
        return mqEvent;
    }

    @Override
    @UrlEncode
    public BonusChangeApiEvent toApiMsg(BonusChangeEvent event) {
        return EventMapping.INSTANCE.toBonusChangeApiEvent(event);
    }
}
