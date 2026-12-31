package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param;

/**
 * 我的券列表查询（支持多种组合条件，查询某个用户的券列表） 入参
 */
public class GetMyCouponListParam extends GetMyCouponListBaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * 每页展示条数【必填，最多每页展示 200 条】
     */
    private int PageSize;

    /**
     * 当前页最小ID【必填】[因为是倒序](首页则填写0)
     */
    private long MinID;

    public int getPageSize() {
        return PageSize;
    }

    public void setPageSize(int pageSize) {
        PageSize = pageSize;
    }

    public long getMinID() {
        return MinID;
    }

    public void setMinID(long minID) {
        MinID = minID;
    }
}