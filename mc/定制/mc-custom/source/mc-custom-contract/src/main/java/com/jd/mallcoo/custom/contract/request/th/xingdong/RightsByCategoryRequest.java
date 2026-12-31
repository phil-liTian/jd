package com.jd.mallcoo.custom.contract.request.th.xingdong;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 根据分类ID获取权益信息请求类
 *
 * @author mallcoo
 */
@ApiModel
public class RightsByCategoryRequest extends BasePageRequest{

    /**
     * 分类ID
     */
    @ApiModelProperty(value = "分类ID", required = true)
    private Long categoryId;

    public Long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(Long categoryId) {
        this.categoryId = categoryId;
    }
}