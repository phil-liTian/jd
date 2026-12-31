package com.jd.mallcoo.mp.host.mp.contract.response.aliappauth;

import com.jd.mallcoo.mp.common.client.opservice.dto.response.AppAuthModel;
import com.jd.mallcoo.mp.common.client.opservice.dto.response.AppTypeModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 编辑支付宝应用授权响应
 * 对应 .NET AliAppAuthController.AliAppAuthEdit 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "编辑支付宝应用授权响应")
public class AliAppAuthEditResponse {

    @Schema(description = "授权模型")
    private AppAuthModel model;

    @Schema(description = "单商场应用类型列表")
    private List<AppTypeModel> appTypeModels1;

    @Schema(description = "多商场应用类型列表")
    private List<AppTypeModel> appTypeModels2;

    @Schema(description = "当前是否多商场模式")
    private Boolean isCurMoreMallMode;

    @Schema(description = "应用类型启用状态列表")
    private List<AppTypeEnabledItem> appTypeEnabledList;

    @Schema(description = "需要支付宝PID的应用类型列表")
    private List<Integer> needAlipayPIDAppTypes;

    @Schema(description = "初始是否需要支付宝PID")
    private Boolean initNeedAlipayPID;
}
