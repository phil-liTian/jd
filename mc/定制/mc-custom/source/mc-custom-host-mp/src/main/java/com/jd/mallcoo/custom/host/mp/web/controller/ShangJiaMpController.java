package com.jd.mallcoo.custom.host.mp.web.controller;


import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.request.shangjia.*;
import com.jd.mallcoo.custom.mp.contract.request.zhuoyue.UserTagsRequest;
import com.jd.mallcoo.custom.mp.contract.response.huiju.GetMallTagModel;
import com.jd.mallcoo.custom.mp.contract.response.huiju.MemberCardReceiveModel;
import com.jd.mallcoo.custom.mp.contract.response.shangjia.*;
import com.jd.mallcoo.custom.mpcore.service.custom.ShangJiaService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@RestController
@RequestMapping("/ShangJia")
@Api(tags = "尚嘉中心后台定制")
public class ShangJiaMpController extends BaseController {

    @Autowired
    ShangJiaService shangJiaService;

    //region 积分抵扣
    @RequestMapping(value = "/GetPointRuleList", method = RequestMethod.POST)
    @ApiOperation("积分抵扣规则列表")
    @CheckPermission(PermissionList.shangjia_PointRuleConfig)
    public BizResult<Pager<ParkPointDeductionRuleModelRes>> getPointRuleList(@RequestBody ParkPointDeductionRuleListReq request) {
        return shangJiaService.getPointRuleList(request);
    }

    @RequestMapping(value = "/ChangePointRuleStatus", method = RequestMethod.POST)
    @ApiOperation("修改规则状态")
    @CheckPermission(PermissionList.shangjia_PointRuleEdit)
    public BizResult<Boolean> changePointRuleStatus(@RequestBody UpdateRuleStatusReq request) {
        return shangJiaService.changePointRuleStatus(request);
    }

    @ApiOperation("查询商场卡级信息")
    @RequestMapping(value = "/GetMemberCardConfig", method = RequestMethod.POST)
    public BizResult<List<MemberCardReceiveModel>> getMemberCardConfig(@RequestBody BaseMallIDRequest request) {
        return shangJiaService.getMemberCardConfig(request);
    }

    @RequestMapping(value = "/GetPointRule", method = RequestMethod.POST)
    @ApiOperation("查询积分抵扣规则")
    @CheckPermission(PermissionList.shangjia_PointRuleConfig)
    public BizResult<ParkPointDeductionRuleModelRes> getPointRule(@RequestBody BaseIdRequest request) {
        return shangJiaService.getPointRule(request);
    }

    @RequestMapping(value = "/SavePointRule", method = RequestMethod.POST)
    @ApiOperation("保存积分抵扣规则")
    @CheckPermission(PermissionList.shangjia_PointRuleEdit)
    public BizResult<Boolean> savePointRule(@RequestBody ParkPointDeductionRuleReq request) {
        return shangJiaService.savePointRule(request);
    }
    //endregion


    //region 车牌绑定
    @RequestMapping(value = "/GetPlateNoList", method = RequestMethod.POST)
    @ApiOperation("车牌绑定列表")
    @CheckPermission(PermissionList.shangjia_PlateNoList)
    public BizResult<Pager<ParkPlateNoRecordModelRes>> getPlateNoList(@RequestBody ParkPlateNoListReq request) {
        return shangJiaService.getPlateNoList(request);
    }

    @RequestMapping(value = "/UnbindingPlateNo", method = RequestMethod.POST)
    @ApiOperation("解绑车牌号")
    @CheckPermission(PermissionList.shangjia_PlateNo_Unbind)
    public BizResult<Boolean> unbindingPlateNo(@RequestBody UnbindingPlateNoRequest request) {
        return shangJiaService.unbindingPlateNo(request);
    }


    @RequestMapping(value = "/AdminBindPlateNo", method = RequestMethod.POST)
    @ApiOperation("管理员绑定车牌号")
    @CheckPermission(PermissionList.shangjia_PlateNo_Bind)
    public BizResult<Boolean> adminBindPlateNo(@RequestBody AddAdminBindPlateNoReq request) {
        return getResult(x -> shangJiaService.adminBindPlateNo(x), request);
    }

    @ApiOperation("导出绑定列表")
    @PostMapping("/ExportPlateNoList")
    @CheckPermission(PermissionList.shangjia_PlateNo_Export)
    public BizResult<String> exportPlateNoList(@RequestBody ParkPlateNoListReq request) {
        return shangJiaService.exportPlateNoList(request);
    }

    @RequestMapping(value = "/GetParkPlateNoConfig", method = RequestMethod.POST)
    @ApiOperation("获取车场绑车牌配置")
    @CheckPermission(PermissionList.shangjia_PlateNoConfig)
    public BizResult<GetPlateNoConfigRes> getParkPlateNoConfig(@RequestBody BaseMallIDRequest request) {
        return shangJiaService.getParkPlateNoConfig(request);
    }

    @RequestMapping(value = "/UpdateParkPlateNoConfig", method = RequestMethod.POST)
    @ApiOperation("更新车场绑车牌配置")
    @CheckPermission(PermissionList.shangjia_PlateNoConfig)
    public BizResult<Boolean> updateParkPlateNoConfig(@RequestBody UpdatePlateNoConfigReq request) {
        return shangJiaService.updateParkPlateNoConfig(request);
    }

