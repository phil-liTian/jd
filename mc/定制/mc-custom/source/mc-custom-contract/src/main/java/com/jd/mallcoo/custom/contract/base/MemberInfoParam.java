package com.jd.mallcoo.custom.contract.base;

import java.time.LocalDateTime;
import java.util.List;

public class MemberInfoParam {
    /**
     * UID
     */
    private Long UID;

    /**
     * 会员编号
     */
    private String CardNo;

    /**
     * 显示的卡号
     */
    private String DisplayCardNo;

    /**
     * 会员卡等级
     */
    private String VipGrade;

    /**
     * 会员卡等级名称
     */
    private String VipGradeName;

    /**
     * 姓名
     */
    private String UserName;

    /**
     * 证件号码
     */
    private String IDCard;

    /**
     * 手机号
     */
    private String Mobile;

    /**
     * 开卡时间
     */
    private LocalDateTime ApplyTime;

    /**
     * 性别
     * /// 不明的|0
     * /// 男性|1
     * /// 女性|2
     */
    private Integer Gender;

    /**
     * 生日
     */
    private LocalDateTime Birthday;

    /**
     * 邮箱
     */
    private String Email;

    /**
     * 居住地址
     */
    private String Address;

    /**
     * 可用积分
     */
    private Double Bonus;

    /**
     * 车牌号
     */
    private String CarNo;

    /**
     * CRM会员卡密码
     */
    private String Password;

    /**
     * 状态
     */
    private Boolean IsEnable;

    /**
     * 累计消费金额
     */
    private Double SaleAmount;

    /**
     * 升级余额
     */
    private Double UpGradeCondition;

    /**
     * 会员卡余额
     */
    private Double Balance;

    /**
     * 渠道
     */
    private String Channel;

    /**
     * 私有crm开卡来源
     * /// 安卓|1：Android=1 , 苹果|2：IOS=2 , 网站|3：Web=3 , 商家设备：ShopDevice=4 , 微信接口：Weixin=5 , Portal：Portal=6 , 支付宝App：AliPay=7 , 车场成万定制：Park_ChenWan=8 , 平安付：PinganFU=9 , 新美大：MeiTuan=10 , 微信小程序：MiniWeixin=11 , 微信会员卡：WeixinCard=12 , 美味：Meiwei=13，淘宝 Taobao = 15
     */
    private int DataSource;

    /**
     * 其他 json
     */
    private String Other;

    /**
     * 状态
     */
    private Integer Status;
    /**
     * 修改状态备注
     */
    private String Remark;
    /**
     * 修改等级备注
     */
    private String GraderecordRemark;
    /**
     * 升降级变更类型：1代表自动升降级，2代表手工调整
     */
    private Integer GradeChangeType;

    //region CRM3.0 新增字段
    /**
     *
     */
    private String AppType;
    /**
     * 设备类型
     */
    private String DeviceType;
    /**
     * 平台类型
     */
    private String SnsType;
    /**
     * 会员标签
     */
    private List<String> TagIdList;
    //endregion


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

    public Integer getGender() {
        return Gender;
    }

    public void setGender(Integer gender) {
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

    public int getDataSource() {
        return DataSource;
    }

    public void setDataSource(int dataSource) {
        DataSource = dataSource;
    }

    public String getOther() {
        return Other;
    }

    public void setOther(String other) {
        Other = other;
    }

    public Integer getStatus() {
        return Status;
    }

    public void setStatus(Integer status) {
        Status = status;
    }

    public String getRemark() {
        return Remark;
    }

    public void setRemark(String remark) {
        Remark = remark;
    }

    public String getGraderecordRemark() {
        return GraderecordRemark;
    }

    public void setGraderecordRemark(String graderecordRemark) {
        GraderecordRemark = graderecordRemark;
    }

    public Integer getGradeChangeType() {
        return GradeChangeType;
    }

    public void setGradeChangeType(Integer gradeChangeType) {
        GradeChangeType = gradeChangeType;
    }

    public String getAppType() {
        return AppType;
    }

    public void setAppType(String appType) {
        AppType = appType;
    }

    public String getDeviceType() {
        return DeviceType;
    }

    public void setDeviceType(String deviceType) {
        DeviceType = deviceType;
    }

    public String getSnsType() {
        return SnsType;
    }

    public void setSnsType(String snsType) {
        SnsType = snsType;
    }

    public List<String> getTagIdList() {
        return TagIdList;
    }

    public void setTagIdList(List<String> tagIdList) {
        TagIdList = tagIdList;
    }
}
