package com.jd.mallcoo.invoicecenter.service.core.client.thirdapi.dto.base;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invoicecenter.service.core.client.base.BaseWeiXinResponse;

/**
 * @author : penghaiqing3
 * @date : 2023/10/31 10:25
 * @desc : 文件描述
 */
public class InsertInvoiceResModel extends BaseWeiXinResponse {
    /**
     * 发票code
     */
    @JsonProperty("code")
    public String code;

    @JsonProperty("openid")
    public String openid;
}
