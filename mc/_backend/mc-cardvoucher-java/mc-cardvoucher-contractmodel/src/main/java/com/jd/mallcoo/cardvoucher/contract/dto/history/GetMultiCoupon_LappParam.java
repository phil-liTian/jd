package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.util.Dictionary;
import java.util.List;

/**
 * 多券领取接口【C端接口】
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "多券领取接口【C端接口】")
public class GetMultiCoupon_LappParam extends BaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     */
    @JsonProperty("mallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 投放券模板ID集合
     */
    @JsonProperty("picmIDList")
    @Schema(description = "投放券模板ID集合")
    private List<Long> picmIDList;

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
     * 事务ID【非必传】
     */
    @JsonProperty("bussinessID")
    @Schema(description = "事务ID【非必传】")
    private String bussinessID;

    /**
     * 是否启用追踪ID[一旦启用请使用【PicmIDAndTraceID】字段，【picmIDList】字段将要失效]
     */
    @JsonProperty("IsTraceID")
    @Schema(description = "是否启用追踪ID[一旦启用请使用【PicmIDAndTraceID】字段，【picmIDList】字段将要失效]")
    private Boolean isTraceID;

    /**
     * Key:追踪ID + Value：投放ID
     */
    @JsonProperty("PicmIDAndTraceID")
    @Schema(description = "Key:追踪ID + Value：投放ID")
    private Dictionary<String, Long> picmIDAndTraceID;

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
    public GetMultiCoupon_LappParam() {
        this.isTraceID = false;
        this.bussinessID = null;
        this.picmIDAndTraceID = new java.util.Hashtable<>();
    }
}
