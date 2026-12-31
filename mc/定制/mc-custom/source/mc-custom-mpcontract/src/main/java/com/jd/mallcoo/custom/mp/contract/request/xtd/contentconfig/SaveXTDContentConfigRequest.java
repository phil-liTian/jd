package com.jd.mallcoo.custom.mp.contract.request.xtd.contentconfig;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import java.util.List;

/**
 * 新增/编辑内容配置请求（id≤0 新增，>0 编辑）
 */
public class SaveXTDContentConfigRequest extends BaseMallIDRequest {
    /**
     * id：≤0 新增，>0 编辑
     */
    @JsonProperty(value = "ID")
    private long id;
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
    private List<ModuleInfo> modules;
    /**
     * 状态 0:禁用 1:启用（仅编辑时生效；新增忽略，默认启用）
     */
    @JsonProperty(value = "Status")
    private Integer status;

    public long getId() {
        return id;
    }

    public void setId(long id) {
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

    public List<ModuleInfo> getModules() {
        return modules;
    }

    public void setModules(List<ModuleInfo> modules) {
        this.modules = modules;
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
    public static class ModuleInfo {
        /**
         * 内容二级分类id（前端传入）
         */
        private Long id;
        /**
         * 内容二级分类名称
         */
        private String name;
        /**
         * 内容二级分类图片
         */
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
