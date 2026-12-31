package com.jd.mallcoo.custom.core.client.user.dto;

import cn.hutool.core.util.StrUtil;
import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;
import java.util.List;

public class UserCModel {
    /**
     * Id
     */
    public long ID;
    /**
     * 昵称
     */
    public String NickName;

    /**
     * 头像
     */
    public String Avatar;

    /**
     * 手机（登录账号）
     */
    public String Mobile;

    /**
     * 猫酷账号
     */
    public long MallcooNo;

    /**
     * 注册时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime CreateTime;

    /**
     * 更新时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime UpdateTime;

    /**
     * 状态
     * -1:删除
     * 0：冻结
     * 1：启用
     */
    public int Status;

    /**
     * 创建时间的微秒(用于统计)
     */
    public long MillisecondsTime;

    /**
     * 商场id
     */
    public long MallID;

    /**
     * 项目类型
     */
    public long ProjectType;

    /**
     * 原始密码
     */
    public String OldPwd;

    /**
     * 新密码
     */
    public String NewPwd;

    /**
     * 是否设置过密码
     */
    public boolean IsHasPwd;

    /**
     * 用户OpenID
     */
    public String OpenID;

    /**
     * 姓名
     */
    public String UserName;

    /**
     * 性别
     * 0：未知
     * 1：男性
     * 2：女性
     */
    public int Gender_New;

    /**
     * 年龄
     */
    public int Age_New;

    /**
     * 生日
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime Birthday;

    /**
     * 身份证件号码
     */
    public String IDNum;

    /**
     * 邮箱
     */
    public String Email;

    /**
     * 学历
     * 0:初中
     * 1:高中
     * 2:专科
     * 3：本科
     * 4：研究生
     * 5：博士
     * 6：保密
     */
    public int Education;

    /**
     * 婚姻状况
     * 0:未婚
     * 1：已婚
     * 2：保密
     */
    public int Marital;

    /**
     * 是否有子女
     * 0：否
     * 1：是
     * 2：保密
     */
    public int HasChildren;

    /**
     * 子女个数
     */
    public int ChildrenCount_New;
    public Integer ProvinceID;
    public String Province;
    public Integer CityID;
    public String City;

    /**
     * 详细地址
     */
    public String Address;

    /**
     * 职业
     */
    public String Business;

    /**
     * 收入
     * 0:3000以下
     * 1:3000-5000
     * 2:5000-8000
     * 3:15000-25000
     * 4:25000以上
     * 5：保密
     */
    public Integer Income;

    /**
     * 交通工具
     * 0：地铁
     * 1：公交
     * 2：自驾
     * 3：骑行
     * 4：步行
     */
    public int Conveyance;

    /**
     * 微信号
     */
    public String Wechat;

    /**
     * 推荐人
     */
    public String Reference;

    /**
     * 邀请码
     */
    public String InviteCode;

    /**
     * 业务爱好
     * 0:运动健身
     * 1：DIY
     * 2：看电影
     * 3：吃美食
     * 4：美容护肤
     * 5：逛街购物
     * 6：摄影
     * 7：旅行
     */
    public List<Integer> HobbyList;

    /**
     * 第三方卡号
     */
    public String ThirdCardNo;

    /**
     * 是否接受邮递
     */
    public boolean IsPostal_New;

    /**
     * 关注信息
     * 0:衣服
     * 1：箱包鞋履
     * 2：化妆护肤
     * 3：珠宝首饰
     * 4：数码产品
     * 5：家居个护
     * 6：美食
     * 7：配饰
     * 8：母婴
     * 9：亲子
     */
    public List<Integer> FocusInfoList;

    /**
     * 接收信息方式
     * 0:邮件
     * 1：邮递
     * 2：短信
     * 3：微信
     */
    public List<Integer> AcceptInfoTypeList;

    /**
     * 购物喜好
     * 0：衣服
     * 1：箱包鞋履
     * 2：化妆护肤
     * 3：珠宝首饰
     * 4：数码产品
     * 5：家居个护
     * 6：美食
     * 7：配饰
     * 8：母婴
     * 9：亲子
     */
    public List<Integer> ShoppingInterestList;

    /**
     * 活动喜好
     * 0：美容养生
     * 1：K歌
     * 2：聚餐
     * 3：看电影
     */
    public List<Integer> ActiveInterestList;

    /**
     * 车牌号
     */
    public String CarNO;

    /**
     * 证件类型
     * 0:身份证
     * 1：军官证
     * 2：护照
     * 3：港澳居民通行证
     * 4：台湾居民通行证
     * 5：其他
     */
    public Integer CredentialsType;

    /**
     * 证件号
     */
    public String Credentials;

