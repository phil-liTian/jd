package com.jd.mallcoo.invitelease.api.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取用户信息及卡数据模型
 */
@Data
@Schema(description = "获取用户信息及卡数据模型")
public class GetUserAndMallCardModel {
    /**
     * 头像
     */
    @JsonProperty("Avatar")
    @Schema(description = "头像")
    private String avatar;

    /**
     * 生日
     */
    @JsonProperty("Birthday")
    @Schema(description = "生日")
    private String birthday;

    /**
     * 积分(当前拥有的)
     */
    @JsonProperty("Bonus")
    @Schema(description = "积分(当前拥有的)")
    private Double bonus;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    @Schema(description = "手机号")
    private String mobile;

    /**
     * 会员卡等级
     */
    @JsonProperty("CardLevel")
    @Schema(description = "会员卡等级")
    private Integer cardLevel;

    /**
     * 卡号
     */
    @JsonProperty("CardNo")
    @Schema(description = "卡号")
    private String cardNo;

    /**
     * 卡图片
     */
    @JsonProperty("CardPhoto")
    @Schema(description = "卡图片")
    private String cardPhoto;

    /**
     * 当前会员卡名称（等级）
     */
    @JsonProperty("CardTitle")
    @Schema(description = "当前会员卡名称（等级）")
    private String cardTitle;

    /**
     * 卡ID
     */
    @JsonProperty("CardTypeID")
    @Schema(description = "卡ID")
    private Long cardTypeID;

    /**
     * 升级后会员卡名称
     */
    @JsonProperty("CardTitleUP")
    @Schema(description = "升级后会员卡名称")
    private String cardTitleUP;

    /**
     * 会员卡升级起始积分
     */
    @JsonProperty("CardDegreedeBonus")
    @Schema(description = "会员卡升级起始积分")
    private Double cardDegreedeBonus;

    /**
     * 积分(累计的)
     */
    @JsonProperty("TotalBonus")
    @Schema(description = "积分(累计的)")
    private Double totalBonus;

    /**
     * 消费总额(累计的)
     */
    @JsonProperty("TotalConsume")
    @Schema(description = "消费总额(累计的)")
    private Double totalConsume;

    /**
     * 升级所需积分
     */
    @JsonProperty("UpdateBonus")
    @Schema(description = "升级所需积分")
    private Double updateBonus;

    /**
     * 姓名
     */
    @JsonProperty("UserName")
    @Schema(description = "姓名")
    private String userName;

    /**
     * 昵称
     */
    @JsonProperty("NickName")
    @Schema(description = "昵称")
    private String nickName;

    /**
     * 会员卡二维码
     */
    @JsonProperty("QrCode")
    @Schema(description = "会员卡二维码")
    private String qrCode;

    /**
     * 外部关联编号
     */
    @JsonProperty("RefID")
    @Schema(description = "外部关联编号")
    private String refID;

    /**
     * 性别
     */
    @JsonProperty("Gender")
    @Schema(description = "性别")
    private Integer gender;

    /**
     * 邮箱
     */
    @JsonProperty("Email")
    @Schema(description = "邮箱")
    private String email;

    /**
     * 注册时间
     */
    @JsonProperty("RegisterTime")
    @Schema(description = "注册时间")
    private String registerTime;

    /**
     * 身份证件号码
     */
    @JsonProperty("IDNum")
    @Schema(description = "身份证件号码")
    private String iDNum;
}