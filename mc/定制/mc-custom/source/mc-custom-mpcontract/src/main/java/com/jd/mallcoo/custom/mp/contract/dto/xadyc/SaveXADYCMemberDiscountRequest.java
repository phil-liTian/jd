package com.jd.mallcoo.custom.mp.contract.dto.xadyc;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

public class SaveXADYCMemberDiscountRequest extends IdRequest {

    private String storeLocation;

    public String floor;

    private String brands;

    private String color;

    private String zhiZunKaDiscount;


    private String cuiCanKaDiscount;

    private String binFenKaDiscount;

    private Boolean isPointPay;

    private String tel;

    private String remark1;


    private String remark2;


    private String remark3;


    private String remark4;


    private String remark5;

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
        if(StrUtil.isBlank(color)){
            color="rgba(255, 255, 255, 0)";
        }
        return color;
    }

    public void setColor(String color) {
        this.color = color;
    }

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

    public Boolean getPointPay() {
        if (isPointPay == null) {
            isPointPay = false;
        }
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
}
