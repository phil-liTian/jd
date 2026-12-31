package com.jd.mallcoo.service.contract.dto.v1.openapi.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 获取当前用户在特点商户下可以核销的券列表接口[参数]
 */
@ApiModel("获取当前用户在特点商户下可以核销的券列表接口[参数]")
public class GetCouponByUserAndShopParam {

    /**
     * 券类型
     */
    @ApiModelProperty(value = "券类型（CardVoucherType枚举）", required = true)
    private int Type;

    /**
     * 用户ID
     */
    @ApiModelProperty(value = "用户ID", required = true)
    private long UserID;

    /**
     * 商户ID
     */
    @ApiModelProperty(value = "商户ID", required = true)
    private long ShopID;

    /**
     * 每页显示数据的数量
     */
    @ApiModelProperty(value = "每页显示数据的数量", required = true)
    private int PageSize;

    /**
     * 当前页最小ID[因为是倒序](首页则填写0)
     */
    @ApiModelProperty(value = "当前页最小ID[因为是倒序](首页则填写0)", required = true)
    private long MinID;

    /**
     * 商场ID
     */
    @ApiModelProperty(value = "商场ID", required = true)
    private long MallID;

    public GetCouponByUserAndShopParam() {
        this.MinID = 0;
        this.PageSize = 10;
    }

    public int getType() {
        return Type;
    }

    public void setType(int type) {
        Type = type;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long userID) {
        UserID = userID;
    }

    public long getShopID() {
        return ShopID;
    }

    public void setShopID(long shopID) {
        ShopID = shopID;
    }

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

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }
}
