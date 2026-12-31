package com.jd.mallcoo.invitelease.api.core.client.mall.dto;


public class UpdateCategoryStatusRequest {
    /**
     * 层级
     */
    private Long categoryType;
    /**
     * 图标
     */
    private String icon;
    /**
     * 业态Code
     */
    private Integer id;
    /**
     * 商场ID
     */
    private Long mallId;
    /**
     * 名称
     */
    private String name;
    /**
     * 排序
     */
    private Integer order;
    /**
     * 数据状态 删除|-1,冻结|0,正常|1
     */
    private Integer status;
    /**
     * 记录更新者用户名
     */
    private String updator;
    /**
     * 记录更新者id
     */
    private Long updatorId;

    public Long getCategoryType() {
        return categoryType;
    }

    public void setCategoryType(Long categoryType) {
        this.categoryType = categoryType;
    }

    public String getIcon() {
        return icon;
    }

    public void setIcon(String icon) {
        this.icon = icon;
    }

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
        this.id = id;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getOrder() {
        return order;
    }

    public void setOrder(Integer order) {
        this.order = order;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public Long getUpdatorId() {
        return updatorId;
    }

    public void setUpdatorId(Long updatorId) {
        this.updatorId = updatorId;
    }
}
