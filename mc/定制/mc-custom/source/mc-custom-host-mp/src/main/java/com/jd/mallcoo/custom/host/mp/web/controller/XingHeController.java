package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.dto.xinghe.BindCarDto;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.base.UpdateStatusRequest;
import com.jd.mallcoo.custom.mp.contract.dto.xinghe.*;
import com.jd.mallcoo.custom.mp.contract.request.common.UpdateCustomComponentRequest;
import com.jd.mallcoo.custom.mp.contract.request.xinghe.*;
import com.jd.mallcoo.custom.mpcore.service.custom.XingheService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2023-10-27
 */
@RestController
@RequestMapping("/XingHe")
@Api(tags = "星河集团后台接口")
public class XingHeController extends BaseController {

    @Autowired
    private XingheService xingheService;

    /**
     * 分页获取
     * @param request
     * @return
     */
    @ApiOperation("分页获取常见问题")
    @PostMapping("/GetUsualProblemList")
    public BizResult<Pager<UsualProblemDto>> getUsualProblemList(@RequestBody UsualProblemListRequest request){
        return  xingheService.getUsualProblemList(request);
    }

    /**
     * 更新和修改问题
     * @return
     */
    @ApiOperation("更新和修改问题")
    @PostMapping("/UpdateUsualProblem")
    public  BizResult  updateUsualProblem(@RequestBody  UpdateUsualProblemRequest request) {
        return  xingheService.updateUsualProblem(request);
    }

    /**
     * 变更常见问题的状态
     * @return
     */
    @ApiOperation("变更常见问题的状态")
    @PostMapping("/UpdateUsualProblemStatus")
    public  BizResult updateUsualProblemStatus(@RequestBody  UpdateStatusRequest request){
        return  xingheService.updateUsualProblemStatus(request);
    }

    /**
     * 获取点赞记录
     * @return
     */
    @ApiOperation("获取点赞记录")
    @PostMapping("/GetUsualProblemScoreRecordList")
    public BizResult<Pager<UsualProblemScoreRecordDto>> getUsualProblemScoreRecordList(@RequestBody UsualProblemScoreRecordListRequest request){
        return  xingheService.getUsualProblemScoreRecordList(request);
    }
    //region 首页配置
    /**
     * 更新首页配置
     * @return
     */
    @ApiOperation("变更常见问题的状态")
    @PostMapping("/UpdateHomePageConfig")
    public  BizResult updateHomePageConfig(@RequestBody UpdateCustomComponentRequest request){
        return  xingheService.updateHomePageConfig(request);
    }

    /**
     * 查询首页配置
     * @return
     */
    @ApiOperation("查询首页配置")
    @PostMapping("/GetHomePageConfig")
    public BizResult<String> getHomePageConfig(@RequestBody BaseMallIDRequest request)
    {
        return  xingheService.getHomePageConfig(request);
    }
    //endregion

    //region 榜单
    /**
     * 获取榜单列表
     * @return
     */
    @ApiOperation("查询榜单")
    @PostMapping("/GetBillboardList")
    public BizResult<Pager<ShoppingMallListDto>> getBillboardList(@RequestBody ShoppingMallListRequest request)
    {
        return  xingheService.getBillboardList(request);
    }

    /**
     * 更新榜单
     * @return
     */
    @ApiOperation("更新榜单")
    @PostMapping("/UpdateBillboard")
    public BizResult updateBillboard(@RequestBody UpdateShoppingMallListRequest request){
        return  xingheService.updateBillboard(request);
    }

    /**
     * 更新榜单状态
     * @return
     */
    @ApiOperation("更新榜单状态")
    @PostMapping("/UpdateBillboardStatus")
    public BizResult updateBillboardStatus(@RequestBody  UpdateStatusRequest request) {
        return  xingheService.updateBillboardStatus(request);
    }

    /**
     * 获取手动榜单数据
     * @return
     */
    @ApiOperation("获取手动榜单数据")
    @PostMapping("/GetBillboardDetailsPageList")
    public BizResult<Pager<ShoppingMallListDetailsDto>> getBillboardDetailsPageList(@RequestBody ShoppingMallListDetailsPageListRequest request){
        return  xingheService.getBillboardDetailsPageList(request);
    }

