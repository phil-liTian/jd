package com.jd.mallcoo.mp.common.client.catering.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 响应模型基类
 * 对应 C#: ResponseModel<TData>
 */
@Data
@Accessors(chain = true)
public class ResponseModel<T> {
    
    /** 响应码 */
    private Integer code;
    
    /** 响应消息 */
    private String message;
    
    /** 响应数据 */
    private T data;
}