package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;
import com.jd.mallcoo.crm.pojo.typehandles.ListIntegerTypeHandle;

import java.io.Serializable;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * <p>
 * 用户资料
 * </p>
 *
 * @author zzc
 * @since 2020-09-09
 * 查询索引：user_id
 */
@TableName(value = "user_info", autoResultMap = true)
public class UserInfo implements Serializable {

    public UserInfo() {
        hobbyList = new ArrayList<>();
        focusInfoList = new ArrayList<>();
        acceptInfoTypeList = new ArrayList<>();
        shoppingInterestList = new ArrayList<>();
        activeInterestList = new ArrayList<>();
    }

    private static final long serialVersionUID = 1L;

    /**
     * 主键
     */
    @TableId(value = "id", type = IdType.AUTO)
    private Long id;

    /**
     * 集团ID from group id
     */
    @TableField("group_id")
    private Long groupId;

    /**
     * 用户ID from user id
     */
    @TableField("user_id")
    private Long userId;

    /**
     * 姓名
     */
    @TableField("user_name")
    private String userName;

    /**
     * 性别 0:未配置|1:男|2:女|
     */
    @TableField("gender")
    private Integer gender;

    /**
     * 年龄
     */
    @TableField("age")
    private Integer age;

    /**
     * 生日
     */
    @TableField("birthday")
    private LocalDate birthday;

    /**
     * 出生年
     */
    @TableField("birth_year")
    private Integer birthYear;

    /**
     * 身份证号
     */
    @TableField("id_num")
    private String idNum;

    /**
     * 邮箱
     */
    @TableField("email")
    private String email;

    /**
     * 学历 0:未配置|1:初中|2:高中|3:专科|4:本科|5:研究生|6:博士|7:保密|
     */
    @TableField("education")
    private Integer education;

    /**
     * 婚姻状况 0:未配置|1:未婚|2:已婚|3:保密|
     */
    @TableField("marital")
    private Integer marital;

    /**
     * 是否有子女 0:未配置|1:是|2:否|3:保密|
     */
    @TableField("has_children")
    private Integer hasChildren;

    /**
     * 子女个数
     */
    @TableField("children_count")
    private Integer childrenCount;

    /**
     * 省ID
     */
    @TableField("province_id")
    private Long provinceId;

    /**
     * 省
     */
    @TableField("province")
    private String province;

    /**
     * 市ID
     */
    @TableField("city_id")
    private Long cityId;

    /**
     * 市
     */
    @TableField("city")
    private String city;

    /**
     * 区ID
     */
    @TableField("districts_id")
    private Long districtsId;

    /**
     * 区
     */
    @TableField("districts")
    private String districts;

    /**
     * 详细地址
     */
    @TableField("address")
    private String address;

    /**
     * 职业
     */
    @TableField("business")
    private String business;

    /**
     * 收入 0:未配置|1:3000以下|2:3000-5000|3:5000-8000|4:8000-15000|5:15000-20000|6:25000以上|7:保密
     */
    @TableField("income")
    private Integer income;

    /**
     * 交通工具 0:未配置|1:地铁|2:公交|3:自驾|4:骑行|5:步行|
     */
    @TableField("conveyance")
    private Integer conveyance;

    /**
     * 微信号
     */
    @TableField("wechat")
    private String wechat;

    /**
     * 推荐人
     */
    @TableField("reference")
    private String reference;

    /**
     * 授权码
     */
    @TableField("invite_code")
    private String inviteCode;

    /**
     * 业务爱好
     */
    @TableField(value = "hobby_list", typeHandler = ListIntegerTypeHandle.class)
    private List<Integer> hobbyList;

    /**
     * 第三方卡号
     */
    @TableField("third_card_no")
    private String thirdCardNo;

    /**
     * 是否接受邮递 0:未配置|1:否|2:是
     */
    @TableField("is_postal")
    private Integer isPostal;

    /**
     * 车牌号
     */
    @TableField("car_no")
    private String carNo;

    /**
     * 证件类型 0:未配置|1:身份证|2:军官证|3:护照|4:港澳居民通行证|5:台湾居民通行证|6:其他
     */
    @TableField("credentials_type")
    private Integer credentialsType;

    /**
     * 证件号
     */
    @TableField("credentials")
    private String credentials;

