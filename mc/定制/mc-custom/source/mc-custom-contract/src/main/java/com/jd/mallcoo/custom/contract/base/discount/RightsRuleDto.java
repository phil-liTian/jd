package com.jd.mallcoo.custom.contract.base.discount;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-07-03
 */
public  class RightsRuleDto {

    @JsonProperty("RuleName")
    private String ruleName ;

    @JsonProperty("PanelTips")
    private String panelTips ;

    @JsonProperty("ListTips")
    private String listTips ;

    @JsonProperty("IsShow")
    private boolean hasShow ;

    @JsonProperty("Status")
    private boolean status ;

    @JsonProperty("ShowType")
    private int showType ;

    @JsonProperty("SelectedMaxCount")
    private int selectedMaxCount ;

    @JsonProperty("RightsList")
    private List<RightsDto> rightsList ;

    @JsonProperty("Checked")
    private boolean checked ;

    @JsonProperty("NeedMany")
    private int needMany ;

    @JsonProperty("DiscountType")
    private int discountType ;

    @JsonProperty("IsZeroLimit")
    private boolean hasZeroLimit ;

    @JsonProperty("ZeroType")
    private int zeroType ;

    @JsonProperty("ZeroParams")
    private String zeroParams ;

    @JsonProperty("IsIntellegent")
    private boolean hasIntellegent ;

    private int IntellegentType ;

    private String IntellegentParams ;

    public String getRuleName() {
        return ruleName;
    }

    public void setRuleName(String ruleName) {
        this.ruleName = ruleName;
    }

    public String getPanelTips() {
        return panelTips;
    }

    public void setPanelTips(String panelTips) {
        this.panelTips = panelTips;
    }

    public String getListTips() {
        return listTips;
    }

    public void setListTips(String listTips) {
        this.listTips = listTips;
    }

    public boolean isHasShow() {
        return hasShow;
    }

    public void setHasShow(boolean hasShow) {
        this.hasShow = hasShow;
    }

    public boolean isStatus() {
        return status;
    }

    public void setStatus(boolean status) {
        this.status = status;
    }

    public int getShowType() {
        return showType;
    }

    public void setShowType(int showType) {
        this.showType = showType;
    }

    public int getSelectedMaxCount() {
        return selectedMaxCount;
    }

    public void setSelectedMaxCount(int selectedMaxCount) {
        this.selectedMaxCount = selectedMaxCount;
    }

    public List<RightsDto> getRightsList() {
        return rightsList;
    }

    public void setRightsList(List<RightsDto> rightsList) {
        this.rightsList = rightsList;
    }

    public boolean isChecked() {
        return checked;
    }

    public void setChecked(boolean checked) {
        this.checked = checked;
    }

    public int getNeedMany() {
        return needMany;
    }

    public void setNeedMany(int needMany) {
        this.needMany = needMany;
    }

    public int getDiscountType() {
        return discountType;
    }

    public void setDiscountType(int discountType) {
        this.discountType = discountType;
    }

    public boolean isHasZeroLimit() {
        return hasZeroLimit;
    }

    public void setHasZeroLimit(boolean hasZeroLimit) {
        this.hasZeroLimit = hasZeroLimit;
    }

    public int getZeroType() {
        return zeroType;
    }

    public void setZeroType(int zeroType) {
        this.zeroType = zeroType;
    }

    public String getZeroParams() {
        return zeroParams;
    }

    public void setZeroParams(String zeroParams) {
        this.zeroParams = zeroParams;
    }

    public boolean isHasIntellegent() {
        return hasIntellegent;
    }

    public void setHasIntellegent(boolean hasIntellegent) {
        this.hasIntellegent = hasIntellegent;
    }

    public int getIntellegentType() {
        return IntellegentType;
    }

    public void setIntellegentType(int intellegentType) {
        IntellegentType = intellegentType;
    }

    public String getIntellegentParams() {
        return IntellegentParams;
    }

    public void setIntellegentParams(String intellegentParams) {
        IntellegentParams = intellegentParams;
    }
}
