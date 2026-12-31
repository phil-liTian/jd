package com.jd.mallcoo.open.api.web.model.user.model;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.Date;

/**
 * 开放平台用户模型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class OpenUserModel {

    /**
     * 用户在当前应用下的唯一标识(相当于用户ID)
     */
    private String openUserID;

    /**
     * 用户ID
     */
    private Long userID;

    /**
     * 项目ID
     */
    private Long projectID;

    /**
     * 开发者ID
     */
    private Long developerInfoID;

    /**
     * 用户类型
     */
    private Integer type;

    /**
     * 创建时间
     */
    private Date createTime;

    /**
     * Ticket(5分钟过期) - V2 开卡返回
     */
    private String ticket;
}
