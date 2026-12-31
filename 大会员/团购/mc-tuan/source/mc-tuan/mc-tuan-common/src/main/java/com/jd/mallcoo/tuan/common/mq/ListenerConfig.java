package com.jd.mallcoo.tuan.common.mq;

import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.amqp.rabbit.config.SimpleRabbitListenerContainerFactory;
import org.springframework.amqp.rabbit.connection.ConnectionFactory;
import org.springframework.amqp.rabbit.core.RabbitAdmin;
import org.springframework.amqp.rabbit.listener.RabbitListenerContainerFactory;
import org.springframework.boot.autoconfigure.amqp.RabbitProperties;
import org.springframework.boot.autoconfigure.condition.ConditionalOnMissingBean;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

/**
 * @author zhuanzhiwu
 */
@Configuration
public class ListenerConfig {
    private final Logger logger = LoggerFactory.getLogger(getClass());
    @Bean
    @ConditionalOnMissingBean(name = "rabbitListenerContainerFactory")
    public RabbitListenerContainerFactory<?> rabbitListenerContainerFactory(ConnectionFactory connectionFactory, RabbitProperties config){
        SimpleRabbitListenerContainerFactory factory = new SimpleRabbitListenerContainerFactory();
        factory.setConnectionFactory(connectionFactory);
        factory.setAfterReceivePostProcessors(message -> {
            logger.info("queue:{},message:{}",message.getMessageProperties().getConsumerQueue(),new String(message.getBody()));
            var traceId= message.getMessageProperties().getHeader("traceId");
            MyThreadLocalHelper.set("traceId",traceId);
            return message;
        });
        return factory;
    }

    @Bean
    public RabbitAdmin rabbitAdmin(ConnectionFactory connectionFactory) {
        return new RabbitAdmin(connectionFactory);
    }
}
