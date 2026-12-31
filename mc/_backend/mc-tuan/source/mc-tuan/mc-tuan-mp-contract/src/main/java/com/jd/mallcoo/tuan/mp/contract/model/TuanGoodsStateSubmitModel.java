package com.jd.mallcoo.tuan.mp.contract.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

public class TuanGoodsStateSubmitModel {

    @JsonProperty("TuanID")
    private Long tuanId;

    @Schema(description = "营销规则提交状态1：已经有，2：新增，3：删除")
    @JsonProperty("State")
    private Integer state;

    public Long getTuanId() {
        return tuanId;
    }

    public void setTuanId(Long tuanId) {
        this.tuanId = tuanId;
    }

    public Integer getState() {
        return state;
    }

    public void setState(Integer state) {
        this.state = state;
    }
}