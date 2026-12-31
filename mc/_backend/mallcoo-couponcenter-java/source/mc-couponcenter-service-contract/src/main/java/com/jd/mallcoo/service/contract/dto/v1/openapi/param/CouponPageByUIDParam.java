package com.jd.mallcoo.service.contract.dto.v1.openapi.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 根据UID查询该用户所有指定的券
 */
@ApiModel("根据UID查询该用户所有指定的券")
public class CouponPageByUIDParam {

    /**
     * 用户ID
     */
    @ApiModelProperty(value = "用户ID", required = true)
    private long UserID;

    /**
     * 商场ID
     */
    @ApiModelProperty(value = "商场ID", required = true)
    private long MallID;

    /**
     * 券类型【选填（不填则默认传全部）】
     */
    @ApiModelProperty(value = "券类型【选填（不填则默认传全部）】（CardVoucherType枚举）", required = false)
    private int CardVoucherType;

    /**
     * 券使用状态【选填（不填则默认为待使用）】
     * 备注：筛选券状态为正常，领取状态为已领取的券
     */
    @ApiModelProperty(value = "券使用状态【选填（不填则默认为待使用）】备注：筛选券状态为正常，领取状态为已领取的券（UseCouponState枚举）", required = false)
    private int UseCouponState;

    /**
     * 查询小于XX券ID的数据【必填】（首页则填写0）【分页查询这里传入的是上次请求返回结果中最小的那个券ID即可】
     */
    @ApiModelProperty(value = "查询小于XX券ID的数据【必填】（首页则填写0）【分页查询这里传入的是上次请求返回结果中最小的那个券ID即可】", required = true)
    private long MinID;

    /**
     * 每页查询数量【选填（不传默认10条）】
     */
    @ApiModelProperty(value = "每页查询数量【选填（不传默认10条）】", required = false)
    private int PageSize;

    public CouponPageByUIDParam() {
        this.CardVoucherType = 0; // CardVoucherType.None
        this.UseCouponState = 3; // UseCouponState.Normal
        this.PageSize = 10;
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

    public int getCardVoucherType() {
        return CardVoucherType;
    }

    public void setCardVoucherType(int cardVoucherType) {
        CardVoucherType = cardVoucherType;
    }

    public int getUseCouponState() {
        return UseCouponState;
    }

    public void setUseCouponState(int useCouponState) {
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
