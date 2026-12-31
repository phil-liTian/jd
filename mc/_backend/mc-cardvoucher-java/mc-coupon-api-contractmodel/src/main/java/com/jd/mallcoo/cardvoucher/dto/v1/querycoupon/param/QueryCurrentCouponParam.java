package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param;

import com.jd.mallcoo.cardvoucher.dto.BaseParam;

/**
 * 查询当前用户当前时间点可以使用的优惠券列表
 */
public class QueryCurrentCouponParam extends BaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * 卡券模板ID
     */
    private long CardVoucherRuleID;

    /**
     * 卡券类型
     */
    private Integer Type;

    /**
     * 平台类型（领取平台）
     */
    private Integer OPType;

    /**
     * 渠道ID
     */
    private long PutInChannelID;

    /**
     * 商场ID【必填】
     */
    private long MallID;

    /**
     * 用户ID【必填】
     */
    private long UserID;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     */
    private Integer Verification;

    /**
     * 每页数量【必填】
     */
    private int PageSize;

    /**
     * 页码【必填】
     */
    private int PageIndex;

    /**
     * 默认构造函数
     */
    public QueryCurrentCouponParam() {
        PageSize = 10;
        PageIndex = 1;
    }

    public long getCardVoucherRuleID() {
        return CardVoucherRuleID;
    }

    public void setCardVoucherRuleID(long cardVoucherRuleID) {
        CardVoucherRuleID = cardVoucherRuleID;
    }

    public Integer getType() {
        return Type;
    }

    public void setType(Integer type) {
        Type = type;
    }

    public Integer getOPType() {
        return OPType;
    }

    public void setOPType(Integer oPType) {
        OPType = oPType;
    }

    public long getPutInChannelID() {
        return PutInChannelID;
    }

    public void setPutInChannelID(long putInChannelID) {
        PutInChannelID = putInChannelID;
    }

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

    public Integer getVerification() {
        return Verification;
    }

    public void setVerification(Integer verification) {
        Verification = verification;
    }

    public int getPageSize() {
        return PageSize;
    }

    public void setPageSize(int pageSize) {
        PageSize = pageSize;
    }

    public int getPageIndex() {
        return PageIndex;
    }

    public void setPageIndex(int pageIndex) {
        PageIndex = pageIndex;
    }
}