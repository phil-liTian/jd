package com.jd.mallcoo.custom.mpcore.service;

import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.scheduling.annotation.Async;
import org.springframework.stereotype.Service;

/**
 * @author liuxiaoqing45
 * @date 2022-01-20
 */
@Service
public class AsyncService {
    private static final Logger logger = LoggerFactory.getLogger(AsyncService.class);

    @Async
    public void asyncDo(AsyncMethod method) {
        try {
            method.result();
        } catch (Exception e) {
            logger.warn("异步执行函数异常：" + e.getMessage());
        }
    }
}
