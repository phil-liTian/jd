package com.jd.mallcoo.custom.pojo.mongo.custom.xinghePoint;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseStringEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;


/**
 * 星河集团 月 抵扣记录
 */
@Document(collection = "XHMonthPointDeductionRecord")
public class XHMonthPointDeductionRecord extends BaseStringEntity {
    //
    // 摘要:
    //     集团ID
    @Field("GroupID")
    private long groupID;

    public long getGroupID() {
        return groupID;
    }

    public void setGroupID(long groupID) {
        this.groupID = groupID;
    }

    @Field("MallID")
    private Long mallID;

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    /**
     * 商场名称
     */
    @Field("MallName")
    private String mallName;

    @Field("Year")
    private Integer year;

    @Field("Month")
    private Integer month;

    /**
     * 店铺ID
     */
    @Field(value = "ShopID")
    private long shopID;

    /**
     * 店铺名称
     */
    @Field(value = "ShopName")
    private String shopName;


    /**
     * 月累计交易金额
     */
    @Field(value = "Amount")
    private double amount;

    /**
     * 月累计实付金额
     */
    @Field(value = "PayAmount")
    private double payAmount;

    /**
     * 月累计消耗积分
     */
    @Field(value = "UseBonus")
    private double useBonus;

    /**
     * 月累计抵扣金额
     */
    @Field(value = "DeductionAmount")
    private double deductionAmount;

    /**
     * 备注
     */
    @Field(value = "Remark")
    private String remark;

    @Field("UpdateTime")
    private LocalDateTime updateTime;

    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录更新者id
     */
    @Field("UpdatorID")
    private long updatorId;

    /**
     * 记录更新者用户名
     */
    @Field("Updator")
    private String updator;

    public long getUpdatorId() {
        return updatorId;
    }

    public void setUpdatorId(long updatorId) {
        this.updatorId = updatorId;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Integer getYear() {
        return year;
    }

    public void setYear(Integer year) {
        this.year = year;
    }

    public Integer getMonth() {
        return month;
    }

    public void setMonth(Integer month) {
        this.month = month;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public long getShopID() {
        return shopID;
    }

    public void setShopID(long shopID) {
        this.shopID = shopID;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public double getAmount() {
        return amount;
    }

    public void setAmount(double amount) {
        this.amount = amount;
    }

    public double getPayAmount() {
        return payAmount;
    }

    public void setPayAmount(double payAmount) {
        this.payAmount = payAmount;
    }

    public double getUseBonus() {
        return useBonus;
    }

    public void setUseBonus(double useBonus) {
        this.useBonus = useBonus;
    }

    public double getDeductionAmount() {
        return deductionAmount;
    }

    public void setDeductionAmount(double deductionAmount) {
        this.deductionAmount = deductionAmount;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
