package com.jd.mallcoo.mp.pojo.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.List;

/**
 * PQRTemplateMessage DTO
 */
@Data
public class PQRTemplateMessageDto {

    @JsonProperty("TemplateID")
    private String templateID;

    @JsonProperty("Title")
    private String title;

    @JsonProperty("Demo")
    private String demo;

    @JsonProperty("PQRTemplateParamList")
    private List<PQRTemplateParamDto> pqrTemplateParamList;
}