package com.jd.mallcoo.mp.mp.contract.response.news;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 首页公告Tip响应DTO
 * 对应 .NET NewsController.IndexTip 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "首页公告Tip响应")
public class NewsIndexResponse {

    @Schema(description = "新功能列表")
    private List<NewsDto> newFunctionList;

    @Schema(description = "公告列表")
    private List<NewsDto> announcementList;
}
