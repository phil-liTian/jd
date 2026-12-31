package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.henglong.*;
import com.jd.mallcoo.custom.mp.contract.response.henglong.*;
import com.jd.mallcoo.custom.mpcore.service.custom.HengLongService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import javax.validation.Valid;
import java.util.List;

@RestController
@RequestMapping("/HL")
@Api(tags = "恒隆相关定制接口")
public class HengLongMpController extends BaseController {

    @Autowired
    private HengLongService hlService;

    //region 积分规则
    @RequestMapping(value = "/BonusConfig", method = RequestMethod.POST)
    @ApiOperation("定制积分规则查询")
    @CheckPermission(PermissionList.HL_MP_Bonus_CONFIG)
    public BizResult<BonusConfigRes> getBonusConfig(@RequestBody BonusConfigRequest request){
        return hlService.getBonusConfig(request);
    }

    @RequestMapping(value = "/SaveBonusConfig", method = RequestMethod.POST)
    @ApiOperation("拍照积分规则配置保存")
    @CheckPermission(PermissionList.HL_MP_Bonus_CONFIG)
    public BizResult<Boolean> saveBonusConfig(@RequestBody @Valid SaveBonusConfigRequest request){
        return hlService.saveBonusConfig(request);
    }

    @RequestMapping(value = "/SaveBonusBandConfig", method = RequestMethod.POST)
    @ApiOperation("搜索积分区间配置保存")
    @CheckPermission(PermissionList.HL_MP_Bonus_Band_CONFIG)
    public BizResult<Boolean> saveBonusBandConfig(@RequestBody @Valid SaveBonusBandConfigRequest request){
        return hlService.saveBonusBandConfig(request);
    }

    //endregion 积分规则

    //region 商户
    @ApiOperation("查询商场街区铺位号")
    @RequestMapping(value = "/GetBlockFloorList", method = RequestMethod.POST)
    public BizResult<GetBlockFloorListRes> getBlockFloorList(@RequestBody BaseMallIDRequest request){
        return getResult(x -> hlService.getBlockFloorList(x), request);
    }

