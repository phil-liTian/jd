package com.jd.mallcoo.mp.host.mp.contract.response.pqrcode;

import com.jd.mallcoo.mp.pojo.dto.PQRScanRecordDTO;
import com.jd.mallcoo.mp.pojo.entity.pqr.PQRScanRecord;
import lombok.Data;
import java.util.List;

/**
 * 扫码记录列表视图响应
 * 对应 .NET: PQRScanRecordListView视图
 *
 * @author mallcoo
 * @since 2026-03-22
 */
@Data
public class PQRScanRecordListViewResponse {

    /**
     * 扫码记录列表
     */
    private List<PQRScanRecordDTO> list;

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
