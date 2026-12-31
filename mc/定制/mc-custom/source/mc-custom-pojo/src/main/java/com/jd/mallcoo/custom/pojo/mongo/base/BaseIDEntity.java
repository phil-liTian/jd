package com.jd.mallcoo.custom.pojo.mongo.base;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.beans.BeanUtils;
import org.springframework.cglib.proxy.Enhancer;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @author mallcoo
 */
public class BaseIDEntity extends AutoListenerProperty implements IBaseEntity {

    public BaseIDEntity() {
        createTime = LocalDateTime.now();
        updateTime = LocalDateTime.now();
    }

    /**
     * 主键
     */
    @Id
    @AutoIncKey(db = DBConsts.SP_CUSTOMV2, sequenceTable = "_Sequence")
    private long id;

    @Field("MallID")
    public Long mallid;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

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

    public Long getMallid() {
        return mallid;
    }

    public void setMallid(Long mallid) {
        this.mallid = mallid;
    }

    public Boolean getDel() {
        return isDel;
    }

    public void setDel(Boolean del) {
        isDel = del;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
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
    public <T extends BaseIDEntity> T CreateEntity() {
        return CreateEntity(false);
    }
    public <T extends BaseIDEntity> T CreateEntity(boolean copyAll) {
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
}
