package com.jd.mallcoo.cardvoucher.coupon.model;


import io.swagger.v3.oas.annotations.media.Schema;
import io.swagger.v3.oas.annotations.tags.Tag;

/**
 * 备用字段
 */
@Tag(name="备用字段")
public class RemarkNodeShow_Out {

    @Schema(description = "原始字段名", required = false)
    private String OriginalName;

    @Schema(description = "原始字段值", required = false)
    private String OriginalValue;

    @Schema(description = "描述字段名", required = false)
    private String DescName;

    @Schema(description = "描述字段值", required = false)
    private String DescValue;

    @Schema(description = "是否展示在页面上（true：展示，false：展示）", required = false)
    private boolean IsShowOnPage;

    public String getOriginalName() {
        return OriginalName;
    }

    public void setOriginalName(String originalName) {
        OriginalName = originalName;
    }

    public String getOriginalValue() {
        return OriginalValue;
    }

    public void setOriginalValue(String originalValue) {
        OriginalValue = originalValue;
    }

    public String getDescName() {
        return DescName;
    }

    public void setDescName(String descName) {
        DescName = descName;
    }

    public String getDescValue() {
        return DescValue;
    }

    public void setDescValue(String descValue) {
        DescValue = descValue;
    }

    public boolean getIsShowOnPage() {
        return IsShowOnPage;
    }

    public void setIsShowOnPage(boolean isShowOnPage) {
        IsShowOnPage = isShowOnPage;
    }
}
