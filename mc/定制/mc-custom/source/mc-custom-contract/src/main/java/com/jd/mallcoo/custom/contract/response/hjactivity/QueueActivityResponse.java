package com.jd.mallcoo.custom.contract.response.hjactivity;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.time.LocalTime;

public class QueueActivityResponse {

    /**
     * ID
     */
    @ApiModelProperty(value = "ID", required = true)
    private Long id;

    @ApiModelProperty(value = "活动标题")
    private String title;

    @ApiModelProperty(value = "活动ICON")
    private String image;

    @ApiModelProperty(value = "活动描述")
    private String description;

    @ApiModelProperty(value = "楼层系统id")
    private Integer floorID;

    @ApiModelProperty(value = "所在楼层")
    private String floorName;

    @ApiModelProperty(value = "铺位号")
    private String doorNo;

    @ApiModelProperty(value = "地址")
    private String address;

    @ApiModelProperty(value = "商户ID")
    private long shopID;

    @ApiModelProperty(value = "商户名称")
    private String shopName;

    /**
     * 活动类型
     * 1: 长期活动
     * 2: 短期活动
     */
    @ApiModelProperty(value = "活动类型")
    private Integer type;
    /**
     * 自定义时段 自定义名称
     */
    @ApiModelProperty(value = "自定义时段 自定义名称")
    private String dateTypeName;

    @ApiModelProperty(value = "活动开始日期")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startDate;

    @ApiModelProperty(value = "活动截止日期")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endDate;

    @ApiModelProperty(value = "每日活动开始时间")
    @JsonFormat(pattern = "HH:mm")
    private LocalTime dailyStartTime;

    @ApiModelProperty(value = "每日活动结束时间")
    @JsonFormat(pattern = "HH:mm")
    private LocalTime dailyEndTime;

//    @ApiModelProperty(value = "活动最晚入场时间")
//    @JsonFormat(pattern = "HH:mm")
//    private LocalTime latestEntryTime;
    /**
     * 入场方式
     * 0: 排队入场 + 预约入场
     * 1: 排队入场
     * 2: 预约入场
     */
    @ApiModelProperty(value = "入场方式")
    private Integer entryMethodType;

    @ApiModelProperty(value = "是否开启排队")
    private boolean openQueue;

    /**
     * 到时 未开始
     * 到时 已结束
     */
    @ApiModelProperty(value = "到时排队停止")
    private boolean endQueue;

    @ApiModelProperty(value = "已排队人数")
    private Integer queueNumber;

    @ApiModelProperty(value = "可排队总人数")
    private Integer totalNumber;

    @ApiModelProperty(value = "剩余可排队人数")
    private int remainCount;

    @ApiModelProperty(value = "商户Logo")
    private String shopLogo;

    @ApiModelProperty(value = "商户头图")
    private String shopPhoto;

    @ApiModelProperty(value = "一级业态名称")
    private String commercialTypeName;

    @ApiModelProperty(value = "二级业态名称")
    private String subCommercialTypeName;

    @ApiModelProperty(value = "业态分类颜色")
    private String categoryColor;

    @ApiModelProperty(value = "人均")
    private Double perCost;

    public Double getPerCost() {
        return perCost;
    }

    public void setPerCost(Double perCost) {
        this.perCost = perCost;
    }

    public String getShopLogo() {
        return shopLogo;
    }

    public void setShopLogo(String shopLogo) {
        this.shopLogo = shopLogo;
    }

    public String getShopPhoto() {
        return shopPhoto;
    }

    public void setShopPhoto(String shopPhoto) {
        this.shopPhoto = shopPhoto;
    }

    public String getCommercialTypeName() {
        return commercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        this.commercialTypeName = commercialTypeName;
    }

    public String getSubCommercialTypeName() {
        return subCommercialTypeName;
    }

    public void setSubCommercialTypeName(String subCommercialTypeName) {
        this.subCommercialTypeName = subCommercialTypeName;
    }

    public String getCategoryColor() {
        return categoryColor;
    }

    public void setCategoryColor(String categoryColor) {
        this.categoryColor = categoryColor;
    }

    public String getDateTypeName() {
        return dateTypeName;
    }

    public void setDateTypeName(String dateTypeName) {
        this.dateTypeName = dateTypeName;
    }

    public Integer getFloorID() {
        return floorID;
    }

    public void setFloorID(Integer floorID) {
        this.floorID = floorID;
    }

    public String getFloorName() {
        return floorName;
    }

    public void setFloorName(String floorName) {
        this.floorName = floorName;
    }

    public String getDoorNo() {
        return doorNo;
    }

    public void setDoorNo(String doorNo) {
        this.doorNo = doorNo;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public long getShopID() {
        return shopID;
    }

    public void setShopID(long shopID) {
        this.shopID = shopID;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public LocalDateTime getStartDate() {
        return startDate;
    }

    public void setStartDate(LocalDateTime startDate) {
        this.startDate = startDate;
    }

    public LocalDateTime getEndDate() {
        return endDate;
    }

    public void setEndDate(LocalDateTime endDate) {
        this.endDate = endDate;
    }

    public LocalTime getDailyStartTime() {
        return dailyStartTime;
    }

    public void setDailyStartTime(LocalTime dailyStartTime) {
        this.dailyStartTime = dailyStartTime;
    }

    public LocalTime getDailyEndTime() {
        return dailyEndTime;
    }

    public void setDailyEndTime(LocalTime dailyEndTime) {
        this.dailyEndTime = dailyEndTime;
    }

//    public LocalTime getLatestEntryTime() {
//        return latestEntryTime;
//    }
//
//    public void setLatestEntryTime(LocalTime latestEntryTime) {
//        this.latestEntryTime = latestEntryTime;
//    }

    public Integer getEntryMethodType() {
        return entryMethodType;
    }

    public void setEntryMethodType(Integer entryMethodType) {
        this.entryMethodType = entryMethodType;
    }

    public boolean isOpenQueue() {
        return openQueue;
    }

    public void setOpenQueue(boolean openQueue) {
        this.openQueue = openQueue;
    }

    public boolean isEndQueue() {
        return endQueue;
    }

    public void setEndQueue(boolean endQueue) {
        this.endQueue = endQueue;
    }

    public Integer getQueueNumber() {
        return queueNumber;
    }

    public void setQueueNumber(Integer queueNumber) {
        this.queueNumber = queueNumber;
    }

    public Integer getTotalNumber() {
        return totalNumber;
    }

    public void setTotalNumber(Integer totalNumber) {
        this.totalNumber = totalNumber;
    }

    public int getRemainCount() {
        return remainCount;
    }

    public void setRemainCount(int remainCount) {
        this.remainCount = remainCount;
    }
}
