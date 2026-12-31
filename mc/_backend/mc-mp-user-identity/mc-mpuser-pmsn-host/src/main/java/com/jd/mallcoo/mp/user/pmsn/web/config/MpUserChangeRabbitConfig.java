package com.jd.mallcoo.mp.user.pmsn.web.config;

import org.springframework.amqp.core.*;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

@Configuration
public class MpUserChangeRabbitConfig {

    private static final String USER_EXCHANGE = "mpuser.service.change";
    private static final String USER_CHANGE_ROUTING_KEY = "mpuser.change";
    // 队列名称自行按需调整

    /**
     * 直连交换机
     */
    @Bean("userDirectExchange")
    public DirectExchange userDirectExchange() {
        return new DirectExchange(USER_EXCHANGE, true, false);
    }
}
