package com.jd.mallcoo.mp.common.client.auth.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 根据名称获取所有CMS用户请求
 * 对应 C#: GetAllCMSUserByName 参数
 */
@Data
@Accessors(chain = true)
public class GetAllCMSUserByNameRequest {
    
    /** 用户名 */
    private String userName;
}