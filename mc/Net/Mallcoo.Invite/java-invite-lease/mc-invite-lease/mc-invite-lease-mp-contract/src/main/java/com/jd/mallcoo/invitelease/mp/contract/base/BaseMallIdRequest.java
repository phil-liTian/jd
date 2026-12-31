package com.jd.mallcoo.invitelease.mp.contract.base;

import com.fasterxml.jackson.annotation.JsonIgnore;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

 /**
  * 含有商场id的请求基类
  */
@Schema(description = "含有商场id的请求基类")
public class BaseMallIdRequest {

    /**
     * 商场ID（Java属性名，用于内部访问）
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallId;

    /**
     * 商场ID（GET请求Query参数绑定用，与mallId互为赋值）
     */
    @JsonIgnore
    @Schema(hidden = true)
    private Long MallID;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
        if (mallId != null && mallId != 0) {
            this.MallID = mallId;
        }
    }

    public Long getMallID() {
        return MallID;
    }

    public void setMallID(Long MallID) {
        this.MallID = MallID;
        if (MallID != null && MallID != 0) {
            this.mallId = MallID;
        }
    }
}