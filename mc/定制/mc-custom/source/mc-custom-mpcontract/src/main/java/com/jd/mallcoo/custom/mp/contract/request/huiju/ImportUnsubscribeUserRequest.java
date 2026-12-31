package com.jd.mallcoo.custom.mp.contract.request.huiju;

import cn.hutool.core.util.StrUtil;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.ImportValidate;
import com.jd.mallcoo.custom.mp.contract.base.UploadDataBase;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

public class ImportUnsubscribeUserRequest  extends ImportValidate {
    /**
     * 手机号
     */
    @ExcelProperty(index = 0)
    private String mobile;

    @Override
    public String validate() {
        String msg = "";
        if (StrUtil.isEmpty(mobile)) {
            msg += "手机号为空";
        }
        return msg;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
