package com.jd.mallcoo.open.model.mongo.open.ext.entity;

import com.jd.mallcoo.open.model.mongo.open.entity.EntityBase;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(collection = "OpenUser")
public class OpenUser{

    @Id
    @Field("_id")
    private String id;

    @Field("OpenUserID")
    private String openUserId;

    @Field("UserID")
    private Long userId;

    @Field("Type")
    private Integer type;

    @Field("ProjectID")
    private Long projectId;

    @Field("DevID")
    private Long devId;

    /**
     * 第三方系统类型ID
     *
     * @return
     */
    @Field("TPSTID")
    private String thirdPartySysTypeId;

    public OpenUser() {
    }

    public OpenUser(Long userId, Integer type, Long projectId, String thirdPartySysTypeId) {
        this.userId = userId;
        this.type = type;
        this.projectId = projectId;
        this.thirdPartySysTypeId = thirdPartySysTypeId;
        this.devId = 0L;
    }

    public OpenUser(Long userId, Integer type, Long projectId, Long devId) {
        this.userId = userId;
        this.type = type;
        this.projectId = projectId;
        this.thirdPartySysTypeId = null;
        this.devId = devId;
    }

    public String getOpenUserId() {
        return openUserId;
    }

    public void setOpenUserId(String openUserId) {
        this.openUserId = openUserId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getDevId() {
        return devId;
    }

    public void setDevId(Long devId) {
        this.devId = devId;
    }

    public String getThirdPartySysTypeId() {
        return thirdPartySysTypeId;
    }

    public void setThirdPartySysTypeId(String thirdPartySysTypeId) {
        this.thirdPartySysTypeId = thirdPartySysTypeId;
    }

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }


}
