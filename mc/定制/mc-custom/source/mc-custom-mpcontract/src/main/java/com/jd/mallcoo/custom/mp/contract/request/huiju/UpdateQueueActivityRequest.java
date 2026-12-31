package com.jd.mallcoo.custom.mp.contract.request.huiju;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.ShopInfoDto;
import com.jd.mallcoo.custom.mp.contract.response.hjactivity.CardDepositBonusConfigDTO;
import com.jd.mallcoo.custom.mp.contract.response.hjactivity.FeeSettingDTO;
import com.jd.mallcoo.custom.mp.contract.response.hjactivity.SessionInfoDTO;
import io.swagger.annotations.ApiModelProperty;
import com.jd.mallcoo.custom.mp.contract.response.hjactivity.QueueActivityResponse.*;

import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.List;

public class UpdateQueueActivityRequest extends BaseMallIDRequest {

    /**
     * ID
     */
    @NotNull
    @ApiModelProperty(value = "ID", required = true)
    @ExcelIgnore
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    @ApiModelProperty(value = "活动标题")
    private String title;

    private String image;

    @ApiModelProperty(value = "活动描述")
    private String description;

    @ApiModelProperty(value = "活动规则")
    private String activityRule;

    @ApiModelProperty(value = "商户信息")
    private ShopInfoDto shopInfo;

    /**
     * 活动类型
     * 1: 长期活动 、 周期活动
     * 2: 短期活动 、 自定义时段活动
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

    @ApiModelProperty(value = "QueueSetting")
    private QueueSystemConfig queueSetting;

    @Deprecated
    @ApiModelProperty(value = "ReserveSetting")
    private ReserveSettings reserveSetting;

    @ApiModelProperty(value = "ApplicantSetting")
    private ApplicantSetting applicantSetting;

    //region 新增 字段
    @ApiModelProperty(value = "周期类型")
    private List<String> cycleTypeStr;

    @ApiModelProperty(value = "付费设置")
    private FeeSettingDTO feeSetting;

    @ApiModelProperty(value = "工作日 场次信息")
    private List<SessionInfoDTO> workdaySessions;

    @ApiModelProperty(value = "假期 场次信息")
    private List<SessionInfoDTO> holidaySessions;

    @ApiModelProperty(value = "自定义时段 场次信息")
    private List<SessionInfoDTO> customDaySessions;

    /**
     * 广告图片
     */
    @ApiModelProperty(value = "ADImage")
    private String adImage;

    /**
     * 广告链接
     */
    @ApiModelProperty(value = "Url")
    private String url;
    @ApiModelProperty(value = "SysID")
    private String sysID;
    @ApiModelProperty(value = "SysDesc")
    private String sysDesc;
    //endregion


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

    public List<String> getCycleTypeStr() {
        return cycleTypeStr;
    }

    public void setCycleTypeStr(List<String> cycleTypeStr) {
        this.cycleTypeStr = cycleTypeStr;
    }

    public FeeSettingDTO getFeeSetting() {
        return feeSetting;
    }

    public void setFeeSetting(FeeSettingDTO feeSetting) {
        this.feeSetting = feeSetting;
    }

    public List<SessionInfoDTO> getWorkdaySessions() {
        return workdaySessions;
    }

    public void setWorkdaySessions(List<SessionInfoDTO> workdaySessions) {
        this.workdaySessions = workdaySessions;
    }

    public List<SessionInfoDTO> getHolidaySessions() {
        return holidaySessions;
    }

    public void setHolidaySessions(List<SessionInfoDTO> holidaySessions) {
        this.holidaySessions = holidaySessions;
    }

    public List<SessionInfoDTO> getCustomDaySessions() {
        return customDaySessions;
    }

    public void setCustomDaySessions(List<SessionInfoDTO> customDaySessions) {
        this.customDaySessions = customDaySessions;
    }

    public ApplicantSetting getApplicantSetting() {
        return applicantSetting;
    }

    public void setApplicantSetting(ApplicantSetting applicantSetting) {
        this.applicantSetting = applicantSetting;
    }

    public ShopInfoDto getShopInfo() {
        return shopInfo;
    }

    public void setShopInfo(ShopInfoDto shopInfo) {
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

    public ReserveSettings getReserveSetting() {
        return reserveSetting;
    }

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

    public String getActivityRule() {
        return activityRule;
    }

    public void setActivityRule(String activityRule) {
        this.activityRule = activityRule;
    }
}
