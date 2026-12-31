package com.jd.mallcoo.open.api.web.model.customization.bi;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

import javax.validation.constraints.NotBlank;

/**
 * 复星BI接口请求参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class FXBIRequestParam {
    /**
     * 开始日期
     */
    @NotBlank(message = "开始日期不能为空")
    @JsonProperty("StartDate")
    private String startDate;

    /**
     * 结束日期
     */
    @NotBlank(message = "结束日期不能为空")
    @JsonProperty("EndDate")
    private String endDate;

    /**
     * 日期类型
     */
    @NotBlank(message = "日期类型不能为空")
    @JsonProperty("DateType")
    private String dateType;
}
