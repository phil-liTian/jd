package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

/**
 * 修改用户状态MQ请求
 */
@Data
public class ChangeUserStatusMQRequest {
    /** 第三方CRM会员关联ID */
    private String refID;
    /** 手机号 */
    private String mobile;
    /** 商场ID */
    private Long mallID;
    /** 状态 */
    private Integer status;
    /** 修改人 */
    private String updator;
    /** 修改人ID */
    private Long updatorID;
}
