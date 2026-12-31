package com.jd.mallcoo.custom.mp.contract.dto.zhonghuan;

/**
 * @author liuxiaoqing45
 * @date 2025/11/11
 */

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025/11/11
 */
public class ReserveParkingSpaceConfigDto {
    /**
     * Banner
     */
    @JsonProperty(value = "BannerInfo")
    private List<BannerInfoDto> bannerInfo;
    /**
     * 服务内容
     */
    @JsonProperty(value = "ServiceContent")
    private  String serviceContent;
    /**
     * 客服电话
     */
    @JsonProperty(value = "CustomerServicePhone")
    private  String customerServicePhone;

    /**
     * 限制卡等级
     */
    @JsonProperty(value = "CardTypeIds")
    private List<Long> cardTypeIds;
    /**
     * 使用
     */
    @JsonProperty(value = "UseAgreement")
    private  String useAgreement;
    /**
     * 停车场编码
     */
    @JsonProperty(value = "ParkCode")
    private  String parkCode;
    /**
     * 停车场名称
     */
    @JsonProperty(value = "ParkName")
    @ApiModelProperty(value = "停车场名称",name = "ParkName")
    private String parkName;
    /**
     * 预定区域编号
     */
    @JsonProperty(value = "BookingPlaceId")
    private String bookingPlaceId;

    /**
     * 预定区域名称
     */
    @JsonProperty(value = "BookingPlaceName")
    private String bookingPlaceName;

    /**
     * 会员每日限制
     */
    @JsonProperty(value = "PlateLimitByPerson")
    private Integer plateLimitByPerson;

    public Integer getPlateLimitByPerson() {
        return plateLimitByPerson;
    }

    public void setPlateLimitByPerson(Integer plateLimitByPerson) {
        this.plateLimitByPerson = plateLimitByPerson;
    }

    public String getBookingPlaceName() {
        return bookingPlaceName;
    }

    public void setBookingPlaceName(String bookingPlaceName) {
        this.bookingPlaceName = bookingPlaceName;
    }

    public String getBookingPlaceId() {
        return bookingPlaceId;
    }

    public void setBookingPlaceId(String bookingPlaceId) {
        this.bookingPlaceId = bookingPlaceId;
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

    public List<BannerInfoDto> getBannerInfo() {
        return CollectionUtils.isEmpty(bannerInfo)?new ArrayList<>():bannerInfo;
    }

    public void setBannerInfo(List<BannerInfoDto> bannerInfo) {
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

    public List<Long> getCardTypeIds() {
        return CollectionUtils.isEmpty(cardTypeIds)?new ArrayList<>():cardTypeIds;
    }

    public void setCardTypeIds(List<Long> cardTypeIds) {
        this.cardTypeIds = cardTypeIds;
    }

    public String getUseAgreement() {
        return useAgreement;
    }

    public void setUseAgreement(String useAgreement) {
        this.useAgreement = useAgreement;
    }
}
