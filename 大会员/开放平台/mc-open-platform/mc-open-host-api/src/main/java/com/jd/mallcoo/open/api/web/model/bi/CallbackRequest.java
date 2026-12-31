package com.jd.mallcoo.open.api.web.model.bi;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * BI2.0回调请求入口
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class CallbackRequest {
    /**
     * 回调业务类型
     */
    @JsonProperty("Mode")
    private String mode;

    /**
     * 回调内容，基于Mode区分
     */
    @JsonProperty("Parameter")
    private Object parameter;

    /**
     * 回调URL
     */
    @JsonProperty("Url")
    private String url;

    /**
     * 请求方法
     */
    @JsonProperty("Method")
    private String method;

    /**
     * 回调数据
     */
    @JsonProperty("Data")
    private Object data;
}
