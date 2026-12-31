package com.jd.mallcoo.common.core.message.keeper;

import com.jd.mallcoo.common.core.objmapping.EventMapping;
import com.jd.mallcoo.crm.common.encode.UrlEncode;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.message.api.BonusLimitApiEvent;
import com.jd.mallcoo.crm.message.model.BonusLimitEvent;
import com.jd.mallcoo.crm.message.mq.BonusLimitMqEvent;
import org.springframework.stereotype.Component;

/**
 * 积分超上限事件处理者。
 *
 * @author yuanchengman
 * @date 2021-08-02
 */
@Component
public class BonusLimitEventKeeper extends AbstractMessageKeeper<BonusLimitEvent, BonusLimitMqEvent, BonusLimitApiEvent> {

    @Override
    public MessageTypeEnum getMessageType() {
        return MessageTypeEnum.BONUS_LIMIT_EVENT;
    }

    @Override
    public BonusLimitMqEvent toMqMsg(BonusLimitEvent event) {
        BonusLimitMqEvent mqEvent = EventMapping.INSTANCE.toBonusLimitMqEvent(event);
        if (mqEvent != null) {
            mqEvent.setUserRefId(getUserRefId(mqEvent.getUserId()));
        }
        return mqEvent;
    }

    @Override
    @UrlEncode
    public BonusLimitApiEvent toApiMsg(BonusLimitEvent event) {
        return EventMapping.INSTANCE.toBonusLimitApiEvent(event);
    }

}
