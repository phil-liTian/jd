package com.jd.mallcoo.common.core.message.keeper;

import com.jd.mallcoo.common.core.objmapping.EventMapping;
import com.jd.mallcoo.crm.common.encode.UrlEncode;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.message.api.BonusExDeadLineChangeApiEvent;
import com.jd.mallcoo.crm.message.model.BonusExDeadLineChangeEvent;
import com.jd.mallcoo.crm.message.mq.BonusExDeadLineChangeMqEvent;
import org.springframework.stereotype.Component;

/**
 * 积分兑换期限变更事件
 *
 * @author yuanchengman
 * @date 2022-12-12
 */
@Component
public class BonusExDeadLineChangeEventKeeper extends AbstractMessageKeeper<BonusExDeadLineChangeEvent, BonusExDeadLineChangeMqEvent, BonusExDeadLineChangeApiEvent> {
    @Override
    public MessageTypeEnum getMessageType() {
        return MessageTypeEnum.BONUS_EXDEADLINE_CHANGE_EVENT;
    }

    @Override
    public BonusExDeadLineChangeMqEvent toMqMsg(BonusExDeadLineChangeEvent event) {
        return EventMapping.INSTANCE.toBonusExDeadLineChangeMqEvent(event);
    }

    @Override
    @UrlEncode
    public BonusExDeadLineChangeApiEvent toApiMsg(BonusExDeadLineChangeEvent event) {
        return EventMapping.INSTANCE.toBonusExDeadLineChangeApiEvent(event);
    }
}
