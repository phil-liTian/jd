package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2;

import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.v2.SmallTicketQrCodeDTOV2;
import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.v2.SmallTicketQrCodeInfoDTOV2;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 下载二维码页面V2响应
 * 小驼峰命名，无 PascalCase @JsonProperty
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Schema(description = "下载二维码页面V2响应")
public class DownLoadViewV2Response {

    @Schema(description = "小票二维码")
    private SmallTicketQrCodeDTOV2 ticketEntity;

    @Schema(description = "是否需要设置模板")
    private Boolean needTemplate;

    @Schema(description = "消息")
    private String message;

    @Schema(description = "是否存在已生成的二维码")
    private Boolean canDownloadAll;

    @Schema(description = "是否存在未生成过PDF的二维码")
    private Boolean canDownloadUndownloaded;

    @Schema(description = "小票二维码信息列表")
    private List<SmallTicketQrCodeInfoDTOV2> ticketInfoList;
}
