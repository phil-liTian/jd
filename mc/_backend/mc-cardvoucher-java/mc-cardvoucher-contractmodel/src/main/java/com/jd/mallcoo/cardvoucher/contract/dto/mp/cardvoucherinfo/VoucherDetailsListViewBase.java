package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 券明细列表查询实体基类
 */
@Data
@Schema(description = "券明细列表查询实体基类")
public class VoucherDetailsListViewBase {

    /**
     * 卡券ID
     */
    @JsonProperty("ID")
    @Schema(description = "卡券ID")
    private long id;

    /**
     * 商场券模板编号
     */
    @JsonProperty("RuleNO")
    @Schema(description = "商场券模板编号")
    private String ruleNO;

    /**
     * 商场券模板ID
     */
    @JsonProperty("CardVoucherRuleID")
    @Schema(description = "商场券模板ID")
    private long cardVoucherRuleID;

    /**
     * 集团券模板编号
     */
    @JsonProperty("GroupRuleNo")
    @Schema(description = "集团券模板编号")
    private String groupRuleNo;

    /**
     * 集团券模板ID
     */
    @JsonProperty("GroupRuleID")
    @Schema(description = "集团券模板ID")
    private long groupRuleID;

    /**
     * 卡券类型
     *
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    /**
     * 卡券名称
     */
    @JsonProperty("Name")
    @Schema(description = "卡券名称")
    private String name;

    /**
     * 渠道ID集合【渠道分类】
     */
    @JsonProperty("PutInChannelIDs")
    @Schema(description = "渠道ID集合【渠道分类】")
    private List<Long> putInChannelIDs;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private long mallID;

    /**
     * 集团ID
     */
    @JsonProperty("GroupID")
    @Schema(description = "集团ID")
    private long groupID;

    /**
     * 商户ID
     */
    @JsonProperty("ShopID")
    @Schema(description = "商户ID")
    private long shopID;

    /**
     * 昵称
     */
    @JsonProperty("NickName")
    @Schema(description = "昵称")
    private String nickName;

    /**
     * 手机号码
     */
    @JsonProperty("Mobile")
    @Schema(description = "手机号码")
    private String mobile;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private long userID;

    /**
     * 创建时间开始（发券时间）
     */
    @JsonProperty("CreateTimeBegin")
    @Schema(description = "创建时间开始（发券时间）")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime createTimeBegin;

    /**
     * 创建时间结束（发券时间）
     */
    @JsonProperty("CreateTimeEnd")
    @Schema(description = "创建时间结束（发券时间）")
//    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime createTimeEnd;

    /**
     * 核销时间开始
     */
    @JsonProperty("OperatorTimeBegin")
    @Schema(description = "核销时间开始")
//    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime operatorTimeBegin;

    /**
     * 核销时间结束
     */
    @JsonProperty("OperatorTimeEnd")
    @Schema(description = "核销时间结束")
//    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime operatorTimeEnd;

    /**
     * 删除时间开始
     */
    @JsonProperty("DelTimeBegin")
    @Schema(description = "删除时间开始")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime delTimeBegin;

    /**
     * 删除时间结束
     */
    @JsonProperty("DelTimeEnd")
    @Schema(description = "删除时间结束")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime delTimeEnd;

    /**
     * 过期时间开始
     */
    @JsonProperty("OverdueTimeBegin")
    @Schema(description = "过期时间开始")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime overdueTimeBegin;

    /**
     * 过期时间结束
     */
    @JsonProperty("OverdueTimeEnd")
    @Schema(description = "过期时间结束")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime overdueTimeEnd;

    /**
     * 验证码
     */
    @JsonProperty("VCode")
    @Schema(description = "验证码")
    private String vCode;

    /**
     * 使用状态（单券状态）
     *
     * <p>枚举类型: UseCouponState</p>
     */
    @JsonProperty("UseState")
    @Schema(description = "使用状态（单券状态）")
    private int useState;

    /**
     * 状态
     *
     * <p>枚举类型: State</p>
     */
    @JsonProperty("State")
    @Schema(description = "状态")
    private int state;

    /**
     * 领取状态
     *
     * <p>枚举类型: ReceiveState</p>
     */
    @JsonProperty("ReceiveState")
    @Schema(description = "领取状态")
    private int receiveState;

    /**
     * 领取时间开始
     */
    @JsonProperty("ReceiveTimeBegin")
    @Schema(description = "领取时间开始")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime receiveTimeBegin;

