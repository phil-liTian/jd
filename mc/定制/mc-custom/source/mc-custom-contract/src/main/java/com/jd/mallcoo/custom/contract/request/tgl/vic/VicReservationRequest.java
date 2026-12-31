package com.jd.mallcoo.custom.contract.request.tgl.vic;

import com.fasterxml.jackson.annotation.JsonIgnore;
import io.swagger.annotations.ApiModelProperty;

/**
 * 太古汇VIC预约请求
 * @author penghaiqing3
 * @date 2025/10/10
 * @version 1.0
 */
public class VicReservationRequest extends VicAvailableTablesQueryRequest {

    /**
     * 用户ID
     */
    @ApiModelProperty(value = "用户ID", required = true, example = "12345")
    private Long userId;

    /**
     * 用户手机号
     */
    @ApiModelProperty(value = "用户手机号", required = true, example = "***********")
    private String mobile;

    /**
     * 预约类型（1:提前预约, 2:临时入场）
     */
    private Integer reservationCategory;


    /**
     * 预约方式（1:线上预约, 2:客服台预约）
     */
    private Integer reservationType;

    @ApiModelProperty(value = "备注信息", example = "客户有特殊需求")
    private String remark;

    /**
     * 是否预约下午茶
     */
    @ApiModelProperty(value = "是否预约下午茶", example = "true")
    private Boolean hasAfternoonTea;

    /**
     * 下午茶套餐ID
     */
    @ApiModelProperty(value = "下午茶套餐ID", example = "12121212asas")
    private String packageId;

    /**
     * 下午茶份数
     */
    @ApiModelProperty(value = "下午茶份数", example = "1")
    private int packageNum = 0;

    @ApiModelProperty(value = "操作人ID", example = "1212")
    private Long operatorId;

    @ApiModelProperty(value = "操作人名称", example = "zhangsan")
    private String operatorName;

    // Getter and Setter methods


    public int getPackageNum() {
        return packageNum;
    }

    public void setPackageNum(int packageNum) {
        this.packageNum = packageNum;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getReservationCategory() {
        return reservationCategory;
    }

    public void setReservationCategory(Integer reservationCategory) {
        this.reservationCategory = reservationCategory;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public Integer getReservationType() {
        return reservationType;
    }

    public void setReservationType(Integer reservationType) {
        this.reservationType = reservationType;
    }

    public Long getOperatorId() {
        return operatorId;
    }

    public void setOperatorId(Long operatorId) {
        this.operatorId = operatorId;
    }

    public String getOperatorName() {
        return operatorName;
    }

    public void setOperatorName(String operatorName) {
        this.operatorName = operatorName;
    }

    public Boolean getHasAfternoonTea() {
        return hasAfternoonTea;
    }

    public void setHasAfternoonTea(Boolean hasAfternoonTea) {
        this.hasAfternoonTea = hasAfternoonTea;
    }

    public String getPackageId() {
        return packageId;
    }

    public void setPackageId(String packageId) {
        this.packageId = packageId;
    }
}