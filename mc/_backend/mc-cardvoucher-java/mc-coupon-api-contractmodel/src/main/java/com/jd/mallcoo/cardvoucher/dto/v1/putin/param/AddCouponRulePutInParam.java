package com.jd.mallcoo.cardvoucher.dto.v1.putin.param;

import com.jd.mallcoo.cardvoucher.dto.BaseParam;

/**
 * [新增券模板投放接口]参数
 */
public class AddCouponRulePutInParam extends BaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【必填】
     */
    private long MallID;

    /**
     * 券模板ID【必填】
     */
    private long CouponRuleID;

    /**
     * 投放渠道ID【必填】【找券系统负责人获取渠道ID】
     */
    private long PutInChannelID;

    /**
     * 库存总数(大于等于0)【必填】
     */
    private int StoreCount;

    /**
     * 每人最多领取数量（输入数字正整数）【必填】
     */
    private int EPMaxGet;

    /**
     * 是否开启每人无限领取【必填】
     */
    private boolean IsEPMaxGetInfinite;

    /**
     * 每日最多领取数量（输入数字正整数）【必填】
     */
    private int EDMaxGet;

    /**
     * 是否开启每日无限领取【必填】
     */
    private boolean IsEDMaxGetInfinite;

    /**
     * 第三方ID【各个子系统唯一ID(一级渠道ID)】
     */
    private Object ThirdPartyID;

    /**
     * 第三方名称
     */
    private String ThirdPartyName;

    /**
     * 第三方ID子项ID【比如优惠的奖励计划ID(二级渠道ID)】
     */
    private Object ThirdPartyItemID;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public long getCouponRuleID() {
        return CouponRuleID;
    }

    public void setCouponRuleID(long couponRuleID) {
        CouponRuleID = couponRuleID;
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

    public void setEPMaxGet(int ePMaxGet) {
        EPMaxGet = ePMaxGet;
    }

    public boolean isIsEPMaxGetInfinite() {
        return IsEPMaxGetInfinite;
    }

    public void setIsEPMaxGetInfinite(boolean isEPMaxGetInfinite) {
        IsEPMaxGetInfinite = isEPMaxGetInfinite;
    }

    public int getEDMaxGet() {
        return EDMaxGet;
    }

    public void setEDMaxGet(int eDMaxGet) {
        EDMaxGet = eDMaxGet;
    }

    public boolean isIsEDMaxGetInfinite() {
        return IsEDMaxGetInfinite;
    }

    public void setIsEDMaxGetInfinite(boolean isEDMaxGetInfinite) {
        IsEDMaxGetInfinite = isEDMaxGetInfinite;
    }

    public Object getThirdPartyID() {
        return ThirdPartyID;
    }

    public void setThirdPartyID(Object thirdPartyID) {
        ThirdPartyID = thirdPartyID;
    }

    public String getThirdPartyName() {
        return ThirdPartyName;
    }

    public void setThirdPartyName(String thirdPartyName) {
        ThirdPartyName = thirdPartyName;
    }

    public Object getThirdPartyItemID() {
        return ThirdPartyItemID;
    }

    public void setThirdPartyItemID(Object thirdPartyItemID) {
        ThirdPartyItemID = thirdPartyItemID;
    }
}