    /**
     * 子女生日1
     */
    @TableField("child_birthday1")
    private LocalDate childBirthday1;

    /**
     * 子女生日2
     */
    @TableField("child_birthday2")
    private LocalDate childBirthday2;

    /**
     * 子女生日3
     */
    @TableField("child_birthday3")
    private LocalDate childBirthday3;

    /**
     * 关注信息
     */
    @TableField(value = "focus_info_list", typeHandler = ListIntegerTypeHandle.class)
    private List<Integer> focusInfoList;

    /**
     * 接受信息方式
     */
    @TableField(value = "accept_info_type_list", typeHandler = ListIntegerTypeHandle.class)
    private List<Integer> acceptInfoTypeList;

    /**
     * 购物喜好
     */
    @TableField(value = "shopping_interest_list", typeHandler = ListIntegerTypeHandle.class)
    private List<Integer> shoppingInterestList;

    /**
     * 活动喜好
     */
    @TableField(value = "active_interest_list", typeHandler = ListIntegerTypeHandle.class)
    private List<Integer> activeInterestList;

    /**
     * 备注1
     */
    @TableField("remark1")
    private String remark1;

    /**
     * 备注2
     */
    @TableField("remark2")
    private String remark2;

    /**
     * 备注3
     */
    @TableField("remark3")
    private String remark3;

    /**
     * 备注4
     */
    @TableField("remark4")
    private String remark4;

    /**
     * 备注5
     */
    @TableField("remark5")
    private String remark5;

    /**
     * 备注6
     */
    @TableField("remark6")
    private String remark6;

    /**
     * 备注7
     */
    @TableField("remark7")
    private String remark7;

    /**
     * 备注8
     */
    @TableField("remark8")
    private String remark8;

    /**
     * 备注9
     */
    @TableField("remark9")
    private String remark9;

    /**
     * 备注10
     */
    @TableField("remark10")
    private String remark10;

    /**
     * 备注11
     */
    @TableField("remark11")
    private String remark11;

    /**
     * 备注12
     */
    @TableField("remark12")
    private String remark12;

    /**
     * 备注13
     */
    @TableField("remark13")
    private String remark13;

    /**
     * 备注14
     */
    @TableField("remark14")
    private String remark14;

    /**
     * 备注15
     */
    @TableField("remark15")
    private String remark15;

    /**
     * 备注16
     */
    @TableField("remark16")
    private String remark16;

    /**
     * 备注17
     */
    @TableField("remark17")
    private String remark17;

    /**
     * 备注18
     */
    @TableField("remark18")
    private String remark18;

    /**
     * 备注19
     */
    @TableField("remark19")
    private String remark19;

    /**
     * 备注20
     */
    @TableField("remark20")
    private String remark20;

    /**
     * 创建人ID
     */
    @TableField("creater_id")
    private Long createrId;

    /**
     * 创建人
     */
    @TableField("creater")
    private String creater;

    /**
     * 创建时间
     */
    @TableField("create_time")
    private LocalDateTime createTime;

    /**
     * 更新人ID
     */
    @TableField("updater_id")
    private Long updaterId;

    /**
     * 更新人
     */
    @TableField("updater")
    private String updater;

    /**
     * 更新时间
     */
    @TableField(value = "update_time", updateStrategy = FieldStrategy.NEVER)
    private LocalDateTime updateTime;

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:删除
     */
    @TableField("biz_status")
    private Integer bizStatus;

    /**
     * 是否删除 0:否|1:是
     */
    @TableField("is_delete")
    private Integer isDelete;

    /**
     * 逻辑Id
     */
    @TableField("logic_id")
    private Long logicId;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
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

    public LocalDate getBirthday() {
        return birthday;
    }

    public void setBirthday(LocalDate birthday) {
        this.birthday = birthday;
    }

    public Integer getBirthYear() {
        return birthYear;
    }