    /**
     * 领取时间结束
     */
    @JsonProperty("ReceiveTimeEnd")
    @Schema(description = "领取时间结束")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime receiveTimeEnd;

    /**
     * 追踪ID【四级渠道ID】集合
     */
    @JsonProperty("TraceIDs")
    @Schema(description = "追踪ID【四级渠道ID】集合")
    private List<String> traceIDs;

    /**
     * 事务ID【三级渠道ID】集合
     */
    @JsonProperty("BussinessIDs")
    @Schema(description = "事务ID【三级渠道ID】集合")
    private List<String> bussinessIDs;

    /**
     * 第三方ID【一级渠道ID】集合
     */
    @JsonProperty("ThirdPartyIDs")
    @Schema(description = "第三方ID【一级渠道ID】集合")
    private List<String> thirdPartyIDs;

    /**
     * 第三方名称【一级渠道名称】
     */
    @JsonProperty("ThirdPartyName")
    @Schema(description = "第三方名称【一级渠道名称】")
    private String thirdPartyName;

    /**
     * 第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】集合
     */
    @JsonProperty("ThirdPartyItemIDs")
    @Schema(description = "第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】集合")
    private List<String> thirdPartyItemIDs;

    /**
     * 操作对象【核销人】
     */
    @JsonProperty("OperatorName")
    @Schema(description = "操作对象【核销人】")
    private String operatorName;

    /**
     * 券渠道（猫酷券、微信券、……）
     */
    @JsonProperty("PlatformType")
    @Schema(description = "券渠道（猫酷券、微信券、……）")
    private int platformType;

    /**
     * 核销方
     *
     * <p>枚举类型: VerificationType</p>
     */
    @JsonProperty("Verification")
    @Schema(description = "核销方")
    private int verification;

    /**
     * 生效时间【开始】
     */
    @JsonProperty("EnableTimeBegin")
    @Schema(description = "生效时间【开始】")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime enableTimeBegin;

    /**
     * 生效时间【结束】
     */
    @JsonProperty("EnableTimeEnd")
    @Schema(description = "生效时间【结束】")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime enableTimeEnd;

    /**
     * 核销业务
     *
     * <p>枚举类型: CouponChangeChannelV2</p>
     */
    @JsonProperty("VerificationSource")
    @Schema(description = "核销业务")
    private int verificationSource;

    /**
     * 核销对象集合（核销 商场ID 或 商户ID）
     */
    @JsonProperty("OperatorMallOrShopIDList")
    @Schema(description = "核销对象集合（核销 商场ID 或 商户ID）")
    private List<Long> operatorMallOrShopIDList;

    /**
     * 适用商场ID集合
     */
    @JsonProperty("JoinMallIDList")
    @Schema(description = "适用商场ID集合")
    private List<Long> joinMallIDList;

    /**
     * 发券商场ID集合
     */
    @JsonProperty("SendMallIDList")
    @Schema(description = "发券商场ID集合")
    private List<Long> sendMallIDList;

    /**
     * 核销商场ID集合
     */
    @JsonProperty("OperatorMallIDIDList")
    @Schema(description = "核销商场ID集合")
    private List<Long> operatorMallIDIDList;

    /**
     * 券投放主体类型
     *
     * <p>枚举类型: PutInLevelType</p>
     */
    @JsonProperty("PutInLevelType")
    @Schema(description = "券投放主体类型")
    private int putInLevelType;

    /**
     * 当前后台层级
     *
     * <p>枚举类型: MPLevelType</p>
     */
    @JsonProperty("MPLevelType")
    @Schema(description = "当前后台层级")
    private int mpLevelType;

    /**
     * 所属方类别（查询用）
     *
     * <p>枚举类型: BlevelType</p>
     */
    @JsonProperty("BlevelType")
    @Schema(description = "所属方类别（查询用）")
    private int blevelType;

    /**
     * 是否支持转赠（null：全部，true：支持，false：不支持）
     */
    @JsonProperty("IsDonation")
    @Schema(description = "是否支持转赠（null：全部，true：支持，false：不支持）")
    private Boolean isDonation;

    /**
     * 组合搜索
     */
    @JsonProperty("Combination")
    @Schema(description = "组合搜索")
    private String combination;

    /**
     * 显示条数
     */
    @JsonProperty("PageSize")
    @Schema(description = "显示条数")
    private int pageSize;

    /**
     * 当前页码
     */
    @JsonProperty("PageIndex")
    @Schema(description = "当前页码")
    private int pageIndex;

}
