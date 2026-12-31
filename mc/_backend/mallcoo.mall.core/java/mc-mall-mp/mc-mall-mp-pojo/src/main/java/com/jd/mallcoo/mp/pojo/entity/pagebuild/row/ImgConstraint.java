package com.jd.mallcoo.mp.pojo.entity.pagebuild.row;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 上传图片约束，限宽高、大小、约束说明等
 */
@Data
public class ImgConstraint {

    /**
     * whType宽高限制方式：0|不限，1|精确限宽高(如width=100,height==50)，2|精确限宽，3|精确限高，11|限宽高以内，12|限宽以内，13|限高以内；
     *
     * <p>枚举类型: ImgWhType</p>
     */
    @Field("WhType")
    @JsonProperty("WhType")
    private Integer whType;

    /**
     * 限宽
     */
    @Field("Width")
    @JsonProperty("Width")
    private Integer width;

    /**
     * 限高
     */
    @Field("Height")
    @JsonProperty("Height")
    private Integer height;

    /**
     * 建议宽
     */
    @Field("SugWidth")
    @JsonProperty("SugWidth")
    private Integer sugWidth;

    /**
     * 建议高
     */
    @Field("SugHeight")
    @JsonProperty("SugHeight")
    private Integer sugHeight;

    /**
     * C端展现的图片宽
     */
    @Field("DisplayWidth")
    @JsonProperty("DisplayWidth")
    private Integer displayWidth;

    /**
     * C端展现展现的图片高
     */
    @Field("DisplayHeight")
    @JsonProperty("DisplayHeight")
    private Integer displayHeight;

    /**
     * 大小(MB)|小于1将显示为KB。比如要800KB，可以输入0.8
     */
    @Field("Size")
    @JsonProperty("Size")
    private Double size;

    /**
     * 自定义约束说明，空值将采用自动生成
     */
    @Field("Remark")
    @JsonProperty("Remark")
    private String remark;
}
