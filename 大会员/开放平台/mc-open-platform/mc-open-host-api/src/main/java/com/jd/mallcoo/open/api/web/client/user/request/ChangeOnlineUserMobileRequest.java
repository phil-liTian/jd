package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

/**
 * 修改线上会员手机号请求
 */
@Data
public class ChangeOnlineUserMobileRequest {
    /** 新手机号 */
    private String mobile;
    /** 商场ID */
    private Long mallID;
    /** 旧手机号 */
    private String oldMobile;
    /** 第三方CRM关联ID */
    private String refID;
    /** 备注 */
    private String remark;
    /** 修改人ID */
    private Long updatorID;
    /** 修改人 */
    private String updator;
}
