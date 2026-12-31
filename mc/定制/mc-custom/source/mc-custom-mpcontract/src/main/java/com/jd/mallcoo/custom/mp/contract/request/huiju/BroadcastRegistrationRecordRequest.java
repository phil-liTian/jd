package com.jd.mallcoo.custom.mp.contract.request.huiju;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-04-12
 */
public class BroadcastRegistrationRecordRequest extends BasePageRequest {
    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号",name="Mobile")
    @JsonProperty("Mobile")
    private String mobile;
    /**
     * 用户名
     */
    @ApiModelProperty(value = "用户名",name="UserName")
    @JsonProperty("UserName")
    private String  userName;
    /**
     * 广播类型
     */
    @ApiModelProperty(value = "广播类型",name="CategoryId")
    @JsonProperty("CategoryId")
    private String categoryId;
    /**
     * 下单状态
     * -1：已取消
     * 0：无意义
     * 1:已下单
     */
    @ApiModelProperty(value = "下单状态(-1：已取消,0：无意义,1:已下单)",name="OrderStatus")
    @JsonProperty("OrderStatus")
    private  Integer orderStatus;

    /**
     * 审核状态
     * -1:审核驳回
     * 0：无意义
     * 1：待审核
     * 2：审核通过
     */
    @ApiModelProperty(value = "审核状态(-1:审核驳回,0：无意义,1：待审核,2：审核通过)",name="AuditStatus")
    @JsonProperty("AuditStatus")
    private  Integer auditStatus;
    /**
     * 广播状态
     * -1：取消广播
     * 0：无意义
     * 1：待广播
     * 2：已广播
     */
    @ApiModelProperty(value = "广播状态（-1：取消广播，0：无意义，1：待广播，2：已广播）",name="BroadcastStatus")
    @JsonProperty("BroadcastStatus")
    private  Integer broadcastStatus;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String categoryId) {
        this.categoryId = categoryId;
    }

    public Integer getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(Integer orderStatus) {
        this.orderStatus = orderStatus;
    }

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }

    public Integer getBroadcastStatus() {
        return broadcastStatus;
    }

    public void setBroadcastStatus(Integer broadcastStatus) {
        this.broadcastStatus = broadcastStatus;
    }
}
