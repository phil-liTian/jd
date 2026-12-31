package com.jd.mallcoo.custom.contract.dto.hj;


import java.util.List;

public class HJAggregationResponse {

    /**
     * 标题
     */
    private String title;

    /**
     * 权重
     */
    private Integer rank;

    /**
     * 分类类型 9种1~5 选择新增；6-9 添加新增；
     */
    private Integer type;
    /**
     * 是否展开
     */
    private Boolean isTile;

    /**
     * 分类列表
     */
    private List<AggregationCategoryModel> categoryList;

    public Boolean getTile() {
        return isTile;
    }

    public void setTile(Boolean tile) {
        isTile = tile;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public Integer getRank() {
        return rank;
    }

    public void setRank(Integer rank) {
        this.rank = rank;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public List<AggregationCategoryModel> getCategoryList() {
        return categoryList;
    }

    public void setCategoryList(List<AggregationCategoryModel> categoryList) {
        this.categoryList = categoryList;
    }

    public  static  class  AggregationCategoryModel{
        /**
         * ID 对应具体分类表中的 ID
         */
        private String ItemId;

        /**
         * 标题
         */
        private String title;

        /**
         * 图片
         */
        private String image;

        /**
         * 打开 链接
         */
        private String url;

        public String getItemId() {
            return ItemId;
        }

        public void setItemId(String itemId) {
            ItemId = itemId;
        }

        public String getTitle() {
            return title;
        }

        public void setTitle(String title) {
            this.title = title;
        }

        public String getImage() {
            return image;
        }

        public void setImage(String image) {
            this.image = image;
        }

        public String getUrl() {
            return url;
        }

        public void setUrl(String url) {
            this.url = url;
        }
    }
}
