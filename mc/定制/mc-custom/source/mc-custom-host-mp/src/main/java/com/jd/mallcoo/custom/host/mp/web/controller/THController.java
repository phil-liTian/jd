package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.host.mp.web.advice.FileType;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.dto.tianhuan.*;
import com.jd.mallcoo.custom.mp.contract.dto.tianhuan.nationalCoupon.*;
import com.jd.mallcoo.custom.mp.contract.dto.tianhuan.xingdong.*;
import com.jd.mallcoo.custom.mp.contract.request.tianhuan.nationalCoupon.*;
import com.jd.mallcoo.custom.mp.contract.request.tianhuan.xingdong.*;
import com.jd.mallcoo.custom.mpcore.client.bi.dto.UserTagResponseModel;
import com.jd.mallcoo.custom.mpcore.client.medal.MedalClient;
import com.jd.mallcoo.custom.mpcore.client.medal.dto.getMedalListByMallIDRequest;
import com.jd.mallcoo.custom.mpcore.service.custom.THService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.multipart.MultipartFile;

import java.io.IOException;
import java.io.InputStream;
import java.util.List;
@RestController
@RequestMapping("/TH")
@Api(tags = "天环接口")
public class THController extends BaseController {
    @Autowired
    private THService thService;

    @Autowired
    private MedalClient medalClient;

    @RequestMapping(value = "/CradBackGroundList", method = RequestMethod.POST)
    @ApiOperation("等级背景配置")
    @CheckPermission(PermissionList.THCradBackGround)
    public BizResult<List<CradBackGroundListResponse>> CradBackGroundList(@RequestBody CradBackGroundListRequest req){
        return getResult(x->thService.CradBackGroundList(x),req);
    }

    @RequestMapping(value = "/SaveCradBackGround", method = RequestMethod.POST)
    @ApiOperation("保存背景")
    @CheckPermission(PermissionList.THCradBackGround)
    public BizResult<Boolean> SaveCradBackGround(@RequestBody SaveCradBackGroundRequest req){
        return getResult(x->thService.SaveCradBackGround(x),req);
    }

    @RequestMapping(value = "/THPreferentialList", method = RequestMethod.POST)
    @ApiOperation("优惠列表")
    @CheckPermission(PermissionList.THPreferential)
    public BizResult<Pager<THPreferentialListResponse>> THPreferentialList(@RequestBody THPreferentialListRequest req){
        return getResult(x->thService.THPreferentialList(x),req);
    }

    @RequestMapping(value = "/savePreferential", method = RequestMethod.POST)
    @ApiOperation("保存优惠")
    @CheckPermission(PermissionList.THPreferential)
    public BizResult<Boolean> savePreferential(@RequestBody SavePreferentialRequest req){
        return getResult(x->thService.savePreferential(x),req);
    }

    @RequestMapping(value = "/delPreferential", method = RequestMethod.POST)
    @ApiOperation("删除优惠")
    @CheckPermission(PermissionList.THPreferential)
    public BizResult<Boolean> delPreferential(@RequestBody IdRequest req){
        return getResult(x->thService.delPreferential(x),req);
    }

    @RequestMapping(value = "/giftList", method = RequestMethod.POST)
    @ApiOperation("礼品列表")
    @CheckPermission(PermissionList.THGift)
    public BizResult<Pager<GiftListResponse>> giftList(@RequestBody GiftListRequest req){
        return getResult(x->thService.giftList(x),req);
    }


    @RequestMapping(value = "/saveGift", method = RequestMethod.POST)
    @ApiOperation("保存礼品")
    @CheckPermission(PermissionList.THGift)
    public BizResult<Boolean> saveGift(@RequestBody SaveGiftRequest req){
        return getResult(x->thService.saveGift(x),req);
    }

