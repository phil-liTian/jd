package com.jd.mallcoo.common.core.message.keeper;

import com.jd.mallcoo.common.core.objmapping.EventMapping;
import com.jd.mallcoo.crm.common.encode.UrlEncode;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.message.api.DegradePreRemindApiMsg;
import com.jd.mallcoo.crm.message.model.DegradePreRemindMsg;
import com.jd.mallcoo.crm.message.mq.DegradePreRemindMqMsg;
import org.springframework.stereotype.Component;

/**
 * 降级预提醒消息处理者。
 *
 * @author yuanchengman
 * @date 2021-08-02
 */
@Component
public class DegradePreRemindMsgKeeper extends AbstractMessageKeeper<DegradePreRemindMsg, DegradePreRemindMqMsg, DegradePreRemindApiMsg> {

    @Override
    public MessageTypeEnum getMessageType() {
        return MessageTypeEnum.MEMBER_DEGRADE_REMIND_BIZ_MSG;
    }

    @Override
    public DegradePreRemindMqMsg toMqMsg(DegradePreRemindMsg msg) {
        DegradePreRemindMqMsg mqMsg = EventMapping.INSTANCE.toDegradePreRemindMqMsg(msg);
        if (mqMsg != null) {
            mqMsg.setUserRefId(getUserRefId(mqMsg.getUserId()));
        }
        return mqMsg;
    }

    @Override
    @UrlEncode
    public DegradePreRemindApiMsg toApiMsg(DegradePreRemindMsg msg) {
        return EventMapping.INSTANCE.toDegradePreRemindApiMsg(msg);
    }
}
