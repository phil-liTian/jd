package com.jd.mallcoo.open.model.mongo.open.entity;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 接口
 *
 * @author zhangzhiheng19
 */
@Document(collection = "Authority")
public class Authority {

    /**
     * 主键，权限ID
     */
    @Id
    @Field("_id")
    @AutoIncKey(db = DBConsts.Open, sequenceTable = "_Sequence")
    private long id;

    /**
     * 所属权限分类ID
     */
    @Field("ACID")
    private long authorityClassifyID;

    /**
     * 权限名称
     */
    @Field("Name")
    private String name;

    /**
     * 接口名称(例：/coupon/getCoupon/)
     */
    @Field("APIName")
    private String apiName;

    /**
     * 接口描述
     */
    @Field("APIDesc")
    private String apiDesc;

    /**
     * 是否重定向（到接口配置）
     */
    @Field("IsRedirect")
    private boolean isRedirect;

    /**
     * 记录创建者id
     */
    @Field("CreateID")
    private long creatorId;

    /**
     * 记录创建者用户名
     */
    @Field("CreateName")
    private String creator;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录更新者id
     */
    @Field("UpdateID")
    private Long updatorId;

    /**
     * 记录更新者用户名
     */
    @Field("UpdateName")
    private String updator;

    /**
     * 记录更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getAuthorityClassifyID() {
        return authorityClassifyID;
    }

    public void setAuthorityClassifyID(long authorityClassifyID) {
        this.authorityClassifyID = authorityClassifyID;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getApiName() {
        return apiName;
    }

    public void setApiName(String apiName) {
        this.apiName = apiName;
    }

    public String getApiDesc() {
        return apiDesc;
    }

    public void setApiDesc(String apiDesc) {
        this.apiDesc = apiDesc;
    }

    public boolean getIsRedirect() {
        return isRedirect;
    }

    public void setIsRedirect(boolean redirect) {
        isRedirect = redirect;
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

    public Long getUpdatorId() {
        return updatorId;
    }

    public void setUpdatorId(Long updatorId) {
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
}
