package com.jd.mallcoo.task.core.rabbitmq;

import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.amqp.core.AcknowledgeMode;
import org.springframework.amqp.rabbit.connection.CachingConnectionFactory;
import org.springframework.amqp.rabbit.connection.ConnectionFactory;
import org.springframework.amqp.rabbit.core.RabbitAdmin;
import org.springframework.amqp.rabbit.listener.SimpleMessageListenerContainer;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.boot.autoconfigure.condition.ConditionalOnBean;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.context.annotation.Primary;

import java.io.IOException;
import java.security.KeyManagementException;
import java.security.NoSuchAlgorithmException;

/**
 * @author yuanchengman
 * @date 2022-06-02
 */
@Configuration
public class RabbitMqFactory {
    private final Logger logger = LoggerFactory.getLogger(getClass());

    @Value("${rabbitmq.rabbitMqUploadCardVoucherUseStateQueue}")
    private String queueName;

    @Autowired
    private CardVoucherUseStateListener cardVoucherUseStateListener;

    @Bean(name = "connectionFactory")
    @Primary
    public ConnectionFactory connectionFactory(
            @Value("${spring.rabbitmq.host}") String host,
            @Value("${spring.rabbitmq.port}") int port,
            @Value("${spring.rabbitmq.username}") String username,
            @Value("${spring.rabbitmq.password}") String password,
            @Value("${spring.rabbitmq.virtual-host}") String virtualHost) throws NoSuchAlgorithmException, KeyManagementException {
        CachingConnectionFactory connectionFactory = new CachingConnectionFactory();
        connectionFactory.setHost(host);
        connectionFactory.setPort(port);
        connectionFactory.setUsername(username);
        connectionFactory.setPassword(password);
        connectionFactory.setVirtualHost(virtualHost);
        return connectionFactory;
    }

    @Bean
    public RabbitAdmin rabbitAdmin(ConnectionFactory connectionFactory) {
        RabbitAdmin rabbitAdmin = new RabbitAdmin(connectionFactory);
        //用RabbitAdmin一定要配置这个，spring加载的是后就会加载这个类================特别重要
        rabbitAdmin.setAutoStartup(true);
        return rabbitAdmin;
    }

    /**
     * 监听容器
     * *
     */
    @Bean(name = "listenerContainer")
    @ConditionalOnBean(name = "connectionFactory")
    public SimpleMessageListenerContainer listenerContainer(@Qualifier("connectionFactory") ConnectionFactory connectionFactory,
                                                            @Qualifier("rabbitAdmin") RabbitAdmin rabbitAdmin) {
        if (rabbitAdmin.getQueueProperties(queueName) == null) {
            try {
                connectionFactory.createConnection().createChannel(false).queueDeclare(queueName, true, false, false, null);
            } catch (IOException exception) {
                logger.error("队列创建失败");
            }
        }

        SimpleMessageListenerContainer container = new SimpleMessageListenerContainer(connectionFactory);
        //设置监听队列名
        container.setQueueNames(queueName);
        container.setExposeListenerChannel(true);
        //设置每个批次可以读到的最大数量
        container.setBatchSize(1);
        //设置每个消费者获取的最大的消息数量
        container.setPrefetchCount(1);
        container.setDeBatchingEnabled(false);
        //并发消费者个数
        container.setConcurrentConsumers(5);
        //最大并发消费者个数
        container.setMaxConcurrentConsumers(10);
        //设置确认模式为手工确认
        container.setAcknowledgeMode(AcknowledgeMode.MANUAL);
        container.setMessageListener(cardVoucherUseStateListener);
        return container;
    }
}