    public void setBirthYear(Integer birthYear) {
        this.birthYear = birthYear;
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

    public Long getProvinceId() {
        return provinceId;
    }

    public void setProvinceId(Long provinceId) {
        this.provinceId = provinceId;
    }

    public String getProvince() {
        return province;
    }

    public void setProvince(String province) {
        this.province = province;
    }

    public Long getCityId() {
        return cityId;
    }

    public void setCityId(Long cityId) {
        this.cityId = cityId;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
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

    public Integer getIsPostal() {
        return isPostal;
    }

    public void setIsPostal(Integer isPostal) {
        this.isPostal = isPostal;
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

    public LocalDate getChildBirthday1() {
        return childBirthday1;
    }

    public void setChildBirthday1(LocalDate childBirthday1) {
        this.childBirthday1 = childBirthday1;
    }

    public LocalDate getChildBirthday2() {
        return childBirthday2;
    }

    public void setChildBirthday2(LocalDate childBirthday2) {
        this.childBirthday2 = childBirthday2;
    }

    public LocalDate getChildBirthday3() {
        return childBirthday3;
    }

    public void setChildBirthday3(LocalDate childBirthday3) {
        this.childBirthday3 = childBirthday3;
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

    public Long getCreaterId() {
        return createrId;
    }

    public void setCreaterId(Long createrId) {
        this.createrId = createrId;
    }

    public String getCreater() {
        return creater;
    }

    public void setCreater(String creater) {
        this.creater = creater;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Long getUpdaterId() {
        return updaterId;
    }

    public void setUpdaterId(Long updaterId) {
        this.updaterId = updaterId;
    }

    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public Integer getIsDelete() {
        return isDelete;
    }

    public void setIsDelete(Integer isDelete) {
        this.isDelete = isDelete;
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

    public Long getDistrictsId() {
        return districtsId;
    }

    public void setDistrictsId(Long districtsId) {
        this.districtsId = districtsId;
    }

    public String getDistricts() {
        return districts;
    }

    public void setDistricts(String districts) {
        this.districts = districts;
    }

    public Long getLogicId() {
        return logicId;
    }

    public void setLogicId(Long logicId) {
        this.logicId = logicId;
    }

    @Override
    public String toString() {
        return "UserInfo{" +
                "id=" + id +
                ", groupId=" + groupId +
                ", userId=" + userId +
                ", userName=" + userName +
                ", gender=" + gender +
                ", age=" + age +
                ", birthday=" + birthday +
                ", idNum=" + idNum +
                ", email=" + email +
                ", education=" + education +
                ", marital=" + marital +
                ", hasChildren=" + hasChildren +
                ", childrenCount=" + childrenCount +
                ", provinceId=" + provinceId +
                ", province=" + province +
                ", cityId=" + cityId +
                ", city=" + city +
                ", districtsId=" + districtsId +
                ", districts=" + districts +
                ", address=" + address +
                ", business=" + business +
                ", income=" + income +
                ", conveyance=" + conveyance +
                ", wechat=" + wechat +
                ", reference=" + reference +
                ", inviteCode=" + inviteCode +
                ", hobbyList=" + hobbyList +
                ", thirdCardNo=" + thirdCardNo +
                ", isPostal=" + isPostal +
                ", carNo=" + carNo +
                ", credentialsType=" + credentialsType +
                ", credentials=" + credentials +
                ", childBirthday1=" + childBirthday1 +
                ", childBirthday2=" + childBirthday2 +
                ", childBirthday3=" + childBirthday3 +
                ", focusInfoList=" + focusInfoList +
                ", acceptInfoTypeList=" + acceptInfoTypeList +
                ", shoppingInterestList=" + shoppingInterestList +
                ", activeInterestList=" + activeInterestList +
                ", remark1=" + remark1 +
                ", remark2=" + remark2 +
                ", remark3=" + remark3 +
                ", remark4=" + remark4 +
                ", remark5=" + remark5 +
                ", remark6=" + remark6 +
                ", remark7=" + remark7 +
                ", remark8=" + remark8 +
                ", remark9=" + remark9 +
                ", remark10=" + remark10 +
                ", remark11=" + remark11 +
                ", remark12=" + remark12 +
                ", remark13=" + remark13 +
                ", remark14=" + remark14 +
                ", remark15=" + remark15 +
                ", remark16=" + remark16 +
                ", remark17=" + remark17 +
                ", remark18=" + remark18 +
                ", remark19=" + remark19 +
                ", remark20=" + remark20 +
                ", createrId=" + createrId +
                ", creater=" + creater +
                ", createTime=" + createTime +
                ", updaterId=" + updaterId +
                ", updater=" + updater +
                ", updateTime=" + updateTime +
                ", bizStatus=" + bizStatus +
                ", isDelete=" + isDelete +
                ", logicId=" + logicId +
                "}";
    }
}
