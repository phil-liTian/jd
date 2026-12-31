package com.jd.mallcoo.cardvoucher.client.user.dto.response;


import java.time.LocalDateTime;
import java.util.List;

public class UserCModel {

    /**
     * 用户ID
     */
    private long ID;

    /**
     * 真实姓名
     */
    @Deprecated
    private String Name;

    /**
     * 昵称
     */
    private String NickName;

    /**
     * 头像
     */
    private String Avatar;

    /**
     * 手机（登录账号）
     */
    private String _Mobile;

    /**
     * 猫酷账号
     */
    private long MallcooNo;

    /**
     * 注册时间
     */
    private LocalDateTime CreateTime;

    /**
     * 更新时间
     */
    private LocalDateTime UpdateTime;

    /**
     * 状态（枚举类型：Status）
     */
    private int Status;

    /**
     * 创建时间的微秒(用于统计)
     */
    private long MillisecondsTime;

    /**
     * 商场id
     */
    private long MallID;

    /**
     * 项目类型
     */
    private long ProjectType;

    /**
     * 原始密码
     */
    private String OldPwd;

    /**
     * 新密码
     */
    private String NewPwd;

    /**
     * 是否设置过密码
     */
    private boolean IsHasPwd;

    /**
     * 用户OpenID
     */
    private String OpenID;

    /**
     * AppID
     */
    private String AppID;

    /**
     * 姓名
     */
    private String UserName;

    /**
     * 性别（枚举类型：GenderType）
     */
    @Deprecated
    private int Gender;

    /**
     * 性别（枚举类型：GenderType）
     */
    private Integer Gender_New;

    /**
     * 年龄
     */
    @Deprecated
    private int Age;

    /**
     * 年龄
     */
    private Integer Age_New;

    /**
     * 生日
     */
    private LocalDateTime Birthday;

    /**
     * 身份证件号码
     */
    private String IDNum;

    /**
     * 邮箱
     */
    private String Email;

    /**
     * 学历（枚举类型：Education）
     */
    private Integer Education;

    /**
     * 婚姻状况（枚举类型：Marital）
     */
    private Integer Marital;

    /**
     * 是否有子女（枚举类型：HasChildren）
     */
    private Integer HasChildren;

    /**
     * 子女个数
     */
    @Deprecated
    private int ChildrenCount;

    /**
     * 子女个数
     */
    private Integer ChildrenCount_New;

    /**
     * 省ID
     */
    @Deprecated
    private long ProvinceID;

    /**
     * 省
     */
    @Deprecated
    private String Province;

    /**
     * 市ID
     */
    @Deprecated
    private long CityID;

    /**
     * 市
     */
    @Deprecated
    private String City;

    /**
     * 区ID
     */
    @Deprecated
    private long DistrictsID;

    /**
     * 区
     */
    @Deprecated
    private String Districts;

    /**
     * 省市区域
     * {"ProvinceID":1,"CityID":2,"DistrictsID":3,"Province":"省","City":"市","Districts":"区"}
     */
    private Object ProvincialAreas;

    /**
     * 详细地址
     */
    private String Address;

    /**
     * 职业
     */
    private String Business;

    /**
     * 收入（枚举类型：Income）
     */
    private Integer Income;

    /**
     * 交通工具（枚举类型：Conveyance）
     */
    private Integer Conveyance;

    /**
     * 微信号
     */
    private String Wechat;

    /**
     * 推荐人
     */
    private String Reference;

    /**
     * 邀请码
     */
    private String InviteCode;

    /**
     * 业务爱好
     */
    private List<Integer> HobbyList;

    /**
     * 第三方卡号
     */
    private String ThirdCardNo;

    /**
     * 是否接受邮递
     */
    @Deprecated
    private boolean IsPostal;

    /**
     * 是否接受邮递
     */
    private Boolean IsPostal_New;

    /**
     * 关注信息
     */
    private List<Integer> FocusInfoList;

    /**
     * 接收信息方式
     */
    private List<Integer> AcceptInfoTypeList;

    /**
     * 购物喜好
     */
    private List<Integer> ShoppingInterestList;

    /**
     * 活动喜好
     */
    private List<Integer> ActiveInterestList;

    /**
     * 车牌号
     */
    private String CarNO;

    /**
     * 证件类型(枚举类型：CredentialsType)
     */
    private int CredentialsType;

    /**
     * 证件号
     */
    private String Credentials;

    /**
     * 子女生日1
     */
    private LocalDateTime ChildrenBirthday1;

    /**
     * 子女生日2
     */
    private LocalDateTime ChildrenBirthday2;

