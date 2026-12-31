package com.jd.mallcoo.mp.mp.contract.response.home;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 首页数据响应
 *
 * @author mallcoo
 */
@Data
@Schema(description = "首页数据响应")
public class IndexDataResponse {

    /**
     * 新闻列表
     */
    @Schema(description = "新闻列表")
    private List<?> newsList;

    /**
     * 发布平台列表
     */
    @Schema(description = "发布平台列表")
    private List<?> publishPlatform;

    /**
     * 用户名
     */
    @Schema(description = "用户名")
    private String userName;

    /**
     * 用户头像
     */
    @Schema(description = "用户头像")
    private String avatar;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;
}
