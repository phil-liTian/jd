package com.jd.mallcoo.custom.contract.base;

import java.time.LocalDateTime;
import java.util.List;

public class MemberInfoOtherModel {
    /**
     * 证件类型
     */
    private String CredentialsType;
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
     * 收入
     */
    private String Income;

    /**
     * 微信号
     */
    private String WeixinNo;

    /**
     * 邮编
     */
    private String Zipcode;

    /**
     * 学历
     */
    private String Education;

    /**
     * 职业
     */
    private String Business;

    /**
     * openid
     */
    private String WeiXinOpenID;

    /**
     * 更新的手机号
     */
    private String NewMobile;

    /**
     * 兴趣爱好
     */
    private String Hobbies;

    /**
     * 婚姻状况
     */
    private String Marriage;

    /**
     * 是否有小孩
     */
    private String HasChildren;

    /**
     * 交通工具
     */
    private String Vehicle;


    /**
     * 区域
     */
    private String Area;

    /**
     * 省市区域{"ProvinceID":1,"CityID":2,"DistrictsID":3,"Province":"省","City":"市","Districts":"区"}
     */
    private String ProvincialAreas;

    /**
     * 关注哪方面的信息
     */
    private String CareMessages;
    /**
     * 车牌2
     */
    private String CarNo2;
    /**
     * Crm用户ID
     */
    private String VipCardNo;

    /**
     * 昵称
     */
    private String NickName;

    //region 自定义字段
    private String Remark1;
    private String Remark2;
    private String Remark3;
    private String Remark4;
    private String Remark5;
    private String Remark6;
    private String Remark7;
    private String Remark8;
    private String Remark9;
    private String Remark10;
    private String Remark11;
    private String Remark12;
    private String Remark13;
    private String Remark14;
    private String Remark15;
    private String Remark16;
    private String Remark17;
    private String Remark18;
    private String Remark19;
    private String Remark20;
    private String Remark21;
    private String Remark22;
    private String Remark23;
    private String Remark24;
    private String Remark25;
    private String Remark26;

    //endregion

    //Zipcode|邮编

    private String Age;
    /**
     *
     */
    private String ChildrenCount;
    /**
     * 是否接受邮递
     */
    private String IsAcceptZipcode;
    private String Recommender;
    private String InviteCode;
    private String AcceptType;
    private String ActivityPreferences;
    private String DataSource;
    private String ShoppingPreferences;
    private String ThirdCardNo;
    private String UnionID;
    private String MiniOpenID;

    /**
     * 业务来源ID{开放平台：1}
     */
    private int BusinessSourceID;

    /**
     * 业务来源自定义数据
     */
    private String BusinessSourceData;
    /**
     * 修改人ID
     */
    private String UpdatorID;
    /**
     * 修改人
     */
    private String Updator;
    /**
     *
     */
    private String originSystem;
    /**
     * 会员标签
     */
    private List<String> TagIdList;

    public String getCredentialsType() {
        return CredentialsType;
    }

