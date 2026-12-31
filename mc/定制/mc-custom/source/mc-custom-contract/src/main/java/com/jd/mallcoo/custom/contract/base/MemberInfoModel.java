package com.jd.mallcoo.custom.contract.base;

import java.time.LocalDateTime;

public class MemberInfoModel extends BaseModel {
    /**
     * UID
     **/
    private Long UID;

    /**
     * 会员编号
     **/
    private String CardNo;

    /**
     * 显示的卡号
     **/
    private String DisplayCardNo;

    /**
     * 会员卡等级
     **/
    private String VipGrade;

    /**
     * 会员卡等级名称 （废弃 屈博不使用这个字段 2017-09-26 zh）
     **/
    private String VipGradeName;

    /**
     * 姓名
     **/
    private String UserName;

    /**
     * 证件号码
     **/
    private String IDCard;

    /**
     * 手机号
     **/
    private String Mobile;

    /**
     * 开卡时间
     **/
    private LocalDateTime ApplyTime;

    /**
     * 性别
     * /// 未知|0
     * /// 男性|1
     * /// 女性|2
     **/
    private int Gender;

    /**
     * 生日
     **/
    private LocalDateTime Birthday;

    /**
     * 邮箱
     **/
    private String Email;

    /**
     * 居住地址
     **/
    private String Address;

    /**
     * 可用积分
     **/
    private Double Bonus;
    /**
     * 车牌号
     **/
    private String CarNo;

    /**
     * CRM会员卡密码
     **/
    private String Password;

    /**
     * 状态
     **/
    private Boolean IsEnable;

    /**
     * 累计消费金额
     **/
    private Double SaleAmount;

    /**
     * 升级余额
     **/
    private Double UpGradeCondition;

    /**
     * 会员卡余额
     **/
    private Double Balance;

    /**
     * 渠道
     **/
    private String Channel;

    /**
     * 其他 json
     **/
    private String Other;

    public Long getUID() {
        return UID;
    }

    public void setUID(Long UID) {
        this.UID = UID;
    }

    public String getCardNo() {
        return CardNo;
    }

    public void setCardNo(String cardNo) {
        CardNo = cardNo;
    }

    public String getDisplayCardNo() {
        return DisplayCardNo;
    }

    public void setDisplayCardNo(String displayCardNo) {
        DisplayCardNo = displayCardNo;
    }

    public String getVipGrade() {
        return VipGrade;
    }

    public void setVipGrade(String vipGrade) {
        VipGrade = vipGrade;
    }

    public String getVipGradeName() {
        return VipGradeName;
    }

    public void setVipGradeName(String vipGradeName) {
        VipGradeName = vipGradeName;
    }

    public String getUserName() {
        return UserName;
    }

    public void setUserName(String userName) {
        UserName = userName;
    }

    public String getIDCard() {
        return IDCard;
    }

    public void setIDCard(String IDCard) {
        this.IDCard = IDCard;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String mobile) {
        Mobile = mobile;
    }

    public LocalDateTime getApplyTime() {
        return ApplyTime;
    }

    public void setApplyTime(LocalDateTime applyTime) {
        ApplyTime = applyTime;
    }

    public int getGender() {
        return Gender;
    }

    public void setGender(int gender) {
        Gender = gender;
    }

    public LocalDateTime getBirthday() {
        return Birthday;
    }

    public void setBirthday(LocalDateTime birthday) {
        Birthday = birthday;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String email) {
        Email = email;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String address) {
        Address = address;
    }

    public Double getBonus() {
        return Bonus;
    }

    public void setBonus(Double bonus) {
        Bonus = bonus;
    }

    public String getCarNo() {
        return CarNo;
    }

    public void setCarNo(String carNo) {
        CarNo = carNo;
    }

    public String getPassword() {
        return Password;
    }

    public void setPassword(String password) {
        Password = password;
    }

    public Boolean getEnable() {
        return IsEnable;
    }

    public void setEnable(Boolean enable) {
        IsEnable = enable;
    }

    public Double getSaleAmount() {
        return SaleAmount;
    }

    public void setSaleAmount(Double saleAmount) {
        SaleAmount = saleAmount;
    }

    public Double getUpGradeCondition() {
        return UpGradeCondition;
    }

    public void setUpGradeCondition(Double upGradeCondition) {
        UpGradeCondition = upGradeCondition;
    }

    public Double getBalance() {
        return Balance;
    }

    public void setBalance(Double balance) {
        Balance = balance;
    }

    public String getChannel() {
        return Channel;
    }

    public void setChannel(String channel) {
        Channel = channel;
    }

    public String getOther() {
        return Other;
    }

    public void setOther(String other) {
        Other = other;
    }
}
