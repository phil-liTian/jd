package com.jd.mallcoo.cardvoucher.contract.dto.mp.donation;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.OrgNodeType;
import com.jd.mallcoo.cardvoucher.enums.Basic.PlatformType;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.Info.DonationState;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 券转赠记录页面 列表返回结果Model
 */
@Data
public class DonationPageListModel {

    /**
     * 主键ID
     */
    @JsonProperty("ID")
    @Schema(description = "主键ID")
    private Long id;

    /**
     * 券模板ID
     */
    @JsonProperty("CVRID")
    @Schema(description = "券模板ID")
    private Long cvrid;

    /**
     * 券模板编号
     */
    @JsonProperty("CVRNo")
    @Schema(description = "券模板编号")
    private String cvrNo;

    /**
     * 券ID
     */
    @JsonProperty("CVIID")
    @Schema(description = "券ID")
    private Long cviid;

    /**
     * 券名称
     */
    @JsonProperty("CVIName")
    @Schema(description = "券名称")
    private String cviName;

    /**
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 卡券类型
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private int type;

    /**
     * 卡券类型
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("TypeDesc")
    @Schema(description = "卡券类型描述")
    private String typeDesc;

    /**
     * 使用状态（单券状态）
     * <p>枚举类型: UseCouponState</p>
     */
    @JsonProperty("UseState")
    @Schema(description = "使用状态（单券状态）")
    private int useState;

    /**
     * 使用状态（单券状态）
     * <p>枚举类型: UseCouponState</p>
     */
    @JsonProperty("UseStateDesc")
    @Schema(description = "使用状态（单券状态）")
    private String useStateDesc;

    /**
     * 转赠标识号（全表唯一）
     */
    @JsonProperty("DonationNo")
    @Schema(description = "转赠标识号（全表唯一）")
    private String donationNo;

    /**
     * 赠与人UID
     */
    @JsonProperty("BestowUserID")
    @Schema(description = "赠与人UID")
    private Long bestowUserID;

    /**
     * 赠与人手机号
     */
    @JsonProperty("BestowMobile")
    @Schema(description = "赠与人手机号")
    private String bestowMobile;

    /**
     * 受赠人UID
     */
    @JsonProperty("AcceptUserID")
    @Schema(description = "受赠人UID")
    private Long acceptUserID;

    /**
     * 受赠人手机号
     */
    @JsonProperty("AcceptMobile")
    @Schema(description = "受赠人手机号")
    private String acceptMobile;

    /**
     * 受赠领取时间
     */
    @JsonProperty("AcceptTime")
    @Schema(description = "受赠领取时间")
    private LocalDateTime acceptTime;

    /**
     * 转赠状态
     * <p>枚举类型: DonationState</p>
     */
    @JsonProperty("DonationState")
    @Schema(description = "转赠状态")
    private Integer donationState;

    /**
     * 转赠状态
     * <p>枚举类型: DonationState</p>
     */
    @JsonProperty("DonationStateDesc")
    @Schema(description = "转赠状态")
    private String donationStateDesc;

    /**
     * 券平台类别（1：猫酷券）
     */
    @JsonProperty("PlatformType")
    @Schema(description = "券平台类别（1：猫酷券）")
    private int platformType;


    /**
     * 券平台类别（1：猫酷券）
     */
    @JsonProperty("PlatformTypeDesc")
    @Schema(description = "券平台类别（1：猫酷券）")
    private String platformTypeDesc;

    /**
     * 赠与发起时间
     */
    @JsonProperty("CreateTime")
    @Schema(description = "赠与发起时间")
    private LocalDateTime createTime;

    /**
     * 发券时间
     */
    @JsonProperty("IssueTime")
    @Schema(description = "发券时间")
    private LocalDateTime issueTime;

    /**
     * 券发放方类型
     */
    @JsonProperty("SendNodeType")
    @Schema(description = "券发放方类型")
    private Integer sendNodeType;

    /**
     * 券发放方类型描述
     */
    @JsonProperty("SendNodeTypeDesc")
    @Schema(description = "券发放方类型描述")
    private String sendNodeTypeDesc;

    /**
     * 发放方
     */
    @JsonProperty("SendNodeName")
    @Schema(description = "发放方")
    private String sendNodeName;

    /**
     * 发放业务枚举值
     */
    @JsonProperty("SendChannel")
    @Schema(description = "发放业务枚举值")
    private Integer sendChannel;

    /**
     * 发放业务描述
     */
    @JsonProperty("SendBusinessDesc")
    @Schema(description = "发放业务描述")
    private String sendBusinessDesc;

    /**
     * 发放业务一级渠道ID
     */
    @JsonProperty("ThirdPartyChannelID1")
    @Schema(description = "发放业务一级渠道ID")
    private String thirdPartyChannelID1;

    /**
     * 发放业务二级渠道ID
     */
    @JsonProperty("ThirdPartyChannelID2")
    @Schema(description = "发放业务二级渠道ID")
    private String thirdPartyChannelID2;

    /**
     * 发放业务三级渠道ID
     */
    @JsonProperty("ThirdPartyChannelID3")
    @Schema(description = "发放业务三级渠道ID")
    private String thirdPartyChannelID3;

    /**
     * 发放业务四级渠道ID
     */
    @JsonProperty("ThirdPartyChannelID4")
    @Schema(description = "发放业务四级渠道ID")
    private String thirdPartyChannelID4;


    public String getTypeDesc() {
        CardVoucherType enumType = CommonEnum.getEnum(this.type, CardVoucherType.class);
        if(enumType!=null){
            return enumType.getDesc();
        }
        return typeDesc;
    }

