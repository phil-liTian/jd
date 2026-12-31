package com.jd.mallcoo.cardvoucher.contract.dto.api.catmanager;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 确认发券入参数
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "确认发券入参数")
public class CatGrantCouponParam extends BaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 冻结表
     */
    @JsonProperty("ID")
    @Schema(description = "冻结表")
    private Long id;

    /**
     * 是否是商场用户:默认是
     */
    @JsonProperty("IsSPMallUser")
    @Schema(description = "是否是商场用户:默认是")
    private Boolean isSPMallUser;

    /**
     * 商家名称(商家用户时传递)
     */
    @JsonProperty("ShopName")
    @Schema(description = "商家名称(商家用户时传递)")
    private String shopName;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 昵称
     */
    @JsonProperty("NickName")
    @Schema(description = "昵称")
    private String nickName;

    /**
     * 会员卡号
     */
    @JsonProperty("CardNumber")
    @Schema(description = "会员卡号")
    private String cardNumber;

    /**
     * 会员手机号
     */
    @JsonProperty("PhoneNumber")
    @Schema(description = "会员手机号")
    private String phoneNumber;

    /**
     * 操作人ID
     */
    @JsonProperty("OperatorID")
    @Schema(description = "操作人ID")
    private Long operatorID;

    /**
     * 操作人名称
     */
    @JsonProperty("OperatorName")
    @Schema(description = "操作人名称")
    private String operatorName;

    /**
     * 标识
     */
    @JsonProperty("GUID")
    @Schema(description = "标识")
    private String guid;

    /**
     * 构造函数
     */
    public CatGrantCouponParam() {
        this.isSPMallUser = true;
    }
}
