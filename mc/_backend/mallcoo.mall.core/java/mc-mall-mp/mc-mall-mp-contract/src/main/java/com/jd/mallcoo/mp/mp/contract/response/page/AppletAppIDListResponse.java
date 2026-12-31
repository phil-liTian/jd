package com.jd.mallcoo.mp.mp.contract.response.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.mp.contract.dto.page.AppletViewModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 小程序AppID列表响应DTO
 */
@Data
@Schema(description = "小程序AppID列表响应")
public class AppletAppIDListResponse {
    
    @Schema(description = "小程序列表")
    @JsonProperty("AppletList")
    private List<AppletViewModel> appletList;

    @JsonProperty("BindAppIdList")
    @Schema(description = "绑定的AppID列表")
    private List<String> bindAppIdList;
}
