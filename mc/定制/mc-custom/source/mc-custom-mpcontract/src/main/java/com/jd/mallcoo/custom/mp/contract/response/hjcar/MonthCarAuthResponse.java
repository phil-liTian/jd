package com.jd.mallcoo.custom.mp.contract.response.hjcar;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.annotations.Desensitized;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.enums.PermissionType;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

/**
 * 月租车购买协议授权记录响应
 */
public class MonthCarAuthResponse extends BaseDto {

    /**
     * 用户ID
     */
    @ApiModelProperty(value = "用户ID")
    @ExcelProperty("用户ID")
    private Long userID;

    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号")
    @ExcelProperty("手机号")
    @Desensitized(type = PermissionType.Mobile)
    private String mobile;

    /**
     * 会员卡号
     */
    @ApiModelProperty(value = "会员卡号")
    @ExcelProperty("会员卡号")
    private String cardNo;

    /**
     * 用户昵称
     */
    @ApiModelProperty(value = "用户昵称")
    @ExcelProperty("用户昵称")
    private String nickName;

    /**
     * 授权时间
     */
    @ApiModelProperty(value = "授权时间")
    @ExcelIgnore
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime authTime;

    @ExcelProperty("授权时间")
    private String authTimeStr;

    public Long getUserID() {
        return userID;
    }

    public void setUserID(Long userID) {
        this.userID = userID;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public LocalDateTime getAuthTime() {
        return authTime;
    }

    public void setAuthTime(LocalDateTime authTime) {
        this.authTime = authTime;
        if (authTime != null) {
            this.authTimeStr = authTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        }
    }

    public String getAuthTimeStr() {
        return authTimeStr;
    }

    public void setAuthTimeStr(String authTimeStr) {
        this.authTimeStr = authTimeStr;
    }
}