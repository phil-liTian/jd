package com.jd.mallcoo.open.model.mongo.open.entity;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 基础应用类型角色关联表
 *
 * @author zhangzhiheng19
 */
@Document(collection = "BaseAppTypeOpenRole")
public class BaseAppTypeOpenRole {

    /**
     * 主键，权限分类ID
     */
    @Id
    @Field("_id")
    @AutoIncKey(db = DBConsts.Open, sequenceTable = "_Sequence")
    private long id;

    /**
     * 基础应用类型id
     */
    @Field("AppTypeID")
    private long appTypeId;

    /**
     * 角色id
     */
    @Field("RoleID")
    private long roleId;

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
}
