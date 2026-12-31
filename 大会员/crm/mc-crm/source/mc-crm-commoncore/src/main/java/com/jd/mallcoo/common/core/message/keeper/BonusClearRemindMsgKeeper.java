package com.jd.mallcoo.common.core.message.keeper;

import com.jd.mallcoo.common.core.objmapping.EventMapping;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.message.api.BonusClearRemindApiMsg;
import com.jd.mallcoo.crm.message.model.BonusClearRemindMsg;
import com.jd.mallcoo.crm.message.mq.BonusClearRemindMqMsg;
import org.springframework.stereotype.Component;

/**
 * 积分清零提醒消息处理者。
 *
 * @author yuanchengman
 * @date 2021-08-02
 */
@Component
public class BonusClearRemindMsgKeeper extends AbstractMessageKeeper<BonusClearRemindMsg, BonusClearRemindMqMsg, BonusClearRemindApiMsg> {

    @Override
    public MessageTypeEnum getMessageType() {
        return MessageTypeEnum.BONUS_CLEAR_REMIND_BIZ_MSG;
    }

    @Override
    public BonusClearRemindMqMsg toMqMsg(BonusClearRemindMsg msg) {
        BonusClearRemindMqMsg mqMsg = EventMapping.INSTANCE.toBonusClearRemindMqMsg(msg);
        if (mqMsg != null) {
            mqMsg.setUserRefId(getUserRefId(mqMsg.getUserId()));
        }
        return mqMsg;
    }

    @Override
    public BonusClearRemindApiMsg toApiMsg(BonusClearRemindMsg msg) {
        return EventMapping.INSTANCE.toBonusClearRemindApiMsg(msg);
    }
}
