package com.jd.mallcoo.open.model.mongo.open.entity;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(collection = "CouponPutInInfo")
public class CouponPutInInfo extends EntityBase{

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 开发者ID
     */
    @Field("DevID")
    private Long devId;

    /**
     * 应用ID
     */
    @Field("AppID")
    private String appID;

    /**
     * 应用ID
     */
    @Field("AppName")
    private String appName;

    /**
     * 投放ID
     */
    @Field("PICMID")
    private Long picmId;

    /**
     * 券规则ID
     */
    @Field("CVRID")
    private Long cvrId;

    /**
     * 券名称【仅限首次新增时临时存储使用,让其在投放失败时可以重试】
     */
    @Field("CouponName")
    private String couponName;

    /**
     * 券规则编号【仅限首次新增时临时存储使用,让其在投放失败时可以重试】
     */
    @Field("CouponRuleNo")
    private String couponRuleNo;

    /**
     * 卡券类型【仅限首次新增时临时存储使用,让其在投放失败时可以重试】
     */
    @Field("CouponType")
    private Integer couponType;

    /**
     * 投放库存【仅限首次新增时临时存储使用,让其在投放失败时可以重试】
     */
    @Field("StoreCount")
    private Integer storeCount;

    /**
     * 每人最多领取数量（输入数字正整数）【仅限首次新增时临时存储使用,让其在投放失败时可以重试】
     */
    @Field("EPMaxGet")
    private Integer epMaxGet;

    /**
     * 是否开启每人无限领取【仅限首次新增时临时存储使用,让其在投放失败时可以重试】
     */
    @Field("IsEPMaxGetInfinite")
    private Boolean isEPMaxGetInfinite;

    /**
     * 每日最多领取数量（输入数字正整数）【仅限首次新增时临时存储使用,让其在投放失败时可以重试】
     */
    @Field("EDMaxGet")
    private Integer edMaxGet;

    /**
     * 是否开启每日无限领取【仅限首次新增时临时存储使用,让其在投放失败时可以重试】
     */
    @Field("IsEDMaxGetInfinite")
    private Boolean isEDMaxGetInfinite;


    @Field("origin")
    private Integer origin;

    /**
     * 1：数据正在更新中
     */
    @Field("Updating")
    private Integer updating;

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public Long getDevId() {
        return devId;
    }

    public void setDevId(Long devId) {
        this.devId = devId;
    }

    public String getAppID() {
        return appID;
    }

    public void setAppID(String appID) {
        this.appID = appID;
    }

    public String getAppName() {
        return appName;
    }

    public void setAppName(String appName) {
        this.appName = appName;
    }

    public Long getPicmId() {
        return picmId;
    }

    public void setPicmId(Long picmId) {
        this.picmId = picmId;
    }

    public Long getCvrId() {
        return cvrId;
    }

    public void setCvrId(Long cvrId) {
        this.cvrId = cvrId;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public String getCouponRuleNo() {
        return couponRuleNo;
    }

    public void setCouponRuleNo(String couponRuleNo) {
        this.couponRuleNo = couponRuleNo;
    }

    public Integer getCouponType() {
        return couponType;
    }

    public void setCouponType(Integer couponType) {
        this.couponType = couponType;
    }

    public Integer getStoreCount() {
        return storeCount;
    }

    public void setStoreCount(Integer storeCount) {
        this.storeCount = storeCount;
    }

    public Integer getEpMaxGet() {
        return epMaxGet;
    }

    public void setEpMaxGet(Integer epMaxGet) {
        this.epMaxGet = epMaxGet;
    }

    public Boolean getIsEPMaxGetInfinite() {
        return isEPMaxGetInfinite;
    }

    public void setIsEPMaxGetInfinite(Boolean isEPMaxGetInfinite) {
        this.isEPMaxGetInfinite = isEPMaxGetInfinite;
    }

    public Integer getEdMaxGet() {
        return edMaxGet;
    }

    public void setEdMaxGet(Integer edMaxGet) {
        this.edMaxGet = edMaxGet;
    }

    public Boolean getIsEDMaxGetInfinite() {
        return isEDMaxGetInfinite;
    }

    public void setIsEDMaxGetInfinite(Boolean isEDMaxGetInfinite) {
        this.isEDMaxGetInfinite = isEDMaxGetInfinite;
    }

    public Integer getOrigin() {
        return origin;
    }

    public void setOrigin(Integer origin) {
        this.origin = origin;
    }

    public Integer getUpdating() {
        return updating;
    }

    public void setUpdating(Integer updating) {
        this.updating = updating;
    }
}
