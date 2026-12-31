package com.jd.mallcoo.mp.pojo.entity.pqrtcode;

import com.jd.mallcoo.mp.pojo.entity.mall.TemplateWH;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;

/**
 * 小票二维码模板内容
 * 对应C#: TemplateContent
 */
@Data
public class TemplateContent {
    @Field("PaperWH")
    private TemplateWH paperWH;

    @Field("QRScanWH")
    private TemplateWH qrsCanWH;

    @Field("LogoScaleWH")
    private TemplateWH logoScaleWH;

    @Field("TextScaleWH")
    private TemplateWH textScaleWH;

    @Field("TempWH")
    private TemplateWH tempWH;

    @Field("Background")
    private String background;

    @Field("PageSelected")
    private String pageSelected;

    @Field("TempSelected")
    private String tempSelected;

    @Field("LogTop")
    private Integer logTop;

    @Field("QRTop")
    private BigDecimal qrTop;

    @Field("TEXTtop")
    private Integer textTop;

    @Field("ImgList")
    private String imgList;

    @Field("DescList")
    private String descList;

    public TemplateContent() {
        this.paperWH = new TemplateWH();
        this.paperWH.setWidth(210);
        this.paperWH.setHeight(197);

        this.qrsCanWH = new TemplateWH();
        this.qrsCanWH.setWidth(28);
        this.qrsCanWH.setHeight(28);

        this.logoScaleWH = new TemplateWH();
        this.logoScaleWH.setWidth(28);
        this.logoScaleWH.setHeight(10);

        this.textScaleWH = new TemplateWH();
        this.textScaleWH.setWidth(35);
        this.textScaleWH.setHeight(15);
    }
}

