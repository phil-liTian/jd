package com.jd.mallcoo.open.api.web.client;

import lombok.Data;

/**
 * 通用API响应
 */
@Data
public class ApiResponse<T> {
    private int code;
    private String message;
    private T data;

    public boolean isSuccess() {
        return code == 1;
    }
}
