package com.jd.mallcoo.custom.contract.dto.renheng;

import com.alibaba.fastjson.JSON;

import java.util.ArrayList;
import java.util.List;

public class ECommerceSales {
    private String saleNo;
    private String saleDate;
    private String transType;
    private String isDeductPlus;
    private String posNo;
    private String shouldTotal;
    private String discountTotal;
    private String actualAmount;
    private String payTotal;
    private String salCount;
    private String mobile;


    private String goodsList;
    private String payList;
    private List<good> goods = new ArrayList<>();
    private List<pay> pays = new ArrayList<>();

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getGoodsList() {
        return JSON.toJSONString(goods);
    }


    public String getPayList() {
        return JSON.toJSONString(pays);
    }


    public void addGoods(good g) {
        this.goods.add(g);
    }


    public void addPays(pay p) {
        this.pays.add(p);
    }

    public String getSaleNo() {
        return saleNo;
    }

    public void setSaleNo(String saleNo) {
        this.saleNo = saleNo;
    }

    public String getSaleDate() {
        return saleDate;
    }

    public void setSaleDate(String saleDate) {
        this.saleDate = saleDate;
    }

    public String getTransType() {
        return transType;
    }

    public void setTransType(String transType) {
        this.transType = transType;
    }

    public String getIsDeductPlus() {
        return isDeductPlus;
    }

    public void setIsDeductPlus(String isDeductPlus) {
        this.isDeductPlus = isDeductPlus;
    }

    public String getPosNo() {
        return posNo;
    }

    public void setPosNo(String posNo) {
        this.posNo = posNo;
    }

    public String getShouldTotal() {
        return shouldTotal;
    }

    public void setShouldTotal(String shouldTotal) {
        this.shouldTotal = shouldTotal;
    }

    public String getDiscountTotal() {
        return discountTotal;
    }

    public void setDiscountTotal(String discountTotal) {
        this.discountTotal = discountTotal;
    }

    public String getActualAmount() {
        return actualAmount;
    }

    public void setActualAmount(String actualAmount) {
        this.actualAmount = actualAmount;
    }

    public String getPayTotal() {
        return payTotal;
    }

    public void setPayTotal(String payTotal) {
        this.payTotal = payTotal;
    }

    public String getSalCount() {
        return salCount;
    }

    public void setSalCount(String salCount) {
        this.salCount = salCount;
    }


    public static class good {
        private String index;
        private String pluId;
        private String pluCode;
        private String pluName;
        private String barCode;
        private String spec;
        private String unit;
        private String price;
        private String realPrice;
        private String transCount;
        private String shouldTotal;
        private String discountTotal;
        private String actualAmount;
        private String clerkId;
        private String clerkCode;

        public String getIndex() {
            return index;
        }

        public void setIndex(String index) {
            this.index = index;
        }

        public String getPluId() {
            return pluId;
        }

        public void setPluId(String pluId) {
            this.pluId = pluId;
        }

        public String getPluCode() {
            return pluCode;
        }

        public void setPluCode(String pluCode) {
            this.pluCode = pluCode;
        }

        public String getPluName() {
            return pluName;
        }

        public void setPluName(String pluName) {
            this.pluName = pluName;
        }

        public String getBarCode() {
            return barCode;
        }

        public void setBarCode(String barCode) {
            this.barCode = barCode;
        }

        public String getSpec() {
            return spec;
        }

        public void setSpec(String spec) {
            this.spec = spec;
        }

        public String getUnit() {
            return unit;
        }

        public void setUnit(String unit) {
            this.unit = unit;
        }

        public String getPrice() {
            return price;
        }

        public void setPrice(String price) {
            this.price = price;
        }

        public String getRealPrice() {
            return realPrice;
        }

        public void setRealPrice(String realPrice) {
            this.realPrice = realPrice;
        }

        public String getTransCount() {
            return transCount;
        }

        public void setTransCount(String transCount) {
            this.transCount = transCount;
        }

        public String getShouldTotal() {
            return shouldTotal;
        }

        public void setShouldTotal(String shouldTotal) {
            this.shouldTotal = shouldTotal;
        }

        public String getDiscountTotal() {
            return discountTotal;
        }

        public void setDiscountTotal(String discountTotal) {
            this.discountTotal = discountTotal;
        }

        public String getActualAmount() {
            return actualAmount;
        }

        public void setActualAmount(String actualAmount) {
            this.actualAmount = actualAmount;
        }

        public String getClerkId() {
            return clerkId;
        }

        public void setClerkId(String clerkId) {
            this.clerkId = clerkId;
        }

        public String getClerkCode() {
            return clerkCode;
        }

        public void setClerkCode(String clerkCode) {
            this.clerkCode = clerkCode;
        }
    }

    public static class pay {
        private String index;
        private String payType;
        private String payCode;
        private String payName;
        private String payNo;
        private String payTotal;

        public String getIndex() {
            return index;
        }

        public void setIndex(String index) {
            this.index = index;
        }

        public String getPayType() {
            return payType;
        }

        public void setPayType(String payType) {
            this.payType = payType;
        }

        public String getPayCode() {
            return payCode;
        }

        public void setPayCode(String payCode) {
            this.payCode = payCode;
        }

        public String getPayName() {
            return payName;
        }

        public void setPayName(String payName) {
            this.payName = payName;
        }

        public String getPayNo() {
            return payNo;
        }

        public void setPayNo(String payNo) {
            this.payNo = payNo;
        }

        public String getPayTotal() {
            return payTotal;
        }

        public void setPayTotal(String payTotal) {
            this.payTotal = payTotal;
        }
    }
}
