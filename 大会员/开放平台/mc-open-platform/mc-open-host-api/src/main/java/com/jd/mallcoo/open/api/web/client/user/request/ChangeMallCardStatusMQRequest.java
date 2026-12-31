package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

/**
 * 修改会员状态MQ请求
 */
@Data
public class ChangeMallCardStatusMQRequest {
    /** 第三方CRM会员关联ID */
    private String refID;
    /** 手机号 */
    private String mobile;
    /** 会员卡号 */
    private String cardNo;
    /** 商场ID */
    private Long mallID;
    /** 状态 */
    private Integer status;
    /** 备注 */
    private String remark;
}
