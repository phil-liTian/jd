package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Block;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Row;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.util.List;

/**
 * 行视图模型
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class RowViewModel extends Row {
    
    @JsonProperty("IsFull")
    private boolean full;
    @JsonProperty("inMP")
    private boolean inMP;
    @JsonProperty("textFloatClass")
    private String textFloatClass;
    @JsonProperty("ClassEx")
    private String classEx;
    @JsonProperty("WholeStyle")
    private String wholeStyle;
    
    /**
     * 标题block列表
     */
    @JsonProperty("TitleBlocks")
    private List<Block> titleBlocks;
    
    @JsonProperty("DyBlocks")
    private List<Block> dyBlocks;
    @JsonProperty("VDyBlocks")
    private List<Block> vDyBlocks;
    @JsonProperty("VDyTitleBlocks")
    private List<Block> vDyTitleBlocks;
}
