package com.jd.mallcoo.service.contract.dto.v1.querycoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 根据UID查询该用户所有指定的券
 */
@ApiModel("根据UID查询该用户所有指定的券")
public class CouponPageByUIDParam {
    @ApiModelProperty(value = "UserID", required = true)
    private long UserID;

    @ApiModelProperty(value = "MallID", required = true)
    private long MallID;

    @ApiModelProperty(value = "券类型【选填（不填则默认传全部）】(CardVoucherType枚举)", required = false)
    private int CardVoucherType;

    @ApiModelProperty(value = "券使用状态【选填（不填则默认为待使用）】备注：筛选券状态为正常，领取状态为已领取的券(枚举类型: UseCouponState)", required = false)
    private int UseCouponState;

    @ApiModelProperty(value = "查询小于XX券ID的数据【必填】（首页则填写0）【分页查询这里传入的是上次请求返回结果中最小的那个券ID即可】", required = true)
    private long MinID;

    @ApiModelProperty(value = "每页查询数量【选填（不传默认10条）】", required = false)
    private int PageSize;

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long UserID) {
        this.UserID = UserID;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public int getCardVoucherType() {
        return CardVoucherType;
    }

    public void setCardVoucherType(int CardVoucherType) {
        this.CardVoucherType = CardVoucherType;
    }

    public int getUseCouponState() {
        return UseCouponState;
    }

    public void setUseCouponState(int UseCouponState) {
        this.UseCouponState = UseCouponState;
    }

    public long getMinID() {
        return MinID;
    }

    public void setMinID(long MinID) {
        this.MinID = MinID;
    }

    public int getPageSize() {
        return PageSize;
    }

    public void setPageSize(int PageSize) {
        this.PageSize = PageSize;
    }

    public CouponPageByUIDParam() {
        // 默认 全部分类
        this.CardVoucherType = 0; // CardVoucherType.None
        // 默认 未使用
        this.UseCouponState = 3; // UseCouponState.Normal
        this.PageSize = 10;
    }
}
