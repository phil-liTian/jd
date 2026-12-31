package com.jd.mallcoo.custom.mp.contract.dto.xtd.employee;

import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-04-08
 */
public class EmployeeExcelDto {
    /**
     * 员工工号
     */
    @JsonProperty("WorkNumber")
    @ExcelProperty("员工工号")
    private  String workNumber;

    /**
     * 身份证后六位
     */
    @ExcelProperty("身份证后六位")
    @JsonProperty("IDCardLastSixDigits")
    private String  idCardLastSixDigits;

    @ExcelProperty("备注")
    @JsonProperty("Remarks")
    private String  remarks;

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public String getWorkNumber() {
        return workNumber;
    }

    public void setWorkNumber(String workNumber) {
        this.workNumber = workNumber;
    }

    public String getIdCardLastSixDigits() {
        return idCardLastSixDigits;
    }

    public void setIdCardLastSixDigits(String idCardLastSixDigits) {
        this.idCardLastSixDigits = idCardLastSixDigits;
    }
}
