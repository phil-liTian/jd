package com.jd.mallcoo.custom.contract.response.taikoo;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;


public class VicTableProductCategoryRes {
    /**
     * 响应码
     */
    @JsonProperty("code")
    private Integer code;

    /**
     * 响应数据
     */
    @JsonProperty("data")
    private List<ProductCategoryResponse> data;

    /**
     * 响应消息
     */
    @JsonProperty("msg")
    private String msg;

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public List<ProductCategoryResponse> getData() {
        return data;
    }

    public void setData(List<ProductCategoryResponse> data) {
        this.data = data;
    }

    public String getMsg() {
        return msg;
    }

    public void setMsg(String msg) {
        this.msg = msg;
    }


    /**
     * 商品分类响应
     */
    public static class  ProductCategoryResponse {

        @ApiModelProperty(value = "分类ID")
        private Long id;

        @ApiModelProperty(value = "门店ID")
        private Long shopId;

        @ApiModelProperty(value = "店铺名称")
        private String shopName;

        @ApiModelProperty(value = "父id")
        private Long parentId;

        @ApiModelProperty(value = "分类名称")
        private String name;

        @ApiModelProperty(value = "分类图片")
        private String picUrl;

        @ApiModelProperty(value = "排序")
        private Integer sort;

        @ApiModelProperty(value = "描述")
        private String description;

        @ApiModelProperty(value = "状态：0=启用，1=禁用")
        private Integer status;

        @ApiModelProperty(value = "创建时间")
        private Long createTime;

        public Long getId() {
            return id;
        }

        public void setId(Long id) {
            this.id = id;
        }

        public Long getShopId() {
            return shopId;
        }

        public void setShopId(Long shopId) {
            this.shopId = shopId;
        }

        public String getShopName() {
            return shopName;
        }

        public void setShopName(String shopName) {
            this.shopName = shopName;
        }

        public Long getParentId() {
            return parentId;
        }

        public void setParentId(Long parentId) {
            this.parentId = parentId;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public String getPicUrl() {
            return picUrl;
        }

        public void setPicUrl(String picUrl) {
            this.picUrl = picUrl;
        }

        public Integer getSort() {
            return sort;
        }

        public void setSort(Integer sort) {
            this.sort = sort;
        }

        public String getDescription() {
            return description;
        }

        public void setDescription(String description) {
            this.description = description;
        }

        public Integer getStatus() {
            return status;
        }

        public void setStatus(Integer status) {
            this.status = status;
        }

        public Long getCreateTime() {
            return createTime;
        }

        public void setCreateTime(Long createTime) {
            this.createTime = createTime;
        }
    }
}
