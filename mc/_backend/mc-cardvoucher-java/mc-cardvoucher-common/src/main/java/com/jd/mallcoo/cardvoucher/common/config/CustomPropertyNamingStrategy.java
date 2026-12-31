package com.jd.mallcoo.cardvoucher.common.config;

import com.fasterxml.jackson.databind.PropertyNamingStrategy;
import com.fasterxml.jackson.databind.cfg.MapperConfig;
import com.fasterxml.jackson.databind.introspect.AnnotatedMethod;
import org.springframework.stereotype.Component;

/**
 * 接口返回的json按照原始字段命名的大小写来返回
 *
 * @author gelian
 * @date 2025/2/6
 */
//@Component
@Deprecated
public class CustomPropertyNamingStrategy extends PropertyNamingStrategy {

    @Override
    public String nameForGetterMethod(MapperConfig<?> config, AnnotatedMethod method, String defaultName) {
        if(method.getName().startsWith("get")){
            return method.getName().substring(3);
        }
        return  method.getName();

        /*if (isSpecialPropertyName(defaultName)) {
            //将属性的get方法去除get，然后首字母转小写
            return StringUtils.uncapitalize(method.getName().substring(3));
        }
        return super.nameForGetterMethod(config,method,defaultName);*/
    }


    @Override
    public String nameForSetterMethod(MapperConfig<?> config, AnnotatedMethod method, String defaultName) {
        if(method.getName().startsWith("set")){
            return method.getName().substring(3);
        }
        return  method.getName();
        /*if (isSpecialPropertyName(defaultName)) {
            //将属性的set方法去除set，然后首字母转小写
            return StringUtils.uncapitalize(method.getName().substring(3));
        }
        return super.nameForSetterMethod(config, method, defaultName);*/
    }


}
