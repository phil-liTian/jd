package com.jd.mallcoo.custom.mp.contract.dto.xadyc;

import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

public class MemberDiscountResponse extends BaseDto {
    @ExcelAttribute(order = 0, headerName = "商户位置")
    private String storeLocation;

    @ExcelAttribute(order = 1, headerName = "楼层")
    public String floor;

    @ExcelAttribute(order = 2, headerName = "品牌名称")
    private String brands;

    @ExcelAttribute(order = 3, headerName = "颜色")
    private String color;

    @ExcelAttribute(order = 4, headerName = "至尊卡优惠")
    private String zhiZunKaDiscount;


    @ExcelAttribute(order = 5, headerName = "璀璨卡优惠")
    private String cuiCanKaDiscount;

    @ExcelAttribute(order = 6, headerName = "缤纷卡优惠")
    private String binFenKaDiscount;

//    @ExcelAttribute(order = 7, headerName = "是否积分支付")
    private Boolean isPointPay;

    @ExcelAttribute(order = 7, headerName = "是否积分支付")
    private String isPointPaytxt;

    @ExcelAttribute(order = 8, headerName = "电话")
    private String tel;

    @ExcelAttribute(order = 9, headerName = "备注1")
    private String remark1;


    @ExcelAttribute(order = 10, headerName = "备注2")
    private String remark2;


    @ExcelAttribute(order = 11, headerName = "备注3")
    private String remark3;

    @ExcelAttribute(order = 12, headerName = "备注4")

    private String remark4;


    @ExcelAttribute(order = 13, headerName = "备注5")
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
        return isPointPay;
    }

    public void setPointPay(Boolean pointPay) {
        isPointPay = pointPay;
        if(pointPay){
            isPointPaytxt="是";
        }else {
            isPointPaytxt="否";
        }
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
