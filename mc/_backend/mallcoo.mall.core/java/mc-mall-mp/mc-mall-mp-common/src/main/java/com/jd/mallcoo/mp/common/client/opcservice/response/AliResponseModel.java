package com.jd.mallcoo.mp.common.client.opcservice.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * AliResponseModel
 */
@Data
@Accessors(chain = true)
public class AliResponseModel {

    /** Body */
    private String body;

    /** Origin Post */
    private String originPost;

    /** Ali Code */
    @JsonProperty("am")
    private Integer aliCode;

}