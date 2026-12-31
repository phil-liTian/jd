package com.jd.mallcoo.mp.common.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import java.io.Serializable;

@Data
public class ClientResponse<T> implements Serializable {
    private static final long serialVersionUID = 1L;

    @JsonProperty("Code")
    private Integer code;
    @JsonProperty("Message")
    private String message;
    @JsonProperty("Data")
    private T data;

    public ClientResponse() {}

    public ClientResponse(Integer code, String message) {
        this.code = code;
        this.message = message;
    }

    public ClientResponse(Integer code, String message, T data) {
        this.code = code;
        this.message = message;
        this.data = data;
    }

    public static <T> ClientResponse<T> success() {
        return new ClientResponse<>(1, "success");
    }

    public static <T> ClientResponse<T> success(T data) {
        return new ClientResponse<>(1, "success", data);
    }

    public static <T> ClientResponse<T> success(String message, T data) {
        return new ClientResponse<>(1, message, data);
    }

    public static <T> ClientResponse<T> fail(String message) {
        return new ClientResponse<>(0, message);
    }

    public static <T> ClientResponse<T> fail(Integer code, String message) {
        return new ClientResponse<>(code, message);
    }

    public String getMsg() {
        return message;
    }

    public boolean isSuccess() {
        return code == 1;
    }
}
