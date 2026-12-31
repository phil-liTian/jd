package com.jd.mallcoo.common.apidto.mall.response;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 商铺信息模型
 */
@ApiModel("商铺信息模型")
public class ShopInfoModel {

    @ApiModelProperty(value = "楼层系统id", required = false)
    private int FloorID;

    @ApiModelProperty(value = "所在楼层", required = false)
    private String FloorName;

    @ApiModelProperty(value = "是否有活动", required = false)
    private boolean HasActivity;

    @ApiModelProperty(value = "是否有团购", required = false)
    private boolean HasGroupon;

    @ApiModelProperty(value = "优惠名称", required = false)
    private String PromotionName;

    @ApiModelProperty(value = "营业状态：营业中|1，停止营业|2，装修中|3,即将开业|4", required = false)
    private int OpStatus;

    @ApiModelProperty(value = "营业时间", required = false)
    private String BusinessHours;

    @ApiModelProperty(value = "营业面积", required = false)
    private double Area;

    @ApiModelProperty(value = "商户状态", required = false)
    private int Status;

    @ApiModelProperty(value = "铺位号", required = false)
    private String DoorNo;

    @ApiModelProperty(value = "人均", required = false)
    private double PerCost;

    @ApiModelProperty(value = "电话", required = false)
    private String Phone;

    @ApiModelProperty(value = "简介", required = false)
    private String Desc;

    @ApiModelProperty(value = "修改时间", required = false)
    private LocalDateTime UpdateTime;

    @ApiModelProperty(value = "卡优惠结束时间", required = false)
    private LocalDateTime PromotionEndTime;

    @ApiModelProperty(value = "卡优惠内容", required = false)
    private String PromotionInfo;

    @ApiModelProperty(value = "商户模式", required = false)
    private int ShopMode;

    @ApiModelProperty(value = "是否有优惠", required = false)
    private boolean HasPromotion;

    @ApiModelProperty(value = "街区名称", required = false)
    private String BlockName;

