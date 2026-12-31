package com.jd.mallcoo.custom.pojo.mongo.custom.hj;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 广播服务 全局配置
 * 失物/拾捡 全局配置
 * @author liuxiaoqing45
 * @date 2022-04-11
 */
@Document(collection = "HJServiceRegisterConfig")
public class HJServiceRegisterConfig extends BaseMallIdEntity {
    /**
     * 登记类型
     * 3：广播服务
     * 4：失物/拾捡
     */
    @Field(value = "Type")
    private int type;

    /**
     * 协议
     */
    @Field(value = "Agreement")
    private String agreement;

    /**
     * 广告图片
     */
    @Field(value = "AdvertPhoto")
    private String advertPhoto;

    /**
     * 打开 链接
     */
    @Field(value = "AdvertUrl")
    private String advertUrl;

    /**
     * 打开 链接
     */
    @Field("AdvertSysFunctionID")
    private String advertSysFunctionID;
    /**
     * 客服电话
     */
    @Field(value = "ServicePhone")
    private  String servicePhone;
    /**
     * 客服地址
     */
    @Field(value = "ServiceAddress")
    private  String serviceAddress;
    //region 22.08.16 新增客服台领取地址可跳转配置
    /**
     * 打开 链接
     */
    @Field(value = "ServiceAddressUrl")
    private String serviceAddressUrl;
    /**
     * 打开链接组件id
     */
    @Field(value = "ServiceAddressSysID")
    private String serviceAddressSysID;
    //endregion
    /**
     * 温馨提示
     */
    @Field(value = "WarmPrompt")
    private  String warmPrompt;
    /**
     * 类别
     */
    @Field(value = "Categories")
    private List<HJServiceRegisterCategory> categories;
    /**
     * 是否展示招领列表
     */
    @Field(value = "IsShowLostAndFound")
    private Boolean isShowLostAndFound;
    /**
     * 关联广播类型
     */
    @Field(value = "BroadcastCategoryId")
    private String broadcastCategoryId;

    /**
     * 广播次数上限
     * 0或者空表示不限
     */
    @Field(value = "LimitBroadcastsNumber")
    private Long limitBroadcastsNumber;
    /**
     * 驳回原因
     */
    @Field(value = "RejectReasons")
    private List<String> rejectReasons;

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

    public String getWarmPrompt() {
        return warmPrompt;
    }

    public void setWarmPrompt(String warmPrompt) {
        this.warmPrompt = warmPrompt;
    }

    public String getServiceAddress() {
        return serviceAddress;
    }

    public void setServiceAddress(String serviceAddress) {
        this.serviceAddress = serviceAddress;
    }

    public List<HJServiceRegisterCategory> getCategories() {
        return categories;
    }

    public void setCategories(List<HJServiceRegisterCategory> categories) {
        this.categories = categories;
    }
}
