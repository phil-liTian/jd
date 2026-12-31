package com.jd.mallcoo.settlement.contract.service.response;

import java.time.LocalDateTime;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 获取券结算明细分页列表接口 回参Model
 */
@ApiModel("获取券结算明细分页列表接口 回参Model")
public class CouponInfoModel {
    @ApiModelProperty(value = "主键ID", required = false)
    private long ID;

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "主数据项目ID", required = false)
    private String MainID;

    @ApiModelProperty(value = "商场名称", required = false)
    private String MallName;

    @ApiModelProperty(value = "券ID", required = false)
    private long CouponID;

    @ApiModelProperty(value = "券码", required = false)
    private String VCode;

    @ApiModelProperty(value = "卡券模板ID（券中心的模板ID）", required = false)
    private long CCRuleID;

    @ApiModelProperty(value = "核销时间", required = false)
    private LocalDateTime OperatorTime;

    @ApiModelProperty(value = "核销人名称", required = false)
    private String OperatorName;

    @ApiModelProperty(value = "核销商户名称", required = false)
    private String OperatorShopName;

    @ApiModelProperty(value = "核销商户主数据ID", required = false)
    private String OperatorShopID;

    @ApiModelProperty(value = "核销商场名称", required = false)
    private String OperatorMallName;

    @ApiModelProperty(value = "核销商场主数据ID", required = false)
    private String OperatorMallID;

    @ApiModelProperty(value = "用户ID", required = false)
    private long UserID;

    @ApiModelProperty(value = "券启用时间", required = false)
    private LocalDateTime EnableTime;

    @ApiModelProperty(value = "第三方ID", required = false)
    private String ThirdPartyID;

    @ApiModelProperty(value = "第三方名称", required = false)
    private String ThirdPartyName;

    @ApiModelProperty(value = "事务ID", required = false)
    private String BussinessID;

    @ApiModelProperty(value = "投放ID", required = false)
    private long PICID;

    @ApiModelProperty(value = "结算状态（SettlementStatus枚举）", required = false)
    private int SettlementStatus;

    @ApiModelProperty(value = "创建时间", required = false)
    private LocalDateTime CreateTime;

    public long getID() {
        return ID;
    }

    public void setID(long ID) {
        this.ID = ID;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public String getMainID() {
        return MainID;
    }

    public void setMainID(String MainID) {
        this.MainID = MainID;
    }

    public String getMallName() {
        return MallName;
    }

    public void setMallName(String MallName) {
        this.MallName = MallName;
    }

    public long getCouponID() {
        return CouponID;
    }

    public void setCouponID(long CouponID) {
        this.CouponID = CouponID;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }

    public long getCCRuleID() {
        return CCRuleID;
    }

    public void setCCRuleID(long CCRuleID) {
        this.CCRuleID = CCRuleID;
    }

    public LocalDateTime getOperatorTime() {
        return OperatorTime;
    }

    public void setOperatorTime(LocalDateTime OperatorTime) {
        this.OperatorTime = OperatorTime;
    }

    public String getOperatorName() {
        return OperatorName;
    }

    public void setOperatorName(String OperatorName) {
        this.OperatorName = OperatorName;
    }

    public String getOperatorShopName() {
        return OperatorShopName;
    }

    public void setOperatorShopName(String OperatorShopName) {
        this.OperatorShopName = OperatorShopName;
    }

    public String getOperatorShopID() {
        return OperatorShopID;
    }

    public void setOperatorShopID(String OperatorShopID) {
        this.OperatorShopID = OperatorShopID;
    }

    public String getOperatorMallName() {
        return OperatorMallName;
    }

    public void setOperatorMallName(String OperatorMallName) {
        this.OperatorMallName = OperatorMallName;
    }

    public String getOperatorMallID() {
        return OperatorMallID;
    }

    public void setOperatorMallID(String OperatorMallID) {
        this.OperatorMallID = OperatorMallID;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long UserID) {
        this.UserID = UserID;
    }

    public LocalDateTime getEnableTime() {
        return EnableTime;
    }

    public void setEnableTime(LocalDateTime EnableTime) {
        this.EnableTime = EnableTime;
    }

    public String getThirdPartyID() {
        return ThirdPartyID;
    }

    public void setThirdPartyID(String ThirdPartyID) {
        this.ThirdPartyID = ThirdPartyID;
    }

    public String getThirdPartyName() {
        return ThirdPartyName;
    }

    public void setThirdPartyName(String ThirdPartyName) {
        this.ThirdPartyName = ThirdPartyName;
    }

    public String getBussinessID() {
        return BussinessID;
    }

    public void setBussinessID(String BussinessID) {
        this.BussinessID = BussinessID;
    }

    public long getPICID() {
        return PICID;
    }

    public void setPICID(long PICID) {
        this.PICID = PICID;
    }

    public int getSettlementStatus() {
        return SettlementStatus;
    }

    public void setSettlementStatus(int SettlementStatus) {
        this.SettlementStatus = SettlementStatus;
    }

    public LocalDateTime getCreateTime() {
        return CreateTime;
    }

    public void setCreateTime(LocalDateTime CreateTime) {
        this.CreateTime = CreateTime;
    }
}
