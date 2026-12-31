package com.jd.mallcoo.track.common.kafka;

import org.apache.kafka.common.serialization.StringSerializer;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.kafka.core.DefaultKafkaProducerFactory;
import org.springframework.kafka.core.KafkaTemplate;

import java.util.HashMap;
import java.util.Map;

/**
 * Kafka 配置类，配置 Kafka 生产者相关参数。
 * <p>包括服务器地址、重试次数、批量大小等配置。</p>
 */
@Configuration
public class TrackKafkaConfig {

    /**
     * Kafka 服务器地址
     */
    @Value("${spring.kafka.bootstrap-servers}")
    private String servers;

    /**
     * 最大请求大小，默认 1MB
     */
    @Value("${track.kafka.max.request.size:1048576}")
    private int maxRequestSize;

    /**
     * 构造函数
     */
    public TrackKafkaConfig() {
    }

    /**
     * 创建 Kafka 模板 Bean
     *
     * @return Kafka 模板实例
     */
    @Bean
    public KafkaTemplate<String, String> kafkaTemplate() {
        Map<String, Object> props = new HashMap();
        props.put("bootstrap.servers", this.servers);
        props.put("retries", 0);
        props.put("batch.size", 65536);
        props.put("linger.ms", 200);
        props.put("acks", "0");
        props.put("max.request.size", this.maxRequestSize);
        props.put("key.serializer", StringSerializer.class);
        props.put("value.serializer", StringSerializer.class);
        var producerFactory = new DefaultKafkaProducerFactory(props);
        return new KafkaTemplate(producerFactory);
    }
}