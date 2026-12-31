package com.jd.mallcoo.mp.common.client.auth.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 检查用户名是否存在请求
 * 对应 C#: UserNameIsExists 参数
 */
@Data
@Accessors(chain = true)
public class UserNameIsExistsRequest {
    
    /** 用户名 */
    private String userName;
}