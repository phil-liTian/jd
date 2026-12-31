package com.jd.mallcoo.custom.mp.contract.response.shangjia;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class CancelCouponRecordModelRes extends BaseDto {

    /**
     * 记录编号
     */
    @ApiModelProperty(value = "记录编号")
    private String recordNo;

    /**
     * 用户id
     */
    @ApiModelProperty(value = "用户id")
    private long userID;
    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号")
    private String mobile;

    /**
     * 姓名
     */
    @ApiModelProperty(value = "姓名")
    private String userName;
    /**
     * 姓名
     */
    @ApiModelProperty(value = "姓名")
    private String nickName;


    @ApiModelProperty(value = "券码")
    private String vCode;

    @ApiModelProperty(value = "券名称")
    private String couponName;

    /**
     * 作废信息 备注说明
     */
    @ApiModelProperty(value = "Remark")
    private String remark;

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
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

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
