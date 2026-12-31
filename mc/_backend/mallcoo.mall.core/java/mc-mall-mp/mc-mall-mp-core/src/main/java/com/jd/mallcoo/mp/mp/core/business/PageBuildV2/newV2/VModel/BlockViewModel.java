package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Row;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Block;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.util.Map;

/**
 * 块视图模型
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class BlockViewModel extends Block {

    @JsonProperty("Styles")
    private Map<String, String> styles;
    @JsonProperty("_SlideCount")
    private int slideCount;
    @JsonProperty("_DirectionClass")
    private String directionClass;
    @JsonProperty("_HeightStyle")
    private String heightStyle;
}
