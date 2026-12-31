package com.jd.mallcoo.mp.pojo.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * PQRTemplateParam DTO
 */
@Data
public class PQRTemplateParamDto {

    @JsonProperty("Key")
    private String key;

    @JsonProperty("Name")
    private String name;

    @JsonProperty("Value")
    private String value;

    @JsonProperty("Color")
    private String color;
}