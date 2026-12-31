package com.jd.mallcoo.mp.host.mp.contract.response.pqrcode;

import com.jd.mallcoo.mp.pojo.dto.PQRLocationLogDto;
import lombok.Data;
import java.util.List;

/**
 * 投放点变更记录列表视图响应
 * 对应 .NET: PQRLocationLogListView视图
 *
 * @author mallcoo
 * @since 2026-03-22
 */
@Data
public class PQRLocationLogListViewResponse {

    /**
     * 变更记录列表
     */
    private List<PQRLocationLogDto> list;

    /**
     * 分页信息
     */
    private PagerDto pager;

    /**
     * 分页DTO
     */
    @Data
    public static class PagerDto {
        private Integer pageIndex;
        private Integer pageSize;
        private Long totalCount;
        private Integer totalPages;
        private String pagerHtml;
    }
}