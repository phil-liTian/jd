package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2;

import com.jd.mallcoo.mp.mp.contract.dto.InterfaceDataModelV2;
import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.v2.SmallTicketQrCodeDTOV2;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 小票修改页面V2响应
 * 小驼峰命名，无 PascalCase @JsonProperty
 * 对应 C#: Mc.Mall.MP.WebSite.Areas.PQR.Controllers.PQRTCodeController.TicketModify
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Schema(description = "小票修改页面V2响应")
public class TicketModifyV2Response {

    @Schema(description = "小票二维码（含投放点列表 pointList）")
    private SmallTicketQrCodeDTOV2 smallTicketModel;

    @Schema(description = "抽奖模型")
    private InterfaceDataModelV2 lotteryM;

    @Schema(description = "小程序列表")
    private List<WxMiniAppModelV2> weAppData;

    @Schema(description = "投放列表（领券页面用）")
    private List<PutInCouponManageDTOV2> putList;

    @Schema(description = "卡券规则（领券页面用）")
    private CardRuleDTOV2 cardRule;
}
