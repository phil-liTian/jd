package com.jd.mallcoo.open.api.web.model.user.v2.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import java.util.Date;
import java.util.List;

/**
 * 会员注册参数
 *
 * @author converted from C#
 */
@Data
public class AddMallCardParam {
    /**
     * 卡类别代码(线下crm卡样ID)
     */
    @JsonProperty("Code")
    private String code;

    /**
     * 线下CRM会员关联ID
     */
    @JsonProperty("RefID")
    private String refID;

    /**
     * 会员卡名称
     */
    @JsonProperty("CardTitle")
    private String cardTitle;

    /**
     * 卡级Level
     */
    @JsonProperty("CardLevel")
    private Integer cardLevel;

    /**
     * 卡号(会员卡卡号)
     */
    @JsonProperty("CardNo")
    private String cardNo;

    /**
     * 积分(当前拥有的)
     */
    @JsonProperty("Bonus")
    private Double bonus;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 记录创建时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private Date createTime;

    /**
     * 数据来源
     */
    @JsonProperty("DataSource")
    private Integer dataSource;

    /**
     * 用户资料
     */
    @JsonProperty("UserInfo")
    private UserInfoModel userInfo;

    @Data
    public static class UserInfoModel {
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
        private Date birthday;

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
         * 省市区域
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
         * 车牌号
         */
        @JsonProperty("CarNO")
        private String carNO;

        /**
         * 身份证件号码
         */
        @JsonProperty("IdNum")
        private String idNum;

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
        private Date childrenBirthday1;

        /**
         * 子女生日2
         */
        @JsonProperty("ChildrenBirthday2")
        private Date childrenBirthday2;

        /**
         * 子女生日3
         */
        @JsonProperty("ChildrenBirthday3")
        private Date childrenBirthday3;

        /**
         * 子女个数
         */
        @JsonProperty("ChildrenCount")
        private Integer childrenCount;

        /**
         * 关注信息
         */
        @JsonProperty("FocusInfoList")
        private List<Integer> focusInfoList;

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
         * 备用字段1-20
         */
        @JsonProperty("Remark1")
        private String remark1;
        @JsonProperty("Remark2")
        private String remark2;
        @JsonProperty("Remark3")
        private String remark3;
        @JsonProperty("Remark4")
        private String remark4;
        @JsonProperty("Remark5")
        private String remark5;
        @JsonProperty("Remark6")
        private String remark6;
        @JsonProperty("Remark7")
        private String remark7;
        @JsonProperty("Remark8")
        private String remark8;
        @JsonProperty("Remark9")
        private String remark9;
        @JsonProperty("Remark10")
        private String remark10;
        @JsonProperty("Remark11")
        private String remark11;
        @JsonProperty("Remark12")
        private String remark12;
        @JsonProperty("Remark13")
        private String remark13;
        @JsonProperty("Remark14")
        private String remark14;
        @JsonProperty("Remark15")
        private String remark15;
        @JsonProperty("Remark16")
        private String remark16;
        @JsonProperty("Remark17")
        private String remark17;
        @JsonProperty("Remark18")
        private String remark18;
        @JsonProperty("Remark19")
        private String remark19;
        @JsonProperty("Remark20")
        private String remark20;
    }
}
