package com.jd.mallcoo.common.core.message.runner;

import com.github.rholder.retry.*;
import com.jd.mallcoo.crm.enums.MessageSendTypeEnum;

import java.util.Objects;
import java.util.concurrent.Callable;
import java.util.concurrent.ExecutionException;
import java.util.concurrent.TimeUnit;
import java.util.function.Supplier;

/**
 * @author yuanchengman
 * @date 2021-08-05
 */
public abstract class AbstractApiMessageRunner extends AbstractMessageRunner {
    @Override
    public MessageSendTypeEnum getSendType() {
        return MessageSendTypeEnum.API;
    }

    public void doWithRetry(Supplier<Boolean> supplier) throws ExecutionException, RetryException {
        Retryer<Boolean> retryer = buildRetryer();
        Callable<Boolean> callable = buildCallable(supplier);
        retryer.call(callable);
    }

    private Callable<Boolean> buildCallable(Supplier<Boolean> supplier) {
        Callable<Boolean> callable = new Callable<>() {
            @Override
            public Boolean call() {
                return supplier.get();
            }
        };

        return callable;
    }

    private Retryer<Boolean> buildRetryer() {
        //至少调用一次
        int attempt = 2;

        Retryer<Boolean> retryer = RetryerBuilder.<Boolean>newBuilder()
                .retryIfException()
                .retryIfResult(t -> t)
                .retryIfRuntimeException()
                .retryIfExceptionOfType(Exception.class)
                .retryIfException(throwable -> Objects.equals(throwable, new Exception()))
                //等待策略：每次请求间隔1s
                .withWaitStrategy(WaitStrategies.fixedWait(2, TimeUnit.SECONDS))
                //停止策略 : 尝试请求N次
                .withStopStrategy(StopStrategies.stopAfterAttempt(attempt))
                .build();

        return retryer;
    }
}
