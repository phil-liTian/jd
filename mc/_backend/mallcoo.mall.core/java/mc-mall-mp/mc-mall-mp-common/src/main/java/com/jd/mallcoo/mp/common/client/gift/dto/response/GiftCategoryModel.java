package com.jd.mallcoo.mp.common.client.gift.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 礼品分类模型
 * 对应 C#: GiftCategory
 */
@Data
@Accessors(chain = true)
public class GiftCategoryModel {

    /**
     * 自增ID
     */
    private Long id;

    /**
     * 分类名称
     */
    @JsonProperty("n")
    private String name;

    /**
     * 分类图片
     */
    @JsonProperty("p")
    private String photo;

    /**
     * 分类排序
     */
    @JsonProperty("s")
    private Integer sort;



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

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }

    public Integer getSort() {
        return sort;
    }

    public void setSort(Integer sort) {
        this.sort = sort;
    }
}