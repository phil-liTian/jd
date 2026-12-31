package com.jd.mallcoo.pojo.taskz;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 异步发券任务明细表
 */
@Document(collection = "SendCouponTaskDetail")
public class SendCouponTaskDetail {

    /**
     * 主键
     */
    @Id
    private String id;

    /**
     * 异步发券任务表主键ID（SendCouponTask.ID）
     */
    @Field("SCTID")
    private String sctid;

    /**
     * 券追踪ID（CardVoucherInfo.TraceID）
     */
    @Field("TraceID")
    private String traceID;

    /**
     * 事务ID【非必传】
     */
    @Field("BussinessID")
    private String bussinessID;

    /**
     * 单张券订单号
     */
    @Field("OrderNo")
    private String orderNo;

    /**
     * 投放ID【必填】
     */
    @Field("PICMID")
    private long picmid;

    /**
     * 用户ID【必填】
     */
    @Field("UserID")
    private long userID;

    /**
     * 用户RefID【建议尽量填写】【比如发微信券时，填用户的微信OpenID，发支付宝券时，填用户的支付宝OpenID等】
     */
    @Field("UserRefID")
    private String userRefID;

    /**
     * 用户姓名【选填】
     */
    @Field("UserName")
    private String userName;

    /**
     * 昵称【选填】
     */
    @Field("NickName")
    private String nickName;

    /**
     * 会员卡号【选填】
     */
    @Field("CardNo")
    private String cardNo;

    /**
     * 手机号码【选填】
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 券启用时间【场次券类型专用 且 必填】
     */
    @Field("EnableTimeC")
    private LocalDateTime enableTimeC;

    /**
     * 券过期时间【场次券类型专用 且 必填】
     */
    @Field("OverdueTimeC")
    private LocalDateTime overdueTimeC;

    /**
     * 券场次信息描述【场次券类型专用】
     */
    @Field("EntranceVoucherInfo")
    private String entranceVoucherInfo;

    /**
     * 券ID（发券成功有值）
     */
    @Field("CouponID")
    private long couponID;

    /**
     * 发券结果Code
     */
    @Field("Code")
    private int code;

    /**
     * 发券结果Code描述
     */
    @Field("CodeMsg")
    private String codeMsg;

    // Getters and Setters

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getSCTID() {
        return sctid;
    }

    public void setSCTID(String sctid) {
        this.sctid = sctid;
    }

    public String getTraceID() {
        return this.traceID;
    }

    public void setTraceID(String traceID) {
        this.traceID = traceID;
    }

    public String getBussinessID() {
        return this.bussinessID;
    }

    public void setBussinessID(String bussinessID) {
        this.bussinessID = bussinessID;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public long getPICMID() {
        return picmid;
    }

    public void setPICMID(long picmid) {
        this.picmid = picmid;
    }

    public long getUserID() {
        return this.userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getUserRefID() {
        return this.userRefID;
    }

    public void setUserRefID(String userRefID) {
        this.userRefID = userRefID;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public LocalDateTime getEnableTimeC() {
        return enableTimeC;
    }

    public void setEnableTimeC(LocalDateTime enableTimeC) {
        this.enableTimeC = enableTimeC;
    }

    public LocalDateTime getOverdueTimeC() {
        return overdueTimeC;
    }

    public void setOverdueTimeC(LocalDateTime overdueTimeC) {
        this.overdueTimeC = overdueTimeC;
    }

    public String getEntranceVoucherInfo() {
        return entranceVoucherInfo;
    }

    public void setEntranceVoucherInfo(String entranceVoucherInfo) {
        this.entranceVoucherInfo = entranceVoucherInfo;
    }

    public long getCouponID() {
        return this.couponID;
    }

    public void setCouponID(long couponID) {
        this.couponID = couponID;
    }

    public int getCode() {
        return code;
    }

    public void setCode(int code) {
        this.code = code;
    }

    public String getCodeMsg() {
        return codeMsg;
    }

    public void setCodeMsg(String codeMsg) {
        this.codeMsg = codeMsg;
    }
}
