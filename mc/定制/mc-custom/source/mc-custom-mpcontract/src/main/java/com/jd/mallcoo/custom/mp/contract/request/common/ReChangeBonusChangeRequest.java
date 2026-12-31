package com.jd.mallcoo.custom.mp.contract.request.common;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @author : penghaiqing3
 * @date : 2024/6/3 19:16
 * @desc : 文件描述
 */
public class ReChangeBonusChangeRequest extends BaseMallIDRequest {

    private String batchNo;

    public String getBatchNo() {
        return batchNo;
    }

    public void setBatchNo(String batchNo) {
        this.batchNo = batchNo;
    }
}
