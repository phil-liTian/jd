package com.jd.mallcoo.tuan.service.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class GetUserBatchModel {

    /**
     * 参数类型 1：用户ID，2：手机号，3：会员卡号，4：会员ID，5：ApliUID，6：WXOpenID，7：MiniOpenID
     */
    @JsonProperty("ParaType")
    @Schema(description = "参数类型 1：用户ID，2：手机号，3：会员卡号，4：会员ID，5：ApliUID，6：WXOpenID，7：MiniOpenID")
    private Integer paraType;

    /**
     * 参数值
     */
    @JsonProperty("ParaValue")
    @Schema(description = "参数值")
    private String paraValue;

    /**
     * 参数唯一识别码
     */
    @JsonProperty("RefID")
    @Schema(description = "参数唯一识别码")
    private String refID;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;
}
