package com.jd.mallcoo.mp.common.client.auth.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 根据手机号获取所有CMS用户请求
 * 对应 C#: GetAllCMSUserByMobile 参数
 */
@Data
@Accessors(chain = true)
public class GetAllCMSUserByMobileRequest {
    
    /** 手机号 */
    private String mobile;
}