package com.jd.mallcoo.open.api.web.model.mall;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;

/**
 * 商场申请工单参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class MallApplicationParam {
    /**
     * 商场名称
     */
    @NotBlank(message = "商场名称不能为空")
    @JsonProperty("MallName")
    private String mallName;

    /**
     * 私有CRM商场ID
     */
    @NotNull(message = "私有CRM商场ID不能为空")
    @JsonProperty("PrivateCRMMallID")
    private Long privateCRMMallID;

    /**
     * 主商场ID
     */
    @NotBlank(message = "主商场ID不能为空")
    @JsonProperty("MainMallID")
    private String mainMallID;
}
