package com.jd.mallcoo.custom.mp.contract.dto.xadyc;

import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.custom.mp.contract.base.ImportValidate;

public class ImportXADYCMemberDiscountRequest extends ImportValidate {
    @ExcelProperty(index = 0)
    private String storeLocation;
    @ExcelProperty(index =1)
    public String floor;
    @ExcelProperty(index =2)
    private String brands;
    @ExcelProperty(index =3)
    private String color;
    @ExcelProperty(index =4)
    private String zhiZunKaDiscount;

    @ExcelProperty(index =5)
    private String cuiCanKaDiscount;
    @ExcelProperty(index =6)
    private String binFenKaDiscount;
    @ExcelProperty(index =7)
    private String isPointPaytxt;

    private Boolean isPointPay;
    @ExcelProperty(index =8)
    private String tel;
    @ExcelProperty(index =9)
    private String remark1;

    @ExcelProperty(index =10)
    private String remark2;

    @ExcelProperty(index =11)
    private String remark3;

    @ExcelProperty(index =12)
    private String remark4;

    @ExcelProperty(index =13)
    private String remark5;

    public String getStoreLocation() {
        return storeLocation;
    }

    public void setStoreLocation(String storeLocation) {
        this.storeLocation = storeLocation;
    }

    public String getIsPointPaytxt() {
        return isPointPaytxt;
    }

    public void setIsPointPaytxt(String isPointPaytxt) {
        this.isPointPaytxt = isPointPaytxt;
        if("是".equals(isPointPaytxt)){
            isPointPay=true;
        }else {
            isPointPay=false;
        }
    }

    public Boolean getPointPay() {
        return isPointPay;
    }

    public void setPointPay(Boolean pointPay) {
        isPointPay = pointPay;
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
