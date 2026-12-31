package com.jd.mallcoo.mp.host.mp.contract.response.pqrcode;

import com.jd.mallcoo.mp.pojo.dto.PQRLocationDto;
import lombok.Data;
import java.util.List;

/**
 * 投放点列表视图响应
 * 对应 .NET: PQRLocationListView视图
 *
 * @author mallcoo
 * @since 2026-03-22
 */
@Data
public class PQRLocationListViewResponse {

    /**
     * 投放点列表
     */
    private List<PQRLocationDto> list;

    /**
     * 分页信息
     */
    private PagerDto pager;

    /**
     * 分页DTO
     */
    @Data
    public static class PagerDto {
        private Integer PageIndex;
        private Integer PageSize;
        private Long TotalCount;
        private Integer TotalPages;
        private String PagerHtml;
    }
}