    /**
     * 更新榜单详情
     * @return
     */
    @ApiOperation("更新榜单详情")
    @PostMapping("/UpdateBillboardDetails")
    public BizResult  updateBillboardDetails(@RequestBody UpdateShoppingMallListDetailsRequest request){
        return  xingheService.updateBillboardDetails(request);
    }

    /**
     * 更新榜单内容的状态
     * @param request
     * @return
     */
    @ApiOperation("更新榜单详情")
    @PostMapping("/UpdateBillboardDetailsStatus")
    public BizResult updateBillboardDetailsStatus(@RequestBody UpdateStatusRequest request){
        return  xingheService.updateBillboardDetailsStatus(request);
    }
    //endregion

    //region 绑定车牌
    /**
     * 获取绑定的车牌
     * @return
     */
    @ApiOperation("获取绑定的车牌")
    @PostMapping("/GetBindCarList")
    @CheckPermission({PermissionList.XINGHE_BINDCAR_GROUP,PermissionList.XINGHE_BINDCAR})
    public BizResult<Pager<BindCarDto>> getBindCarList(@RequestBody BindCarListRequest request) {
        return  xingheService.getBindCarList(request);
    }

    /**
     * 解绑车牌
     * @return
     */
    @ApiOperation("获取绑定的车牌")
    @PostMapping("/UnBindCar")
    @CheckPermission({PermissionList.XINGHE_BINDCAR_GROUP,PermissionList.XINGHE_BINDCAR})
    public BizResult unBindCar(@RequestBody UnBindCarRequest request) {
        return  xingheService.unBindCar(request);
    }

    /**
     * 获取绑定车牌配置
     * @param request
     * @return
     */
    @ApiOperation("获取绑定车牌配置")
    @PostMapping("/GetBindCarSetting")
    @CheckPermission({PermissionList.XINGHE_BINDCAR_GROUP,PermissionList.XINGHE_BINDCAR})
    public  BizResult<BindCarSettingDto>  getBindCarSetting(@RequestBody BindCarSettingRequest request){
        return  xingheService.getBindCarSetting(request);
    }

    /**
     * 更新绑定车牌配置
     * @return
     */
    @ApiOperation("更新绑定车牌配置")
    @PostMapping("/UpdateBindCarSetting")
    @CheckPermission({PermissionList.XINGHE_BINDCAR_GROUP})
    public BizResult UpdateBindCarSetting(@RequestBody UpdateBindCarSettingRequest request) {
        return  xingheService.updateBindCarSetting(request);
    }

    /**
     * 绑定车牌
     * @return
     */
    @ApiOperation("绑定车牌")
    @PostMapping("/BindCar")
    @CheckPermission({PermissionList.XINGHE_BINDCAR_ADD})
    public BizResult bindCar(@RequestBody BindCarRequest request){
        return  xingheService.bindCar(request);
    }
    //endregion

    //region 黑卡升级
    /**
     * 获取可同步的黑卡用户
     * @param request
     * @return
     */
    @ApiOperation("获取可同步的黑卡用户")
    @PostMapping("/GetPreUpgradeBlackCardRecordList")
    @CheckPermission({PermissionList.XINGHE_UPGRADE_BLACK})
    public BizResult<Pager<PreUpgradeBlackCardRecordDto>> getPreUpgradeBlackCardRecordList(@RequestBody PreUpgradeBlackCardRecordRequest request){
        return  xingheService.getPreUpgradeBlackCardRecordList(request);
    }

    /**
     * 更新状态
     * @return
     */
    @ApiOperation("获取可同步的黑卡用户")
    @PostMapping("/UpdatePreUpgradeBlackCardRecordStatus")
    @CheckPermission({PermissionList.XINGHE_UPGRADE_BLACK})
    public BizResult updatePreUpgradeBlackCardRecordStatus(@RequestBody UpdatePreUpgradeBlackCardRecordStatusRequest request) {
        return  xingheService.updatePreUpgradeBlackCardRecordStatus(request);
    }

    /**
     * 删除数据
     * @param request
     * @return
     */
    @ApiOperation("更新数据")
    @PostMapping("/BatchUpdateStatus")
    public BizResult batchUpdateStatus(@RequestBody UpdateStatusRequest request) {
        return  xingheService.batchUpdateStatus(request);
    }
    //endregion
}
