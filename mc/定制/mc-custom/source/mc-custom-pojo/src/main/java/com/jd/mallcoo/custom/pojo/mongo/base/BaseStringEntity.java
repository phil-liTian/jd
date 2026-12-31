package com.jd.mallcoo.custom.pojo.mongo.base;

import org.springframework.beans.BeanUtils;
import org.springframework.cglib.proxy.Enhancer;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Field;


/**
 * @author mallcoo
 */
public class BaseStringEntity extends AutoListenerProperty {

    /**
     * 主键
     */
    @Id
    private String id;

    /**
     * 是否删除
     */
    @Field(value = "IsDel")
    private Boolean isDel;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public Boolean getIsDel() {
        return isDel;
    }

    public void setIsDel(Boolean isDel) {
        this.isDel = isDel;
    }
    public <T extends BaseStringEntity> T CreateEntity() {
        return CreateEntity(false);
    }
    public <T extends BaseStringEntity> T CreateEntity(boolean copyAll) {
        Enhancer enhancer = new Enhancer();
        enhancer.setSuperclass(this.getClass());
        PropertyListenerInterceptor interceptor = new PropertyListenerInterceptor();
        enhancer.setCallback(interceptor);
        var entity = (T) enhancer.create();
        if(copyAll){
            BeanUtils.copyProperties(this,entity);

        }else {
            entity.setId(this.getId());
        }
        return entity;
    }
}
