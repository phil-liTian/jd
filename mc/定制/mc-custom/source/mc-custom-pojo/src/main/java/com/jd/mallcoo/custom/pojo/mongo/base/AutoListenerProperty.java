package com.jd.mallcoo.custom.pojo.mongo.base;

import java.util.HashMap;
import java.util.List;
import java.util.Map;

import org.springframework.cglib.proxy.Enhancer;
import org.springframework.data.annotation.Transient;

public class AutoListenerProperty {
    @Transient
    private Map<String, Object> changeMap;

    public AutoListenerProperty() {

        changeMap = new HashMap<String, Object>();
    }

    @Transient
    private Boolean CGLIB$BOUND;

    @Transient
    private PropertyListenerInterceptor CGLIB$CALLBACK_0;

    public static <T extends AutoListenerProperty> T CreateEntity(Class<T> classt) {
        Enhancer enhancer = new Enhancer();
        enhancer.setSuperclass(classt);
        PropertyListenerInterceptor interceptor = new PropertyListenerInterceptor();
        enhancer.setCallback(interceptor);
        var entity = (T) enhancer.create();
        // interceptor.binding(entity);
        return entity;
    }

    public Map<String, Object> getChangeMap() {
        return changeMap;
    }

    public void setChangeMap(Map<String, Object> changeMap) {
        this.changeMap = changeMap;
    }
    public void delChange(List<String> delKey){
        for(var item :delKey){
            if(changeMap.containsKey(item)){
                changeMap.remove(item);
            }
        }

    }
    public void delChange(String... delKey){
        for(var item :delKey){
            if(changeMap.containsKey(item)){
                changeMap.remove(item);
            }
        }

    }
}
