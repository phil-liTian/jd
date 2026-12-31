package com.jd.mallcoo.track.task.dataapi;

import org.junit.jupiter.api.Test;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertFalse;
import static org.junit.jupiter.api.Assertions.assertTrue;

/**
 * {@link DataApiEventFilter} 单元测试。
 */
class DataApiEventFilterTest {

    /**
     * 配置中的事件类型应跳过推送
     */
    @Test
    void shouldSkipConfiguredEventTypes() {
        var filter = new DataApiEventFilter("606003,606203,606101,606105,606000");

        assertTrue(filter.shouldSkip(606003L));
        assertTrue(filter.shouldSkip(606203L));
        assertTrue(filter.shouldSkip(606101L));
        assertTrue(filter.shouldSkip(606105L));
        assertTrue(filter.shouldSkip(606000L));
    }

    /**
     * 未配置的事件类型不应跳过推送
     */
    @Test
    void shouldNotSkipUnconfiguredEventTypes() {
        var filter = new DataApiEventFilter("606003,606203,606101,606105,606000");

        assertFalse(filter.shouldSkip(606001L));
        assertFalse(filter.shouldSkip(null));
    }

    /**
     * 空配置表示不过滤，全部正常推送
     */
    @Test
    void emptyConfigShouldPushAll() {
        assertTrue(new DataApiEventFilter("").getSkipEventTypes().isEmpty());
        assertTrue(new DataApiEventFilter("   ").getSkipEventTypes().isEmpty());
        assertTrue(new DataApiEventFilter(null).getSkipEventTypes().isEmpty());
        assertFalse(new DataApiEventFilter("").shouldSkip(606003L));
    }

    /**
     * 非法配置项应被丢弃，不影响合法项
     */
    @Test
    void invalidTokensAreDropped() {
        var filter = new DataApiEventFilter("606003, abc, ,606203,12.3");

        assertTrue(filter.shouldSkip(606003L));
        assertTrue(filter.shouldSkip(606203L));
        assertFalse(filter.shouldSkip(12L));
        assertEquals(2, filter.getSkipEventTypes().size());
    }
}
