package com.jd.mallcoo.track.service.sender;

import com.jd.mallcoo.track.common.kafka.TrackKafkaProducer;
import com.jd.mallcoo.track.common.kafka.TrackTopicConfig;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Service;

/**
 * Kafka 消息发送服务实现类，负责通过 Kafka 发送各类埋点数据。
 * <p>实现 ISendMsgService 接口，提供页面、事件、页面访问、第三方埋点等消息发送功能。</p>
 */
@Service
public class KafkaSendService implements ISendMsgService {
    private final Logger logger = LoggerFactory.getLogger(KafkaSendService.class);
    private final TrackTopicConfig topicConfig;
    private final TrackKafkaProducer kafkaProducer;

    /**
     * 构造函数
     *
     * @param topicConfig Kafka 主题配置
     * @param kafkaProducer Kafka 消息生产者
     */
    public KafkaSendService(TrackTopicConfig topicConfig, TrackKafkaProducer kafkaProducer) {
        this.topicConfig = topicConfig;
        this.kafkaProducer = kafkaProducer;
    }

    /**
     * 发送页面埋点日志到 Kafka
     *
     * @param json 页面埋点数据的 JSON 字符串
     */
    @Override
    public void sendPageLog(String json) {
        kafkaProducer.sendMsg(json, topicConfig.getPage());
    }

    /**
     * 发送事件埋点日志到 Kafka
     *
     * @param json 事件埋点数据的 JSON 字符串
     */
    @Override
    public void sendEventLog(String json) {
        kafkaProducer.sendMsg(json, topicConfig.getEvent());
    }

    /**
     * 发送页面访问埋点日志到 Kafka
     *
     * @param json 页面访问埋点数据的 JSON 字符串
     */
    @Override
    public void sendPageVisitLog(String json) {
        kafkaProducer.sendMsg(json, topicConfig.getVisit());
    }

    /**
     * 发送第三方埋点日志到 Kafka
     *
     * @param json 第三方埋点数据的 JSON 字符串
     */
    @Override
    public void sendThirdPartyLog(String json) {
        kafkaProducer.sendMsg(json, topicConfig.getThirdParty());
        logger.info("第三方埋点推送成功，队列内容：\n{}", json);
    }

    /**
     * 发送第三方埋点原始数据到 Kafka
     *
     * @param body 第三方埋点原始请求体
     */
    @Override
    public void sendThirdPartyLogOrigin(String body) {
        kafkaProducer.sendMsg(body, topicConfig.getThirdPartyOrigin());
    }
}
