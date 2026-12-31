package com.jd.mallcoo.track.task.listener;

import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.track.task.dataapi.DataApiClient;
import com.jd.mallcoo.track.task.dataapi.DataApiEventFilter;
import com.jd.mallcoo.track.task.dataapi.DataApiRequest;
import org.apache.kafka.clients.consumer.ConsumerRecord;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.kafka.annotation.KafkaListener;
import org.springframework.stereotype.Component;

/**
 * 第三方埋点监听器，监听 Kafka 消息并推送到数据接入服务。
 * <p>负责处理第三方埋点数据的转换和推送。</p>
 */
@Component
public class ThirdPartyTrackListener {

    /**
     * 日志记录器
     */
    private final Logger logger = LoggerFactory.getLogger(ThirdPartyTrackListener.class);

    /**
     * 数据接入 API 客户端
     */
    private final DataApiClient dataApiClient;

    /**
     * DataApi 事件推送过滤器
     */
    private final DataApiEventFilter dataApiEventFilter;

    /**
     * 构造函数
     *
     * @param dataApiClient      数据接入 API 客户端
     * @param dataApiEventFilter DataApi 事件推送过滤器
     */
    public ThirdPartyTrackListener(DataApiClient dataApiClient, DataApiEventFilter dataApiEventFilter) {
        this.dataApiClient = dataApiClient;
        this.dataApiEventFilter = dataApiEventFilter;
    }

    /**
     * 监听第三方埋点消息
     *
     * @param record Kafka 消费记录
     */
    @KafkaListener(topics = "${spring.kafka.topic.track.third-party}", groupId = "${spring.kafka.consumer.group-id}")
    public void listen(ConsumerRecord<String, String> record) {
        var jsonString = record.value();
        try {
            var jsonObject = JSON.parseObject(jsonString);
            if (!jsonObject.containsKey("eventType") || !jsonObject.containsKey("mall_id")) {
                logger.warn("第三方埋点推送失败，未转化成事件类型或者未解析项目ID，原始消息：\n{}", jsonString);
                return;
            }

            // 按配置的事件类型黑名单跳过 DataApi 推送
            var mallId = jsonObject.getLong("mall_id");
            var eventType = jsonObject.getLong("eventType");
            if (dataApiEventFilter.shouldSkip(eventType)) {
                logger.debug("第三方埋点跳过 DataApi 推送，eventType={}，mall_id={}", eventType, mallId);
                return;
            }

            var dataApiRequest = new DataApiRequest();
            dataApiRequest.setBody(jsonString);

            // 将登录ID作为开发者ID，便于埋点圈选时检索
            dataApiRequest.setAppId(jsonObject.containsKey("login_id") ? jsonObject.getString("login_id") : "");
            dataApiRequest.setMallId(mallId);
            dataApiRequest.setEventType(eventType);
            var dataApiResponse = dataApiClient.importEvent(dataApiRequest);

            var requestJson = JsonUtil.serialize(dataApiRequest);
            var responseJson = JsonUtil.serialize(dataApiResponse);

            if (dataApiResponse.getCode() != 1) {
                logger.error("第三方埋点推送失败，请求内容：\n{} \n响应内容：\n{}", requestJson, responseJson);
                return;
            }

            logger.info("第三方埋点推送成功，请求内容：\n{} \n响应内容：\n{}", requestJson, responseJson);
        } catch (Exception ex) {
            logger.error("第三方埋点推送异常，原始消息：\n{}", jsonString, ex);
        }
    }
}
