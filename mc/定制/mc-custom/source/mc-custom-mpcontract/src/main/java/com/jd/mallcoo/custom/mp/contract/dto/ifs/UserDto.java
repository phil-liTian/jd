package com.jd.mallcoo.custom.mp.contract.dto.ifs;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import org.apache.commons.lang3.StringUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * @author liuxiaoqing45
 * @date 2025-01-17
 */
public class UserDto extends BaseMallIDRequest {
    /**
     * 用户id
     */
    @JsonProperty("UserId")
    private long userId;

    /**
     * 姓名
     */
    @JsonProperty("UserName")
    private String userName;
    /**
     * 昵称
     */
    @JsonProperty("NickName")
    private String nickName;
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;
    /**
     * 微信OpenID
     */
    @JsonProperty("OpenID")
    private String openId;
    /**
     * 头像
     */
    @JsonProperty("Avatar")
    private  String avatar;
    /**
     * 性别
     */
    @JsonProperty("Gender")
    private Integer gender;
    /**
     * 年龄
     */
    @JsonProperty("Age")
    private  Integer age;
    /**
     * 出生日期
     */
    @JsonProperty("Birthday")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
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
     */
    @JsonProperty("Education")
    private Integer education;
    /**
     * 婚姻状况
     */
    @JsonProperty("Marital")
    private  Integer marital;
    /**
     * 是否有子女
     */
    @JsonProperty("HasChildren")
    private Integer hasChildren;
    /**
     * 子女个数
     */
    @JsonProperty("ChildrenCount")
    private  Integer childrenCount;

    /**
     * 省市区
     */
    @JsonProperty("ProvincialAreas")
    private String provincialAreas;


    @JsonProperty("ProvincialAreas_Obj")
    private Map<String, String> provincialAreas_obj;
    /**
     * 详细地址
     */
    @JsonProperty("Address")
    private String address;
    /**
     * 职业
     */
    @JsonProperty("Business")
    private  String business;
    /**
     * 收入
     */
    @JsonProperty("Income")
    private Integer income;
    /**
     *交通工具
     */
    @JsonProperty("Conveyance")
    private  Integer conveyance;
    /**
     * 微信号
     */
    @JsonProperty("Wechat")
    private String  wechat;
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
     * 业余爱好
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
    @JsonProperty("IsPostal")
    private Boolean hasPostal;
    /**
     * 关注信息
     */
    @JsonProperty("FocusInfoList")
    private  List<Integer> focusInfoList;
    /**
     * 接收信息方式
     */
    @JsonProperty("AcceptInfoTypeList")
    private List<Integer> acceptInfoTypeList;
    /**
     * 购物喜好
     */
    @JsonProperty("ShoppingInterestList")
    private List<Integer> shoppingInterestList;
    /**
     * 活动喜好
     */
    @JsonProperty("ActiveInterestList")
    private List<Integer> activeInterestList;
    /**
     * 车牌号
     */
    @JsonProperty("CarNO")
    private String carNO;
    /**
     * 证件号类型
     */
    @JsonProperty("CredentialsType")
    private  int credentialsType;
    /**
     * 证件号
     */
    @JsonProperty("Credentials")
    private  String credentials;
    /**
     * 子女生日1
     */
    @JsonProperty("ChildrenBirthday1")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime childrenBirthday1;
    /**
     * 子女生日2
     */
    @JsonProperty("ChildrenBirthday2")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime childrenBirthday2;
    /**
     * 子女生日3
     */
    @JsonProperty("ChildrenBirthday3")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime childrenBirthday3;
    /**
     * 备用字段1
     */
    @JsonProperty("Remark1")
    private String remark1;


    @JsonProperty("Remark1_Obj")
    private Map<String, String> remark1_obj;


    /**
     * 备用字段2
     */
    @JsonProperty("Remark2")
    private String remark2;

    @JsonProperty("Remark2_Obj")
    private Map<String, String> remark2_obj;
    /**
     * 备用字段3
     */
    @JsonProperty("Remark3")
    private String remark3;

    @JsonProperty("Remark3_Obj")
    private Map<String, String> remark3_obj;
    /**
     * 备用字段4
     */
    @JsonProperty("Remark4")
    private String remark4;


    @JsonProperty("Remark4_Obj")
    private Map<String, String> remark4_obj;
    /**
     * 备用字段5
     */
    @JsonProperty("Remark5")
    private String remark5;


