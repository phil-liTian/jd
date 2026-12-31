package com.jd.mallcoo.open.model.mongo.open.entity;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 开发者应用类型角色关联表
 *
 * @author zhangzhiheng19
 */
@Document(collection = "AppTypeOpenRole")
public class AppTypeOpenRole {

    /**
     * 主键ID
     */
    @Id
    @Field("_id")
    @AutoIncKey(db = DBConsts.Open, sequenceTable = "_Sequence")
    private long id;

    /**
     * 应用类型ID
     */
    @Field("AppTypeID")
    public long appTypeId;

    /**
     * 角色ID
     */
    @Field("RoleID")
    public long roleId;

    /**
     * 开发者ID
     */
    @Field("DevID")
    public long devId;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getAppTypeId() {
        return appTypeId;
    }

    public void setAppTypeId(long appTypeId) {
        this.appTypeId = appTypeId;
    }

    public long getRoleId() {
        return roleId;
    }

    public void setRoleId(long roleId) {
        this.roleId = roleId;
    }

    public long getDevId() {
        return devId;
    }

    public void setDevId(long devId) {
        this.devId = devId;
    }
}
