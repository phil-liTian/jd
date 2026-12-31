package com.jd.mallcoo.pojo.custom;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 查券商场集合配置表-定制接口使用
 */
@Document(collection = "MallConfigByCoupon")
public class MallConfigByCoupon {

    /**
     * 主键
     */
    @Id
    private String id;

    /**
     * 商场ID集合
     */
    @Field("MallIDList")
    private List<Long> mallIDList;

    /**
     * 标识ID
     */
    @Field("IdentityID")
    private String identityID;

    /**
     * 备注
     */
    @Field("Desc")
    private String desc;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 最后修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    // Getters and Setters

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public List<Long> getMallIDList() {
        return this.mallIDList;
    }

    public void setMallIDList(List<Long> mallIDList) {
        this.mallIDList = mallIDList;
    }

    public String getIdentityID() {
        return this.identityID;
    }

    public void setIdentityID(String identityID) {
        this.identityID = identityID;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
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
}

