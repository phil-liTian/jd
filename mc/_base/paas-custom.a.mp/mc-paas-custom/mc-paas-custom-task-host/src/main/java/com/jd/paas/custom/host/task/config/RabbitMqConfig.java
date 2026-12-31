package com.jd.paas.custom.host.task.config;

import org.springframework.amqp.core.*;
import org.springframework.amqp.rabbit.connection.ConnectionFactory;
import org.springframework.amqp.rabbit.core.RabbitTemplate;
import org.springframework.amqp.support.converter.Jackson2JsonMessageConverter;
import org.springframework.amqp.support.converter.MessageConverter;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

import java.util.HashMap;
import java.util.Map;

/**
 * @Author penghaiqing3
 * @Date 2025/3/5 17:49
 * @Desc rabbitmq配置
 */
@Configuration
public class RabbitMqConfig {

    // 用户交换机名称
    @Value("${rabbitmq.user.exchange}")
    private String userExchange;

    // 用户消息路由键
    @Value("${rabbitmq.user.routing.key}")
    private String userRoutingKey;

    // 邀新消息队列名称
    @Value("${rabbitmq.invite.queue}")
    private String inviteQueue;

    @Value("${rabbitmq.student.opencard.queue}")
    private String studentOpenCardQueue;

    // 大悦城摩天轮报名的交换机名称
    @Value("${rabbitmq.auditing.exchange}")
    private String auditingExchange;

    // 大悦城摩天轮报名的路由键
    @Value("${rabbitmq.auditing.routing.key}")
    private String auditingRoutingKey;

    // 大悦城摩天轮报名的队列名称
    @Value("${rabbitmq.auditing.queue}")
    private String auditingQueue;

    // 大悦城摩天轮退单成功的交换机名称
    @Value("${rabbitmq.refund.exchange}")
    private String refundExchange;

    // 大悦城摩天轮退单成功的路由键
    @Value("${rabbitmq.refund.routing.key}")
    private String refundRoutingKey;

    // 大悦城摩天轮退单成功的队列名称
    @Value("${rabbitmq.refund.queue}")
    private String refundQueue;

    // 大悦城摩天轮报名成功的交换机名称
    @Value("${rabbitmq.activity.sign.exchange}")
    private String activitySignExchange;

    // 大悦城摩天轮报名成功的路由键
    @Value("${rabbitmq.activity.sign.routing.key}")
    private String activitySignRoutingKey;

    // 大悦城摩天轮报名成功的队列名称
    @Value("${rabbitmq.activity.sign.queue}")
    private String activitySignQueue;


    /**
     * 声明用户交换机
     */
    @Bean
    public DirectExchange userExchange() {
        return new DirectExchange(userExchange, true, false);
    }

    /**
     * 声明邀新队列
     */
    @Bean
    public Queue inviteQueue() {
        return QueueBuilder.durable(inviteQueue)
                .build();
    }

    /**
     * 将队列绑定到交换机
     */
    @Bean
    public Binding bindingInviteQueue() {
        return BindingBuilder.bind(inviteQueue())
                .to(customExchange())
                .with(studentVerifyRoutingKey);
    }

    @Value("${rabbitmq.paas.custom.exchange}")
    private String customExchange;

    @Value("${rabbitmq.paas.custom.student.verify.routing.key}")
    private String studentVerifyRoutingKey;

    @Bean
    public DirectExchange customExchange() {
        return new DirectExchange(customExchange, true, false);
    }



    @Bean
    public Queue studentOpenCardQueue() {
        return QueueBuilder.durable(studentOpenCardQueue)
                .build();
    }

    @Bean
    public Binding bindingStudentOpenCardQueue() {
        return BindingBuilder.bind(studentOpenCardQueue())
                .to(userExchange())
                .with(userRoutingKey);
    }

    // 配置大悦城摩天轮报名的交换机
    @Bean
    public DirectExchange auditingExchange() {
        return new DirectExchange(auditingExchange, true, false);
    }

    // 配置大悦城摩天轮报名的队列
    @Bean
    public Queue auditingQueueWithDLX() {
        Map<String, Object> args = new HashMap<>();
        args.put("x-dead-letter-exchange", "dead-letter-exchange");
        args.put("x-dead-letter-routing-key", "dead-letter-routing-key");
        return new Queue(auditingQueue, true, false, false, args);

    }

