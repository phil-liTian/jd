package com.jd.mallcoo.mp.host.mp.contract.response.pqrcode;

import lombok.Data;
import java.util.List;

/**
 * 微信模板信息响应
 *
 * @author mallcoo
 * @since 2026-03-22
 */
@Data
public class WechatTemplateInfoResponse {

    /**
     * 模板消息
     */
    private TemplateMessage templateMessage;

    /**
     * 模板消息
     */
    @Data
    public static class TemplateMessage {
        /**
         * 模板ID
         */
        private String templateId;

        /**
         * 模板标题
         */
        private String title;

        /**
         * 模板示例
         */
        private String demo;

        /**
         * 模板参数列表
         */
        private List<TemplateParam> paramList;
    }

    /**
     * 模板参数
     */
    @Data
    public static class TemplateParam {
        /**
         * 参数键名
         */
        private String key;

        /**
         * 显示名称
         */
        private String name;

        /**
         * 原始值（如 {{first.DATA}}）
         */
        private String value;

        /**
         * 颜色
         */
        private String color;
    }
}