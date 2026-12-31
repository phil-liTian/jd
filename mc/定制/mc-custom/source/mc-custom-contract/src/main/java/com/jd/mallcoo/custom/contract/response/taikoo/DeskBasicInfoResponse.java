package com.jd.mallcoo.custom.contract.response.taikoo;

import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * 桌位基本信息响应
 */
public class DeskBasicInfoResponse {

    @ApiModelProperty(value = "桌位ID")
    private Long id;

    @ApiModelProperty(value = "门店ID")
    private Long shopId;

    @ApiModelProperty(value = "店铺名称")
    private String shopName;

    @ApiModelProperty(value = "桌号分类")
    private String cateName;

    @ApiModelProperty(value = "桌号名称")
    private String title;

    @ApiModelProperty(value = "编号")
    private String number;

    @ApiModelProperty(value = "上次下单时间")
    private LocalDateTime lastOrderTime;

    @ApiModelProperty(value = "上次下单状态")
    private Integer lastOrderStatus;

    @ApiModelProperty(value = "状态：1=启用，0=禁用")
    private Integer status;

    @ApiModelProperty(value = "预约状态：1=预约，0=未预约")
    private Integer bookStatus;

    @ApiModelProperty(value = "预约时间")
    private LocalDateTime bookTime;

    @ApiModelProperty(value = "可坐人数")
    private Integer people;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getCateName() {
        return cateName;
    }

    public void setCateName(String cateName) {
        this.cateName = cateName;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getNumber() {
        return number;
    }

    public void setNumber(String number) {
        this.number = number;
    }

    public LocalDateTime getLastOrderTime() {
        return lastOrderTime;
    }

    public void setLastOrderTime(LocalDateTime lastOrderTime) {
        this.lastOrderTime = lastOrderTime;
    }

    public Integer getLastOrderStatus() {
        return lastOrderStatus;
    }

    public void setLastOrderStatus(Integer lastOrderStatus) {
        this.lastOrderStatus = lastOrderStatus;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getBookStatus() {
        return bookStatus;
    }

    public void setBookStatus(Integer bookStatus) {
        this.bookStatus = bookStatus;
    }

    public LocalDateTime getBookTime() {
        return bookTime;
    }

    public void setBookTime(LocalDateTime bookTime) {
        this.bookTime = bookTime;
    }

    public Integer getPeople() {
        return people;
    }

    public void setPeople(Integer people) {
        this.people = people;
    }
}