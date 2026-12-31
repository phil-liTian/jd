package com.jdd.mallcoo.crm.risk.control.mp.upload;

import com.alibaba.excel.annotation.ExcelProperty;
import org.hibernate.validator.constraints.Length;

public class RiskUserRecordRemoveData extends UploadDataBase {

    @ExcelProperty(index = 0)
    private Long userId;

    @Length(max = 20)
    @ExcelProperty(index = 1)
    private String mobile;

    @Length(max = 150)
    @ExcelProperty(index = 2)
    private String operateRemark;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getOperateRemark() {
        return operateRemark;
    }

    public void setOperateRemark(String operateRemark) {
        this.operateRemark = operateRemark;
    }
}
