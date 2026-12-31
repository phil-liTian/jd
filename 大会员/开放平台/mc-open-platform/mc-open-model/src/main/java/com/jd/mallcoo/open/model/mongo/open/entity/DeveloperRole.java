package com.jd.mallcoo.open.model.mongo.open.entity;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author zhangzhiheng19
 */
@Document(collection = "DeveloperRole")
public class DeveloperRole {

    /**
     * 主键
     */
    @Id
    @Field("_id")
    @AutoIncKey(db = DBConsts.Open, sequenceTable = "_Sequence")
    private long id;

    /**
     * 开发者ID
     */
    @Field("DevID")
    private long devId;

    /**
     * 角色ID
     */
    @Field("RoleID")
    private long roleId;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getDevId() {
        return devId;
    }

    public void setDevId(long devId) {
        this.devId = devId;
    }

    public long getRoleId() {
        return roleId;
    }

    public void setRoleId(long roleId) {
        this.roleId = roleId;
    }
}
