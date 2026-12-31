package com.jd.mallcoo.invoicecenter.service.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invoicecenter.service.contract.base.BaseWXResponse;

/**
 * @author : penghaiqing3
 * @date : 2023/10/27 17:55
 * @desc : 文件描述
 */
public class UploadImageResponse extends BaseWXResponse {

    @JsonProperty("url")
    public String url;
}
