package com.jd.mallcoo.custom.mp.contract.request.shangjia;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;
import org.checkerframework.checker.units.qual.A;

public class CancelCouponByVCodeReq extends BaseMallIDRequest {

    /*ID*/
    @ApiModelProperty(value = "券码")
    private String vCode;

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    /**
     * 用户id
     */
    @ApiModelProperty(value = "UserId")
    private long userId;
    /**
     * 手机号
     */
    @ApiModelProperty(value = "Mobile")
    private String mobile;

    /**
     * 姓名
     */
    @ApiModelProperty(value = "UserName")
    private String userName;

    @ApiModelProperty(value = "NickName")
    private String nickName;

    /**
     * 券名称
     */
    @ApiModelProperty(value = "CouponName")
    private String couponName;

    @ApiModelProperty(value = "Subtitle")
    private String subtitle;

    /**
     * 作废信息 备注说明
     */
    @ApiModelProperty(value = "Remark")
    private String remark;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public String getSubtitle() {
        return subtitle;
    }

    public void setSubtitle(String subtitle) {
        this.subtitle = subtitle;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }
}


