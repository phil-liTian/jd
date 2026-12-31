package com.jd.mallcoo.invoicecenter.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invoicecenter.mp.contract.response.KeyItemModel;

/**
 * @author : penghaiqing3
 * @date : 2024/3/21 16:11
 * @desc : 文件描述
 */
public class SaveMallInvoiceFieldSetRequest extends SaveBasicFieldConfigRequest{
    /**
     * 项目id
     */
    @JsonProperty("MallID")
    private Long mallId;

    private KeyItemModel relatedField;

    /**
     * 是否有依赖字段
     */
    private boolean hasRelatedField = false;

    /**
     * 是否必填
     */
    private boolean isMust = false;

    /**
     * 展示排序
     */
    private int sort;

    /**
     * 是否有注释说明
     */
    private boolean hasNote = false;
    /**
     * 注释说明
     */
    private  String note;

    /**
     * 是否支持多选
     */
    private Boolean supportMutiSelect = false;

    @Override
    public Boolean getSupportMutiSelect() {
        return supportMutiSelect;
    }

    @Override
    public void setSupportMutiSelect(Boolean supportMutiSelect) {
        this.supportMutiSelect = supportMutiSelect;
    }

    public KeyItemModel getRelatedField() {
        return relatedField;
    }

    public void setRelatedField(KeyItemModel relatedField) {
        this.relatedField = relatedField;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public int getSort() {
        return sort;
    }

    public void setSort(int sort) {
        this.sort = sort;
    }

    public boolean isMust() {
        return isMust;
    }

    public void setMust(boolean must) {
        isMust = must;
    }

    public boolean isHasRelatedField() {
        return hasRelatedField;
    }

    public void setHasRelatedField(boolean hasRelatedField) {
        this.hasRelatedField = hasRelatedField;
    }

    public boolean isHasNote() {
        return hasNote;
    }

    public void setHasNote(boolean hasNote) {
        this.hasNote = hasNote;
    }

    public String getNote() {
        return note;
    }

    public void setNote(String note) {
        this.note = note;
    }
}
