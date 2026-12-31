package com.jd.mallcoo.tuan.task.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class PutInCouponEntity {

    @Schema(description = "投放ID【新增不填】【修改、删除必填】")
    @JsonProperty("ID")
    private long id;

    @Schema(description = "卡券模板ID【新增必填】【修改、删除不填】")
    @JsonProperty("CardVoucherRuleID")
    private long cardVoucherRuleId;

    @Schema(description = "卡券类型")
    @JsonProperty("Type")
    private Integer type;

    @Schema(description = "投放渠道ID 1：微信 2：活动 3：优惠 4：团购 5：抽奖 6：签到 7：猫管家发券 8：打印发券 9：后台发券、10：积分换礼、11：问卷调查、 12：开放平台、13：兑换码、14：满赠、15：礼品卡促销、16：自动化营销、17：运动云勋章、18：邀请、19：生日礼、20：升级礼 21：开卡、22：IMS主动、23：IMS自动实时、24：IMS自动定时、25：电商、26：青蛙券、27： 社群-圈子、28： IMS主动(集团) 29：IMS自动实时(集团)、30： IMS自动定时(集团)、31： 满赠(集团)、32：套餐大礼包、33：定制扫码积分")
    @JsonProperty("PutInChannelID")
    private long putInChannelId;

    @Schema(description = "新增时传投放库存，修改的时候传修改库存量（+为加，-为减），删除的时候不需要传入")
    @JsonProperty("StoreCount")
    private int storeCount;

    @Schema(description = "每人最多领取数量（输入数字正整数）")
    @JsonProperty("EPMaxGet")
    private int epMaxGet;

    @Schema(description = "是否开启每人无限领取")
    @JsonProperty("IsEPMaxGetInfinite")
    private boolean isEpMaxGetInfinite;

    @Schema(description = "每日最多领取数量（输入数字正整数）")
    @JsonProperty("EDMaxGet")
    private int edMaxGet;

    @Schema(description = "是否开启每日无限领取")
    @JsonProperty("IsEDMaxGetInfinite")
    private boolean isEdMaxGetInfinite;

    @Schema(description = "每人每日最多领取数量（输入数字正整数）")
    @JsonProperty("EPEDMaxGet")
    private int epedMaxGet;

    @Schema(description = "是否开启每人每日无限领取")
    @JsonProperty("IsEPEDMaxGetInfinite")
    private Boolean isEpedMaxGetInfinite;

    @Schema(description = "第三方ID【各个子系统唯一ID】")
    @JsonProperty("ThirdPartyID")
    private Object thirdPartyId;

    @Schema(description = "第三方名称")
    @JsonProperty("ThirdPartyName")
    private String thirdPartyName;

    @Schema(description = "第三方ID子项ID(比如优惠的奖励计划ID)")
    @JsonProperty("ThirdPartyItemID")
    private Object thirdPartyItemId;

    public PutInCouponEntity() {
        this.isEdMaxGetInfinite = false;
        this.isEpMaxGetInfinite = false;
    }
}