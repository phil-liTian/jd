package com.jd.mallcoo.mp.mp.contract.response.ics;

import com.jd.mallcoo.mp.mp.contract.response.mall.MallDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 智能客服账号编辑页面响应DTO
 * 对应 .NET IcsController.AccountEdit 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "智能客服账号编辑页面响应")
public class AccountEditResponse {

    @Schema(description = "视图名称")
    private String view;

    @Schema(description = "商场列表")
    private List<MallDto> mallList;

    @Schema(description = "账号信息（编辑时）")
    private IcsAccountDto icsAccount;
}
