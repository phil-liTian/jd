package com.jd.mallcoo.custom.mp.contract.response.huiju;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;


/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:20
 */
public class ReceiveServiceItemResponse extends BaseDto {

    /**
     * 配置类型 ServiceTypeEnum
     */
    @ApiModelProperty(value = "配置类型")
    private Integer type;

    @ApiModelProperty(value = "物品编号")
    private String itemNo;

    /**
     * 名称
     */
    @ApiModelProperty(value = "名称")
    private String name;

    /**
     * 展示图片 缩略图
     */
    @ApiModelProperty(value = "展示图片")
    private String photo;

    /**
     * 展示图片 缩略图
     */
    @ApiModelProperty(value = "展示图标")
    private String icon;


    /**
     * 协议
     */
//    @ApiModelProperty(value = "协议")
//    private String agreement;

    /**
     * 打开 链接
     */
//    @ApiModelProperty(value = "客服台地址展示文案")
//    private String showText;
//    @ApiModelProperty(value = "客服台地址可跳转")
//    private boolean hasAddressUrl;
    @ApiModelProperty(value = "打开 链接")
    private String url;
    @ApiModelProperty(value = "打开链接 系统ID")
    private String sysID;


    @ApiModelProperty(value = "敬请期待")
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
    @ApiModelProperty(value = "剩余库存")
    private Integer inventory;

    /**
     * 总投放库存
     */
    @ApiModelProperty(value = "总投放库存")
    private Integer inventoryCount;

    /**
     * 领取地址
     */
    @ApiModelProperty(value = "领取地址")
    private String address;

//    考虑多个领取地址需要一个列表储存；
    /**
     * 领取地址列表
     */
    @ApiModelProperty(value = "领取地址列表")
    private List<ReceiveAddressModel> addressList;
    /**
     * 领取限制 / 每人每天
     */
    @ApiModelProperty(value = "领取限制")
    private Integer receiveLimit;

    /**
     * 服务详情
     */
    @ApiModelProperty(value = "服务详情")
    private String itemRemark;


    /**
     * 支付金额 卡级配置
     */
    @ApiModelProperty(value = "支付金额")
    private List<MemberCardReceiveModel> memberCardConfigList;


    /**
     * 券配置
     */
    @ApiModelProperty(value = "券配置")
    private List<CouponInformationModel> couponInfoList;

    /**
     * 记录创建时间
     */
    @ApiModelProperty("更新时间")
    private String updateTimeStr;

    /**
     * 记录创建时间
     */
    @ApiModelProperty("创建时间")
    private String createTimeStr;

    /**
     * 权重
     */
    @ApiModelProperty(value = "权重")
    private Integer rank;


    /**
     * 跳转升级地址
     */
    @ApiModelProperty(value = "升级地址")
    private String upgradeUrl;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getItemNo() {
        return itemNo;
    }

    public void setItemNo(String itemNo) {
        this.itemNo = itemNo;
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

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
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

    public List<CouponInformationModel> getCouponInfoList() {
        return couponInfoList;
    }

    public void setCouponInfoList(List<CouponInformationModel> couponInfoList) {
        this.couponInfoList = couponInfoList;
    }

    public String getUpdateTimeStr() {
        return updateTimeStr;
    }

    public void setUpdateTimeStr(String updateTimeStr) {
        this.updateTimeStr = updateTimeStr;
    }

    public String getCreateTimeStr() {
        return createTimeStr;
    }

    public void setCreateTimeStr(String createTimeStr) {
        this.createTimeStr = createTimeStr;
    }

    public String getSysID() {
        return sysID;
    }

    public void setSysID(String sysID) {
        this.sysID = sysID;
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

}