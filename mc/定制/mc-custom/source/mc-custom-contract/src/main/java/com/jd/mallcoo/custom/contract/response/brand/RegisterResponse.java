package com.jd.mallcoo.custom.contract.response.brand;

public class RegisterResponse {

    // 等级名称
    private String levelName;

    // 手机号
    private String mobile;

    // 会员姓名
    private String name;

    // 会员注册时间
    private String registerTime;

    // 可用积分余额，精确到两位小数
    private float score;

    // 会员id
    private String vipId;

    // 会员过期时间，为空表示无过期时间
    private String expireTime;

    public String getLevelName() {
        return levelName;
    }

    public void setLevelName(String levelName) {
        this.levelName = levelName;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getRegisterTime() {
        return registerTime;
    }

    public void setRegisterTime(String registerTime) {
        this.registerTime = registerTime;
    }

    public float getScore() {
        return score;
    }

    public void setScore(float score) {
        this.score = score;
    }

    public String getVipId() {
        return vipId;
    }

    public void setVipId(String vipId) {
        this.vipId = vipId;
    }

    public String getExpireTime() {
        return expireTime;
    }

    public void setExpireTime(String expireTime) {
        this.expireTime = expireTime;
    }
}
