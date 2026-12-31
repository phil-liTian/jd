package com.jd.mallcoo.custom.core.service;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.core.annotation.Concurrent;
import com.jd.mallcoo.custom.core.annotation.Screening;
import com.jd.mallcoo.custom.core.client.custom.CustomExtConfigClient;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigRequest;
import org.aspectj.lang.ProceedingJoinPoint;
import org.aspectj.lang.annotation.Around;
import org.aspectj.lang.annotation.Aspect;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.annotation.Order;
import org.springframework.stereotype.Component;

import java.lang.reflect.Field;
import java.util.Arrays;
import java.util.Objects;

@Aspect
@Component
public class ServiceScreening {
    @Autowired
    protected RedisUtils redisUtils;
    @Autowired
    protected CustomExtConfigClient customExtConfigClient;

    @Around("@annotation(screening)")
    public Object concurrent(ProceedingJoinPoint pjp, Screening screening) throws Throwable {
        var mallid = 0L;
        for (Object arg : pjp.getArgs()) {
            var field = Arrays.stream(arg.getClass().getDeclaredFields()).filter(x -> x.getName().toLowerCase().equals("mallid")).findFirst();
            if (field.isPresent()) {
                mallid = (Long) field.get().get(arg);
            }
        }
        if (mallid == 0L) {
            throw new BizException(0, "mallid错误");
        }
        var cacheKey = String.format("%s.%s_%s,%d", pjp.getSignature().getDeclaringTypeName(), pjp.getSignature().getName(), screening.value(), mallid);
        var cache = redisUtils.get(cacheKey);
        if (cache == null) {
            String ScreeningVal = null;
            var configData = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(mallid, screening.value()));
            if (configData.getCode() == 1 && configData.getData() != null) {
                ScreeningVal = configData.getData().getConfigValue();
            }
            if (!Objects.equals(ScreeningVal, "1")) {
                redisUtils.set(cacheKey, 0, screening.cacheTime());
            } else {
                redisUtils.set(cacheKey, 1, screening.cacheTime());
            }
            cache = redisUtils.get(cacheKey);
        }
        if (cache.equals(0)) {
            throw new BizException(0, "当前商场无法调用该接口");
        }
        return pjp.proceed();
    }
}
