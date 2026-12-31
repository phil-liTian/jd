package com.jd.mallcoo.invoicecenter.service.core.client.op.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/27 16:12
 * @desc : 文件描述
 */
public class MPConfigRequest {

    public MPConfigRequest() {
    }

    public MPConfigRequest(long mid, Integer pf) {
        this.MallID = mid;
        this.PlatForm = pf;
    }

    public long MallID;

    public Integer PlatForm;
}
