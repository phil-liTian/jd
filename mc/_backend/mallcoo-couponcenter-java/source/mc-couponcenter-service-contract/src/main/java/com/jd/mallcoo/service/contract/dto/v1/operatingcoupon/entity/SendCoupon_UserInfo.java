package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 用户信息实体-[多券领取接口]
 */
@ApiModel("用户信息实体-[多券领取接口]")
public class SendCoupon_UserInfo {

    /**
     * 事务ID【非必传】
     */
    @ApiModelProperty(value = "事务ID【非必传】", required = false)
    private String BussinessID;

    /**
     * 追踪ID【必填】【不可重复】
     */
    @ApiModelProperty(value = "追踪ID【必填】【不可重复】", required = true)
    private String TraceID;

    /**
     * 单张券订单号【目前无需业务赋值，由券中心自动生成】【全局唯一】
     */
    @ApiModelProperty(value = "单张券订单号【目前无需业务赋值，由券中心自动生成】【全局唯一】", required = false)
    private String OrderNo;

    /**
     * 投放ID【必填】
     */
    @ApiModelProperty(value = "投放ID【必填】", required = true)
    private long PICMID;

    /**
     * 用户ID【必填】
     */
    @ApiModelProperty(value = "用户ID【必填】", required = true)
    private long UserID;

    /**
     * 用户RefID【建议尽量填写】【比如发微信券时，填用户的微信OpenID，发支付宝券时，填用户的支付宝OpenID等】
     */
    @ApiModelProperty(value = "用户RefID【建议尽量填写】【比如发微信券时，填用户的微信OpenID，发支付宝券时，填用户的支付宝OpenID等】", required = false)
    private String UserRefID;

    /**
     * 用户姓名【选填】
     */
    @ApiModelProperty(value = "用户姓名【选填】", required = false)
    private String UserName;

    /**
     * 昵称【选填】
     */
    @ApiModelProperty(value = "昵称【选填】", required = false)
    private String NickName;

    /**
     * 会员卡号【选填】
     */
    @ApiModelProperty(value = "会员卡号【选填】", required = false)
    private String CardNo;

    /**
     * 手机号码【选填】
     */
    @ApiModelProperty(value = "手机号码【选填】", required = false)
    private String Mobile;

    /**
     * 券启用时间【场次券类型专用 且 必填】
     */
    @ApiModelProperty(value = "券启用时间【场次券类型专用 且 必填】", required = true)
    private LocalDateTime EnableTimeC;

    /**
     * 券过期时间【场次券类型专用 且 必填】
     */
    @ApiModelProperty(value = "券过期时间【场次券类型专用 且 必填】", required = true)
    private LocalDateTime OverdueTimeC;

    /**
     * 券场次信息描述【场次券类型专用，选填】
     */
    @ApiModelProperty(value = "券场次信息描述【场次券类型专用，选填】", required = false)
    private String EntranceVoucherInfo;

    /**
     * 备用字段集合，多个按顺序传入【目前场次券类型专用，选填】
     */
    @ApiModelProperty(value = "备用字段集合，多个按顺序传入【目前场次券类型专用，选填】", required = false)
    private List<RemarkNode> RemarkNodeList;

    public String getBussinessID() {
        return BussinessID;
    }

    public void setBussinessID(String bussinessID) {
        BussinessID = bussinessID;
    }

    public String getTraceID() {
        return TraceID;
    }

    public void setTraceID(String traceID) {
        TraceID = traceID;
    }

    public String getOrderNo() {
        return OrderNo;
    }

    public void setOrderNo(String orderNo) {
        OrderNo = orderNo;
    }

    public long getPICMID() {
        return PICMID;
    }

    public void setPICMID(long PICMID) {
        this.PICMID = PICMID;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long userID) {
        UserID = userID;
    }

    public String getUserRefID() {
        return UserRefID;
    }

    public void setUserRefID(String userRefID) {
        UserRefID = userRefID;
    }

    public String getUserName() {
        return UserName;
    }

    public void setUserName(String userName) {
        UserName = userName;
    }

    public String getNickName() {
        return NickName;
    }

    public void setNickName(String nickName) {
        NickName = nickName;
    }

    public String getCardNo() {
        return CardNo;
    }

    public void setCardNo(String cardNo) {
        CardNo = cardNo;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String mobile) {
        Mobile = mobile;
    }

    public LocalDateTime getEnableTimeC() {
        return EnableTimeC;
    }

    public void setEnableTimeC(LocalDateTime enableTimeC) {
        EnableTimeC = enableTimeC;
    }

    public LocalDateTime getOverdueTimeC() {
        return OverdueTimeC;
    }

    public void setOverdueTimeC(LocalDateTime overdueTimeC) {
        OverdueTimeC = overdueTimeC;
    }

    public String getEntranceVoucherInfo() {
        return EntranceVoucherInfo;
    }

    public void setEntranceVoucherInfo(String entranceVoucherInfo) {
        EntranceVoucherInfo = entranceVoucherInfo;
    }

    public List<RemarkNode> getRemarkNodeList() {
        return RemarkNodeList;
    }

    public void setRemarkNodeList(List<RemarkNode> remarkNodeList) {
        RemarkNodeList = remarkNodeList;
    }
}
