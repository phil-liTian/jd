package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 商场待处理事项
 *
 * @auth xyy
 * @date 2020-09-11
 */
@Data
public class MallTodoDTO {
    /**
     * 待处理事项名称
     */
    @JsonProperty("Name")
    private String name;

    /**
     * 跳转地址
     */
    @JsonProperty("Url")
    private String url;


    /**
     * 待处理数量
     */
    @JsonProperty("Count")
    private Long count;
}
