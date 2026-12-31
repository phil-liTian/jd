package com.jd.mallcoo.auto.entity;

import com.jd.mallcoo.auto.utils.PropertyListenerInterceptor;
import org.springframework.beans.BeanUtils;
import org.springframework.cglib.proxy.Enhancer;
import org.springframework.data.annotation.Transient;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.Map;

public abstract class AbsEntity<KType> implements IBaseEntity {
    @Transient
    private HashMap<String, Object> changeMap = new HashMap<>();
    @Transient
    private Boolean CGLIB$BOUND;

    @Transient
    private PropertyListenerInterceptor CGLIB$CALLBACK_0;

    public abstract KType getId();

    public abstract void setId(KType id);

    public Object getIdVal() {
        return getId();
    }


//    /**
//     * 记录创建者id
//     */
//    @Field("CreatorID")
//    private long creatorId;
//
//    /**
//     * 记录创建者用户名
//     */
//    @Field("Creator")
//    private String creator;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

//    /**
//     * 记录更新者id
//     */
//    @Field("UpdatorID")
//    private long updatorId;
//
//    /**
//     * 记录更新者用户名
//     */
//    @Field("Updator")
//    private String updator;

    /**
     * 记录更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

//    /**
//     * 数据状态 1：正常 2:冻结 3:删除
//     */
//    @Field("BizStatus")
//    private int bizStatus;
    /**
     * 是否删除
     */
    @Field(value = "IsDel")
    private Boolean isDel;


    @Override
    public HashMap<String, Object> getChangeMap() {
        return changeMap;
    }

//    public long getCreatorId() {
//        return creatorId;
//    }
//
//    public void setCreatorId(long creatorId) {
//        this.creatorId = creatorId;
//    }
//
//    public String getCreator() {
//        return creator;
//    }
//
//    public void setCreator(String creator) {
//        this.creator = creator;
//    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    @Override
    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

//    public long getUpdatorId() {
//        return updatorId;
//    }
//
//    public void setUpdatorId(long updatorId) {
//        this.updatorId = updatorId;
//    }
//
//    public String getUpdator() {
//        return updator;
//    }
//
//    public void setUpdator(String updator) {
//        this.updator = updator;
//    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    @Override
    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

//    public int getBizStatus() {
//        return bizStatus;
//    }
//
//    public void setBizStatus(int bizStatus) {
//        this.bizStatus = bizStatus;
//    }

    public Boolean getIsDel() {
        return isDel;
    }

    @Override
    public void setIsDel(Boolean del) {
        isDel = del;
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

    public <T extends AbsEntity> T CreateEntity() {
        return CreateEntity(false);
    }

    public <T extends AbsEntity> T CreateEntity(boolean copyAll) {
        Enhancer enhancer = new Enhancer();
        var classs = getclass(null);
        enhancer.setSuperclass(classs);
        PropertyListenerInterceptor interceptor = new PropertyListenerInterceptor();
        enhancer.setCallback(interceptor);
        var entity = (T) enhancer.create();
        if (copyAll) {
            BeanUtils.copyProperties(this, entity);

        } else {
            entity.setId(this.getId());
        }
        return entity;
    }

    public static <T extends AbsEntity> T CreateEntity(Class<T> classt) {
        Enhancer enhancer = new Enhancer();
        enhancer.setSuperclass(classt);
        PropertyListenerInterceptor interceptor = new PropertyListenerInterceptor();
        enhancer.setCallback(interceptor);
        // interceptor.binding(entity);
        return (T) enhancer.create();
    }
    public void delChange(String... delKey){
        for(var item :delKey){
            if(changeMap.containsKey(item)){
                changeMap.remove(item);
            }
        }

    }
}