    public void setTypeDesc(String typeDesc) {
        this.typeDesc = typeDesc;
    }

    public String getUseStateDesc() {
        UseCouponState enumType = CommonEnum.getEnum(this.useState, UseCouponState.class);
        if(enumType!=null){
            return enumType.getDesc();
        }
        return useStateDesc;
    }

    public void setUseStateDesc(String useStateDesc) {
        this.useStateDesc = useStateDesc;
    }

    public String getDonationStateDesc() {
        DonationState enumType = CommonEnum.getEnum(this.donationState, DonationState.class);
        if(enumType!=null){
            return enumType.getDesc();
        }
        return donationStateDesc;
    }

    public void setDonationStateDesc(String donationStateDesc) {
        this.donationStateDesc = donationStateDesc;
    }

    public String getPlatformTypeDesc() {
        PlatformType enumType = CommonEnum.getEnum(this.platformType, PlatformType.class);
        if(enumType!=null){
            return enumType.getDesc();
        }
        return platformTypeDesc;
    }

    public void setPlatformTypeDesc(String platformTypeDesc) {
        this.platformTypeDesc = platformTypeDesc;
    }

    public String getSendNodeTypeDesc() {
        if (sendNodeType == null) {
            return sendNodeTypeDesc;
        }
        OrgNodeType enumType = CommonEnum.getEnum(sendNodeType, OrgNodeType.class);
        if (enumType != null) {
            return enumType.getDesc();
        }
        return sendNodeTypeDesc;
    }

    public void setSendNodeTypeDesc(String sendNodeTypeDesc) {
        this.sendNodeTypeDesc = sendNodeTypeDesc;
    }

    public String getSendBusinessDesc() {
        if (sendChannel == null) {
            return sendBusinessDesc;
        }
        CouponChangeChannelV2 enumType = CommonEnum.getEnum(sendChannel, CouponChangeChannelV2.class);
        if (enumType != null) {
            return enumType.getDesc();
        }
        return sendBusinessDesc;
    }

    public void setSendBusinessDesc(String sendBusinessDesc) {
        this.sendBusinessDesc = sendBusinessDesc;
    }

}
//
///**
// * 券转赠记录页面 列表项Model
// */
//@Data
//class DonationPageListItemModel {
//
//    /**
//     * 主键ID
//     */
//    @JsonProperty("ID")
//    @Schema(description = "主键ID")
//    private String id;
//
//    /**
//     * 商场ID
//     */
//    @JsonProperty("MallID")
//    @Schema(description = "商场ID")
//    private Long mallID;
//
//    /**
//     * 券模板ID
//     */
//    @JsonProperty("CVRID")
//    @Schema(description = "券模板ID")
//    private Long cvrid;
//
//    /**
//     * 券模板编号
//     */
//    @JsonProperty("CVRNo")
//    @Schema(description = "券模板编号")
//    private String cvrNo;
//
//    /**
//     * 券ID
//     */
//    @JsonProperty("CVIID")
//    @Schema(description = "券ID")
//    private Long cviid;
//
//    /**
//     * 券名称
//     */
//    @JsonProperty("CVIName")
//    @Schema(description = "券名称")
//    private String cviName;
//
//    /**
//     * 券码
//     */
//    @JsonProperty("VCode")
//    @Schema(description = "券码")
//    private String vCode;
//
//    /**
//     * 卡券类型
//     * <p>枚举类型: CardVoucherType</p>
//     */
//    @JsonProperty("Type")
//    @Schema(description = "卡券类型")
//    private Integer type;
//
//    /**
//     * 使用状态（单券状态）
//     * <p>枚举类型: UseCouponState</p>
//     */
//    @JsonProperty("UseState")
//    @Schema(description = "使用状态（单券状态）")
//    private Integer useState;
//
//    /**
//     * 转赠标识号（全表唯一）
//     */
//    @JsonProperty("DonationNo")
//    @Schema(description = "转赠标识号（全表唯一）")
//    private String donationNo;
//
//    /**
//     * 赠与人UID
//     */
//    @JsonProperty("BestowUserID")
//    @Schema(description = "赠与人UID")
//    private Long bestowUserID;
//
//    /**
//     * 赠与人手机号
//     */
//    @JsonProperty("BestowMobile")
//    @Schema(description = "赠与人手机号")
//    private String bestowMobile;
//
//    /**
//     * 受赠人UID
//     */
//    @JsonProperty("AcceptUserID")
//    @Schema(description = "受赠人UID")
//    private Long acceptUserID;
//
//    /**
//     * 受赠人手机号
//     */
//    @JsonProperty("AcceptMobile")
//    @Schema(description = "受赠人手机号")
//    private String acceptMobile;
//
//    /**
//     * 受赠领取时间
//     */
//    @JsonProperty("AcceptTime")
//    @Schema(description = "受赠领取时间")
//    private LocalDateTime acceptTime;
//
//    /**
//     * 转赠状态
//     * <p>枚举类型: DonationState</p>
//     */
//    @JsonProperty("DonationState")
//    @Schema(description = "转赠状态")
//    private Integer donationState;
//
//    /**
//     * 券平台类别（1：猫酷券）
//     */
//    @JsonProperty("PlatformType")
//    @Schema(description = "券平台类别（1：猫酷券）")
//    private Integer platformType;
//
//    /**
//     * 券所属层级
//     * <p>枚举类型: LevelType</p>
//     */
//    @JsonProperty("LevelType")
//    @Schema(description = "券所属层级")
//    private Integer levelType;
//
//    /**
//     * 创建时间
//     */
//    @JsonProperty("CreateTime")
//    @Schema(description = "创建时间")
//    private LocalDateTime createTime;
//}
