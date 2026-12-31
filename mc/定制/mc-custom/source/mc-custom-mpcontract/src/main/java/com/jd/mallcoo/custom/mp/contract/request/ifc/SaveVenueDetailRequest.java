package com.jd.mallcoo.custom.mp.contract.request.ifc;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class SaveVenueDetailRequest extends BaseMallIDRequest {

    /*ID*/
    @ApiModelProperty(value = "ID")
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
    private String venueNo;

    /**
     * 场馆名称
     */
    private String title;

    /**
     * 场馆名称
     */
    private String subTitle;

    /**
     * 列表图
     */
    private String listImage;

    /**
     * 详情图
     */
    private List<String> detailImages;

    /**
     * 最小兑换单位
     * 30: 半小时 (默认且唯一)
     * 60：小时
     * 1: 分钟
     */
    private Long units = 30L;

    /**
     * 场馆描述
     */
    private String description;

    /**
     * 场馆使用须知
     */
    private String notice;

    /**
     * 退订时效(分钟): 距离开始时间15分钟前，可退
     */
    private Integer timeLimitNear;

    /**
     * 可用会员等级
     */
    private Long[] mallCardIDs;

    /**
     * 兑换比例
     */
    private Long integralRatio;

    /**
     * 客服电话
     */
    private String telephone;

    /**
     * 订单短信通知手机
     */
    private String mobile;

    /**
     * 营业开始时间
     */
    private String startTime;

    /**
     * 营业截止时间
     */
    private String endTime;

    /**
     * 场馆状态
     * 1：上架
     * 2：下架
     */
    private Integer status;

    /**
     * 权重
     */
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

    public List<String> getDetailImages() {
        return detailImages;
    }

    public void setDetailImages(List<String> detailImages) {
        this.detailImages = detailImages;
    }

    public Long getUnits() {
        return units;
    }

    public void setUnits(Long units) {
        this.units = units;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public String getNotice() {
        return notice;
    }

    public void setNotice(String notice) {
        this.notice = notice;
    }

    public Integer getTimeLimitNear() {
        return timeLimitNear;
    }

    public void setTimeLimitNear(Integer timeLimitNear) {
        this.timeLimitNear = timeLimitNear;
    }

    public Long[] getMallCardIDs() {
        return mallCardIDs;
    }

    public void setMallCardIDs(Long[] mallCardIDs) {
        this.mallCardIDs = mallCardIDs;
    }

    public Long getIntegralRatio() {
        return integralRatio;
    }

    public void setIntegralRatio(Long integralRatio) {
        this.integralRatio = integralRatio;
    }

    public String getTelephone() {
        return telephone;
    }

    public void setTelephone(String telephone) {
        this.telephone = telephone;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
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

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public int getRank() {
        return rank;
    }

    public void setRank(int rank) {
        this.rank = rank;
    }
}
