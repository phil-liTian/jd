package com.jd.mallcoo.mp.common.client.mall.dto.request;

import com.jd.mallcoo.mp.common.client.mall.dto.response.SysfunctionResModel;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取系统功能URL请求
 * 对应 C#: GetSysfunctionUrlRequest
 */
@Data
@Accessors(chain = true)
public class GetSysfunctionUrlRequest {

    /** 功能代码 */
    private String funcCode;

    /** 商场ID */
    private Long mallID;

    /** 系统资源对象（用于 GetSysfunctionUrlByObj） */
    private SysfunctionResModel sysResObj;

    private Long sysfunctionResID;
}