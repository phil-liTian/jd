package com.jd.mallcoo.custom.mpcore.service;

import org.aspectj.lang.ProceedingJoinPoint;
import org.aspectj.lang.annotation.Around;
import org.aspectj.lang.annotation.Aspect;
import org.springframework.stereotype.Component;

import static cn.hutool.core.text.CharSequenceUtil.isEmpty;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;



@Aspect
@Component
public class ServiceInterceptor {

    //com.jd.mallcoo.custom.mpcore.service.custom
    @Around(value = "execution(* com.jd.mallcoo.custom.mpcore.service..*.*(..))")
    public Object around(ProceedingJoinPoint pjp) throws Throwable {
        
        for (var item : pjp.getArgs()) {
            if (item instanceof ICustomValidate) {
                String errormsg = ((ICustomValidate) item).validate();
                if (!isEmpty(errormsg)) {
                    throw new BizException(0, errormsg);
                }
            }
        }
        var data = pjp.proceed();
        return data;
    }
}
