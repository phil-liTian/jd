package com.jd.mallcoo.custom.mp.contract.base;


import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;

public class BaseGroupIDRequest implements ICustomValidate {
    @Min(0)
    @ApiModelProperty(value = "集团ID")
    private Long groupID ;

    @Min(0)
    @ApiModelProperty(value = "Id")
    private Long id;

    public Long getGroupID() {
        return groupID;
    }

    public void setGroupID(Long groupID) {
        this.groupID = groupID;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    @Override
    public String validate() {
        return null;
    }
}
