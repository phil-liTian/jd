package com.jd.mallcoo.custom.mpcore.client.user.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-01-11
 */
public class UserCModel {
    /**
     * Id
     */
    @JsonProperty("ID")
    private long id;
    /**
     * 昵称
     */
    @JsonProperty("NickName")
    private String nickName;

    /**
     * 头像
     */
    @JsonProperty("Avatar")
    private String avatar;

    /**
     * 手机（登录账号）
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 猫酷账号
     */
    @JsonProperty("MallcooNo")
    private long mallcooNo;

    /**
     * 注册时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;

    /**
     * 更新时间
     */
    @JsonProperty("UpdateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime updateTime;

    /**
     * 状态
     * -1:删除
     * 0：冻结
     * 1：启用
     */
    @JsonProperty("Status")
    private int status;

    /**
     * 创建时间的微秒(用于统计)
     */
    @JsonProperty("MillisecondsTime")
    private long millisecondsTime;

    /**
     * 商场id
     */
    @JsonProperty("MallID")
    private long mallId;

    /**
     * 项目类型
     */
    @JsonProperty("ProjectType")
    private long projectType;

    /**
     * 原始密码
     */
    @JsonProperty("OldPwd")
    private String oldPwd;

    /**
     * 新密码
     */
    @JsonProperty("NewPwd")
    private String newPwd;

    /**
     * 是否设置过密码
     */
    @JsonProperty("IsHasPwd")
    private boolean isHasPwd;

    /**
     * 用户OpenID
     */
    @JsonProperty("OpenID")
    private String openID;

    /**
     * 姓名
     */
    @JsonProperty("UserName")
    private String userName;

    /**
     * 性别
     * 0：未知
     * 1：男性
     * 2：女性
     */
    @JsonProperty("Gender_New")
    private Integer genderNew;

    /**
     * 年龄
     */
    @JsonProperty("Age_New")
    private int ageNew;

    /**
     * 生日
     */
    @JsonProperty("Birthday")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime birthday;

    /**
     * 身份证件号码
     */
    @JsonProperty("IDNum")
    private String idNum;

    /**
     * 邮箱
     */
    @JsonProperty("Email")
    private String email;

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
    @JsonProperty("Education")
    private Integer education;

    /**
     * 婚姻状况
     * 0:未婚
     * 1：已婚
     * 2：保密
     */
    @JsonProperty("Marital")
    private Integer marital;

    /**
     * 是否有子女
     * 0：否
     * 1：是
     * 2：保密
     */
    @JsonProperty("HasChildren")
    private Integer hasChildren;

    /**
     * 子女个数
     */
    @JsonProperty("ChildrenCount_New")
    private int childrenCountNew;


    /**
     * 省市区域{"ProvinceID":1,"CityID":2,"DistrictsID":3,"Province":"省","City":"市","Districts":"区"}
     */
    @JsonProperty("ProvincialAreas")
    private String provincialAreas;

    /**
     * 详细地址
     */
    @JsonProperty("Address")
    private String address;

    /**
     * 职业
     */
    @JsonProperty("Business")
    private String business;

    /**
     * 收入
     * 0:3000以下
     * 1:3000-5000
     * 2:5000-8000
     * 3:15000-25000
     * 4:25000以上
     * 5：保密
     */
    @JsonProperty("Income")
    private Integer income;

    /**
     * 交通工具
     * 0：地铁
     * 1：公交
     * 2：自驾
     * 3：骑行
     * 4：步行
     */
    @JsonProperty("Conveyance")
    private Integer conveyance;

    /**
     * 微信号
     */
    @JsonProperty("Wechat")
    private String wechat;

    /**
     * 推荐人
     */
    @JsonProperty("Reference")
    private String reference;

    /**
     * 邀请码
     */
    @JsonProperty("InviteCode")
    private String inviteCode;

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
    @JsonProperty("HobbyList")
    private List<Integer> hobbyList;

    /**
     * 第三方卡号
     */
    @JsonProperty("ThirdCardNo")
    private String thirdCardNo;

    /**
     * 是否接受邮递
     */
    @JsonProperty("IsPostal_New")
    private boolean isPostalNew;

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
    @JsonProperty("FocusInfoList")
    private List<Integer> focusInfoList;

    /**
     * 接收信息方式
     * 0:邮件
     * 1：邮递
     * 2：短信
     * 3：微信
     */
    @JsonProperty("AcceptInfoTypeList")
    private List<Integer> acceptInfoTypeList;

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
    @JsonProperty("ShoppingInterestList")
    private List<Integer> shoppingInterestList;

    /**
     * 活动喜好
     * 0：美容养生
     * 1：K歌
     * 2：聚餐
     * 3：看电影
     */
    @JsonProperty("ActiveInterestList")
    private List<Integer> activeInterestList;

    /**
     * 车牌号
     */
    @JsonProperty("CarNO")
    private String carNo;

    /**
     * 证件类型
     * 0:身份证
     * 1：军官证
     * 2：护照
     * 3：港澳居民通行证
     * 4：台湾居民通行证
     * 5：其他
     */
    @JsonProperty("CredentialsType")
    private Integer credentialsType;

    /**
     * 证件号
     */
    @JsonProperty("Credentials")
    private String credentials;

    /**
     * 子女生日1
     */
    @JsonProperty("ChildrenBirthday1")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime childrenBirthday1;

    /**
     * 子女生日2
     */
    @JsonProperty("ChildrenBirthday2")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime childrenBirthday2;

    /**
     * 子女生日3
     */
    @JsonProperty("ChildrenBirthday3")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime childrenBirthday3;

    /**
     * 备用字段1
     */
    @JsonProperty("Remark1")
    private String remark1;

    /**
     * 备用字段2
     */
    @JsonProperty("Remark2")
    private String remark2;

    /**
     * 备用字段3
     */
    @JsonProperty("Remark3")
    private String remark3;

    /**
     * 备用字段4
     */
    @JsonProperty("Remark4")
    private String remark4;

    /**
     * 备用字段5
     */
    @JsonProperty("Remark5")
    private String remark5;

    /**
     * 备用字段6
     */
    @JsonProperty("Remark6")
    private String remark6;

    /**
     * 备用字段7
     */
    @JsonProperty("Remark7")
    private String remark7;

    /**
     * 备用字段8
     */
    @JsonProperty("Remark8")
    private String remark8;

    /**
     * 备用字段9
     */
    @JsonProperty("Remark9")
    private String remark9;

    /**
     * 备用字段10
     */
    @JsonProperty("Remark10")
    private String remark10;

    /**
     * 备用字段11
     */
    @JsonProperty("Remark11")
    private String remark11;

    /**
     * 备用字段12
     */
    @JsonProperty("Remark12")
    private String remark12;

    /**
     * 备用字段13
     */
    @JsonProperty("Remark13")
    private String remark13;

    /**
     * 备用字段14
     */
    @JsonProperty("Remark14")
    private String remark14;

    /**
     * 备用字段15
     */
    @JsonProperty("Remark15")
    private String remark15;

    /**
     * 备用字段16
     */
    @JsonProperty("Remark16")
    private String remark16;

    /**
     * 备用字段17
     */
    @JsonProperty("Remark17")
    private String remark17;

    /**
     * 备用字段18
     */
    @JsonProperty("Remark18")
    private String remark18;

    /**
     * 备用字段19
     */
    @JsonProperty("Remark19")
    private String remark19;

    /**
     * 备用字段20
     */
    @JsonProperty("Remark20")
    private String remark20;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public long getMallcooNo() {
        return mallcooNo;
    }

    public void setMallcooNo(long mallcooNo) {
        this.mallcooNo = mallcooNo;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public long getMillisecondsTime() {
        return millisecondsTime;
    }

    public void setMillisecondsTime(long millisecondsTime) {
        this.millisecondsTime = millisecondsTime;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getProjectType() {
        return projectType;
    }

    public void setProjectType(long projectType) {
        this.projectType = projectType;
    }

    public String getOldPwd() {
        return oldPwd;
    }

    public void setOldPwd(String oldPwd) {
        this.oldPwd = oldPwd;
    }

    public String getNewPwd() {
        return newPwd;
    }

    public void setNewPwd(String newPwd) {
        this.newPwd = newPwd;
    }

    public boolean isHasPwd() {
        return isHasPwd;
    }

    public void setHasPwd(boolean hasPwd) {
        isHasPwd = hasPwd;
    }

    public String getOpenID() {
        return openID;
    }

    public void setOpenID(String openID) {
        this.openID = openID;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public Integer getGenderNew() {
        return genderNew;
    }

    public void setGenderNew(Integer genderNew) {
        this.genderNew = genderNew;
    }

    public int getAgeNew() {
        return ageNew;
    }

    public void setAgeNew(int ageNew) {
        this.ageNew = ageNew;
    }

    public LocalDateTime getBirthday() {
        return birthday;
    }

    public void setBirthday(LocalDateTime birthday) {
        this.birthday = birthday;
    }

    public String getIdNum() {
        return idNum;
    }

    public void setIdNum(String idNum) {
        this.idNum = idNum;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public Integer getEducation() {
        return education;
    }

    public void setEducation(Integer education) {
        this.education = education;
    }

    public Integer getMarital() {
        return marital;
    }

    public void setMarital(Integer marital) {
        this.marital = marital;
    }

    public Integer getHasChildren() {
        return hasChildren;
    }

    public void setHasChildren(Integer hasChildren) {
        this.hasChildren = hasChildren;
    }

    public int getChildrenCountNew() {
        return childrenCountNew;
    }

    public void setChildrenCountNew(int childrenCountNew) {
        this.childrenCountNew = childrenCountNew;
    }

    public String getProvincialAreas() {
        return provincialAreas;
    }

    public void setProvincialAreas(String provincialAreas) {
        this.provincialAreas = provincialAreas;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public String getBusiness() {
        return business;
    }

    public void setBusiness(String business) {
        this.business = business;
    }

    public Integer getIncome() {
        return income;
    }

    public void setIncome(Integer income) {
        this.income = income;
    }

    public Integer getConveyance() {
        return conveyance;
    }

    public void setConveyance(Integer conveyance) {
        this.conveyance = conveyance;
    }

    public String getWechat() {
        return wechat;
    }

    public void setWechat(String wechat) {
        this.wechat = wechat;
    }

    public String getReference() {
        return reference;
    }

    public void setReference(String reference) {
        this.reference = reference;
    }

    public String getInviteCode() {
        return inviteCode;
    }

    public void setInviteCode(String inviteCode) {
        this.inviteCode = inviteCode;
    }

    public List<Integer> getHobbyList() {
        return hobbyList;
    }

    public void setHobbyList(List<Integer> hobbyList) {
        this.hobbyList = hobbyList;
    }

    public String getThirdCardNo() {
        return thirdCardNo;
    }

    public void setThirdCardNo(String thirdCardNo) {
        this.thirdCardNo = thirdCardNo;
    }

    public boolean isPostalNew() {
        return isPostalNew;
    }

    public void setPostalNew(boolean postalNew) {
        isPostalNew = postalNew;
    }

    public List<Integer> getFocusInfoList() {
        return focusInfoList;
    }

    public void setFocusInfoList(List<Integer> focusInfoList) {
        this.focusInfoList = focusInfoList;
    }

    public List<Integer> getAcceptInfoTypeList() {
        return acceptInfoTypeList;
    }

    public void setAcceptInfoTypeList(List<Integer> acceptInfoTypeList) {
        this.acceptInfoTypeList = acceptInfoTypeList;
    }

    public List<Integer> getShoppingInterestList() {
        return shoppingInterestList;
    }

    public void setShoppingInterestList(List<Integer> shoppingInterestList) {
        this.shoppingInterestList = shoppingInterestList;
    }

    public List<Integer> getActiveInterestList() {
        return activeInterestList;
    }

    public void setActiveInterestList(List<Integer> activeInterestList) {
        this.activeInterestList = activeInterestList;
    }

    public String getCarNo() {
        return carNo;
    }

    public void setCarNo(String carNo) {
        this.carNo = carNo;
    }

    public Integer getCredentialsType() {
        return credentialsType;
    }

    public void setCredentialsType(Integer credentialsType) {
        this.credentialsType = credentialsType;
    }

    public String getCredentials() {
        return credentials;
    }

    public void setCredentials(String credentials) {
        this.credentials = credentials;
    }

    public LocalDateTime getChildrenBirthday1() {
        return childrenBirthday1;
    }

    public void setChildrenBirthday1(LocalDateTime childrenBirthday1) {
        this.childrenBirthday1 = childrenBirthday1;
    }

    public LocalDateTime getChildrenBirthday2() {
        return childrenBirthday2;
    }

    public void setChildrenBirthday2(LocalDateTime childrenBirthday2) {
        this.childrenBirthday2 = childrenBirthday2;
    }

    public LocalDateTime getChildrenBirthday3() {
        return childrenBirthday3;
    }

    public void setChildrenBirthday3(LocalDateTime childrenBirthday3) {
        this.childrenBirthday3 = childrenBirthday3;
    }

    public String getRemark1() {
        return remark1;
    }

    public void setRemark1(String remark1) {
        this.remark1 = remark1;
    }

    public String getRemark2() {
        return remark2;
    }

    public void setRemark2(String remark2) {
        this.remark2 = remark2;
    }

    public String getRemark3() {
        return remark3;
    }

    public void setRemark3(String remark3) {
        this.remark3 = remark3;
    }

    public String getRemark4() {
        return remark4;
    }

    public void setRemark4(String remark4) {
        this.remark4 = remark4;
    }

    public String getRemark5() {
        return remark5;
    }

    public void setRemark5(String remark5) {
        this.remark5 = remark5;
    }

    public String getRemark6() {
        return remark6;
    }

    public void setRemark6(String remark6) {
        this.remark6 = remark6;
    }

    public String getRemark7() {
        return remark7;
    }

    public void setRemark7(String remark7) {
        this.remark7 = remark7;
    }

    public String getRemark8() {
        return remark8;
    }

    public void setRemark8(String remark8) {
        this.remark8 = remark8;
    }

    public String getRemark9() {
        return remark9;
    }

    public void setRemark9(String remark9) {
        this.remark9 = remark9;
    }

    public String getRemark10() {
        return remark10;
    }

    public void setRemark10(String remark10) {
        this.remark10 = remark10;
    }

    public String getRemark11() {
        return remark11;
    }

    public void setRemark11(String remark11) {
        this.remark11 = remark11;
    }

    public String getRemark12() {
        return remark12;
    }

    public void setRemark12(String remark12) {
        this.remark12 = remark12;
    }

    public String getRemark13() {
        return remark13;
    }

    public void setRemark13(String remark13) {
        this.remark13 = remark13;
    }

    public String getRemark14() {
        return remark14;
    }

    public void setRemark14(String remark14) {
        this.remark14 = remark14;
    }

    public String getRemark15() {
        return remark15;
    }

    public void setRemark15(String remark15) {
        this.remark15 = remark15;
    }

    public String getRemark16() {
        return remark16;
    }

    public void setRemark16(String remark16) {
        this.remark16 = remark16;
    }

    public String getRemark17() {
        return remark17;
    }

    public void setRemark17(String remark17) {
        this.remark17 = remark17;
    }

    public String getRemark18() {
        return remark18;
    }

    public void setRemark18(String remark18) {
        this.remark18 = remark18;
    }

    public String getRemark19() {
        return remark19;
    }

    public void setRemark19(String remark19) {
        this.remark19 = remark19;
    }

    public String getRemark20() {
        return remark20;
    }

    public void setRemark20(String remark20) {
        this.remark20 = remark20;
    }
}
