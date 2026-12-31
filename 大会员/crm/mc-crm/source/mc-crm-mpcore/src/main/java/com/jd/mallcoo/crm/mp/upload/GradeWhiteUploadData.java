package com.jd.mallcoo.crm.mp.upload;

import com.alibaba.excel.annotation.ExcelProperty;

import javax.validation.constraints.NotBlank;

/**
 * @author yuanchengman
 * @date 2023-02-14
 */
public class GradeWhiteUploadData extends UploadDataBase {
    /**
     * 手机号
     */
    @NotBlank
    @ExcelProperty(index = 0)
    private String mobile;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
