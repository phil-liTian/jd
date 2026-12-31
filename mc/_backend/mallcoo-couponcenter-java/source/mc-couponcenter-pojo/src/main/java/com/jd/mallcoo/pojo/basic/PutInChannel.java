package com.jd.mallcoo.pojo.basic;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 投放渠道实体
 */
@Document(collection = "PutInChannel")
public class PutInChannel {

    /**
     * 投放渠道ID
     */
    public static final String PICID = "PICID";

    /**
     * 投放渠道ID
     */
    @AutoIncKey
    @Id
    private long id;

    /**
     * 渠道编号
     */
    @Field("ChannelNo")
    private String channelNo;

    /**
     * 渠道名称
     */
    @Field("Name")
    private String name;

    /**
     * 枚举渠道值
     * 注：原C#中为CouponChangeChannelV2枚举类型
     */
    @Field("ChannelEnumValue")
    private int channelEnumValue;

    /**
     * 描述
     */
    @Field("Desc")
    private String desc;

    /**
     * 创建人ID
     */
    @Field("CreateID")
    private long createID;

    /**
     * 创建人名称
     */
    @Field("CreateName")
    private String createName;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 最后修改人ID
     */
    @Field("UpdateID")
    private long updateID;

    /**
     * 最后修改人名称
     */
    @Field("UpdateName")
    private String updateName;

    /**
     * 最后修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 状态
     * 注：原C#中为State枚举类型
     */
    @Field("State")
    private int state;

    // Getters and Setters

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getChannelNo() {
        return channelNo;
    }

    public void setChannelNo(String channelNo) {
        this.channelNo = channelNo;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getChannelEnumValue() {
        return channelEnumValue;
    }

    public void setChannelEnumValue(int channelEnumValue) {
        this.channelEnumValue = channelEnumValue;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public long getCreateID() {
        return this.createID;
    }

    public void setCreateID(long createID) {
        this.createID = createID;
    }

    public long getUpdateID() {
        return this.updateID;
    }

    public void setUpdateID(long updateID) {
        this.updateID = updateID;
    }

    public String getCreateName() {
        return createName;
    }

    public void setCreateName(String createName) {
        this.createName = createName;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public String getUpdateName() {
        return updateName;
    }

    public void setUpdateName(String updateName) {
        this.updateName = updateName;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public int getState() {
        return state;
    }

    public void setState(int state) {
        this.state = state;
    }
}
