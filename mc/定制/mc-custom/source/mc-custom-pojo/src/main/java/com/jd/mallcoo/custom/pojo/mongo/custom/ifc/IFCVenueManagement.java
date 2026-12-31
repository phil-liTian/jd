package com.jd.mallcoo.custom.pojo.mongo.custom.ifc;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

@Document(collection = "IFCVenueManagement")
public class IFCVenueManagement extends BaseMallIdEntity {
    /**
     * 场馆编号
     */
    @Field(value = "VenueNo")
    private String venueNo;

    /**
     * 场馆名称
     */
    @Field(value = "Title")
    private String title;

    /**
     * 场馆名称
     */
    @Field(value = "SubTitle")
    private String subTitle;

    /**
     * 列表图
     */
    @Field(value = "ListImage")
    private String listImage;

    /**
     * 详情图
     */
    @Field(value = "DetailImages")
    private List<String> detailImages;

    /**
     * 单位
     * 30: 半小时 (默认且唯一)
     * 60：小时
     * 1: 分钟
     */
    @Field(value = "Units")
    private Integer units = 30;

    /**
     * 场馆描述
     */
    @Field(value = "Description")
    private String description;

    /**
     * 场馆使用须知
     */
    @Field(value = "Notice")
    private String notice;

    /**
     * 退订时效(分钟): 距离开始时间15分钟前，可退
     */
    @Field(value = "TimeLimitNear")
    private Integer timeLimitNear;

    /**
     * 可用会员等级
     */
    @Field(value = "MallCardIDs")
    private Long[] mallCardIDs;

    /**
     * 兑换比例
     */
    @Field(value = "IntegralRatio")
    private Long integralRatio;

    /**
     * 客服电话
     */
    @Field(value = "Telephone")
    private String telephone;

    /**
     * 订单短信通知手机
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 营业开始时间
     */
    @Field(value = "StartTime")
    private String startTime;

    /**
     * 营业截止时间
     */
    @Field(value = "EndTime")
    private String endTime;

    /**
     * 场馆状态
     * 1：上架
     * 2：下架
     */
    @Field(value = "Status")
    private Integer status;

    /**
     * 权重
     */
    @Field(value = "Rank")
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

    public Integer getUnits() {
        return units;
    }

    public void setUnits(Integer units) {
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
