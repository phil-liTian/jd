package com.jd.mallcoo.mp.common.client.hui.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.io.Serializable;

/**
 * hui-service 响应包装
 * 对应 .NET: Mc.Mall.MP.WebSite.Areas.API.Model.APIResponse<T>
 * 字段缩写：m=Code, e=Message, d=Data
 * Code 取值见 ClientCode：1=Success, 0=Fail, -1=Error, -2=Overtime
 */
@Data
public class HuiResponse<T> implements Serializable {
    private static final long serialVersionUID = 1L;

    @JsonProperty("m")
    private Integer code;

    @JsonProperty("e")
    private String message;

    @JsonProperty("d")
    private T data;

    public HuiResponse() {}

    public HuiResponse(Integer code, String message) {
        this.code = code;
        this.message = message;
    }

    public HuiResponse(Integer code, String message, T data) {
        this.code = code;
        this.message = message;
        this.data = data;
    }

    public boolean isSuccess() {
        return code != null && code == 1;
    }
}
