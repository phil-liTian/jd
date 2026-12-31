package com.jd.mallcoo.custom.mp.contract.response.shangjia;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class ParkUserPlateNoRecordModelRes extends BaseDto {

    /**
     * 记录编号
     */
    @ApiModelProperty(value = "记录编号")
    @ExcelProperty(value = "记录编号", index = 0)
    private String recordNo;

    /**
     * 车牌号
     */
    @ApiModelProperty(value = "车牌号")
    @ExcelProperty(value = "车牌号", index = 1)
    private String plateNo;
    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号")
    @ExcelProperty(value = "手机号", index = 2)
    private String mobile;
    /**
     * 用户id
     */
    @ApiModelProperty(value = "用户id")
    @ExcelProperty(value = "用户id", index = 3)
    private long userId;

    /**
     * 会员卡号
     */
    @ApiModelProperty(value = "会员卡号")
    @ExcelProperty(value = "会员卡号", index = 4)
    private String cardNo;

    @ApiModelProperty("卡级标题")
    @ExcelProperty(value = "卡级标题", index = 5)
    private String cardTitle;
    /**
     * 姓名
     */
    @ApiModelProperty(value = "姓名")
    @ExcelProperty(value = "姓名", index = 6)
    private String userName;


    /**
     * 车牌号类型： 1:普通车牌（可用户自行解绑）; 2:至尊会员车牌（管理员解绑);
     */
    @ApiModelProperty(value = "车牌号类型： 1:普通车牌（可用户自行解绑）; 2:至尊会员车牌（管理员解绑);")
    @ExcelIgnore
    private Integer type;

//    @ExcelAttribute(order = 8, headerName = "车牌类型")
//    @ExcelProperty(value = "车牌类型", index = 7)
//    private String typeStr;

    /**
     * 绑定时间
     */
    @ApiModelProperty(value = "绑定时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    @ExcelIgnore
    private LocalDateTime bindingTime;

    @ExcelProperty(value = "绑定时间", index = 8)
    private String bindingTimeStr;

    /**
     * 状态: 1:启用 2:禁用
     */
    @ApiModelProperty(value = "状态: 1:启用 2:禁用")
    @ExcelIgnore
    private Integer bindingStatus;
    @ExcelProperty(value = "状态", index = 9)
    private String bindingStatusStr;

    /**
     * 启用方式:
     * 0：初始数据
     * 1:用户自助启用
     * 2:管理员启用
     */
    @ApiModelProperty(value = "启用方式")
    @ExcelIgnore
    private Integer bindingType;

    @ExcelProperty(value = "启用方式", index = 9)
    private String bindingTypeStr;

    /**
     * 解绑时间
     */
    @ApiModelProperty(value = "禁用时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    @ExcelIgnore
    private LocalDateTime unbindingTime;

    @ExcelProperty(value = "禁用时间", index = 10)
    private String unbindingTimeStr;

//    /**
//     * 解绑方式: 1:用户自行解绑;  2:管理员后台解绑;
//     */
//    @ApiModelProperty(value = "解绑方式: 1:用户自行解绑;  2:管理员后台解绑; 3：系统自动解绑")
//    @ExcelIgnore
//    private Integer unbindingType;
//    @ExcelAttribute(order = 12, headerName = "解绑方式")
//    @ExcelProperty(value = "解绑方式", index = 11)
//    private String unbindingTypeStr;

    @ApiModelProperty("卡级ID")
    @ExcelIgnore
    private Integer cardTypeID;

    @ApiModelProperty("卡等级")
    @ExcelIgnore
    private Integer cardLevel;

    @ApiModelProperty("备注图片")
    @ExcelIgnore
    private String certificateImage;

    @ApiModelProperty("备注")
    @ExcelIgnore
    private String remark;



    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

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

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public LocalDateTime getBindingTime() {
        return bindingTime;
    }

    public void setBindingTime(LocalDateTime bindingTime) {
        if(bindingTime != null){
            this.bindingTimeStr = DateTimeUtil.getLocalDateTimeToStr(bindingTime,"");
        }
        this.bindingTime = bindingTime;
    }

    public Integer getBindingStatus() {
        return bindingStatus;
    }

    public void setBindingStatus(Integer bindingStatus) {
        if(bindingStatus != null){
            String bindingStatusStr = "";
            switch(bindingStatus){
                case 1:
                    bindingStatusStr = "正常";
                    break;
                case 2:
                    bindingStatusStr = "已解绑";
                    break;
                default:
                    break;
            }
            this.bindingStatusStr = bindingStatusStr;
        }
        this.bindingStatus = bindingStatus;
    }

    public LocalDateTime getUnbindingTime() {
        return unbindingTime;
    }

    public void setUnbindingTime(LocalDateTime unbindingTime) {
        if(unbindingTime != null){
            this.unbindingTimeStr = DateTimeUtil.getLocalDateTimeToStr(unbindingTime,"");
        }
        this.unbindingTime = unbindingTime;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Integer getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Integer cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public String getBindingStatusStr() {
        return bindingStatusStr;
    }

    public void setBindingStatusStr(String bindingStatusStr) {
        this.bindingStatusStr = bindingStatusStr;
    }


    public String getBindingTimeStr() {
        return bindingTimeStr;
    }

    public void setBindingTimeStr(String bindingTimeStr) {
        this.bindingTimeStr = bindingTimeStr;
    }

    public String getUnbindingTimeStr() {
        return unbindingTimeStr;
    }

    public void setUnbindingTimeStr(String unbindingTimeStr) {
        this.unbindingTimeStr = unbindingTimeStr;
    }


    public String getCertificateImage() {
        return certificateImage;
    }

    public void setCertificateImage(String certificateImage) {
        this.certificateImage = certificateImage;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }


    public Integer getBindingType() {
        return bindingType;
    }

    public void setBindingType(Integer bindingType) {
        this.bindingType = bindingType;
        if(bindingType != null){
            String bindingTypeStr = "";
            switch(bindingType){
                case 0:
                    bindingTypeStr = "初始数据";
                    break;
                case 1:
                    bindingTypeStr = "用户自助";
                    break;
                case 2:
                    bindingTypeStr = "管理员启用";
                    break;
                default:
                    break;
            }
            this.bindingTypeStr = bindingTypeStr;
        }
    }

    public String getBindingTypeStr() {
        return bindingTypeStr;
    }

    public void setBindingTypeStr(String bindingTypeStr) {
        this.bindingTypeStr = bindingTypeStr;
    }
}
