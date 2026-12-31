package com.jd.mallcoo.custom.contract.response.ifc;

import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.util.List;

public class VenueModelResponse {

    /**
     * ID
     */
    @NotNull
    @ApiModelProperty(value = "ID", required = true)
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    /**
     * 场馆编号
     */
    @ApiModelProperty(value = "场馆编号")
    private String venueNo;

    /**
     * 场馆名称
     */
    @ApiModelProperty(value = "场馆名称")
    private String title;

    /**
     * 场馆名称
     */
    @ApiModelProperty(value = "场馆副标题")
    private String subTitle;

    /**
     * 头图
     */
    @ApiModelProperty(value = "列表图")
    private String listImage;

    /**
     * 可用会员等级
     */
    @ApiModelProperty(value = "会员等级")
    private Long[] mallCardIDs;

    /**
     * 最小兑换单位
     * 30: 半小时 (默认且唯一)
     * 60：小时
     * 1: 分钟
     */
    @ApiModelProperty(value = "最小兑换单位")
    private Long units;

    /**
     * 最小单位兑换 积分
     */
    @ApiModelProperty(value = "最小单位兑换 积分")
    private Long integralRatio;


    /**
     * 营业开始时间
     */
    @ApiModelProperty(value = "营业开始时间")
    private String startTime;

    /**
     * 营业截止时间
     */
    @ApiModelProperty(value = "营业截止时间")
    private String endTime;

    /**
     * 场馆预定状态
     * 1：可预订
     * 2：已约满
     */
    @ApiModelProperty(value = "场馆状态")
    private Integer venueStatus;

    @ApiModelProperty(value = "权重")
    private int rank;

    public String getVenueNo() {
        return venueNo;
    }

    public void setVenueNo(String venueNo) {
        this.venueNo = venueNo;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getSubTitle() {
        return subTitle;
    }

    public void setSubTitle(String subTitle) {
        this.subTitle = subTitle;
    }

    public String getListImage() {
        return listImage;
    }

    public void setListImage(String listImage) {
        this.listImage = listImage;
    }

    public Long[] getMallCardIDs() {
        return mallCardIDs;
    }

    public void setMallCardIDs(Long[] mallCardIDs) {
        this.mallCardIDs = mallCardIDs;
    }

    public Long getUnits() {
        return units;
    }

    public void setUnits(Long units) {
        this.units = units;
    }

    public String getStartTime() {
        return startTime;
    }

    public void setStartTime(String startTime) {
        this.startTime = startTime;
    }

    public String getEndTime() {
        return endTime;
    }

    public void setEndTime(String endTime) {
        this.endTime = endTime;
    }

    public Integer getVenueStatus() {
        return venueStatus;
    }

    public void setVenueStatus(Integer venueStatus) {
        this.venueStatus = venueStatus;
    }

    public int getRank() {
        return rank;
    }

    public void setRank(int rank) {
        this.rank = rank;
    }

    public Long getIntegralRatio() {
        return integralRatio;
    }

    public void setIntegralRatio(Long integralRatio) {
        this.integralRatio = integralRatio;
    }
}
