package com.jd.mallcoo.tuan.mp.contract.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

@Schema(description = "会员卡类型对象DTO")
public class MallCardTypeObj {

    @Schema(description = "ID")
    @JsonProperty("Id")
    private long id;

    @Schema(description = "名称")
    @JsonProperty("Name")
    private String name;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}