package com.jdd.mallcoo.risk.control.common.autofill;

import org.aspectj.lang.JoinPoint;
import org.aspectj.lang.annotation.Aspect;
import org.aspectj.lang.annotation.Before;
import org.aspectj.lang.annotation.Pointcut;
import org.aspectj.lang.reflect.MethodSignature;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-13
 */
@Component
@Aspect
public class AutofillAspect {

    @Resource
    private AutofillBizService autofillBizService;

    @Pointcut("@annotation(com.jdd.mallcoo.risk.control.common.autofill.Autofill)")
    private void autoFillPoint() {
    }

    @Before("autoFillPoint()")
    public void pointBefore(JoinPoint joinPoint) {
        Object[] args = joinPoint.getArgs();
        if (args.length == 0 || args[0] == null) {
            return;
        }

        MethodSignature signature = (MethodSignature) joinPoint.getSignature();
        Autofill autoFill = signature.getMethod().getAnnotation(Autofill.class);
        switch (autoFill.type()) {
            case INSERT:
                if (args[0] instanceof List) {
                    autofillBizService.batchInsertFill((List) args[0]);
                } else {
                    autofillBizService.insertFill(args[0]);
                }
                break;
            case UPDATE:
                if (args[0] instanceof List) {
                    autofillBizService.batchUpdateFill((List) args[0]);
                } else {
                    autofillBizService.updateFill(args[0]);
                }
                break;
            default:
                break;
        }
    }
}
