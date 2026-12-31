package com.jd.mallcoo.synccore.model.mp.spmall;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.synccore.model.base.BaseMongoDataNoticeRequest;
import com.jd.mallcoo.synccore.model.base.Mp_TelPhone;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 商户表变更通知入参
 *
 * @author wangchongfei
 * @date 2021/7/20 16:07
 */
@Document(collection = "Shop")
public class ShopRequest extends BaseMongoDataNoticeRequest {

    /**
     * 商户ID
     */
    private long id;

    /**
     *项目ID
     */
    private Long MallID;

    /**
     *名称
     */
    private String Name;

    /**
     *补充名称
     */
    private String SecondaryName;

    /**
     *快速查询号
     */
    private String SearchNum;

    /**
     *拼音
     */
    private String PinYin;

    /**
     *商家编号
     */
    private String ShopCode;

    /**
     *业态ID 一级
     */
    private Integer CommercialTypeID;

    /**
     *业态名称 一级
     */
    private String CommercialTypeName;

    /**
     *业态ID 二级
     */
    private Integer SubCommercialTypeID;

    /**
     *业态名称 二级
     */
    private String SubCommercialTypeName;

    /**
     *商户类型
     */
    private Long ShopType;

    /**
     *商户模式
     */
    private Long ShopMode;

    /**
     *Logo
     */
    private String Logo;

    /**
     *商户、品牌宣传图片(头图)
     */
    private String Photo;

    /**
     *商户电话列表
     */
    private List<Mp_TelPhone> TelphoneList;

    /**
     *简介
     */
    private String Desc;

    /**
     *排序字段、权重
     */
    private Integer Rank;

    /**
     *地址
     */

    private String Address;

    /**
     * 商户状态
     */
    private Integer Status;

    /**
     * 修改人
     */
    private String Updator;

    /**
     * 修改人ID
     */
    private Long UpdatorID;

    /**
     * 修改时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss.SSS")
    private LocalDateTime UpdateTime;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public Long getMallID() {
        return MallID;
    }

    public void setMallID(Long mallID) {
        MallID = mallID;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public String getSecondaryName() {
        return SecondaryName;
    }

    public void setSecondaryName(String secondaryName) {
        SecondaryName = secondaryName;
    }

    public String getSearchNum() {
        return SearchNum;
    }

    public void setSearchNum(String searchNum) {
        SearchNum = searchNum;
    }

    public String getPinYin() {
        return PinYin;
    }

    public void setPinYin(String pinYin) {
        PinYin = pinYin;
    }

    public String getShopCode() {
        return ShopCode;
    }

    public void setShopCode(String shopCode) {
        ShopCode = shopCode;
    }

    public Integer getCommercialTypeID() {
        return CommercialTypeID;
    }

    public void setCommercialTypeID(Integer commercialTypeID) {
        CommercialTypeID = commercialTypeID;
    }

    public String getCommercialTypeName() {
        return CommercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        CommercialTypeName = commercialTypeName;
    }

    public Integer getSubCommercialTypeID() {
        return SubCommercialTypeID;
    }

    public void setSubCommercialTypeID(Integer subCommercialTypeID) {
        SubCommercialTypeID = subCommercialTypeID;
    }

    public String getSubCommercialTypeName() {
        return SubCommercialTypeName;
    }

    public void setSubCommercialTypeName(String subCommercialTypeName) {
        SubCommercialTypeName = subCommercialTypeName;
    }

    public Long getShopType() {
        return ShopType;
    }

    public void setShopType(Long shopType) {
        ShopType = shopType;
    }

    public Long getShopMode() {
        return ShopMode;
    }

    public void setShopMode(Long shopMode) {
        ShopMode = shopMode;
    }

    public String getLogo() {
        return Logo;
    }

    public void setLogo(String logo) {
        Logo = logo;
    }

    public String getPhoto() {
        return Photo;
    }

    public void setPhoto(String photo) {
        Photo = photo;
    }

    public String getDesc() {
        return Desc;
    }

    public void setDesc(String desc) {
        Desc = desc;
    }

    public Integer getRank() {
        return Rank;
    }

    public void setRank(Integer rank) {
        Rank = rank;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String address) {
        Address = address;
    }

    public List<Mp_TelPhone> getTelphoneList() {
        return TelphoneList;
    }

    public void setTelphoneList(List<Mp_TelPhone> telphoneList) {
        TelphoneList = telphoneList;
    }

    public Integer getStatus() {
        return Status;
    }

    public void setStatus(Integer status) {
        Status = status;
    }

    public String getUpdator() {
        return Updator;
    }

    public void setUpdator(String updator) {
        Updator = updator;
    }

    public Long getUpdatorID() {
        return UpdatorID;
    }

    public void setUpdatorID(Long updatorID) {
        UpdatorID = updatorID;
    }

    public LocalDateTime getUpdateTime() {
        return UpdateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        UpdateTime = updateTime;
    }
}
