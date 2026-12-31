package com.jd.mallcoo.cardvoucher.client.auth.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 插入CMS用户请求
 */
@Data
@Accessors(chain = true)
public class CmsUserInsertRequest {
    private String userName;
    private String nickName;
    private String mobile;
    private String email;
    private String password;
}