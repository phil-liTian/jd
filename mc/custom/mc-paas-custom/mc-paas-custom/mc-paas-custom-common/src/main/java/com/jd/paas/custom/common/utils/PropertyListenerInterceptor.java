package com.jd.paas.custom.common.utils;

import com.jd.paas.custom.common.entity.LongEntity;
import com.jd.paas.custom.common.entity.StringEntity;
import org.springframework.cglib.proxy.MethodInterceptor;
import org.springframework.cglib.proxy.MethodProxy;

import java.lang.reflect.Field;
import java.lang.reflect.Method;
import java.util.*;

public class PropertyListenerInterceptor implements MethodInterceptor {

    // private PropertyChangeSupport support;

    // public void binding(Object target) {
    //     support = new PropertyChangeSupport(target);
    //     support.addPropertyChangeListener(evt -> {
    //         // System.out.println(String.format("对象 [%s]属性发生变更，从%s变为%s",evt.getPropertyName(), evt.getOldValue(), evt.getNewValue()));
    //     });
    // }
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
    private Field getField(Class<?> clasz,String fieldName) {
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
            Field field =getField(target.getClass(),fieldName) ;
            if (field == null) {
                field = getField(target.getClass(), "is" + fieldName);
            }

            if (!fieldName.equals("changeMap") && !fieldName.equals("CGLIB$BOUND") && !fieldName.equals("CGLIB$CALLBACK_0")) {
                field.setAccessible(true);
                // Object oldValue = field.get(target);
                Object ret = methodProxy.invokeSuper(target, args);
                Object newValue = field.get(target);
                // support.firePropertyChange(fieldName, oldValue, newValue);
                var annotation= field.getAnnotation(org.springframework.data.mongodb.core.mapping.Field.class);
                if(annotation!=null){
                    fieldName=annotation.value();
                }
                // support.firePropertyChange(fieldName, oldValue, newValue);
                if (target instanceof LongEntity) {
                    ((LongEntity) target).getChangeMap().put(fieldName, newValue);
                }
                if (target instanceof StringEntity) {
                    ((StringEntity) target).getChangeMap().put(fieldName, newValue);
                }
                return ret;
            }
            return null;
        } else if (method.getName().startsWith("get")) {
            String fieldName = method.getName().replace("get", "");
            fieldName = fieldName.substring(0, 1).toLowerCase() + fieldName.substring(1);
            // System.out.println(String.format("访问对象 [%s]属性", fieldName));
        }
        return methodProxy.invokeSuper(target, args);
    }

}