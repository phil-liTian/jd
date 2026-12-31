package com.jd.mallcoo.cardvoucher.client.user.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取用户信息响应
 */
@Data
@Accessors(chain = true)
public class GetUserResponse {
    private Long userId;
    private String mobile;
    private String nickName;
    private String userName;
    private Integer bonus;
    private Long cardNo;
}