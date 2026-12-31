package com.jd.mallcoo.common.core.message.keeper;

import com.jd.mallcoo.common.core.objmapping.EventMapping;
import com.jd.mallcoo.crm.common.encode.UrlEncode;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.message.api.UpgradePreRemindApiMsg;
import com.jd.mallcoo.crm.message.model.UpgradePreRemindMsg;
import com.jd.mallcoo.crm.message.mq.UpgradePreRemindMqMsg;
import org.springframework.stereotype.Component;

/**
 * 升级预提醒消息处理者。
 *
 * @author yuanchengman
 * @date 2021-08-02
 */
@Component
public class UpgradePreRemindMsgKeeper extends AbstractMessageKeeper<UpgradePreRemindMsg, UpgradePreRemindMqMsg, UpgradePreRemindApiMsg> {

    @Override
    public MessageTypeEnum getMessageType() {
        return MessageTypeEnum.MEMBER_UPGRADE_REMIND_BIZ_MSG;
    }

    @Override
    public UpgradePreRemindMqMsg toMqMsg(UpgradePreRemindMsg msg) {
        UpgradePreRemindMqMsg mqMsg = EventMapping.INSTANCE.toUpgradePreRemindMqMsg(msg);
        if (mqMsg != null) {
            mqMsg.setUserRefId(getUserRefId(mqMsg.getUserId()));
        }
        return mqMsg;
    }

    @Override
    @UrlEncode
    public UpgradePreRemindApiMsg toApiMsg(UpgradePreRemindMsg msg) {
        return EventMapping.INSTANCE.toUpgradePreRemindApiMsg(msg);
    }
}
