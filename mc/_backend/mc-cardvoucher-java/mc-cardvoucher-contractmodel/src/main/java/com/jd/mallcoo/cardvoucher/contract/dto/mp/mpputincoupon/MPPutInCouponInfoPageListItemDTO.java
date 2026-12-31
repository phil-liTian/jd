package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 后台发券详情分页列表项
 */
@Data
@Schema(description = "后台发券详情分页列表项")
public class MPPutInCouponInfoPageListItemDTO {

    @Schema(description = "发券详情ID")
    private Long id;

    @Schema(description = "后台发券任务ID")
    private long mpPutInCouponRuleID;

    @Schema(description = "用户ID")
    private long userID;

    @Schema(description = "手机号码")
    private String phoneNumber;

    @Schema(description = "会员卡号")
    private String cardNumber;

    @Schema(description = "昵称")
    private String nickName;

    @Schema(description = "是否启用（false 表示校验失败不会发券）")
    private Boolean isEnable;

    @Schema(description = "是否已经发送")
    private Boolean isSend;

    @Schema(description = "是否成功")
    private Boolean isSuccess;

    @Schema(description = "描述（重复用户、无效用户等）")
    private String desc;

    @Schema(description = "券明细ID")
    private long cardVoucherInfoID;

    @Schema(description = "券模板ID")
    private long cardVoucherRuleID;

    @Schema(description = "排序")
    private int rank;
}
