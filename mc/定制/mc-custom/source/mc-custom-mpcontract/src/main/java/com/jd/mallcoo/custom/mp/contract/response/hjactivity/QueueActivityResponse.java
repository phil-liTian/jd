package com.jd.mallcoo.custom.mp.contract.response.hjactivity;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.base.ShopInfoDto;
import com.jd.mallcoo.custom.mp.contract.response.hjlease.CardDepositAmountConfig;
import com.jd.mallcoo.custom.mp.contract.response.hjlease.GetLeaseItemDetailResponse;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.ArrayList;
import java.util.List;

public class QueueActivityResponse extends BaseDto {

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
    private List<Integer> entryMethodTypes;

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

    public String getActivityRule() {
        return activityRule;
    }

    public void setActivityRule(String activityRule) {
        this.activityRule = activityRule;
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
        List<Integer> types = new ArrayList<>();
        if(entryMethodType != null){
            switch (entryMethodType){
                case 0:
                    types.add(1);
                    types.add(2);
                    break;
                case 1:
                    types.add(1);
                    break;
                case 2:
                    types.add(2);
                    break;
                default:
                    break;
            }
        }
        this.entryMethodTypes = types;
        this.entryMethodType = entryMethodType;
    }

    public List<Integer> getEntryMethodTypes() {
        return entryMethodTypes;
    }

    public void setEntryMethodTypes(List<Integer> entryMethodTypes) {
        this.entryMethodTypes = entryMethodTypes;
    }

    // 排队系统配置表对象类
    public static class QueueSystemConfig {

        @ApiModelProperty(value = "排队须知")
        private String queueDes;

        @ApiModelProperty(value = "超时过号时效")
        private int callAheadTime; // 提前叫号时间，即顾客被叫到号后的等待时间（分钟）

        @ApiModelProperty(value = "超前叫号")
        private Integer advanceCall;//提前几位发送到号通知

        @ApiModelProperty(value = "是否开启超前叫号倒计时")
        private boolean allowAdvance;

        @ApiModelProperty(value = "是否允许员工线下代取号")
        private boolean allowOffline;

        @ApiModelProperty(value = "是否开启排队未入场惩罚的开关")
        private boolean enableNoShowPenalty;

        @ApiModelProperty(value = "累积多少个月内计算未入场")
        private int noShowPenaltyMoths;

        @ApiModelProperty(value = "未到场次数")
        private int noShowLimit; // 预约未到场取消预约资格的次数限制

        @ApiModelProperty(value = "频繁预约未到场禁止取号的月数")
        private int noShowPenaltyDurationMonths;

        @ApiModelProperty(value = "排队备注")
        private String remark;

        public boolean isAllowAdvance() {
            return allowAdvance;
        }

        public void setAllowAdvance(boolean allowAdvance) {
            this.allowAdvance = allowAdvance;
        }

        public Integer getAdvanceCall() {
            return advanceCall;
        }

        public void setAdvanceCall(Integer advanceCall) {
            this.advanceCall = advanceCall;
        }

        public String getRemark() {
            return remark;
        }

        public void setRemark(String remark) {
            this.remark = remark;
        }

        public String getQueueDes() {
            return queueDes;
        }

        public void setQueueDes(String queueDes) {
            this.queueDes = queueDes;
        }

        public int getCallAheadTime() {
            return callAheadTime;
        }

        public void setCallAheadTime(int callAheadTime) {
            this.callAheadTime = callAheadTime;
        }

        public boolean isAllowOffline() {
            return allowOffline;
        }

        public void setAllowOffline(boolean allowOffline) {
            this.allowOffline = allowOffline;
        }

        public boolean isEnableNoShowPenalty() {
            return enableNoShowPenalty;
        }

        public void setEnableNoShowPenalty(boolean enableNoShowPenalty) {
            this.enableNoShowPenalty = enableNoShowPenalty;
        }

        public int getNoShowPenaltyMoths() {
            return noShowPenaltyMoths;
        }

        public void setNoShowPenaltyMoths(int noShowPenaltyMoths) {
            this.noShowPenaltyMoths = noShowPenaltyMoths;
        }

        public int getNoShowLimit() {
            return noShowLimit;
        }

        public void setNoShowLimit(int noShowLimit) {
            this.noShowLimit = noShowLimit;
        }

        public int getNoShowPenaltyDurationMonths() {
            return noShowPenaltyDurationMonths;
        }

        public void setNoShowPenaltyDurationMonths(int noShowPenaltyDurationMonths) {
            this.noShowPenaltyDurationMonths = noShowPenaltyDurationMonths;
        }
    }
    //预约设置
    public static class ReserveSettings {

        @ApiModelProperty(value = "预约须知")
        private String reservationDes; // 预约须知
        @ApiModelProperty(value = "可提前预约活动的天数")
        private int daysAllowedForReservation; // 可提前预约活动的天数
        @ApiModelProperty(value = "每日放开新一天的预约时间")
        @JsonFormat(pattern = "HH:mm")
        private LocalTime dailyStartTime; // 每日放开新一天的预约时间
        @ApiModelProperty(value = "每场次开始前停止预约")
        private int latestReserveTime; // 每场次开始前停止预约

        // 场次设置
        @ApiModelProperty(value = "场次设置")
        private List<SessionSettingDTO> sessionSettings; // 场次时间和最大预约人数的设置

        @ApiModelProperty(value = "是否允许员工线下代取号")
        private boolean allowOffline;

