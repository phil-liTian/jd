package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

import java.util.Date;

/**
 * 开卡MQ请求
 */
@Data
public class AddMallCardMQRequest {
    /** 手机号 */
    private String mobile;
    /** 商场ID */
    private Long mallID;
    /** 会员卡号 */
    private String cardNo;
    /** 会员卡类型ID */
    private String code;
    /** 会员卡类型名称 */
    private String cardTitle;
    /** 创建时间 */
    private Date createTime;
}
