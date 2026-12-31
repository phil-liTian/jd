package com.jd.mallcoo.custom.mp.contract.dto.huiju;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseEntityDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-04-12
 */
@ApiModel(value = "广播服务登记记录")
public class BroadcastRegistrationRecordDto extends BaseEntityDto {
    /**
     * 订单编号
     */
    @ApiModelProperty(value = "订单编号",name="OrderNo")
    @JsonProperty("OrderNo")
    private String orderNo;

    /**
     * 类别ID
     */
    @ApiModelProperty(value = "类别ID",name="CategoryId")
    @JsonProperty("CategoryId")
    private String categoryId;
    /**
     * 类别名称
     */
    @ApiModelProperty(value = "类别名称",name="CategoryName")
    @JsonProperty("CategoryName")
    private String categoryName;
    //region 用户信息
    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号",name="Mobile")
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 用户ID
     */
    @ApiModelProperty(value = "用户ID",name="UserId")
    @JsonProperty("UserId")
    private long userId;
    /**
     * 用户名
     */
    @ApiModelProperty(value = "用户名",name="UserName")
    @JsonProperty("UserName")
    private String  userName;
    //endregion

    //region 下单状态
    /**
     * 下单状态
     * -1：已取消
     * 0：无意义
     * 1:已下单
     */
    @ApiModelProperty(value = "下单状态(-1：已取消,0：无意义,1:已下单)",name="OrderStatus")
    @JsonProperty("OrderStatus")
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
    @ApiModelProperty(value = "审核状态(-1:审核驳回,0：无意义,1：待审核,2：审核通过)",name="AuditStatus")
    @JsonProperty("AuditStatus")
    private  int auditStatus;
    /**
     * 审核时间
     */
    @ApiModelProperty(value = "审核时间",name="AuditTime")
    @JsonProperty("AuditTime")
    private LocalDateTime auditTime;

    /**
     * 驳回原因
     */
    @ApiModelProperty(value = "驳回原因",name="RejectReason")
    @JsonProperty("RejectReason")
    private  String rejectReason;
    /**
     * 驳回原因
     */
    @JsonProperty(value = "PresetRejectReason")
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
    @ApiModelProperty(value = "广播状态（-1：取消广播，0：无意义，1：待广播，2：已广播）",name="BroadcastStatus")
    @JsonProperty("BroadcastStatus")
    private  int broadcastStatus;

    /**
     * 广播时间
     */
    @ApiModelProperty(value = "广播时间",name="BroadcastTime")
    @JsonProperty("BroadcastTime")
    private LocalDateTime broadcastTime;

    /**
     * 广播内容
     */
    @ApiModelProperty(value = "广播内容",name="BroadcastContent")
    @JsonProperty("BroadcastContent")
    private String broadcastContent;

    /**
     *广播备注
     */
    @ApiModelProperty(value = "广播备注",name="BroadcastsRemarks")
    @JsonProperty("BroadcastsRemarks")
    private String broadcastsRemarks;

    /**
     * 广播次数
     */
    @ApiModelProperty(value = "广播次数",name="BroadcastsNumber")
    @JsonProperty("BroadcastsNumber")
    private long broadcastsNumber;
    //endregion


    public String getPresetRejectReason() {
        return presetRejectReason;
    }

    public void setPresetRejectReason(String presetRejectReason) {
        this.presetRejectReason = presetRejectReason;
    }

    public long getBroadcastsNumber() {
        return broadcastsNumber;
    }

    public void setBroadcastsNumber(long broadcastsNumber) {
        this.broadcastsNumber = broadcastsNumber;
    }

    public String getBroadcastContent() {
        return broadcastContent;
    }

    public void setBroadcastContent(String broadcastContent) {
        this.broadcastContent = broadcastContent;
    }

    public String getBroadcastsRemarks() {
        return broadcastsRemarks;
    }

    public void setBroadcastsRemarks(String broadcastsRemarks) {
        this.broadcastsRemarks = broadcastsRemarks;
    }

    public String getRejectReason() {
        return rejectReason;
    }

    public void setRejectReason(String rejectReason) {
        this.rejectReason = rejectReason;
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
}
