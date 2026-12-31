package com.jd.mallcoo.service.inner.contract.v1.coupon.model;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;

/**
 * 发券返回 内部接口
 */
@ApiModel("发券返回 内部接口")
public class InnerSendCouponModel {
    /**
     * 商场ID
     */
    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    /**
     * 事务ID【三级渠道ID】
     */
    @ApiModelProperty(value = "事务ID【三级渠道ID】", required = false)
    private String BussinessID;

    /**
     * 追踪ID【四级渠道ID】
     */
    @ApiModelProperty(value = "追踪ID【四级渠道ID】", required = false)
    private String TraceID;

    /**
     * 投放ID
     */
    @ApiModelProperty(value = "投放ID", required = false)
    private long PICMID;

    /**
     * 领券返回状态
     * 枚举值说明：APIClientCode
     */
    @ApiModelProperty(value = "领券返回状态", required = false)
    private int Code;

    /**
     * 领券返回状态描述
     */
    @ApiModelProperty(value = "领券返回状态描述", required = false)
    private String CodeMsg;

    /**
     * 卡券ID（券模块自己生成的券ID，没有传0）
     */
    @ApiModelProperty(value = "卡券ID", required = false)
    private long CVIID;

    /**
     * 卡券模板ID（券模块自己的模板ID）
     */
    @ApiModelProperty(value = "卡券模板ID", required = false)
    private long CVRID;

    /**
     * 卡券类型
     * 枚举值说明：CardVoucherType
     */
    @ApiModelProperty(value = "卡券类型", required = false)
    private int Type;

    /**
     * 券码展示方式
     * 枚举值说明：CouponShowType
     */
    @ApiModelProperty(value = "券码展示方式", required = false)
    private int ShowType;

    /**
     * 使用码类别
     * 枚举值说明：UseVCodeType
     */
    @ApiModelProperty(value = "使用码类别", required = false)
    private int UseVCodeType;

    /**
     * 验证码（当前正在使用的验证码）
     */
    @ApiModelProperty(value = "验证码", required = false)
    private String VCode;

    /**
     * 用户ID
     */
    @ApiModelProperty(value = "用户ID", required = false)
    private long UserID;

    /**
     * 用户关联ID【微信OpenID、支付宝OpenID】
     */
    @ApiModelProperty(value = "用户关联ID", required = false)
    private String UserRefID;

    /**
     * 启用时间
     */
    @ApiModelProperty(value = "启用时间", required = false)
    private LocalDateTime EnableTime;

    /**
     * 过期时间
     */
    @ApiModelProperty(value = "过期时间", required = false)
    private LocalDateTime OverdueTime;

    /**
     * 领取状态
     * 枚举值说明：ReceiveState
     */
    @ApiModelProperty(value = "领取状态", required = false)
    private int ReceiveState;

    /**
     * 使用状态（单券状态）
     * 枚举值说明：UseCouponState
     */
    @ApiModelProperty(value = "使用状态", required = false)
    private int UseState;

    // Getters and Setters

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public String getBussinessID() {
        return BussinessID;
    }

    public void setBussinessID(String BussinessID) {
        this.BussinessID = BussinessID;
    }

    public String getTraceID() {
        return TraceID;
    }

    public void setTraceID(String TraceID) {
        this.TraceID = TraceID;
    }

    public long getPICMID() {
        return PICMID;
    }

    public void setPICMID(long PICMID) {
        this.PICMID = PICMID;
    }

    public int getCode() {
        return Code;
    }

    public void setCode(int Code) {
        this.Code = Code;
    }

    public String getCodeMsg() {
        return CodeMsg;
    }

    public void setCodeMsg(String CodeMsg) {
        this.CodeMsg = CodeMsg;
    }

    public long getCVIID() {
        return CVIID;
    }

    public void setCVIID(long CVIID) {
        this.CVIID = CVIID;
    }

    public long getCVRID() {
        return CVRID;
    }

    public void setCVRID(long CVRID) {
        this.CVRID = CVRID;
    }

    public int getType() {
        return Type;
    }

    public void setType(int Type) {
        this.Type = Type;
    }

    public int getShowType() {
        return ShowType;
    }

    public void setShowType(int ShowType) {
        this.ShowType = ShowType;
    }

    public int getUseVCodeType() {
        return UseVCodeType;
    }

    public void setUseVCodeType(int UseVCodeType) {
        this.UseVCodeType = UseVCodeType;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long UserID) {
        this.UserID = UserID;
    }

    public String getUserRefID() {
        return UserRefID;
    }

    public void setUserRefID(String UserRefID) {
        this.UserRefID = UserRefID;
    }

    public LocalDateTime getEnableTime() {
        return EnableTime;
    }

    public void setEnableTime(LocalDateTime EnableTime) {
        this.EnableTime = EnableTime;
    }

    public LocalDateTime getOverdueTime() {
        return OverdueTime;
    }

    public void setOverdueTime(LocalDateTime OverdueTime) {
        this.OverdueTime = OverdueTime;
    }

    public int getReceiveState() {
        return ReceiveState;
    }

    public void setReceiveState(int ReceiveState) {
        this.ReceiveState = ReceiveState;
    }

    public int getUseState() {
        return UseState;
    }

    public void setUseState(int UseState) {
        this.UseState = UseState;
    }
}
