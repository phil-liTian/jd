package com.jd.mallcoo.invitelease.pojo.mongo.lease;

import com.jd.mallcoo.invitelease.pojo.mongo.base.AutoIncId;
import com.jd.mallcoo.invitelease.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Field;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.annotation.Transient;

import java.time.LocalDateTime;
import java.util.List;
import java.util.ArrayList;
import java.math.BigDecimal;

/**
 * 租借物品信息
 * @author mallcoo
 */
@Document(collection = "LeaseItemInfo")
public class LeaseItemInfo extends BaseEntity {

    public LeaseItemInfo() {
        this.cardLevelAmountList = new ArrayList<>();
        this.stockAddressList = new ArrayList<>();
        this.memberCardConfigList = new ArrayList<>();
        this.dateLimitType = 1; // 默认固定时段
        this.leaseDateLimit = -1; // 默认无
    }

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallId;

    /**
     * 物品名称
     */
    @Field("Name")
    private String name;

    /**
     * 库存
     */
    @Field("Inventory")
    private int inventory;

    /**
     * 总投放库存
     */
    @Field("InventoryCount")
    private int inventoryCount;

    /**
     * 总预约数量-预约成功/取消时更新
     */
    @Field("ReservationCount")
    private int reservationCount;

    /**
     * 是否在列表显示
     */
    @Field("IsShow")
    private boolean isShow;

    /**
     * 状态
     */
    @Field("Status")
    private int status;

    /**
     * 押金金额
     */
    @Field("Amount")
    private double amount;

    /**
     * 不同卡级押金金额
     */
    @Field("CardLevelAmountList")
    private List<CardLevelMoney> cardLevelAmountList;

    /**
     * 单人重复租借数 (不限为9999)
     */
    @Field("LeaseLimit")
    private int leaseLimit;

    /**
     * 租借期限-天
     */
    @Field("LeaseDateLimit")
    private int leaseDateLimit;

    /**
     * 租借期限-时间 (C# TimeSpan 格式字符串，如 "6.22:00:00" 或 "22:00:00")
     */
    @Field("LeaseTimeLimit")
    private String leaseTimeLimit;

    /**
     * 提前关闭预约入口-分钟
     */
    @Field("LeaseTimeLimitNear")
    private int leaseTimeLimitNear;

    /**
     * 排序权重
     */
    @Field("Rank")
    private int rank;

    /**
     * 图片
     */
    @Field("Image")
    private String image;

    /**
     * 物品租借期限
     */
    @Field("DateLimitType")
    private int dateLimitType;

    /**
     * 有效期的小时数
     */
    @Transient
    private Double leaseTimeLimitEf;

    /**
     * 库存分配
     */
    @Field("StockAddressList")
    private List<StockAddress> stockAddressList;

    /**
     * 积分抵扣现金是否开启
     */
    @Field("IsOpenBonusExchange")
    private boolean isOpenBonusExchange;

    /**
     * 服务费
     */
    @Field("ServiceCharge")
    private ServiceCharge serviceCharge;

    /**
     * 元/半小时， 不足半小时不收费
     */
    @Field("OverTimeMoney")
    private BigDecimal overTimeMoney;

    /**
     * 是否开启会员专享
     */
    @Field("IsOpenMemberCardConfig")
    private boolean isOpenMemberCardConfig;

    /**
     * 会员专享
     */
    @Field("MemberCardConfigList")
    private List<MemberCardConfig> memberCardConfigList;

    /**
     * 租借物品说明
     */
    @Field("ItemRemark")
    private String itemRemark;

    /**
     * 引导升级页地址
     */
    @Field("UpgradeUrl")
    private String upgradeUrl;

    /**
     * 物品报失退货租借机会
     */
    @Field("IsLossReturned")
    private boolean isLossReturned;

    // Getters and Setters

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getInventory() {
        return inventory;
    }

    public void setInventory(int inventory) {
        this.inventory = inventory;
    }

    public int getInventoryCount() {
        return inventoryCount;
    }

