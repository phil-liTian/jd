package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

/**
 * 修改用户风险类型MQ请求
 */
@Data
public class UserRiskMQRequest {
    /** 第三方CRM会员关联ID */
    private String refID;
    /** 手机号 */
    private String mobile;
    /** 商场ID */
    private Long mallID;
    /** 风险类型 1黑名单 2白名单 */
    private Integer riskType;
}
