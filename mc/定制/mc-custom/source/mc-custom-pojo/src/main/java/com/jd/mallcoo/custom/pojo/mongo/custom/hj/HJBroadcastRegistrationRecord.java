package com.jd.mallcoo.custom.pojo.mongo.custom.hj;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 广播登记记录
 * @author liuxiaoqing45
 * @date 2022-04-11
 */
@Document(collection = "HJBroadcastRegistrationRecord")
public class HJBroadcastRegistrationRecord extends BaseIDEntity {
    /**
     * 订单编号
     */
    @Field(value = "OrderNo")
    private String orderNo;
    /**
     * 类别ID
     */
    @Field(value = "CategoryId")
    private String categoryId;
    /**
     * 类别名称
     */
    @Field(value = "CategoryName")
    private String categoryName;

    //region 用户信息
    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;

   /**
    * 用户ID
    */
    @Field(value = "UserId")
    private long userId;
    /**
     * 用户名
     */
    @Field(value = "UserName")
    private String  userName;
    //endregion

    //region 下单状态
    /**
     * 下单状态
     * -1：已取消
     * 0：无意义
     * 1:已下单
     */
    @Field(value = "OrderStatus")
    private  int orderStatus;
    //endregion

    //region
    /**
     * 审核状态
     * -1:审核驳回
     * 0：无意义
     * 1：待审核
     * 2：审核通过
     */
    @Field(value = "AuditStatus")
    private  int auditStatus;
    /**
     * 审核时间
     */
    @Field(value = "AuditTime")
    private LocalDateTime auditTime;
    /**
     * 驳回原因
     */
    @Field(value = "RejectReason")
    private  String rejectReason;
    /**
     * 驳回原因
     */
    @Field(value = "PresetRejectReason")
    private String presetRejectReason;
    //endregion

    //region
    /**
     * 广播状态
     * -1：取消广播
     * 0：无意义
     * 1：待广播
     * 2：已广播
     */
    @Field(value = "BroadcastStatus")
    private  int broadcastStatus;

    /**
     * 广播时间
     */
    @Field(value = "BroadcastTime")
    private LocalDateTime broadcastTime;
    /**
     * 广播内容
     */
    @Field(value = "BroadcastContent")
    private String broadcastContent;

    /**
     * 广播次数
     */
    @Field(value = "BroadcastsNumber")
    private long broadcastsNumber;
    /**
     *广播备注
     */
    @Field(value = "BroadcastsRemarks")
    private String broadcastsRemarks;
    //endregion

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;
    ///**
    // * 失物名称
    // */
    //@Field(value = "LostArticleName")
    //private String lostArticleName;

    public String getPresetRejectReason() {
        return presetRejectReason;
    }

    public void setPresetRejectReason(String presetRejectReason) {
        this.presetRejectReason = presetRejectReason;
    }
    //
    //public String getLostArticleName() {
    //    return lostArticleName;
    //}
    //
    //public void setLostArticleName(String lostArticleName) {
    //    this.lostArticleName = lostArticleName;
    //}

    public String getBroadcastsRemarks() {
        return broadcastsRemarks;
    }

    public void setBroadcastsRemarks(String broadcastsRemarks) {
        this.broadcastsRemarks = broadcastsRemarks;
    }

    public long getBroadcastsNumber() {
        return broadcastsNumber;
    }

    public void setBroadcastsNumber(long broadcastsNumber) {
        this.broadcastsNumber = broadcastsNumber;
    }

    public String getRejectReason() {
        return rejectReason;
    }

    public void setRejectReason(String rejectReason) {
        this.rejectReason = rejectReason;
    }

    public String getBroadcastContent() {
        return broadcastContent;
    }

    public void setBroadcastContent(String broadcastContent) {
        this.broadcastContent = broadcastContent;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String categoryId) {
        this.categoryId = categoryId;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public int getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(int orderStatus) {
        this.orderStatus = orderStatus;
    }

    public int getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(int auditStatus) {
        this.auditStatus = auditStatus;
    }

    public LocalDateTime getAuditTime() {
        return auditTime;
    }

    public void setAuditTime(LocalDateTime auditTime) {
        this.auditTime = auditTime;
    }

    public int getBroadcastStatus() {
        return broadcastStatus;
    }

    public void setBroadcastStatus(int broadcastStatus) {
        this.broadcastStatus = broadcastStatus;
    }

    public LocalDateTime getBroadcastTime() {
        return broadcastTime;
    }

    public void setBroadcastTime(LocalDateTime broadcastTime) {
        this.broadcastTime = broadcastTime;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }
}
