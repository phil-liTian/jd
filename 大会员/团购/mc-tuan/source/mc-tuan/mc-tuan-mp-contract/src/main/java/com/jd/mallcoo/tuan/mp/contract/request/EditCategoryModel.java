package com.jd.mallcoo.tuan.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 团购分类DTO
 */
@Schema(description = "团购分类")
public class EditCategoryModel extends BaseDTO {

    @Schema(description = "ID")
    @JsonProperty("ID")
    private Long id;

    @Schema(description = "父分类Id")
    @JsonProperty("ParentId")
    private int parentId;

    @Schema(description = "商城ID")
    @JsonProperty("MallId")
    private long mallId;

    @Schema(description = "分类名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "团购数量")
    @JsonProperty("TuanCount")
    private int tuanCount;

    @Schema(description = "是否列表内显示")
    @JsonProperty("InList")
    private boolean inList;

    @Schema(description = "排序权重")
    @JsonProperty("Weight")
    private int weight;

    @Schema(description = "推荐图片地址")
    @Deprecated
    @JsonProperty("Image")
    private String image;

    @Schema(description = "描述")
    @JsonProperty("Des")
    private String des;

    @Schema(description = "状态")
    @JsonProperty("Status")
    private Integer status;

    public EditCategoryModel() {
        this.parentId = 0;
        this.inList = true;
    }

    public int getParentId() {
        return parentId;
    }

    public void setParentId(int parentId) {
        this.parentId = parentId;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getTuanCount() {
        return tuanCount;
    }

    public void setTuanCount(int tuanCount) {
        this.tuanCount = tuanCount;
    }

    public boolean getInList() {
        return inList;
    }

    public void setInList(boolean inList) {
        this.inList = inList;
    }

    public int getWeight() {
        return weight;
    }

    public void setWeight(int weight) {
        this.weight = weight;
    }

    @Deprecated
    public String getImage() {
        return image;
    }

    @Deprecated
    public void setImage(String image) {
        this.image = image;
    }

    public String getDes() {
        return des;
    }

    public void setDes(String des) {
        this.des = des;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
