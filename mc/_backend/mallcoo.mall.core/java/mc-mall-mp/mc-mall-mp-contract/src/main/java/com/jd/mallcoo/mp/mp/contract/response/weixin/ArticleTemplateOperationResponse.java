package com.jd.mallcoo.mp.mp.contract.response.weixin;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 图文素材操作响应DTO
 */
@Data
@Schema(description = "图文素材操作响应")
public class ArticleTemplateOperationResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "错误信息")
    private String err;

    @Schema(description = "数据")
    private WeixinArticleTemplateDto data;
    
    public void setSuccess(Boolean success) {
        this.success = success;
    }
    
    public void setErr(String err) {
        this.err = err;
    }
    
    public void setData(WeixinArticleTemplateDto data) {
        this.data = data;
    }

    public static ArticleTemplateOperationResponse ok() {
        ArticleTemplateOperationResponse response = new ArticleTemplateOperationResponse();
        response.setSuccess(true);
        return response;
    }

    public static ArticleTemplateOperationResponse ok(WeixinArticleTemplateDto data) {
        ArticleTemplateOperationResponse response = new ArticleTemplateOperationResponse();
        response.setSuccess(true);
        response.setData(data);
        return response;
    }

    public static ArticleTemplateOperationResponse fail(String err) {
        ArticleTemplateOperationResponse response = new ArticleTemplateOperationResponse();
        response.setSuccess(false);
        response.setErr(err);
        return response;
    }
}
