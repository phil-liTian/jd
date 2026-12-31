package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.contentconfig;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 新天地 内容配置（一级分类 + 二级分类列表）
 */
@Document(collection = "XTDContentConfig")
public class XTDContentConfig extends BaseMallIdEntity {
    /**
     * 排序（升序）
     */
    @Field(value = "Rank")
    private Integer rank;
    /**
     * 内容一级分类名称
     */
    @Field(value = "FirstName")
    private String firstName;
    /**
     * 内容一级分类图片
     */
    @Field(value = "FirstImage")
    private String firstImage;
    /**
     * 内容二级分类列表（嵌入式）
     */
    @Field(value = "Modules")
    private List<Module> modules;
    /**
     * 展示形式：仅存 Integer，不校验
     */
    @Field(value = "DisplayType")
    private Integer displayType;
    /**
     * 状态 -1:删除 0:禁用 1:启用
     */
    @Field(value = "Status")
    private Integer status;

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

    public List<Module> getModules() {
        return modules;
    }

    public void setModules(List<Module> modules) {
        this.modules = modules;
    }

    public Integer getDisplayType() {
        return displayType;
    }

    public void setDisplayType(Integer displayType) {
        this.displayType = displayType;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    /**
     * 内容二级分类
     */
    public static class Module {
        /**
         * 内容二级分类id（前端传入）
         */
        @Field(value = "Id")
        private Long id;
        /**
         * 内容二级分类名称
         */
        @Field(value = "Name")
        private String name;
        /**
         * 内容二级分类图片
         */
        @Field(value = "Image")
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
