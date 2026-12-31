package com.jd.mallcoo.invoicecenter.mp.contract.response;

/**
 * @author : penghaiqing3
 * @date : 2024/3/21 16:07
 * @desc : 文件描述
 */
public class MallInvoiceFieldSetDto extends BasicFieldConfigDto {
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

    public boolean isHasRelatedField() {
        return hasRelatedField;
    }

    public void setHasRelatedField(boolean hasRelatedField) {
        this.hasRelatedField = hasRelatedField;
    }

    public boolean isMust() {
        return isMust;
    }

    public void setMust(boolean must) {
        isMust = must;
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
