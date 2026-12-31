package com.jdd.mallcoo.risk.control.mp.web;

import org.junit.Test;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

/**
 * @author yuanchengman
 * @date 2021-01-25
 */
public class LogTest extends AbstractControllerTest {
    private static final Logger LOGGER = LoggerFactory.getLogger(LogTest.class);

    @Test
    public void test1() {
        int i = 0;
        String content = "一二三四五六七八九十";
        StringBuilder sb = new StringBuilder();
        for (int a = 0; a < 2; a++) {
            sb.append(content);
        }
        String s = sb.toString();
        while (i < 10) {
            i++;
            LOGGER.info(s);
        }
    }
}
