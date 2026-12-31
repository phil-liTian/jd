package com.jd.mallcoo.track.task.dataapi;

import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

import java.util.Arrays;
import java.util.Collections;
import java.util.Objects;
import java.util.Set;
import java.util.stream.Collectors;

/**
 * 数据接入事件过滤器，按配置的事件类型黑名单决定是否跳过 DataApi 推送。
 * <p>配置项为 {@code sdk.dataapi.skip-event-types}，逗号分隔的事件类型 ID；空配置表示不过滤。</p>
 */
@Component
public class DataApiEventFilter {

    /**
     * 日志记录器
     */
    private final Logger logger = LoggerFactory.getLogger(DataApiEventFilter.class);

    /**
     * 需要跳过推送的事件类型集合
     */
    private final Set<Long> skipEventTypes;

    /**
     * 构造函数
     *
     * @param skipEventTypesConfig 跳过推送的事件类型配置，逗号分隔
     */
    public DataApiEventFilter(@Value("${sdk.dataapi.skip-event-types:}") String skipEventTypesConfig) {
        this.skipEventTypes = parseSkipEventTypes(skipEventTypesConfig);
        logger.info("DataApi skip-event-types loaded: {}", this.skipEventTypes);
    }

    /**
     * 判断指定事件类型是否应跳过 DataApi 推送
     *
     * @param eventType 事件类型
     * @return true 表示跳过推送，false 表示正常推送
     */
    public boolean shouldSkip(Long eventType) {
        return eventType != null && skipEventTypes.contains(eventType);
    }

    /**
     * 获取已加载的跳过事件类型集合
     *
     * @return 不可变的事件类型集合
     */
    Set<Long> getSkipEventTypes() {
        return skipEventTypes;
    }

    /**
     * 解析跳过事件类型配置
     * <p>对每个逗号分隔项做 trim；空段忽略；非法数字记录告警后丢弃，不阻断启动。</p>
     *
     * @param skipEventTypesConfig 原始配置字符串
     * @return 解析后的事件类型集合，空配置返回空集合
     */
    private Set<Long> parseSkipEventTypes(String skipEventTypesConfig) {
        if (skipEventTypesConfig == null || skipEventTypesConfig.isBlank()) {
            return Collections.emptySet();
        }

        return Arrays.stream(skipEventTypesConfig.split(","))
                .map(String::trim)
                .filter(token -> !token.isEmpty())
                .map(this::parseEventType)
                .filter(Objects::nonNull)
                .collect(Collectors.toUnmodifiableSet());
    }

    /**
     * 解析单个事件类型配置项
     *
     * @param token 配置项
     * @return 解析成功返回事件类型，失败返回 null
     */
    private Long parseEventType(String token) {
        try {
            return Long.parseLong(token);
        } catch (NumberFormatException ex) {
            logger.warn("Ignore invalid sdk.dataapi.skip-event-types token: {}", token);
            return null;
        }
    }
}