    @ApiOperation("查询主题列表")
    @RequestMapping(value = "/GetShopThemeTagList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HL_MP_ShopTheme_CONFIG)
    public BizResult<List<GetShopThemeTagRes>> getShopThemeTagList(@RequestBody GetShopThemeTagListRequest request){
        return getResult(x -> hlService.getShopThemeTagList(x), request);
    }

    @ApiOperation("获取商户列表")
    @RequestMapping(value = "/GetShopList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HL_MP_ShopInfo)
    public BizResult<Pager<GetShopListRes>> getShopList(@RequestBody GetShopListRequest request){
        return getResult(x -> hlService.getShopList(x), request);
    }

    @ApiOperation("获取商户详情")
    @RequestMapping(value = "/GetShopDetail", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HL_MP_ShopInfo)
    public BizResult<GetShopDetailRes> getShopDetail(@RequestBody BaseIdRequest request){
        return getResult(x -> hlService.getShopDetail(x), request);
    }


    @ApiOperation("同步业态分类名称")
    @RequestMapping(value = "/UpdateCategoryName", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HL_MP_ShopInfo)
    public BizResult<Boolean> updateCategoryName(@RequestBody BaseMallIDRequest request){
        return getResult(x -> hlService.updateCategoryName(x), request);
    }


    @ApiOperation("修改状态")
    @RequestMapping(value = "/ChangeStatus", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HL_MP_ShopTheme_Edit)
    public BizResult<Boolean> changeStatus(@RequestBody UpdateStatusRequest request){
        return getResult(x -> hlService.changeStatus(x), request);
    }


    @ApiOperation("更新权重")
    @RequestMapping(value = "/UpdateRank", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HL_MP_ShopTheme_Edit)
    public BizResult<Boolean> updateRank(@RequestBody UpdateStatusRequest request){
        return getResult(x -> hlService.updateRank(x), request);
    }


    @ApiOperation("获取指定主题列表")
    @RequestMapping(value = "/GetShopThemeTagPage", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HL_MP_ShopTheme_CONFIG)
    public BizResult<Pager<GetShopThemeTagRes>> getShopThemeTagPage(@RequestBody GetShopThemeTagRequest request){
        return getResult(x -> hlService.getShopThemeTagPage(x), request);
    }

    @ApiOperation("新增主题标签")
    @RequestMapping(value = "/SaveShopThemeTag", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HL_MP_ShopTheme_Edit)
    public BizResult<Boolean> saveShopThemeTag(@RequestBody SaveShopThemeTagRequest request){
        return getResult(x -> hlService.saveShopThemeTag(x), request);
    }

    @ApiOperation("保存主题标签")
    @RequestMapping(value = "/SaveShopThemeTagConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HL_MP_ShopTheme_Edit)
    public BizResult<GetShopThemeTagRes> saveShopThemeTagConfig(@RequestBody SaveShopThemeTagRequest request){
        return getResult(x -> hlService.SaveShopThemeTagConfig(x), request);
    }

    @ApiOperation("保存/更新商户详情")
    @RequestMapping(value = "/UpdateShopInfo", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HL_MP_ShopTheme_Edit)
    public BizResult<Boolean> updateShopInfo(@RequestBody UpdateShopInfoRequest request){
        return getResult(x -> hlService.updateShopInfo(x), request);
    }


    @ApiOperation("删除商户数据")
    @RequestMapping(value = "/DeleteShopData", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HL_MP_ShopInfo_BatchDelete)
    public BizResult<Boolean> deleteShopData(@RequestBody BaseMallIDRequest request){
        return getResult(x -> hlService.deleteShopData(x), request);
    }


    @ApiOperation("增量同步商户数据")
    @RequestMapping(value = "/SyncShopData", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HL_MP_ShopTheme_Edit)
    public BizResult<Boolean> syncShopData(@RequestBody BaseMallIDRequest request){
        return getResult(x -> hlService.syncShopData(x), request);
    }

    @ApiOperation("刷新商户数据")
    @RequestMapping(value = "/UpdateShopData", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HL_MP_ShopTheme_Edit)
    public BizResult<Boolean> updateShopData(@RequestBody BaseMallIDRequest request){
        return getResult(x -> hlService.updateShopData(x), request);
    }

    @ApiOperation("刷新商户数据首字母")
    @RequestMapping(value = "/UpdateShopDataInitial", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HL_MP_ShopTheme_Edit)
    public BizResult<Boolean> updateShopDataInitial(@RequestBody BaseMallIDRequest request){
        return getResult(x -> hlService.updateShopDataInitial(x), request);
    }

    @ApiOperation("刷新标准商户数据")
    @RequestMapping(value = "/UpdateStandardShopData", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HL_MP_ShopTheme_Edit)
    public BizResult<Boolean> updateStandardShopData(@RequestBody BaseMallIDRequest request){
        return getResult(x -> hlService.updateStandardShopData(x), request);
    }


    //endregion 商户

    //region 奖赏
    @ApiOperation("查询奖赏分类接口")
    @RequestMapping(value = "/GetRewardDetailType", method = RequestMethod.POST)
    public BizResult<List<GetRewardDetailTypeRes.RewardDetailType>> getRewardDetailType(@RequestBody BaseMallIDRequest request){
        return getResult(x -> hlService.getRewardDetailType(x), request);
    }

    @ApiOperation("查询会员等级接口")
    @RequestMapping(value = "/GetHomeMallTierList", method = RequestMethod.POST)
    public BizResult<List<GetHomeMallTiersRes>> getHomeMallTierList(@RequestBody BaseMallIDRequest request){
        return getResult(x -> hlService.getHomeMallTierList(x), request);
    }
    
    @ApiOperation("查询会员等级接口")
    @RequestMapping(value = "/GetHomeMallTiers", method = RequestMethod.POST)
    public BizResult<GetHLHomeMallRes> getHomeMallTiers(@RequestBody BaseMallIDRequest request){
        return getResult(x -> hlService.getHomeMallTiers(x), request);
    }

    @ApiOperation("查询APPID")
    @RequestMapping(value = "/GetAppIDConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HL_MP_RewardInfo)
    public BizResult<String> getAppIDConfig(@RequestBody BaseMallIDRequest request){
        return getResult(x -> hlService.getAppIDConfig(x), request);
    }

    @ApiOperation("更新APPID")
    @RequestMapping(value = "/UpdateAppIDConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HL_MP_RewardInfo_Edit)
    public BizResult<Boolean> updateAppIDConfig(@RequestBody UpdateAppIDRequest request){
        return getResult(x -> hlService.updateAppIDConfig(x), request);
    }


    @ApiOperation("查询奖赏列表")
    @RequestMapping(value = "/GetRewardList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HL_MP_RewardInfo)
    public BizResult<Pager<GetRewardListRes>> getRewardList(@RequestBody GetRewardListRequest request){
        return getResult(x -> hlService.getRewardList(x), request);
    }

    @ApiOperation("查询奖赏详情")
    @RequestMapping(value = "/GetRewardDetail", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HL_MP_RewardInfo)
    public BizResult<GetRewardDetailRes> getRewardDetail(@RequestBody BaseIdRequest request){
        return getResult(x -> hlService.getRewardDetail(x), request);
    }


    @ApiOperation("修改奖赏状态")
    @RequestMapping(value = "/ChangeRewardStatus", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HL_MP_RewardInfo_Edit)
    public BizResult<Boolean> changeRewardStatus(@RequestBody UpdateRewardStatusRequest request){
        return getResult(x -> hlService.changeRewardStatus(x), request);
    }


    @ApiOperation("更新奖赏库存")
    @RequestMapping(value = "/UpdateRewardInventory", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HL_MP_RewardInfo_Edit)
    public BizResult<Boolean> updateRewardInventory(@RequestBody UpdateRewardStatusRequest request){
        return getResult(x -> hlService.updateRewardInventory(x), request);
    }


    @ApiOperation("保存/更新奖赏详情")
    @RequestMapping(value = "/UpdateRewardInfo", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HL_MP_RewardInfo_Edit)
    public BizResult<Boolean> updateRewardInfo(@RequestBody UpdateRewardInfoRequest request){
//        return getResult(x -> hlService.updateRewardInfo(x), request);
        return hlService.updateRewardInfo(request);
    }



    //endregion JiangShang

}
