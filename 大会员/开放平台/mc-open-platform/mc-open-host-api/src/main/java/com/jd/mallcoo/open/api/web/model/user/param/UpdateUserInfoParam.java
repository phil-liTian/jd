package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import java.util.Date;
import java.util.List;

/**
 * 修改用户资料接口参数
 */
@Data
public class UpdateUserInfoParam {
    /**
     * 车牌号
     */
    @JsonProperty("CarNO")
    private String carNO;

    /**
     * 证件类型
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
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private Date childrenBirthday1;

    /**
     * 子女生日2
     */
    @JsonProperty("ChildrenBirthday2")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private Date childrenBirthday2;

    /**
     * 子女生日3
     */
    @JsonProperty("ChildrenBirthday3")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private Date childrenBirthday3;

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

    /**
     * 活动喜好
     */
    @JsonProperty("ActiveInterestList")
    private List<Integer> activeInterestList;

    /**
     * 购物喜好
     */
    @JsonProperty("ShoppingInterestList")
    private List<Integer> shoppingInterestList;

    /**
     * 关注信息
     */
    @JsonProperty("FocusInfoList")
    private List<Integer> focusInfoList;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 线下CRM会员关联ID
     */
    @JsonProperty("RefID")
    private String refID;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 姓名
     */
    @JsonProperty("UserName")
    private String userName;

    /**
     * 性别
     */
    @JsonProperty("Gender")
    private Integer gender;

    /**
     * 年龄
     */
    @JsonProperty("Age")
    private Integer age;

    /**
     * 生日
     */
    @JsonProperty("Birthday")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private Date birthday;

    /**
     * 出生年份
     */
    @JsonProperty("BirthorYear")
    private Integer birthorYear;

    /**
     * 身份证件号码
     */
    @JsonProperty("IdNum")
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
    private Integer marital;

    /**
     * 是否有子女
     */
    @JsonProperty("HasChildren")
    private Integer hasChildren;

    /**
     * 子女个数
     */
    @JsonProperty("ChildrenCount")
    private Integer childrenCount;

    /**
     * 省市区 {"ProvinceID":1,"CityID":2,"DistrictsID":3,"Province":"省","City":"市","Districts":"区"}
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
     */
    @JsonProperty("Income")
    private Integer income;

    /**
     * 交通工具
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
    private Boolean isPostal;

    /**
     * 接收信息方式
     */
    @JsonProperty("AcceptInfoTypeList")
    private List<Integer> acceptInfoTypeList;

    /**
     * 更改时间
     */
    @JsonProperty("UpdateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private Date updateTime;
}
