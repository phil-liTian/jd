package com.jd.mallcoo.custom.host.open.web.controller;

import com.fasterxml.jackson.core.JsonProcessingException;
import com.jd.mallcoo.custom.contract.base.*;
import com.jd.mallcoo.custom.contract.dto.xtd.MemberHjProjectDto;
import com.jd.mallcoo.custom.contract.dto.xtd.exchangePoints.XTDDoExChangeRequest;
import com.jd.mallcoo.custom.contract.dto.xtd.exchangePoints.XTDExChangeRuleResponse;
import com.jd.mallcoo.custom.contract.dto.xtd.exchangePoints.XTDExchangeRecordPageRequest;
import com.jd.mallcoo.custom.contract.dto.xtd.greenintegral.*;
import com.jd.mallcoo.custom.contract.dto.xtd.shop.ShopExtraFieldDto;
import com.jd.mallcoo.custom.contract.dto.xtd.shop.ShopCategoryCountDto;
import com.jd.mallcoo.custom.contract.dto.xtd.shop.ShopExtraFieldListItemDto;
import com.jd.mallcoo.custom.contract.dto.xtd.styleinvitenew.*;
import com.jd.mallcoo.custom.contract.request.common.ComponentRequest;
import com.jd.mallcoo.custom.contract.dto.xtd.contentconfig.XTDContentConfigDto;
import com.jd.mallcoo.custom.contract.request.xtd.*;
import com.jd.mallcoo.custom.contract.request.xtd.langting.QueryLTMemberInfoRequest;
import com.jd.mallcoo.custom.contract.request.xtd.langting.QueryMemberHasJoinActivityRequest;
import com.jd.mallcoo.custom.contract.request.xtd.langting.SyncMemberInfoRequest;
import com.jd.mallcoo.custom.contract.request.xtd.shop.GetShopRecommendRequest;
import com.jd.mallcoo.custom.contract.request.xtd.shop.ShopExtraFieldListRequest;
import com.jd.mallcoo.custom.contract.request.xtd.shop.ShopExtraFieldGetRequest;
import com.jd.mallcoo.custom.contract.request.xtd.styleinvitenew.*;
import com.jd.mallcoo.custom.contract.response.xtd.QueryLTMemberInfoResponse;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.contract.response.xtd.XTDServiceResponse;
import com.jd.mallcoo.custom.core.service.custom.XTDService;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.exchangePoints.XTDExchangePointsRecord;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.LoginUtil;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-08-12
 */
@RestController
@Api(tags = "新天地")
@RequestMapping("XTD")

public class XTDController extends BaseController {
    @Autowired
    private XTDService xtdService;
    //region 绿色值

    /**
     * 获取用户信息
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/GetGreenUserInfo")
    @ApiOperation("获取用户信息")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<GreenUserDto> getGreenUserInfo(@RequestBody BaseMallIDRequest request) {
        return xtdService.getGreenUserInfo(request);
    }

    /**
     * 可领取的绿心
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/GetCanReceiveIntegral")
    @ApiOperation("可领取的绿心")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<List<CanReceiveIntegralDto>> getCanReceiveIntegral(@RequestBody BaseMallIDRequest request) {
        return xtdService.getCanReceiveIntegral(request);
    }

    /**
     * 领取绿心
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/ReceiveIntegral")
    @ApiOperation("领取绿心")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult receiveIntegral(@RequestBody IdRequest request) {
        return xtdService.receiveIntegral(request);
    }

    /**
     * 获取首页配置
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/GetGreenPage")
    @ApiOperation("获取首页配置")
    public BizResult getGreenPage(@RequestBody BaseMallIDRequest request) {
        return xtdService.getGreenPage(request);
    }

    /**
     * 获取个人中心配置
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/GetGreenCenterPage")
    @ApiOperation("获取个人中心配置")
    public BizResult getGreenCenterPage(@RequestBody BaseMallIDRequest request) {
        return xtdService.getGreenCenterPage(request);
    }

    /**
     * 获取攻略页配置
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/getGreenStrategyPage")
    @ApiOperation("获取攻略页配置")
    public BizResult getGreenStrategyPage(@RequestBody BaseMallIDRequest request) {
        return xtdService.getGreenStrategyPage(request);
    }

    /**
     * 贡献排行榜
     *默认返回50条，不支持分页（由于慢查询2025年9月19号调整）
     * @param request 入参
     * @return 返回值
     */
    @PostMapping(value = "/GreenIntegral/GetContributeRankingList")
    @ApiOperation("贡献排行榜")
    public BizResult<Pager<UserRankingDto>> getContributeRankingList(@RequestBody BaseMallIDRequest request) {
        return xtdService.getContributeRankingList(request);
    }

