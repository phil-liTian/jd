package com.jd.mallcoo.cardvoucher.client.auth.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 根据ID获取CMS用户请求
 */
@Data
@Accessors(chain = true)
public class GetCmsUserByIDRequest {
    private Long userId;
}