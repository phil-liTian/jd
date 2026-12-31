package com.jd.mallcoo.open.api.web.model.user.v2.model;

import lombok.Data;

/**
 * 开通用户返回结果
 *
 * @author converted from C#
 */
@Data
public class OpenUserModel {
    /**
     * 用户在当前应用下的唯一标识(相当于用户ID)
     */
    private String openUserID;

    /**
     * Ticket(5分钟过期)
     */
    private String ticket;
}
