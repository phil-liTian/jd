package com.jd.paas.custom.pojo.mongo.student;

import com.jd.paas.custom.common.enums.ResponseTypeEnum;
import com.jd.paas.custom.pojo.mongo.base.BaseEntity;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/2/26 20:27
 * @Desc 认证页面基础配置
 */
@Document("VerifyPageSetting")
@Data
public class VerifyPageSetting extends BaseEntity {

    /**
     * 商场ID
     */
    private Long mallId;

    /**
     * 背景色
     */
    private String bgColor;

    /**
     * 背景图
     */
    private String bgImage;

    /**
     * 规则说明
     */
    private String rule;

    /**
     * 模块配置
     */
    private List<ModuleConfigEntity> moduleConfigs;

    /**
     * 未认证
     */
    private String unVerifyIcon;

    /**
     * 已认证
     */
    private String verifiedIcon;

    /**
     * 分享配置
     */
    private ShareConfigEntity shareConfig;

    /**
     * 高级配置
     */
    private  AdvancedConfigEntity advancedConfig;

    @Data
    public static class AdvancedConfigEntity {

        /**
         * 勋章id
         */
        private String medalId;

    }

    @Data
    private static class ShareConfigEntity {
        /**
         * 分享标题
         */
        private String title;

        /**
         * 分享描述
         */
        private String desc;

        /**
         * 分享图片
         */
        private String image;

        /**
         * 分享链接
         */
        private String url;
    }

    @Data
    public static class ModuleConfigEntity {
        /**
         * 主标题
         */
        private String title;

        /**
         * 副标题
         */
        private String subTitle;

        /**
         * 说明
         */
        private String desc;

        /**
         * 打开内容
         */
        private List<OpenContentEntity> openContents;

        /**
         * 展示顺序
         */
        private int sort;
    }

    @Data
    private static class OpenContentEntity {
        /**
         * 展示图片
         */
        private String image;

        /**
         * 响应类型
         */
        private int responseType = ResponseTypeEnum.NONE.getCode();

        /**
         * 响应内容
         */
        private String responseContent;

        /**
         * 响应内容id
         */
        private String funcId;


        /**
         * func url
         */
        private String funcUrl;
    }
}
