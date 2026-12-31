package com.jd.mallcoo.open.api.web.model.aigc;

import lombok.Data;

/**
 * 数据包装类
 */
@Data
public class DataWrapper<T> {

    /**
     * 业务代码
     */
    private Integer bizCode;

    /**
     * 消息
     */
    private String msg;

    /**
     * 数据
     */
    private T data;
}
