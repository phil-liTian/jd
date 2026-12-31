package com.jd.mallcoo.invoicecenter.service.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invoicecenter.service.contract.base.BaseWXResponse;

/**
 * @author : penghaiqing3
 * @date : 2023/10/27 17:22
 * @desc : 文件描述
 */
public class UploadPdfResponse extends BaseWXResponse {

    @JsonProperty(value = "s_media_id",required = false)
    public String s_media_id;
}
