package com.jd.mallcoo.common.core.message.keeper;

import com.jd.mallcoo.common.core.objmapping.EventMapping;
import com.jd.mallcoo.crm.common.converter.ConvertDirectionEnum;
import com.jd.mallcoo.crm.common.converter.EnableEnumValueConvert;
import com.jd.mallcoo.crm.common.encode.UrlEncode;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.message.api.BonusAuditApiEvent;
import com.jd.mallcoo.crm.message.model.BonusAuditEvent;
import com.jd.mallcoo.crm.message.mq.BonusAuditMqEvent;
import org.springframework.stereotype.Component;

/**
 * 积分审核结果事件处理者。
 *
 * @author yuanchengman
 * @date 2021-08-02
 */
@Component
public class BonusAuditEventKeeper extends AbstractMessageKeeper<BonusAuditEvent, BonusAuditMqEvent, BonusAuditApiEvent> {

    @Override
    public MessageTypeEnum getMessageType() {
        return MessageTypeEnum.BONUS_AUDIT_EVENT;
    }

    @Override
    @EnableEnumValueConvert(ConvertDirectionEnum.USER_CENTER)
    public BonusAuditMqEvent toMqMsg(BonusAuditEvent event) {
        BonusAuditMqEvent mqEvent = EventMapping.INSTANCE.toBonusAuditMqEvent(event);
        if (mqEvent != null) {
            mqEvent.setUserRefId(getUserRefId(mqEvent.getUserId()));
        }
        return mqEvent;
    }

    @Override
    @UrlEncode
    @EnableEnumValueConvert(ConvertDirectionEnum.USER_CENTER)
    public BonusAuditApiEvent toApiMsg(BonusAuditEvent event) {
        return EventMapping.INSTANCE.toBonusAuditApiEvent(event);
    }
}
