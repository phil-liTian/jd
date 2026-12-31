package com.jd.mallcoo.custom.contract.dto.ifs;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/1/21 13:34
 * @Desc 销售数据传输对象
 */
public class SalesDataDto {
    /**
     * 上报日期
     */
    private LocalDateTime incomeDate;

    /**
     * 单据
     */
    private List<String> photos;

    /**
     * 单据号
     */
    private String orderId;

    /**
     * 商户编码
     */
    private String storeCode;

    /**
     * 上报备注
     */
    private String note;

    /**
     * 上报明细
     */
    private  List<SalesDataItemDto> salesDataItemDtoList;

    public static class SalesDataItemDto{
        /**
         * （收入）上报总金额
         */
        private double incomeAmount;

        /**
         * （收入）上报总笔数
         */
        private int incomeCount;

        /**
         * 收银类型
         */
        private String cashType;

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

        public String getCashType() {
            return cashType;
        }

        public void setCashType(String cashType) {
            this.cashType = cashType;
        }
    }

    public LocalDateTime getIncomeDate() {
        return incomeDate;
    }

    public void setIncomeDate(LocalDateTime incomeDate) {
        this.incomeDate = incomeDate;
    }

    public List<String> getPhotos() {
        return photos;
    }

    public void setPhotos(List<String> photos) {
        this.photos = photos;
    }

    public String getOrderId() {
        return orderId;
    }

    public void setOrderId(String orderId) {
        this.orderId = orderId;
    }

    public String getStoreCode() {
        return storeCode;
    }

    public void setStoreCode(String storeCode) {
        this.storeCode = storeCode;
    }

    public List<SalesDataItemDto> getSalesDataItemDtoList() {
        return salesDataItemDtoList;
    }

    public void setSalesDataItemDtoList(List<SalesDataItemDto> salesDataItemDtoList) {
        this.salesDataItemDtoList = salesDataItemDtoList;
    }

    public String getNote() {
        return note;
    }

    public void setNote(String note) {
        this.note = note;
    }
}