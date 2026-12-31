package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

@Data
public class GetUserBatchModel {
    private Long mallID;
    private Integer paraType; // 1:用户ID 2:手机号 3:会员卡号 4:CRM会员ID 6:微信OpenID
    private String paraValue;
    private String refID;
}