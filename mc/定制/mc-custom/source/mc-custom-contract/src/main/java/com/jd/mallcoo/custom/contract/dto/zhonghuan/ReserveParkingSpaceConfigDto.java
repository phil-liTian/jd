package com.jd.mallcoo.custom.contract.dto.zhonghuan;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025/11/13
 */
public class ReserveParkingSpaceConfigDto {

    /**
     * Banner
     */
    @JsonProperty(value = "BannerInfo")
    @ApiModelProperty(value = "轮播图",name = "BannerInfo")
    private List<BannerInfoDto> bannerInfo;
    /**
     * 服务内容
     */
    @JsonProperty(value = "ServiceContent")
    @ApiModelProperty(value = "服务内容",name = "ServiceContent")
    private  String serviceContent;
    /**
     * 客服电话
     */
    @JsonProperty(value = "CustomerServicePhone")
    @ApiModelProperty(value = "客服电话（多个,隔开）",name = "CustomerServicePhone")
    private  String customerServicePhone;

    /**
     * 限制卡等级
     */
    @JsonProperty(value = "CardTypeIds")
    @ApiModelProperty(value = "限制卡等级",name = "CardTypeIds")
    private List<Long> cardTypeIds;

    /**
     * 限制卡等级
     */
    @JsonProperty(value = "CardTypeNames")
    @ApiModelProperty(value = "限制卡等级名称",name = "CardTypeNames")
    private List<String> cardTypeNames;


    /**
     * 限制卡Level
     */
    @JsonProperty(value = "CardTypeLevels")
    @ApiModelProperty(value = "限制卡Level",name = "CardTypeLevels")
    private List<Integer> cardTypeLevels;
    /**
     * 使用
     */
    @JsonProperty(value = "UseAgreement")
    @ApiModelProperty(value = "使用条款",name = "UseAgreement")
    private  String useAgreement;
    /**
     * 剩余车位
     */
    @JsonProperty(value = "BookRemainPlace")
    @ApiModelProperty(value = "剩余车位",name = "BookRemainPlace")
    private  long bookRemainPlace;

    public List<Integer> getCardTypeLevels() {
        return cardTypeLevels;
    }

    public void setCardTypeLevels(List<Integer> cardTypeLevels) {
        this.cardTypeLevels = cardTypeLevels;
    }

    public long getBookRemainPlace() {
        return bookRemainPlace;
    }

    public void setBookRemainPlace(long bookRemainPlace) {
        this.bookRemainPlace = bookRemainPlace;
    }

    public List<String> getCardTypeNames() {
        return cardTypeNames;
    }

    public void setCardTypeNames(List<String> cardTypeNames) {
        this.cardTypeNames = cardTypeNames;
    }

    public List<BannerInfoDto> getBannerInfo() {
        return bannerInfo;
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
        return cardTypeIds;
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
