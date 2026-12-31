package com.jd.mallcoo.open.api.web.model.user.model;

import lombok.Data;

/**
 * Token校验结果模型
 */
@Data
public class CheckTokenModel {
    /**
     * 开发者ID
     */
    private Long devID;
    /**
     * 过期时间(分钟)
     */
    private Long endTime;
    /**
     * 集团ID（项目ID）
     */
    private Long projectID;
    /**
     * 用户类型
     */
    private Integer type;
    /**
     * 用户ID
     */
    private Long userID;
    /**
     * 用户Token
     */
    private String userToken;
}
