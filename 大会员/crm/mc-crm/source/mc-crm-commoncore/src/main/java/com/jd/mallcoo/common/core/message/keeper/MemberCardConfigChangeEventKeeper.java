package com.jd.mallcoo.common.core.message.keeper;

import com.jd.mallcoo.common.core.objmapping.EventMapping;
import com.jd.mallcoo.crm.common.encode.UrlEncode;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.message.api.MemberCardConfigChangeApiEvent;
import com.jd.mallcoo.crm.message.model.MemberCardConfigChangeEvent;
import com.jd.mallcoo.crm.message.mq.MemberCardConfigChangeMqEvent;
import org.springframework.stereotype.Component;

import javax.validation.constraints.NotNull;

/**
 * 会员卡级变更事件处理者。
 *
 * @author yuanchengman
 * @date 2021-08-25
 */
@Component
public class MemberCardConfigChangeEventKeeper extends AbstractMessageKeeper<MemberCardConfigChangeEvent, MemberCardConfigChangeMqEvent, MemberCardConfigChangeApiEvent> {

    @Override
    public MessageTypeEnum getMessageType() {
        return MessageTypeEnum.MEMBER_CARD_CONFIG_CHANGE_EVENT;
    }

    @Override
    protected MemberCardConfigChangeMqEvent toMqMsg(MemberCardConfigChangeEvent event) {
        return EventMapping.INSTANCE.toMemberCardConfigChangeMqEvent(event);
    }

    @Override
    @UrlEncode
    protected MemberCardConfigChangeApiEvent toApiMsg(MemberCardConfigChangeEvent event) {
        return EventMapping.INSTANCE.toMemberCardConfigChangeApiEvent(event);
    }
}
