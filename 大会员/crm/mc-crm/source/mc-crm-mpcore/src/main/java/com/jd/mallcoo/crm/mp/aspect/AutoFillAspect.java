package com.jd.mallcoo.crm.mp.aspect;

import com.jd.mallcoo.crm.mp.business.AutoFillBizService;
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
public class AutoFillAspect {

    @Resource
    private AutoFillBizService autoFillBizService;

    @Pointcut("@annotation(com.jd.mallcoo.crm.mp.aspect.AutoFill)")
    private void autoFillPoint() {
    }

    @Before("autoFillPoint()")
    public void pointBefore(JoinPoint joinPoint) {
        Object[] args = joinPoint.getArgs();
        if (args.length == 0 || args[0] == null) {
            return;
        }

        MethodSignature signature = (MethodSignature) joinPoint.getSignature();
        AutoFill autoFill = signature.getMethod().getAnnotation(AutoFill.class);
        switch (autoFill.autoFillType()) {
            case INSERT:
                if (args[0] instanceof List) {
                    autoFillBizService.batchInsertFill((List) args[0]);
                } else {
                    autoFillBizService.insertFill(args[0]);
                }
                break;
            case UPDATE:
                if (args[0] instanceof List) {
                    autoFillBizService.batchUpdateFill((List) args[0]);
                } else {
                    autoFillBizService.updateFill(args[0]);
                }
                break;
            default:
                break;
        }
    }
}
