package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;

/**
 * 多券领取接口
 */
@ApiModel("多券领取接口")
public class SendCouponModel {

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "事务ID", required = false)
    private String BussinessID;

    @ApiModelProperty(value = "追踪ID", required = false)
    private String TraceID;

    @ApiModelProperty(value = "投放ID", required = false)
    private long PICMID;

    @ApiModelProperty(value = "领券返回状态（APIClientCode枚举）", required = false)
    private int Code;

    @ApiModelProperty(value = "领券返回状态描述", required = false)
    private String CodeMsg;

    @ApiModelProperty(value = "券ID", required = false)
    private long CVIID;

    @ApiModelProperty(value = "券模板ID", required = false)
    private long CVRID;

    @ApiModelProperty(value = "卡券类型（CardVoucherType枚举）", required = false)
    private int Type;

    @ApiModelProperty(value = "券码展示方式（CouponShowType枚举）", required = false)
    private int ShowType;

    @ApiModelProperty(value = "验证码（当前正在使用的码）", required = false)
    private String VCode;

    @ApiModelProperty(value = "券平台自己的码", required = false)
    private String PlatformVCode;

    @ApiModelProperty(value = "券中心生成的唯一码", required = false)
    private String CenterVCode;

    @ApiModelProperty(value = "启用时间", required = false)
    private LocalDateTime EnableTime;

    @ApiModelProperty(value = "过期时间", required = false)
    private LocalDateTime OverdueTime;

    @ApiModelProperty(value = "券平台类别（PlatformType枚举）", required = false)
    private int PlatformType;

    @ApiModelProperty(value = "券发放结果（SendResultStatus枚举）", required = false)
    private int SendResult;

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

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }

    public String getPlatformVCode() {
        return PlatformVCode;
    }

    public void setPlatformVCode(String PlatformVCode) {
        this.PlatformVCode = PlatformVCode;
    }

    public String getCenterVCode() {
        return CenterVCode;
    }

    public void setCenterVCode(String CenterVCode) {
        this.CenterVCode = CenterVCode;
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

    public int getPlatformType() {
        return PlatformType;
    }

    public void setPlatformType(int PlatformType) {
        this.PlatformType = PlatformType;
    }

    public int getSendResult() {
        return SendResult;
    }

    public void setSendResult(int SendResult) {
        this.SendResult = SendResult;
    }
}
