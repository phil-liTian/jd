package com.jd.mallcoo.open.model.mongo.open.entity;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author zhangzhiheng19
 */
@Document(collection = "AppKey")
public class AppKey {

    /**
     * 主键ID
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
     * 集团ID（项目ID）SP_Mall.ProjectConfig.ID
     */
    @Field("ProjectID")
    private long projectId;

    /**
     * 应用ID
     */
    @Field("AppIDList")
    private List<String> appIdList;

    /**
     * 私钥
     */
    @Field("PrivateKey")
    private String privateKey;

    /**
     * 公钥
     */
    @Field("PublicKey")
    private String publicKey;

    /**
     * 消息体密钥类型 现在暂时只有一种，AES256
     * 0-AES256
     */
    @Field("BodyKeyType")
    private int bodyKeyType;

    /**
     * 消息体密钥
     */
    @Field("BodyKey")
    private String bodyKey;

    /**
     * 是否为临时有效
     */
    @Field("IsTemporary")
    private boolean isTemporary;

    /**
     * 失效时间
     */
    @Field("EndTime")
    private LocalDateTime endTime;

    /**
     * 废除人ID
     */
    @Field("AnnulID")
    private long annulId;

    /**
     * 废除人
     */
    @Field("AnnulName")
    private String annulName;

    /**
     * 废除时间
     */
    @Field("AnnulTime")
    private LocalDateTime annulTime;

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

    public long getProjectId() {
        return projectId;
    }

    public void setProjectId(long projectId) {
        this.projectId = projectId;
    }

    public List<String> getAppIdList() {
        return this.appIdList;
    }

    public void setAppIdList(List<String> appIdList) {
        this.appIdList = appIdList;
    }

    public String getPrivateKey() {
        return privateKey;
    }

    public void setPrivateKey(String privateKey) {
        this.privateKey = privateKey;
    }

    public String getPublicKey() {
        return publicKey;
    }

    public void setPublicKey(String publicKey) {
        this.publicKey = publicKey;
    }

    public boolean getIsTemporary() {
        return isTemporary;
    }

    public void setIsTemporary(boolean temporary) {
        isTemporary = temporary;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public long getAnnulId() {
        return annulId;
    }

    public void setAnnulId(long annulId) {
        this.annulId = annulId;
    }

    public String getAnnulName() {
        return annulName;
    }

    public void setAnnulName(String annulName) {
        this.annulName = annulName;
    }

    public LocalDateTime getAnnulTime() {
        return annulTime;
    }

    public void setAnnulTime(LocalDateTime annulTime) {
        this.annulTime = annulTime;
    }

    public int getBodyKeyType() {
        return this.bodyKeyType;
    }

    public void setBodyKeyType(int bodyKeyType) {
        this.bodyKeyType = bodyKeyType;
    }

    public String getBodyKey() {
        return this.bodyKey;
    }

    public void setBodyKey(String bodyKey) {
        this.bodyKey = bodyKey;
    }
}
