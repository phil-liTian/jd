package com.jd.mallcoo.custom.contract.dto.yidigang;

import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

import com.fasterxml.jackson.annotation.JsonProperty;

import io.swagger.annotations.ApiModelProperty;

public class IsCompanyInsideAndConfigResponse {

    /**
     * 车牌号1
     */
    @ApiModelProperty(value = "车牌号1")
    private String carNumOne;

    /**
     * 车牌号2
     */
    @ApiModelProperty(value = "车牌号2")
    private String carNumTwo;

    @ApiModelProperty(value = "是否是有效订单")
    private boolean isEffectiveOrder;

    @ApiModelProperty(value = "是否是有效用户")
    private boolean isEffectiveUser;

    @ApiModelProperty(value = "是否内部员工")
    private boolean isCompanyInside;
    /**
     * 单次最大续租时长
     */
    @ApiModelProperty(value = "单次最大续租时长")
    private Integer durationMonth;

    /**
     * 当前用户类型
     */
    @ApiModelProperty(value = "当前用户类型")
    private Long currUserType;

    /**
     * 可以续租开始日
     */
    @ApiModelProperty(value = "可以续租开始日")
    private Integer beginReletDay;

    /**
     * 可以续租结束日
     */
    @ApiModelProperty(value = "可以续租结束日")
    private Integer endReletDay;

    /**
     * 月租车业务头图
     */
    @ApiModelProperty(value = "月租车业务头图")
    private String topPhoto;

    /**
     * 租车用户分类管理
     */
    @ApiModelProperty(value = "租车用户分类管理")
    private List<UserTypeManagerResponse> userTypeManagerList;


    public Long getCurrUserType() {
        return currUserType;
    }

    public void setCurrUserType(Long currUserType) {
        this.currUserType = currUserType;
    }

    public String getCarNumOne() {
        return carNumOne;
    }

    public void setCarNumOne(String carNumOne) {
        this.carNumOne = carNumOne;
    }

    public String getCarNumTwo() {
        return carNumTwo;
    }

    public void setCarNumTwo(String carNumTwo) {
        this.carNumTwo = carNumTwo;
    }

    private List<MonthCardOrder> monthCardOrders;

    public List<MonthCardOrder> getMonthCardOrders() {
        List<MonthCardOrder> tempMonthCardOrders=new ArrayList<>();
        for (MonthCardOrder monthCardOrder : monthCardOrders) {
            if(tempMonthCardOrders.stream().noneMatch(x -> x.getOrderStatus().equals(monthCardOrder.getOrderStatus()))){
                tempMonthCardOrders.add(monthCardOrder);
            }
        }
        Collections.sort(tempMonthCardOrders);
        return tempMonthCardOrders;
    }

    public void setMonthCardOrders(List<MonthCardOrder> monthCardOrders) {
        this.monthCardOrders = monthCardOrders;
    }

    public boolean isEffectiveOrder() {
        return isEffectiveOrder;
    }

    public void setEffectiveOrder(boolean isEffectiveOrder) {
        this.isEffectiveOrder = isEffectiveOrder;
    }

    public boolean isEffectiveUser() {
        return isEffectiveUser;
    }

    public void setEffectiveUser(boolean isEffectiveUser) {
        this.isEffectiveUser = isEffectiveUser;
    }

    public boolean isCompanyInside() {
        return isCompanyInside;
    }

    public void setCompanyInside(boolean isCompanyInside) {
        this.isCompanyInside = isCompanyInside;
    }

    public Integer getDurationMonth() {
        return durationMonth;
    }

    public void setDurationMonth(Integer durationMonth) {
        this.durationMonth = durationMonth;
    }

    public Integer getBeginReletDay() {
        return beginReletDay;
    }

    public void setBeginReletDay(Integer beginReletDay) {
        this.beginReletDay = beginReletDay;
    }

    public Integer getEndReletDay() {
        return endReletDay;
    }

    public void setEndReletDay(Integer endReletDay) {
        this.endReletDay = endReletDay;
    }

    public String getTopPhoto() {
        return topPhoto;
    }

    public void setTopPhoto(String topPhoto) {
        this.topPhoto = topPhoto;
    }

    public List<UserTypeManagerResponse> getUserTypeManagerList() {
        return userTypeManagerList;
    }

    public void setUserTypeManagerList(List<UserTypeManagerResponse> userTypeManagerList) {
        this.userTypeManagerList = userTypeManagerList;
    }

}
