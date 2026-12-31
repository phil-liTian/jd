package com.jd.paas.custom.api.core.client.custom.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/3/7 15:33
 * @Desc 实名认证响应
 */
@Data
public class PersonalCheckResponse {
    /**
     * 响应状态码
     * 用于表示请求处理的结果，如0表示成功，其他表示失败
     */
    @JsonProperty("Code")
    private int code;

    /**
     * 响应数据
     * 包含请求的主要结果数据，类型由泛型T决定
     */
    @JsonProperty("Data")
    private String data;

    /**
     * 响应消息
     * 对响应结果的文字描述，通常用于提供额外的信息或错误描述
     */
    @JsonProperty("Message")
    private String message;
}