    @JsonProperty("Remark5_Obj")
    private Map<String, String> remark5_obj;
    /**
     * 备用字段6
     */
    @JsonProperty("Remark6")
    private String remark6;


    @JsonProperty("Remark6_Obj")
    private Map<String, String> remark6_obj;
    /**
     * 备用字段7
     */
    @JsonProperty("Remark7")
    private String remark7;


    @JsonProperty("Remark7_Obj")
    private Map<String, String> remark7_obj;
    /**
     * 备用字段8
     */
    @JsonProperty("Remark8")

    private String remark8;


    @JsonProperty("Remark8_Obj")
    private Map<String, String> remark8_obj;
    /**
     * 备用字段9
     */
    @JsonProperty("Remark9")

    private String remark9;

    @JsonProperty("Remark9_Obj")
    private Map<String, String> remark9_obj;
    /**
     * 备用字段10
     */
    @JsonProperty("Remark10")

    private String remark10;

    @JsonProperty("Remark10_Obj")
    private Map<String, String> remark10_obj;
    /**
     * 备用字段11
     */
    @JsonProperty("Remark11")

    private String remark11;
    @JsonProperty("Remark11_Obj")
    private Map<String, String> remark11_obj;
    /**
     * 备用字段12
     */
    @JsonProperty("Remark12")

    private String remark12;
    @JsonProperty("Remark12_Obj")
    private Map<String, String> remark12_obj;
    /**
     * 备用字段13
     */
    @JsonProperty("Remark13")

    private String remark13;
    @JsonProperty("Remark13_Obj")
    private Map<String, String> remark13_obj;
    /**
     * 备用字段14
     */
    @JsonProperty("Remark14")

    private String remark14;
    @JsonProperty("Remark14_Obj")
    private Map<String, String> remark14_obj;
    /**
     * 备用字段15
     */
    @JsonProperty("Remark15")

    private String remark15;
    @JsonProperty("Remark15_Obj")
    private Map<String, String> remark15_obj;
    /**
     * 备用字段16
     */
    @JsonProperty("Remark16")

    private String remark16;
    @JsonProperty("Remark16_Obj")
    private Map<String, String> remark16_obj;
    /**
     * 备用字段17
     */
    @JsonProperty("Remark17")

    private String remark17;
    @JsonProperty("Remark17_Obj")
    private Map<String, String> remark17_obj;
    /**
     * 备用字段18
     */
    @JsonProperty("Remark18")

    private String remark18;
    @JsonProperty("Remark18_Obj")
    private Map<String, String> remark18_obj;
    /**
     * 备用字段19
     */
    @JsonProperty("Remark19")

    private String remark19;
    @JsonProperty("Remark19_Obj")
    private Map<String, String> remark19_obj;
    /**
     * 备用字段20
     */
    @JsonProperty("Remark20")

    private String remark20;
    @JsonProperty("Remark20_Obj")
    private Map<String, String> remark20_obj;
    /**
     * 标签
     */
    @JsonProperty("MemberTagIDList")
    private List<Long> memberTagIDList;

    /**
     * 原始标签
     */
    @JsonProperty("OriginalMemberTagIDList")
    private  List<Long> originalMemberTagIDList;

    public Map<String, String>  getProvincialAreas_obj() {
        return getObj(this.provincialAreas);
    }

    public Map<String, String> getRemark1_obj() {
        return getObj(this.remark1);
    }

    public Map<String, String> getRemark2_obj() {
        return getObj(this.remark2);
    }

    public Map<String, String> getRemark3_obj() {
        return getObj(this.remark3);
    }

    public Map<String, String> getRemark4_obj() {
        return getObj(this.remark4);
    }

    public Map<String, String> getRemark5_obj() {
        return getObj(this.remark5);
    }

    public Map<String, String> getRemark6_obj() {
        return getObj(this.remark6);
    }

    public Map<String, String> getRemark7_obj() {
        return getObj(this.remark7);
    }

    public Map<String, String> getRemark8_obj() {
        return getObj(this.remark8);
    }

    public Map<String, String> getRemark9_obj() {
        return getObj(this.remark9);
    }

    public Map<String, String> getRemark10_obj() {
        return getObj(this.remark10);
    }

