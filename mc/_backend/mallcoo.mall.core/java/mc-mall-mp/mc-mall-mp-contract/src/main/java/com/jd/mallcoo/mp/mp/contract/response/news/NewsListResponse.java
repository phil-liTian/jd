package com.jd.mallcoo.mp.mp.contract.response.news;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 公告列表响应DTO
 * 对应 .NET NewsController.ListView 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "公告列表响应")
public class NewsListResponse {

    @Schema(description = "公告列表")
    private List<NewsDto> list;

    @Schema(description = "分页信息")
    private String pager;

    @Schema(description = "商场ID")
    private Long mallID;
}
