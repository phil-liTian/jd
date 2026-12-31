package com.jd.mallcoo.custom.contract.dto.wushang;

import java.util.List;

public class SaleInfoListResponse {
    private Long totalcount;
    private List<SaleInfoList> saleInfoList;

    public Long getTotalcount() {
        return totalcount;
    }

    public void setTotalcount(Long totalcount) {
        this.totalcount = totalcount;
    }

    public List<SaleInfoList> getSaleInfoList() {
        return saleInfoList;
    }

    public void setSaleInfoList(List<SaleInfoList> saleInfoList) {
        this.saleInfoList = saleInfoList;
    }

    public static class SaleInfoList {

        private String saleid;
        private String branchcode;
        private String branchname;
        private String posno;
        private String billno;
        private String billdate;
        private String grossAmount;
        private String amount;
        private String point;
        private Integer billType;
        private List<ItemList> itemList;
        private List<PayList> payList;

        public String getSaleid() {
            return saleid;
        }

        public void setSaleid(String saleid) {
            this.saleid = saleid;
        }

        public String getBranchcode() {
            return branchcode;
        }

        public void setBranchcode(String branchcode) {
            this.branchcode = branchcode;
        }

        public String getBranchname() {
            return branchname;
        }

        public void setBranchname(String branchname) {
            this.branchname = branchname;
        }

        public String getPosno() {
            return posno;
        }

        public void setPosno(String posno) {
            this.posno = posno;
        }

        public String getBillno() {
            return billno;
        }

        public void setBillno(String billno) {
            this.billno = billno;
        }

        public String getBilldate() {
            return billdate;
        }

        public void setBilldate(String billdate) {
            this.billdate = billdate;
        }

        public String getGrossAmount() {
            return grossAmount;
        }

        public void setGrossAmount(String grossAmount) {
            this.grossAmount = grossAmount;
        }

        public String getAmount() {
            return amount;
        }

        public void setAmount(String amount) {
            this.amount = amount;
        }

        public String getPoint() {
            return point;
        }

        public void setPoint(String point) {
            this.point = point;
        }

        public Integer getBillType() {
            return billType;
        }

        public void setBillType(Integer billType) {
            this.billType = billType;
        }

        public List<ItemList> getItemList() {
            return itemList;
        }

        public void setItemList(List<ItemList> itemList) {
            this.itemList = itemList;
        }

        public List<PayList> getPayList() {
            return payList;
        }

        public void setPayList(List<PayList> payList) {
            this.payList = payList;
        }
    }

    public static class ItemList {
        private String saleid;
        private String num;
        private String grossAmount;
        private String amount;
        private String sno;
        private String itemCode;
        private String itemName;
        private String property;
        private String lCategoryCode;
        private String lCategoryName;
        private String mCategoryCode;
        private String mCategoryName;
        private String sCategoryCode;
        private String sCategoryName;
        private String shoppeCode;
        private String shoppeName;
        private String brandCode;
        private String brandName;
        private String vendCode;
        private String vendName;
        private String point;
        private String branchCode;
        private String branchName;
        private String posNo;
        private String billNo;
        private String billdate;

        public String getSaleid() {
            return saleid;
        }

        public void setSaleid(String saleid) {
            this.saleid = saleid;
        }

        public String getNum() {
            return num;
        }

        public void setNum(String num) {
            this.num = num;
        }

        public String getGrossAmount() {
            return grossAmount;
        }

        public void setGrossAmount(String grossAmount) {
            this.grossAmount = grossAmount;
        }

        public String getAmount() {
            return amount;
        }

        public void setAmount(String amount) {
            this.amount = amount;
        }

        public String getSno() {
            return sno;
        }

        public void setSno(String sno) {
            this.sno = sno;
        }

        public String getItemCode() {
            return itemCode;
        }

        public void setItemCode(String itemCode) {
            this.itemCode = itemCode;
        }

        public String getItemName() {
            return itemName;
        }

        public void setItemName(String itemName) {
            this.itemName = itemName;
        }

        public String getProperty() {
            return property;
        }

        public void setProperty(String property) {
            this.property = property;
        }

        public String getlCategoryCode() {
            return lCategoryCode;
        }

        public void setlCategoryCode(String lCategoryCode) {
            this.lCategoryCode = lCategoryCode;
        }

