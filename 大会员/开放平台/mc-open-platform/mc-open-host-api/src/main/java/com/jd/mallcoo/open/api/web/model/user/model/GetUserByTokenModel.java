package com.jd.mallcoo.open.api.web.model.user.model;

import lombok.Data;
import java.util.Date;

/**
 * [获取用户信息接口]返回结果
 *
 * @author converted from C#
 */
@Data
public class GetUserByTokenModel implements MemberInfoFields {
    /**
     * 用户在当前应用下的唯一标识(相当于用户ID)
     */
    private String openUserID;

    /**
     * 用户昵称
     */
    private String nickName;

    /**
     * 头像地址
     */
    private String avatar;

    /**
     * 国际电话区号
     */
    private String internationalMobileCode;

    /**
     * 手机号码
     */
    private String mobile;

    /**
     * 用户Token
     */
    private String userToken;

    /**
     * 微信OpenID
     */
    private String wxOpenID;

    /**
     * 过期时间（单位：分钟）
     */
    private Long expires;

    /**
     * 姓名
     */
    private String userName;

    /**
     * 性别 1|男，2|女，0|不明的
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
     * 用户注册时间
     */
    private Date userCreateTime;

    // MemberInfoFields implementation - not all fields used by this model
    private String mallCardNo;
    private String mallCardName;
    private String thirdPartyCardID;
    private String thirdPartyCardNo;
    private Double score;
    private Long mallCardTypeID;
    private Date mallCardApplyTime;
    private Long sourceMallID;

    @Override
    public void setNickName(String v) { this.nickName = v; }
    @Override
    public void setAvatar(String v) { this.avatar = v; }
    @Override
    public void setMobile(String v) { this.mobile = v; }
    @Override
    public void setInternationalMobileCode(String v) { this.internationalMobileCode = v; }
    @Override
    public void setWxOpenID(String v) { this.wxOpenID = v; }
    @Override
    public void setMallCardNo(String v) { this.mallCardNo = v; }
    @Override
    public void setMallCardName(String v) { this.mallCardName = v; }
    @Override
    public void setThirdPartyCardID(String v) { this.thirdPartyCardID = v; }
    @Override
    public void setThirdPartyCardNo(String v) { this.thirdPartyCardNo = v; }
    @Override
    public void setScore(Double v) { this.score = v; }
    @Override
    public void setMallCardTypeID(Long v) { this.mallCardTypeID = v; }
    @Override
    public void setUserName(String v) { this.userName = v; }
    @Override
    public void setGender(Integer v) { this.gender = v; }
    @Override
    public void setAge(Integer v) { this.age = v; }
    @Override
    public void setBirthday(String v) { this.birthday = v; }
    @Override
    public void setUserCreateTime(Date v) { this.userCreateTime = v; }
    @Override
    public void setMallCardApplyTime(Date v) { this.mallCardApplyTime = v; }
    @Override
    public void setSourceMallID(Long v) { this.sourceMallID = v; }
}
