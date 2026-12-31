package com.jd.mallcoo.custom.contract.request.henglong;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.fasterxml.jackson.annotation.JsonInclude;
import io.swagger.annotations.ApiModelProperty;

/**
 * 恒隆分页查询优惠券列表入参，镜像 C# GetCouponsPara。
 * appId / requestTime / signature 由 C# 侧内部补齐，Java 仅传 C# 实际读取的业务字段。
 *
 * @author liupeng
 */
public class GetCouponsRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "手机号（不带国家代码）")
    private String mobileNumber;

    @ApiModelProperty(value = "优惠券类型：1-代金券 2-折扣券 3-礼品兑换券 4-停车券 5-第三方礼品券")
    private String couponModelType;

    @ApiModelProperty(value = "优惠券模板名称（模糊匹配）")
    private String couponModelName;

    @ApiModelProperty(value = "页码，默认1")
    private Integer pageIndex = 1;

    @ApiModelProperty(value = "每页条数，默认10")
    private Integer pageSize = 10;

    @ApiModelProperty(value = "券状态（猫酷枚举）：3-可使用 1-已使用 2-已过期；不传查询全部")
    private Integer couponStatus;

    /**
     * 内部桥接字段：序列化为 C# GetCouponsPara.MallCooStatus（猫酷枚举原值透传），不对外暴露。
     */
    @ApiModelProperty(hidden = true)
    @JsonInclude(JsonInclude.Include.NON_NULL)
    private Integer mallCooStatus;

    public String getMobileNumber() {
        return mobileNumber;
    }

    public void setMobileNumber(String mobileNumber) {
        this.mobileNumber = mobileNumber;
    }

    public String getCouponModelType() {
        return couponModelType;
    }

    public void setCouponModelType(String couponModelType) {
        this.couponModelType = couponModelType;
    }

    public String getCouponModelName() {
        return couponModelName;
    }

    public void setCouponModelName(String couponModelName) {
        this.couponModelName = couponModelName;
    }

    public Integer getPageIndex() {
        return pageIndex;
    }

    public void setPageIndex(Integer pageIndex) {
        this.pageIndex = pageIndex;
    }

    public Integer getPageSize() {
        return pageSize;
    }

    public void setPageSize(Integer pageSize) {
        this.pageSize = pageSize;
    }

    public Integer getCouponStatus() {
        return couponStatus;
    }

    public void setCouponStatus(Integer couponStatus) {
        this.couponStatus = couponStatus;
    }

    public Integer getMallCooStatus() {
        return mallCooStatus;
    }

    public void setMallCooStatus(Integer mallCooStatus) {
        this.mallCooStatus = mallCooStatus;
    }
}