    public Map<String, String> getRemark11_obj() {
        return getObj(this.remark11);
    }

    public Map<String, String> getRemark12_obj() {
        return getObj(this.remark12);
    }

    public Map<String, String> getRemark13_obj() {
        return getObj(this.remark13);
    }

    public Map<String, String> getRemark14_obj() {
        return getObj(this.remark14);
    }

    public Map<String, String> getRemark15_obj() {
        return getObj(this.remark15);
    }

    public Map<String, String> getRemark16_obj() {
        return getObj(this.remark16);
    }

    public Map<String, String> getRemark17_obj() {
        return getObj(this.remark17);
    }

    public Map<String, String> getRemark18_obj() {
        return getObj(this.remark18);
    }

    public Map<String, String> getRemark19_obj() {
        return getObj(this.remark19);
    }

    public Map<String, String> getRemark20_obj() {
        return getObj(this.remark20);
    }

    ObjectMapper objectMapper = new ObjectMapper();
    private Map<String, String>  getObj(String value){
        try {
            if(!StringUtils.isEmpty(value)){
                JsonNode rootNode = objectMapper.readTree(value);
                Map<String, String> result = new HashMap<>();
                rootNode.fieldNames().forEachRemaining(subFieldName -> {
                    JsonNode node = rootNode.get(subFieldName);
                    result.put(subFieldName, node.asText()); // 将所有值转换为字符串
                });
                if(result.size()<=0){
                    throw  new BizException(0,"格式化失败");
                }else{
                   return result;
                }
            }else{
                throw  new BizException(0,"格式化失败");
            }
        }catch (Exception ex){
            return new HashMap<>(){{
                put("CityID","");
                put("City","");
                put("DistrictsID","");
                put("Districts","");
                put("Province","");
                put("ProvinceID","");
            }};
        }
    }

    public List<Long> getOriginalMemberTagIDList() {
        return originalMemberTagIDList;
    }

    public void setOriginalMemberTagIDList(List<Long> originalMemberTagIDList) {
        this.originalMemberTagIDList = originalMemberTagIDList;
    }

    public List<Long> getMemberTagIDList() {
        return memberTagIDList;
    }

    public void setMemberTagIDList(List<Long> memberTagIDList) {
        this.memberTagIDList = memberTagIDList;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getOpenId() {
        return openId;
    }

    public void setOpenId(String openId) {
        this.openId = openId;
    }

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public Integer getGender() {
        return gender;
    }

    public void setGender(Integer gender) {
        this.gender = gender;
    }

    public Integer getAge() {
        return age;
    }

    public void setAge(Integer age) {
        this.age = age;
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

    public Integer getChildrenCount() {
        return childrenCount;
    }

    public void setChildrenCount(Integer childrenCount) {
        this.childrenCount = childrenCount;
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
        return hobbyList==null?new ArrayList<>():hobbyList;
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

    public Boolean getHasPostal() {
        return hasPostal;
    }

    public void setHasPostal(Boolean hasPostal) {
        this.hasPostal = hasPostal;
    }

    public List<Integer> getFocusInfoList() {
        return focusInfoList==null?new ArrayList<>():focusInfoList;
    }

    public void setFocusInfoList(List<Integer> focusInfoList) {
        this.focusInfoList = focusInfoList;
    }

    public List<Integer> getAcceptInfoTypeList() {
        return acceptInfoTypeList==null?new ArrayList<>():acceptInfoTypeList;
    }

    public void setAcceptInfoTypeList(List<Integer> acceptInfoTypeList) {
        this.acceptInfoTypeList = acceptInfoTypeList;
    }

    public List<Integer> getShoppingInterestList() {
        return shoppingInterestList==null?new ArrayList<>():shoppingInterestList;
    }

    public void setShoppingInterestList(List<Integer> shoppingInterestList) {
        this.shoppingInterestList = shoppingInterestList;
    }

    public List<Integer> getActiveInterestList() {
        return activeInterestList==null?new ArrayList<>():activeInterestList;
    }

    public void setActiveInterestList(List<Integer> activeInterestList) {
        this.activeInterestList = activeInterestList;
    }

    public String getCarNO() {
        return carNO;
    }

    public void setCarNO(String carNO) {
        this.carNO = carNO;
    }

    public int getCredentialsType() {
        return credentialsType;
    }

    public void setCredentialsType(int credentialsType) {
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
