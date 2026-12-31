package com.jd.mallcoo.mp.common.client.mall.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 系统功能URL结果
 * 对应 C#: SysfunctionUrlResult
 */
@Data
@Accessors(chain = true)
public class SysfunctionUrlModel {
    
    /** 功能代码 */
    private String funcCode;
    
    /** URL */
    private String url;
    
    /** 描述 */
    private String description;

    /** JS函数 */
    private String jsFunc;
}