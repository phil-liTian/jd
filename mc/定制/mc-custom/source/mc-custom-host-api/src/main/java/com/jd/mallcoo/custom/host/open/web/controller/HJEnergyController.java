package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.hj.CertificateInterfacesMKResponse;
import com.jd.mallcoo.custom.contract.dto.hj.GetWeChatStepInfoResponse;
import com.jd.mallcoo.custom.contract.request.hjEnergy.*;
import com.jd.mallcoo.custom.contract.response.hjenergy.*;
import com.jd.mallcoo.custom.core.service.custom.HJEnergyRankService;
import com.jd.mallcoo.custom.core.service.custom.HJEnergyApiService;
import com.jd.mallcoo.custom.core.service.custom.HJService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.LoginUtil;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;
import reactor.util.function.Tuple2;

import javax.validation.Valid;
import java.util.List;

@RestController
@Api(tags = "荟聚绿能API")
@RequestMapping("HJEnergy")
public class HJEnergyController extends BaseController{

    @Autowired
    private HJEnergyApiService energyService;
    @Autowired
    private HJService hjService;
    @Autowired
    private HJEnergyRankService energyRankService;

    @ApiOperation("查询是否为办公会员")
    @RequestMapping(value = "/GetOfficeMember", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> getOfficeMember(@RequestBody @Valid BaseUserIdRequest request){
        return getResult(x -> energyService.getOfficeMember(x), request);
    }


    @ApiOperation("查询用户绿能账户信息")
    @RequestMapping(value = "/GetUserEnergyInfo", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetUserEnergyInfoResponse> GetUserEnergyInfo(@RequestBody @Valid GetUserEnergyInfoRequest request){
        return getResult(x -> energyService.getUserEnergyInfo(x), request);
    }

    @ApiOperation("查询绿能配置信息")
    @RequestMapping(value = "/GetGreenEnergyConfig", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<GetGreenEnergyConfigResponse> GetGreenEnergyConfig(@RequestBody @Valid BaseUserIdRequest request){
        return getResult(x -> energyService.getGreenEnergyConfig(x), request);
    }


    @ApiOperation("查询绿能清零提示")
    @RequestMapping(value = "/GetClearTip", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetClearTipResponse> GetClearTip(@RequestBody @Valid BaseUserIdRequest request){
        return getResult(x -> energyService.getClearTip(x), request);
    }

    @ApiOperation("查询绿能树苗配置信息")
    @RequestMapping(value = "/GetEnergyTreeConfig", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<GetEnergyTreeConfigResponse> GetEnergyTreeConfig(@RequestBody @Valid BaseUserIdRequest request){
        return getResult(x -> energyService.getEnergyTreeConfig(x), request);
    }

    @ApiOperation("待领取能量")
    @RequestMapping(value = "/GetAvailableEnergy", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<GetAvailableEnergyResponse>> GetAvailableEnergy(@RequestBody @Valid BaseUserIdRequest request){
        return getResult(x -> energyService.getAvailableEnergy(x), request);
    }


    @ApiOperation("领取能量")
    @RequestMapping(value = "/ReceiveEnergy", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<String> ReceiveEnergy(@RequestBody @Valid ReceiveEnergyRequest request){
        request.setUserId(LoginUtil.getUserId());
        ReceiveEnergyResponse response = energyService.receiveEnergy(request);
        return new BizResult<>(response.getEnergyMessage());
//        return getResult(x -> energyService.receiveEnergy(x), request);
    }

    @ApiOperation("领取能量V2【增加是否弹框返回值】")
    @RequestMapping(value = "/ReceiveEnergyV2", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<ReceiveEnergyResponse> ReceiveEnergyV2(@RequestBody @Valid ReceiveEnergyRequest request){
        return getResult(x -> energyService.receiveEnergy(x), request);
    }

    @ApiOperation("获取绿能弹框信息")
    @RequestMapping(value = "/GetTreeSaplingPop", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<GetTreeSaplingPopResponse>> GetTreeSaplingPop(@RequestBody @Valid BaseUserIdRequest request){
        return getResult(x -> energyService.getTreeSaplingPop(x), request);
    }

    @ApiOperation("弹框确认")
    @RequestMapping(value = "/PopConfirm", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> PopConfirm(@RequestBody @Valid PopConfirmByIDRequest request){
        return getResult(x -> energyService.popConfirm(x), request);
    }



    @ApiOperation("任务列表")
    @RequestMapping(value = "/GetTaskList", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<Pager<GetTaskListResponse>> GetTaskList(@RequestBody @Valid GetTaskListRequest request){
        return getResult(x -> energyService.getTaskList(x), request);
    }

    @ApiOperation("消费任务列表")
    @RequestMapping(value = "/GetConsumptionTaskList", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<GetConsumptionTaskResponse> GetConsumptionTaskList(@RequestBody @Valid BaseMallIDRequest request){
        return getResult(x -> energyService.getConsumptionTaskList(x), request);
    }

    @ApiOperation("绿能排行榜")
    @RequestMapping(value = "/GetEnergyRankList", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Pager<GetEnergyRankResponse>> GetEnergyRankList(@RequestBody @Valid GetEnergyRankListRequest request){
        if(request.isOfficeMemberQuarterly()){
            return getResult(x -> energyRankService.getEnergyRankList(x), request);
        }
        return getResult(x -> energyService.getEnergyRankList(x), request);
    }

    @ApiOperation("我的排行")
    @RequestMapping(value = "/GetMyEnergyRank", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetEnergyRankResponse> GetMyEnergyRank(@RequestBody @Valid GetMyEnergyRankRequest request){
        if(request.isOfficeMemberQuarterly()){
            return getResult(x -> energyRankService.getMyEnergyRank(x), request);
        }
        return getResult(x -> energyService.getMyEnergyRank(x), request);
    }

    @ApiOperation("查询活动攻略")
    @RequestMapping(value = "/GetActivityGuide", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<String> GetActivityGuide(@RequestBody @Valid BaseMallIDRequest request){
        return getResult(x -> energyService.getActivityGuide(x), request);
    }

    @ApiOperation("减碳明细")
    @RequestMapping(value = "/GetUserCarbonList", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetCarbonResponse> GetCarbonList(@RequestBody @Valid GetEnergyRankListRequest request){
        return getResult(x -> energyService.getCarbonList(x), request);
    }

    @ApiOperation("能量明细")
    @RequestMapping(value = "/GetUserEnergyList", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetUserEnergyResponse> GetUserEnergyList(@RequestBody @Valid GetEnergyRankListRequest request){
        return getResult(x -> energyService.getUserEnergyList(x), request);
    }

    @ApiOperation("能量明细详情")
    @RequestMapping(value = "/GetUserEnergyDetail", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetUserEnergyDetailResponse> GetUserEnergyDetail(@RequestBody @Valid IdRequest request){
        return getResult(x -> energyService.getUserEnergyDetail(x), request);
    }

    @ApiOperation("兑换树苗")
    @RequestMapping(value = "/ExchangeSapling", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> ExchangeSapling(@RequestBody @Valid ExchangeSaplingRequest request){
        return getResult(x -> energyService.exchangeSapling(x), request);
    }


    @ApiOperation("查询兑换记录")
    @RequestMapping(value = "/GetExchangeList", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetExchangeInfoResponse> GetExchangeList(@RequestBody @Valid GetEnergyRankListRequest request){
        return getResult(x -> energyService.getExchangeList(x), request);
    }


    @ApiOperation("查询邀新人信息")
    @RequestMapping(value = "/GetInvitedUser", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<InvitedUserResponse> GetInvitedUser(@RequestBody @Valid InviteNewHelpRequest request){
        return getResult(x -> energyService.getInvitedUser(x), request);
    }

    @ApiOperation("邀新助力")
    @RequestMapping(value = "/InviteNewHelp", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> InviteNewHelp(@RequestBody @Valid InviteNewHelpRequest request){
        return getResult(x -> energyService.inviteNewHelp(x), request);
    }

    @ApiOperation("查询是否已助力")
    @RequestMapping(value = "/HasHelp", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> HasHelp(@RequestBody @Valid InviteNewHelpRequest request){
        return getResult(x -> energyService.hasHelp(x), request);
    }

    @ApiOperation("邀请好友记录")
    @RequestMapping(value = "/GetInviteList", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Pager<GetUserInviteResponse>> GetInviteList(@RequestBody @Valid GetEnergyRankListRequest request){
        return getResult(x -> energyService.getInviteList(x), request);
    }

    @ApiOperation("兑换积分")
    @RequestMapping(value = "/ExchangeBonus", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Long> ExchangeBonus(@RequestBody @Valid ExchangeSaplingRequest request){
        return getResult(x -> energyService.exchangeBonus(x), request);
    }

    @ApiOperation("兑换碳")
    @RequestMapping(value = "/ExchangeCarbon", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Double> ExchangeCarbon(@RequestBody @Valid ExchangeSaplingRequest request){
        return getResult(x -> energyService.exchangeCarbon(x), request);
    }


    @ApiOperation("兑换公益金")
    @RequestMapping(value = "/ExchangeFund", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Long> ExchangeFund(@RequestBody @Valid ExchangeSaplingRequest request){
        return getResult(x -> energyService.exchangeFund(x), request);
    }


    @ApiOperation("任务详情")
    @RequestMapping(value = "/GetTaskDetail", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<GetTaskDetailResponse> GetTaskDetail(@RequestBody @Valid GetTaskDetailRequest request){
        return getResult(x -> energyService.getTaskDetail(x), request);
    }

    @ApiOperation("邀新任务详情")
    @RequestMapping(value = "/GetInviteTaskDetail", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<GetInviteTaskDetailResponse> GetInviteTaskDetail(@RequestBody @Valid BaseMallIDRequest request){
        return getResult(x -> energyService.getInviteTaskDetail(x), request);
    }

    @ApiOperation("查询任务关联[活动列表、文章列表]")
    @RequestMapping(value = "/GetTaskAssociationList", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public BizResult<List<ExternalTaskInfoDetailDto>> GetTaskAssociationList(@RequestBody @Valid GetTaskAssociationListRequest request){
        return getResult(x -> energyService.getTaskAssociationList(x), request);
    }

    @ApiOperation("完成任务")
    @RequestMapping(value = "/CompleteTask", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Integer> CompleteTask(@RequestBody @Valid CompleteTaskRequest request){
        return getResult(x -> energyService.completeTask(x), request);
    }

    @ApiOperation("任务记录")
    @RequestMapping(value = "/GetTaskProgressList", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetTaskProgressResponse> GetTaskProgressList(@RequestBody @Valid GetTaskProgressListRequest request){

        return getResult(x -> energyService.getTaskProgressList(x), request);
    }

    @PostMapping("certificateInterfacesMK")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<CertificateInterfacesMKResponse> certificateInterfacesMK(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> hjService.certificateInterfacesMK(x), request);
    }

    @ApiOperation("获取微信步数")
    @RequestMapping(value = "/GetWeChatStepInfo", method = RequestMethod.POST)
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GetWeChatStepInfoResponse> GetWeChatStepInfo(@RequestBody @Valid GetWeChatDataRequest request){
        return getResult(x -> energyService.getWeChatStepInfo(x), request);
    }




}
