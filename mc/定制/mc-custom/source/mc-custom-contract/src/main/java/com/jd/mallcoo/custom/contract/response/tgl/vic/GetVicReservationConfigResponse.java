package com.jd.mallcoo.custom.contract.response.tgl.vic;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.contract.base.PostionLotDto;
import com.jd.mallcoo.custom.pojo.mongo.common.PostionLot;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDate;
import java.time.LocalTime;
import java.util.List;

/**
 * 查询预约配置响应
 */
public class GetVicReservationConfigResponse {

    /**
     * 预约说明
     */
    @ApiModelProperty(value = "预约说明")
    private String reservationDesc;


    /**
     * 扫码入场距离（米）
     */
    @ApiModelProperty(value = "扫码入场距离（米）")
    private int scanCodeDistance;

    /**
     * Vic场地坐标
     */
    @ApiModelProperty(value = "Vic场地坐标")
    private PostionLotDto vicLocation;

    /**
     * Vic场地名称
     */
    @ApiModelProperty(value = "Vic场地名称")
    private String vicName;

    /**
     * Vic场地地址
     */
    @ApiModelProperty(value = "Vic场地地址")
    private String vicAddress;

    /**
     * 首页图片
     */
    @ApiModelProperty(value = "首页图片")
    private String homePageImg;

    /**
     * 桌台图片
     */
    @ApiModelProperty(value = "桌台图片")
    private String tableImage;

    /**
     * 会员码刷新时间（秒）
     */
    @ApiModelProperty(value = "会员码刷新时间（秒）")
    private Integer codeRefreshSecs;

    /**
     * 人数限制
     */
    private int personLimitCount;

    /**
     * 开始前多久可以入场
     */
    private Integer comeInBefore;

    /**
     * 可预约日期
     */
    private List<String> availableDates;

    public List<String> getAvailableDates() {
        return availableDates;
    }

    public void setAvailableDates(List<String> availableDates) {
        this.availableDates = availableDates;
    }

    public Integer getComeInBefore() {
        return comeInBefore;
    }

    public void setComeInBefore(Integer comeInBefore) {
        this.comeInBefore = comeInBefore;
    }

    public String getTableImage() {
        return tableImage;
    }

    public void setTableImage(String tableImage) {
        this.tableImage = tableImage;
    }

    public String getReservationDesc() {
        return reservationDesc;
    }

    public void setReservationDesc(String reservationDesc) {
        this.reservationDesc = reservationDesc;
    }

    public int getScanCodeDistance() {
        return scanCodeDistance;
    }

    public void setScanCodeDistance(int scanCodeDistance) {
        this.scanCodeDistance = scanCodeDistance;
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