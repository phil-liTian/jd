package com.jd.mallcoo.custom.pojo.mongo.custom.zhonghuan;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.custom.renheng.ComponentConfig;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025/11/11
 */
@Document(collection = "ZhHReserveParkingSpaceConfig")
public class ReserveParkingSpaceConfig extends BaseMallIdEntity {
    /**
     * 停车场编码
     */
    @Field(value = "ParkCode")
    private  String parkCode;

    /**
     * 停车场名称
     */
    @Field(value = "ParkName")
    private String parkName;
    /**
     * Banner
     */
    @Field(value = "BannerInfo")
    private List<BannerInfo> bannerInfo;
    /**
     * 服务内容
     */
    @Field(value = "ServiceContent")
    private  String serviceContent;
    /**
     * 客服电话
     */
    @Field(value = "CustomerServicePhone")
    private  String customerServicePhone;

    /**
     * 限制卡等级
     */
    @Field(value = "CardTypeIds")
    private List<Long> cardTypeIds;
    /**
     * 使用
     */
    @Field(value = "UseAgreement")
    private  String useAgreement;

    /**
     * 预定区域编号
     */
    @Field(value = "BookingPlaceId")
    private String bookingPlaceId;

    /**
     * 预定区域名称
     */
    @Field(value = "BookingPlaceName")
    private String bookingPlaceName;
    /**
     * 会员每日限制
     */
    @Field(value = "PlateLimitByPerson")
    private Integer plateLimitByPerson;

    public Integer getPlateLimitByPerson() {
        return plateLimitByPerson;
    }

    public void setPlateLimitByPerson(Integer plateLimitByPerson) {
        this.plateLimitByPerson = plateLimitByPerson;
    }

    public String getBookingPlaceId() {
        return bookingPlaceId;
    }

    public void setBookingPlaceId(String bookingPlaceId) {
        this.bookingPlaceId = bookingPlaceId;
    }

    public String getBookingPlaceName() {
        return bookingPlaceName;
    }

    public void setBookingPlaceName(String bookingPlaceName) {
        this.bookingPlaceName = bookingPlaceName;
    }

    public String getParkName() {
        return parkName;
    }

    public void setParkName(String parkName) {
        this.parkName = parkName;
    }

    public String getParkCode() {
        return parkCode;
    }

    public void setParkCode(String parkCode) {
        this.parkCode = parkCode;
    }

    public List<Long> getCardTypeIds() {
        return cardTypeIds;
    }

    public void setCardTypeIds(List<Long> cardTypeIds) {
        this.cardTypeIds = cardTypeIds;
    }

    public List<BannerInfo> getBannerInfo() {
        return bannerInfo;
    }

    public void setBannerInfo(List<BannerInfo> bannerInfo) {
        this.bannerInfo = bannerInfo;
    }

    public String getServiceContent() {
        return serviceContent;
    }

    public void setServiceContent(String serviceContent) {
        this.serviceContent = serviceContent;
    }

    public String getCustomerServicePhone() {
        return customerServicePhone;
    }
    public void setCustomerServicePhone(String customerServicePhone) {
        this.customerServicePhone = customerServicePhone;
    }
    public String getUseAgreement() {
        return useAgreement;
    }

    public void setUseAgreement(String useAgreement) {
        this.useAgreement = useAgreement;
    }
}
