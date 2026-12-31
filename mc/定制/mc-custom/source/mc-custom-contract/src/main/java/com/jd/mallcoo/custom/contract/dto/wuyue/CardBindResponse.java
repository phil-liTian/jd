package com.jd.mallcoo.custom.contract.dto.wuyue;

import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 用户车辆绑定信息
 */
public class CardBindResponse {
    /**
     * 数据Id
     */
    @ApiModelProperty(value = "数据Id")
    private Long id;
    /**
     * 车牌颜色
     * 1:蓝牌
     * 2：黄牌
     * 3：绿牌
     */
    private  Integer plateColor;
    /**
     * 车牌号
     */
    @ApiModelProperty(value = "车牌号")
    private String carNum;
    /**
     * 车主姓名
     */
    @ApiModelProperty(value = "车主姓名")
    private String ownerName;
    /**
     * 车主类型
     */
    @ApiModelProperty(value = "车主类型")
    private Integer ownerType;
    /**
     * 有效日期
     */
    @ApiModelProperty(value = "有效日期")
    private String effectiveDate;

    /**
     * 失效日期
     */
    @ApiModelProperty(value = "失效日期")
    private String invalidDate;

    /**
     * 包月时长
     */
    @ApiModelProperty(value = "包月时长")
    private Integer monthlyTime;
    /**
     * 包月规则
     */
    @ApiModelProperty(value = "包月规则")
    private String monthlyRule;
    /**
     * 是否有订单
     */
    @ApiModelProperty(value = "是否有订单")
    private Boolean hasOrder;
    /**
     * 申请单ID
     */
    @ApiModelProperty(value = "申请单ID")
    private Long applyId;
    /**
     * 审批中的申请单id
     */
    @ApiModelProperty(value = "审批中的申请单id")
    private Long examiningApplyId;

    @ApiModelProperty(value = "是否有车场数据")
    private Boolean hasParkInfo;

    public Integer getPlateColor() {
        return plateColor;
    }

    public void setPlateColor(Integer plateColor) {
        if(plateColor==null||plateColor==0){
            plateColor=1;
        }
        this.plateColor = plateColor;
    }
    public Boolean getHasParkInfo() {
        return hasParkInfo;
    }

    public void setHasParkInfo(Boolean hasParkInfo) {
        this.hasParkInfo = hasParkInfo;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getCarNum() {
        return carNum;
    }

    public void setCarNum(String carNum) {
        this.carNum = carNum;
    }

    public String getOwnerName() {
        return ownerName;
    }

    public void setOwnerName(String ownerName) {
        this.ownerName = ownerName;
    }

    public Integer getOwnerType() {
        return ownerType;
    }

    public void setOwnerType(Integer ownerType) {
        this.ownerType = ownerType;
    }

    public String getEffectiveDate() {
        return effectiveDate;
    }

    public void setEffectiveDate(String effectiveDate) {
        this.effectiveDate = effectiveDate;
    }

    public String getInvalidDate() {
        return invalidDate;
    }

    public void setInvalidDate(String invalidDate) {
        this.invalidDate = invalidDate;
    }

    public Integer getMonthlyTime() {
        return monthlyTime;
    }

    public void setMonthlyTime(Integer monthlyTime) {
        this.monthlyTime = monthlyTime;
    }

    public String getMonthlyRule() {
        return monthlyRule;
    }

    public void setMonthlyRule(String monthlyRule) {
        this.monthlyRule = monthlyRule;
    }

    public Boolean getHasOrder() {
        return hasOrder;
    }

    public void setHasOrder(Boolean hasOrder) {
        this.hasOrder = hasOrder;
    }

    public Long getApplyId() {
        return applyId;
    }

    public void setApplyId(Long applyId) {
        this.applyId = applyId;
    }

    public Long getExaminingApplyId() {
        return examiningApplyId;
    }

    public void setExaminingApplyId(Long examiningApplyId) {
        this.examiningApplyId = examiningApplyId;
    }
}