    public void setCredentialsType(String credentialsType) {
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

    public String getIncome() {
        return Income;
    }

    public void setIncome(String income) {
        Income = income;
    }

    public String getWeixinNo() {
        return WeixinNo;
    }

    public void setWeixinNo(String weixinNo) {
        WeixinNo = weixinNo;
    }

    public String getZipcode() {
        return Zipcode;
    }

    public void setZipcode(String zipcode) {
        Zipcode = zipcode;
    }

    public String getEducation() {
        return Education;
    }

    public void setEducation(String education) {
        Education = education;
    }

    public String getBusiness() {
        return Business;
    }

    public void setBusiness(String business) {
        Business = business;
    }

    public String getWeiXinOpenID() {
        return WeiXinOpenID;
    }

    public void setWeiXinOpenID(String weiXinOpenID) {
        WeiXinOpenID = weiXinOpenID;
    }

    public String getNewMobile() {
        return NewMobile;
    }

    public void setNewMobile(String newMobile) {
        NewMobile = newMobile;
    }

    public String getHobbies() {
        return Hobbies;
    }

    public void setHobbies(String hobbies) {
        Hobbies = hobbies;
    }

    public String getMarriage() {
        return Marriage;
    }

    public void setMarriage(String marriage) {
        Marriage = marriage;
    }

    public String getHasChildren() {
        return HasChildren;
    }

    public void setHasChildren(String hasChildren) {
        HasChildren = hasChildren;
    }

    public String getVehicle() {
        return Vehicle;
    }

    public void setVehicle(String vehicle) {
        Vehicle = vehicle;
    }

    public String getArea() {
        return Area;
    }

    public void setArea(String area) {
        Area = area;
    }

    public String getProvincialAreas() {
        return ProvincialAreas;
    }

    public void setProvincialAreas(String provincialAreas) {
        ProvincialAreas = provincialAreas;
    }

    public String getCareMessages() {
        return CareMessages;
    }

    public void setCareMessages(String careMessages) {
        CareMessages = careMessages;
    }

    public String getCarNo2() {
        return CarNo2;
    }

    public void setCarNo2(String carNo2) {
        CarNo2 = carNo2;
    }

    public String getVipCardNo() {
        return VipCardNo;
    }

    public void setVipCardNo(String vipCardNo) {
        VipCardNo = vipCardNo;
    }

    public String getNickName() {
        return NickName;
    }

    public void setNickName(String nickName) {
        NickName = nickName;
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

    public String getRemark21() {
        return Remark21;
    }

    public void setRemark21(String remark21) {
        Remark21 = remark21;
    }

    public String getRemark22() {
        return Remark22;
    }

    public void setRemark22(String remark22) {
        Remark22 = remark22;
    }

    public String getRemark23() {
        return Remark23;
    }

    public void setRemark23(String remark23) {
        Remark23 = remark23;
    }

    public String getRemark24() {
        return Remark24;
    }

    public void setRemark24(String remark24) {
        Remark24 = remark24;
    }

    public String getRemark25() {
        return Remark25;
    }

    public void setRemark25(String remark25) {
        Remark25 = remark25;
    }

    public String getRemark26() {
        return Remark26;
    }

    public void setRemark26(String remark26) {
        Remark26 = remark26;
    }

    public String getAge() {
        return Age;
    }

    public void setAge(String age) {
        Age = age;
    }

    public String getChildrenCount() {
        return ChildrenCount;
    }

    public void setChildrenCount(String childrenCount) {
        ChildrenCount = childrenCount;
    }

    public String getIsAcceptZipcode() {
        return IsAcceptZipcode;
    }

    public void setIsAcceptZipcode(String isAcceptZipcode) {
        IsAcceptZipcode = isAcceptZipcode;
    }

    public String getRecommender() {
        return Recommender;
    }

    public void setRecommender(String recommender) {
        Recommender = recommender;
    }

    public String getInviteCode() {
        return InviteCode;
    }

    public void setInviteCode(String inviteCode) {
        InviteCode = inviteCode;
    }

    public String getAcceptType() {
        return AcceptType;
    }

    public void setAcceptType(String acceptType) {
        AcceptType = acceptType;
    }

    public String getActivityPreferences() {
        return ActivityPreferences;
    }

    public void setActivityPreferences(String activityPreferences) {
        ActivityPreferences = activityPreferences;
    }

    public String getDataSource() {
        return DataSource;
    }

    public void setDataSource(String dataSource) {
        DataSource = dataSource;
    }

    public String getShoppingPreferences() {
        return ShoppingPreferences;
    }

    public void setShoppingPreferences(String shoppingPreferences) {
        ShoppingPreferences = shoppingPreferences;
    }

    public String getThirdCardNo() {
        return ThirdCardNo;
    }

    public void setThirdCardNo(String thirdCardNo) {
        ThirdCardNo = thirdCardNo;
    }

    public String getUnionID() {
        return UnionID;
    }

    public void setUnionID(String unionID) {
        UnionID = unionID;
    }

    public String getMiniOpenID() {
        return MiniOpenID;
    }

    public void setMiniOpenID(String miniOpenID) {
        MiniOpenID = miniOpenID;
    }

    public int getBusinessSourceID() {
        return BusinessSourceID;
    }

    public void setBusinessSourceID(int businessSourceID) {
        BusinessSourceID = businessSourceID;
    }

    public String getBusinessSourceData() {
        return BusinessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        BusinessSourceData = businessSourceData;
    }

    public String getUpdatorID() {
        return UpdatorID;
    }

    public void setUpdatorID(String updatorID) {
        UpdatorID = updatorID;
    }

    public String getUpdator() {
        return Updator;
    }

    public void setUpdator(String updator) {
        Updator = updator;
    }

    public String getOriginSystem() {
        return originSystem;
    }

    public void setOriginSystem(String originSystem) {
        this.originSystem = originSystem;
    }

    public List<String> getTagIdList() {
        return TagIdList;
    }

    public void setTagIdList(List<String> tagIdList) {
        TagIdList = tagIdList;
    }
}
