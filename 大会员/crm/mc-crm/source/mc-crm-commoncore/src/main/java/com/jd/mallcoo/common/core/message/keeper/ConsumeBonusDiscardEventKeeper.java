package com.jd.mallcoo.common.core.message.keeper;

import com.jd.mallcoo.common.core.objmapping.EventMapping;
import com.jd.mallcoo.crm.common.encode.UrlEncode;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.message.api.BonusDiscardApiEvent;
import com.jd.mallcoo.crm.message.model.BonusDiscardEvent;
import com.jd.mallcoo.crm.message.mq.BonusDiscardMqEvent;
import org.springframework.stereotype.Component;

/**
 * 消息积分作废事件处理者。
 *
 * @author yuanchengman
 * @date 2021-08-02
 */
@Component
public class ConsumeBonusDiscardEventKeeper extends AbstractMessageKeeper<BonusDiscardEvent, BonusDiscardMqEvent, BonusDiscardApiEvent> {

    @Override
    public MessageTypeEnum getMessageType() {
        return MessageTypeEnum.CONSUME_BONUS_DISCARD_EVENT;
    }

    @Override
    public BonusDiscardMqEvent toMqMsg(BonusDiscardEvent event) {
        BonusDiscardMqEvent mqEvent = EventMapping.INSTANCE.toBonusDiscardMqEvent(event);
        if (mqEvent != null) {
            mqEvent.setUserRefId(getUserRefId(mqEvent.getUserId()));
        }
        return mqEvent;
    }

    @Override
    @UrlEncode
    public BonusDiscardApiEvent toApiMsg(BonusDiscardEvent event) {
        return EventMapping.INSTANCE.toBonusDiscardApiEvent(event);
    }
}
