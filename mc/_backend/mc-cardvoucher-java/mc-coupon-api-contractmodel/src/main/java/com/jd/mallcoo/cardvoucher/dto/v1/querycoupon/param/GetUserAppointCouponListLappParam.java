package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param;

import java.util.List;

import com.jd.mallcoo.cardvoucher.dto.BaseParam;

/**
 * 获取某商场下用户指定的券 入参
 */
public class GetUserAppointCouponListLappParam extends BaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     */
    private long MallID;

    /**
     * 用户ID
     */
    private long UserID;

    /**
     * 券ID集合
     */
    private List<Long> CVIIDList;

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

    public List<Long> getCVIIDList() {
        return CVIIDList;
    }

    public void setCVIIDList(List<Long> cVIIDList) {
        CVIIDList = cVIIDList;
    }
}