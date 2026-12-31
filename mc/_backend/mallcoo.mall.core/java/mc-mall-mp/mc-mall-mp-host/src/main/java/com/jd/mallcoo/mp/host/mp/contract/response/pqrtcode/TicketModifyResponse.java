package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.client.coupon.dto.response.PutInModel;
import com.jd.mallcoo.mp.common.client.liteapp.dto.response.WxMiniAppModel;
import com.jd.mallcoo.mp.mp.contract.dto.InterfaceDataModel;
import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.DeliveryPointDTO;
import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.SmallTicketQrCodeDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 小票修改页面响应
 * 
 * @author mallcoo
 * @since 2026-03-22
 */
@Data
@Schema(description = "小票修改页面响应")
public class TicketModifyResponse {

    @Schema(description = "小票二维码")
    @JsonProperty("SmallTicketModel")
    private SmallTicketQrCodeDTO smallTicketModel;

    @Schema(description = "投放点列表")
    @JsonProperty("DeliveryPointList")
    private List<DeliveryPointDTO> deliveryPointList;

    @Schema(description = "抽奖模型")
    @JsonProperty("LotteryM")
    private InterfaceDataModel lotteryM;

    @Schema(description = "小程序列表")
    @JsonProperty("WeAppData")
    private List<WxMiniAppModel> weAppData;

    @JsonProperty("CouponPutInModel")
    private PutInModel couponPutInModel;

    @Schema(description = "投放列表（领券页面用）")
    @JsonProperty("putList")
    private List<PutInCouponManageDTO> putList;

    @Schema(description = "卡券规则（领券页面用）")
    @JsonProperty("cardRule")
    private CardRuleDTO cardRule;

}