    /**
     * 子女生日3
     */
    private LocalDateTime ChildrenBirthday3;

    /**
     * 备用字段1
     */
    private String Remark1;

    /**
     * 备用字段2
     */
    private String Remark2;

    /**
     * 备用字段3
     */
    private String Remark3;

    /**
     * 备用字段4
     */
    private String Remark4;

    /**
     * 备用字段5
     */
    private String Remark5;

    /**
     * 备用字段6
     */
    private String Remark6;

    /**
     * 备用字段7
     */
    private String Remark7;

    /**
     * 备用字段8
     */
    private String Remark8;

    /**
     * 备用字段9
     */
    private String Remark9;

    /**
     * 备用字段10
     */
    private String Remark10;

    /**
     * 备用字段11
     */
    private String Remark11;

    /**
     * 备用字段12
     */
    private String Remark12;

    /**
     * 备用字段13
     */
    private String Remark13;

    /**
     * 备用字段14
     */
    private String Remark14;

    /**
     * 备用字段15
     */
    private String Remark15;

    /**
     * 备用字段16
     */
    private String Remark16;

    /**
     * 备用字段17
     */
    private String Remark17;

    /**
     * 备用字段18
     */
    private String Remark18;

    /**
     * 备用字段19
     */
    private String Remark19;

    /**
     * 备用字段20
     */
    private String Remark20;

    /**
     * 邀请人UID
     */
    private long InvitedUID;

    // Getters and Setters

    public long getID() {
        return ID;
    }

    public String get_Mobile() {
        return _Mobile;
    }

    public void set_Mobile(String _Mobile) {
        this._Mobile = _Mobile;
    }

    public long getMillisecondsTime() {
        return MillisecondsTime;
    }

