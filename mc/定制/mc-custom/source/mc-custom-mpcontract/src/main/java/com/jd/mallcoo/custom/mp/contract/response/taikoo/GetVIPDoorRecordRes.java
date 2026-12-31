package com.jd.mallcoo.custom.mp.contract.response.taikoo;


import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.base.BaseEntityDto;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class GetVIPDoorRecordRes extends BaseDto {

    @ApiModelProperty(value = "记录单号")
    @ExcelProperty("记录单号")
    private String recordNo;

    @ApiModelProperty(value = "门配置ID")
    @ExcelIgnore
    private long doorConfigID;

    @ApiModelProperty(value = "门ID")
    @ExcelProperty("门ID")
    private String doorID;

    @ApiModelProperty(value = "门名称")
    @ExcelProperty("门名称")
    private String doorName;

    @ApiModelProperty(value = "用户ID")
    @ExcelProperty("用户ID")
    private long userID;

    @ApiModelProperty(value = "用户昵称")
    @ExcelProperty("用户昵称")
    private String nickName;

    @ApiModelProperty(value = "手机号")
    @ExcelProperty("手机号")
    private String mobile;

    @ApiModelProperty(value = "会员卡号")
    @ExcelIgnore
    private String cardNo;

    @ApiModelProperty(value = "会员卡等级ID")
    @ExcelIgnore
    private long mallCardTypeID;

    @ApiModelProperty(value = "会员卡名称")
    @ExcelProperty("会员卡名称")
    private String mallCardTitle;

    @ApiModelProperty(value = "消耗积分")
    @ExcelProperty("消耗积分")
    private double useBonus;

    /**
     * 记录状态
     * 0: 失败
     * 1: 开门成功
     * 2: 已取消
     */
    @ApiModelProperty(value = "Status")
    @ExcelIgnore
    private int status;
    @ExcelProperty("开门状态")
    private String statusStr;

    public String getStatusStr() {
        return statusStr;
    }

    public void setStatusStr(String statusStr) {
        this.statusStr = statusStr;
    }

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public long getDoorConfigID() {
        return doorConfigID;
    }

    public void setDoorConfigID(long doorConfigID) {
        this.doorConfigID = doorConfigID;
    }

    public String getDoorID() {
        return doorID;
    }

    public void setDoorID(String doorID) {
        this.doorID = doorID;
    }

    public String getDoorName() {
        return doorName;
    }

    public void setDoorName(String doorName) {
        this.doorName = doorName;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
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

    public long getMallCardTypeID() {
        return mallCardTypeID;
    }

    public void setMallCardTypeID(long mallCardTypeID) {
        this.mallCardTypeID = mallCardTypeID;
    }

    public String getMallCardTitle() {
        return mallCardTitle;
    }

    public void setMallCardTitle(String mallCardTitle) {
        this.mallCardTitle = mallCardTitle;
    }

    public double getUseBonus() {
        return useBonus;
    }

    public void setUseBonus(double useBonus) {
        this.useBonus = useBonus;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        String statusStr = "";
        switch (status){
            case 1:
                statusStr = "成功";
                break;
            default:
                statusStr = "失败";
                break;
        }
        this.status = status;
        this.statusStr = statusStr;
    }
}
