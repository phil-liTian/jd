package com.jd.mallcoo.mp.mp.contract.request.shop;

import com.fasterxml.jackson.annotation.JsonInclude;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商家列表请求DTO
 * 对应 .NET ShopController.ListView 参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商家列表请求")
public class ShopListRequest {

    @Schema(description = "商场ID", example = "1001")
    private Long mallid;

    @Schema(description = "商户类型", example = "1")
    private Integer shopType;

    @Schema(description = "业态类型", example = "100")
    private Integer commercialTypeID;

    @Schema(description = "商户状态", example = "1")
    private Integer status;

    @Schema(description = "楼层ID", example = "1")
    private Integer floorID;

    @Schema(description = "铺位号", example = "A101")
    private String doorNo;

    @Schema(description = "信息ID", example = "1")
    private Integer infoID;

    @Schema(description = "区块ID", example = "1")
    private Integer blockID;

    @Schema(description = "商户编码", example = "SHOP001")
    private String shopCode;

    @Schema(description = "关键字", example = "麦当劳")
    private String keyword;

    @Schema(description = "排序字段", example = "Rank")
    private String sf = "Rank";

    @Schema(description = "排序方向", example = "desc")
    private String sd = "desc";

    @Schema(description = "JS回调函数", example = "refreshList")
    private String jsFunc;

    @Schema(description = "页码", example = "1")
    private Integer pageIndex = 1;

    @Schema(description = "页大小", example = "20")
    private Integer pageSize = 20;

    @Schema(description = "展示状态", example = "0")
    private Integer shelfOffStatus = 0;

    @Schema(description = "运营状态", example = "0")
    private Integer opStatus = 0;
}
