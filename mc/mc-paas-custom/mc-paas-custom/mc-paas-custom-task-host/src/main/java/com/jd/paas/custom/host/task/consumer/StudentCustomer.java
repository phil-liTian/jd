package com.jd.paas.custom.host.task.consumer;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.paas.custom.common.utils.McHttpUtil;
import com.jd.paas.custom.host.task.advice.GlobalExceptionHandler;
import com.jd.paas.custom.task.core.dto.OpenCardNotifyDto;
import com.jd.paas.custom.task.core.service.StudentService;
import com.rabbitmq.client.Channel;
import lombok.extern.slf4j.Slf4j;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.amqp.core.Message;
import org.springframework.amqp.rabbit.annotation.RabbitListener;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

import java.io.IOException;
import java.nio.charset.StandardCharsets;

/**
 * @Author penghaiqing3
 * @Date 2025/3/5 17:49
 * @Desc 学生认证用户开绑卡事件
 */
@Component
public class StudentCustomer {

    private static final Logger logger = LoggerFactory.getLogger(StudentCustomer.class);
    @Autowired
    private StudentService studentService;

    /**
     * 处理开卡消息
     * @param message 消息内容
     */
    @RabbitListener(queues = "${rabbitmq.student.opencard.queue}", concurrency = "2-5")
    public void processStudentMessage(Message message,Channel channel) {
        try {
            // 获取消息内容
            String content = new String(message.getBody(), StandardCharsets.UTF_8);
            logger.info("收到注册消息: {}", content);
            OpenCardNotifyDto openCardNotifyDto = JsonUtil.parseObject(content, OpenCardNotifyDto.class);
            studentService.updateMemberInfo(openCardNotifyDto);
        } catch (Exception e) {
            logger.error("处理开卡消息失败", e);
        }
        finally {
            try {
                channel.basicAck(message.getMessageProperties().getDeliveryTag(), false);
            } catch (IOException e) {
                logger.error("ack-student", e);
            }
        }
    }
}


