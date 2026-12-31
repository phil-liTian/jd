package com.jd.mallcoo.cardvoucher.dto.v1.putin.entity;

import java.io.Serializable;

/**
 * 投放信息集合-[更新券模板投放信息接口]
 */
public class PutInInfoUpdateCouponRulePutIn implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 投放ID
     */
    private long PutInID;

    /**
     * 库存总数(正数加，负数减，0代表不变)【必填】
     */
    private Integer StoreCount;

    /**
     * 每人最多领取数量(输入正整数代表直接被改变，输入null代表不变)【必填】
     */
    private Integer EPMaxGet;

    /**
     * 是否开启每人无限领取(输入null代表不变)【必填】
     */
    private Boolean IsEPMaxGetInfinite;

    /**
     * 每日最多领取数量（输入数字正整数，输入null代表不变）【必填】
     */
    private Integer EDMaxGet;

    /**
     * 是否开启每日无限领取(输入null代表不变)【必填】
     */
    private Boolean IsEDMaxGetInfinite;

    public long getPutInID() {
        return PutInID;
    }

    public void setPutInID(long putInID) {
        PutInID = putInID;
    }

    public Integer getStoreCount() {
        return StoreCount;
    }

    public void setStoreCount(Integer storeCount) {
        StoreCount = storeCount;
    }

    public Integer getEPMaxGet() {
        return EPMaxGet;
    }

    public void setEPMaxGet(Integer ePMaxGet) {
        EPMaxGet = ePMaxGet;
    }

    public Boolean getIsEPMaxGetInfinite() {
        return IsEPMaxGetInfinite;
    }

    public void setIsEPMaxGetInfinite(Boolean isEPMaxGetInfinite) {
        IsEPMaxGetInfinite = isEPMaxGetInfinite;
    }

    public Integer getEDMaxGet() {
        return EDMaxGet;
    }

    public void setEDMaxGet(Integer eDMaxGet) {
        EDMaxGet = eDMaxGet;
    }

    public Boolean getIsEDMaxGetInfinite() {
        return IsEDMaxGetInfinite;
    }

    public void setIsEDMaxGetInfinite(Boolean isEDMaxGetInfinite) {
        IsEDMaxGetInfinite = isEDMaxGetInfinite;
    }
}