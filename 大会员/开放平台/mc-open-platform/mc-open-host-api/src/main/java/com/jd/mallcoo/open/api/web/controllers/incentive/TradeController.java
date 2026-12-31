package com.jd.mallcoo.open.api.web.controllers.incentive;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.incentive.GetForJoinParam;
import com.jd.mallcoo.open.api.web.model.incentive.UploadConsumeParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.incentive.IncentiveConsumeService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.StringUtils;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

/**
 * 满赠与消费对应关系
 */
@Slf4j
@RestController
@RequestMapping("/Incentive/Consume/V1")
@Api(tags = "满赠与消费对应关系接口")
public class TradeController extends BaseController {

    @Autowired
    private IncentiveConsumeService incentiveConsumeService;

    /**
     * 上传不可参与线上满赠的消费数据
     * 1年没访问量
     * @param request 请求参数
     * @return 结果
     */
    @PostMapping("/Upload/consume")
    @ApiOperation(value = "上传不可参与线上满赠的消费数据", notes = "上传不可参与线上满赠的消费数据（1年没访问量）")
    @OpenAuthCheck(clientName = "OpenApi")
    public APIResponse<Void> uploadConsume(@RequestBody @Validated UploadConsumeParam request) {
        // 参数校验
        if (request == null || !StringUtils.hasText(request.getTransID()) ||
            request.getTradeAmount() == null || request.getTradeAmount() <= 0 ||
            ((request.getMcShopID() == null || request.getMcShopID() <= 0) &&
             !StringUtils.hasText(request.getDevShopID()) &&
             !StringUtils.hasText(request.getCrmShopID()))) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (Void) null);
        }

        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL, (Void) null);
        }

        // 调用服务上传消费数据
        return incentiveConsumeService.uploadConsume(request, basicInfo);
    }

    /**
     * 查询消费数据是否参与过满赠（线上+线下）
     * @param request 请求参数
     * @return 是否参与过满赠
     */
    @PostMapping("/Get/ForJoin")
    @ApiOperation(value = "查询消费数据是否参与过满赠", notes = "查询消费数据是否参与过满赠（线上+线下）")
    @OpenAuthCheck(clientName = "OpenApi")
    public APIResponse<Boolean> getForJoin(@RequestBody @Validated GetForJoinParam request) {
        // 参数校验
        if (request == null ||
            request.getTradeAmount() == null || request.getTradeAmount() <= 0 ||
            ((request.getMcShopID() == null || request.getMcShopID() <= 0) &&
             !StringUtils.hasText(request.getDevShopID()) &&
             !StringUtils.hasText(request.getCrmShopID()))) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, (Boolean) null);
        }

        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL, (Boolean) null);
        }

        // 调用服务查询
        return incentiveConsumeService.getForJoin(request, basicInfo);
    }
}
