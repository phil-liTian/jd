package com.jd.mallcoo.service.contract.dto.v1.putin.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 卡券投放Entity
 */
@ApiModel("卡券投放Entity")
public class PutInCouponEntity {

    @ApiModelProperty(value = "投放ID【新增不填】【修改、删除必填】", required = false)
    private long ID;

    @ApiModelProperty(value = "卡券模板ID【新增必填】【修改、删除不填】", required = false)
    private long CardVoucherRuleID;

    @ApiModelProperty(value = "卡券类型（CardVoucherType枚举）", required = false)
    private int Type;

    @ApiModelProperty(value = "投放渠道ID 1：微信 2：活动 3：优惠 4：团购 5：抽奖 6：签到 7：猫管家发券 8：打印发券 9：后台发券、10：积分换礼、11：问卷调查、12：开放平台、13：兑换码、14：满赠、15：礼品卡促销、16：自动化营销、17：运动云勋章、18：邀请、19：生日礼、20：升级礼 21：开卡、22：IMS主动、23：IMS自动实时、24：IMS自动定时、25：电商、26：青蛙券、27：社群、28：IMS主动(集团) 29：IMS自动实时(集团)、30：IMS自动定时(集团)、31：满赠(集团)、32：套餐大礼包、33：定制扫码积分、34：营销游戏、35：白得 36：领券中心、37：定制任务机制系统、38：天环广场试用商品券、39：天环广场试用奖励、40：勋章、41：IFS定制消费积分换券、42：前滩太古里-智能跑道 43：IFS定制Office Club会员发券、44：券码添加、45：领取码添加、46：定制积分换礼活动、47：荟聚服务-物品领取、48：荟聚服务-礼品包装、49：渝北吾悦-到店打卡、50：吾悦-商户券营销、51：渝北吾悦-预约抽签、53：尚嘉中心-消费返现、54：成都天府大悦城-定制新人礼 55：企业微信、56：支付宝专用金、57：定制发券、58：星河-提货卡、59：电商（抖音）", required = false)
    private long PutInChannelID;

    @ApiModelProperty(value = "新增时传投放库存，修改的时候传修改库存量（+为加，-为减），删除的时候不需要传入", required = false)
    private int StoreCount;

    @ApiModelProperty(value = "每人最多领取数量（输入数字正整数）", required = false)
    private int EPMaxGet;

    @ApiModelProperty(value = "是否开启每人无限领取", required = false)
    private boolean IsEPMaxGetInfinite;

    @ApiModelProperty(value = "每日最多领取数量（输入数字正整数）", required = false)
    private int EDMaxGet;

    @ApiModelProperty(value = "是否开启每日无限领取", required = false)
    private boolean IsEDMaxGetInfinite;

    @ApiModelProperty(value = "每人每日最多领取数量（输入数字正整数）", required = false)
    private int EPEDMaxGet;

    @ApiModelProperty(value = "是否开启每人每日无限领取", required = false)
    private Boolean IsEPEDMaxGetInfinite;

    @ApiModelProperty(value = "第三方ID【各个子系统唯一ID】", required = false)
    private String ThirdPartyID;

    @ApiModelProperty(value = "第三方名称", required = false)
    private String ThirdPartyName;

    @ApiModelProperty(value = "第三方ID子项ID(比如优惠的奖励计划ID)", required = false)
    private String ThirdPartyItemID;

    public long getID() {
        return ID;
    }

    public void setID(long ID) {
        this.ID = ID;
    }

    public long getCardVoucherRuleID() {
        return CardVoucherRuleID;
    }

    public void setCardVoucherRuleID(long cardVoucherRuleID) {
        CardVoucherRuleID = cardVoucherRuleID;
    }

    public int getType() {
        return Type;
    }

    public void setType(int type) {
        Type = type;
    }

    public long getPutInChannelID() {
        return PutInChannelID;
    }

    public void setPutInChannelID(long putInChannelID) {
        PutInChannelID = putInChannelID;
    }

    public int getStoreCount() {
        return StoreCount;
    }

    public void setStoreCount(int storeCount) {
        StoreCount = storeCount;
    }

    public int getEPMaxGet() {
        return EPMaxGet;
    }

    public void setEPMaxGet(int EPMaxGet) {
        this.EPMaxGet = EPMaxGet;
    }

    public boolean getIsEPMaxGetInfinite() {
        return IsEPMaxGetInfinite;
    }

    public void setIsEPMaxGetInfinite(boolean EPMaxGetInfinite) {
        IsEPMaxGetInfinite = EPMaxGetInfinite;
    }

    public int getEDMaxGet() {
        return EDMaxGet;
    }

    public void setEDMaxGet(int EDMaxGet) {
        this.EDMaxGet = EDMaxGet;
    }

    public boolean getIsEDMaxGetInfinite() {
        return IsEDMaxGetInfinite;
    }

    public void setIsEDMaxGetInfinite(boolean EDMaxGetInfinite) {
        IsEDMaxGetInfinite = EDMaxGetInfinite;
    }

    public int getEPEDMaxGet() {
        return EPEDMaxGet;
    }

    public void setEPEDMaxGet(int EPEDMaxGet) {
        this.EPEDMaxGet = EPEDMaxGet;
    }

    public Boolean getIsEPEDMaxGetInfinite() {
        return IsEPEDMaxGetInfinite;
    }

    public void setIsEPEDMaxGetInfinite(Boolean EPEDMaxGetInfinite) {
        IsEPEDMaxGetInfinite = EPEDMaxGetInfinite;
    }

    public String getThirdPartyID() {
        return ThirdPartyID;
    }

    public void setThirdPartyID(String thirdPartyID) {
        ThirdPartyID = thirdPartyID;
    }

    public String getThirdPartyName() {
        return ThirdPartyName;
    }

    public void setThirdPartyName(String thirdPartyName) {
        ThirdPartyName = thirdPartyName;
    }

    public String getThirdPartyItemID() {
        return ThirdPartyItemID;
    }

    public void setThirdPartyItemID(String thirdPartyItemID) {
        ThirdPartyItemID = thirdPartyItemID;
    }

    public PutInCouponEntity() {
        IsEDMaxGetInfinite = false;
        IsEPMaxGetInfinite = false;
    }
}
