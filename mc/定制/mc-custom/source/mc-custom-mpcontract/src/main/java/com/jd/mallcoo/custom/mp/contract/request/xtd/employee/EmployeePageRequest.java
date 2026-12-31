package com.jd.mallcoo.custom.mp.contract.request.xtd.employee;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-04-11
 */
public class EmployeePageRequest extends BasePageRequest {
    /**
     * 员工工号
     */
    @JsonProperty("WorkNumber")
    private  String workNumber;

    public String getWorkNumber() {
        return workNumber;
    }

    public void setWorkNumber(String workNumber) {
        this.workNumber = workNumber;
    }
}
