package com.jd.mallcoo.custom.contract.base.mq;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/1/21 11:03
 * @Desc TODO
 */
public class MQSalesReportRequest {

    /**
     * 销售数据上报ID
     */
    private long id;

    /**
     * 商场ID
     */
    private long mallId;

    /**
     * 上报日期
     */
    private String incomeDate;

    /**
     * （收入）上报总金额
     */
    private double incomeAmount;

    /**
     * （收入）上报总笔数
     */
    private int incomeCount;

    /**
     * 收银类型ID
     */
    private long cashTypeID;

    /**
     * 收银类型
     */
    private String cashType;

    /**
     * 单据
     */
    private List<String> photos;

    /**
     * 备注
     */
    private String remark;

    /**
     * 商户ID
     */
    private long shopId;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getIncomeDate() {
        return incomeDate;
    }

    public void setIncomeDate(String incomeDate) {
        this.incomeDate = incomeDate;
    }

    public double getIncomeAmount() {
        return incomeAmount;
    }

    public void setIncomeAmount(double incomeAmount) {
        this.incomeAmount = incomeAmount;
    }

    public int getIncomeCount() {
        return incomeCount;
    }

    public void setIncomeCount(int incomeCount) {
        this.incomeCount = incomeCount;
    }

    public long getCashTypeID() {
        return cashTypeID;
    }

    public void setCashTypeID(long cashTypeID) {
        this.cashTypeID = cashTypeID;
    }

    public String getCashType() {
        return cashType;
    }

    public void setCashType(String cashType) {
        this.cashType = cashType;
    }

    public List<String> getPhotos() {
        return photos;
    }

    public void setPhotos(List<String> photos) {
        this.photos = photos;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }
}
