package com.jd.mallcoo.custom.contract.response.taikoo;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;
public class VicTableProductInfoRes {
    /**
     * 响应码
     */
    @JsonProperty("code")
    private Integer code;

    /**
     * 响应数据
     */
    @JsonProperty("data")
    private List<VicTableProductInfoRes.ProductInfoResponse> data;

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

    public List<VicTableProductInfoRes.ProductInfoResponse> getData() {
        return data;
    }

    public void setData(List<VicTableProductInfoRes.ProductInfoResponse> data) {
        this.data = data;
    }

    public String getMsg() {
        return msg;
    }

    public void setMsg(String msg) {
        this.msg = msg;
    }

    /**
     * 商品信息响应
     */
    public static class ProductInfoResponse {

        @ApiModelProperty(value = "商品ID")
        private Long id;

        @ApiModelProperty(value = "商品名称")
        private String storeName;

        @ApiModelProperty(value = "门店ID")
        private Long shopId;

        @ApiModelProperty(value = "店铺名称")
        private String shopName;

        @ApiModelProperty(value = "分类id")
        private Long cateId;

        @ApiModelProperty(value = "价格")
        private BigDecimal price;

        @ApiModelProperty(value = "图片")
        private String image;

        @ApiModelProperty(value = "销量")
        private Integer sales;

        @ApiModelProperty(value = "上架状态1=上架，0=下架")
        private Integer isShow;

        @ApiModelProperty(value = "商品简介")
        private String storeInfo;

        @ApiModelProperty(value = "规格")
        private List<Attr> attrs;

        @ApiModelProperty(value = "规格库存")
        private List<AttrValue> attrValues;

        @ApiModelProperty(value = "创建时间")
        private LocalDateTime createTime;

        public Long getId() {
            return id;
        }

        public void setId(Long id) {
            this.id = id;
        }

        public String getStoreName() {
            return storeName;
        }

        public void setStoreName(String storeName) {
            this.storeName = storeName;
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

        public Long getCateId() {
            return cateId;
        }

        public void setCateId(Long cateId) {
            this.cateId = cateId;
        }

        public BigDecimal getPrice() {
            return price;
        }

        public void setPrice(BigDecimal price) {
            this.price = price;
        }

        public String getImage() {
            return image;
        }

        public void setImage(String image) {
            this.image = image;
        }

        public Integer getSales() {
            return sales;
        }

        public void setSales(Integer sales) {
            this.sales = sales;
        }

        public Integer getIsShow() {
            return isShow;
        }

        public void setIsShow(Integer isShow) {
            this.isShow = isShow;
        }

        public String getStoreInfo() {
            return storeInfo;
        }

        public void setStoreInfo(String storeInfo) {
            this.storeInfo = storeInfo;
        }

        public List<Attr> getAttrs() {
            return attrs;
        }

        public void setAttrs(List<Attr> attrs) {
            this.attrs = attrs;
        }

        public List<AttrValue> getAttrValues() {
            return attrValues;
        }

        public void setAttrValues(List<AttrValue> attrValues) {
            this.attrValues = attrValues;
        }

        public LocalDateTime getCreateTime() {
            return createTime;
        }

        public void setCreateTime(LocalDateTime createTime) {
            this.createTime = createTime;
        }

        /**
         * 规格信息
         */
        public static class Attr {
            @ApiModelProperty(value = "规格名称")
            private String attrName;

            @ApiModelProperty(value = "规格值")
            private String attrValues;

            public String getAttrName() {
                return attrName;
            }

            public void setAttrName(String attrName) {
                this.attrName = attrName;
            }

            public String getAttrValues() {
                return attrValues;
            }

            public void setAttrValues(String attrValues) {
                this.attrValues = attrValues;
            }
        }

        /**
         * 规格库存信息
         */
        public static class AttrValue {
            @ApiModelProperty(value = "规格名称")
            private String sku;

            @ApiModelProperty(value = "商品价格")
            private BigDecimal price;

            @ApiModelProperty(value = "唯一标识")
            private String unique;

            @ApiModelProperty(value = "商品图片")
            private String subImage;

            @ApiModelProperty(value = "库存")
            private BigDecimal stock;

            public String getSku() {
                return sku;
            }

            public void setSku(String sku) {
                this.sku = sku;
            }

            public BigDecimal getPrice() {
                return price;
            }

            public void setPrice(BigDecimal price) {
                this.price = price;
            }

            public String getUnique() {
                return unique;
            }

            public void setUnique(String unique) {
                this.unique = unique;
            }

            public String getSubImage() {
                return subImage;
            }

            public void setSubImage(String subImage) {
                this.subImage = subImage;
            }

            public BigDecimal getStock() {
                return stock;
            }

            public void setStock(BigDecimal stock) {
                this.stock = stock;
            }
        }
    }
}