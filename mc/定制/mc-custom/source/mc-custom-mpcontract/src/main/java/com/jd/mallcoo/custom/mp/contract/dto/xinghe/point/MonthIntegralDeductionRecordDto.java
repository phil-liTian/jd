package com.jd.mallcoo.custom.mp.contract.dto.xinghe.point;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import io.swagger.annotations.ApiModelProperty;

public class MonthIntegralDeductionRecordDto {

    @ExcelIgnore
    private String id;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    @ExcelIgnore
    private Long mallID;

    @ExcelProperty("项目名称")
    private String mallName;

    @ApiModelProperty(value = "店铺ID")
    @ExcelIgnore
    private long shopID;

    @ApiModelProperty(value = "店铺名称")
    @ExcelProperty("商户名称")
    private String shopName;

    @ApiModelProperty(value = "消费金额")
    @ExcelProperty("交易金额")
    private double amount;

    @ApiModelProperty(value = "消费金额")
    @ExcelProperty("支付金额")
    private double payAmount;


    @ApiModelProperty(value = "消耗积分")
    @ExcelProperty("积分抵扣值")
    private double useBonus;

    @ApiModelProperty(value = "抵扣金额")
    @ExcelProperty("积分抵扣金额")
    private double deductionAmount;


    @ExcelProperty("年份")
    private Integer year;

    @ExcelProperty("月份")
    private Integer month;

    @ExcelProperty("备注")
    private String remark;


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

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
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
