package com.jd.mallcoo.mp.common.client.auth.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 检查手机号是否存在请求
 * 对应 C#: UserMobileIsExists 参数
 */
@Data
@Accessors(chain = true)
public class UserMobileIsExistsRequest {
    
    /** 手机号 */
    private String mobile;
}