    public void setInventoryCount(int inventoryCount) {
        this.inventoryCount = inventoryCount;
    }

    public int getReservationCount() {
        return reservationCount;
    }

    public void setReservationCount(int reservationCount) {
        this.reservationCount = reservationCount;
    }

    public boolean isShow() {
        return isShow;
    }

    public void setShow(boolean show) {
        isShow = show;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public double getAmount() {
        return amount;
    }

    public void setAmount(double amount) {
        this.amount = amount;
    }

    public List<CardLevelMoney> getCardLevelAmountList() {
        return cardLevelAmountList;
    }

    public void setCardLevelAmountList(List<CardLevelMoney> cardLevelAmountList) {
        this.cardLevelAmountList = cardLevelAmountList;
    }

    public int getLeaseLimit() {
        return leaseLimit;
    }

    public void setLeaseLimit(int leaseLimit) {
        this.leaseLimit = leaseLimit;
    }

    public int getLeaseDateLimit() {
        return leaseDateLimit;
    }

    public void setLeaseDateLimit(int leaseDateLimit) {
        this.leaseDateLimit = leaseDateLimit;
    }

    public String getLeaseTimeLimit() {
        return leaseTimeLimit;
    }

    public void setLeaseTimeLimit(String leaseTimeLimit) {
        this.leaseTimeLimit = leaseTimeLimit;
    }

    public int getLeaseTimeLimitNear() {
        return leaseTimeLimitNear;
    }

    public void setLeaseTimeLimitNear(int leaseTimeLimitNear) {
        this.leaseTimeLimitNear = leaseTimeLimitNear;
    }

    public int getRank() {
        return rank;
    }

    public void setRank(int rank) {
        this.rank = rank;
    }

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public int getDateLimitType() {
        return dateLimitType;
    }

    public void setDateLimitType(int dateLimitType) {
        this.dateLimitType = dateLimitType;
    }

    public Double getLeaseTimeLimitEf() {
        return leaseTimeLimitEf;
    }

    public void setLeaseTimeLimitEf(Double leaseTimeLimitEf) {
        this.leaseTimeLimitEf = leaseTimeLimitEf;
    }

    public List<StockAddress> getStockAddressList() {
        return stockAddressList;
    }

    public void setStockAddressList(List<StockAddress> stockAddressList) {
        this.stockAddressList = stockAddressList;
    }

    public boolean isOpenBonusExchange() {
        return isOpenBonusExchange;
    }

    public void setOpenBonusExchange(boolean openBonusExchange) {
        this.isOpenBonusExchange = openBonusExchange;
    }

    public ServiceCharge getServiceCharge() {
        return serviceCharge;
    }

    public void setServiceCharge(ServiceCharge serviceCharge) {
        this.serviceCharge = serviceCharge;
    }

    public BigDecimal getOverTimeMoney() {
        return overTimeMoney;
    }

    public void setOverTimeMoney(BigDecimal overTimeMoney) {
        this.overTimeMoney = overTimeMoney;
    }

    public boolean isOpenMemberCardConfig() {
        return isOpenMemberCardConfig;
    }

    public void setOpenMemberCardConfig(boolean openMemberCardConfig) {
        this.isOpenMemberCardConfig = openMemberCardConfig;
    }

    public List<MemberCardConfig> getMemberCardConfigList() {
        return memberCardConfigList;
    }

    public void setMemberCardConfigList(List<MemberCardConfig> memberCardConfigList) {
        this.memberCardConfigList = memberCardConfigList;
    }

    public String getItemRemark() {
        return itemRemark;
    }

    public void setItemRemark(String itemRemark) {
        this.itemRemark = itemRemark;
    }

    public String getUpgradeUrl() {
        return upgradeUrl;
    }

    public void setUpgradeUrl(String upgradeUrl) {
        this.upgradeUrl = upgradeUrl;
    }

    public boolean isLossReturned() {
        return isLossReturned;
    }

    public void setLossReturned(boolean lossReturned) {
        this.isLossReturned = lossReturned;
    }

}
