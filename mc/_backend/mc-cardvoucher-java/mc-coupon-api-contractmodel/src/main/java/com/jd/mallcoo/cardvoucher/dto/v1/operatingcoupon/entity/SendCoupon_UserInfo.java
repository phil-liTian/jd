package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 用户信息实体-[多券领取接口]
 */
@Data
@Schema(description = "用户信息实体-[多券领取接口]")
public class SendCoupon_UserInfo {

    /**
     * 事务ID【非必传】
     */
    @JsonProperty("BussinessID")
    @Schema(description = "事务ID【非必传】")
    private String bussinessID;

    /**
     * 追踪ID【必填】【不可重复】
     */
    @JsonProperty("TraceID")
    @Schema(description = "追踪ID【必填】【不可重复】")
    private String traceID;

    /**
     * 投放ID（PutInCouponManage表ID）【与RuleNo二选一】
     */
    @JsonProperty("PICMID")
    @Schema(description = "投放ID（PutInCouponManage表ID）【与RuleNo二选一】")
    private Long picmid;

    /**
     * 第三方ID【传PICMID时不用传，传RuleNo时必传】
     */
    @JsonProperty("ThirdPartyID")
    @Schema(description = "第三方ID【传PICMID时不用传，传RuleNo时必传】")
    private String thirdPartyID;

    /**
     * 第三方名称【传PICMID时不用传，传RuleNo时必传】
     */
    @JsonProperty("ThirdPartyName")
    @Schema(description = "第三方名称【传PICMID时不用传，传RuleNo时必传】")
    private String thirdPartyName;

    /**
     * 第三方ID子项ID【传PICMID时不用传，传RuleNo时必传】
     */
    @JsonProperty("ThirdPartyItemID")
    @Schema(description = "第三方ID子项ID【传PICMID时不用传，传RuleNo时必传】")
    private String thirdPartyItemID;

    /**
     * 券模板编号【与PICMID二选一】
     */
    @JsonProperty("RuleNo")
    @Schema(description = "券模板编号【与PICMID二选一】")
    private String ruleNo;

    /**
     * 用户ID【部分业务渠道可不传，不传则券不绑定用户】
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID【部分业务渠道可不传，不传则券不绑定用户】")
    private Long userID;

    /**
     * 用户姓名【选填】
     */
    @JsonProperty("UserName")
    @Schema(description = "用户姓名【选填】")
    private String userName;

    /**
     * 昵称【选填】
     */
    @JsonProperty("NickName")
    @Schema(description = "昵称【选填】")
    private String nickName;

    /**
     * 会员卡号【选填】
     */
    @JsonProperty("CardNo")
    @Schema(description = "会员卡号【选填】")
    private String cardNo;

    /**
     * 手机号码【选填】
     */
    @JsonProperty("Mobile")
    @Schema(description = "手机号码【选填】")
    private String mobile;

    /**
     * 券启用时间【场次券类型专用 且 必填】
     */
    @JsonProperty("EnableTimeC")
    @Schema(description = "券启用时间【场次券类型专用 且 必填】")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime enableTimeC;

    /**
     * 券过期时间【场次券类型专用 且 必填】
     */
    @JsonProperty("OverdueTimeC")
    @Schema(description = "券过期时间【场次券类型专用 且 必填】")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime overdueTimeC;

    /**
     * 券场次信息描述【场次券类型专用】
     */
    @JsonProperty("EntranceVoucherInfo")
    @Schema(description = "券场次信息描述【场次券类型专用】")
    private String entranceVoucherInfo;

    /**
     * 备用字段集合，多个按顺序传入【目前场次券类型专用，选填】
     */
    @JsonProperty("RemarkNodeList")
    @Schema(description = "备用字段集合，多个按顺序传入【目前场次券类型专用，选填】")
    private List<Remark_Node> remarkNodeList;

    public SendCoupon_UserInfo() {
        remarkNodeList = new ArrayList<>();
    }
}
