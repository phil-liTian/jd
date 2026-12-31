package com.jd.mallcoo.custom.mp.contract.request.shangjia;

import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;

/**
 * @author liuxiaoqing45
 * @date 2022-01-13
 */
public class PlateNoExcelDto {

    @ExcelAttribute(order =1,headerName = "手机号")
    private String mobile;


    @ExcelAttribute(order =2,headerName = "车牌号")
    private String plateNo;


    @ExcelAttribute(order =3,headerName = "车牌号类型")
    private String type;


    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }

    public String getType() {
        return type;
    }

    public void setType(String type) {
        this.type = type;
    }
}
