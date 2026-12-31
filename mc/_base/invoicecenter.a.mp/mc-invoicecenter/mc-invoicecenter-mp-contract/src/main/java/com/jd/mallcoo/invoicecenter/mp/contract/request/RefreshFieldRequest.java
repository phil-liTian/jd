package com.jd.mallcoo.invoicecenter.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/12/5 14:57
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
