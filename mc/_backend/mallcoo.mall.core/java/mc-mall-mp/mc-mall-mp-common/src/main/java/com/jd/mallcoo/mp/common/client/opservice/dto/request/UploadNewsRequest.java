package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import lombok.Data;
import java.util.List;

/**
 * 上传图文消息到微信请求DTO
 * 对应C#: Mc.OPService.Client.DTO.Request.UploadNewsRequest
 */
@Data
public class UploadNewsRequest {

    /**
     * 待上传的多图文列表
     */
    private List<Article> articleList;

    /**
     * 代理请求超时时间（毫秒），默认10秒；备用，如果上传较大图片可考虑加长时间
     */
    private Integer timeOut;

    /**
     * 图文消息文章
     */
    @Data
    public static class Article {
        /**
         * 标题
         */
        private String title;

        /**
         * 摘要
         */
        private String description;

        /**
         * 图片地址
         */
        private String picUrl;

        /**
         * 跳转到url
         */
        private String url;
    }
}
