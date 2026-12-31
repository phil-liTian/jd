package com.jd.mallcoo.custom.mp.contract.aop;

import com.jd.mallcoo.custom.mp.contract.annotations.Desensitized;
import com.jd.mallcoo.custom.mp.contract.desensitizeds.CustomFormatter;
import com.jd.mallcoo.custom.mp.contract.desensitizeds.DesensitizedModel;
import com.jd.mallcoo.custom.mp.contract.enums.PermissionType;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.aspectj.lang.ProceedingJoinPoint;
import org.aspectj.lang.annotation.Around;
import org.aspectj.lang.annotation.Aspect;
import org.springframework.stereotype.Component;

import java.lang.reflect.Field;
import java.util.List;

@Aspect
@Component
public class DesensitizedAop {
    static CustomFormatter customFormatter = new CustomFormatter();


    @Around("@annotation(desensitized)")
    public Object around(ProceedingJoinPoint joinPoint, Desensitized desensitized) throws Throwable {
        Object responseObj = null;
        try {
            responseObj = joinPoint.proceed();
            if (responseObj == null) {
                return responseObj;
            }
            Field[] fields = responseObj.getClass().getDeclaredFields();
            var cmsUser = AuthContextUtil.getCurrentUser();
            formatField(fields, responseObj, desensitized, cmsUser);
        } catch (Throwable e) {
            throw e;
        }
        return responseObj;
    }

    /**
     * 处理嵌套
     *
     * @param fields
     * @param responseObj
     */
    private Object formatField(Field[] fields, Object responseObj, Desensitized desensitized, CMSUserDTO cmsUser) {
        try {
            if (responseObj instanceof List) {
                for (var i = 0; i < ((List<?>) responseObj).size(); i++) {
                    var item = ((List<?>) responseObj).get(i);
                    formatField(item.getClass().getDeclaredFields(), item, desensitized, cmsUser);
                }
            }
            for (Field field : fields) {
                field.setAccessible(true);
                Object subResponseObj = field.get(responseObj);
                if (subResponseObj != null) {
                    if (field.getType().getName().equals(Object.class.getName())) {
                        formatField(subResponseObj.getClass().getDeclaredFields(), subResponseObj, desensitized, cmsUser);

                    } else if (subResponseObj instanceof List) {
                        for (var i = 0; i < ((List<?>) subResponseObj).size(); i++) {
                            var item = ((List<?>) subResponseObj).get(i);
                            formatField(item.getClass().getDeclaredFields(), item, desensitized, cmsUser);
                        }
                    } else {
                        var annotation = field.getAnnotation(Desensitized.class);
                        if (annotation != null) {
                            if (annotation.type() != PermissionType.None) {
                                var sourceType = annotation.sourceType();
                                if (sourceType == 0) {
                                    sourceType = desensitized.sourceType();
                                }
                                field.set(responseObj, annotation.type().replace((String) subResponseObj, sourceType, cmsUser));
                            } else {
                                field.set(responseObj, customFormatter.apply(new DesensitizedModel() {{
                                    setObject(subResponseObj);
                                    setRegex(annotation.regex());
                                    setReplacement(annotation.replacement());
                                }}));
                            }
                        }
                    }
                }
            }
        } catch (Exception e) {
            e.printStackTrace();
        }
        return responseObj;
    }
}
