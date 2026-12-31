package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

/**
 * 会员信息变更通知请求
 */
@Data
public class MemberNoticeRequest {
    /** 商场ID */
    private Long mallID;
    /** 第三方CRM会员关联ID */
    private String refID;
    /** 手机号 */
    private String mobile;
}
