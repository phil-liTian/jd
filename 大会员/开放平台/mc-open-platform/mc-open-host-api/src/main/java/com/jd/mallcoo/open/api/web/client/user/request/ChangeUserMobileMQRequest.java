package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

/**
 * 修改用户手机号MQ请求
 */
@Data
public class ChangeUserMobileMQRequest {
    /** 第三方CRM会员关联ID */
    private String refID;
    /** 新手机号 */
    private String mobile;
    /** 旧手机号 */
    private String oldMobile;
    /** 商场ID */
    private Long mallID;
    /** 备注 */
    private String remark;
    /** 修改人 */
    private String updator;
    /** 修改人ID */
    private Long updatorID;
}
