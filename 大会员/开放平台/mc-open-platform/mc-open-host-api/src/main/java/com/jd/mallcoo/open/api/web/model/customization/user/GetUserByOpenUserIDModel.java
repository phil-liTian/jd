package com.jd.mallcoo.open.api.web.model.customization.user;

import lombok.Data;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

/**
 * 平安付用户信息模型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetUserByOpenUserIDModel {

    /**
     * Token
     */
    private String token;

    /**
     * 会员ID
     */
    private String mid;
}
