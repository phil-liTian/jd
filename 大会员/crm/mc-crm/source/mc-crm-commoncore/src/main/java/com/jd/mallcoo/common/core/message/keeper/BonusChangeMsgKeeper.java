package com.jd.mallcoo.common.core.message.keeper;

import com.jd.mallcoo.common.core.objmapping.EventMapping;
import com.jd.mallcoo.crm.common.encode.UrlEncode;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.message.api.BonusChangeApiMsg;
import com.jd.mallcoo.crm.message.model.BonusChangeMsg;
import com.jd.mallcoo.crm.message.mq.BonusChangeMqMsg;
import org.springframework.stereotype.Component;

/**
 * 积分变更消息处理者。
 *
 * @author yuanchengman
 * @date 2021-08-02
 */
@Component
public class BonusChangeMsgKeeper extends AbstractMessageKeeper<BonusChangeMsg, BonusChangeMqMsg, BonusChangeApiMsg> {

    @Override
    public MessageTypeEnum getMessageType() {
        return MessageTypeEnum.BONUS_CHANGE_BIZ_MSG;
    }

    @Override
    public BonusChangeMqMsg toMqMsg(BonusChangeMsg event) {
        BonusChangeMqMsg mqMsg = EventMapping.INSTANCE.toBonusChangeMqMsg(event);
        if (mqMsg != null) {
            mqMsg.setUserRefId(getUserRefId(mqMsg.getUserId()));
        }
        return mqMsg;
    }

    @Override
    @UrlEncode
    public BonusChangeApiMsg toApiMsg(BonusChangeMsg event) {
        return EventMapping.INSTANCE.toBonusChangeApiMsg(event);
    }
}
