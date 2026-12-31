package com.jd.mallcoo.custom.pojo.mongo.custom.xtd;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 新天地服务配置表
 * 主服务（Level=1）和子服务（Level=2）共用此表
 * 通过 Level 字段区分层级，ParentId 记录子服务所属主服务
 *
 * @author liuxiaoqing45
 */
@Document(collection = "XTDServiceConfig")
public class XTDServiceConfig extends BaseMallIdEntity {

    /**
     * 服务名称，限10字
     */
    @Field("ServiceName")
    private String serviceName;

    /**
     * 首页展示图（主服务使用）
     */
    @Field("Image")
    private String image;

    /**
     * 列表小图（子服务使用，用于服务列表和详情卡片上方）
     */
    @Field("ThumbnailImage")
    private String thumbnailImage;

    /**
     * 服务说明，限20字（子服务使用，显示在服务详情卡片上方）
     */
    @Field("Description")
    private String description;

    /**
     * 富文本内容（子服务详情页展示内容）
     */
    @Field("Content")
    private String content;

    /**
     * 层级：1=主服务，2=子服务
     */
    @Field("Level")
    private int level;

    /**
     * 绑定主服务的 id（子服务专属）
     */
    @Field("ParentId")
    private long parentId;

    /**
     * 显示排序权重，值越小越靠前
     */
    @Field("SortOrder")
    private long sortOrder;

    /**
     * 绑定的 Content 服务模块列表（主服务专属）
     * 每项包含 moduleId 和 moduleName
     */
    @Field("Modules")
    private List<ModuleRef> modules;

    /**
     * 是否置顶（主服务专属）
     * 同一 MallID 下最多只能有一个置顶主服务
     */
    @Field("IsTop")
    private Boolean top;

    /**
     * 置顶大图（主服务专属，置顶时在首页展示的大图）
     */
    @Field("TopImage")
    private String topImage;

    /**
     * Content 服务模块引用
     */
    public static class ModuleRef {
        @Field("ModuleId")
        private Integer moduleId;

        @Field("ModuleName")
        private String moduleName;

        public Integer getModuleId() {
            return moduleId;
        }

        public void setModuleId(Integer moduleId) {
            this.moduleId = moduleId;
        }

        public String getModuleName() {
            return moduleName;
        }

        public void setModuleName(String moduleName) {
            this.moduleName = moduleName;
        }
    }

    public String getServiceName() {
        return serviceName;
    }

    public void setServiceName(String serviceName) {
        this.serviceName = serviceName;
    }

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public String getThumbnailImage() {
        return thumbnailImage;
    }

    public void setThumbnailImage(String thumbnailImage) {
        this.thumbnailImage = thumbnailImage;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }

    public int getLevel() {
        return level;
    }

    public void setLevel(int level) {
        this.level = level;
    }

    public long getParentId() {
        return parentId;
    }

    public void setParentId(long parentId) {
        this.parentId = parentId;
    }

    public long getSortOrder() {
        return sortOrder;
    }

    public void setSortOrder(long sortOrder) {
        this.sortOrder = sortOrder;
    }

    public List<ModuleRef> getModules() {
        return modules;
    }

    public void setModules(List<ModuleRef> modules) {
        this.modules = modules;
    }

    public Boolean getTop() {
        return top;
    }

    public void setTop(Boolean top) {
        this.top = top;
    }

    public String getTopImage() {
        return topImage;
    }

    public void setTopImage(String topImage) {
        this.topImage = topImage;
    }
}