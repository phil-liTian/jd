package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

import java.util.Map;

/**
 * 更新会员卡请求
 */
@Data
public class UpdateMallCardRequest {
    /** 商场ID */
    private Long mallID;
    /** 第三方CRM会员关联ID */
    private String refID_get;
    /** 手机号 */
    private String mobile;
    /** 会员卡号 */
    private String cardNO_get;
    /** 更新字典 */
    private Map<String, String> updateDic;
    /** 修改人 */
    private String updator;
    /** 修改人ID */
    private Integer updterID;
    /** 描述 */
    private String desc;
}
