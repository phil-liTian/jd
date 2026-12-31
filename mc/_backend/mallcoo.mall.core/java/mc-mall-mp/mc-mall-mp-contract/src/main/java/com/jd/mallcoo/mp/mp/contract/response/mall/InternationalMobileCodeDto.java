package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 国际手机区号DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "国际手机区号")
public class InternationalMobileCodeDto {

    @JsonProperty("ID")
    @Schema(description = "主键ID")
    private Long id;


    /**
     * 英文名称
     */
    @JsonProperty("EnName")
    @Schema(description = "英文名称")
    private String enName;

    /**
     * 名称(国家或地区)
     */
    @JsonProperty("Name")
    @Schema(description = "名称(国家或地区)")
    private String name;

    /**
     * 名称缩写(国际域名缩写)
     */
    @JsonProperty("AbbreviationName")
    @Schema(description = "名称缩写(国际域名缩写)")
    private String abbreviationName;

    /**
     * 电话代码
     */
    @JsonProperty("Code")
    @Schema(description = "电话代码")
    private String code;

    /**
     * 时差
     */
    @JsonProperty("TimeDifference")
    @Schema(description = "时差")
    private String timeDifference;

    /**
     * 排序
     */
    @JsonProperty("Order")
    @Schema(description = "排序")
    private Integer order;
}