    public void setMillisecondsTime(long millisecondsTime) {
        MillisecondsTime = millisecondsTime;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public long getProjectType() {
        return ProjectType;
    }

    public void setProjectType(long projectType) {
        ProjectType = projectType;
    }

    public String getOldPwd() {
        return OldPwd;
    }

    public void setOldPwd(String oldPwd) {
        OldPwd = oldPwd;
    }

    public String getNewPwd() {
        return NewPwd;
    }

    public void setNewPwd(String newPwd) {
        NewPwd = newPwd;
    }

    public boolean isHasPwd() {
        return IsHasPwd;
    }

    public void setHasPwd(boolean hasPwd) {
        IsHasPwd = hasPwd;
    }

    public String getOpenID() {
        return OpenID;
    }

    public void setOpenID(String openID) {
        OpenID = openID;
    }

    public String getAppID() {
        return AppID;
    }

    public void setAppID(String appID) {
        AppID = appID;
    }

    public String getUserName() {
        return UserName;
    }

    public void setUserName(String userName) {
        UserName = userName;
    }

    public int getAge() {
        return Age;
    }

    public void setAge(int age) {
        Age = age;
    }

    public Integer getAge_New() {
        return Age_New;
    }

    public void setAge_New(Integer age_New) {
        Age_New = age_New;
    }

    public LocalDateTime getBirthday() {
        return Birthday;
    }

    public void setBirthday(LocalDateTime birthday) {
        Birthday = birthday;
    }

    public String getIDNum() {
        return IDNum;
    }

    public void setIDNum(String IDNum) {
        this.IDNum = IDNum;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String email) {
        Email = email;
    }

    public Integer getEducation() {
        return Education;
    }

    public void setEducation(Integer education) {
        Education = education;
    }

    public Integer getMarital() {
        return Marital;
    }

    public void setMarital(Integer marital) {
        Marital = marital;
    }

    public Integer getHasChildren() {
        return HasChildren;
    }

    public void setHasChildren(Integer hasChildren) {
        HasChildren = hasChildren;
    }

    public int getChildrenCount() {
        return ChildrenCount;
    }

    public void setChildrenCount(int childrenCount) {
        ChildrenCount = childrenCount;
    }

    public Integer getChildrenCount_New() {
        return ChildrenCount_New;
    }

    public void setChildrenCount_New(Integer childrenCount_New) {
        ChildrenCount_New = childrenCount_New;
    }

    public long getProvinceID() {
        return ProvinceID;
    }

    public void setProvinceID(long provinceID) {
        ProvinceID = provinceID;
    }

    public String getProvince() {
        return Province;
    }

    public void setProvince(String province) {
        Province = province;
    }

    public long getCityID() {
        return CityID;
    }

    public void setCityID(long cityID) {
        CityID = cityID;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String city) {
        City = city;
    }

    public long getDistrictsID() {
        return DistrictsID;
    }

    public void setDistrictsID(long districtsID) {
        DistrictsID = districtsID;
    }

    public String getDistricts() {
        return Districts;
    }

    public void setDistricts(String districts) {
        Districts = districts;
    }

    public Object getProvincialAreas() {
        return ProvincialAreas;
    }

    public void setProvincialAreas(Object provincialAreas) {
        ProvincialAreas = provincialAreas;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String address) {
        Address = address;
    }

    public String getBusiness() {
        return Business;
    }

    public void setBusiness(String business) {
        Business = business;
    }

    public Integer getIncome() {
        return Income;
    }

    public void setIncome(Integer income) {
        Income = income;
    }

    public Integer getConveyance() {
        return Conveyance;
    }

    public void setConveyance(Integer conveyance) {
        Conveyance = conveyance;
    }

    public String getWechat() {
        return Wechat;
    }

    public void setWechat(String wechat) {
        Wechat = wechat;
    }

    public String getReference() {
        return Reference;
    }

    public void setReference(String reference) {
        Reference = reference;
    }

    public String getInviteCode() {
        return InviteCode;
    }

    public void setInviteCode(String inviteCode) {
        InviteCode = inviteCode;
    }

    public List<Integer> getHobbyList() {
        return HobbyList;
    }

    public void setHobbyList(List<Integer> hobbyList) {
        HobbyList = hobbyList;
    }

    public String getThirdCardNo() {
        return ThirdCardNo;
    }

    public void setThirdCardNo(String thirdCardNo) {
        ThirdCardNo = thirdCardNo;
    }

    public boolean isPostal() {
        return IsPostal;
    }

    public void setPostal(boolean postal) {
        IsPostal = postal;
    }

    public Boolean getPostal_New() {
        return IsPostal_New;
    }

    public void setPostal_New(Boolean postal_New) {
        IsPostal_New = postal_New;
    }

    public List<Integer> getFocusInfoList() {
        return FocusInfoList;
    }

    public void setFocusInfoList(List<Integer> focusInfoList) {
        FocusInfoList = focusInfoList;
    }

    public List<Integer> getAcceptInfoTypeList() {
        return AcceptInfoTypeList;
    }

    public void setAcceptInfoTypeList(List<Integer> acceptInfoTypeList) {
        AcceptInfoTypeList = acceptInfoTypeList;
    }

    public List<Integer> getShoppingInterestList() {
        return ShoppingInterestList;
    }

    public void setShoppingInterestList(List<Integer> shoppingInterestList) {
        ShoppingInterestList = shoppingInterestList;
    }

    public List<Integer> getActiveInterestList() {
        return ActiveInterestList;
    }

    public void setActiveInterestList(List<Integer> activeInterestList) {
        ActiveInterestList = activeInterestList;
    }

    public String getCarNO() {
        return CarNO;
    }

    public void setCarNO(String carNO) {
        CarNO = carNO;
    }

    public int getCredentialsType() {
        return CredentialsType;
    }

    public void setCredentialsType(int credentialsType) {
        CredentialsType = credentialsType;
    }

    public String getCredentials() {
        return Credentials;
    }

    public void setCredentials(String credentials) {
        Credentials = credentials;
    }

    public LocalDateTime getChildrenBirthday1() {
        return ChildrenBirthday1;
    }

    public void setChildrenBirthday1(LocalDateTime childrenBirthday1) {
        ChildrenBirthday1 = childrenBirthday1;
    }

    public LocalDateTime getChildrenBirthday2() {
        return ChildrenBirthday2;
    }

    public void setChildrenBirthday2(LocalDateTime childrenBirthday2) {
        ChildrenBirthday2 = childrenBirthday2;
    }

    public LocalDateTime getChildrenBirthday3() {
        return ChildrenBirthday3;
    }

    public void setChildrenBirthday3(LocalDateTime childrenBirthday3) {
        ChildrenBirthday3 = childrenBirthday3;
    }

    public String getRemark1() {
        return Remark1;
    }

    public void setRemark1(String remark1) {
        Remark1 = remark1;
    }

    public String getRemark2() {
        return Remark2;
    }

    public void setRemark2(String remark2) {
        Remark2 = remark2;
    }

    public String getRemark3() {
        return Remark3;
    }

    public void setRemark3(String remark3) {
        Remark3 = remark3;
    }

    public String getRemark4() {
        return Remark4;
    }

    public void setRemark4(String remark4) {
        Remark4 = remark4;
    }

    public String getRemark5() {
        return Remark5;
    }

    public void setRemark5(String remark5) {
        Remark5 = remark5;
    }

    public String getRemark6() {
        return Remark6;
    }

    public void setRemark6(String remark6) {
        Remark6 = remark6;
    }

    public String getRemark7() {
        return Remark7;
    }

    public void setRemark7(String remark7) {
        Remark7 = remark7;
    }

    public String getRemark8() {
        return Remark8;
    }

    public void setRemark8(String remark8) {
        Remark8 = remark8;
    }

    public String getRemark9() {
        return Remark9;
    }

    public void setRemark9(String remark9) {
        Remark9 = remark9;
    }

    public String getRemark10() {
        return Remark10;
    }

    public void setRemark10(String remark10) {
        Remark10 = remark10;
    }

    public String getRemark11() {
        return Remark11;
    }

    public void setRemark11(String remark11) {
        Remark11 = remark11;
    }

    public String getRemark12() {
        return Remark12;
    }

    public void setRemark12(String remark12) {
        Remark12 = remark12;
    }

    public String getRemark13() {
        return Remark13;
    }

    public void setRemark13(String remark13) {
        Remark13 = remark13;
    }

    public String getRemark14() {
        return Remark14;
    }

    public void setRemark14(String remark14) {
        Remark14 = remark14;
    }

    public String getRemark15() {
        return Remark15;
    }

    public void setRemark15(String remark15) {
        Remark15 = remark15;
    }

    public String getRemark16() {
        return Remark16;
    }

    public void setRemark16(String remark16) {
        Remark16 = remark16;
    }

    public String getRemark17() {
        return Remark17;
    }

    public void setRemark17(String remark17) {
        Remark17 = remark17;
    }

    public String getRemark18() {
        return Remark18;
    }

    public void setRemark18(String remark18) {
        Remark18 = remark18;
    }

    public String getRemark19() {
        return Remark19;
    }

    public void setRemark19(String remark19) {
        Remark19 = remark19;
    }

    public String getRemark20() {
        return Remark20;
    }

    public void setRemark20(String remark20) {
        Remark20 = remark20;
    }

    public void setID(long ID) {
        this.ID = ID;
    }

    @Deprecated
    public String getName() {
        return Name;
    }

    @Deprecated
    public void setName(String Name) {
        this.Name = Name;
    }

    public String getNickName() {
        return NickName;
    }

    public void setNickName(String NickName) {
        this.NickName = NickName;
    }

    public String getAvatar() {
        return Avatar;
    }

    public void setAvatar(String Avatar) {
        this.Avatar = Avatar;
    }

    public String getMobile() {
        if (_Mobile != null && !_Mobile.trim().isEmpty() && _Mobile.startsWith("Phone")) {
            return "";
        }
        return _Mobile;
    }

    public void setMobile(String Mobile) {
        this._Mobile = Mobile;
    }


    public boolean getIsHasPwd() {
        return IsHasPwd;
    }

    public void setIsHasPwd(boolean IsHasPwd){
        this.IsHasPwd = IsHasPwd;
    }
    public long getMallcooNo() {
        return MallcooNo;
    }

    public void setMallcooNo(long MallcooNo) {
        this.MallcooNo = MallcooNo;
    }

    public LocalDateTime getCreateTime() {
        return CreateTime;
    }

    public void setCreateTime(LocalDateTime CreateTime) {
        this.CreateTime = CreateTime;
    }

    // ... (其他getter和setter方法)

    @Deprecated
    public boolean getIsPostal() {
        return IsPostal;
    }

    @Deprecated
    public void setIsPostal(boolean IsPostal) {
        this.IsPostal = IsPostal;
    }

    @Deprecated
    public int getGender() {
        return Gender;
    }

    @Deprecated
    public void setGender(int Gender) {
        this.Gender = Gender;
    }

    public Integer getGender_New() {
        return Gender_New;
    }

    public void setGender_New(Integer Gender_New) {
        this.Gender_New = Gender_New;
    }

    public Boolean getIsPostal_New() {
        return IsPostal_New;
    }

    public void setIsPostal_New(Boolean IsPostal_New) {
        this.IsPostal_New = IsPostal_New;
    }

    public LocalDateTime getUpdateTime() {
        return UpdateTime;
    }

    public void setUpdateTime(LocalDateTime UpdateTime) {
        this.UpdateTime = UpdateTime;
    }

    public int getStatus() {
        return Status;
    }

    public void setStatus(int Status) {
        this.Status = Status;
    }
    public long getInvitedUID() {
        return InvitedUID;
    }

    public void setInvitedUID(long InvitedUID) {
        this.InvitedUID = InvitedUID;
    }
}
