package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.util.List;

/**
 * 邀请活动模型
 */
@Data
@Schema(description = "邀请活动模型")
public class InvitingActivityModel {
    /**
     * 自增主键
     */
    @JsonProperty("ID")
    @Schema(description = "自增主键")
    private Long id;

    /**
     * 活动编码
     */
    @JsonProperty("ActivityNo")
    @Schema(description = "活动编码")
    private String activityNo;

    /**
     * 状态
     */
    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 邀请活动名称
     */
    @JsonProperty("Name")
    @Schema(description = "邀请活动名称")
    private String name;

    /**
     * 详情
     */
    @JsonProperty("InviteDetail")
    @Schema(description = "详情")
    private String inviteDetail;

    /**
     * 奖励规则
     */
    @JsonProperty("RewardRule")
    @Schema(description = "奖励规则")
    private String rewardRule;

    /**
     * 奖励说明
     */
    @JsonProperty("RewardNote")
    @Schema(description = "奖励说明")
    private String rewardNote;

    /**
     * 分享内容
     */
    @JsonProperty("ShareContent")
    @Schema(description = "分享内容")
    private ShareContentModel shareContent;

    /**
     * 开始时间
     */
    @JsonProperty("StartTime")
    @Schema(description = "开始时间")
    private String startTime;

    /**
     * 结束时间
     */
    @JsonProperty("EndTime")
    @Schema(description = "结束时间")
    private String endTime;

    /**
     * 微信分享内容
     */
    @JsonProperty("UserShareContent")
    @Schema(description = "微信分享内容")
    private ShareContentModel userShareContent;

    //region 标准邀请新增字段
    /**
     * 邀请活动 头图
     */
    @JsonProperty("Photo")
    @Schema(description = "邀请活动 头图")
    private String photo;

    /**
     * 邀请活动类型 //增加邀新企微 类型
     */
    @JsonProperty("ActivityType")
    @Schema(description = "邀请活动类型")
    private Integer activityType;

    //region 企微配置20230606
    /**
     * 企微二维码配置Id
     */
    @JsonProperty("BusinessConfigId")
    @Schema(description = "企微二维码配置Id")
    private Long businessConfigId;

    /**
     * 业务编码
     */
    @JsonProperty("BusinessCode")
    @Schema(description = "业务编码")
    private Integer businessCode;

    /**
     * 企微邀新数量是否包含本身
     */
    @JsonProperty("ItSelf")
    @Schema(description = "企微邀新数量是否包含本身")
    private Boolean itSelf;
    //endregion

    //endregion

    //region 邀请阶梯奖励规则
    /**
     * 邀请阶梯奖励规则
     */
    @JsonProperty("InviteRewardRuleList")
    @Schema(description = "邀请阶梯奖励规则")
    private List<InviteActivityRewardRuleModel> inviteRewardRuleList;
    //endregion

    /**
     * 整个活动券都已经发完了
     */
    @JsonProperty("IsOver")
    @Schema(description = "整个活动券都已经发完了")
    private Boolean isOver;
}