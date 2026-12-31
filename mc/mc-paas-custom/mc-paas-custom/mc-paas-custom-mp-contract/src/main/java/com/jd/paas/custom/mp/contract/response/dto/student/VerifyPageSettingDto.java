package com.jd.paas.custom.mp.contract.response.dto.student;

import com.jd.paas.custom.mp.contract.base.BaseDTO;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/2/27 14:11
 * @Desc 学生认证页配置
 */
@ApiModel(value = "学生认证页配置")
@Data
public class VerifyPageSettingDto  {

    /**
     * 主键
     */
    @ApiModelProperty(value = "id编号")
    private long id;

    /**
     * 商场ID
     */
    @ApiModelProperty(value = "商场ID")
    private Long mallId;

    /**
     * 背景色
     */
    @ApiModelProperty(value = "背景色")
    private String bgColor;

    /**
     * 背景图
     */
    @ApiModelProperty(value = "背景图")
    private String bgImage;

    /**
     * 规则说明
     */
    @ApiModelProperty(value = "规则说明")
    private String rule;

    /**
     * 模块配置
     */
    @ApiModelProperty(value = "模块配置")
    private List<ModuleConfigDto> moduleConfigs;

    /**
     * 未认证
     */
    @ApiModelProperty(value = "未认证")
    private String unVerifyIcon;

    /**
     * 已认证
     */
    @ApiModelProperty(value = "已认证")
    private String verifiedIcon;

    /**
     * 分享配置
     */
    @ApiModelProperty(value = "分享配置")
    private ShareConfigDto shareConfig;

    /**
     * 高级配置
     */
    @ApiModelProperty(value = "高级配置")
    private AdvancedConfigDto advancedConfig;

    @Data
    public static class AdvancedConfigDto {

        /**
         * 勋章id
         */
        @ApiModelProperty(value = "勋章id")
        private String medalId;
    }

    @Data
    private static class ShareConfigDto {
        /**
         * 分享标题
         */
        @ApiModelProperty(value = "分享标题")
        private String title;

        /**
         * 分享描述
         */
        @ApiModelProperty(value = "分享描述")
        private String desc;

        /**
         * 分享图片
         */
        @ApiModelProperty(value = "分享图片")
        private String image;

        /**
         * 分享链接
         */
        @ApiModelProperty(value = "分享链接")
        private String url;
    }

    @Data
    public static class ModuleConfigDto {
        /**
         * 主标题
         */
        @ApiModelProperty(value = "主标题")
        private String title;

        /**
         * 副标题
         */
        @ApiModelProperty(value = "副标题")
        private String subTitle;

        /**
         * 说明
         */
        @ApiModelProperty(value = "说明")
        private String desc;

        /**
         * 打开内容
         */
        @ApiModelProperty(value = "打开内容")
        private List<OpenContentDto> openContents;

        /**
         * 展示顺序
         */
        @ApiModelProperty(value = "展示顺序")
        private int sort;
    }

    @Data
    private static class OpenContentDto {
        /**
         * 展示图片
         */
        @ApiModelProperty(value = "展示图片")
        private String image;

        /**
         * 响应类型
         */
        @ApiModelProperty(value = "响应类型 0:无 1:系统功能 2:自定义链接 3:小程序跳转 4:图片弹窗")
        private int responseType;

        /**
         * 响应内容
         */
        @ApiModelProperty(value = "响应内容")
        private String responseContent;

        /**
         * 响应内容id
         */
        @ApiModelProperty(value = "响应内容id")
        private String funcId;

        /**
         * func url
         */
        private String funcUrl;
    }
}
