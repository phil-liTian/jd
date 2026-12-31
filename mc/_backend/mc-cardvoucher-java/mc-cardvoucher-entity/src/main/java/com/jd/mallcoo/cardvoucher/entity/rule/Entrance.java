package com.jd.mallcoo.cardvoucher.entity.rule;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 自定义入口
 */
@Data
public class Entrance {

    /**
     * 入口名称
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 引导语
     */
    @JsonProperty("Guide")
    private String guide;

    /**
     * 网页链接
     */
    @JsonProperty("Url")
    private String url;
}