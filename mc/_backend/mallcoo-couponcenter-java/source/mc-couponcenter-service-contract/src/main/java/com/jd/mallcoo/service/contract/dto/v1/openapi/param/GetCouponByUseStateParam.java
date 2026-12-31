package com.jd.mallcoo.service.contract.dto.v1.openapi.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;
import java.util.ArrayList;

/**
 * 
 */
@ApiModel("")
public class GetCouponByUseStateParam {

    /**
     * 券类型
     */
    @ApiModelProperty(value = "券类型（CardVoucherType枚举）", required = false)
    private int Type;

    /**
     * 使用【Mobile】时此列有效果
     */
    @ApiModelProperty(value = "使用【Mobile】时此列有效果", required = false)
    private String InternationalMobileCode;

    /**
     * 手机号【与 MallCardNo 二选一】
     */
    @ApiModelProperty(value = "手机号【与 MallCardNo 二选一】", required = false)
    private String Mobile;

    /**
     * 会员卡号【与 Mobile 二选一】
     */
    @ApiModelProperty(value = "会员卡号【与 Mobile 二选一】", required = false)
    private String MallCardNo;

    /**
     * 券使用状态集合
     */
    @ApiModelProperty(value = "券使用状态集合（UseCouponState枚举）", required = false)
    private List<Integer> UseStateList;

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

    public GetCouponByUseStateParam() {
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

    public String getInternationalMobileCode() {
        return InternationalMobileCode;
    }

    public void setInternationalMobileCode(String internationalMobileCode) {
        InternationalMobileCode = internationalMobileCode;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String mobile) {
        Mobile = mobile;
    }

    public String getMallCardNo() {
        return MallCardNo;
    }

    public void setMallCardNo(String mallCardNo) {
        MallCardNo = mallCardNo;
    }

    public List<Integer> getUseStateList() {
        return UseStateList;
    }

    public void setUseStateList(List<Integer> useStateList) {
        UseStateList = useStateList;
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
