package com.jd.mallcoo.custom.mp.contract.request.huiju;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.dto.huiju.ServiceRegisterCategoryDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-04-12
 */
@ApiModel(value = "更新登记信息")
public class UpdateServiceRegisterConfigRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "主键ID")
    @JsonProperty("ID")
    private long id;
    /**
     * 登记类型
     * 3：广播服务
     * 4：失物/拾捡
     */
    @ApiModelProperty(value = "登记类型(3：广播服务,4：失物/拾捡)")
    @JsonProperty("Type")
    private int type;

    /**
     * 协议
     */
    @ApiModelProperty(value = "协议")
    @JsonProperty("Agreement")
    private String agreement;

    /**
     * 广告图片
     */
    @ApiModelProperty(value = "广告图片")
    @JsonProperty("AdvertPhoto")
    private String advertPhoto;

    /**
     * 打开 链接
     */
    @ApiModelProperty(value = "打开链接")
    @JsonProperty("AdvertUrl")
    private String advertUrl;

    /**
     * 打开 链接
     */
    @ApiModelProperty(value = "打开链接组件配置ID")
    @JsonProperty("AdvertSysFunctionID")
    private String advertSysFunctionID;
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
    @ApiModelProperty(value = "是否展示招领列表",name = "IsShowLostAndFound")
    @JsonProperty("IsShowLostAndFound")
    private Boolean isShowLostAndFound;
    //region 22.08.16 新增客服台领取地址可跳转配置
    /**
     * 打开 链接
     */
    @JsonProperty(value = "ServiceAddressUrl")
    @ApiModelProperty(value = "打开 链接",name = "ServiceAddressUrl")
    private String serviceAddressUrl;
    /**
     * 打开链接组件id
     */
    @ApiModelProperty(value = "打开链接组件id",name = "ServiceAddressSysID")
    @JsonProperty(value = "ServiceAddressSysID")
    private String serviceAddressSysID;
    /**
     * 驳回原因
     */
    @ApiModelProperty(value = "驳回原因",name = "RejectReasons")
    @JsonProperty(value = "RejectReasons")
    private List<String> rejectReasons;
    /**
     * 关联广播类型
     */
    @ApiModelProperty(value = "关联广播类型",name = "BroadcastCategoryId")
    @JsonProperty(value = "BroadcastCategoryId")
    private String broadcastCategoryId;
    /**
     * 广播次数上限
     * 0或者空表示不限
     */
    @ApiModelProperty(value = "广播次数上限 0或者空表示不限")
    @JsonProperty(value = "LimitBroadcastsNumber")
    private Long limitBroadcastsNumber;
    //endregion

    public List<String> getRejectReasons() {
        return rejectReasons;
    }

    public void setRejectReasons(List<String> rejectReasons) {
        this.rejectReasons = rejectReasons;
    }

    public String getServiceAddressUrl() {
        return serviceAddressUrl;
    }

    public void setServiceAddressUrl(String serviceAddressUrl) {
        this.serviceAddressUrl = serviceAddressUrl;
    }

    public String getServiceAddressSysID() {
        return serviceAddressSysID;
    }

    public void setServiceAddressSysID(String serviceAddressSysID) {
        this.serviceAddressSysID = serviceAddressSysID;
    }

    public Long getLimitBroadcastsNumber() {
        return limitBroadcastsNumber;
    }

    public void setLimitBroadcastsNumber(Long limitBroadcastsNumber) {
        this.limitBroadcastsNumber = limitBroadcastsNumber;
    }

    public String getBroadcastCategoryId() {
        return broadcastCategoryId;
    }

    public void setBroadcastCategoryId(String broadcastCategoryId) {
        this.broadcastCategoryId = broadcastCategoryId;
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

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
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

    public String getAdvertSysFunctionID() {
        return advertSysFunctionID;
    }

    public void setAdvertSysFunctionID(String advertSysFunctionID) {
        this.advertSysFunctionID = advertSysFunctionID;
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
}
