package com.jd.mallcoo.mp.host.mp.contract.response.aliappauth;

import com.jd.mallcoo.mp.common.client.opservice.dto.response.AppAuthModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 支付宝应用授权列表数据响应
 * 对应 .NET AliAppAuthController.ListView 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "支付宝应用授权列表数据响应")
public class ListViewResponse {

    @Schema(description = "授权列表")
    private List<AppAuthModel> list;

    @Schema(description = "总记录数")
    private Long totalCount;

    @Schema(description = "页码")
    private Integer pageIndex;

    @Schema(description = "页大小")
    private Integer pageSize;
}
