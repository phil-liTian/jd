package com.jd.mallcoo.invoicecenter.api.core.client.mq;

import com.jd.mallcoo.invoicecenter.common.utils.ExptUtil;
import com.jd.mallcoo.invoicecenter.common.utils.JsonUtil;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.amqp.rabbit.core.RabbitAdmin;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

/**
 * @author : penghaiqing3
 * @date : 2023/11/3 16:28
 * @desc : rabbitmq 客户端
 */

@Component
public class RabbitMQClient {

    private final Logger logger = LoggerFactory.getLogger(RabbitMQClient.class);

    @Autowired
    private RabbitAdmin rabbitAdmin;


    public void sendMessage(String rout_key, Object message) {
       try {
           var msgBody = JsonUtil.obj2String(message);
           rabbitAdmin.getRabbitTemplate().convertAndSend("InvoiceCenter",rout_key,msgBody);
       }
       catch (Exception ex){
           logger.error("rabbitmq消息发送异常：" + ExptUtil.getStackTrace(ex));
       }
    }
}
