package com.jd.mallcoo.custom.mp.contract.request.community;

import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-12-28
 */
public class UpdateArticleBaseLikeCountRequest extends IdRequest {

    /**
     * 基础点赞量
     */
    @ApiModelProperty(value = "基础点赞量",name = "baseLikeCount")
    private long baseLikeCount;

    public long getBaseLikeCount() {
        return baseLikeCount;
    }

    public void setBaseLikeCount(long baseLikeCount) {
        this.baseLikeCount = baseLikeCount;
    }
}