    /**
     * 积分排行榜
     *默认返回50条，不支持分页（由于慢查询2025年9月19号调整）
     * @param request 入参
     * @return  返回值
     */
    @PostMapping(value = "/GreenIntegral/GetGreenIntegralRankingList")
    @ApiOperation("积分排行榜")
    public BizResult<Pager<UserRankingDto>> getGreenIntegralRankingList(@RequestBody GreenIntegralRankingListRequest request) {
        return xtdService.getGreenIntegralRankingList(request);
    }

    /**
     * 获取积分明细
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/GetGreenIntegralChangeRecordList")
    @ApiOperation("获取积分变更明细")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    private BizResult<Pager<BaseGreenIntegralChangeRecordDto>> getGreenIntegralChangeRecordList(@RequestBody BasePageRequest request) {
        return xtdService.getGreenIntegralChangeRecordList(request);
    }

    /**
     * 获取积分明细详情
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/GetGreenIntegralChangeRecord")
    @ApiOperation("获取积分明细详情")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    private BizResult<GreenIntegralChangeRecordDto> getGreenIntegralChangeRecord(@RequestBody IdRequest request) {
        return xtdService.getGreenIntegralChangeRecord(request);
    }

    /**
     * 获取绿心兑换规则
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/GetGreenIntegralExchangeRule")
    @ApiOperation("获取绿心兑换规则")
    public BizResult<GreenIntegralExchangeRuleDto> getGreenIntegralExchangeRule(@RequestBody BaseMallIDRequest request) {
        return xtdService.getGreenIntegralExchangeRule(request);
    }

    /**
     * 兑换绿心
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/GreenIntegralExchange")
    @ApiOperation("兑换绿心")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult greenIntegralExchange(@RequestBody GreenIntegralExchangeRequest request) {
        return xtdService.greenIntegralExchange(request);
    }

    /**
     * 获取捐赠活动
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/GetDonationProjectList")
    @ApiOperation("获取捐赠活动")
    public BizResult<Pager<DonationProjectDto>> getDonationProjectList(@RequestBody BasePageRequest request) {
        return xtdService.getDonationProjectList(request);
    }

    /**
     * 获取捐赠活动详情
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/GetDonationProject")
    @ApiOperation("获取捐赠活动详情")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<DonationProjectDto> GetDonationProject(@RequestBody IdRequest request) {
        return xtdService.GetDonationProject(request);
    }

    /**
     * 捐赠
     *
     * @return
     */
    @PostMapping(value = "/GreenIntegral/Donate")
    @ApiOperation("捐赠")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult donate(@RequestBody DonateRequest request) {
        return xtdService.donate(request);
    }

    /**
     * 获取证书列表
     *
     * @return
     */
    @PostMapping(value = "/GreenIntegral/GetDonationCertificateList")
    @ApiOperation("获取证书列表")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Pager<DonationCertificateDto>> getDonationCertificateList(@RequestBody DonationCertificateRequest request) {
        return xtdService.getDonationCertificateList(request);
    }

    /**
     * 获取绿色公约商场
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/GetGreenConventionShopList")
    @ApiOperation("获取绿色公约商户")
    public BizResult<Pager<BaseGreenConventionShopDto>> getGreenConventionShopList(@RequestBody GreenConventionShopListRequest request) {
        return xtdService.getGreenConventionShopList(request);
    }

    /**
     * 获取公约商户详情
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/GetGreenConventionShop")
    @ApiOperation("获取公约商户详情")
    public BizResult<GreenConventionShopDto> getGreenConventionShop(@RequestBody IdRequest request) {
        return xtdService.getGreenConventionShop(request);
    }

    /**
     * 获取公约商户名称
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/GetGreenConventionShopNameList")
    @ApiOperation("获取公约商户名称")
    public BizResult<List<String>> getGreenConventionShopNameList(@RequestBody BaseMallIDRequest request) {
        return xtdService.getGreenConventionShopNameList(request);
    }

    /**
     * 获取公约全局配置
     *
     * @return
     */
    @PostMapping(value = "/GreenIntegral/GetGreenConventionShopPageConfig")
    @ApiOperation("获取公约全局配置(公约列表页的推荐位)")
    public BizResult<GreenConventionShopPageConfigDto> getGreenConventionShopPageConfig(@RequestBody BaseMallIDRequest request) {
        return xtdService.getGreenConventionShopPageConfig(request);
    }
    //region 积分换礼

