package com.jd.mallcoo.open.api.web.model.user.model;

import java.util.Date;

/**
 * 会员信息通用字段设置接口
 * 供各 GetMemberBy* 模型实现，便于服务层统一填充字段
 */
public interface MemberInfoFields {
    void setNickName(String v);
    void setAvatar(String v);
    void setMobile(String v);
    void setInternationalMobileCode(String v);
    void setWxOpenID(String v);
    void setMallCardNo(String v);
    void setMallCardName(String v);
    void setThirdPartyCardID(String v);
    void setThirdPartyCardNo(String v);
    void setScore(Double v);
    void setMallCardTypeID(Long v);
    void setUserName(String v);
    void setGender(Integer v);
    void setAge(Integer v);
    void setBirthday(String v);
    void setUserCreateTime(Date v);
    void setMallCardApplyTime(Date v);
    void setSourceMallID(Long v);
}
