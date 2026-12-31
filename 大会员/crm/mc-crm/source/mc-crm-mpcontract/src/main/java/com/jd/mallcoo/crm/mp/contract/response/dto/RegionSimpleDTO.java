package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.Api;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 行政区域简单信息
 *
 * @author YUANCHENGMAN
 * @date 2020-09-03
 */
@ApiModel("行政区域简单信息")
public class RegionSimpleDTO {
    /**
     * 主键
     */
    @ApiModelProperty(value = "主键")
    private Long id;

    /**
     * 区域名称
     */
    @ApiModelProperty(value = "区域名称")
    private String name;

    /**
     * 父节点ID from region id
     */
    @ApiModelProperty(value = "父节点ID")
    private Long parentId;

    /**
     * 层级深度 1:第一层|2:第二层|3:第三层
     */
    @ApiModelProperty(value = "层级深度")
    private Integer depth;

    /**
     * 行政编码
     */
    @ApiModelProperty(value = "行政编码")
    private String zipCode;

    /**
     * 版本号
     */
    @ApiModelProperty(value = "版本号")
    private Integer version;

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

    public Long getParentId() {
        return parentId;
    }

    public void setParentId(Long parentId) {
        this.parentId = parentId;
    }

    public Integer getDepth() {
        return depth;
    }

    public void setDepth(Integer depth) {
        this.depth = depth;
    }

    public String getZipCode() {
        return zipCode;
    }

    public void setZipCode(String zipCode) {
        this.zipCode = zipCode;
    }

    public Integer getVersion() {
        return version;
    }

    public void setVersion(Integer version) {
        this.version = version;
    }
}
