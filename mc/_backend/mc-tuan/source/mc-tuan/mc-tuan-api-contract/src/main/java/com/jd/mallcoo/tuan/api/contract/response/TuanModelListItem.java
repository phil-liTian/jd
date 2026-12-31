package com.jd.mallcoo.tuan.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.contract.dto.TuanListModelItem;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.ArrayList;
import java.util.List;

/**
 * 团购返回数据
 */
@Data
public class TuanModelListItem {

    /**
     * 团购详细数据集合
     */
    @Schema(description = "团购详细数据集合")
    @JsonProperty("TuanListModelItems")
    private List<TuanListModelItem> tuanListModelItems;

    /**
     * 当前分类推荐图片
     */
    @Schema(description = "当前分类推荐图片")
    @JsonProperty("CurrentCategoryImage")
    private String currentCategoryImage;

    /**
     * 列表页浏览模式
     * 0   精选模式
     * 1   小图模式
     */
    @Schema(description = "列表页浏览模式 0 精选模式 1 小图模式")
    @JsonProperty("TuanListType")
    private Integer tuanListType;

    /**
     * 服务器时间戳
     */
    @Schema(description = "服务器时间戳")
    @JsonProperty("ServerTime")
    private Long serverTime;

    /**
     * 列表页显示已售罄
     */
    @Schema(description = "列表页显示已售罄")
    @JsonProperty("ShowSoldout")
    private Boolean showSoldout;

    /**
     * 团购详情头图展现方式,1:长方形，2：方形
     */
    @Schema(description = "团购详情头图展现方式,1:长方形，2：方形")
    @JsonProperty("TuanImageShowType")
    private Integer tuanImageShowType;

    public TuanModelListItem() {
        tuanListModelItems = new ArrayList<>();
    }
}
