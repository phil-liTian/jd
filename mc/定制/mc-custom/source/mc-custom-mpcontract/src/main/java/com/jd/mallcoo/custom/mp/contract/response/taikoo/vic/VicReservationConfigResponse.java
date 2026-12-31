package com.jd.mallcoo.custom.mp.contract.response.taikoo.vic;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.CardTypeDto;
import com.jd.mallcoo.custom.mp.contract.base.PostionLotDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.List;

/**
 * 太古汇VIC预约配置响应
 * <p>
 * 返回指定商场的VIC预约配置信息，包括免费预约次数、积分配置、
 * 预约时间设置、桌台配置、下午茶套餐等完整的配置数据
 * </p>
 * 
 * @author penghaiqing3
 * @date 2025/10/10
 * @version 1.0
 */
public class VicReservationConfigResponse {

    @ApiModelProperty(value = "配置ID")
    private Long id;

    @ApiModelProperty(value = "商场ID")
    private Long mallid;

    /**
     * 人数限制
     */
    private int personLimitCount;

    /**
     * 支持预约的卡级集合
     */
    @ApiModelProperty(value = "支持预约的卡级集合")
    private List<SupportCardLevelDto> supportCardLevels;

    @ApiModelProperty(value = "预约时间（未来几天）")
    private Integer reservationDays;

    @ApiModelProperty(value = "单次预约时长（小时）")
    private Integer reservationDuration;

    @ApiModelProperty(value = "预约场次间隔（分钟）")
    private Integer reservationInterval;

    /**
     * 预约开始前多久可以开始进入（分钟）
     */
    @ApiModelProperty(value = "预约开始前多久可以开始进入（分钟）")
    private Integer comeInBefore;

    @ApiModelProperty(value = "每日可预约开始时间")
    @JsonFormat(pattern = "HH:mm")
    private LocalTime dailyReservationStartTime;

    @ApiModelProperty(value = "每日可预约结束时间")
    @JsonFormat(pattern = "HH:mm")
    private LocalTime dailyReservationEndTime;

    @ApiModelProperty(value = "下午茶预约取消截止时间点")
    @JsonFormat(pattern = "HH:mm")
    private LocalTime teaCancellationDeadlineTime;

    @ApiModelProperty(value = "桌台图片URL")
    private String tableImage;

    @ApiModelProperty(value = "下午茶套餐免费次数/月")
    private Integer afternoonTeaFreeCount;

    /**
     * 下午茶套餐列表
     */
    @ApiModelProperty(value = "下午茶套餐列表")
    private List<VicAfternoonTeaPackageDto> afternoonTeaPackages;

    /**
     * 预约说明
     */
    @ApiModelProperty(value = "预约说明")
    private String reservationDesc;

    /**
     * 扫码入场距离（米）
     */
    @ApiModelProperty(value = "扫码入场距离（米）")
    private int scanCodeDistance = 2000;

    /**
     * Vic场地坐标
     */
    private PostionLotDto vicLocation;

    /**
     * Vic场地名称
     */
    private String vicName;

    /**
     * Vic场地地址
     */
    private String vicAddress;

    /**
     * 首页图片
     */
    private String homePageImg;

    /**
     * 会员码刷新时间（秒）
     */
    private Integer codeRefreshSecs;

    // Getter and Setter methods
    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getMallid() {
        return mallid;
    }

    public void setMallid(Long mallid) {
        this.mallid = mallid;
    }

    public String getReservationDesc() {
        return reservationDesc;
    }

    public void setReservationDesc(String reservationDesc) {
        this.reservationDesc = reservationDesc;
    }



    public Integer getReservationDays() {
        return reservationDays;
    }

    public void setReservationDays(Integer reservationDays) {
        this.reservationDays = reservationDays;
    }

    public Integer getReservationDuration() {
        return reservationDuration;
    }

    public void setReservationDuration(Integer reservationDuration) {
        this.reservationDuration = reservationDuration;
    }

    public Integer getReservationInterval() {
        return reservationInterval;
    }

    public void setReservationInterval(Integer reservationInterval) {
        this.reservationInterval = reservationInterval;
    }

    public LocalTime getDailyReservationStartTime() {
        return dailyReservationStartTime;
    }

    public void setDailyReservationStartTime(LocalTime dailyReservationStartTime) {
        this.dailyReservationStartTime = dailyReservationStartTime;
    }

    public LocalTime getDailyReservationEndTime() {
        return dailyReservationEndTime;
    }

    public void setDailyReservationEndTime(LocalTime dailyReservationEndTime) {
        this.dailyReservationEndTime = dailyReservationEndTime;
    }

    public LocalTime getTeaCancellationDeadlineTime() {
        return teaCancellationDeadlineTime;
    }

    public void setTeaCancellationDeadlineTime(LocalTime teaCancellationDeadlineTime) {
        this.teaCancellationDeadlineTime = teaCancellationDeadlineTime;
    }

    public String getTableImage() {
        return tableImage;
    }

    public void setTableImage(String tableImage) {
        this.tableImage = tableImage;
    }

    public Integer getAfternoonTeaFreeCount() {
        return afternoonTeaFreeCount;
    }

    public void setAfternoonTeaFreeCount(Integer afternoonTeaFreeCount) {
        this.afternoonTeaFreeCount = afternoonTeaFreeCount;
    }

    public List<SupportCardLevelDto> getSupportCardLevels() {
        return supportCardLevels;
    }

    public void setSupportCardLevels(List<SupportCardLevelDto> supportCardLevels) {
        this.supportCardLevels = supportCardLevels;
    }

    public List<VicAfternoonTeaPackageDto> getAfternoonTeaPackages() {
        return afternoonTeaPackages;
    }

    public void setAfternoonTeaPackages(List<VicAfternoonTeaPackageDto> afternoonTeaPackages) {
        this.afternoonTeaPackages = afternoonTeaPackages;
    }

    public int getScanCodeDistance() {
        return scanCodeDistance;
    }

    public void setScanCodeDistance(int scanCodeDistance) {
        this.scanCodeDistance = scanCodeDistance;
    }

    public Integer getComeInBefore() {
        return comeInBefore;
    }

    public void setComeInBefore(Integer comeInBefore) {
        this.comeInBefore = comeInBefore;
    }

    public PostionLotDto getVicLocation() {
        return vicLocation;
    }

    public void setVicLocation(PostionLotDto vicLocation) {
        this.vicLocation = vicLocation;
    }

    public String getVicName() {
        return vicName;
    }

    public void setVicName(String vicName) {
        this.vicName = vicName;
    }

    public String getVicAddress() {
        return vicAddress;
    }

    public void setVicAddress(String vicAddress) {
        this.vicAddress = vicAddress;
    }

    public String getHomePageImg() {
        return homePageImg;
    }

    public void setHomePageImg(String homePageImg) {
        this.homePageImg = homePageImg;
    }

    public Integer getCodeRefreshSecs() {
        return codeRefreshSecs;
    }

    public void setCodeRefreshSecs(Integer codeRefreshSecs) {
        this.codeRefreshSecs = codeRefreshSecs;
    }

    public int getPersonLimitCount() {
        return personLimitCount;
    }

    public void setPersonLimitCount(int personLimitCount) {
        this.personLimitCount = personLimitCount;
    }
}