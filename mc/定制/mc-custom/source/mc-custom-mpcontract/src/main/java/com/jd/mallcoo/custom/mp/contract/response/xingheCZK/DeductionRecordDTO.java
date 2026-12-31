package com.jd.mallcoo.custom.mp.contract.response.xingheCZK;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.base.OperateLogDto;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class DeductionRecordDTO  extends BaseDto {

    @ApiModelProperty(value = "记录编号")
    private String recordNo;

    @ApiModelProperty(value = "订单编号")
    private String orderNo;

    @ApiModelProperty(value = "订单ID")
    private Long orderID;

    @ApiModelProperty(value = "UserID")
    private long userID;

    /**
     * 记录类型
     * 1：积分
     * 2：券
     */
    @ApiModelProperty(value = "记录类型")
    private Integer type;
    
    @ApiModelProperty(value = "积分值")
    private Double bonus;

    @ApiModelProperty(value = "CouponModels")
    private List<DeductionCouponModelDTO> couponModels;

    /**
     * 
     */
    @ApiModelProperty(value = "数量")
    private Integer count;

    /**
     * 记录状态
     * -2： 回退失败
     * -1： 失败
     *  1： 成功
     *  2： 回退成功
     */
    @ApiModelProperty(value = "记录状态")
    private int status;


    /**
     * 日志
     */
    @ApiModelProperty(value = "Logs")
    private List<OperateLogDto> logs;

    @ApiModelProperty(value = "RefID")
    private String refID;

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public Long getOrderID() {
        return orderID;
    }

    public void setOrderID(Long orderID) {
        this.orderID = orderID;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }

    public List<DeductionCouponModelDTO> getCouponModels() {
        return couponModels;
    }

    public void setCouponModels(List<DeductionCouponModelDTO> couponModels) {
        this.couponModels = couponModels;
    }

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public List<OperateLogDto> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLogDto> logs) {
        this.logs = logs;
    }

    public String getRefID() {
        return refID;
    }

    public void setRefID(String refID) {
        this.refID = refID;
    }

    public static class DeductionCouponModelDTO {

        @ApiModelProperty(value = "名称")
        private String name;

        @ApiModelProperty(value = "规则ID")
        private long ruleID;

        @ApiModelProperty(value = "券码")
        private String vCode;


        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public long getRuleID() {
            return ruleID;
        }

        public void setRuleID(long ruleID) {
            this.ruleID = ruleID;
        }

        public String getvCode() {
            return vCode;
        }

        public void setvCode(String vCode) {
            this.vCode = vCode;
        }

    }
}
