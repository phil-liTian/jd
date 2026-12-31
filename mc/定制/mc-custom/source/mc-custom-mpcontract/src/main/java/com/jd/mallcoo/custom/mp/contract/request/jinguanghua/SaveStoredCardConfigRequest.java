package com.jd.mallcoo.custom.mp.contract.request.jinguanghua;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.response.jinguanghua.CardCategoryModel;
import com.jd.mallcoo.custom.mp.contract.response.jinguanghua.TopImageModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class SaveStoredCardConfigRequest extends BaseMallIDRequest {

    /*ID*/
    @ApiModelProperty(value = "ID")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    /**
     * 使用须知
     */
    @ApiModelProperty(value = "使用须知")
    private String notice;

    /**
     * 协议
     */
    @ApiModelProperty(value = "协议")
    private String agreement;

    /**
     * 头图列表
     */
    @ApiModelProperty(value = "头图列表")
    private List<TopImageModel> imageList;

    /**
     * 储值卡分类列表
     */
    @ApiModelProperty(value = "储值卡分类列表")
    private List<CardCategoryModel> categoryList;

    public String getNotice() {
        return notice;
    }

    public void setNotice(String notice) {
        this.notice = notice;
    }

    public String getAgreement() {
        return agreement;
    }

    public void setAgreement(String agreement) {
        this.agreement = agreement;
    }

    public List<TopImageModel> getImageList() {
        return imageList;
    }

    public void setImageList(List<TopImageModel> imageList) {
        this.imageList = imageList;
    }

    public List<CardCategoryModel> getCategoryList() {
        return categoryList;
    }

    public void setCategoryList(List<CardCategoryModel> categoryList) {
        this.categoryList = categoryList;
    }
}
