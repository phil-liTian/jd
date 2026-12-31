package com.jd.mallcoo.custom.contract.request.xtd;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-04-08
 */
public class EmployeeReceiveCouponRequest extends BaseMallIDRequest {
    /**
     * 员工工号
     */
    @JsonProperty("WorkNumber")
    private  String workNumber;

    /**
     * 身份证后六位
     */
    @JsonProperty("IDCardLastSixDigits")
    private String  idCardLastSixDigits;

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