    /**
     * 获取积分换礼全局配置
     *
     * @return
     */
    @PostMapping(value = "/GreenIntegral/GetGreenGiftPageConfig")
    @ApiOperation("获取积分换礼全局配置")
    public BizResult getGreenGiftPageConfig(@RequestBody BaseMallIDRequest request) {
        return xtdService.getGreenGiftPageConfig(request);
    }
    //endregion
    //region 活动

    /**
     * 获取活动全局配置
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/GetGreenActivityPageConfig")
    @ApiOperation("获取活动全局配置")
    public BizResult getGreenActivityPageConfig(@RequestBody BaseMallIDRequest request) {
        return xtdService.getGreenActivityPageConfig(request);
    }
    //endregion
    //region 优惠核心优惠规则

    /**
     * 获取金额兑换比列
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/GetAmountExchangeRule")
    @ApiOperation("获取金额兑换比列")
    public BizResult<AmountExchangeRuleDto> getAmountExchangeRule(@RequestBody BaseMallIDRequest request) {
        return xtdService.getAmountExchangeRule(request);
    }
    //endregion
    //endregion

    //region styleⅡ活动定制

    /**
     * 获取邀新配置
     * @return
     */
    @PostMapping(value = "/StyleInviteNew/GetInviteNewConfig")
    @ApiOperation("获取邀新配置")
    public BizResult<InviteNewConfigDto>  getInviteNewConfig(@RequestBody BaseMallIDRequest request){
        return xtdService.getInviteNewConfig(request);
    }
    /**
     * 获取邀新活动列表
     * @return
     */
    @PostMapping(value = "/StyleInviteNew/GetInviteNewActivityList")
    @ApiOperation("获取邀新活动")
    public  BizResult<Pager<BaseInviteNewActivityDto>>  getInviteNewActivityList(@RequestBody BasePageRequest request){
        return xtdService.getInviteNewActivityList(request);
    }

    /**
     *获取邀新活动详情
     * @param request
     * @return
     */
    @PostMapping(value = "/StyleInviteNew/GetInviteNewActivity")
    @ApiOperation("获取邀新活动详情")
    public BizResult<InviteNewActivityDto> getInviteNewActivity(@RequestBody IdRequest request){
        return xtdService.getInviteNewActivity(request);
    }

    /**
     * 获取分享编号
     * @return
     */
    @PostMapping(value = "/StyleInviteNew/GetInviteNewShareNo")
    @ApiOperation("获取分享编号")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<String> getInviteNewShareNo(@RequestBody InviteNewShareNoRequest request){
        return xtdService.getInviteNewShareNo(request);
    }


    /**
     * 根据分享编号查询商户券记录
     * @param request
     * @return
     */
    @PostMapping(value = "/StyleInviteNew/GetRecordByShareNo")
    @ApiOperation("根据分享编号查询商户券记录")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult getRecordByShareNo(@RequestBody RecordByShareNoRequest request){
        return xtdService.getRecordByShareNo(request);
    }
    /**
     * 领取券
     * @param request
     * @return
     */
    @PostMapping(value = "/StyleInviteNew/ReceiveCoupon")
    @ApiOperation("领取券")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult receiveCoupon(@RequestBody ReceiveCouponRequest request){
        return xtdService.receiveCoupon(request);
    }

    /**
     * 获取分享记录
     * @return
     */
    @PostMapping(value = "/StyleInviteNew/GetShareRecord")
    @ApiOperation("获取分享记录")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public  BizResult<Pager<ShareRecordDto>> getShareRecord(@RequestBody ShareRecordRequest request){
        return xtdService.getShareRecord(request);
    }

    /**
     * 获取分享和核销的数量
     * @param request
     * @return
     */
    @PostMapping(value = "/StyleInviteNew/GetShareRecordCount")
    @ApiOperation("获取分享和核销的数量")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<RecordCountDto> getShareRecordCount(@RequestBody ShareRecordCountRequest request){
        return xtdService.getShareRecordCount(request);
    }
    //region 重发奖励

    /**
     * 重发奖励
     * @param request
     * @return
     */
    @PostMapping(value = "/StyleInviteNew/ReissueRewards")
    @ApiOperation("重发奖励")
    public BizResult reissueRewards(@RequestBody IdRequest request){
        return xtdService.reissueRewards(request);
    }
    //endregion
    //endregion

