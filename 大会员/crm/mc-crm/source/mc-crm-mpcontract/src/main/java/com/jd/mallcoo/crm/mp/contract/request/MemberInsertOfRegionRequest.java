package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-08
 */
public class MemberInsertOfRegionRequest {
    /**
     * 区域id
     */
    @Min(1)
    @ApiModelProperty(value = "区域id")
    private Long id;
    /**
     * 区域名称
     */
    @ApiModelProperty(value = "区域名称")
    private String name;
    /**
     * 区域层级
     */
    @InList(value = {0, 1, 2})
    @ApiModelProperty(value = "区域层级，0-省，1-市，2-区")
    private Integer depth;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getDepth() {
        return depth;
    }

    public void setDepth(Integer depth) {
        this.depth = depth;
    }
}
