package com.jd.mallcoo.mp.common.client.auth.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 根据ID获取CMS用户请求
 * 对应 C#: GetCmsUserByID 参数
 */
@Data
@Accessors(chain = true)
public class GetCmsUserByIDRequest {
    
    /** 用户ID */
    private Long userId;
}