package com.jd.mallcoo.service.contract;

import io.swagger.v3.oas.annotations.media.Schema;

import java.util.Map;

/**
 * 识别响应（fields 以 out_field 为 key）
 *
 * @author mallcoo
 */
public class InferenceResponse {

    /** 识别结果，key 为 out_field */
    @Schema(description = "识别结果")
    private Map<String, FieldResult> fields;

    /** 整笔识别状态（RecognitionStatusEnum 码：1=SUCCESS/2=PARTIAL/3=FAILED） */
    @Schema(description = "整笔识别状态 1-成功 2-部分成功 3-失败")
    private Integer status;

    public Map<String, FieldResult> getFields() {
        return fields;
    }

    public void setFields(Map<String, FieldResult> fields) {
        this.fields = fields;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}