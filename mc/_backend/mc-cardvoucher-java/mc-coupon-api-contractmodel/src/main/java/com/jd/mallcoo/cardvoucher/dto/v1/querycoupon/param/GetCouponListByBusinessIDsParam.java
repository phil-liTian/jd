package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param;

import java.util.List;

import com.jd.mallcoo.cardvoucher.dto.BaseParam;

/**
 * 根据事务ID集合获取对应的卡券集合 入参
 */
public class GetCouponListByBusinessIDsParam extends BaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【必填】
     */
    private long MallID;

    /**
     * 用户ID【选填（填则查询此用户下的，不填则不分用户）】
     */
    private long UID;

    /**
     * 需要查询的事务ID集合【必填】
     */
    private List<String> BusinessIDList;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public long getUID() {
        return UID;
    }

    public void setUID(long uID) {
        UID = uID;
    }

    public List<String> getBusinessIDList() {
        return BusinessIDList;
    }

    public void setBusinessIDList(List<String> businessIDList) {
        BusinessIDList = businessIDList;
    }
}