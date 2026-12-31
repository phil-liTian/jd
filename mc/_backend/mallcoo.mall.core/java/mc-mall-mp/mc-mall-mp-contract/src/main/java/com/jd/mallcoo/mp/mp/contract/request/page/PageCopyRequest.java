package com.jd.mallcoo.mp.mp.contract.request.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 页面复制请求DTO
 * 对应 doCopy 方法参数
 * 前端 pageedit.js DoCopy 发送大写 ID，故增加 setID 别名以兼容 @ModelAttribute 绑定
 */
@Data
@Schema(description = "页面复制请求")
public class PageCopyRequest {

    @JsonProperty("MallID")
    @Schema(description = "商场ID", required = true)
    private Long mallID;

    @JsonProperty("ID")
    @Schema(description = "草稿ID", required = true)
    private Long id;

    @JsonProperty("SettingName")
    @Schema(description = "配置名称", required = true)
    private String settingName;

    @JsonProperty("PlatForms")
    @Schema(description = "平台列表", required = true)
    private List<Integer> platForms;

    @JsonProperty("PageType")
    @Schema(description = "页面类型", required = true)
    private Integer pageType;

    @JsonProperty("AppId")
    @Schema(description = "应用ID", example = "weixin")
    private String appId;

    /**
     * 别名 setter：兼容前端大写 ID 入参（@ModelAttribute 按属性名大小写敏感绑定）
     */
    public void setID(Long id) {
        this.id = id;
    }
}