    @RequestMapping(value = "/delGift", method = RequestMethod.POST)
    @ApiOperation("删除礼品")
    @CheckPermission(PermissionList.THGift)
    public BizResult<Boolean> delGift(@RequestBody IdRequest req){
        return getResult(x->thService.delGift(x),req);
    }

    @RequestMapping(value = "/giftType", method = RequestMethod.POST)
    @ApiOperation("礼品类型")
    @CheckPermission(PermissionList.THGift)
    public BizResult<List<String>> delGift(@RequestBody BaseMallIDRequest req){
        return getResult(x->thService.giftType(x),req);
    }

    @RequestMapping(value = "/updateStatus", method = RequestMethod.POST)
    @CheckPermission(PermissionList.THGift)
    public BizResult<Boolean> updateStatus(@RequestBody BaseMallIDRequest req){
        return getResult(x->thService.updateStatus(x),req);
    }

    //region 全民惠
    /**
     * 分页获取活动数据
     * @param request
     * @return
     */
    @RequestMapping(value = "/NationalCoupon/GetActivityCategoryPageList", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THNationalCoupon})
    public BizResult<Pager<CategoryDto>> getActivityCategoryPageList(@RequestBody ActivityCategoryPageListRequest request){
         return thService.getActivityCategoryPageList(request);
    }

    /**
     * 更新活动
     * @return
     */
    @RequestMapping(value = "/NationalCoupon/UpdateActivityCategory", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THNationalCoupon})
    public BizResult updateActivityCategory(@RequestBody UpdateActivityCategoryRequest request){
        return thService.updateActivityCategory(request);
    }

    /**
     * 变更活动状态
     * @return
     */
    @RequestMapping(value = "/NationalCoupon/UpdateActivityCategoryStatus", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THNationalCoupon})
    public BizResult updateActivityCategoryStatus(@RequestBody UpdateStatusRequest request){
        return thService.updateActivityCategoryStatus(request);
    }

    /**
     * 获取分类详情
     * @return
     */
    @RequestMapping(value = "/NationalCoupon/GetCategory", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THNationalCoupon})
    public BizResult<CategoryDto> getCategory(@RequestBody BaseIdRequest  request){
        return thService.getCategory(request);
    }

    /**
     * 券分页接口
     * @return
     */
    @RequestMapping(value = "/NationalCoupon/GetActivityPageList", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THNationalCoupon})
    public  BizResult<Pager<BaseActivityDto>> getActivityPageList(@RequestBody ActivityPageListRequest request){
        return thService.getActivityPageList(request);
    }


    /**
     * 券分页接口
     * @return
     */
    @RequestMapping(value = "/NationalCoupon/GetActivitySelectPageList", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THNationalCoupon})
    public  BizResult<Pager<BaseActivityDto>> getActivitySelectPageList(@RequestBody ActivityPageListRequest request){
        return thService.getActivitySelectPageList(request);
    }
    /**
     * 券活动详情
     * @param request  券活动详情入参
     * @return 券活动详情返回值
     */
    @RequestMapping(value = "/NationalCoupon/GetActivity", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THNationalCoupon})
    public BizResult<ActivityDto> getActivity(@RequestBody BaseIdRequest request){
        return thService.getActivity(request);
    }
    /**
     * 编辑活动
     * @param request 编辑活动参数
     * @return 编辑活动返回值
     */
    @RequestMapping(value = "/NationalCoupon/UpdateActivity", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THNationalCoupon})
    public BizResult<String> updateActivity(@RequestBody UpdateActivityRequest request){
        return thService.updateActivity(request);
    }

    /**
     * 变更活动状态
     * @return 返回结果
     */
    @RequestMapping(value = "/NationalCoupon/UpdateActivityStatus", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THNationalCoupon})
    public BizResult<String> updateActivityStatus(@RequestBody UpdateActivityStatusRequest request){
        return thService.updateActivityStatus(request);
    }

    /**
     * 修改库存
     * @return 修改库存返回值
     */
    @RequestMapping(value = "/NationalCoupon/UpdateStockCount", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THNationalCoupon})
    public BizResult<String> updateStockCount(@RequestBody UpdateStockCountRequest request){
        return thService.updateStockCount(request);
    }
    /**
     * 修改权重
     * @return 返回值
     */
    @RequestMapping(value = "/NationalCoupon/UpdateRankCount", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THNationalCoupon})
    public BizResult<String> updateRankCount(@RequestBody UpdateRankCountRequest request){
        return thService.updateRankCount(request);
    }
    /**
     * 更新积分
     * @param request 更新积分入参
     * @return 返回值
     */
    @RequestMapping(value = "/NationalCoupon/UpdateBonus", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THNationalCoupon})
    public BizResult<String>  updateBonus(@RequestBody UpdateBonusRequest request){
        return thService.updateBonus(request);
    }
    /**
     * 获取商场的BI标签
     * @return 返回结果
     */
    @RequestMapping(value = "/NationalCoupon/GetMallBITag", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THNationalCoupon})
    public BizResult<List<UserTagResponseModel.TagModel>> getMallBITag(@RequestBody BaseMallIDRequest request){
        return thService.getMallBITag(request);
    }


    /**
     * 获取商场的BI标签
     * @return  获取商场的BI标签返回
     */
    @RequestMapping(value = "/NationalCoupon/ActivityPut", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THNationalCoupon})
    public BizResult<String> activityPut(@RequestBody ActivityPutRequest request){
        return thService.activityPut(request);
    }

    /**
     * 获取投放的券
     * @return 获取投放的券返回
     */
    @RequestMapping(value = "/NationalCoupon/GetNationalActivityPutList", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THNationalCoupon})
    public BizResult<List<ActivityPutDto>>  getNationalActivityPutList(@RequestBody NationalActivityPutListRequest request){
        return thService.getNationalActivityPutList(request);
    }

    /**
     * 获取投放的券
     * @return 获取投放的券返回
     */
    @RequestMapping(value = "/NationalCoupon/UpdateActivityPutStatus", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THNationalCoupon})
    public BizResult<String>  updateActivityPutStatus(@RequestBody UpdateStatusRequest request){
        return thService.updateActivityPutStatus(request);
    }

    /**
     * 获取banner
     * @param request 获取banner入参
     * @return 获取banner返回值
     */
    @RequestMapping(value = "/NationalCoupon/GetNationalCategoryBanner", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THNationalCoupon})
    public BizResult<List<BannerDto>>  getNationalCategoryBanner(@RequestBody NationalCategoryBannerRequest request){
        return thService.getNationalCategoryBanner(request);
    }


    /**
     * 更新轮播图
     * @return 更新轮播图返回值
     */
    @RequestMapping(value = "/NationalCoupon/UpdateNationalCategoryBanner", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THNationalCoupon})
    public BizResult<String> updateNationalCategoryBanner(@RequestBody UpdateNationalCategoryBannerRequest request){
        return thService.updateNationalCategoryBanner(request);
    }

    /**
     * 变更轮播图状态
     * @return 变更轮播图状态返回值
     */
    @RequestMapping(value = "/NationalCoupon/UpdateCategoryBannerStatus", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THNationalCoupon})
    public BizResult<String> updateCategoryBannerStatus(@RequestBody UpdateStatusRequest request){
        return thService.updateCategoryBannerStatus(request);
    }

    /**
     * 获取兑换列表
     * @param request 入参
     * @return 返回值
     */
    @RequestMapping(value = "/NationalCoupon/GetExchangeRecordPageList", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THNationalCoupon})
    public BizResult<Pager<ExchangeRecordDto>>  getExchangeRecordPageList(@RequestBody ExchangeRecordPageListRequest request){
        return thService.getExchangeRecordPageList(request);
    }

    /**
     * 获取兑换日志
     * @param request 入参
     * @return 返回值
     */
    @ApiOperation("获取兑换日志")
    @RequestMapping(value = "/NationalCoupon/GetExchangeRecordLogs", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THNationalCoupon})
    public BizResult<List<OperateLogDto>> getExchangeRecordLogs(@RequestBody BaseIdRequest request)
    {
        return thService.getExchangeRecordLogs(request);
    }


    /**
     * 获取导入日志
     * @param request
     * @return
     */
    @ApiOperation("获取导入数据")
    @RequestMapping(value = "/NationalCoupon/GetImportRecordPageList", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THNationalCoupon})
    public BizResult<Pager<ImportRecordDto>> getImportRecordPageList(@RequestBody ImportRecordPageListRequest request){
        return thService.getImportRecordPageList(request);
    }
    /**
     *导入全民惠订单
     * @param file
     * @param mallId
     * @return
     * @throws IOException
     */
    @PostMapping("/NationalCoupon/ImportRecord")
    @FileType({"xlsx", "xls"})
    @ApiOperation("导入全民惠订单")
    @CheckPermission({PermissionList.THNationalCoupon})
    public BizResult importRecord(MultipartFile file, @RequestParam Long mallId) throws IOException {
        if (file == null) {
            throw new BizException(0, "请上传文件");
        }
        InputStream inputStream = file.getInputStream();
        return  thService.importRecord(inputStream, mallId);
    }

    /**
     * 删除数据
     * @param request
     * @return
     */
    @PostMapping("/NationalCoupon/DeleteImportRecord")
    @CheckPermission({PermissionList.THNationalCoupon})
    public BizResult deleteImportRecord(@RequestBody BaseMallIDRequest request){
        thService.deleteImportRecord(request);
        return new BizResult<>();
    }

    /**
     * 释放库存规则
     * @return
     */
    @PostMapping("/NationalCoupon/GetStockRulePageList")
    @CheckPermission({PermissionList.THNationalCoupon})
    public  BizResult<Pager<StockRuleDto>>  getStockRulePageList(@RequestBody StockRulePageRequest request){
        return thService.getStockRulePageList(request);
    }

    /**
     * 更新释放库存规则
     * @param request
     * @return
     */
    @PostMapping("/NationalCoupon/UpdateStockRule")
    @CheckPermission({PermissionList.THNationalCoupon})
    public  BizResult updateStockRule(@RequestBody UpdateStockRuleRequest request){
        return thService.updateStockRule(request);
    }
    /**
     *
     * @param request
     * @return
     */
    @PostMapping("/NationalCoupon/GetStockRule")
    @CheckPermission({PermissionList.THNationalCoupon})
    public BizResult getStockRule(@RequestBody IdRequest request) {
        return thService.getStockRule(request);
    }

    /**
     *
     * @param request
     * @return
     */
    @PostMapping("/NationalCoupon/UpdateStockRuleStatus")
    @CheckPermission({PermissionList.THNationalCoupon})
    public BizResult updateStockRuleStatus(@RequestBody UpdateStatusRequest request) {
        return thService.updateStockRuleStatus(request);
    }

    /**
     * 修改库存
     * @return 修改库存返回值
     */
    @RequestMapping(value = "/NationalCoupon/UpdateRemainStockCount", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THNationalCoupon})
    public BizResult<String> updateRemainStockCount(@RequestBody UpdateStockCountRequest request){
        return thService.updateRemainStockCount(request);
    }
    //endregion

    //region 型动计划

    /**
     * 获取型动计划活动列表
     * @param request 入参
     * @return 活动列表
     */
    @ApiOperation("获取型动计划活动列表")
    @RequestMapping(value = "/Xingdong/GetActivityPageList", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THXingdongPlan})
    public BizResult<Pager<XingdongActivityDto>> getXingdongActivityPageList(@RequestBody XingdongActivityPageListRequest request) {
        return thService.getXingdongActivityPageList(request);
    }

    /**
     * 获取启用的型动计划活动列表
     * @param request 入参
     * @return 启用的活动列表
     */
    @ApiOperation("获取启用的型动计划活动列表")
    @RequestMapping(value = "/Xingdong/GetSelectActivityList", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THXingdongPlan})
    public BizResult<List<BaseXingdongActivityDto>> getXingdongSelectActivityList(@RequestBody BaseMallIDRequest request) {
        return thService.getXingdongSelectActivityList(request);
    }

    /**
     * 获取型动计划活动详情
     * @param request 入参
     * @return 活动详情
     */
    @ApiOperation("获取型动计划活动详情")
    @RequestMapping(value = "/Xingdong/GetActivity", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THXingdongPlan})
    public BizResult<XingdongActivityDto> getXingdongActivity(@RequestBody BaseIdRequest request) {
        return thService.getXingdongActivity(request);
    }

    /**
     * 保存型动计划活动
     * @param request 活动信息
     * @return 操作结果
     */
    @ApiOperation("保存型动计划活动")
    @RequestMapping(value = "/Xingdong/updateActivity", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THXingdongPlan})
    public BizResult<String> updateXingdongActivity(@RequestBody UpdateXingdongActivityRequest request) {
        return thService.updateXingdongActivity(request);
    }

    /**
     * 更新型动计划活动状态
     * @param request 入参
     * @return 操作结果
     */
    @ApiOperation("更新型动计划活动状态")
    @RequestMapping(value = "/Xingdong/UpdateActivityStatus", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THXingdongPlan})
    public BizResult<String> updateXingdongActivityStatus(@RequestBody UpdateStatusRequest request) {
        return thService.updateXingdongActivityStatus(request);
    }

    /**
     * 获取型动计划权益分类列表
     * @param request 入参
     * @return 分类列表
     */
    @ApiOperation("获取型动计划权益分类列表")
    @RequestMapping(value = "/Xingdong/GetRightsCategoryPageList", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THXingdongPlan})
    public BizResult<Pager<XingdongRightsCategoryDto>> getXingdongRightsCategoryPageList(@RequestBody XingdongRightsCategoryPageListRequest request) {
        return thService.getXingdongRightsCategoryPageList(request);
    }

    /**
     * 获取型动计划权益分类详情
     * @param request 入参
     * @return 分类详情
     */
    @ApiOperation("获取型动计划权益分类详情")
    @RequestMapping(value = "/Xingdong/GetRightsCategory", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THXingdongPlan})
    public BizResult<XingdongRightsCategoryDto> getXingdongRightsCategory(@RequestBody BaseIdRequest request) {
        return thService.getXingdongRightsCategory(request);
    }

    /**
     * 保存型动计划权益分类
     * @param request 分类信息
     * @return 操作结果
     */
    @ApiOperation("保存型动计划权益分类")
    @RequestMapping(value = "/Xingdong/UpdateRightsCategory", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THXingdongPlan})
    public BizResult<String> updateXingdongRightsCategory(@RequestBody UpdateXingdongRightsCategoryRequest request) {
        return thService.updateXingdongRightsCategory(request);
    }

    /**
     * 更新型动计划权益分类状态
     * @param request 入参
     * @return 操作结果
     */
    @ApiOperation("更新型动计划权益分类状态")
    @RequestMapping(value = "/Xingdong/UpdateRightsCategoryStatus", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THXingdongPlan})
    public BizResult<String> updateXingdongRightsCategoryStatus(@RequestBody UpdateStatusRequest request) {
        return thService.updateXingdongRightsCategoryStatus(request);
    }

    /**
     * 修改权重
     * @param request
     * @return
     */
    @ApiOperation("更新型动计划权益分类状态")
    @RequestMapping(value = "/Xingdong/UpdateRightsCategoryRank", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THXingdongPlan})
    public BizResult<String>  updateXingdongRightsCategoryRank(@RequestBody UpdateRankCountRequest request){
        return thService.updateXingdongRightsCategoryRank(request);
    }

    /**
     * 获取勋章列表
     * @param request
     * @return
     */
    @ApiOperation("获取勋章列表")
    @RequestMapping(value = "/Xingdong/GetMedalListByMallID", method = RequestMethod.POST)
    public ResultVO getMedalListByMallID(@RequestBody getMedalListByMallIDRequest request) {
        return medalClient.getMedalListByMallID(request);
    }

    /**
     * 获取权益列表
     * @param request
     * @return
     */
    @ApiOperation("获取权益列表")
    @RequestMapping(value = "/Xingdong/GetRightsPageList", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THXingdongPlan})
    public BizResult<Pager<XingdongRightsDto>> getXingdongRightsPageList(@RequestBody XingdongRightsPageListRequest request) {
        return thService.getXingdongRightsPageList(request);
    }

    /**
     * 获取型动计划权益详情
     * @param request 入参
     * @return 权益详情
     */
    @ApiOperation("获取型动计划权益详情")
    @RequestMapping(value = "/Xingdong/GetRights", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THXingdongPlan})
    public BizResult<XingdongRightsDto> getXingdongRights(@RequestBody BaseIdRequest request) {
        return thService.getXingdongRights(request);
    }

    /**
     * 保存型动计划权益
     * @param request 权益信息
     * @return 操作结果
     */
    @ApiOperation("获取型动计划权益详情")
    @RequestMapping(value = "/Xingdong/UpdateRights", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THXingdongPlan})
    public BizResult<String> updateXingdongRights(@RequestBody UpdateXingdongRightsRequest request) {
        return thService.updateXingdongRights(request);
    }

    /**
     * 更新型动计划权益状态
     * @param request 入参
     * @return 操作结果
     */
    @ApiOperation("获取型动计划权益详情")
    @RequestMapping(value = "/Xingdong/updateRightsStatus", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THXingdongPlan})
    public BizResult<String> updateXingdongRightsStatus(@RequestBody UpdateStatusRequest request) {
        return thService.updateXingdongRightsStatus(request);
    }


    /**
     * 修改投放量
     * @param request
     * @return
     */
    @ApiOperation("修改权益投放量")
    @RequestMapping(value = "/Xingdong/UpdateRightsStockCount", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THXingdongPlan})
    public BizResult<String> updateXingdongRightsStockCount(@RequestBody UpdateStockCountRequest request){
        return thService.updateXingdongRightsStockCount(request);
    }
    /**
     * 修改权重
     * @param request
     * @return
     */
    @ApiOperation("更新型动计划权益分类状态")
    @RequestMapping(value = "/Xingdong/UpdateRightsRank", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THXingdongPlan})
    public BizResult<String>  updateXingdongRightsRank(@RequestBody UpdateRankCountRequest request){
        return thService.updateXingdongRightsRank(request);
    }
    /**
     * 获取型动计划兑换记录列表
     * @param request 入参
     * @return 兑换记录列表
     */
    @ApiOperation("获取型动计划兑换记录列表")
    @RequestMapping(value = "/Xingdong/GetExchangeRecordPageList", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THXingdongPlan})
    public BizResult<Pager<XingdongExchangeRecordDto>> getXingdongExchangeRecordPageList(@RequestBody XingdongExchangeRecordPageListRequest request) {
        return thService.getXingdongExchangeRecordPageList(request);
    }

    /**
     * 获取型动计划兑换记录日志
     * @param request 入参
     * @return 兑换记录日志
     */
    @ApiOperation("获取型动计划兑换记录日志")
    @RequestMapping(value = "/Xingdong/GetExchangeRecordLogs", method = RequestMethod.POST)
    @CheckPermission({PermissionList.THXingdongPlan})
    public BizResult<List<OperateLogDto>> getXingdongExchangeRecordLogs(@RequestBody BaseIdRequest request) {
        return thService.getXingdongExchangeRecordLogs(request);
    }
    //endregion


}
