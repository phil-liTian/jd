package com.jd.mallcoo.invitelease.api.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

 /**
  * 响应基类
  */
@Schema(description = "响应基类")
public class ResponseModel<T> {
    
    /**
     * 业务执行状态，默认为成功(1)
     */
    @JsonProperty("m")
    @Schema(description = "业务执行状态，默认为成功(1)")
    private Integer code = 1;

    /**
     * 消息
     */
    @JsonProperty("e")
    @Schema(description = "消息")
    private String message;

    /**
     * 响应数据
     */
    @JsonProperty("d")
    @Schema(description = "响应数据")
    private T data;

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public T getData() {
        return data;
    }

    public void setData(T data) {
        this.data = data;
    }

    public ResponseModel() {
        // 默认为成功
        this.code = 1;
    }

    public ResponseModel(T data) {
        this();
        this.data = data;
    }

    public static <T> ResponseModel<T> success(T data) {
        ResponseModel<T> response = new ResponseModel<>();
        response.setData(data);
        return response;
    }

    public static <T> ResponseModel<T> success() {
        return new ResponseModel<>();
    }

    public static <T> ResponseModel<T> error(String message) {
        ResponseModel<T> response = new ResponseModel<>();
        response.setCode(0);
        response.setMessage(message);
        return response;
    }
}

/**
 * 分页响应模型
 */
@Schema(description = "分页响应模型")
class PageResponseModel<T> extends ResponseModel<T> {

    /**
     * 总数
     */
    @JsonProperty("c")
    @Schema(description = "总数")
    private Integer count;

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }
}

/**
 * 接收响应模型
 */
@Schema(description = "接收响应模型")
class ReceiveResponse<T> {

    /**
     * 返回数据
     */
    @JsonProperty("d")
    @Schema(description = "返回数据")
    private T d;

    /**
     * 返回代码
     */
    @JsonProperty("m")
    @Schema(description = "返回代码")
    private Integer m;

    /**
     * 异常信息
     */
    @JsonProperty("e")
    @Schema(description = "异常信息")
    private String e;

    public T getD() {
        return d;
    }

    public void setD(T d) {
        this.d = d;
    }

    public Integer getM() {
        return m;
    }

    public void setM(Integer m) {
        this.m = m;
    }

    public String getE() {
        return e;
    }

    public void setE(String e) {
        this.e = e;
    }
}
