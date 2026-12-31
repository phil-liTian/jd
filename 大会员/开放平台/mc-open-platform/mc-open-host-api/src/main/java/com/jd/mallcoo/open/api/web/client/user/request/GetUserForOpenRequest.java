package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

@Data
public class GetUserForOpenRequest {
    /** 商场ID */
    private Long mallID;
    /** 手机号(标准版通过手机号方式查询暂不支持) */
    private String mobile;
    /** 用户ID */
    private Long uid;
    /** 是否获取实时积分 */
    private Boolean isRealBonus;
    /** 绑定到的SNS平台 */
    private Integer mallCardSNStype;
}