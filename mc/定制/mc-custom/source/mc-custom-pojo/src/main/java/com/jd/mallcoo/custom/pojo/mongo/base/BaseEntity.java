package com.jd.mallcoo.custom.pojo.mongo.base;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;

import org.springframework.beans.BeanUtils;
import org.springframework.cglib.proxy.Enhancer;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Field;
import com.jd.mallcoo.custom.common.enums.BizStatusEnum;

import java.time.LocalDateTime;

/**
 * @author mallcoo
 */
public class BaseEntity extends AutoListenerProperty implements Cloneable,IBaseEntity {

    public BaseEntity() {
        bizStatus = BizStatusEnum.NORMAL.getCode();
//        createTime = LocalDateTime.now();
        updateTime = LocalDateTime.now();
    }

    /**
     * 主键
     */
    @Id
    @AutoIncKey(db = DBConsts.SP_CUSTOMV2, sequenceTable = "_Sequence")
    private long id;

    /**
     * 记录创建者id
     */
    @Field("CreatorID")
    private long creatorId;

    /**
     * 记录创建者用户名
     */
    @Field("Creator")
    private String creator;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录更新者id
     */
    @Field("UpdatorID")
    private long updatorId;

    /**
     * 记录更新者用户名
     */
    @Field("Updator")
    private String updator;

    /**
     * 记录更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 数据状态 1：正常 2:冻结 3:删除
     */
    @Field("BizStatus")
    private int bizStatus;
        /**
     * 是否删除
     */
    @Field(value = "IsDel")
    private Boolean isDel;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getCreatorId() {
        return creatorId;
    }

    public void setCreatorId(long creatorId) {
        this.creatorId = creatorId;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public long getUpdatorId() {
        return updatorId;
    }

    public void setUpdatorId(long updatorId) {
        this.updatorId = updatorId;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public int getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(int bizStatus) {
        this.bizStatus = bizStatus;
    }
    
    public Boolean getIsDel() {
        return isDel;
    }

    public void setIsDel(Boolean isDel) {
        this.isDel = isDel;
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
    public <T extends BaseEntity> T CreateEntity() {
        return CreateEntity(false);
    }
    public <T extends BaseEntity> T CreateEntity(boolean copyAll) {
        Enhancer enhancer = new Enhancer();
        var classs=getclass(null);
        enhancer.setSuperclass(classs);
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

    @Override
    public Object clone() {
        try {
            return super.clone();
        } catch (CloneNotSupportedException e) {
            e.printStackTrace();
            return null;
        }
    }
}
