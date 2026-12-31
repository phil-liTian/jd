package com.jd.mallcoo.open.api.web.controllers.lottery;

import com.jd.mallcoo.open.api.web.client.lottery.response.GetUserChanceModel;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.lottery.AddChanceParam;
import com.jd.mallcoo.open.api.web.model.lottery.GetUserChanceParam;
import com.jd.mallcoo.open.api.web.model.lottery.ReduceUserChanceParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.lottery.LotteryService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

/**
 * 抽奖
 */
@Slf4j
@RestController
@RequestMapping("/Lottery/V1")
@Api(tags = "抽奖接口")
public class LotteryController extends BaseController {

    @Autowired
    private LotteryService lotteryService;

    /**
     * 增加用户抽奖机会
     * 单日900
     * @param param 参数
     * @return 结果
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Chance/Add")
    @ApiOperation(value = "增加用户抽奖机会", notes = "增加用户抽奖机会，单日900次调用")
    public APIResponse<Void> addChance(@RequestBody @Validated AddChanceParam param) {
        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL, (Void) null);
        }

        // 调用服务
        return lotteryService.addChance(basicInfo.getMallID(), param);
    }

    /**
     * 扣减用户抽奖机会
     * @param param 参数
     * @return 结果
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Chance/Reduce")
    @ApiOperation(value = "扣减用户抽奖机会", notes = "扣减用户抽奖机会")
    public APIResponse<Void> reduceChance(@RequestBody @Validated ReduceUserChanceParam param) {
        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL, (Void) null);
        }

        // 调用服务
        return lotteryService.reduceChance(basicInfo.getMallID(), param);
    }

    /**
     * 查询用户抽奖机会
     * @param param 参数
     * @return 用户抽奖机会
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Chance/Get")
    @ApiOperation(value = "查询用户抽奖机会", notes = "查询用户抽奖机会")
    public APIResponse<GetUserChanceModel> getChance(@RequestBody @Validated GetUserChanceParam param) {
        // 获取基础信息
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL, (GetUserChanceModel) null);
        }

        // 调用服务
        return lotteryService.getChance(basicInfo.getMallID(), param);
    }
}