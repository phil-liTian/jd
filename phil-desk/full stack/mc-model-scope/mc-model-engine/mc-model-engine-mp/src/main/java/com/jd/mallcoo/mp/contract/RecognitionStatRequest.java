package com.jd.mallcoo.mp.contract;

import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotNull;

/**
 * 识别观测查询请求
 *
 * @author mallcoo
 */
public class RecognitionStatRequest {

    /** 统计天数（7 或 30） */
    @NotNull(message = "days 不能为空")
    @Schema(description = "统计天数", required = true)
    private Integer days;

    public Integer getDays() { return days; }
    public void setDays(Integer days) { this.days = days; }
}
