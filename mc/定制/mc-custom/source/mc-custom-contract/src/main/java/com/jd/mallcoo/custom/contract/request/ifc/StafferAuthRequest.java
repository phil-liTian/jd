package com.jd.mallcoo.custom.contract.request.ifc;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-05-22
 */
public class StafferAuthRequest extends BaseMallIDRequest {

    /**
     * id
     */
    private long stafferId;

    public long getStafferId() {
        return stafferId;
    }

    public void setStafferId(long stafferId) {
        this.stafferId = stafferId;
    }
}
