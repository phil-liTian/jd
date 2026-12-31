package com.jd.mallcoo.mp.host.mp.contract.response.alipaymini;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.client.opservice.dto.response.AppAuthModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 支付宝小程序列表数据响应
 * 对应 .NET AlipayMiniController.ListView 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "支付宝小程序列表数据响应")
public class AlipayMiniListViewResponse {

    @JsonProperty("List")
    @Schema(description = "小程序列表")
    private List<AppAuthModel> list;
}