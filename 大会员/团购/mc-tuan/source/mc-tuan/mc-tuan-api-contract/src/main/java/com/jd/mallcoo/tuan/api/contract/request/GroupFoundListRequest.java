package com.jd.mallcoo.tuan.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 获取正在拼单的拼单列表
 */
@Data
public class GroupFoundListRequest {
    /**
     * 商场Id
     */
    @JsonProperty("MallId")
    private long mallId;

    /**
     * 团购编号
     */
    @JsonProperty("TuanId")
    private long tuanId;
    /**
     * 用户Id
     */
    @JsonProperty("UserId")
    private long userId;

    /**
     * 查询的拼单数量
     */
    @JsonProperty("Count")
    private int count;

    /**
     * 构造参数
     */
    public GroupFoundListRequest() {
        count = 10;
    }
}
