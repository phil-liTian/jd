package com.jd.mallcoo.service.contract.dto.v1.openapi.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;
import java.util.ArrayList;

/**
 * 获取指定用户下的在指定商户下的指定使用状态的券集合
 */
@ApiModel("获取指定用户下的在指定商户下的指定使用状态的券集合")
public class GetCouponListByShopParam {

    /**
     * 券类型
     */
    @ApiModelProperty(value = "券类型（CardVoucherType枚举）", required = false)
    private int Type;

    /**
     * 券使用状态集合
     */
    @ApiModelProperty(value = "券使用状态集合（UseCouponState枚举）", required = false)
    private List<Integer> UseStateList;

    /**
     * 用户ID
     */
    @ApiModelProperty(value = "用户ID", required = false)
    private long UserID;

    /**
     * 商户ID
     */
    @ApiModelProperty(value = "商户ID", required = false)
    private long ShopID;

    /**
     * 每页显示数据的数量
     */
    @ApiModelProperty(value = "每页显示数据的数量", required = false)
    private int PageSize;

    /**
     * 当前页最小ID[因为是倒序](首页则填写0)
     */
    @ApiModelProperty(value = "当前页最小ID[因为是倒序](首页则填写0)", required = false)
    private long MinID;

    /**
     * 商场ID
     */
    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    public GetCouponListByShopParam() {
        this.MinID = 0;
        this.PageSize = 10;
        this.UseStateList = new ArrayList<>();
    }

    public int getType() {
        return Type;
    }

    public void setType(int type) {
        Type = type;
    }

    public List<Integer> getUseStateList() {
        return UseStateList;
    }

    public void setUseStateList(List<Integer> useStateList) {
        UseStateList = useStateList;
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
