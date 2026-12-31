package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Row;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Content;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 内容视图模型
 * 用于生成页面Json
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class ContentViewModel extends Content {
    
    @JsonProperty("photoSrc")
    private String photoSrc;
    @JsonProperty("TimeRegion")
    private String timeRegion;
    /**
     * C端计算后的展示宽（对应C# _Width，与父类原始 Width 并存）
     */
    @JsonProperty("_Width")
    private Integer widthVm;
    /**
     * C端计算后的展示高（对应C# _Height，与父类原始 Height 并存）
     */
    @JsonProperty("_Height")
    private Integer heightVm;
    @JsonProperty("divStyle")
    private String divStyle;
}
