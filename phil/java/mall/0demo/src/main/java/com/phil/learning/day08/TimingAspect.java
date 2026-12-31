package com.phil.learning.day08;

import org.aspectj.lang.ProceedingJoinPoint;
import org.aspectj.lang.annotation.Around;
import org.aspectj.lang.annotation.Aspect;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

@Aspect
@Component
public class TimingAspect {
    private static final Logger log = LoggerFactory.getLogger(TimingAspect.class);
    @Around("@annotation(marker)")
    public Object measure(ProceedingJoinPoint point, Log marker) throws Throwable {
        long start = System.nanoTime();
        try {
            // 断点：proceed 执行真实业务方法；可以观察进入和退出的顺序。
            return point.proceed();
        } finally {
            log.info("operation={} method={} durationMicros={}", marker.value(),
                    point.getSignature().toShortString(), (System.nanoTime() - start) / 1000);
        }
    }
}
