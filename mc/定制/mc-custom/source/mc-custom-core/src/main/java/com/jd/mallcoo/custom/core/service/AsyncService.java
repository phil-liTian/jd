package com.jd.mallcoo.custom.core.service;

import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

import org.springframework.scheduling.annotation.Async;
import org.springframework.stereotype.Service;

@Service
public class AsyncService {
    private static final Logger logger = LoggerFactory.getLogger(AsyncService.class);

    @Async
    public void asyncDo(AsyncMothod method) {
        try {
            method.result();
        } catch (Exception e) {
            logger.warn("异步执行函数异常：" + getStackTrace(e));
        }
    }

    private static String getStackTrace(Throwable e) {
        StringBuilder sb = new StringBuilder();
        StackTraceElement[] stackArray = e.getStackTrace();
        for (int i = 0; i < stackArray.length; i++) {
            StackTraceElement element = stackArray[i];
            sb.append(element.toString() + " ");
        }
        return sb.toString();
    }
}
