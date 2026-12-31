package com.jd.mallcoo.custom.contract.request.ifc;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-05-26
 */
public class StafferResignRequest extends BaseMallIDRequest {

    /**
     * 职工ID
     */
    private String stafferNo;

    /**
     * 状态
     */

    private int status;

    public String getStafferNo() {
        return stafferNo;
    }

    public void setStafferNo(String stafferNo) {
        this.stafferNo = stafferNo;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}
