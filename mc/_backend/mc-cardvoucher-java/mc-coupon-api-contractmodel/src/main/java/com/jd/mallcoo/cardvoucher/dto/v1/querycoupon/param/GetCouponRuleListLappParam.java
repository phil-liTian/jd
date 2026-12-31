package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param;

import java.util.List;

import com.jd.mallcoo.cardvoucher.dto.BaseParam;

/**
 * 获取可以显示在前台的卡券模板集合【C端接口】 入参
 */
public class GetCouponRuleListLappParam extends BaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【必填】
     */
    private long MallID;

    /**
     * 用户ID【选填】
     */
    private long UserID;

    /**
     * 券投放ID集合【必填】
     */
    private List<Long> PICMIDList;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long userID) {
        UserID = userID;
    }

    public List<Long> getPICMIDList() {
        return PICMIDList;
    }

    public void setPICMIDList(List<Long> pICMIDList) {
        PICMIDList = pICMIDList;
    }
}