    /**
     * 获取BI商场标签
     */
    @PostMapping(value = "/GetMallTags")
    @ApiOperation("获取BI商场标签")
    public BizResult<List<GetMallTagModel>> getMallTags(@RequestBody UserTagsRequest request){
        return shangJiaService.getMallTags(request);
    }
    //endregion

    //region 用户绑车牌记录 之 管理员禁用
    @RequestMapping(value = "/GetUserPlateNoList", method = RequestMethod.POST)
    @ApiOperation("用户绑定列表")
    @CheckPermission(PermissionList.shangjia_PlateNoList)
    public BizResult<Pager<ParkUserPlateNoRecordModelRes>> getUserPlateNoList(@RequestBody ParkPlateNoListReq request) {
        return shangJiaService.getUserPlateNoList(request);
    }

    @RequestMapping(value = "/AdminDisablePlateNo", method = RequestMethod.POST)
    @ApiOperation("禁用用户车牌号")
    @CheckPermission(PermissionList.shangjia_PlateNo_Unbind)
    public BizResult<Boolean> AdminDisablePlateNo(@RequestBody UnbindingPlateNoRequest request) {
        return shangJiaService.adminDisablePlateNo(request);
    }
    //endregion


    //region 拍照积分
    @RequestMapping(value = "/savePhotoPointConfig", method = RequestMethod.POST)
    @ApiOperation("保存拍照积分配置")
    @CheckPermission(PermissionList.shangjia_PhotoPointConfig)
    public BizResult<Boolean> savePhotoPointConfig(@RequestBody AddPhotoPointConfigRequest request) {
        return getResult(x -> shangJiaService.savePhotoPointConfig(x), request);
    }

    @RequestMapping(value = "/delPhotoPointConfig", method = RequestMethod.POST)
    @ApiOperation("删除拍照积分配置")
    @CheckPermission(PermissionList.shangjia_PhotoPointConfig)
    public BizResult<Boolean> delPhotoPointConfig(@RequestBody IdRequest request) {
        return getResult(x -> shangJiaService.delPhotoPointConfig(x), request);
    }

    @RequestMapping(value = "/photoPointConfigList", method = RequestMethod.POST)
    @ApiOperation("拍照积分配置列表")
    @CheckPermission(PermissionList.shangjia_PhotoPointConfig)
    public BizResult<Pager<PhotoPointConfigListResponse>> photoPointConfigList(@RequestBody PhotoPointConfigListRequest request) {
        return getResult(x -> shangJiaService.photoPointConfigList(x), request);
    }
    //endregion


    //region 内部接口
    @RequestMapping(value = "/ImportParkPlateNo", method = RequestMethod.POST)
    @ApiOperation("导入历史车牌号")
//    @CheckPermission(PermissionList.HL_MP_Bonus_CONFIG)
    public BizResult<Boolean> importParkPlateNo(@RequestBody ImportPlateNoReq request){
        return shangJiaService.importParkPlateNo(request);
    }

    @RequestMapping(value = "/ImportUpdateParkPlateNo", method = RequestMethod.POST)
    @ApiOperation("导入更新车牌号")
//    @CheckPermission(PermissionList.HL_MP_Bonus_CONFIG)
    public BizResult<Boolean> importUpdateParkPlateNo(@RequestBody ImportPlateNoReq request){
        return shangJiaService.importUpdateParkPlateNo(request);
    }


    @RequestMapping(value = "/UpdateParkPlateNoToUpperCase", method = RequestMethod.POST)
    @ApiOperation("更新车牌号大小写")
//    @CheckPermission(PermissionList.HL_MP_Bonus_CONFIG)
    public BizResult<Boolean> updateParkPlateNoToUpperCase(@RequestBody IdRequest request){
        return shangJiaService.updateParkPlateNoToUpperCase(request);
    }
    
    @RequestMapping(value = "/CopyPlateNoBindingRecords", method = RequestMethod.POST)
    @ApiOperation("复制车牌绑定记录到用户绑定记录")
    public BizResult<Boolean> copyPlateNoBindingRecords(@RequestBody IdRequest request) {
        return shangJiaService.copyPlateNoBindingRecordsToUserBindingRecords(request);
    }

    //endregion

    //region 券作废

    @RequestMapping(value = "/GetCouponInfo", method = RequestMethod.POST)
    @ApiOperation("券信息")
    @CheckPermission(PermissionList.shangjia_CancelByVCode)
    public BizResult<GetCouponInfoDto> getCouponInfo(@RequestBody GetCouponInfoReq request) {
        return getResult(x -> shangJiaService.getCouponInfo(x), request);
    }

    @RequestMapping(value = "/CancelByVCodes", method = RequestMethod.POST)
    @ApiOperation("券作废")
    @CheckPermission(PermissionList.shangjia_CancelByVCode)
    public BizResult<String> cancelByVCodes(@RequestBody CancelCouponByVCodeReq request) {
        return getResult(x -> shangJiaService.cancelByVCodes(x), request);
    }

    @RequestMapping(value = "/GetCancelList", method = RequestMethod.POST)
    @ApiOperation("券作废列表")
    @CheckPermission(PermissionList.shangjia_CancelList)
    public BizResult<Pager<CancelCouponRecordModelRes>> GetCancelList(@RequestBody GetCancelListReq request) {
        return getResult(x -> shangJiaService.getCancelList(x), request);
    }
    //endregion

}


