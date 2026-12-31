package com.jd.mallcoo.custom.common.aop;

import com.jd.mallcoo.custom.common.annotations.MobileDesensitized;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import lombok.extern.log4j.Log4j2;
import org.apache.commons.lang3.StringUtils;
import org.aspectj.lang.ProceedingJoinPoint;
import org.aspectj.lang.annotation.Around;
import org.aspectj.lang.annotation.Aspect;
import org.aspectj.lang.annotation.Pointcut;
import org.springframework.stereotype.Component;

import java.lang.reflect.Field;
import java.util.Arrays;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-05-13
 */
@Aspect
@Component
@Log4j2
public class MobileDesensitizedAop {
    @Pointcut("@annotation(com.jd.mallcoo.custom.common.annotations.MobileDesensitized)")
    public void MobileDesensitized(){
    }

    @Around("MobileDesensitized() && @annotation(mobileDesensitized)")
    public Object around(ProceedingJoinPoint joinPoint,MobileDesensitized mobileDesensitized){
        Object responseObj = null;
        try {
            responseObj = joinPoint.proceed();
            Field[] fields = responseObj.getClass().getDeclaredFields();
            formatField(fields,responseObj,mobileDesensitized.value());
        } catch (Throwable e) {
            e.printStackTrace();
        }
        return responseObj;
    }

    /**
     * 处理嵌套
     * @param fields
     * @param responseObj
     * @param desensitizedField
     */
    private Object  formatField(Field[] fields,Object responseObj,String[] desensitizedField){
        try {
            for (Field field : fields) {
                field.setAccessible(true);
                Object subResponseObj = field.get(responseObj);
                if(subResponseObj!=null){
                    if(field.getType().getName().equals(Object.class.getName())){
                        formatField(subResponseObj.getClass().getDeclaredFields(),subResponseObj,desensitizedField);
                    }else if(subResponseObj instanceof List){
                        for (var i=0;i<((List<?>) subResponseObj).size();i++){
                            var item=((List<?>) subResponseObj).get(i);
                            formatField(item.getClass().getDeclaredFields(), item,desensitizedField);
                        }
                    }else if(Arrays.binarySearch(desensitizedField,field.getName())>-1){
                        var subResponseStr= JsonUtil.obj2String(subResponseObj);
                        field.set(responseObj, desensitized(subResponseStr));
                    }
                }

            }
        }catch (Exception e){
            e.printStackTrace();
        }
        return responseObj;
    }

    /**
     * 手机号脱敏
     * @return
     */
    private  String desensitized(String value){
        if(StringUtils.isNotBlank(value) && value.length() == 11) {
            return value.replaceAll("(\\d{3})\\d{4}(\\d{4})","$1****$2");
        }
        return value;
    }
}
