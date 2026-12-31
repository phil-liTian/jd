package com.jd.mallcoo.invoicecenter.pojo.mongo.base;

import org.springframework.cglib.proxy.MethodInterceptor;
import org.springframework.cglib.proxy.MethodProxy;

import java.lang.reflect.Field;
import java.lang.reflect.Method;
import java.util.*;

/**
 * @author : penghaiqing3
 * @date : 2023/8/9 15:06
 * @desc : 属性操作拦截器，主要用于拦截属性的set操作
 */
public class PropertyInterceptor implements MethodInterceptor {

    private static Map<String, List<Field>> classFieldMap = new HashMap<>();

    private List<Field> getField(String className) {
        List<Field> result = new ArrayList<>();
        try {
            var c = Class.forName(className);
            result.addAll(Arrays.asList(c.getDeclaredFields()));
            var supc = c.getSuperclass();
            if (supc != null) {
                result.addAll(getField(supc.getName()));
            }
        } catch (ClassNotFoundException e) {
        }
        return result;
    }

    private Field getField(Class<?> clasz, String fieldName) {
        var className = clasz.getName().split("\\$\\$")[0];
        if (!classFieldMap.containsKey(className)) {
            synchronized (classFieldMap) {
                var fields = getField(className);
                classFieldMap.put(className, fields);
            }
        }
        var result = classFieldMap.get(className).stream().filter(x -> x.getName().toLowerCase().equals(fieldName.toLowerCase())).findFirst();
        if (!result.isEmpty()) {
            return result.get();
        }
        return null;
    }

    @Override
    public Object intercept(Object target, Method method, Object[] args, MethodProxy methodProxy) throws Throwable {
        if (method.getName().startsWith("set")) {
            String fieldName = method.getName().replace("set", "");
            fieldName = fieldName.substring(0, 1).toLowerCase() + fieldName.substring(1);
            Field field = getField(target.getClass(), fieldName);
            if (field == null) {
                field = getField(target.getClass(), "is" + fieldName);
            }
            field.setAccessible(true);

            if (!fieldName.equals("id")
                    && !fieldName.equals("changeMap")
                    && !fieldName.equals("CGLIB$BOUND")
                    && !fieldName.equals("CGLIB$CALLBACK_0")) {
                var annotation = field.getAnnotation(org.springframework.data.mongodb.core.mapping.Field.class);
                if (annotation != null) {
                    fieldName = annotation.value();
                }
                if (target instanceof AutoIncId) {
                    ((AutoIncId) target).getChangeMap().put(fieldName, args[0]);
                }
            }
        }
        return methodProxy.invokeSuper(target, args);
    }
}
