package com.jd.mallcoo.pojo.taskz;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 商户与业务绑定关系变更表
 */
@Document(collection = "ShopRelationTask")
public class ShopRelationTask {

    /**
     * 主键
     */
    @Id
    private String id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallID;

    /**
     * 券模板ID
     */
    @Field("CVRID")
    private long cvrId;

    /**
     * 券模板编号
     */
    @Field("CVRNo")
    private String cvrNo;

    /**
     * 投放ID
     */
    @Field("PICMID")
    private long picmId;

    /**
     * 第三方ID（投放时传入的一级渠道ID）【删除投放时无值】
     */
    @Field("ThirdPartyID")
    private String thirdPartyID;

    /**
     * 对应的商户ID集合【删除投放时无值】
     */
    @Field("ShopIDList")
    private List<Long> shopIDList;

    /**
     * 渠道ID（投放时传入的PutInChannelID）
     */
    @Field("PutInChannelID")
    private long putInChannelID;

    /**
     * 操作类型（1：删除，2：修改）
     */
    @Field("OperateType")
    private int operateType;

    /**
     * 1：待执行，2：执行成功，3：执行失败
     */
    @Field("TaskStatus")
    private int taskStatus;

    /**
     * 执行次数
     */
    @Field("Count")
    private int count;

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
     * 更新时间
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

    public long getMallID() {
        return this.mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public long getCVRID() {
        return cvrId;
    }

    public void setCVRID(long cvrId) {
        this.cvrId = cvrId;
    }

    public String getCVRNo() {
        return cvrNo;
    }

    public void setCVRNo(String cvrNo) {
        this.cvrNo = cvrNo;
    }

    public long getPICMID() {
        return picmId;
    }

    public void setPICMID(long picmId) {
        this.picmId = picmId;
    }

    public String getThirdPartyID() {
        return this.thirdPartyID;
    }

    public void setThirdPartyID(String thirdPartyID) {
        this.thirdPartyID = thirdPartyID;
    }

    public List<Long> getShopIDList() {
        return this.shopIDList;
    }

    public void setShopIDList(List<Long> shopIDList) {
        this.shopIDList = shopIDList;
    }

    public long getPutInChannelID() {
        return this.putInChannelID;
    }

    public void setPutInChannelID(long putInChannelID) {
        this.putInChannelID = putInChannelID;
    }

    public int getOperateType() {
        return operateType;
    }

    public void setOperateType(int operateType) {
        this.operateType = operateType;
    }

    public int getTaskStatus() {
        return taskStatus;
    }

    public void setTaskStatus(int taskStatus) {
        this.taskStatus = taskStatus;
    }

    public int getCount() {
        return count;
    }

    public void setCount(int count) {
        this.count = count;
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
