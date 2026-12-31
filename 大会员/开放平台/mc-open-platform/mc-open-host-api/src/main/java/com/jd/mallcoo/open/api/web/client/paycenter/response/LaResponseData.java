package com.jd.mallcoo.open.api.web.client.paycenter.response;

import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 拉卡拉泛型响应
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class LaResponseData<T> extends LaResponse {
    private T data;

    public LaResponseData() {
        super();
    }

    public LaResponseData(int code, String message) {
        super(code, message);
    }

    public LaResponseData(T data) {
        super();
        this.data = data;
    }
}