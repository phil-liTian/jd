package com.jd.mallcoo.service.inner.contract.v1.coupon.model;

import com.jd.mallcoo.service.inner.contract.v1.coupon.entity.InnerCouponAffiliate_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 获取券明细信息 内部回参
 */
@ApiModel("获取券明细信息 内部回参")
public class InnerCouponDetailModel {

    @ApiModelProperty(value = "卡券类型", required = false)
    private Integer Type;

    @ApiModelProperty(value = "卡券名称", required = false)
    private String Name;

    // 用户相关信息

    @ApiModelProperty(value = "昵称", required = false)
    private String NickName;

    @ApiModelProperty(value = "会员号", required = false)
    private String CardNo;

    @ApiModelProperty(value = "手机号码", required = false)
    private String Mobile;

    // 核销相关信息

    @ApiModelProperty(value = "核销方（1:不用核销 2：商场 3：商家）", required = false)
    private Integer Verification;

    @ApiModelProperty(value = "删除时间", required = false)
    private LocalDateTime DelTime;

    @ApiModelProperty(value = "启用时间", required = false)
    private LocalDateTime EnableTime;

    @ApiModelProperty(value = "过期时间", required = false)
    private LocalDateTime OverdueTime;

    @ApiModelProperty(value = "使用状态（单券状态）", required = false)
    private Integer UseState;

    @ApiModelProperty(value = "批次编号", required = false)
    private String BatchNO;

    @ApiModelProperty(value = "可核销的商场ID集合", required = false)
    private List<Long> JoinMallIDList;

    @ApiModelProperty(value = "核销商户版本ID", required = false)
    private long VerifiRuleVersionID;

    // 补差相关配置

    @ApiModelProperty(value = "是否支持优惠金额补差", required = false)
    private boolean IsCompensation;

    @ApiModelProperty(value = "是否开启按补贴比例配置补差", required = false)
    private boolean IsCompenScale;

    // 券消息提醒配置

    @ApiModelProperty(value = "是否开启券过期提醒（true：开启，false：不开启）", required = false)
    private boolean IsExpireMsg;

    @ApiModelProperty(value = "券附属规则信息", required = false)
    private InnerCouponAffiliate_Out InnerCouponAffiliate;

    // Getters and Setters

    public Integer getType() {
        return Type;
    }

    public void setType(Integer Type) {
        this.Type = Type;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getNickName() {
        return NickName;
    }

    public void setNickName(String NickName) {
        this.NickName = NickName;
    }

    public String getCardNo() {
        return CardNo;
    }

    public void setCardNo(String CardNo) {
        this.CardNo = CardNo;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String Mobile) {
        this.Mobile = Mobile;
    }

    public Integer getVerification() {
        return Verification;
    }

    public void setVerification(Integer Verification) {
        this.Verification = Verification;
    }

    public LocalDateTime getDelTime() {
        return DelTime;
    }

    public void setDelTime(LocalDateTime DelTime) {
        this.DelTime = DelTime;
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

    public Integer getUseState() {
        return UseState;
    }

    public void setUseState(Integer UseState) {
        this.UseState = UseState;
    }

    public String getBatchNO() {
        return BatchNO;
    }

    public void setBatchNO(String BatchNO) {
        this.BatchNO = BatchNO;
    }

    public List<Long> getJoinMallIDList() {
        return JoinMallIDList;
    }

    public void setJoinMallIDList(List<Long> JoinMallIDList) {
        this.JoinMallIDList = JoinMallIDList;
    }

    public long getVerifiRuleVersionID() {
        return VerifiRuleVersionID;
    }

    public void setVerifiRuleVersionID(long VerifiRuleVersionID) {
        this.VerifiRuleVersionID = VerifiRuleVersionID;
    }

    public boolean getIsCompensation() {
        return IsCompensation;
    }

    public void setIsCompensation(boolean IsCompensation) {
        this.IsCompensation = IsCompensation;
    }

    public boolean getIsCompenScale() {
        return IsCompenScale;
    }

    public void setIsCompenScale(boolean IsCompenScale) {
        this.IsCompenScale = IsCompenScale;
    }

    public boolean getIsExpireMsg() {
        return IsExpireMsg;
    }

    public void setIsExpireMsg(boolean IsExpireMsg) {
        this.IsExpireMsg = IsExpireMsg;
    }

    public InnerCouponAffiliate_Out getInnerCouponAffiliate() {
        return InnerCouponAffiliate;
    }

    public void setInnerCouponAffiliate(InnerCouponAffiliate_Out InnerCouponAffiliate) {
        this.InnerCouponAffiliate = InnerCouponAffiliate;
    }
}
