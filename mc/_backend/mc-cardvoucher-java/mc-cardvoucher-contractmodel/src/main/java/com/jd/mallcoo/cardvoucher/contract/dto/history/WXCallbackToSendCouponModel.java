package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.ArrayList;
import java.util.List;

/**
 * 微信回调发券接口返回值
 */
@Data
public class WXCallbackToSendCouponModel {

    /**
     * 多图文列表
     */
    @JsonProperty("ArticleList")
    @Schema(description = "多图文列表")
    private List<Article> articleList;

    public WXCallbackToSendCouponModel() {
        this.articleList = new ArrayList<>();
    }
}
