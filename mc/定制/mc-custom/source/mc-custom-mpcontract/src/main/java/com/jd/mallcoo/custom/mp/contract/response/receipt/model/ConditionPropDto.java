package com.jd.mallcoo.custom.mp.contract.response.receipt.model;

public class ConditionPropDto {
    private String code;

    private String name;

    private String valType;

    private boolean showInSingle = true;
    private boolean showInGroup;
    private boolean optionsInBI;

    public ConditionPropDto() {
    }


    public ConditionPropDto(String code, String name, String valType, boolean showInSingle, boolean showInGroup) {
        this.code = code;
        this.name = name;
        this.valType = valType;
        this.showInSingle = showInSingle;
        this.showInGroup = showInGroup;
    }

    public ConditionPropDto(String code, String name, String valType, boolean optionsInBI, boolean showInSingle, boolean showInGroup) {
        this.code = code;
        this.name = name;
        this.valType = valType;
        this.optionsInBI = optionsInBI;
        this.showInSingle = showInSingle;
        this.showInGroup = showInGroup;
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getValType() {
        return valType;
    }

    public void setValType(String valType) {
        this.valType = valType;
    }

    public boolean isShowInSingle() {
        return showInSingle;
    }

    public void setShowInSingle(boolean showInSingle) {
        this.showInSingle = showInSingle;
    }

    public boolean isShowInGroup() {
        return showInGroup;
    }

    public void setShowInGroup(boolean showInGroup) {
        this.showInGroup = showInGroup;
    }

    public boolean isOptionsInBI() {
        return optionsInBI;
    }

    public void setOptionsInBI(boolean optionsInBI) {
        this.optionsInBI = optionsInBI;
    }
}
