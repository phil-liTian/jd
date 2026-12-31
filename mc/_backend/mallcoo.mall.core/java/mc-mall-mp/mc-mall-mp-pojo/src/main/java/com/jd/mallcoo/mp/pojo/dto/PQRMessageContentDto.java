package com.jd.mallcoo.mp.pojo.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * PQRMessageContent DTO
 */
@Data
public class PQRMessageContentDto {

    @JsonProperty("Title")
    private String title;

    @JsonProperty("ImgUrl")
    private String imgUrl;

    @JsonProperty("Content")
    private String content;
}