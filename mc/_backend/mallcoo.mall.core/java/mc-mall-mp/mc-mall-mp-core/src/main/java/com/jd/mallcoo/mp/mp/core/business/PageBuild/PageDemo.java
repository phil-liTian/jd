package com.jd.mallcoo.mp.mp.core.business.PageBuild;

import lombok.extern.slf4j.Slf4j;
import org.springframework.stereotype.Component;

import java.util.concurrent.CompletableFuture;

/**
 * 页面演示类
 * TODO: 需要实现完整的业务逻辑
 */
@Slf4j
@Component
public class PageDemo {

    /**
     * 测试2
     */
    public CompletableFuture<Void> test2(String name) {
        // TODO: 实现测试2逻辑
        throw new UnsupportedOperationException("TODO: 需要实现测试2逻辑");
    }

    /**
     * 测试2（默认名称）
     */
    public CompletableFuture<Void> test2() {
        return test2("page1");
    }

    /**
     * 测试
     */
    public CompletableFuture<Void> test() {
        // TODO: 实现测试逻辑
        throw new UnsupportedOperationException("TODO: 需要实现测试逻辑");
    }
}
