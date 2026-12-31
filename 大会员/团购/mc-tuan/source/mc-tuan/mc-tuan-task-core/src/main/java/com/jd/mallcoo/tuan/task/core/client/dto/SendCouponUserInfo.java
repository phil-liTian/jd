package com.jd.mallcoo.tuan.task.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 用户信息实体-[多券领取接口]
 */
@Data
public class SendCouponUserInfo {

    /**
     * 事务ID【非必传】
     */
    @Schema(description = "事务ID【非必传】")
    @JsonProperty("BussinessID")
    private String bussinessID;

    /**
     * 追踪ID【必填】【不可重复】
     */
    @Schema(description = "追踪ID【必填】【不可重复】")
    @JsonProperty("TraceID")
    private String traceID;

    /**
     * 单张券订单号【目前无需业务赋值，由券中心自动生成】【全局唯一】
     */
    @Schema(description = "单张券订单号【目前无需业务赋值，由券中心自动生成】【全局唯一】")
    @JsonProperty("OrderNo")
    private String orderNo;

    /**
     * 投放ID【必填】
     */
    @Schema(description = "投放ID【必填】")
    @JsonProperty("PICMID")
    private Long pICMID;

    /**
     * 用户ID【必填】
     */
    @Schema(description = "用户ID【必填】")
    @JsonProperty("UserID")
    private Long userID;

    /**
     * 用户RefID【建议尽量填写】【比如发微信券时，填用户的微信OpenID，发支付宝券时，填用户的支付宝OpenID等】
     */
    @Schema(description = "用户RefID【建议尽量填写】【比如发微信券时，填用户的微信OpenID，发支付宝券时，填用户的支付宝OpenID等】")
    @JsonProperty("UserRefID")
    private String userRefID;

    /**
     * 用户姓名【选填】
     */
    @Schema(description = "用户姓名【选填】")
    @JsonProperty("UserName")
    private String userName;

    /**
     * 昵称【选填】
     */
    @Schema(description = "昵称【选填】")
    @JsonProperty("NickName")
    private String nickName;

    /**
     * 会员卡号【选填】
     */
    @Schema(description = "会员卡号【选填】")
    @JsonProperty("CardNo")
    private String cardNo;

    /**
     * 手机号码【选填】
     */
    @Schema(description = "手机号码【选填】")
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 券启用时间【场次券类型专用 且 必填】
     */
    @Schema(description = "券启用时间【场次券类型专用 且 必填】")
    @JsonProperty("EnableTimeC")
    private LocalDateTime enableTimeC;

    /**
     * 券过期时间【场次券类型专用 且 必填】
     */
    @Schema(description = "券过期时间【场次券类型专用 且 必填】")
    @JsonProperty("OverdueTimeC")
    private LocalDateTime overdueTimeC;

    /**
     * 券场次信息描述【场次券类型专用，选填】
     */
    @Schema(description = "券场次信息描述【场次券类型专用，选填】")
    @JsonProperty("EntranceVoucherInfo")
    private String entranceVoucherInfo;

    /**
     * 备用字段集合，多个按顺序传入【目前场次券类型专用，选填】
     */
    @Schema(description = "备用字段集合，多个按顺序传入【目前场次券类型专用，选填】")
    @JsonProperty("RemarkNodeList")
    private List<RemarkNode> remarkNodeList;
}
