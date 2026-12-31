package com.jd.mallcoo.tuan.service.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

@Schema(description = "企微配置查询实体DTO")
public class EnterpriseConfigQueryModel {

    @Schema(description = "商场Id")
    @JsonProperty("MallID")
    private long mallId;

    @Schema(description = "名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "状态")
    @JsonProperty("Status")
    private String status;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }
}