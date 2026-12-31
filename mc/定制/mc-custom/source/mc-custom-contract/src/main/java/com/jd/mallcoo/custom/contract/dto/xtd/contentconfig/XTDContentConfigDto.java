package com.jd.mallcoo.custom.contract.dto.xtd.contentconfig;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * 新天地 内容配置 DTO（C 端）
 */
public class XTDContentConfigDto {
    /**
     * 内容分类ID（= Mongo 主键 _id）
     */
    @JsonProperty(value = "ID")
    private Long id;
    /**
     * 排序
     */
    @JsonProperty(value = "Rank")
    private Integer rank;
    /**
     * 内容一级分类名称
     */
    @JsonProperty(value = "FirstName")
    private String firstName;
    /**
     * 内容一级分类图片
     */
    @JsonProperty(value = "FirstImage")
    private String firstImage;
    /**
     * 展示形式
     */
    @JsonProperty(value = "DisplayType")
    private Integer displayType;
    /**
     * 内容二级分类列表
     */
    @JsonProperty(value = "Modules")
    private List<ModuleDto> modules;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getRank() {
        return rank;
    }

    public void setRank(Integer rank) {
        this.rank = rank;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String firstName) {
        this.firstName = firstName;
    }

    public String getFirstImage() {
        return firstImage;
    }

    public void setFirstImage(String firstImage) {
        this.firstImage = firstImage;
    }

    public Integer getDisplayType() {
        return displayType;
    }

    public void setDisplayType(Integer displayType) {
        this.displayType = displayType;
    }

    public List<ModuleDto> getModules() {
        return modules;
    }

    public void setModules(List<ModuleDto> modules) {
        this.modules = modules;
    }

    /**
     * 内容二级分类 DTO
     */
    public static class ModuleDto {
        /**
         * 内容二级分类id
         */
        @JsonProperty(value = "Id")
        private Long id;
        /**
         * 内容二级分类名称
         */
        @JsonProperty(value = "Name")
        private String name;
        /**
         * 内容二级分类图片
         */
        @JsonProperty(value = "Image")
        private String image;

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

        public String getImage() {
            return image;
        }

        public void setImage(String image) {
            this.image = image;
        }
    }
}