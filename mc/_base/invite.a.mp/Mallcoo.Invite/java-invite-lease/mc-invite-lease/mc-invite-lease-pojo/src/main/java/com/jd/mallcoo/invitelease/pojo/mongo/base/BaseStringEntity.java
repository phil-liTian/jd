package com.jd.mallcoo.invitelease.pojo.mongo.base;

import org.springframework.data.annotation.Id;
import org.springframework.data.annotation.Transient;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.Map;


/**
 * @author mallcoo
 */
public class BaseStringEntity implements IBaseEntity {

    public BaseStringEntity() {
        changeMap = new HashMap<>();
    }

    @Id
    private String id;


    /**
     * 是否删除
     */
    @Field(value = "IsDel")
    private Boolean isDel;

    /**
     * 最后一次操作时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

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

    public void delChange(String... delKey){
        for(var item :delKey){
            if(changeMap.containsKey(item)){
                changeMap.remove(item);
            }
        }
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Boolean getDel() {
        return isDel;
    }

    public void setDel(Boolean del) {
        isDel = del;
    }
}