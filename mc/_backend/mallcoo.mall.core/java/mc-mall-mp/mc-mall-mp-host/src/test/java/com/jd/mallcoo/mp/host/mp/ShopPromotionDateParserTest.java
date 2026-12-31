package com.jd.mallcoo.mp.host.mp;

import com.jd.mallcoo.mp.host.mp.util.ShopPromotionDateParser;
import org.junit.jupiter.api.Test;

import java.time.LocalDateTime;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertNull;
import static org.junit.jupiter.api.Assertions.assertThrows;

public class ShopPromotionDateParserTest {

    @Test
    public void 解析Excel日期序列号及小数时间() {
        assertEquals(LocalDateTime.of(2024, 1, 1, 0, 0), ShopPromotionDateParser.parse("45292"));
        assertEquals(LocalDateTime.of(2024, 1, 1, 12, 0), ShopPromotionDateParser.parse("45292.5"));
        assertEquals(LocalDateTime.of(1899, 12, 30, 12, 0), ShopPromotionDateParser.parse("-0.5"));
        assertEquals(LocalDateTime.of(1899, 12, 29, 12, 0), ShopPromotionDateParser.parse("-1.5"));
    }

    @Test
    public void 解析常见日期文本() {
        LocalDateTime expected = LocalDateTime.of(2026, 10, 9, 18, 30);
        assertEquals(expected, ShopPromotionDateParser.parse("2026/10/09 18:30:00"));
        assertEquals(expected, ShopPromotionDateParser.parse("2026-10-09 18:30:00"));
        assertEquals(expected, ShopPromotionDateParser.parse("2026-10-09T18:30:00"));
        assertEquals(expected, ShopPromotionDateParser.parse("2026/10/9 18:30"));
        assertEquals(LocalDateTime.of(2026, 10, 9, 0, 0), ShopPromotionDateParser.parse("2026-10-09"));
    }

    @Test
    public void 空值与非法日期() {
        assertNull(ShopPromotionDateParser.parse(null));
        assertNull(ShopPromotionDateParser.parse("  "));
        assertThrows(IllegalArgumentException.class, () -> ShopPromotionDateParser.parse("2026-02-30 12:00:00"));
        assertThrows(IllegalArgumentException.class, () -> ShopPromotionDateParser.parse("不是日期"));
        assertThrows(IllegalArgumentException.class, () -> ShopPromotionDateParser.parse("20261009"));
    }
}