        public String getlCategoryName() {
            return lCategoryName;
        }

        public void setlCategoryName(String lCategoryName) {
            this.lCategoryName = lCategoryName;
        }

        public String getmCategoryCode() {
            return mCategoryCode;
        }

        public void setmCategoryCode(String mCategoryCode) {
            this.mCategoryCode = mCategoryCode;
        }

        public String getmCategoryName() {
            return mCategoryName;
        }

        public void setmCategoryName(String mCategoryName) {
            this.mCategoryName = mCategoryName;
        }

        public String getsCategoryCode() {
            return sCategoryCode;
        }

        public void setsCategoryCode(String sCategoryCode) {
            this.sCategoryCode = sCategoryCode;
        }

        public String getsCategoryName() {
            return sCategoryName;
        }

        public void setsCategoryName(String sCategoryName) {
            this.sCategoryName = sCategoryName;
        }

        public String getShoppeCode() {
            return shoppeCode;
        }

        public void setShoppeCode(String shoppeCode) {
            this.shoppeCode = shoppeCode;
        }

        public String getShoppeName() {
            return shoppeName;
        }

        public void setShoppeName(String shoppeName) {
            this.shoppeName = shoppeName;
        }

        public String getBrandCode() {
            return brandCode;
        }

        public void setBrandCode(String brandCode) {
            this.brandCode = brandCode;
        }

        public String getBrandName() {
            return brandName;
        }

        public void setBrandName(String brandName) {
            this.brandName = brandName;
        }

        public String getVendCode() {
            return vendCode;
        }

        public void setVendCode(String vendCode) {
            this.vendCode = vendCode;
        }

        public String getVendName() {
            return vendName;
        }

        public void setVendName(String vendName) {
            this.vendName = vendName;
        }

        public String getPoint() {
            return point;
        }

        public void setPoint(String point) {
            this.point = point;
        }

        public String getBranchCode() {
            return branchCode;
        }

        public void setBranchCode(String branchCode) {
            this.branchCode = branchCode;
        }

        public String getBranchName() {
            return branchName;
        }

        public void setBranchName(String branchName) {
            this.branchName = branchName;
        }

        public String getPosNo() {
            return posNo;
        }

        public void setPosNo(String posNo) {
            this.posNo = posNo;
        }

        public String getBillNo() {
            return billNo;
        }

        public void setBillNo(String billNo) {
            this.billNo = billNo;
        }

        public String getBilldate() {
            return billdate;
        }

        public void setBilldate(String billdate) {
            this.billdate = billdate;
        }
    }

    public static class PayList {
        private String saleid;
        private String amount;
        private String paymentType;
        private String paymentName;
        private Integer addPoint;
        private Integer sno;
        private String branchCode;
        private String branchName;
        private String posNo;
        private String billNo;
        private String billdate;

        public String getSaleid() {
            return saleid;
        }

        public void setSaleid(String saleid) {
            this.saleid = saleid;
        }

        public String getAmount() {
            return amount;
        }

        public void setAmount(String amount) {
            this.amount = amount;
        }

        public String getPaymentType() {
            return paymentType;
        }

        public void setPaymentType(String paymentType) {
            this.paymentType = paymentType;
        }

        public String getPaymentName() {
            return paymentName;
        }

        public void setPaymentName(String paymentName) {
            this.paymentName = paymentName;
        }

        public Integer getAddPoint() {
            return addPoint;
        }

        public void setAddPoint(Integer addPoint) {
            this.addPoint = addPoint;
        }

        public Integer getSno() {
            return sno;
        }

        public void setSno(Integer sno) {
            this.sno = sno;
        }

        public String getBranchCode() {
            return branchCode;
        }

        public void setBranchCode(String branchCode) {
            this.branchCode = branchCode;
        }

        public String getBranchName() {
            return branchName;
        }

        public void setBranchName(String branchName) {
            this.branchName = branchName;
        }

        public String getPosNo() {
            return posNo;
        }

        public void setPosNo(String posNo) {
            this.posNo = posNo;
        }

        public String getBillNo() {
            return billNo;
        }

        public void setBillNo(String billNo) {
            this.billNo = billNo;
        }

        public String getBilldate() {
            return billdate;
        }

        public void setBilldate(String billdate) {
            this.billdate = billdate;
        }
    }
}