    //region 存储用户运动数据和经纬度

    /**
     * 存储用户运动数据和经纬度
     * @param request
     * @return
     */
    @PostMapping(value = "/GreenIntegral/BindWeChatData")
    @ApiOperation("存储用户运动数据和经纬度")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult bindWeChatData(@RequestBody BindWeChatDataRequest request){
        return  xtdService.bindWeChatData(request);
    }
    //endregion
    @Autowired
    private AsyncService asyncService;
    //region 刷数据
    @GetMapping(value = "/GreenIntegral/InitIntegralUser")
    @ApiOperation("刷数据")
    public BizResult InitIntegralUser() {
        asyncService.asyncDo(() -> {
            xtdService.InitIntegralUser();
        });
        return new BizResult();

    }
    //endregion

    //region 员工领券
    /**
     * 领取券
     * @return
     */
    @PostMapping(value = "/ReceiveCouponByEmployee")
    @ApiOperation("员工领券")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public  BizResult receiveCouponByEmployee(@RequestBody EmployeeReceiveCouponRequest request){
        return  xtdService.receiveCouponByEmployee(request);
    }
    //endregion


    //region 朗廷酒店会员

    /**
     * 给会员打标签
     */
    @PostMapping(value = "/addMemberTag")
    @ApiOperation("给会员打标签")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> addMemberTag(@RequestBody BaseUserIdRequest request){
        return xtdService.addMemberTag(request);
    }


    /**
     * 查询朗廷会员信息
     */
    @PostMapping(value = "/queryLTMemberInfo")
    @ApiOperation("查询朗廷会员信息")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<QueryLTMemberInfoResponse> queryLTMemberInfo(@RequestBody QueryLTMemberInfoRequest request){
        return xtdService.queryLTMemberInfo(request);
    }


    /**
     * 查询MallCoo会员是否参加过活动
     * MallCoo 会员身份调用朗廷接口查询
     */
    @PostMapping(value = "/queryMemberHasJoinActivity")
    @ApiOperation("查询MallCoo会员是否参加过活动")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> queryMemberHasJoinActivity(@RequestBody QueryMemberHasJoinActivityRequest request){
        return xtdService.queryMemberHasJoinActivity(request);
    }


    /**
     * 同步朗廷会员等级信息 到 新天地
     */
    @PostMapping(value = "/syncMemberToXTD")
    @ApiOperation("同步朗廷会员等级信息 到 新天地")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> syncMemberToXTD(@RequestBody SyncMemberInfoRequest request){
        return xtdService.syncMemberToXTD(request);
    }

    //endregion
    //region 会籍调整
    /**
     * 获取会籍
     */
    @PostMapping(value = "/GetMemberHjProject")
    @ApiOperation("获取会籍")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<MemberHjProjectDto> getMemberHjProject(@RequestBody GetMemberHjProjectRequest request) throws JsonProcessingException {
        request.setUserId(LoginUtil.getUserId());
        return xtdService.getMemberHjProject(request);
    }


    /**
     * 会籍调整
     */
    @PostMapping(value = "/UpdateMemberHjProject")
    @ApiOperation("会籍调整")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult updateMemberHjProject(@RequestBody UpdateMemberHjProjectRequest request) throws JsonProcessingException {
        return xtdService.updateMemberHjProject(request);
    }
    //endregion

    //region 商户定制

    /**
     * 获取商户额外字段列表
     * @param request 分页查询请求
     * @return 分页结果
     */
    @PostMapping(value = "/Shop/GetShopExtraFieldList")
    @ApiOperation("获取商户额外字段列表")
    public BizResult<Pager<ShopExtraFieldListItemDto>> getShopExtraFieldList(@RequestBody ShopExtraFieldListRequest request) {
        return xtdService.getShopExtraFieldList(request);
    }

    /**
     * 获取商户额外字段详情
     * @param request 包含 MallID 和 id
     * @return 详情
     */
    @PostMapping(value = "/Shop/GetShopExtraField")
    @ApiOperation("获取商户额外字段详情")
    public BizResult<ShopExtraFieldDto> getShopExtraField(@RequestBody ShopExtraFieldGetRequest request) {
        return xtdService.getShopExtraField(request);
    }

