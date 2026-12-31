package com.jd.mallcoo.tuan.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 分享信息请求
 */
@Data
public class ShareRequest {
    /**
     * 商场编号
     */
    @JsonProperty("MallId")
    private long mallId;
    /**
     * 团购编号
     */
    @JsonProperty("TuanId")
    private long tuanId;
}
