package com.jd.mallcoo.mp.pojo.entity.mall;

import lombok.Data;

/**
 * 模板内容
 */
@Data
public class TemplateContent {

    private TemplateWH paperWH;

    private TemplateWH qrScanWH;

    private TemplateWH logoScaleWH;

    private TemplateWH textScaleWH;

    private TemplateWH tempWH;

    private String background;

    private String pageSelected;

    private String tempSelected;

    private Integer logTop;

    private Double qrTop;

    private Integer textTop;

    private String imgList;

    private String descList;

    public TemplateContent() {
        this.paperWH = new TemplateWH(210, 197);
        this.qrScanWH = new TemplateWH(28, 28);
        this.logoScaleWH = new TemplateWH(28, 10);
        this.textScaleWH = new TemplateWH(35, 15);
    }
}
