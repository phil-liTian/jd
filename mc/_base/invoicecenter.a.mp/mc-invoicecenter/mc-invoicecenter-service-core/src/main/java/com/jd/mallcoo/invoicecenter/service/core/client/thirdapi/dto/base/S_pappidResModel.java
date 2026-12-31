package com.jd.mallcoo.invoicecenter.service.core.client.thirdapi.dto.base;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invoicecenter.service.core.client.base.BaseWeiXinResponse;

/**
 * @author : penghaiqing3
 * @date : 2023/10/20 11:40
 * @desc : 文件描述
 */
public class S_pappidResModel extends BaseWeiXinResponse {
    @JsonProperty("invoice_url")
    public String invoice_url;
}
