package com.jd.mallcoo.custom.core.service;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import org.aspectj.lang.ProceedingJoinPoint;
import org.aspectj.lang.annotation.Around;
import org.aspectj.lang.annotation.Aspect;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.annotation.Order;
import org.springframework.stereotype.Component;

import static cn.hutool.core.text.CharSequenceUtil.isEmpty;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.ICustomValidate;

import java.util.Arrays;


@Aspect
@Component
@Order(10)
public class ServiceIValidate {

    @Around(value = "execution(* com.jd.mallcoo.custom.core.service..*.*(..))")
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
