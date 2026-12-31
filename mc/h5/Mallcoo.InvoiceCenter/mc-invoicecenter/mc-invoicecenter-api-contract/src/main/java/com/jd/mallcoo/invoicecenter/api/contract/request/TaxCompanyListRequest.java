package com.jd.mallcoo.invoicecenter.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/19 17:45
 * @desc : 文件描述
 */
public class TaxCompanyListRequest {
    @JsonProperty("TName")
    public String TName;
}
