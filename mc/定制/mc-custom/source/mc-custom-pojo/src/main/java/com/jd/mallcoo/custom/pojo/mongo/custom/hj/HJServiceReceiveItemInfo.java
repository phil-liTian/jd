package com.jd.mallcoo.custom.pojo.mongo.custom.hj;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 物品领取 物品信息
 * 礼品包装 礼品信息
 */
@Document(collection = "HJServiceReceiveItemInfo")
public class HJServiceReceiveItemInfo extends BaseMallIdEntity {

    /**
     * 物品编码
     */
    @Field(value = "ItemNo")
    private String itemNo;
    /**
     * 配置类型 ServiceTypeEnum
     */
    @Field(value = "Type")
    private Integer type;

    /**
     * 名称
     */
    @Field(value = "Name")
    private String name;

    /**
     * 展示图片
     */
    @Field(value = "Photo")
    private String photo;

    /**
     * 展示图片
     */
    @Field(value = "Icon")
    private String icon;

    /**
     * 协议
     */
    @Field(value = "Agreement")
    private String agreement;

//    /**
//     * 打开 链接
//     */
//    @Field(value = "Url")
//    private String url;

//    /**
//     * 打开 链接
//     */
//    @Field(value = "SysID")
//    private String sysID;

    /**
     * 敬请期待
     */
    @Field(value = "NoDetail")
    private Boolean noDetail;

    public Boolean getNoDetail() {
        return noDetail;
    }

    public void setNoDetail(Boolean noDetail) {
        this.noDetail = noDetail;
    }

    /**
     * 剩余库存
     */
    @Field(value = "Inventory")
    private Integer inventory;

    /**
     * 总投放库存
     */
    @Field(value = "InventoryCount")
    private Integer inventoryCount;

    /**
     * 领取地址
     */
    @Field(value = "Address")
    private String address;

    //region 22.08.16 新增客服台领取地址可跳转配置
    /**
     * 打开 链接
     */
//    @Field(value = "ShowText")
//    private String showText;
//    @Field(value = "HasAddressUrl")
//    private boolean hasAddressUrl;
    @Field(value = "Url")
    private String url;
    @Field(value = "SysID")
    private String sysID;
    //endregion




//    考虑多个领取地址需要一个列表储存；
    /**
     * 领取地址列表
     */
    @Field(value = "AddressList")
    private List<ReceiveAddressModel> addressList;
    /**
     * 领取限制 / 每人每天
     */
    @Field(value = "ReceiveLimit")
    private Integer receiveLimit;

    /**
     * 服务详情
     */
    @Field(value = "ItemRemark")
    private String itemRemark;


    /**
     * 支付金额 卡级配置
     */
    @Field(value = "MemberCardConfigList")
    private List<MemberCardReceiveModel> memberCardConfigList;


    /**
     * 券配置
     */
    @Field(value = "CouponInfoList")
    private List<CouponInfoModel> couponInfoList;

    /**
     * 权重
     */
    @Field(value = "Rank")
    private Integer rank;

    /**
     * 跳转升级地址
     */
    @Field(value = "UpgradeUrl")
    private String upgradeUrl;


    public String getItemNo() {
        return itemNo;
    }

    public void setItemNo(String itemNo) {
        this.itemNo = itemNo;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }

    public String getIcon() {
        return icon;
    }

    public void setIcon(String icon) {
        this.icon = icon;
    }

    public String getAgreement() {
        return agreement;
    }

    public void setAgreement(String agreement) {
        this.agreement = agreement;
    }

    public Integer getInventory() {
        return inventory;
    }

    public void setInventory(Integer inventory) {
        this.inventory = inventory;
    }

    public Integer getInventoryCount() {
        return inventoryCount;
    }

    public void setInventoryCount(Integer inventoryCount) {
        this.inventoryCount = inventoryCount;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public List<ReceiveAddressModel> getAddressList() {
        return addressList;
    }

    public void setAddressList(List<ReceiveAddressModel> addressList) {
        this.addressList = addressList;
    }

    public Integer getReceiveLimit() {
        return receiveLimit;
    }

    public void setReceiveLimit(Integer receiveLimit) {
        this.receiveLimit = receiveLimit;
    }

    public String getItemRemark() {
        return itemRemark;
    }

    public void setItemRemark(String itemRemark) {
        this.itemRemark = itemRemark;
    }

    public List<MemberCardReceiveModel> getMemberCardConfigList() {
        return memberCardConfigList;
    }

    public void setMemberCardConfigList(List<MemberCardReceiveModel> memberCardConfigList) {
        this.memberCardConfigList = memberCardConfigList;
    }

    public List<CouponInfoModel> getCouponInfoList() {
        return couponInfoList;
    }

    public void setCouponInfoList(List<CouponInfoModel> couponInfoList) {
        this.couponInfoList = couponInfoList;
    }

    public Integer getRank() {
        return rank;
    }

    public void setRank(Integer rank) {
        this.rank = rank;
    }

    public String getUpgradeUrl() {
        return upgradeUrl;
    }

    public void setUpgradeUrl(String upgradeUrl) {
        this.upgradeUrl = upgradeUrl;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getSysID() {
        return sysID;
    }

    public void setSysID(String sysID) {
        this.sysID = sysID;
    }
}
