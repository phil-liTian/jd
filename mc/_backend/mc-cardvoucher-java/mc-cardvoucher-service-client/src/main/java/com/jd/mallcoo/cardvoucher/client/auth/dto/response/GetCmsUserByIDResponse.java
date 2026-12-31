package com.jd.mallcoo.cardvoucher.client.auth.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 根据ID获取CMS用户响应
 */
@Data
@Accessors(chain = true)
public class GetCmsUserByIDResponse {
    private Long userId;
    private String userName;
    private String nickName;
    private String mobile;
    private String email;
    private String status;
}