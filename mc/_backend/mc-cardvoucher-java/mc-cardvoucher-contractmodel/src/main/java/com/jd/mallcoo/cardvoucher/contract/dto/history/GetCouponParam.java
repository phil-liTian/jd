package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 领券接口参数
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "领券接口参数")
public class GetCouponParam extends BaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     */
    @JsonProperty("mallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 投放券模板ID
     */
    @JsonProperty("picmID")
    @Schema(description = "投放券模板ID")
    private Long picmID;

    /**
     * 用户ID
     */
    @JsonProperty("userID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 用户姓名
     */
    @JsonProperty("userName")
    @Schema(description = "用户姓名")
    private String userName;

    /**
     * 昵称
     */
    @JsonProperty("nickName")
    @Schema(description = "昵称")
    private String nickName;

    /**
     * 会员卡号
     */
    @JsonProperty("cardNo")
    @Schema(description = "会员卡号")
    private String cardNo;

    /**
     * 手机号码
     */
    @JsonProperty("mobile")
    @Schema(description = "手机号码")
    private String mobile;

    /**
     * 领取平台类型
     *
     * <p>枚举类型: OPType</p>
     */
    @JsonProperty("getType")
    @Schema(description = "领取平台类型")
    private Integer getType;

    /**
     * 领取状态
     *
     * <p>枚举类型: ReceiveState</p>
     */
    @JsonProperty("receiveState")
    @Schema(description = "领取状态")
    private Integer receiveState;

    /**
     * 追踪ID【非必传】
     */
    @JsonProperty("traceID")
    @Schema(description = "追踪ID【非必传】")
    private String traceID;

    /**
     * 事务ID【非必传】
     */
    @JsonProperty("bussinessID")
    @Schema(description = "事务ID【非必传】")
    private String bussinessID;

    /**
     * 券变更渠道
     *
     * <p>枚举类型: CouponChangeChannel</p>
     */
    @JsonProperty("ChangeChannel")
    @Schema(description = "券变更渠道")
    private Integer changeChannel;

    /**
     * 默认构造函数
     */
    public GetCouponParam() {
        this.traceID = null;
    }
}
