package com.jd.mallcoo.invoicecenter.service.core.client.thirdapi.dto.base;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invoicecenter.service.core.client.base.BaseWeiXinResponse;

/**
 * @author : penghaiqing3
 * @date : 2023/10/20 14:12
 * @desc : 文件描述
 */
public class WxAuthUrlResModel extends BaseWeiXinResponse {
    @JsonProperty("auth_url")
    public String auth_url;
    @JsonProperty("appid")
    public String appid;
}
