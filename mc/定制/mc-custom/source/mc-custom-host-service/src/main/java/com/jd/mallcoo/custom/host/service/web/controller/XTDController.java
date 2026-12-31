package com.jd.mallcoo.custom.host.service.web.controller;

import com.fasterxml.jackson.core.JsonProcessingException;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQGradeChangeRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQPayParkFeeRequest;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.MQConsumeBonus;
import com.jd.mallcoo.custom.contract.dto.xtd.MemberHjProjectDto;
import com.jd.mallcoo.custom.contract.dto.xtd.VipBindCardDto;
import com.jd.mallcoo.custom.contract.dto.xtd.greenintegral.UsableGreenIntegralDto;
import com.jd.mallcoo.custom.contract.dto.xtd.greenintegral.WeChatDataDto;
import com.jd.mallcoo.custom.contract.request.xtd.*;
import com.jd.mallcoo.custom.contract.request.xtd.langting.GetMemberHasJoinActivityRequest;
import com.jd.mallcoo.custom.contract.request.xtd.styleinvitenew.UseCouponRequest;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.custom.XTDService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jdd.mallcoo.user.login.BaseRequest;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-08-19
 */
@RestController
@RequestMapping("/XTD")
@Api(tags = "新天地相关接口")
public class XTDController extends  BaseContoller {
    @Autowired
    private XTDService xtdService;

    @Autowired
    private AsyncService asyncService;

    /**
     * 消费积分推送
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/MQ/ConsumeBonus")
    @ApiOperation("消费积分推送")
    public BizResult consumeBonus(@RequestBody MQConsumeBonus request) {
        return xtdService.consumeBonus(request);
    }

    /**
     * 自动领取绿色能量值
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/AutoReceivePointsJob")
    @ApiOperation("自动领取绿色能量值")
    public BizResult autoReceivePointsJob(@RequestBody BaseRequest request) {
        asyncService.asyncDo(() -> {
            var result = xtdService.autoReceivePointsJob(request);
            var a = 1 + 1;
        });
        return new BizResult();
    }

    /**
     * 初始化周积分表
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/InitWeeklyIntegralRecord")
    @ApiOperation("初始化周积分表")
    public BizResult initWeeklyIntegralRecord(@RequestBody BaseRequest request) {
        asyncService.asyncDo(() -> {
            xtdService.initWeeklyIntegralRecord(request);
        });
        return new BizResult();
    }

    /**
     * 刷新周数据
     *
     * @return
     */
    @PostMapping(value = "/GreenIntegral/RefreshWeeklyIntegralRecord")
    @ApiOperation("刷新周数据")
    public BizResult refreshWeeklyIntegralRecord(@RequestBody BaseUserIdRequest request) {
        return xtdService.refreshWeeklyIntegralRecord(request);
    }

    /**
     * 删除用户信息
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/DeleteGreenUser")
    @ApiOperation("删除用户信息")
    public BizResult deleteGreenUser(@RequestBody IdRequest request) {
        return xtdService.deleteGreenUser(request);
    }

    /**
     * 真删除周记录
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/DeleteWeeklyIntegralRecord")
    @ApiOperation("真删除周记录")
    public BizResult deleteWeeklyIntegralRecord(@RequestBody IdRequest request) {
        return xtdService.deleteWeeklyIntegralRecord(request);
    }

    /**
     * IMS规则引擎推送
     *
     * @return
     */
    @PostMapping(value = "/MQ/MarketingRule")
    @ApiOperation("刷新周数据")
    public BizResult marketingRule(@RequestBody MQMarketingRuleRequest request) {
        return xtdService.marketingRule(request);
    }

    /**
     * 获取优惠
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/GetDiscounts")
    @ApiOperation("获取优惠")
    public ResultVO getDiscounts(@RequestBody GetStandardRightsRequest request) {
        return xtdService.getDiscounts(request);
    }

    /**
     * 核销礼品优惠
     *
     * @return
     */
    @PostMapping(value = "/GreenIntegral/DeductGiftDiscounts")
    @ApiOperation("核销礼品优惠")
    public ResultVO deductGiftDiscounts(@RequestBody DeductStandardRightsRequest request) {
        return xtdService.deductGiftDiscounts(request);
    }

    /**
     * 回滚礼品权益
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/RollbackGiftDiscounts")
    @ApiOperation("回滚礼品权益")
    public ResultVO rollbackGiftDiscounts(@RequestBody RollbackStandardRightsRequest request) {
        return xtdService.rollbackGiftDiscounts(request);
    }

    /**
     * 核销活动优惠
     *
     * @return
     */
    @PostMapping(value = "/GreenIntegral/DeductActivityDiscounts")
    @ApiOperation("核销活动优惠")
    public ResultVO deductActivityDiscounts(@RequestBody DeductStandardRightsRequest request) {
        return xtdService.deductActivityDiscounts(request);
    }

