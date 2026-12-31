package com.jd.mallcoo.task.core.rabbitmq;

import com.jd.mallcoo.task.core.service.UploadUseState.UploadCouponUseStateService;
import com.rabbitmq.client.Channel;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.amqp.core.Message;
import org.springframework.amqp.rabbit.listener.api.ChannelAwareBatchMessageListener;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.text.MessageFormat;
import java.util.List;

/**
 * 券状态变更队列监听
 *
 * @author yuanchengman
 * @date 2022-06-02
 */
@Component
public class CardVoucherUseStateListener implements ChannelAwareBatchMessageListener {
    private final Logger logger = LoggerFactory.getLogger(getClass());

    @Autowired
    private UploadCouponUseStateService uploadCouponUseStateService;

    @Override
    public void onMessage(Message message, Channel channel) {
        try {
            uploadCouponUseStateService.uploadCardVoucherUseState(new String(message.getBody()));
        } catch (Exception e) {
            logger.error(MessageFormat.format("当前消息处理出现异常,消息内容:{0},异常信息:{1}", new String(message.getBody()), e.getMessage()));
        } finally {
            try {
                //消息的标识，false只确认当前一个消息收到，true确认所有consumer获得的消息
                channel.basicAck(message.getMessageProperties().getDeliveryTag(), false);
            } catch (Exception e) {
                logger.error("Ack消息异常", e.getMessage());
            }
        }
    }

    @Override
    public void onMessageBatch(List<Message> messages, Channel channel) {
        messages.forEach(t -> this.onMessage(t, channel));
    }
}
