package com.phil.learning.day13;

import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

@Component
public class LoggingWelcomeNotifier implements WelcomeNotifier {
    private static final Logger log = LoggerFactory.getLogger(LoggingWelcomeNotifier.class);
    public void notifyUser(long id, String username) {
        // 学习工程用日志模拟外部通知，避免打印完整邮箱等个人信息。
        log.info("欢迎通知 userId={}", id);
    }
}