    /**
     * 回滚活动权益
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/RollbackActivityDiscounts")
    @ApiOperation("回滚活动权益")
    public ResultVO rollbackActivityDiscounts(@RequestBody RollbackStandardRightsRequest request) {
        return xtdService.rollbackActivityDiscounts(request);
    }

    /**
     * 券核销推送
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/StyleInviteNew/UseCoupon")
    @ApiOperation("回滚活动权益")
    public BizResult useCoupon(@RequestBody UseCouponRequest request) {
        return xtdService.useCoupon(request);
    }


    /**
     * 获取用户运动数据和经纬度，用户昵称等
     * @return
     */
    @PostMapping(value = "/GreenIntegral/GetWeChatData")
    @ApiOperation("获取用户运动数据和经纬度等")
    public BizResult<WeChatDataDto> getWeChatData(@RequestBody GetWeChatDataRequest request) {
        return xtdService.getWeChatData(request);
    }

    /**
     * 绿心变更
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/Modify")
    @ApiOperation("变更绿心")
    public  BizResult   modifyGreenIntegral(@RequestBody ModifyGreenIntegralRequest request){
        return xtdService.modifyGreenIntegral(request);
    }
    /**
     * 当前可用绿心
     * @return
     */
    @PostMapping(value = "/GreenIntegral/GetUsableGreenIntegral")
    @ApiOperation("当前可用绿心")
    public BizResult<UsableGreenIntegralDto>  getUsableGreenIntegral(@RequestBody GetWeChatDataRequest request){
        return xtdService.getUsableGreenIntegral(request);
    }

    /**
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/PushLvMiaoParking")
    @ApiOperation("当前可用绿心")
    public BizResult pushLvMiaoParking(@RequestBody MQPayParkFeeRequest request){
        return xtdService.pushLvMiaoParking(request);
    }


    /**
     * Service API
     * 开发平台接口
     * 朗廷来查询朗廷会员是否参加过活动
     */
    @PostMapping(value = "/OpenAPI/QueryMemberHasJoinActivity")
    @ApiOperation("查询朗廷会员是否参加过活动")
    public BizResult<Boolean> queryMemberHasJoinActivity(@RequestBody GetMemberHasJoinActivityRequest request){
        return xtdService.getMemberHasJoinActivity(request);
    }


    //region 会籍

    /**
     * 会籍查询
     * @param request
     * @return
     */
    @PostMapping(value = "/GetMemberHjProject")
    @ApiOperation("会籍查询")
    public BizResult<MemberHjProjectDto> GetMemberHjProject(@RequestBody GetMemberHjProjectRequest request) throws JsonProcessingException {

        return xtdService.getMemberHjProject(request);
    }

    /**
     * 获取绑定车牌
     * @param request
     * @return
     */
    @PostMapping(value = "/GetVipBindCard")
    @ApiOperation("获取绑定车牌")
    public BizResult<List<VipBindCardDto>> GetVipBindCard(@RequestBody GetVipBindCardRequest request){
        return xtdService.getVipBindCard(request);
    }

    /**
     * 等级变更事件
     *
     * @param request
     * @return
     */
    @PostMapping("MQGradeChange")
    @ApiOperation("等级变更事件")
    public BizResult MQGradeChange(@RequestBody MQGradeChangeRequest request) {
        return xtdService.mqGradeChange(request);
    }
    //endregion

    //region 商户定制

    /**
     * 同步商户数据到ShopExtraField表
     * @param mallID 商场ID
     * @return 操作结果
     */
    @PostMapping("SyncShopExtraField")
    @ApiOperation("同步商户数据")
    public BizResult syncShopExtraField(@RequestParam("MallID") Long mallID) {
        if (mallID == null || mallID <= 0) {
            return new BizResult(0, "MallID不能为空");
        }
        return xtdService.syncShopExtraField(mallID);
    }

    /**
     * 同步一级业态分类到 XTDShopCategory 表
     * @param mallID 商场ID
     * @return 操作结果
     */
    @PostMapping("SyncShopCategory")
    @ApiOperation("同步一级业态分类数据")
    public BizResult syncShopCategory(@RequestParam("MallID") Long mallID) {
        if (mallID == null || mallID <= 0) {
            return new BizResult(0, "MallID不能为空");
        }
        return xtdService.syncShopCategory(mallID);
    }

    /**
     * 全量同步：先同步商户数据到 ShopExtraField，再同步一级业态分类到 ShopCategory
     * ShopCategory 的商户数量依赖 ShopExtraField，需按顺序执行
     * @param mallID 商场ID
     * @return 操作结果
     */
    @PostMapping("SyncShopData")
    @ApiOperation("全量同步商户及业态数据")
    public BizResult syncShopData(@RequestParam("MallID") Long mallID) {
        if (mallID == null || mallID <= 0) {
            return new BizResult(0, "MallID不能为空");
        }
        xtdService.syncShopExtraField(mallID);
        xtdService.syncShopCategory(mallID);
        return new BizResult();
    }

    //endregion
}
