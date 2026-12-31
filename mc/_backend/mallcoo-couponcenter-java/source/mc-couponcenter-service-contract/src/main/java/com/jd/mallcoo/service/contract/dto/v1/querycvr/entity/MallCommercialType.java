package com.jd.mallcoo.service.contract.dto.v1.querycvr.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 商场业态
 */
@ApiModel("商场业态")
public class MallCommercialType {

    @ApiModelProperty(value = "业态ID", required = false)
    private long ID;

    @ApiModelProperty(value = "父级ID (顶级则为0)", required = false)
    private int ParentId;

    @ApiModelProperty(value = "业态名称", required = false)
    private String Name;

    public MallCommercialType() {
    }

    public MallCommercialType(long ID, int parentId, String name) {
        this.ID = ID;
        ParentId = parentId;
        Name = name;
    }

    public long getID() {
        return ID;
    }

    public void setID(long ID) {
        this.ID = ID;
    }

    public int getParentId() {
        return ParentId;
    }

    public void setParentId(int ParentId) {
        this.ParentId = ParentId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }
}