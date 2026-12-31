package com.jd.mallcoo.cardvoucher.client.auth.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 根据用户名获取CMS用户请求
 */
@Data
@Accessors(chain = true)
public class GetCMSUserByNameRequest {
    private String userName;
}