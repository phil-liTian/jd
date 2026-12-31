package com.jd.mallcoo.custom.mp.contract.dto.rewardcenter;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

public class RewardConfigResponse extends BaseDto {
    @ExcelProperty("订单id")
    private Long orderId;
    /**
     * 用户id
     */
    @ExcelProperty("用户id")
    private Long userId;
    @ExcelProperty("手机号")
    private String mobile;
    @ExcelProperty("会员卡号")
    private String cardNo;
    @ExcelIgnore
    private Long rewardConfigId;
    @ExcelProperty("奖励名称")
    private String rewardConfigName;
    /**
     * 奖励类型
     * 1：积分奖励
     * 2：券奖励
     */
    @ExcelIgnore
    private Integer rewardType;
    @ExcelProperty("奖励类型")
    private String strRewardType;

    /**
     * 奖励积分值
     */
    @ExcelProperty("积分值")
    private Double point;
    @ExcelProperty("券名称")
    private String couponName;
    @ExcelProperty("券模板编号")
    private String ruleNo;
    @ExcelProperty("券码")
    private String vcode;
    @ExcelIgnore
    private String traceID;
    @ExcelIgnore
    private Boolean success;
    @ExcelProperty("是否成功")
    private String strSuccess;
    @ExcelProperty("异常信息")
    private String errMsg;

    public String getRewardConfigName() {
        return rewardConfigName;
    }

    public void setRewardConfigName(String rewardConfigName) {
        this.rewardConfigName = rewardConfigName;
    }

    public String getStrRewardType() {
        return strRewardType;
    }

    public String getStrSuccess() {
        return strSuccess;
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

    public Long getOrderId() {
        return orderId;
    }

    public void setOrderId(Long orderId) {
        this.orderId = orderId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getRewardConfigId() {
        return rewardConfigId;
    }

    public void setRewardConfigId(Long rewardConfigId) {
        this.rewardConfigId = rewardConfigId;
    }

    public Integer getRewardType() {
        return rewardType;
    }

    public void setRewardType(Integer rewardType) {
        switch (rewardType) {
            case 1:
                strRewardType = "积分";
                break;
            case 2:
                strRewardType = "券";
                break;
        }
        this.rewardType = rewardType;
    }

    public Double getPoint() {
        return point;
    }

    public void setPoint(Double point) {
        this.point = point;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public String getVcode() {
        return vcode;
    }

    public void setVcode(String vcode) {
        this.vcode = vcode;
    }

    public String getTraceID() {
        return traceID;
    }

    public void setTraceID(String traceID) {
        this.traceID = traceID;
    }

    public Boolean getSuccess() {
        return success;
    }

    public void setSuccess(Boolean success) {
        if (success) {
            strSuccess = "成功";
        } else {
            strSuccess = "失败";
        }
        this.success = success;
    }

    public String getErrMsg() {
        return errMsg;
    }

    public void setErrMsg(String errMsg) {
        this.errMsg = errMsg;
    }
}
