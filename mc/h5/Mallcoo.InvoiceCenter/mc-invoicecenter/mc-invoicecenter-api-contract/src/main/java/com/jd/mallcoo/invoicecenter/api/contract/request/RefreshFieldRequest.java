package com.jd.mallcoo.invoicecenter.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/11/16 10:43
 * @desc : 文件描述
 */
public class RefreshFieldRequest {
    /**
     * StartID
     */
    @JsonProperty("StartId")
    public long StartId;


    /**
     * StartID
     */
    @JsonProperty("EndId")
    public long EndId;
}
