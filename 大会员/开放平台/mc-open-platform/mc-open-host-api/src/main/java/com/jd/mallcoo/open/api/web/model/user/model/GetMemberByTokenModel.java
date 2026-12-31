package com.jd.mallcoo.open.api.web.model.user.model;

import lombok.Data;
import java.util.Date;

/**
 * 通过Token获取会员信息模型
 */
@Data
public class GetMemberByTokenModel implements MemberInfoFields {
    /**
     * 开放平台用户ID
     */
    private String openUserID;
    /**
     * 昵称
     */
    private String nickName;
    /**
     * 头像
     */
    private String avatar;
    /**
     * 手机号
     */
    private String mobile;
    /**
     * 国际区号
     */
    private String internationalMobileCode;
    /**
     * 用户Token
     */
    private String userToken;
    /**
     * 微信OpenID
     */
    private String wxOpenID;
    /**
     * 会员卡号
     */
    private String mallCardNo;
    /**
     * 会员卡名称
     */
    private String mallCardName;
    /**
     * 第三方会员ID
     */
    private String thirdPartyCardID;
    /**
     * 第三方会员卡号
     */
    private String thirdPartyCardNo;
    /**
     * 积分
     */
    private Double score;
    /**
     * Token过期时间(分钟)
     */
    private Long expires;
    /**
     * 会员卡类型ID
     */
    private Long mallCardTypeID;
    /**
     * 用户名
     */
    private String userName;
    /**
     * 性别
     */
    private Integer gender;
    /**
     * 年龄
     */
    private Integer age;
    /**
     * 生日
     */
    private String birthday;
    /**
     * 用户创建时间
     */
    private Date userCreateTime;
    /**
     * 会员卡申请时间
     */
    private Date mallCardApplyTime;
    /**
     * 来源商场ID
     */
    private Long sourceMallID;
}
