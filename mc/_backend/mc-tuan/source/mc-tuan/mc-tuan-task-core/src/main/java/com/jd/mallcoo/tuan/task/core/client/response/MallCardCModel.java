package com.jd.mallcoo.tuan.task.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 会员DTO
 */
@Data
public class MallCardCModel {
    /**
     * 主键
     */
    @JsonProperty("ID")
    @Schema(description = "主键")
    private Long ID;

    /**
     * 微信OpenID
     */
    @JsonProperty("OauthID")
    @Schema(description = "微信OpenID")
    private String oauthID;

    /**
     * 外部关联编号（当系统对接第三方系统时，创建用户成功对方返回第三方系统的编号。当系统对接猫酷的CRM，外部编号=会员卡号）
     */
    @JsonProperty("RefID")
    @Schema(description = "外部关联编号（当系统对接第三方系统时，创建用户成功对方返回第三方系统的编号。当系统对接猫酷的CRM，外部编号=会员卡号）")
    private String refID;

    /**
     * 商场id
     */
    @JsonProperty("MallID")
    @Schema(description = "商场id")
    private Long mallID;

    /**
     * 用户ID
     */
    @JsonProperty("UID")
    @Schema(description = "用户ID")
    private Long UID;

    @JsonProperty("CardTypeID")
    @Schema(description = "CardTypeID")
    private Long cardTypeID;

    /**
     * 会员卡等级
     */
    @JsonProperty("CardLevel")
    @Schema(description = "会员卡等级")
    private Integer cardLevel;

    /**
     * 当前会员卡名称（等级）
     */
    @JsonProperty("CardTitle")
    @Schema(description = "当前会员卡名称（等级）")
    private String cardTitle;

    /**
     * 积分(当前拥有的)
     */
    @JsonProperty("Bonus")
    @Schema(description = "积分(当前拥有的)")
    private Double bonus;

    /**
     * 缓存积分
     */
    @JsonProperty("CacheBonus")
    @Schema(description = "缓存积分")
    private Double cacheBonus;

    /**
     * 积分(累计的)
     */
    @JsonProperty("TotalBonus")
    @Schema(description = "积分(累计的)")
    private Double totalBonus;

    /**
     * 消费总额
     */
    @JsonProperty("TotalConsume")
    @Schema(description = "消费总额")
    private Double totalConsume;

    /**
     * 卡号 （会员卡卡号）
     */
    @JsonProperty("CardNo")
    @Schema(description = "卡号 （会员卡卡号）")
    private String cardNo;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    @Schema(description = "手机号")
    private String mobile;

    /**
     * 使用积分是否需要密码
     */
    @JsonProperty("IsNeedPwd")
    @Schema(description = "使用积分是否需要密码")
    private Boolean isNeedPwd;

    /**
     * 卡图片
     */
    @JsonProperty("CardPhoto")
    @Schema(description = "卡图片")
    private String cardPhoto;

    /**
     * 会员卡二维码
     */
    @JsonProperty("QrCode")
    @Schema(description = "会员卡二维码")
    private String qrCode;

    /**
     * 条形码
     */
    @JsonProperty("BarCode")
    @Schema(description = "条形码")
    private String barCode;

    /**
     * 动态码刷新时间
     */
    @JsonProperty("RefreshTime")
    @Schema(description = "动态码刷新时间")
    private Integer refreshTime;

    /**
     * 验证码
     */
    @JsonProperty("VerificationCode")
    @Schema(description = "验证码")
    private String verificationCode;

    /**
     * 条形码二维码是否自定义0:不自定义，1：条形码二维码都自定义，2：只有条形码自定义，3：只有二维码自定义，目前只有0,1两种类型）
     */
    @JsonProperty("IsCodeCustom")
    @Schema(description = "条形码二维码是否自定义0:不自定义，1：条形码二维码都自定义，2：只有条形码自定义，3：只有二维码自定义，目前只有0,1两种类型）")
    private Integer isCodeCustom;

    /**
     * 异步卡开失败状态码(7:超时，1成功，其他是失败)
     */
    @JsonProperty("SyncErrCode")
    @Schema(description = "异步卡开失败状态码(7:超时，1成功，其他是失败)")
    private Integer syncErrCode;

    /**
     * 是否绑卡
     */
    @JsonProperty("IsBindCard")
    @Schema(description = "是否绑卡")
    private Boolean isBindCard;

    /**
     * 异步卡开失败状态码(7:超时，1成功，其他是失败)
     */
    @JsonProperty("SyncState")
    @Schema(description = "异步卡开失败状态码(7:超时，1成功，其他是失败)")
    private Integer syncState;

    /**
     * 异步开卡提示
     */
    @JsonProperty("SyncMsg")
    @Schema(description = "异步开卡提示")
    private String syncMsg;

    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    /**
     * 卡代码
     */
    @JsonProperty("CardCode")
    @Schema(description = "卡代码")
    private String cardCode;

    /**
     * 升级后会员卡名称
     */
    @JsonProperty("CardTitleUP")
    @Schema(description = "升级后会员卡名称")
    private String cardTitleUP;

    /**
     * 升级所需积分
     */
    @JsonProperty("UpdateBonus")
    @Schema(description = "升级所需积分")
    private Double updateBonus;

