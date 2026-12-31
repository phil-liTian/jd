package com.jd.mallcoo.custom.pojo.mongo.custom.xadyc;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(collection = "XADYCMemberDiscount")
public class XADYCMemberDiscount extends BaseMallIdEntity {
    @Field("StoreLocation")
    private String storeLocation;
    @Field("Floor")
    public String floor;
    @Field("Brands")
    private String brands;
    @Field("Color")
    private String color;
    @Field("ZhiZunKaDiscount")
    private String zhiZunKaDiscount;

    @Field("CuiCanKaDiscount")
    private String cuiCanKaDiscount;
    @Field("BinFenDiscount")
    private String binFenKaDiscount;
    @Field("IsPointPay")
    private Boolean isPointPay;
    @Field("Tel")
    private String tel;
    @Field("Remark1")
    private String remark1;

    @Field("Remark2")
    private String remark2;

    @Field("Remark3")
    private String remark3;

    @Field("Remark4")
    private String remark4;

    @Field("Remark5")
    private String remark5;

    public String getZhiZunKaDiscount() {
        return zhiZunKaDiscount;
    }

    public void setZhiZunKaDiscount(String zhiZunKaDiscount) {
        this.zhiZunKaDiscount = zhiZunKaDiscount;
    }

    public String getCuiCanKaDiscount() {
        return cuiCanKaDiscount;
    }

    public void setCuiCanKaDiscount(String cuiCanKaDiscount) {
        this.cuiCanKaDiscount = cuiCanKaDiscount;
    }

    public String getBinFenKaDiscount() {
        return binFenKaDiscount;
    }

    public void setBinFenKaDiscount(String binFenKaDiscount) {
        this.binFenKaDiscount = binFenKaDiscount;
    }

    public String getRemark1() {
        return remark1;
    }

    public void setRemark1(String remark1) {
        this.remark1 = remark1;
    }

    public String getRemark2() {
        return remark2;
    }

    public void setRemark2(String remark2) {
        this.remark2 = remark2;
    }

    public String getRemark3() {
        return remark3;
    }

    public void setRemark3(String remark3) {
        this.remark3 = remark3;
    }

    public String getRemark4() {
        return remark4;
    }

    public void setRemark4(String remark4) {
        this.remark4 = remark4;
    }

    public String getRemark5() {
        return remark5;
    }

    public void setRemark5(String remark5) {
        this.remark5 = remark5;
    }

    public String getStoreLocation() {
        return storeLocation;
    }

    public void setStoreLocation(String storeLocation) {
        this.storeLocation = storeLocation;
    }

    public String getFloor() {
        return floor;
    }

    public void setFloor(String floor) {
        this.floor = floor;
    }

    public String getBrands() {
        return brands;
    }

    public void setBrands(String brands) {
        this.brands = brands;
    }

    public String getColor() {
        return color;
    }

    public void setColor(String color) {
        this.color = color;
    }

    public Boolean getPointPay() {
        return isPointPay;
    }

    public void setPointPay(Boolean pointPay) {
        isPointPay = pointPay;
    }

    public String getTel() {
        return tel;
    }

    public void setTel(String tel) {
        this.tel = tel;
    }
}
