package com.jd.mallcoo.custom.contract.dto.shenmu;

/**
 * @author liuxiaoqing45
 * @date 2023-08-11
 */
public class ShenMuUserByUserTokenDto {
    /**
     * 手机号
     */
    private String mobile_num;

    private String idcard_num;

    private String birthday;

    private String is_certification;

    private String catalogid;

    private String iswechat;

    private String sex;

    private String nickname;

    private String userid;

    private String username;

    public String getMobile_num() {
        return mobile_num;
    }

    public void setMobile_num(String mobile_num) {
        this.mobile_num = mobile_num;
    }

    public String getIdcard_num() {
        return idcard_num;
    }

    public void setIdcard_num(String idcard_num) {
        this.idcard_num = idcard_num;
    }

    public String getBirthday() {
        return birthday;
    }

    public void setBirthday(String birthday) {
        this.birthday = birthday;
    }

    public String getIs_certification() {
        return is_certification;
    }

    public void setIs_certification(String is_certification) {
        this.is_certification = is_certification;
    }

    public String getCatalogid() {
        return catalogid;
    }

    public void setCatalogid(String catalogid) {
        this.catalogid = catalogid;
    }

    public String getIswechat() {
        return iswechat;
    }

    public void setIswechat(String iswechat) {
        this.iswechat = iswechat;
    }

    public String getSex() {
        return sex;
    }

    public void setSex(String sex) {
        this.sex = sex;
    }

    public String getNickname() {
        return nickname;
    }

    public void setNickname(String nickname) {
        this.nickname = nickname;
    }

    public String getUserid() {
        return userid;
    }

    public void setUserid(String userid) {
        this.userid = userid;
    }

    public String getUsername() {
        return username;
    }

    public void setUsername(String username) {
        this.username = username;
    }
}