    /**
     * 会员卡升级起始积分
     */
    @JsonProperty("CardDegreedeBonus")
    @Schema(description = "会员卡升级起始积分")
    private Double cardDegreedeBonus;

    /**
     * 状态
     */
    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    /**
     * 姓名
     */
    @Deprecated
    @JsonProperty("UserName")
    @Schema(description = "姓名")
    private String userName;

    /**
     * 性别
     */
    @Deprecated
    @JsonProperty("Gender")
    @Schema(description = "性别")
    private Integer gender;

    /**
     * 年龄
     */
    @Deprecated
    @JsonProperty("Age")
    @Schema(description = "年龄")
    private Integer age;

    /**
     * 生日
     */
    @Deprecated
    @JsonProperty("Birthday")
    @Schema(description = "生日")
    private LocalDateTime birthday;

    /**
     * 身份证件号码
     */
    @Deprecated
    @JsonProperty("IDNum")
    @Schema(description = "身份证件号码")
    private String idNum;

    /**
     * 邮箱
     */
    @Deprecated
    @JsonProperty("Email")
    @Schema(description = "邮箱")
    private String email;

    /**
     * 子女个数
     */
    @Deprecated
    @JsonProperty("ChildrenCount")
    @Schema(description = "子女个数")
    private Integer childrenCount;

    /**
     * 省ID
     */
    @Deprecated
    @JsonProperty("ProvinceID")
    @Schema(description = "省ID")
    private Long provinceID;

    /**
     * 省
     */
    @Deprecated
    @JsonProperty("Province")
    @Schema(description = "省")
    private String province;

    /**
     * 市ID
     */
    @JsonProperty("CityID")
    @Schema(description = "市ID")
    private Long cityID;

    /**
     * 市
     */
    @Deprecated
    @JsonProperty("City")
    @Schema(description = "市")
    private String city;

    /**
     * 区ID
     */
    @Deprecated
    @JsonProperty("DistrictsID")
    @Schema(description = "区ID")
    private Long districtsID;

    /**
     * 区
     */
    @Deprecated
    @JsonProperty("Districts")
    @Schema(description = "区")
    private String districts;

    /**
     * 详细地址
     */
    @Deprecated
    @JsonProperty("Address")
    @Schema(description = "详细地址")
    private String address;

    /**
     * 职业
     */
    @Deprecated
    @JsonProperty("Business")
    @Schema(description = "职业")
    private String business;

    /**
     * 微信号
     */
    @Deprecated
    @JsonProperty("Wechat")
    @Schema(description = "微信号")
    private String wechat;

    /**
     * 推荐人
     */
    @Deprecated
    @JsonProperty("Reference")
    @Schema(description = "推荐人")
    private String reference;

    /**
     * 授权码
     */
    @Deprecated
    @JsonProperty("InviteCode")
    @Schema(description = "授权码")
    private String inviteCode;


    /**
     * 第三方卡号
     */
    @Deprecated
    @JsonProperty("ThirdCardNo")
    @Schema(description = "第三方卡号")
    private String thirdCardNo;

    /**
     * 是否接受邮递
     */
    @Deprecated
    @JsonProperty("IsPostal")
    @Schema(description = "是否接受邮递")
    private Boolean isPostal;

    /**
     * 车牌号
     */
    @Deprecated
    @JsonProperty("CarNO")
    @Schema(description = "车牌号")
    private String carNO;

    /**
     * 备用字段1
     */
    @Deprecated
    @JsonProperty("Remark1")
    @Schema(description = "备用字段1")
    private String remark1;

    /**
     * 备用字段2
     */
    @Deprecated
    @JsonProperty("Remark2")
    @Schema(description = "备用字段2")
    private String remark2;

    /**
     * 备用字段3
     */
    @Deprecated
    @JsonProperty("Remark3")
    @Schema(description = "备用字段3")
    private String remark3;

    /**
     * 用户登录密码
     */
    @JsonProperty("Pwd")
    @Schema(description = "用户登录密码")
    private String pwd;

    /**
     * 是否开启会员卡自动升级
     */
    @JsonProperty("IsCardAutoUpgrade")
    @Schema(description = "是否开启会员卡自动升级")
    private Boolean isCardAutoUpgrade;

    /**
     * 业务来源ID{开放平台：1}
     */
    @JsonProperty("BusinessSourceID")
    @Schema(description = "业务来源ID{开放平台：1}")
    private Integer businessSourceID;

    /**
     * 业务来源自定义数据
     */
    @JsonProperty("BusinessSourceData")
    @Schema(description = "业务来源自定义数据")
    private String businessSourceData;

    /**
     * 数据来源
     */
    @JsonProperty("DataSource")
    @Schema(description = "数据来源")
    private Integer dataSource;

    /**
     * 开卡时间
     */
    @JsonProperty("ApplyTime")
    @Schema(description = "开卡时间")
    private LocalDateTime applyTime;

    /**
     * 激活时间
     */
    @JsonProperty("BISyncTime")
    @Schema(description = "激活时间")
    private LocalDateTime biSyncTime;

    /**
     * 开卡来源商场ID
     */
    @JsonProperty("SourceMallID")
    @Schema(description = "开卡来源商场ID")
    private Long sourceMallID;
}
