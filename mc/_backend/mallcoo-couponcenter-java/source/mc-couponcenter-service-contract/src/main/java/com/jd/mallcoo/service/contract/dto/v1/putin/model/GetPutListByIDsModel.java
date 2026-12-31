package com.jd.mallcoo.service.contract.dto.v1.putin.model;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 根据投放ID集合，获取对应的投放信息集合 回参
 */
@ApiModel("根据投放ID集合，获取对应的投放信息集合 回参")
public class GetPutListByIDsModel {

    @ApiModelProperty(value = "投放ID", required = false)
    private long ID;

    @ApiModelProperty(value = "卡券模板ID", required = false)
    private long CardVoucherRuleID;

    @ApiModelProperty(value = "卡券类型（CardVoucherType枚举）", required = false)
    private int Type;

    @ApiModelProperty(value = "投放渠道ID", required = false)
    private long PutInChannelID;

    @ApiModelProperty(value = "库存总数(大于等于0)", required = false)
    private int StoreCount;

    @ApiModelProperty(value = "剩余库存", required = false)
    private int StoreOverGount;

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

    @ApiModelProperty(value = "是否开启每人每日无限领取（加“?”是为了兼容老的数据和操作）", required = false)
    private Boolean IsEPEDMaxGetInfinite;

    @ApiModelProperty(value = "券平台类别（PlatformType枚举）", required = false)
    private int PlatformType;

    @ApiModelProperty(value = "状态（State枚举）", required = false)
    private int State;

    public long getID() {
        return ID;
    }

    public void setID(long ID) {
        this.ID = ID;
    }

    public long getCardVoucherRuleID() {
        return CardVoucherRuleID;
    }

    public void setCardVoucherRuleID(long CardVoucherRuleID) {
        this.CardVoucherRuleID = CardVoucherRuleID;
    }

    public int getType() {
        return Type;
    }

    public void setType(int Type) {
        this.Type = Type;
    }

    public long getPutInChannelID() {
        return PutInChannelID;
    }

    public void setPutInChannelID(long PutInChannelID) {
        this.PutInChannelID = PutInChannelID;
    }

    public int getStoreCount() {
        return StoreCount;
    }

    public void setStoreCount(int StoreCount) {
        this.StoreCount = StoreCount;
    }

    public int getStoreOverGount() {
        return StoreOverGount;
    }

    public void setStoreOverGount(int StoreOverGount) {
        this.StoreOverGount = StoreOverGount;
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

    public void setIsEPMaxGetInfinite(boolean IsEPMaxGetInfinite) {
        this.IsEPMaxGetInfinite = IsEPMaxGetInfinite;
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

    public void setIsEDMaxGetInfinite(boolean IsEDMaxGetInfinite) {
        this.IsEDMaxGetInfinite = IsEDMaxGetInfinite;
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

    public void setIsEPEDMaxGetInfinite(Boolean IsEPEDMaxGetInfinite) {
        this.IsEPEDMaxGetInfinite = IsEPEDMaxGetInfinite;
    }

    public int getPlatformType() {
        return PlatformType;
    }

    public void setPlatformType(int PlatformType) {
        this.PlatformType = PlatformType;
    }

    public int getState() {
        return State;
    }

    public void setState(int State) {
        this.State = State;
    }
}
