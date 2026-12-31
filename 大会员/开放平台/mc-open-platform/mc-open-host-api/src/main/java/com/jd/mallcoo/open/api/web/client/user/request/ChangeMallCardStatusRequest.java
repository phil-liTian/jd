package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

/**
 * 变更会员卡状态请求
 */
@Data
public class ChangeMallCardStatusRequest {
    /** 商场ID */
    private Long mallID;
    /** 第三方CRM会员关联ID */
    private String refID;
    /** 状态 */
    private Integer status;
}
