package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param;

import com.jd.mallcoo.cardvoucher.dto.BaseParam;

/**
 * 根据UID查询该用户所有指定的券
 */
public class CouponPageByUIDParam extends BaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * UserID
     */
    private long UserID;

    /**
     * MallID
     */
    private long MallID;

    /**
     * 券类型【选填（不填则默认传全部）】
     */
    private Integer CardVoucherType;

    /**
     * 券使用状态【选填（不填则默认为待使用）】
     * 备注：筛选券状态为正常，领取状态为已领取的券
     */
    private Integer UseCouponState;

    /**
     * 查询小于XX券ID的数据【必填】（首页则填写0）【分页查询这里传入的是上次请求返回结果中最小的那个券ID即可】
     */
    private long MinID;

    /**
     * 每页查询数量【选填（不传默认10条）】
     */
    private int PageSize;

    /**
     * 默认构造函数
     */
    public CouponPageByUIDParam() {
        // 默认 全部分类
        CardVoucherType = 0;
        // 默认 未使用
        UseCouponState = 1;
        PageSize = 10;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long userID) {
        UserID = userID;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public Integer getCardVoucherType() {
        return CardVoucherType;
    }

    public void setCardVoucherType(Integer cardVoucherType) {
        CardVoucherType = cardVoucherType;
    }

    public Integer getUseCouponState() {
        return UseCouponState;
    }

    public void setUseCouponState(Integer useCouponState) {
        UseCouponState = useCouponState;
    }

    public long getMinID() {
        return MinID;
    }

    public void setMinID(long minID) {
        MinID = minID;
    }

    public int getPageSize() {
        return PageSize;
    }

    public void setPageSize(int pageSize) {
        PageSize = pageSize;
    }
}