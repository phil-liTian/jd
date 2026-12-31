package com.jd.mallcoo.pojo.taskz;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 异步发券任务表
 */
@Document(collection = "SendCouponTask")
public class SendCouponTask {

    /**
     * 主键
     */
    @Id
    private String id;

    /**
     * 集团ID
     */
    @Field("GroupID")
    private long groupID;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallID;

    /**
     * 是否必须全部成功
     */
    @Field("IsAllSuccess")
    private boolean isAllSuccess;

    /**
     * 领取平台类型（CouponChangePlatformV2枚举）
     */
    @Field("ChangePlatform")
    private int changePlatform;

    /**
     * 操作渠道（CouponChangeChannelV2枚举）
     */
    @Field("ChangeChannel")
    private int changeChannel;

    /**
     * 领取状态（ReceiveState枚举）
     */
    @Field("ReceiveState")
    private int receiveState;

    /**
     * 发券人ID
     */
    @Field("ChangePeopleID")
    private long changePeopleID;

    /**
     * 发券人
     */
    @Field("ChangePeople")
    private String changePeople;

    /**
     * 发券商户ID
     */
    @Field("SendShopID")
    private long sendShopID;

    /**
     * 发券方
     */
    @Field("SendType")
    private int sendType;

    /**
     * 异步发券结果通知完整url
     */
    @Field("SendResultInformUrl")
    private String sendResultInformUrl;

    /**
     * 任务执行次数
     */
    @Field("Count")
    private int count;

    /**
     * 是否已推入hangfire（true：已推入，false：待推入）
     */
    @Field("IsPressIn")
    private boolean isPressIn;

    /**
     * 是否已锁定（true：锁定，false：未锁定）
     * 注：任务执行时，会将此列置为true
     */
    @Field("IsLock")
    private boolean isLock;

    /**
     * 发放状态
     */
    @Field("SendState")
    private int sendState;

    /**
     * 发放状态描述
     */
    @Field("SendStateMsg")
    private String sendStateMsg;

    /**
     * 发放结果（true：成功，false：失败）
     */
    @Field("SendSuccess")
    private boolean sendSuccess;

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

    /**
     * 构造函数
     */
    public SendCouponTask() {
        this.count = 0;
        this.sendSuccess = false;
        this.isPressIn = false;
        this.isLock = false;
        this.sendState = 1;
        this.createTime = LocalDateTime.now();
        this.updateTime = this.createTime;
    }

    // Getters and Setters

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public long getGroupID() {
        return this.groupID;
    }

    public void setGroupID(long groupID) {
        this.groupID = groupID;
    }

    public long getMallID() {
        return this.mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public boolean getIsAllSuccess() {
        return isAllSuccess;
    }

    public void setIsAllSuccess(boolean isAllSuccess) {
        this.isAllSuccess = isAllSuccess;
    }

    public int getChangePlatform() {
        return changePlatform;
    }

    public void setChangePlatform(int changePlatform) {
        this.changePlatform = changePlatform;
    }

    public int getChangeChannel() {
        return changeChannel;
    }

    public void setChangeChannel(int changeChannel) {
        this.changeChannel = changeChannel;
    }

    public int getReceiveState() {
        return receiveState;
    }

    public void setReceiveState(int receiveState) {
        this.receiveState = receiveState;
    }

    public long getChangePeopleID() {
        return this.changePeopleID;
    }

    public void setChangePeopleID(long changePeopleID) {
        this.changePeopleID = changePeopleID;
    }

    public long getSendShopID() {
        return this.sendShopID;
    }

    public void setSendShopID(long sendShopID) {
        this.sendShopID = sendShopID;
    }

    public String getChangePeople() {
        return changePeople;
    }

    public void setChangePeople(String changePeople) {
        this.changePeople = changePeople;
    }

    public int getSendType() {
        return sendType;
    }

    public void setSendType(int sendType) {
        this.sendType = sendType;
    }

    public String getSendResultInformUrl() {
        return sendResultInformUrl;
    }

    public void setSendResultInformUrl(String sendResultInformUrl) {
        this.sendResultInformUrl = sendResultInformUrl;
    }

    public int getCount() {
        return count;
    }

    public void setCount(int count) {
        this.count = count;
    }

    public boolean getIsPressIn() {
        return isPressIn;
    }

    public void setIsPressIn(boolean isPressIn) {
        this.isPressIn = isPressIn;
    }

    public boolean getIsLock() {
        return isLock;
    }

    public void setIsLock(boolean isLock) {
        this.isLock = isLock;
    }

    public int getSendState() {
        return sendState;
    }

    public void setSendState(int sendState) {
        this.sendState = sendState;
    }

    public String getSendStateMsg() {
        return sendStateMsg;
    }

    public void setSendStateMsg(String sendStateMsg) {
        this.sendStateMsg = sendStateMsg;
    }

    public boolean getSendSuccess() {
        return sendSuccess;
    }

    public void setSendSuccess(boolean sendSuccess) {
        this.sendSuccess = sendSuccess;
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
