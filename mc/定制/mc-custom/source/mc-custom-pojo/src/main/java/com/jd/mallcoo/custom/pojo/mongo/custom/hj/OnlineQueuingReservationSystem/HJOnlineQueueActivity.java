package com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.model.*;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.List;

/**
 * 荟聚 线上排队预约活动
 */
@Document(collection = "HJOnlineQueueActivity")
public class HJOnlineQueueActivity extends BaseMallIdEntity {

    /**
     * 活动标题
     */
    @Field(value = "Title")
    private String title;

    /**
     * 活动图标
     */
    @Field(value = "Image")
    private String image;

    /**
     * 商户信息
     */
    @Field(value = "ShopInfo")
    private ShopInfo shopInfo;


    /**
     * 活动描述
     */
    @Field(value = "Description")
    private String description;

    /**
     * 活动规则
     */
    @Field(value = "ActivityRule")
    private String activityRule;

    /**
     * 活动类型
     * 1: 长期活动 、 周期活动
     * 2: 短期活动 、 自定义时段活动
     */
    @Field(value = "Type")
    private Integer type;

    /**
     * 自定义时段 自定义名称
     */
    @Field(value = "DateTypeName")
    private String dateTypeName;

    //region 周期活动 新增 工作日 、 节假日
    /**
     * 周期类型
     * SessionType
     *     WORKDAY(1, "工作日"),
     *     HOLIDAY(2,"节假日"),
     * 1: 工作日
     * 2: 节假日
     */
    @Field(value = "CycleTypes")
    private List<Integer> cycleTypes;
    //endregion


    //region 短期活动 自定义时段
    /**
     * 活动开始日期
     */
    @Field(value = "StartDate")
    private LocalDateTime startDate;

    /**
     * 活动截止日期
     */
    @Field(value = "EndDate")
    private LocalDateTime endDate;
    //endregion


    /**
     * 每日活动开始时间
     *  新增 场次功能 开始时间废弃
     */
    @Deprecated
    @Field(value = "DailyStartTime")
    private LocalTime dailyStartTime;

    /**
     * 每日活动结束时间
     *  新增 场次功能 结束时间废弃
     */
    @Deprecated
    @Field(value = "DailyEndTime")
    private LocalTime dailyEndTime;

//    /**
//     * 活动最晚入场时间
//     */
//    @Field(value = "LatestEntryTime")
//    private LocalTime latestEntryTime;

    /**
     * 入场方式
     * 0: 排队入场 + 预约入场
     * 1: 排队入场
     * 2: 预约入场
     */
    @Field(value = "EntryMethodType")
    private Integer entryMethodType;

    /**
     * 排队设置
     */
    @Field(value = "QueueSetting")
    private QueueSystemConfig queueSetting;

    /**
     * 预约设置 ， 已去除预约功能
     * 已废弃
     */
    @Deprecated
    @Field(value = "ReserveSetting")
    private ReserveSettings reserveSetting;

    /**
     * 申请人设置
     */
    @Field(value = "ApplicantSetting")
    private ApplicantSetting applicantSetting;


    /**
     * 付费设置
     */
    @Field(value = "FeeSetting")
    private FeeSetting feeSetting;

    /**
     * 广告图片
     */
    @Field(value = "ADImage")
    private String adImage;

    /**
     * 广告链接
     */
    @Field(value = "Url")
    private String url;
    @Field(value = "SysID")
    private String sysID;
    @Field(value = "SysDesc")
    private String sysDesc;


    public String getDateTypeName() {
        return dateTypeName;
    }

    public void setDateTypeName(String dateTypeName) {
        this.dateTypeName = dateTypeName;
    }

    public String getAdImage() {
        return adImage;
    }

    public void setAdImage(String adImage) {
        this.adImage = adImage;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getSysID() {
        return sysID;
    }

    public void setSysID(String sysID) {
        this.sysID = sysID;
    }

    public String getSysDesc() {
        return sysDesc;
    }

    public void setSysDesc(String sysDesc) {
        this.sysDesc = sysDesc;
    }

    public String getActivityRule() {
        return activityRule;
    }

    public void setActivityRule(String activityRule) {
        this.activityRule = activityRule;
    }

    public FeeSetting getFeeSetting() {
        return feeSetting;
    }

    public void setFeeSetting(FeeSetting feeSetting) {
        this.feeSetting = feeSetting;
    }

    public List<Integer> getCycleTypes() {
        return cycleTypes;
    }

    public void setCycleTypes(List<Integer> cycleTypes) {
        this.cycleTypes = cycleTypes;
    }

    public ApplicantSetting getApplicantSetting() {
        return applicantSetting;
    }

    public void setApplicantSetting(ApplicantSetting applicantSetting) {
        this.applicantSetting = applicantSetting;
    }

    public ShopInfo getShopInfo() {
        return shopInfo;
    }

    public void setShopInfo(ShopInfo shopInfo) {
        this.shopInfo = shopInfo;
    }

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public QueueSystemConfig getQueueSetting() {
        return queueSetting;
    }

    public void setQueueSetting(QueueSystemConfig queueSetting) {
        this.queueSetting = queueSetting;
    }

    @Deprecated
    public ReserveSettings getReserveSetting() {
        return reserveSetting;
    }

    @Deprecated
    public void setReserveSetting(ReserveSettings reserveSetting) {
        this.reserveSetting = reserveSetting;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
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

    @Deprecated
    public LocalTime getDailyStartTime() {
        return dailyStartTime;
    }

    @Deprecated
    public void setDailyStartTime(LocalTime dailyStartTime) {
        this.dailyStartTime = dailyStartTime;
    }

    @Deprecated
    public LocalTime getDailyEndTime() {
        return dailyEndTime;
    }

    @Deprecated
    public void setDailyEndTime(LocalTime dailyEndTime) {
        this.dailyEndTime = dailyEndTime;
    }
//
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

//
//    // 排队系统配置表对象类
//    public static class QueueSystemConfig
//    //预约设置
//    public static class ReserveSettings
//    public static class SessionSetting
//    //申请人设置
//    public static class ApplicantSetting

}