    /**
     * 子女生日1
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime ChildrenBirthday1;

    /**
     * 子女生日2
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime ChildrenBirthday2;

    /**
     * 子女生日3
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime ChildrenBirthday3;

    /**
     * 备用字段1
     */
    public String Remark1;

    /**
     * 备用字段2
     */
    public String Remark2;

    /**
     * 备用字段3
     */
    public String Remark3;

    /**
     * 备用字段4
     */
    public String Remark4;

    /**
     * 备用字段5
     */
    public String Remark5;

    /**
     * 备用字段6
     */
    public String Remark6;

    /**
     * 备用字段7
     */
    public String Remark7;

    /**
     * 备用字段8
     */
    public String Remark8;

    /**
     * 备用字段9
     */
    public String Remark9;

    /**
     * 备用字段10
     */
    public String Remark10;

    /**
     * 备用字段11
     */
    public String Remark11;

    /**
     * 备用字段12
     */
    public String Remark12;

    /**
     * 备用字段13
     */
    public String Remark13;

    /**
     * 备用字段14
     */
    public String Remark14;

    /**
     * 备用字段15
     */
    public String Remark15;

    /**
     * 备用字段16
     */
    public String Remark16;

    /**
     * 备用字段17
     */
    public String Remark17;

    /**
     * 备用字段18
     */
    public String Remark18;

    /**
     * 备用字段19
     */
    public String Remark19;

    /**
     * 备用字段20
     */
    public String Remark20;
    /**
     * 省市区
     */
    public String ProvincialAreas;
    public String txtGender_New(String Suffix,String Default){
        switch (Gender_New){
            case 0:
                if(!StrUtil.isBlank(Default)){
                    return Default;
                }
                return "未知";
            case 1:
                return "男"+Suffix;
            case 2:
                return "女"+Suffix;
        }
        return null;
    }

    public Integer getProvinceID() {
        return ProvinceID;
    }

    public void setProvinceID(Integer provinceID) {
        ProvinceID = provinceID;
    }

    public String getProvince() {
        return Province;
    }

    public void setProvince(String province) {
        Province = province;
    }

    public Integer getCityID() {
        return CityID;
    }

    public void setCityID(Integer cityID) {
        CityID = cityID;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String city) {
        City = city;
    }

    public long getID() {
        return ID;
    }

    public void setID(long ID) {
        this.ID = ID;
    }

    public String getNickName() {
        return NickName;
    }

    public void setNickName(String nickName) {
        NickName = nickName;
    }

    public String getAvatar() {
        return Avatar;
    }

    public void setAvatar(String avatar) {
        Avatar = avatar;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String mobile) {
        Mobile = mobile;
    }

    public long getMallcooNo() {
        return MallcooNo;
    }

    public void setMallcooNo(long mallcooNo) {
        MallcooNo = mallcooNo;
    }

    public LocalDateTime getCreateTime() {
        return CreateTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        CreateTime = createTime;
    }

    public LocalDateTime getUpdateTime() {
        return UpdateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        UpdateTime = updateTime;
    }

    public int getStatus() {
        return Status;
    }

    public void setStatus(int status) {
        Status = status;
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

    public String getUserName() {
        return UserName;
    }

    public void setUserName(String userName) {
        UserName = userName;
    }

    public int getGender_New() {
        return Gender_New;
    }

    public void setGender_New(int gender_New) {
        Gender_New = gender_New;
    }

    public int getAge_New() {
        return Age_New;
    }

    public void setAge_New(int age_New) {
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

    public int getEducation() {
        return Education;
    }

    public void setEducation(int education) {
        Education = education;
    }

    public int getMarital() {
        return Marital;
    }

    public void setMarital(int marital) {
        Marital = marital;
    }

    public int getHasChildren() {
        return HasChildren;
    }

    public void setHasChildren(int hasChildren) {
        HasChildren = hasChildren;
    }

    public int getChildrenCount_New() {
        return ChildrenCount_New;
    }

    public void setChildrenCount_New(int childrenCount_New) {
        ChildrenCount_New = childrenCount_New;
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

    public String txtIncome(){
        if(Income==null){
            return "";
        }
        switch (Income){
            case 0:
                return "3000以下";
            case 1:
                return "3000-5000";
            case 2:
                return "5000-8000";
            case 3:
                return "15000-25000";
            case 4:
                return "25000以上";
            case 5:
                return "保密";
        }
        return "";
    }
    public int getIncome() {
        return Income;
    }

    public void setIncome(int income) {
        Income = income;
    }

    public int getConveyance() {
        return Conveyance;
    }

    public void setConveyance(int conveyance) {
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

    public boolean isPostal_New() {
        return IsPostal_New;
    }

    public void setPostal_New(boolean postal_New) {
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

    public Integer getCredentialsType() {
        return CredentialsType;
    }

    public void setCredentialsType(Integer credentialsType) {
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
}
