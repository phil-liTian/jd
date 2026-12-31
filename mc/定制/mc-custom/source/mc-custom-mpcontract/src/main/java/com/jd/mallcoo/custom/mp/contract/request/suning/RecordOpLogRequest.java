package com.jd.mallcoo.custom.mp.contract.request.suning;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @author : penghaiqing3
 * @date : 2024/6/12 17:21
 * @desc : 文件描述
 */
public class RecordOpLogRequest extends BaseMallIDRequest {
    /**
     * 关联业务id，编号，单号等
     */
    private String refId;

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }
}
