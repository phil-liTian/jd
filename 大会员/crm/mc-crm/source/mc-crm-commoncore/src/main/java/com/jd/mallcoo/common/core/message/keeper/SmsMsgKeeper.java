package com.jd.mallcoo.common.core.message.keeper;

import com.jd.mallcoo.common.core.config.AppConfig;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.message.api.SmsApiLocalMsg;
import com.jd.mallcoo.crm.message.api.SmsApiMsg;
import com.jd.mallcoo.crm.message.api.SmsApiSaasMsg;
import com.jd.mallcoo.crm.message.model.SmsMsg;
import com.jd.mallcoo.crm.message.mq.SmsMqMsg;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import javax.validation.constraints.NotNull;

/**
 * 短信验证码消息处理者。
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
@Component
public class SmsMsgKeeper extends AbstractMessageKeeper<SmsMsg, SmsMqMsg, SmsApiMsg> {

    @Autowired
    private AppConfig appConfig;

    @Override
    public MessageTypeEnum getMessageType() {
        return MessageTypeEnum.SMS_BIZ_MSG;
    }

    @Override
    public SmsMqMsg toMqMsg(SmsMsg msg) {
        return new SmsMqMsg();
    }

    @Override
    public SmsApiMsg toApiMsg(SmsMsg msg) {
        if (appConfig.isCloudDeploy()) {
            SmsApiSaasMsg saasMsg = new SmsApiSaasMsg();
            saasMsg.setProjectId(msg.getProjectId());
            saasMsg.setMobile(msg.getMobile());
            saasMsg.setMessage(msg.getContent());
            return saasMsg;
        }

        SmsApiLocalMsg localMsg = new SmsApiLocalMsg();
        localMsg.setMobile(msg.getMobile());
        localMsg.setContent(msg.getContent());

        return localMsg;
    }
}
