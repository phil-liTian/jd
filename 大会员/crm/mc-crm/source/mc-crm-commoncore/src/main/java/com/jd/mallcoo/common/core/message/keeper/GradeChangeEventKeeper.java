package com.jd.mallcoo.common.core.message.keeper;

import com.jd.mallcoo.common.core.objmapping.EventMapping;
import com.jd.mallcoo.crm.common.converter.ConvertDirectionEnum;
import com.jd.mallcoo.crm.common.converter.EnableEnumValueConvert;
import com.jd.mallcoo.crm.common.encode.UrlEncode;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.message.api.GradeChangeApiEvent;
import com.jd.mallcoo.crm.message.model.GradeChangeEvent;
import com.jd.mallcoo.crm.message.mq.GradeChangeMqEvent;
import org.springframework.stereotype.Component;

import java.time.format.DateTimeFormatter;

/**
 * 会员等级变更事件处理者。
 *
 * @author yuanchengman
 * @date 2021-07-21
 */
@Component
public class GradeChangeEventKeeper extends AbstractMessageKeeper<GradeChangeEvent, GradeChangeMqEvent, GradeChangeApiEvent> {

    @Override
    public MessageTypeEnum getMessageType() {
        return MessageTypeEnum.MEMBER_GRADE_CHANGE_EVENT;
    }

    @Override
    public GradeChangeMqEvent toMqMsg(GradeChangeEvent event) {
        GradeChangeMqEvent mqEvent = EventMapping.INSTANCE.toGradeChangeMqEvent(event);
        if (mqEvent != null) {
            mqEvent.setUserRefId(getUserRefId(mqEvent.getUserId()));
        }
        return mqEvent;
    }

    @Override
    @UrlEncode
    @EnableEnumValueConvert(ConvertDirectionEnum.USER_CENTER)
    public GradeChangeApiEvent toApiMsg(GradeChangeEvent event) {
        GradeChangeApiEvent apiMsg = new GradeChangeApiEvent();
        apiMsg.setUserId(String.valueOf(event.getUserId()));
        apiMsg.setBeforeCardTypeId(String.valueOf(event.getBeforeCardTypeId()));
        apiMsg.setAfterCardTypeId(String.valueOf(event.getAfterCardTypeId()));
        //兼容openapi，0代表升级，1代表降级
        apiMsg.setChangeType(event.getChangeType() - 1);
        apiMsg.setChangeTime(event.getChangeTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
        apiMsg.setRemark(event.getRemark());
        apiMsg.setGradeChangeRuleId(event.getGradeChangeRuleId());
        apiMsg.setGradeChangeType(event.getGradeChangeType());
        apiMsg.setTriggerProjectId(event.getProjectId());
        apiMsg.setMessageSwitch(event.getMessageSwitch());
        apiMsg.setSendTime(event.getSendTime());
        apiMsg.setBusinessName(event.getBusinessName());
        apiMsg.setBusinessParameter(event.getBusinessParameter());
        apiMsg.setBusinessType(event.getBusinessType());
        return apiMsg;
    }
}
