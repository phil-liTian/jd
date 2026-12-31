package com.jd.mallcoo.open.api.web.model.aigc;

import lombok.Data;

/**
 * Java响应包装类
 */
@Data
public class JavaResponse<T> {

    /**
     * 状态码
     */
    private Integer m;

    /**
     * 错误信息
     */
    private Object e;

    /**
     * 数据包装
     */
    private DataWrapper<T> d;
}
