package com.jd.mallcoo.custom.common.utils.mqconfig;

import com.jd.mallcoo.custom.common.utils.JsonUtil;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.amqp.rabbit.core.RabbitAdmin;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

@Component
public class MqMessageUtil {
    private final Logger logger = LoggerFactory.getLogger(getClass());
    @Autowired
    private RabbitAdmin rabbitAdmin;

    @Value("${custom.Notify.exchange.name}")
    private String smartVendjoinNotifyExchange;

    public void sendMessage(String rout_key, Object message) {
        var msgBody = JsonUtil.obj2String(message);
        rabbitAdmin.getRabbitTemplate().convertAndSend(smartVendjoinNotifyExchange,rout_key,msgBody);
    }
}