        @ApiModelProperty(value = "是否开启排队未入场惩罚的开关")
        private boolean enableNoShowPenalty;

        @ApiModelProperty(value = "累积多少个月内计算未入场")
        private int noShowPenaltyMoths;

        @ApiModelProperty(value = "未到场次数")
        private int noShowLimit; // 预约未到场取消预约资格的次数限制

        @ApiModelProperty(value = "频繁预约未到场禁止取号的月数")
        private int noShowPenaltyDurationMonths;

        public String getReservationDes() {
            return reservationDes;
        }

        public void setReservationDes(String reservationDes) {
            this.reservationDes = reservationDes;
        }

        public int getDaysAllowedForReservation() {
            return daysAllowedForReservation;
        }

        public void setDaysAllowedForReservation(int daysAllowedForReservation) {
            this.daysAllowedForReservation = daysAllowedForReservation;
        }

        public LocalTime getDailyStartTime() {
            return dailyStartTime;
        }

        public void setDailyStartTime(LocalTime dailyStartTime) {
            this.dailyStartTime = dailyStartTime;
        }

        public int getLatestReserveTime() {
            return latestReserveTime;
        }

        public void setLatestReserveTime(int latestReserveTime) {
            this.latestReserveTime = latestReserveTime;
        }

        public List<SessionSettingDTO> getSessionSettings() {
            return sessionSettings;
        }

        public void setSessionSettings(List<SessionSettingDTO> sessionSettings) {
            this.sessionSettings = sessionSettings;
        }

        public boolean isAllowOffline() {
            return allowOffline;
        }

        public void setAllowOffline(boolean allowOffline) {
            this.allowOffline = allowOffline;
        }

        public boolean isEnableNoShowPenalty() {
            return enableNoShowPenalty;
        }

        public void setEnableNoShowPenalty(boolean enableNoShowPenalty) {
            this.enableNoShowPenalty = enableNoShowPenalty;
        }

        public int getNoShowPenaltyMoths() {
            return noShowPenaltyMoths;
        }

        public void setNoShowPenaltyMoths(int noShowPenaltyMoths) {
            this.noShowPenaltyMoths = noShowPenaltyMoths;
        }

        public int getNoShowLimit() {
            return noShowLimit;
        }

        public void setNoShowLimit(int noShowLimit) {
            this.noShowLimit = noShowLimit;
        }

        public int getNoShowPenaltyDurationMonths() {
            return noShowPenaltyDurationMonths;
        }

        public void setNoShowPenaltyDurationMonths(int noShowPenaltyDurationMonths) {
            this.noShowPenaltyDurationMonths = noShowPenaltyDurationMonths;
        }
    }

    public static class SessionSettingDTO {

        private String sessionID;//UUID

        @ApiModelProperty(value = "场次开始时间")
        @JsonFormat(pattern = "HH:mm")
        private LocalTime startTime;

        @ApiModelProperty(value = "场次结束时间")
        @JsonFormat(pattern = "HH:mm")
        private LocalTime endTime;

        @ApiModelProperty(value = "默认最大预约人数")
        private int maxReservation; // 默认最大预约人数
//
//        public SessionSetting(LocalTime startTime, LocalTime endTime, int maxLimit) {
//            this.setSessionID(UUID.randomUUID().toString());
//            this.setStartTime(startTime);
//            this.setEndTime(endTime);
//            this.setMaxReservation(maxLimit);
//        }
//        public SessionSetting() {
//        }


        public String getSessionID() {
            return sessionID;
        }

        public void setSessionID(String sessionID) {
            this.sessionID = sessionID;
        }

        public LocalTime getStartTime() {
            return startTime;
        }

        public void setStartTime(LocalTime startTime) {
            this.startTime = startTime;
        }

        public LocalTime getEndTime() {
            return endTime;
        }

        public void setEndTime(LocalTime endTime) {
            this.endTime = endTime;
        }

        public int getMaxReservation() {
            return maxReservation;
        }

        public void setMaxReservation(int maxReservation) {
            this.maxReservation = maxReservation;
        }
    }



    //申请人设置
    public static class ApplicantSetting {

        /**
         * 是否开启申请人次数限制
         */
        @ApiModelProperty(value = "EnableLimitFrequency")
        private boolean enableLimitFrequency;

        /**
         * 每日次数限制
         */
        @ApiModelProperty(value = "LimitFrequency")
        private int limitFrequency;


        /**
         * 是否开启申请人数限制
         */
        @ApiModelProperty(value = "EnableLimitNumber")
        private boolean enableLimitNumber;

        /**
         * 频繁预约未到场禁止取号的月数
         */
        @ApiModelProperty(value = "LimitNumber")
        private int limitNumber;

        public boolean isEnableLimitFrequency() {
            return enableLimitFrequency;
        }

        public void setEnableLimitFrequency(boolean enableLimitFrequency) {
            this.enableLimitFrequency = enableLimitFrequency;
        }

        public int getLimitFrequency() {
            return limitFrequency;
        }

        public void setLimitFrequency(int limitFrequency) {
            this.limitFrequency = limitFrequency;
        }

        public boolean isEnableLimitNumber() {
            return enableLimitNumber;
        }

        public void setEnableLimitNumber(boolean enableLimitNumber) {
            this.enableLimitNumber = enableLimitNumber;
        }

        public int getLimitNumber() {
            return limitNumber;
        }

        public void setLimitNumber(int limitNumber) {
            this.limitNumber = limitNumber;
        }
    }
}