    /**
     * 获取一级业态商户数量
     * 通过 MallClient.GetMallCategoryList 获取商场下一级业态，再从 XTDShopExtraField 表统计各业态商户数量，
     * 最前面插入一行"全部"（CategoryID=0）汇总当前商场未删除的商户总数。
     * 结果缓存一天。
     * @param request 包含 MallID
     * @return 一级业态商户数量列表（第一行为"全部"汇总）
     */
    @PostMapping(value = "/Shop/GetShopCategoryList")
    @ApiOperation("获取一级业态分类列表（含商户数量、增值服务）")
    public BizResult<List<ShopCategoryCountDto>> getShopCategoryList(@RequestBody BaseMallIDRequest request) {
        return xtdService.getShopCategoryList(request);
    }

    /**
     * 获取推荐商户列表
     * 按二级业态优先、一级业态次之的逻辑，按 Rank 权重降序返回指定数量的商户
     * @param request 包含 MallID、commercialTypeID、subCommercialTypeID、count
     * @return 推荐商户列表
     */
    @PostMapping(value = "/Shop/GetShopRecommendList")
    @ApiOperation("获取推荐商户列表（按业态优先级补足数量）")
    public BizResult<List<ShopExtraFieldListItemDto>> getShopRecommendList(@RequestBody GetShopRecommendRequest request) {
        return xtdService.getShopRecommendList(request);
    }

    //endregion

    /**
     * 获取停车场配置列表
     * 返回商场下已启用的停车场列表，供小程序展示停车场信息
     *
     * @param request 包含 MallID，可选 Name 和 Status 筛选
     * @return 停车场配置列表
     */
    @PostMapping(value = "/Park/GetParkExtendList")
    @ApiOperation("获取停车场配置列表")
    public BizResult<List<com.jd.mallcoo.custom.contract.dto.xtd.XTDParkExtendDto>> getParkExtendList(
            @RequestBody com.jd.mallcoo.custom.contract.request.xtd.park.GetParkExtendListRequest request) {
        return getResult(x -> xtdService.getParkExtendList(x), request);
    }

    //endregion

    //region 服务管理（C端）

    /**
     * 获取主服务列表（含关联的 Content 服务模块）
     *
     * @param request 包含 MallID
     * @return 主服务列表
     */
    @PostMapping(value = "/GetServiceList")
    @ApiOperation("获取主服务列表")
    public BizResult<List<XTDServiceResponse>> getServiceList(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> xtdService.getServiceList(x), request);
    }

    //endregion

    //region 车场首页配置

    /**
     * 获取车场首页配置(tab菜单 + 金刚位)
     *
     * @return
     */
    @PostMapping("/GetParkHomeComponent")
    @ApiOperation("获取车场首页配置")
    public Object getParkHomeComponent(@RequestBody ComponentRequest request) throws JsonProcessingException {
        return xtdService.getParkHomeComponent(request);
    }

    /**
     * 获取社区巴士配置（富文本）
     *
     * @return
     */
    @PostMapping("/GetCommunityBusConfig")
    @ApiOperation("获取社区巴士配置")
    public BizResult<String> getCommunityBusConfig(@RequestBody BaseMallIDRequest request) {
        return xtdService.getCommunityBusConfig(request);
    }

    //endregion

    //region 内容配置

    /**
     * 获取内容配置详情
     *
     * @param request 入参（MallID + id）
     * @return 返回值
     */
    @PostMapping(value = "/ContentConfig/Get")
    @ApiOperation("获取内容配置详情")
    public BizResult<XTDContentConfigDto> getContentConfig(@RequestBody IdRequest request) {
        return xtdService.getContentConfig(request);
    }

    //endregion

    //region 住宅积分转化

    /**
     * 积分兑换规则查询
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/exChangeRule")
    @ApiOperation("住宅积分转化-积分兑换规则查询")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<XTDExChangeRuleResponse> exChangeRule(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> xtdService.exChangeRule(x), request);
    }

    /**
     * 积分兑换
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/doExChange")
    @ApiOperation("住宅积分转化-积分兑换")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> doExChange(@RequestBody XTDDoExChangeRequest request) {
        return getResult(x -> xtdService.doExChange(x), request);
    }

    /**
     * 当前用户兑换记录分页查询
     *
     * @param request
     * @return
     */
    @PostMapping(value = "/exchangeRecordList")
    @ApiOperation("住宅积分转化-当前用户兑换记录分页查询")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Pager<XTDExchangePointsRecord>> exchangeRecordList(@RequestBody XTDExchangeRecordPageRequest request) {
        return getResult(x -> xtdService.exchangeRecordList(x), request);
    }

    //endregion
}
