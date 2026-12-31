package com.jd.mallcoo.mp.mp.contract.response.pqrtcode;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.mall.TemplateWH;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;

/**
 * 模板内容DTO
 */
@Data
@Schema(description = "模板内容")
public class TemplateContentDTO {

    @JsonProperty("PaperWH")
    private TemplateWHDTO paperWH;

    @JsonProperty("QRScanWH")
    private TemplateWHDTO qrsCanWH;

    @JsonProperty("LogoScaleWH")
    private TemplateWHDTO logoScaleWH;

    @JsonProperty("TextScaleWH")
    private TemplateWHDTO textScaleWH;

    @JsonProperty("TempWH")
    private TemplateWHDTO tempWH;

    @JsonProperty("Background")
    private String background;

    @JsonProperty("PageSelected")
    private String pageSelected;

    @JsonProperty("TempSelected")
    private String tempSelected;

    @JsonProperty("LogTop")
    private Integer logTop;

    @JsonProperty("QRTop")
    private BigDecimal qrTop;

    @JsonProperty("TEXTtop")
    private Integer textTop;

    @JsonProperty("ImgList")
    private String imgList;

    @JsonProperty("DescList")
    private String descList;
}