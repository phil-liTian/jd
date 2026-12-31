package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

/**
 * 用户资料提交模型
 */
@Data
public class UserPostCModel {
    /** 商场ID */
    private Long mallID;
    /** 用户ID */
    private Long id;
    /** 数据来源 */
    private Integer dataSource;
    /** 新密码 */
    private String newPwd;
    /** 昵称 */
    private String nickName;
    /** 头像 */
    private String avatar;
    /** 手机号 */
    private String mobile;
}
