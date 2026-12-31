package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 照片DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "照片")
public class PhotoDto {

    @JsonProperty("PhotoID")
    @Schema(description = "照片ID")
    private String photoID;

    @JsonProperty("PhotoUrl")
    @Schema(description = "照片URL")
    private String photoUrl;

    @JsonProperty("Desc")
    @Schema(description = "照片描述")
    private String desc;
}
