package com.jd.mallcoo.custom.mp.contract.dto.xtd;

import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;

/**
 * @author liuxiaoqing45
 * @date 2022-01-13
 */
public class RelegationDetailsExcelDto {

    /**
     * 手机号
     */
    @ExcelAttribute(order =0,headerName = "手机号")
    private String mobile;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
