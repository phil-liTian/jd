package com.jd.mallcoo.custom.contract.dto.shopexcitation;

import com.jd.mallcoo.custom.contract.base.ICustomValidate;

import java.util.List;

public class ChangeShowDataRequest implements ICustomValidate {
    private Integer type;
    private Boolean val;
    private List<Long> id;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Boolean getVal() {
        return val;
    }

    public void setVal(Boolean val) {
        this.val = val;
    }

    public List<Long> getId() {
        return id;
    }

    public void setId(List<Long> id) {
        this.id = id;
    }

    @Override
    public String validate() {
        return null;
    }
}
