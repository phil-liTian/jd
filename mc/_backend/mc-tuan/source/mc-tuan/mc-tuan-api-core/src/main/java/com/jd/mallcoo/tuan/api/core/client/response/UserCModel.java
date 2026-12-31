package com.jd.mallcoo.tuan.api.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

@Data
public class UserCModel {
    @Schema(description = "用户ID")
    @JsonProperty("ID")
    private long id;

    @Schema(description = "真实姓名")
    @Deprecated
    @JsonProperty("Name")
    private String name;

    @Schema(description = "昵称")
    @JsonProperty("NickName")
    private String nickName;

    @Schema(description = "头像")
    @JsonProperty("Avatar")
    private String avatar;

    @Schema(description = "手机（登录账号）")
    @JsonProperty("Mobile")
    private String mobile;

    @Schema(description = "猫酷账号")
    @JsonProperty("MallcooNo")
    private long mallcooNo;

    @Schema(description = "注册时间")
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    @Schema(description = "更新时间")
    @JsonProperty("UpdateTime")
    private LocalDateTime updateTime;

    @Schema(description = "状态")
    @JsonProperty("Status")
    private Integer status;

    @Schema(description = "创建时间的微秒(用于统计)")
    @JsonProperty("MillisecondsTime")
    private long millisecondsTime;

    @Schema(description = "商场id")
    @JsonProperty("MallID")
    private long mallId;

    @Schema(description = "项目类型")
    @JsonProperty("ProjectType")
    private long projectType;

    @Schema(description = "原始密码")
    @JsonProperty("OldPwd")
    private String oldPwd;

    @Schema(description = "新密码")
    @JsonProperty("NewPwd")
    private String newPwd;

    @Schema(description = "是否设置过密码")
    @JsonProperty("IsHasPwd")
    private boolean isHasPwd;

    @Schema(description = "用户OpenID")
    @JsonProperty("OpenID")
    private String openId;

    @Schema(description = "AppID")
    @JsonProperty("AppID")
    private String appId;

    @Schema(description = "姓名")
    @JsonProperty("UserName")
    private String userName;

    @Schema(description = "年龄")
    @Deprecated
    @JsonProperty("Age")
    private int age;

    @Schema(description = "年龄")
    @JsonProperty("Age_New")
    private Integer ageNew;

    @Schema(description = "生日")
    @JsonProperty("Birthday")
    private LocalDateTime birthday;

    @Schema(description = "身份证件号码")
    @JsonProperty("IDNum")
    private String idNum;

    @Schema(description = "邮箱")
    @JsonProperty("Email")
    private String email;

    @Schema(description = "子女个数")
    @Deprecated
    @JsonProperty("ChildrenCount")
    private int childrenCount;

    @Schema(description = "子女个数")
    @JsonProperty("ChildrenCount_New")
    private Integer childrenCountNew;

    @Schema(description = "省ID")
    @Deprecated
    @JsonProperty("ProvinceID")
    private long provinceId;

    @Schema(description = "省")
    @Deprecated
    @JsonProperty("Province")
    private String province;

    @Schema(description = "市ID")
    @Deprecated
    @JsonProperty("CityID")
    private long cityId;

    @Schema(description = "市")
    @Deprecated
    @JsonProperty("City")
    private String city;

    @Schema(description = "区ID")
    @Deprecated
    @JsonProperty("DistrictsID")
    private long districtsId;

    @Schema(description = "区")
    @Deprecated
    @JsonProperty("Districts")
    private String districts;

    @Schema(description = "省市区域{\"ProvinceID\":1,\"CityID\":2,\"DistrictsID\":3,\"Province\":\"省\",\"City\":\"市\",\"Districts\":\"区\"}")
    @JsonProperty("ProvincialAreas")
    private Object provincialAreas;

    @Schema(description = "详细地址")
    @JsonProperty("Address")
    private String address;

    @Schema(description = "职业")
    @JsonProperty("Business")
    private String business;

    @Schema(description = "微信号")
    @JsonProperty("Wechat")
    private String wechat;

    @Schema(description = "推荐人")
    @JsonProperty("Reference")
    private String reference;

    @Schema(description = "邀请码")
    @JsonProperty("InviteCode")
    private String inviteCode;

    @Schema(description = "第三方卡号")
    @JsonProperty("ThirdCardNo")
    private String thirdCardNo;

    @Schema(description = "是否接受邮递")
    @Deprecated
    @JsonProperty("IsPostal")
    private boolean isPostal;

    @Schema(description = "是否接受邮递")
    @JsonProperty("IsPostal_New")
    private Boolean isPostalNew;

    @Schema(description = "车牌号")
    @JsonProperty("CarNO")
    private String carNO;

    @Schema(description = "证件号")
    @JsonProperty("Credentials")
    private String credentials;

    @Schema(description = "子女生日1")
    @JsonProperty("ChildrenBirthday1")
    private LocalDateTime childrenBirthday1;

    @Schema(description = "子女生日2")
    @JsonProperty("ChildrenBirthday2")
    private LocalDateTime childrenBirthday2;

    @Schema(description = "子女生日3")
    @JsonProperty("ChildrenBirthday3")
    private LocalDateTime childrenBirthday3;

    @Schema(description = "备用字段1")
    @JsonProperty("Remark1")
    private String remark1;

    @Schema(description = "备用字段2")
    @JsonProperty("Remark2")
    private String remark2;

    @Schema(description = "备用字段3")
    @JsonProperty("Remark3")
    private String remark3;

    @Schema(description = "备用字段4")
    @JsonProperty("Remark4")
    private String remark4;

    @Schema(description = "备用字段5")
    @JsonProperty("Remark5")
    private String remark5;

    @Schema(description = "备用字段6")
    @JsonProperty("Remark6")
    private String remark6;

    @Schema(description = "备用字段7")
    @JsonProperty("Remark7")
    private String remark7;

    @Schema(description = "备用字段8")
    @JsonProperty("Remark8")
    private String remark8;

    @Schema(description = "备用字段9")
    @JsonProperty("Remark9")
    private String remark9;

    @Schema(description = "备用字段10")
    @JsonProperty("Remark10")
    private String remark10;

    @Schema(description = "备用字段11")
    @JsonProperty("Remark11")
    private String remark11;

    @Schema(description = "备用字段12")
    @JsonProperty("Remark12")
    private String remark12;

    @Schema(description = "备用字段13")
    @JsonProperty("Remark13")
    private String remark13;

    @Schema(description = "备用字段14")
    @JsonProperty("Remark14")
    private String remark14;

    @Schema(description = "备用字段15")
    @JsonProperty("Remark15")
    private String remark15;

    @Schema(description = "备用字段16")
    @JsonProperty("Remark16")
    private String remark16;

    @Schema(description = "备用字段17")
    @JsonProperty("Remark17")
    private String remark17;

    @Schema(description = "备用字段18")
    @JsonProperty("Remark18")
    private String remark18;

    @Schema(description = "备用字段19")
    @JsonProperty("Remark19")
    private String remark19;

    @Schema(description = "备用字段20")
    @JsonProperty("Remark20")
    private String remark20;

    @Schema(description = "邀请人UID")
    @JsonProperty("InvitedUID")
    private long invitedUID;
}
