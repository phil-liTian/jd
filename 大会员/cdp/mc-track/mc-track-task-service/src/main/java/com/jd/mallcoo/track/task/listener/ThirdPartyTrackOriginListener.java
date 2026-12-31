package com.jd.mallcoo.track.task.listener;

import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.JSONObject;
import com.jd.mallcoo.framework.utils.UrlUtil;
import com.jd.mallcoo.track.service.mapper.ThirdPartyMapper;
import com.jd.mallcoo.track.service.sender.ISendMsgService;
import org.apache.commons.lang3.StringUtils;
import org.apache.commons.lang3.tuple.Pair;
import org.apache.kafka.clients.consumer.ConsumerRecord;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.kafka.annotation.KafkaListener;
import org.springframework.stereotype.Component;

import java.io.ByteArrayInputStream;
import java.io.IOException;
import java.nio.charset.StandardCharsets;
import java.util.Arrays;
import java.util.Base64;
import java.util.HashMap;
import java.util.zip.GZIPInputStream;

/**
 * 第三方埋点原始数据监听器，监听 Kafka 消息并处理原始埋点数据。
 * <p>负责解析、解压、映射第三方埋点数据并发送到消息服务。</p>
 */
@Component
public class ThirdPartyTrackOriginListener {

    /**
     * 日志记录器
     */
    private final Logger logger = LoggerFactory.getLogger(ThirdPartyTrackOriginListener.class);

    /**
     * 消息发送服务
     */
    private final ISendMsgService sendMsgService;

    /**
     * 第三方数据映射器
     */
    private final ThirdPartyMapper thirdPartyMapper;

    /**
     * 构造函数
     *
     * @param sendMsgService 消息发送服务
     * @param thirdPartyMapper 第三方数据映射器
     */
    public ThirdPartyTrackOriginListener(ISendMsgService sendMsgService, ThirdPartyMapper thirdPartyMapper) {
        this.sendMsgService = sendMsgService;
        this.thirdPartyMapper = thirdPartyMapper;
    }

    /**
     * 监听第三方埋点原始数据消息
     *
     * @param record Kafka 消费记录
     */
    @KafkaListener(topics = "${spring.kafka.topic.track.third-party-origin}", groupId = "${spring.kafka.consumer.group-id}")
    public void listen(ConsumerRecord<String, String> record) {
        var body = record.value();
        try {
            var decodedBody = UrlUtil.urlDecode(body);
            var gzip = getValueFromQueryString(decodedBody, "gzip");
            var data = getValueFromQueryString(decodedBody, "data");
            if (StringUtils.isNotBlank(data)) {
                var jsonBytes = Base64.getDecoder().decode(data.getBytes(StandardCharsets.UTF_8));
                var jsonObject = JSON.parseObject(new String((gzipDecodeWhen(jsonBytes, "1".equals(gzip))), StandardCharsets.UTF_8));
                var mappedJson = thirdPartyMapper.mapJSONObject(jsonObject, "sensorsdata");
                sendMsgService.sendThirdPartyLog(mappedJson.toJSONString());
                return;
            }

            var dataList = getValueFromQueryString(decodedBody, "data_list");
            if (StringUtils.isNotBlank(dataList)) {
                var jsonBytes = Base64.getDecoder().decode(dataList.getBytes(StandardCharsets.UTF_8));
                var jsonArray = JSON.parseArray(new String((gzipDecodeWhen(jsonBytes, "1".equals(gzip))), StandardCharsets.UTF_8));
                var mappedArray = thirdPartyMapper.mapJSONArray(jsonArray, "sensorsdata");
                for (var mappedJson : mappedArray) {
                    // thirdPartyMapper.mapJSONArray解析失败时，mappedJson为null，不影响其他条目的解析
                    if (mappedJson == null)
                        continue;

                    sendMsgService.sendThirdPartyLog(((JSONObject) mappedJson).toJSONString());
                }
                return;
            }

            logger.warn("第三方埋点参数解析失败，没有data,data_list键值，body：\n{}", body);
            logger.warn("第三方埋点参数解析失败，没有data,data_list键值，decodedBody：\n{}", decodedBody);
        } catch (Exception ex) {
            logger.error("第三方埋点参数解析异常，body：\n{}", body, ex);
        }
    }

    /**
     * 满足条件时进行 gzip 解压
     *
     * @param data 待解压的数据
     * @param when 判断是否满足条件
     * @return 解压后的数据
     * @throws IOException IO 异常
     */
    private byte[] gzipDecodeWhen(byte[] data, Boolean when) throws IOException {
        if (!when)
            return data;

        var byteStream = new ByteArrayInputStream(data);
        return new GZIPInputStream(byteStream).readAllBytes();
    }

    /**
     * 解析 URL 参数，根据参数键获取参数值
     *
     * @param queryString URL 参数字符串
     * @param key         参数键
     * @return 参数值
     */
    private String getValueFromQueryString(String queryString, String key) {
        if (StringUtils.isBlank(queryString))
            return null;

        var kvMap = Arrays.stream(queryString.split("&")).map(x -> {
            var kv = x.split("=", 2);
            return Pair.of(kv[0], kv.length == 2 ? kv[1] : null);
        }).collect(
                HashMap<String, String>::new,
                (map, pair) -> map.put(pair.getLeft(), pair.getRight()),
                HashMap::putAll
        );

        return kvMap.getOrDefault(key, null);
    }
}
