package com.jd.mallcoo.custom.mp.contract.response.jiatinghui;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.common.enums.jth.CouponRecordStatusEnum;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class GetCouponRecordResponse extends BaseDto {

    /**
     * 券记录编号
     */
    @ApiModelProperty(value = "券记录编号")
    @ExcelProperty("券记录编号")
    private String recordNo;

    /**
     * UserID
     */
    @ApiModelProperty(value = "UserID")
    @ExcelProperty("UserID")
    private long userID;

    /**
     * 会员手机号
     */
    @ApiModelProperty(value = "会员手机号")
    @ExcelProperty("会员手机号")
    private String mobile;

    /**
     * 猫酷券ID
     */
    @ApiModelProperty(value = "猫酷券ID")
    @ExcelProperty("猫酷券ID")
    private long ruleID;

    /**
     * 猫酷券规则编码
     */
    @ApiModelProperty(value = "猫酷券规则编码")
    @ExcelProperty("猫酷券规则编码")
    private String ruleNo;

    /**
     * 猫酷券名称
     */
    @ApiModelProperty(value = "猫酷券名称")
    @ExcelProperty("猫酷券名称")
    private String name;

    /**
     * 券码
     */
    @ApiModelProperty("券码")
    @ExcelProperty("券码")
    private String vCode;

    /**
     * 核销时间
     */
    @ApiModelProperty("核销时间")
    @ExcelIgnore
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime useTime;
    @ExcelProperty("券记录编号")
    private String useTimeStr;

    /**
     * 畅泊券 ID
     */
    @ApiModelProperty(value = "第三方券")
    @ExcelProperty("第三方券")
    private String refRuleID;

    /**
     * 畅泊券 名称
     */
    @ApiModelProperty(value = "第三方券名称")
    @ExcelProperty("第三方券名称")
    private String refName;

    /**
     * 畅泊券 券码
     */
    @ApiModelProperty(value = "第三方券码")
    @ExcelProperty("第三方券码")
    private String refVCode;

    /**
     * 卡券有效期类型 0长期 1固定时间 2领用后固定天数
     */
    @ApiModelProperty("CouponTimeType")
    @ExcelIgnore
    private Integer couponTimeType;

    /**
     * 卡券有效期起始时间 (时间戳)
     */
    @ApiModelProperty(value = "CouponTimeStart")
    @ExcelIgnore
    private Long couponTimeStart;

    /**
     * 卡券有效期截止时间 (时间戳)
     */
    @ApiModelProperty(value = "CouponTimeEnd")
    @ExcelIgnore
    private Long couponTimeEnd;

    /**
     * 畅泊券 核销时间
     */
    @ApiModelProperty(value = "RefUseTime")
    @ExcelProperty("第三方券核销时间")
    private String refUseTime ;

    @ExcelProperty("核销车牌")
    private String plateNo;

    /**
     * 状态
     * 0：猫酷券发放成功，畅泊券待发放
     * 1：畅泊券发放中
     * 2: 畅泊券已发放
     * 3：畅泊券已核销，猫酷券待核销
     * 4：猫酷券核销中
     * 5：核销完成
     * 6: 核销失败
     */
    @ApiModelProperty(value = "券状态")
    @ExcelIgnore
    private int status;
    @ExcelProperty("券状态状态")
    private String statusStr;

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }

    public long getRuleID() {
        return ruleID;
    }

    public void setRuleID(long ruleID) {
        this.ruleID = ruleID;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.statusStr = CouponRecordStatusEnum.getDesc(status);
        this.status = status;
    }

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

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    public LocalDateTime getUseTime() {
        return useTime;
    }

    public void setUseTime(LocalDateTime useTime) {
        if(useTime != null){
            this.useTimeStr = DateTimeUtil.getLocalDateTimeToStr(useTime,"");
        }
        this.useTime = useTime;
    }

    public String getUseTimeStr() {
        return useTimeStr;
    }

    public void setUseTimeStr(String useTimeStr) {
        this.useTimeStr = useTimeStr;
    }

    public String getRefRuleID() {
        return refRuleID;
    }

    public void setRefRuleID(String refRuleID) {
        this.refRuleID = refRuleID;
    }

    public String getRefName() {
        return refName;
    }

    public void setRefName(String refName) {
        this.refName = refName;
    }

    public String getRefVCode() {
        return refVCode;
    }

    public void setRefVCode(String refVCode) {
        this.refVCode = refVCode;
    }

    public Integer getCouponTimeType() {
        return couponTimeType;
    }

    public void setCouponTimeType(Integer couponTimeType) {
        this.couponTimeType = couponTimeType;
    }

    public Long getCouponTimeStart() {
        return couponTimeStart;
    }

    public void setCouponTimeStart(Long couponTimeStart) {
        this.couponTimeStart = couponTimeStart;
    }

    public Long getCouponTimeEnd() {
        return couponTimeEnd;
    }

    public void setCouponTimeEnd(Long couponTimeEnd) {
        this.couponTimeEnd = couponTimeEnd;
    }

    public String getRefUseTime() {
        return refUseTime;
    }

    public void setRefUseTime(String refUseTime) {
        this.refUseTime = refUseTime;
    }
}
