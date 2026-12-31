package com.jd.mallcoo.tuan.mp.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.mp.core.client.dto.PlatformMallPayAccountModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 平台商场支付账号结果
 */
@Data
public class PlatformMallPayAccountResult {
    /**
     * 商场ID
     */
    @JsonProperty("MallId")
    @Schema(description = "商场ID")
    private long mallId;

    /**
     * 渠道账户明细
     */
    @JsonProperty("MallPayAccounts")
    @Schema(description = "渠道账户明细")
    private List<PlatformMallPayAccountModel> mallPayAccounts;
}
