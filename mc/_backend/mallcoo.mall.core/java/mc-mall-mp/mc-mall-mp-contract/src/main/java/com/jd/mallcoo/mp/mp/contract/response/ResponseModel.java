package com.jd.mallcoo.mp.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 响应模型
 */
@Data
public class ResponseModel<T> {

    @JsonProperty("m")
    @Schema(description = "状态码")
    private Integer code;

    @JsonProperty("d")
    @Schema(description = "数据")
    private T data;

    @JsonProperty("e")
    @Schema(description = "消息")
    private String message;
    
    public void setCode(Integer code) {
        this.code = code;
    }
    
    public void setData(T data) {
        this.data = data;
    }
    
    public void setMessage(String message) {
        this.message = message;
    }

    public ResponseModel() {
        this.code = 1; // 默认为成功
    }

    public ResponseModel(T data) {
        this();
        this.data = data;
    }

    public ResponseModel(Integer code, String message) {
        this.code = code;
        this.message = message;
    }

    public ResponseModel(Integer code, T data, String message) {
        this.code = code;
        this.data = data;
        this.message = message;
    }

    public static <T> ResponseModel<T> success(T data) {
        ResponseModel<T> response = new ResponseModel<>();
        response.setCode(1);
        response.setData(data);
        return response;
    }

    public static <T> ResponseModel<T> error(String message) {
        ResponseModel<T> response = new ResponseModel<>();
        response.setCode(0);
        response.setMessage(message);
        return response;
    }
}
