package com.jd.mallcoo.custom.contract.response.hj;

import io.swagger.annotations.ApiModelProperty;

/**
 * 便民服务物品列表 响应模型
 * 用于 host-service 内部服务调用
 */
public class HJReceiveServiceItemResponse {

    @ApiModelProperty(value = "物品ID")
    private long id;

    @ApiModelProperty(value = "商场ID")
    private long mallID;

    /**
     * 配置类型 ServiceTypeEnum，1=便民服务(GOODSCOLLECTION)
     */
    @ApiModelProperty(value = "配置类型")
    private Integer type;

    @ApiModelProperty(value = "物品编号")
    private String itemNo;

    @ApiModelProperty(value = "名称")
    private String name;

    @ApiModelProperty(value = "展示图片")
    private String photo;

    @ApiModelProperty(value = "展示图标")
    private String icon;

    @ApiModelProperty(value = "敬请期待")
    private Boolean noDetail;

    @ApiModelProperty(value = "剩余库存")
    private Integer inventory;

    @ApiModelProperty(value = "总投放库存")
    private Integer inventoryCount;

    @ApiModelProperty(value = "领取地址")
    private String address;

    @ApiModelProperty(value = "明细跳转地址")
    private String detailUrl;

    @ApiModelProperty(value = "领取限制")
    private Integer receiveLimit;

    @ApiModelProperty(value = "服务详情")
    private String itemRemark;

    @ApiModelProperty(value = "创建时间")
    private String createTimeStr;

    @ApiModelProperty(value = "更新时间")
    private String updateTimeStr;

    @ApiModelProperty(value = "当前用户卡级对应支付金额（元），0表示免费；userId未传时为null")
    private Double amount;

    @ApiModelProperty(value = "当前用户卡级对应积分，0表示免费；userId未传时为null")
    private Double bonus;

    @ApiModelProperty(value = "匹配到的会员卡样ID；userId未传时为null")
    private Long cardTypeID;

    @ApiModelProperty(value = "升级引导页地址；卡级不满足时返回")
    private String upgradeUrl;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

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

    public Boolean getNoDetail() {
        return noDetail;
    }

    public void setNoDetail(Boolean noDetail) {
        this.noDetail = noDetail;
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

    public String getDetailUrl() {
        return detailUrl;
    }

    public void setDetailUrl(String detailUrl) {
        this.detailUrl = detailUrl;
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

    public String getCreateTimeStr() {
        return createTimeStr;
    }

    public void setCreateTimeStr(String createTimeStr) {
        this.createTimeStr = createTimeStr;
    }

    public String getUpdateTimeStr() {
        return updateTimeStr;
    }

    public void setUpdateTimeStr(String updateTimeStr) {
        this.updateTimeStr = updateTimeStr;
    }

    public Double getAmount() {
        return amount;
    }

    public void setAmount(Double amount) {
        this.amount = amount;
    }

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }

    public Long getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Long cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public String getUpgradeUrl() {
        return upgradeUrl;
    }

    public void setUpgradeUrl(String upgradeUrl) {
        this.upgradeUrl = upgradeUrl;
    }
}