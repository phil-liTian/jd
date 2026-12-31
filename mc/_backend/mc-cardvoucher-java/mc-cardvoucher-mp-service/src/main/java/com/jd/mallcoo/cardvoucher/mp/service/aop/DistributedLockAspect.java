package com.jd.mallcoo.cardvoucher.mp.service.aop;

import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
import com.jd.mallcoo.cardvoucher.mp.service.redis.CardVoucherRuleRedis;
import org.aspectj.lang.ProceedingJoinPoint;
import org.aspectj.lang.annotation.Around;
import org.aspectj.lang.annotation.Aspect;
import org.aspectj.lang.reflect.MethodSignature;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.DefaultParameterNameDiscoverer;
import org.springframework.core.ParameterNameDiscoverer;
import org.springframework.expression.EvaluationContext;
import org.springframework.expression.Expression;
import org.springframework.expression.ExpressionParser;
import org.springframework.expression.spel.standard.SpelExpressionParser;
import org.springframework.expression.spel.support.StandardEvaluationContext;
import org.springframework.stereotype.Component;

import java.lang.reflect.Method;

/**
 * {@link DistributedLock} 切面，在方法执行前后加/解锁。
 * <p>
 * 锁 key 格式：{@code {prefix}{spelResult}}，如 {@code Rule_Modify_KMPV20240101}
 */
@Aspect
@Component
public class DistributedLockAspect {

    @Autowired
    private CardVoucherRuleRedis cvrRedis;

    private static final ExpressionParser SPEL_PARSER = new SpelExpressionParser();
    private static final ParameterNameDiscoverer PARAM_NAME_DISCOVERER = new DefaultParameterNameDiscoverer();

    @Around("@annotation(lock)")
    public Object around(ProceedingJoinPoint joinPoint, DistributedLock lock) throws Throwable {
        String lockKey = resolveKey(lock, joinPoint);
        if (lockKey == null) {
            return joinPoint.proceed();
        }
        if (!cvrRedis.tryLockByRawKey(lockKey)) {
            return BizResultUtil.fail(lock.failMessage());
        }
        try {
            return joinPoint.proceed();
        } finally {
            cvrRedis.unlockByRawKey(lockKey);
        }
    }

    private String resolveKey(DistributedLock lock, ProceedingJoinPoint joinPoint) {
        MethodSignature signature = (MethodSignature) joinPoint.getSignature();
        Method method = signature.getMethod();
        String[] paramNames = PARAM_NAME_DISCOVERER.getParameterNames(method);
        Object[] args = joinPoint.getArgs();

        EvaluationContext context = new StandardEvaluationContext();
        if (paramNames != null) {
            for (int i = 0; i < paramNames.length; i++) {
                context.setVariable(paramNames[i], args[i]);
            }
        }
        Expression expr = SPEL_PARSER.parseExpression(lock.key());
        Object value;
        try {
            value = expr.getValue(context);
        } catch (Exception e) {
            return null;
        }
        return value != null ? lock.prefix() + value : null;
    }
}