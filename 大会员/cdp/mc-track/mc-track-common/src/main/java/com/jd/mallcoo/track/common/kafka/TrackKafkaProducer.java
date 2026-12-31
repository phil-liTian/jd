package com.jd.mallcoo.track.common.kafka;

import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.kafka.core.KafkaTemplate;
import org.springframework.kafka.support.SendResult;
import org.springframework.stereotype.Component;
import org.springframework.util.concurrent.ListenableFuture;
import org.springframework.util.concurrent.ListenableFutureCallback;

/**
 * Kafka 消息生产者，负责向 Kafka 发送埋点消息。
 * <p>提供异步发送功能，并处理发送结果回调。</p>
 */
@Component
public class TrackKafkaProducer {

    /**
     * 日志记录器
     */
    private static final Logger logger = LoggerFactory.getLogger(TrackKafkaProducer.class);

    /**
     * Kafka 模板
     */
    @Autowired
    private KafkaTemplate<String, String> kafkaTemplate;

    /**
     * 发送消息到指定主题
     *
     * @param msg  消息内容
     * @param topic Kafka 主题名称
     */
    public void sendMsg(String msg, String topic) {
        try {
            ListenableFuture<SendResult<String, String>> future = this.kafkaTemplate.send(topic, msg);
            future.addCallback(new ListenableFutureCallback<SendResult<String, String>>() {
                public void onFailure(Throwable ex) {
                    TrackKafkaProducer.logger.error(ex.getMessage(), ex);
                }

                public void onSuccess(SendResult<String, String> result) {
                }
            });
        } catch (Exception var4) {
            logger.error("KafkaProducerMsgErr", var4);
        }
    }
}
