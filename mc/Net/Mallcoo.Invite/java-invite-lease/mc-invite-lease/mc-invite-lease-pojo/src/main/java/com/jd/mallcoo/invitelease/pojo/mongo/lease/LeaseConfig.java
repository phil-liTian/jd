package com.jd.mallcoo.invitelease.pojo.mongo.lease;

import com.jd.mallcoo.invitelease.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Field;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 物品租借全局配置
 * @author mallcoo
 */
@Document(collection = "LeaseConfig")
public class LeaseConfig extends BaseEntity {

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallId;

    /**
     * 商场名称
     */
    @Field("MallName")
    private String mallName;

    /**
     * 仅预约
     */
    @Field("IsOnlyReservation")
    private boolean isOnlyReservation;

    /**
     * 单人租借物品总数 (不限为9999)
     */
    @Field("LeaseCountLimit")
    private int leaseCountLimit;

    /**
     * 提货期限(小时)
     */
    @Field("DeliveryDeadline")
    private double deliveryDeadline;

    /**
     * 租借物品库存提醒
     */
    @Field("IsInventoryReminder")
    private boolean isInventoryReminder;

    /**
     * 低库存数
     */
    @Field("InventoryLowNum")
    private int inventoryLowNum;

    /**
     * 提醒联系人
     */
    @Field("ReminderMobiles")
    private String reminderMobiles;

    /**
     * 提醒时段
     */
    @Field("ReminderBegin")
    private int reminderBegin;

    /**
     * 提醒时段
     */
    @Field("ReminderEnd")
    private int reminderEnd;

    /**
     * 领取地点
     */
    @Field("Address")
    private String address;

    /**
     * 租借须知
     */
    @Field("Info")
    private String info;

    /**
     * 逾期提示信息
     */
    @Field("OverdueInfo")
    private String overdueInfo;

    /**
     * 预约成功提醒文案
     */
    @Field("SuccessfullyBooked")
    private String successfullyBooked;

    /**
     * 是否开启必读
     */
    @Field("IsOpenProtocol")
    private boolean isOpenProtocol;

    /**
     * 物品租借协议
     */
    @Field("LeaseProtocol")
    private String leaseProtocol;

    /**
     * 租借物品领取地点
     */
    @Field("AddressList")
    private List<StockAddress> addressList;

    /**
     * 积分兑换现金比例 1元=100积分默认
     */
    @Field("BonusExchange")
    private int bonusExchange;

    /**
     * 归还和领取是否同一点
     */
    @Field("IsSameAddress")
    private boolean isSameAddress;

    // Getters and Setters

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public boolean isOnlyReservation() {
        return isOnlyReservation;
    }

    public void setOnlyReservation(boolean onlyReservation) {
        isOnlyReservation = onlyReservation;
    }

    public int getLeaseCountLimit() {
        return leaseCountLimit;
    }

    public void setLeaseCountLimit(int leaseCountLimit) {
        this.leaseCountLimit = leaseCountLimit;
    }

    public double getDeliveryDeadline() {
        return deliveryDeadline;
    }

    public void setDeliveryDeadline(double deliveryDeadline) {
        this.deliveryDeadline = deliveryDeadline;
    }

    public boolean isInventoryReminder() {
        return isInventoryReminder;
    }

    public void setInventoryReminder(boolean inventoryReminder) {
        this.isInventoryReminder = inventoryReminder;
    }

    public int getInventoryLowNum() {
        return inventoryLowNum;
    }

    public void setInventoryLowNum(int inventoryLowNum) {
        this.inventoryLowNum = inventoryLowNum;
    }

    public String getReminderMobiles() {
        return reminderMobiles;
    }

    public void setReminderMobiles(String reminderMobiles) {
        this.reminderMobiles = reminderMobiles;
    }

    public int getReminderBegin() {
        return reminderBegin;
    }

    public void setReminderBegin(int reminderBegin) {
        this.reminderBegin = reminderBegin;
    }

    public int getReminderEnd() {
        return reminderEnd;
    }

    public void setReminderEnd(int reminderEnd) {
        this.reminderEnd = reminderEnd;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public String getInfo() {
        return info;
    }

    public void setInfo(String info) {
        this.info = info;
    }

    public String getOverdueInfo() {
        return overdueInfo;
    }

    public void setOverdueInfo(String overdueInfo) {
        this.overdueInfo = overdueInfo;
    }

    public String getSuccessfullyBooked() {
        return successfullyBooked;
    }

    public void setSuccessfullyBooked(String successfullyBooked) {
        this.successfullyBooked = successfullyBooked;
    }

    public boolean isOpenProtocol() {
        return isOpenProtocol;
    }

    public void setOpenProtocol(boolean openProtocol) {
        this.isOpenProtocol = openProtocol;
    }

    public String getLeaseProtocol() {
        return leaseProtocol;
    }

    public void setLeaseProtocol(String leaseProtocol) {
        this.leaseProtocol = leaseProtocol;
    }

    public List<StockAddress> getAddressList() {
        return addressList;
    }

    public void setAddressList(List<StockAddress> addressList) {
        this.addressList = addressList;
    }

    public int getBonusExchange() {
        return bonusExchange;
    }

    public void setBonusExchange(int bonusExchange) {
        this.bonusExchange = bonusExchange;
    }

    public boolean isSameAddress() {
        return isSameAddress;
    }

    public void setSameAddress(boolean sameAddress) {
        this.isSameAddress = sameAddress;
    }
}
