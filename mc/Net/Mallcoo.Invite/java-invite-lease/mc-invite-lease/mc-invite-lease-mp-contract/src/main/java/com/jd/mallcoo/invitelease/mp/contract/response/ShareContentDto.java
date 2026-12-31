package com.jd.mallcoo.invitelease.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 分享内容DTO
 * @author mallcoo
 */
@Schema(description = "分享内容DTO")
public class ShareContentDto extends BaseDTO {

    @Schema(description = "标题")
    @JsonProperty("Title")
    private String title;

    @Schema(description = "描述")
    @JsonProperty("Desc")
    private String desc;

    @Schema(description = "海报")
    @JsonProperty("Poster")
    private String poster;

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getPoster() {
        return poster;
    }

    public void setPoster(String poster) {
        this.poster = poster;
    }
}