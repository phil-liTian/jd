package com.jd.paas.custom.pojo.mongo.base;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.beans.BeanUtils;
import org.springframework.cglib.proxy.Enhancer;
import org.springframework.data.annotation.Id;
import org.springframework.data.annotation.Transient;

import java.util.HashMap;
import java.util.Map;

/**
 * @author : penghaiqing3
 * @date : 2024/12/4 14:19
 * @desc : 文件描述
 */
public class AutoStringId {

    /**
     * 主键
     */
    @Id
    private String id;

    @Transient
    private Map<String, Object> changeMap;

    @Transient
    private Boolean CGLIB$BOUND;

    @Transient
    private PropertyInterceptor CGLIB$CALLBACK_0;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public Map<String, Object> getChangeMap() {
        return changeMap;
    }

    public void setChangeMap(Map<String, Object> changeMap) {
        this.changeMap = changeMap;
    }

    public Boolean getCGLIB$BOUND() {
        return CGLIB$BOUND;
    }

    public void setCGLIB$BOUND(Boolean CGLIB$BOUND) {
        this.CGLIB$BOUND = CGLIB$BOUND;
    }

    public PropertyInterceptor getCGLIB$CALLBACK_0() {
        return CGLIB$CALLBACK_0;
    }

    public void setCGLIB$CALLBACK_0(PropertyInterceptor CGLIB$CALLBACK_0) {
        this.CGLIB$CALLBACK_0 = CGLIB$CALLBACK_0;
    }

    /**
     * CGLIB动态代理类生成(主要用于监控数据库实体属性的set操作,update操作的时候可以使用)
     * @param <T>
     * @return
     */
    public <T extends AutoStringId> T ProxyClass() {
        // 生成map
        Enhancer enhancer = new Enhancer();
        enhancer.setSuperclass(this.getClass());
        PropertyInterceptor interceptor = new PropertyInterceptor();
        enhancer.setCallback(interceptor);
        var entity = (T) enhancer.create();
        entity.setChangeMap(new HashMap<>());
        entity.setId(this.getId());
        return entity;
    }

    public <T extends AutoStringId> T ProxyClass(boolean copyAll) {
        // 生成map
        Enhancer enhancer = new Enhancer();
        enhancer.setSuperclass(this.getClass());
        PropertyInterceptor interceptor = new PropertyInterceptor();
        enhancer.setCallback(interceptor);
        var entity = (T) enhancer.create();
        entity.setChangeMap(new HashMap<>());
        if(copyAll)
            BeanUtils.copyProperties(this,entity);
        else
            entity.setId(this.getId());
        return entity;
    }

    private Class<?> getclass(Class<?> tempclass) {
        Class<?> classes = null;
        if (tempclass != null) {
            classes = tempclass;
        } else {
            classes = this.getClass();
        }
        if (classes.getName().contains("EnhancerByCGLIB")) {
            classes = classes.getSuperclass();
            getclass(classes);
        }
        return classes;
    }
    public static <T extends AutoStringId> T CreateEntity(Class<T> classt) {
        Enhancer enhancer = new Enhancer();
        enhancer.setSuperclass(classt);
        PropertyInterceptor interceptor = new PropertyInterceptor();
        enhancer.setCallback(interceptor);
        var entity = (T) enhancer.create();
        return entity;
    }

    public AutoStringId() {
        changeMap = new HashMap<>();
    }
}
