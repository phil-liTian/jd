package com.jd.mallcoo.custom.core.service;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.core.annotation.Concurrent;
import org.aspectj.lang.ProceedingJoinPoint;
import org.aspectj.lang.annotation.Around;
import org.aspectj.lang.annotation.Aspect;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.annotation.Order;
import org.springframework.stereotype.Component;
import org.springframework.web.bind.annotation.RequestBody;

import java.util.Arrays;

@Aspect
@Component
@Order(20)
public class ServiceConcurrent {
    @Autowired
    protected RedisUtils redisUtils;

    @Around("@annotation(concurrent)")
    public Object concurrent(ProceedingJoinPoint pjp, Concurrent concurrent) throws Throwable {
        var reSource = concurrent.value();
        if (StrUtil.isEmpty(reSource)) {
            reSource = String.format("%s.%s", pjp.getSignature().getDeclaringTypeName(), pjp.getSignature().getName());
        }

        // 商场相关的资源
        var reSourceKey = "";
        var baseMallIdData = Arrays.stream(pjp.getArgs()).filter(x -> x instanceof BaseMallIDRequest).findAny();
        if (baseMallIdData.isPresent()) {
            var baseMallId = (BaseMallIDRequest) baseMallIdData.get();
            reSourceKey = String.format("_%d", baseMallId.getMallID());
        }

        // 商场用户的资源
        var baseUserIdData = Arrays.stream(pjp.getArgs()).filter(x -> x instanceof BaseUserIdRequest).findAny();
        if (baseUserIdData.isPresent()) {
            var baseUserId = (BaseUserIdRequest) baseUserIdData.get();
            reSourceKey += String.format("_%d", baseUserId.getUserId());
        }

        String key = String.format("Concurrent:%s_%s", reSource, reSourceKey);
        if (redisUtils.getLock(key, 1, concurrent.expireTime())) {
            try {
                return pjp.proceed();
            } finally {
                redisUtils.releaseLock(key);
            }
        }
        throw new BizException(0, "请求过于频繁");
    }
}
