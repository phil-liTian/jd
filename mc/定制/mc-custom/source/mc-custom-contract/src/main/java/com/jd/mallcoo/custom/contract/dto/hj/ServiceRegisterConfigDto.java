package com.jd.mallcoo.custom.contract.dto.hj;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-04-13
 */
@ApiModel(value = "广播服务失物拾捡全局配置")
public class ServiceRegisterConfigDto  {
    /**
     * ID
     */
    @ApiModelProperty(value = "ID",name = "ID")
    @JsonProperty("ID")
    private Long id;
    /**
     * 登记类型
     * 3：广播服务
     * 4：失物/拾捡
     */
    @ApiModelProperty(value = "登记类型(3：广播服务,4：失物/拾捡)",name = "Type")
    @JsonProperty("Type")
    private int type;

    /**
     * 协议
     */
    @ApiModelProperty(value = "协议",name = "Agreement")
    @JsonProperty("Agreement")
    private String agreement;

    /**
     * 广告图片
     */
    @ApiModelProperty(value = "广告图片",name = "AdvertPhoto")
    @JsonProperty("AdvertPhoto")
    private String advertPhoto;

    /**
     * 打开 链接
     */
    @ApiModelProperty(value = "打开 链接",name = "AdvertUrl")
    @JsonProperty("AdvertUrl")
    private String advertUrl;
    /**
     * 客服电话
     */
    @ApiModelProperty(value = "客服电话")
    @JsonProperty("ServicePhone")
    private  String servicePhone;
    /**
     * 客服地址
     */
    @ApiModelProperty(value = "客服地址")
    @JsonProperty("ServiceAddress")
    private  String serviceAddress;
    /**
     * 温馨提示
     */
    @ApiModelProperty(value = "温馨提示")
    @JsonProperty("WarmPrompt")
    private  String warmPrompt;
    /**
     * 类别
     */
    @ApiModelProperty(value = "类别")
    @JsonProperty("Categories")
    private List<ServiceRegisterCategoryDto> categories;
    /**
     * 是否展示招领列表
     */
    @ApiModelProperty(value = "是否展示招领列表")
    @JsonProperty("IsShowLostAndFound")
    private Boolean isShowLostAndFound;
    /**
     * 关联广播类型
     */
    @ApiModelProperty(value = "关联广播类型")
    @JsonProperty(value = "BroadcastCategoryId")
    private String broadcastCategoryId;
    /**
     * 广播次数上限
     * 0或者空表示不限
     */
    @ApiModelProperty(value = "广播次数上限 0或者空表示不限")
    @JsonProperty(value = "LimitBroadcastsNumber")
    private Long limitBroadcastsNumber;
    //region 22.08.16 新增客服台领取地址可跳转配置
    /**
     * 打开 链接
     */
    @JsonProperty(value = "ServiceAddressUrl")
    @ApiModelProperty(value = "打开链接",name = "ServiceAddressUrl")
    private String serviceAddressUrl;
    //endregion

    public String getServiceAddressUrl() {
        return serviceAddressUrl;
    }

    public void setServiceAddressUrl(String serviceAddressUrl) {
        this.serviceAddressUrl = serviceAddressUrl;
    }

    public String getBroadcastCategoryId() {
        return broadcastCategoryId;
    }

    public void setBroadcastCategoryId(String broadcastCategoryId) {
        this.broadcastCategoryId = broadcastCategoryId;
    }

    public Long getLimitBroadcastsNumber() {
        return limitBroadcastsNumber;
    }

    public void setLimitBroadcastsNumber(Long limitBroadcastsNumber) {
        this.limitBroadcastsNumber = limitBroadcastsNumber;
    }

    public Boolean getShowLostAndFound() {
        if(isShowLostAndFound==null){
            return  false;
        }
        return isShowLostAndFound;
    }

    public void setShowLostAndFound(Boolean showLostAndFound) {
        isShowLostAndFound = showLostAndFound;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public String getAgreement() {
        return agreement;
    }

    public void setAgreement(String agreement) {
        this.agreement = agreement;
    }

    public String getAdvertPhoto() {
        return advertPhoto;
    }

    public void setAdvertPhoto(String advertPhoto) {
        this.advertPhoto = advertPhoto;
    }

    public String getAdvertUrl() {
        return advertUrl;
    }

    public void setAdvertUrl(String advertUrl) {
        this.advertUrl = advertUrl;
    }

    public String getServicePhone() {
        return servicePhone;
    }

    public void setServicePhone(String servicePhone) {
        this.servicePhone = servicePhone;
    }

    public String getServiceAddress() {
        return serviceAddress;
    }

    public void setServiceAddress(String serviceAddress) {
        this.serviceAddress = serviceAddress;
    }

    public String getWarmPrompt() {
        return warmPrompt;
    }

    public void setWarmPrompt(String warmPrompt) {
        this.warmPrompt = warmPrompt;
    }

    public List<ServiceRegisterCategoryDto> getCategories() {
        return categories;
    }

    public void setCategories(List<ServiceRegisterCategoryDto> categories) {
        this.categories = categories;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