    @ApiModelProperty(value = "街区ID", required = false)
    private int BlockID;

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "商场名称", required = false)
    private String MallName;

    @ApiModelProperty(value = "商户ID", required = false)
    private long ShopID;

    @ApiModelProperty(value = "商户名称", required = false)
    private String ShopName;

    @ApiModelProperty(value = "ShopCode(Crm)", required = false)
    private String ShopCode;

    @ApiModelProperty(value = "补充名称(门店名称)(别名)", required = false)
    private String SecondaryName;

    @ApiModelProperty(value = "拼音", required = false)
    private String PinYin;

    @ApiModelProperty(value = "地址", required = false)
    private String Address;

    @ApiModelProperty(value = "商户类型：1普通,2餐饮,3影院,4KTV,5冰场", required = false)
    private int ShopType;

    @ApiModelProperty(value = "商户、品牌宣传图片(头图)", required = false)
    private String Photo;

    @ApiModelProperty(value = "标签", required = false)
    private List<String> TagList;

    @ApiModelProperty(value = "业态ID 一级", required = false)
    private int CommercialTypeID;

    @ApiModelProperty(value = "业态名称 一级", required = false)
    private String CommercialTypeName;

    @ApiModelProperty(value = "业态ID 二级", required = false)
    private int SubCommercialTypeID;

    @ApiModelProperty(value = "业态名称 二级", required = false)
    private String SubCommercialTypeName;

    @ApiModelProperty(value = "业态颜色值", required = false)
    private String CategoryColor;

    @ApiModelProperty(value = "Logo", required = false)
    private String Logo;

    @ApiModelProperty(value = "是否积分商户", required = false)
    private boolean IsBonusShop;

    public ShopInfoModel() {
    }

    // Getters and Setters

    public int getFloorID() {
        return FloorID;
    }

    public void setFloorID(int FloorID) {
        this.FloorID = FloorID;
    }

    public String getFloorName() {
        return FloorName;
    }

    public void setFloorName(String FloorName) {
        this.FloorName = FloorName;
    }

    public boolean getHasActivity() {
        return HasActivity;
    }

    public void setHasActivity(boolean HasActivity) {
        this.HasActivity = HasActivity;
    }

    public boolean getHasGroupon() {
        return HasGroupon;
    }

    public void setHasGroupon(boolean HasGroupon) {
        this.HasGroupon = HasGroupon;
    }

    public String getPromotionName() {
        return PromotionName;
    }

    public void setPromotionName(String PromotionName) {
        this.PromotionName = PromotionName;
    }

    public int getOpStatus() {
        return OpStatus;
    }

    public void setOpStatus(int OpStatus) {
        this.OpStatus = OpStatus;
    }

    public String getBusinessHours() {
        return BusinessHours;
    }

    public void setBusinessHours(String BusinessHours) {
        this.BusinessHours = BusinessHours;
    }

    public double getArea() {
        return Area;
    }

    public void setArea(double Area) {
        this.Area = Area;
    }

    public int getStatus() {
        return Status;
    }

    public void setStatus(int Status) {
        this.Status = Status;
    }

    public String getDoorNo() {
        return DoorNo;
    }

    public void setDoorNo(String DoorNo) {
        this.DoorNo = DoorNo;
    }

    public double getPerCost() {
        return PerCost;
    }

    public void setPerCost(double PerCost) {
        this.PerCost = PerCost;
    }

    public String getPhone() {
        return Phone;
    }

    public void setPhone(String Phone) {
        this.Phone = Phone;
    }

    public String getDesc() {
        return Desc;
    }

    public void setDesc(String Desc) {
        this.Desc = Desc;
    }

    public LocalDateTime getUpdateTime() {
        return UpdateTime;
    }

    public void setUpdateTime(LocalDateTime UpdateTime) {
        this.UpdateTime = UpdateTime;
    }

    public LocalDateTime getPromotionEndTime() {
        return PromotionEndTime;
    }

    public void setPromotionEndTime(LocalDateTime PromotionEndTime) {
        this.PromotionEndTime = PromotionEndTime;
    }

    public String getPromotionInfo() {
        return PromotionInfo;
    }

    public void setPromotionInfo(String PromotionInfo) {
        this.PromotionInfo = PromotionInfo;
    }

    public int getShopMode() {
        return ShopMode;
    }

    public void setShopMode(int ShopMode) {
        this.ShopMode = ShopMode;
    }

    public boolean getHasPromotion() {
        return HasPromotion;
    }

    public void setHasPromotion(boolean HasPromotion) {
        this.HasPromotion = HasPromotion;
    }

    public String getBlockName() {
        return BlockName;
    }

    public void setBlockName(String BlockName) {
        this.BlockName = BlockName;
    }

    public int getBlockID() {
        return BlockID;
    }

    public void setBlockID(int BlockID) {
        this.BlockID = BlockID;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public String getMallName() {
        return MallName;
    }

    public void setMallName(String MallName) {
        this.MallName = MallName;
    }

    public long getShopID() {
        return ShopID;
    }

    public void setShopID(long ShopID) {
        this.ShopID = ShopID;
    }

    public String getShopName() {
        return ShopName;
    }

    public void setShopName(String ShopName) {
        this.ShopName = ShopName;
    }

    public String getShopCode() {
        return ShopCode;
    }

    public void setShopCode(String ShopCode) {
        this.ShopCode = ShopCode;
    }

    public String getSecondaryName() {
        return SecondaryName;
    }

    public void setSecondaryName(String SecondaryName) {
        this.SecondaryName = SecondaryName;
    }

    public String getPinYin() {
        return PinYin;
    }

    public void setPinYin(String PinYin) {
        this.PinYin = PinYin;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String Address) {
        this.Address = Address;
    }

    public int getShopType() {
        return ShopType;
    }

    public void setShopType(int ShopType) {
        this.ShopType = ShopType;
    }

    public String getPhoto() {
        return Photo;
    }

    public void setPhoto(String Photo) {
        this.Photo = Photo;
    }

    public List<String> getTagList() {
        return TagList;
    }

    public void setTagList(List<String> TagList) {
        this.TagList = TagList;
    }

    public int getCommercialTypeID() {
        return CommercialTypeID;
    }

    public void setCommercialTypeID(int CommercialTypeID) {
        this.CommercialTypeID = CommercialTypeID;
    }

    public String getCommercialTypeName() {
        return CommercialTypeName;
    }

    public void setCommercialTypeName(String CommercialTypeName) {
        this.CommercialTypeName = CommercialTypeName;
    }

    public int getSubCommercialTypeID() {
        return SubCommercialTypeID;
    }

    public void setSubCommercialTypeID(int SubCommercialTypeID) {
        this.SubCommercialTypeID = SubCommercialTypeID;
    }

    public String getSubCommercialTypeName() {
        return SubCommercialTypeName;
    }

    public void setSubCommercialTypeName(String SubCommercialTypeName) {
        this.SubCommercialTypeName = SubCommercialTypeName;
    }

    public String getCategoryColor() {
        return CategoryColor;
    }

    public void setCategoryColor(String CategoryColor) {
        this.CategoryColor = CategoryColor;
    }

    public String getLogo() {
        return Logo;
    }

    public void setLogo(String Logo) {
        this.Logo = Logo;
    }

    public boolean getIsBonusShop() {
        return IsBonusShop;
    }

    public void setIsBonusShop(boolean IsBonusShop) {
        this.IsBonusShop = IsBonusShop;
    }
}