    // 将大悦城摩天轮报名的队列绑定到交换机
    @Bean
    public Binding bindingAuditingQueue() {
        return BindingBuilder.bind(auditingQueueWithDLX())
                .to(auditingExchange())
                .with(auditingRoutingKey);
    }

    // 配置大悦城摩天轮退单成功的交换机
    @Bean
    public DirectExchange refundExchange() {
        return new DirectExchange(refundExchange, true, false);
    }

    // 配置大悦城摩天轮退单成功的队列
    @Bean
    public Queue refundQueueWithDLX() {
        Map<String, Object> args = new HashMap<>();
        args.put("x-dead-letter-exchange", "dead-letter-exchange");
        args.put("x-dead-letter-routing-key", "dead-letter-routing-key");
        return new Queue(refundQueue, true, false, false, args);

    }

    // 将大悦城摩天轮退单成功的队列绑定到交换机
    @Bean
    public Binding bindingRefundQueue() {
        return BindingBuilder.bind(refundQueueWithDLX())
                .to(refundExchange())
                .with(refundRoutingKey);
    }

    // 配置大悦城摩天轮报名成功的交换机
    @Bean
    public DirectExchange activitySignExchange() {
        return new DirectExchange(activitySignExchange, true, false);
    }

    // 配置大悦城摩天轮报名成功的队列
    @Bean
    public Queue activitySignQueueWithDLX() {
        Map<String, Object> args = new HashMap<>();
        args.put("x-dead-letter-exchange", "dead-letter-exchange");
        args.put("x-dead-letter-routing-key", "dead-letter-routing-key");
        return new Queue(activitySignQueue, true, false, false, args);
    }

    // 将大悦城摩天轮报名成功的队列绑定到交换机
    @Bean
    public Binding bindingActivitySignQueue() {
        return BindingBuilder.bind(activitySignQueueWithDLX())
                .to(activitySignExchange())
                .with(activitySignRoutingKey);
    }

    /**
     * 配置消息转换器
     */
    @Bean
    public MessageConverter jsonMessageConverter() {
        return new Jackson2JsonMessageConverter();
    }

    /**
     * 配置RabbitTemplate
     */
    @Bean
    public RabbitTemplate rabbitTemplate(ConnectionFactory connectionFactory) {
        RabbitTemplate rabbitTemplate = new RabbitTemplate(connectionFactory);
        rabbitTemplate.setMessageConverter(jsonMessageConverter());
        return rabbitTemplate;
    }

    //region 邮件服务
    // 邮箱交换机名称
    @Value("${rabbitmq.mail.exchange}")
    private String mailExchange;

    // 微信交换机名称
    @Value("${rabbitmq.weixin.exchange}")
    private String weixinExchange;

    // 微信路由键
    @Value("${rabbitmq.weixin.routing.key}")
    private String weixinRoutingKey;

    // 微信授权队列名称
    @Value("${rabbitmq.invoicecenter.weixin.user.auth.queue}")
    private String weixinUserAuthQueue;

    // 用户消息路由键
    @Value("${rabbitmq.mail.routing.key}")
    private String mailRoutingKey;

    // 邀新消息队列名称
    @Value("${rabbitmq.invoicecenter.mail.send.notify.queue}")
    private String invoicecenterMailNotifyQueue;

    // 声明交换机
    @Bean
    public DirectExchange mailExchange() {
        return new DirectExchange(mailExchange);
    }

    // 声明队列
    @Bean
    public Queue invoicecenterMailNotifyQueue() {
        return new Queue(invoicecenterMailNotifyQueue, true);
    }

    // 绑定队列到交换机
    @Bean
    public Binding bindingMailNotifyQueue() {
        return BindingBuilder
                .bind(invoicecenterMailNotifyQueue())
                .to(mailExchange())
                .with(mailRoutingKey);
    }

    //endregion

    //region 微信授权
    // 声明微信交换机
    @Bean
    public DirectExchange weixinExchange() {
        return new DirectExchange(weixinExchange);
    }

    // 声明微信授权队列
    @Bean
    public Queue weixinUserAuthQueue() {
        return new Queue(weixinUserAuthQueue, true);
    }

    // 绑定微信授权队列到交换机
    @Bean
    public Binding bindingWeixinUserAuthQueue() {
        return BindingBuilder
                .bind(weixinUserAuthQueue())
                .to(weixinExchange())
                .with(weixinRoutingKey);
    }
    //endregion
}
