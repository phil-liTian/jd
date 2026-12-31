package com.jd.mallcoo.custom.host.mp.web.controller;

import cn.hutool.core.date.DateTime;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.GetActivityRecordResponse;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.HJAuditRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.RelegationDetailedDto;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.UpdateCardLevelRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.employee.EmployeeDto;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.employee.EmployeeReceiveCouponRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.greenintegral.*;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.shop.ShopExtraFieldDto;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.styleinvitenew.ShopInfoDto;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.styleinvitenew.*;
import com.jd.mallcoo.custom.mp.contract.request.common.UpdateCustomComponentRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.*;
import com.jd.mallcoo.custom.mp.contract.request.xtd.bindCar.*;
import com.jd.mallcoo.custom.mp.contract.request.xtd.employee.EmployeePageRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.employee.EmployeeReceiveCouponRecordPageRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.employee.ImportEmployeeRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.greenintegral.*;
import com.jd.mallcoo.custom.mp.contract.request.xtd.hj.HJAuditRecordPageRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.hj.UpdateAuditRecordRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.shop.ImportBrandBannerImagesRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.shop.ImportCateringTagsRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.shop.ImportRecommendDishesRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.shop.ImportShopExtraFieldRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.shop.ShopExtraFieldPageRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.shop.UpdateShopExtraFieldRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.styleinvitenew.*;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.contentconfig.XTDContentConfigDto;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.exchangePoints.XTDExchangePointsRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.xtd.contentconfig.SaveXTDContentConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.contentconfig.XTDContentConfigListRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.exchangePoints.UpdateXTDExchangeRuleRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.exchangePoints.XTDExchangeRecordRequest;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.exchangePoints.XTDExchangePointsRule;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.customv3.xtd.ModifyGreenIntegralRequest;
import com.jd.mallcoo.custom.mpcore.client.article.dto.ArticleSubCategoryRequest;
import com.jd.mallcoo.custom.mpcore.client.user.dto.MemberCardConfigModel;
import com.jd.mallcoo.custom.mpcore.client.user.dto.MemberTagCModel;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.XTDServiceDto;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.XTDServiceRequest;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.XTDSortServiceRequest;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.XTDChangeServiceStatusRequest;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.XTDChangeServiceTopRequest;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.XTDDeleteServiceRequest;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.XTDUpdateSortOrderRequest;
import com.jd.mallcoo.custom.mpcore.service.custom.XTDService;
import com.jd.mallcoo.custom.mpcore.utils.CommonUploadUtil;
import com.jd.mallcoo.mall.contract.service.AddExportRequest;
import com.jd.mallcoo.mp.user.auth.client.proxy.AuthApiClientProxy;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.ArrayList;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-01-13
 */
@RestController
@RequestMapping("/XTD")
@Api(tags = "新天地相关定制接口")
public class XTDController extends BaseController
{
    @Autowired
    private XTDService xtdService;

    @Autowired
    private AuthApiClientProxy clientProxy;

    @Autowired
    private CommonUploadUtil commonUploadUtil;
    /**
     * 获取保级明细
     * @param request
     * @return
     */
    @ApiOperation("获取保级明细")
    @PostMapping("/GetRelegationDetailed")
    @CheckPermission(PermissionList.XTD_EXTENDED_RELEGATION)
    public BizResult<Pager<RelegationDetailedDto>> getRelegationDetailed(@RequestBody RelegationDetailedRequest request)
    {
        return  xtdService.getRelegationDetailed(request);
    }

    /**
     * 获取保级记录
     * @param request
     * @return
     */
    @ApiOperation("获取保级记录")
    @PostMapping("/GetRelegationRecord")
    public ResultVO getRelegationRecord(@RequestBody RelegationRecordRequest request)
    {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var isHasPermission= false;
        if(request.getType()==null){
            isHasPermission=clientProxy.appointHasPermission(String.valueOf(currentUser.getId()),PermissionList.XTD_EXTENDED_RELEGATION,"");
            isHasPermission=(isHasPermission&&clientProxy.appointHasPermission(String.valueOf(currentUser.getId()),PermissionList.XTD_CHANGE_CARD_LEVEL,""));
        }else  if(request.getType()==1){
            isHasPermission=clientProxy.appointHasPermission(String.valueOf(currentUser.getId()),PermissionList.XTD_EXTENDED_RELEGATION,"");
        }else if(request.getType()==2){
            isHasPermission=clientProxy.appointHasPermission(String.valueOf(currentUser.getId()),PermissionList.XTD_CHANGE_CARD_LEVEL,"");
        }else if(request.getType()==3){
            isHasPermission=clientProxy.appointHasPermission(String.valueOf(currentUser.getId()),PermissionList.XTD_EMPLOYEE_COUPON,"");
        }else{
            isHasPermission=true;
           // return  new ResultVO(new BizResult<>(0,"参数异常"));
        }
        if(!isHasPermission){
            return new ResultVO(1009, "没有权限") ;
        }
        return  new ResultVO(xtdService.getRelegationRecord(request));
    }

    /**
     * 添加保级记录
     * @param request
     * @return
     */
    @ApiOperation("添加保级记录")
    @PostMapping("/AddRelegationRecord")
    @CheckPermission(PermissionList.XTD_EXTENDED_RELEGATION)
    public BizResult addRelegationRecord(@RequestBody AddRelegationRecordRequest request)
    {

        return  xtdService.addRelegationRecord(request);
    }

    /**
     * 提交审批凭证
     * @param request
     * @return
     */
    @ApiOperation("提交审批凭证")
    @PostMapping("/submitApprovalVoucher")
    @CheckPermission(PermissionList.XTD_EXTENDED_RELEGATION)
    public BizResult submitApprovalVoucher(@RequestBody SubmitApprovalVoucherRequest request)
    {
        return  xtdService.submitApprovalVoucher(request);
    }

    /**
     * 执行保级
     * @param request
     * @return
     */
    @ApiOperation("执行保级")
    @PostMapping("/executeRelegation")
    @CheckPermission(PermissionList.XTD_EXTENDED_RELEGATION)
    public BizResult executeRelegation(@RequestBody IdRequest request)
    {
        return  xtdService.executeRelegation(request);
    }

    /**
     * 获取保级记录操作日志
     * @param request
     * @return
     */
    @ApiOperation("获取保级记录操作日志")
    @PostMapping("/getRelegationRecordLogs")
    public BizResult<List<OperateLogDto>> getRelegationRecordLogs(@RequestBody IdRequest request)
    {
        return  xtdService.getRelegationRecordLogs(request);
    }

    /**
     *调整卡级
     * @param request
     * @return
     */
    @ApiOperation("调整卡级")
    @PostMapping("/UpdateMemberCardLevel")
    public  BizResult updateMemberCardLevel(@RequestBody UpdateMemberCardLevelRequest request){
        return  xtdService.updateMemberCardLevel(request);
    }

    /**
     * 获取调整卡级记录操作日志
     * @param request
     * @return
     */
    @ApiOperation("获取调整卡级记录操作日志")
    @PostMapping("/GetUpdateCardLevelRecordLogs")
    public BizResult<List<OperateLogDto>> getUpdateCardLevelRecordLogs(@RequestBody IdRequest request)
    {
        return  xtdService.getUpdateCardLevelRecordLogs(request);
    }

    /**
     * 获取调整卡级记录
     * @param request
     * @return
     */
    @ApiOperation("获取调整卡级记录")
    @PostMapping("/GetUpdateCardLevelRecord")
    @CheckPermission(PermissionList.XTD_CHANGE_CARD_LEVEL)
    public BizResult<Pager<UpdateCardLevelRecordDto>> getUpdateCardLevelRecord(@RequestBody UpdateCardLevelRecordPageRequest request)
    {
        return  xtdService.getUpdateCardLevelRecord(request);
    }

    /**
     * 批量添加调整卡级记录
     * @param request
     * @return
     */
    @ApiOperation("批量添加调整卡级记录")
    @PostMapping("/BatchUpdateMemberCardLevel")
    @CheckPermission(PermissionList.XTD_CHANGE_CARD_LEVEL)
    public BizResult batchUpdateMemberCardLevel(@RequestBody BatchUpdateMemberCardLevelRequest request)
    {

        return  xtdService.batchUpdateMemberCardLevel(request);
    }

    /**
     * 执行添加调整卡级
     * @param request
     * @return
     */
    @ApiOperation("执行调整卡级")
    @PostMapping("/ExecuteBatchUpdateMemberCardLevel")
    @CheckPermission(PermissionList.XTD_CHANGE_CARD_LEVEL)
    public BizResult executeBatchUpdateMemberCardLevel(@RequestBody IdRequest request)
    {
        return  xtdService.executeBatchUpdateMemberCardLevel(request);
    }

    @ApiOperation("刷数据")
    @PostMapping("/BrushData")
    public BizResult brushData(@RequestBody BaseMallIDRequest request)
    {
        return  xtdService.brushData(request);
    }

    /**
     * 获取商场配置
     */
    @ApiOperation("获取商场配置")
    @PostMapping("/GetMemberCardConfig")
    public  BizResult<List<MemberCardConfigModel>> getMemberCardConfig(@RequestBody BaseMallIDRequest request)
    {
        return  xtdService.getMemberCardConfig(request);
    }

    /**
     * 获取商场标签配置
     * @param request
     * @return
     */
    @ApiOperation("获取商场标签配置")
    @PostMapping("/GetAllMemberTag")
    public  BizResult<List<MemberTagCModel>> getAllMemberTag(@RequestBody BaseMallIDRequest request)
    {
        return  xtdService.getAllMemberTag(request);
    }

    //region 绿色值

    /**
     * 更新捐赠项目信息
     * @param request
     * @return
     */
    @ApiOperation("更新捐赠项目信息")
    @PostMapping("/GreenIntegral/UpdateDonationProject")
    @CheckPermission(PermissionList.XTD_DONATION_PROJECT)
    public BizResult  updateDonationProject(@RequestBody UpdateDonationProjectRequest request)
    {
        return  xtdService.updateDonationProject(request);
    }

    /**
     * 分页获取捐赠数据
     * @param request
     * @return
     */
    @ApiOperation("分页获取捐赠数据")
    @PostMapping("/GreenIntegral/GetDonationProjectList")
    @CheckPermission(PermissionList.XTD_DONATION_PROJECT)
    public BizResult<Pager<DonationProjectDto>>  getDonationProjectList(@RequestBody DonationProjectListRequest request) {
        return  xtdService.getDonationProjectList(request);
    }
    /**
     * 获取捐赠活动
     * @return
     */
    @ApiOperation("获取捐赠活动")
    @PostMapping("/GreenIntegral/GetDonationProject")
    @CheckPermission(PermissionList.XTD_DONATION_PROJECT)
    public BizResult<DonationProjectDto> getDonationProject(@RequestBody IdRequest request){
        return  xtdService.getDonationProject(request);
    }


    /**
     * 更新捐赠项目状态
     * @return
     */
    @ApiOperation("更新捐赠项目状态")
    @PostMapping("/GreenIntegral/UpdateDonationProjectStatus")
    @CheckPermission(PermissionList.XTD_DONATION_PROJECT)
    public BizResult UpdateDonationProjectStatus(@RequestBody UpdateStatusRequest request){
        return  xtdService.UpdateDonationProjectStatus(request);
    }

    /**
     * 获取捐赠记录
     * @param request
     * @return
     */
    @ApiOperation("获取捐赠记录")
    @PostMapping("/GreenIntegral/GetDonationRecordList")
    @CheckPermission(PermissionList.XTD_DONATION_PROJECT)
    public BizResult getDonationRecordList(@RequestBody DonationRecordListRequest request)
    {
        return  xtdService.getDonationRecordList(request);
    }
    /**
     * 公约商户
     * @param request
     * @return
     */
    @ApiOperation("公约商户")
    @PostMapping("/GreenIntegral/GetConventionShopList")
    @CheckPermission(PermissionList.XTD_CONVENTION_SHOP)
    public BizResult getConventionShopList(@RequestBody ConventionShopListRequest request) {
        return  xtdService.getConventionShopList(request);
    }

    /**
     * 添加公约商户
     * @return
     */
    @ApiOperation("添加公约商户")
    @PostMapping("/GreenIntegral/AddGreenConventionShop")
    @CheckPermission(PermissionList.XTD_CONVENTION_SHOP)
    public BizResult  addGreenConventionShop(@RequestBody AddGreenConventionShopRequest request) {
        return  xtdService.addGreenConventionShop(request);
    }
    /**
     * 获取公约商户详情
     * @return
     */
    @ApiOperation("获取公约商户详情")
    @PostMapping("/GreenIntegral/GetGreenConventionShop")
    @CheckPermission(PermissionList.XTD_CONVENTION_SHOP)
    public BizResult<ConventionShopDto> getGreenConventionShop(@RequestBody IdRequest request) {
        return xtdService.getGreenConventionShop(request);
    }

    /**
     * 更新公约商户信息
     * @param request
     * @return
     */
    @ApiOperation("更新公约商户信息")
    @PostMapping("/GreenIntegral/UpdateGreenConventionShop")
    @CheckPermission(PermissionList.XTD_CONVENTION_SHOP)
    public BizResult updateGreenConventionShop(@RequestBody UpdateGreenConventionShopRequest request)
    {
        return xtdService.updateGreenConventionShop(request);
    }

    /**
     * 更新公约商户状态
     * @return
     */
    @ApiOperation("更新公约商户状态")
    @PostMapping("/GreenIntegral/UpdateGreenConventionShopStatus")
    @CheckPermission(PermissionList.XTD_CONVENTION_SHOP)
    public BizResult updateGreenConventionShopStatus(@RequestBody UpdateStatusRequest request){
        return xtdService.updateGreenConventionShopStatus(request);
    }

    /**
     * 获取组件配置
     */
    @ApiOperation("获取组件配置")
    @PostMapping("/GreenIntegral/GetGreenComponentConfig")
    @CheckPermission(PermissionList.XTD_GREEN_INTEGRAL_CONFIG)
    public BizResult<GreenComponentConfigDto> getGreenComponentConfig(@RequestBody GreenComponentConfigRequest request) {
        return xtdService.getGreenComponentConfig(request);
    }

    /**
     * 更新组件配置
     */
    @ApiOperation("更新组件配置")
    @PostMapping("/GreenIntegral/UpdateGreenComponentConfig")
    @CheckPermission(PermissionList.XTD_GREEN_INTEGRAL_CONFIG)
    public BizResult updateGreenComponentConfig(@RequestBody UpdateGreenComponentConfigRequest request) {
        return xtdService.updateGreenComponentConfig(request);
    }

    /**
     * 分页获取积分规则列表
     * @param request
     * @return
     */
    @ApiOperation("获取积分规则")
    @PostMapping("/GreenIntegral/GetGreenIntegralRuleList")
    @CheckPermission(PermissionList.XTD_INTEGRAL_RULE)
    public BizResult<Pager<GreenIntegralRuleDto>> getGreenIntegralRuleList(@RequestBody GreenIntegralRuleListRequest request)
    {
        return xtdService.getGreenIntegralRuleList(request);
    }
    /**
     * 更新规则
     * @param request
     * @return
     */
    @ApiOperation("更新规则")
    @PostMapping("/GreenIntegral/UpdateGreenIntegralRule")
    @CheckPermission(PermissionList.XTD_INTEGRAL_RULE)
    public BizResult updateGreenIntegralRule(@RequestBody UpdateGreenIntegralRuleRequest request){
        return xtdService.updateGreenIntegralRule(request);
    }

    /**
     * 根据规则状态
     * @param request
     * @return
     */
    @ApiOperation("更新规则")
    @PostMapping("/GreenIntegral/UpdateGreenIntegralRuleStatus")
    @CheckPermission(PermissionList.XTD_INTEGRAL_RULE)
    public BizResult updateGreenIntegralRuleStatus(@RequestBody UpdateStatusRequest request){
        return xtdService.updateGreenIntegralRuleStatus(request);
    }
    /**
     * 获取积分规则详情
     * @param request
     * @return
     */
    @ApiOperation("获取积分规则详情")
    @PostMapping("/GreenIntegral/GetGreenIntegralRule")
    @CheckPermission(PermissionList.XTD_INTEGRAL_RULE)
    public BizResult<GreenIntegralRuleDto> getGreenIntegralRule(@RequestBody IdRequest request){
        return xtdService.getGreenIntegralRule(request);
    }

    /**
     * 获取兑换规则
     * @param request
     * @return
     */
    @ApiOperation("获取兑换规则")
    @PostMapping("/GreenIntegral/GetGreenIntegralExchangeRule")
    @CheckPermission(PermissionList.XTD_INTEGRAL_EXCHANGE_RULE)
    public BizResult<GreenIntegralExchangeRuleDto> getGreenIntegralExchangeRule(@RequestBody BaseMallIDRequest request) {
        return xtdService.getGreenIntegralExchangeRule(request);
    }
    /**
     * 更新兑换规则
     * @param request
     * @return
     */
    @ApiOperation("更新兑换规则")
    @PostMapping("/GreenIntegral/UpdateGreenIntegralExchangeRule")
    @CheckPermission(PermissionList.XTD_INTEGRAL_EXCHANGE_RULE)
    public BizResult updateGreenIntegralExchangeRule(@RequestBody UpdateGreenIntegralExchangeRuleRequest request){
        return xtdService.updateGreenIntegralExchangeRule(request);
    }

    /**
     * 获取商场业态
     * @param request
     * @return
     */
    @ApiOperation("更新兑换规则")
    @PostMapping("/GetMallCategoryList")
    public BizResult getMallCategoryList(@RequestBody BaseMallIDRequest request){
        return xtdService.getMallCategoryList(request);
    }

    /**
     * 获取消费积分记录
     * @param request
     * @return
     */
    @ApiOperation("获取消费积分记录")
    @PostMapping("/GreenIntegral/GetUserConsumeRecord")
    @CheckPermission(PermissionList.XTD_USER_CONSUME_RECORD)
    public BizResult getUserConsumeRecord(@RequestBody UserConsumeRecordRequest request){
        return xtdService.getUserConsumeRecord(request);
    }

    /**
     * 积分变更记录
     * @param request
     * @return
     */
    @ApiOperation("积分变更记录")
    @PostMapping("/GreenIntegral/GetGreenIntegralChangeRecord")
    @CheckPermission(PermissionList.XTD_INTEGRAL_CHANGE_RECORD)
    public BizResult getGreenIntegralChangeRecord(@RequestBody GreenIntegralChangeRecordRequest request){
        return xtdService.getGreenIntegralChangeRecordPage(request);
    }

    /**
     * 导出积分变更记录
     * @param request
     * @return
     */
    @ApiOperation("导出积分变更记录")
    @PostMapping("/GreenIntegral/Export/GreenIntegralChangeRecord")
    @CheckPermission(PermissionList.XTD_INTEGRAL_CHANGE_RECORD)
    public BizResult  exportGreenIntegralChangeRecord(@RequestBody GreenIntegralChangeRecordRequest request){
        var data=xtdService.getGreenIntegralChangeRecord(request);
        AddExportRequest addExportRequest = new AddExportRequest();
        addExportRequest.setUserID(getCurrUser().getId());
        addExportRequest.setUserName(getCurrUser().getName());
        addExportRequest.setMallID(request.getMallID());
        addExportRequest.setExportType(20055);
        addExportRequest.setFilterExp(JsonUtil.obj2String(request));
        addExportRequest.setGroupID(0L);
        List<String> exportField=new ArrayList(){
            {
                add("cardNo");
                add("refId");
                add("mobile");
                add("updateTimeStr");
                add("typeName");
                add("integral");
                add("createTimeStr");
                add("reason");
                add("statusName");
            }
        };
        commonUploadUtil.exportExcel(ModelConverterUtil.toVos(data, GreenIntegralChangeRecordDto.class),addExportRequest,exportField,"绿心变更记录"+ DateTimeUtil.formatDateyyyyMMddHHmmss(DateTime.now()) + ".xlsx",GreenIntegralChangeRecordDto.class);
        return  new BizResult();
    }

    /**
     * 手动调整绿心
     * @param request
     * @return
     */
    @ApiOperation("手动调整绿心")
    @PostMapping("/GreenIntegral/Modify")
    @CheckPermission(PermissionList.XTD_INTEGRAL_CHANGE_RECORD)
    public BizResult modifyIntegral(@RequestBody ModifyGreenIntegralRequest request){
        return xtdService.modifyIntegral(request);
    }

    /**
     * 获取绿心用户详情
     * @param request
     * @return
     */
    @ApiOperation("绿心用户详情")
    @PostMapping("/GreenIntegral/GetGreenUser")
    public BizResult<GreenUserDto> getGreenUser(@RequestBody GreenUserRequest request){
        return xtdService.getGreenUser(request);
    }

    /**
     * 绿心用户详情
     * @param request
     * @return
     */
    @ApiOperation("绿心用户详情")
    @PostMapping("/GreenIntegral/GetGreenUserPage")
    public BizResult<Pager<GreenUserDto>> getGreenUserPage(@RequestBody GreenUserPageRequest request){
        return xtdService.getGreenUserPage(request);
    }

    /**
     *获取公约商户的id
     * @param request
     * @return
     */
    @ApiOperation("获取公约商户的id")
    @PostMapping("/GreenIntegral/GetGreenConventionShopIds")
    public BizResult getGreenConventionShopIds(@RequestBody BaseMallIDRequest request){
        return xtdService.getGreenConventionShopIds(request);
    }

    /**
     *获取规则中的业态
     * @param request
     * @return
     */
    @ApiOperation("获取规则中的业态")
    @PostMapping("/GreenIntegral/GetGreenIntegralRuleCommercialTypes")
    public BizResult getGreenIntegralRuleCommercialTypes(@RequestBody BaseIdRequest request){
        return xtdService.getGreenIntegralRuleCommercialTypes(request);
    }

    /**
     * 获取规则中的商户
     * @param request
     * @return
     */
    @ApiOperation("获取规则中的商户")
    @PostMapping("/GreenIntegral/GetGreenIntegralRuleShops")
    public BizResult getGreenIntegralRuleShops(@RequestBody BaseIdRequest request){
        return xtdService.getGreenIntegralRuleShops(request);
    }

    /**
     * 分页获取规则引擎列表
     * @param request
     * @return
     */
    @ApiOperation("分页获取规则引擎列表")
    @PostMapping("/GreenIntegral/GetGreenMemberQuestList")
    @CheckPermission(PermissionList.XTD_INTEGRAL_QUEST)
    public BizResult getGreenMemberQuestList(@RequestBody GreenMemberQuestRequest request){
        return xtdService.getGreenMemberQuestList(request);
    }

    /**
     * 获取规则引擎详情
     * @param request
     * @return
     */
    @ApiOperation("获取规则引擎详情")
    @PostMapping("/GreenIntegral/GetGreenMemberQuest")
    public BizResult getGreenMemberQuest(@RequestBody IdRequest request){
        return xtdService.getGreenMemberQuest(request);
    }

    /**
     * 更新规则引擎
     * @param request
     * @return
     */
    @ApiOperation("更新规则引擎")
    @PostMapping("/GreenIntegral/UpdateGreenMemberQuest")
    @CheckPermission(PermissionList.XTD_INTEGRAL_QUEST)
    public BizResult updateGreenMemberQuest(@RequestBody UpdateGreenMemberQuestRequest request){
        return xtdService.updateGreenMemberQuest(request);
    }

    /**
     * 更新规则引擎状态
     * @param request
     * @return
     */
    @ApiOperation("更新规则引擎状态")
    @PostMapping("/GreenIntegral/UpdateGreenMemberQuestStatus")
    @CheckPermission(PermissionList.XTD_INTEGRAL_QUEST)
    public BizResult updateGreenMemberQuestStatus(@RequestBody UpdateStatusRequest request){
        return xtdService.updateGreenMemberQuestStatus(request);
    }

    /**
     * 获取任务奖励记录
     * @param request
     * @return
     */
    @ApiOperation("获取任务奖励记录")
    @PostMapping("/GreenIntegral/GetGreenMemberQuestRecord")
    @CheckPermission(PermissionList.XTD_INTEGRAL_QUEST)
    public BizResult getGreenMemberQuestRecord(@RequestBody GreenMemberQuestRecordRequest request){
        return xtdService.getGreenMemberQuestRecord(request);
    }

    //endregion

    //region 绿心兑换金额规则
    /**
     * 获取绿心兑换金额配置
     * @param request
     * @return
     */
    @ApiOperation("获取任务奖励记录")
    @PostMapping("/GreenIntegral/GetAmountExchangeRule")
    @CheckPermission(PermissionList.XTD_INTEGRAL_PREFERENTIAL_CONFIG)
    public BizResult<AmountExchangeRuleDto> getAmountExchangeRule(@RequestBody BaseMallIDRequest request){
        return xtdService.getAmountExchangeRule(request);
    }

    /**
     * 更新绿心兑换金额配置
     * @param request
     * @return
     */
    @ApiOperation("获取任务奖励记录")
    @PostMapping("/GreenIntegral/UpdateAmountExchangeRule")
    @CheckPermission(PermissionList.XTD_INTEGRAL_PREFERENTIAL_CONFIG)
    public BizResult updateAmountExchangeRule(@RequestBody AmountExchangeRuleRequest request){
        return xtdService.updateAmountExchangeRule(request);
    }
    //endregion
    //region style Ⅱ 活动
    /**
     * 获取配置信息
     *
     * @param request
     * @return
     */
    @ApiOperation("获取配置信息")
    @PostMapping("/StyleInviteNew/GetInviteNewConfig")
    public BizResult<InviteNewConfigDto> getInviteNewConfig(@RequestBody BaseMallIDRequest request) {
        return xtdService.getInviteNewConfig(request);
    }

    /**
     * 更新配置信息
     * @param request
     * @return
     */
    @ApiOperation("获取配置信息")
    @PostMapping("/StyleInviteNew/UpdateInviteNewConfig")
    public BizResult updateInviteNewConfig(@RequestBody UpdateInviteNewConfigRequest request) {
        return xtdService.updateInviteNewConfig(request);
    }
    //endregion

    //region  活动配置

    /**
     * 获取活动列表
     * @return
     */
    @ApiOperation("获取活动列表")
    @PostMapping("/StyleInviteNew/GetInviteNewActivityList")
    public BizResult<Pager<BaseInviteNewActivityDto>>  getInviteNewActivityList(@RequestBody InviteNewActivityListRequest request){
        return xtdService.getInviteNewActivityList(request);
    }
    /**
     * 新增或者修改活动
     * @param request
     * @return
     */
    @ApiOperation("新增或者修改活动")
    @PostMapping("/StyleInviteNew/UpdateInviteNewActivity")
    public BizResult updateInviteNewActivity(@RequestBody updateInviteNewActivityRequest request){
        return xtdService.updateInviteNewActivity(request);
    }

    /**
     *获取详情
     * @param request
     * @return
     */
    @ApiOperation("获取详情")
    @PostMapping("/StyleInviteNew/GetInviteNewActivity")
    public BizResult<InviteNewActivityDto> getInviteNewActivity(@RequestBody IdRequest request){
        return xtdService.getInviteNewActivity(request);
    }

    /**
     * 更新活动状态
     *
     * @param request
     * @return
     */
    @ApiOperation("更新活动状态")
    @PostMapping("/StyleInviteNew/UpdateInviteNewActivityStatus")
    public BizResult updateInviteNewActivityStatus(@RequestBody UpdateStatusRequest request) {
        return xtdService.updateInviteNewActivityStatus(request);
    }
    //endregion
    //region 活动券

    /**
     * 获取活动券列表
     * @param request
     * @return
     */
    @ApiOperation("获取活动券列表")
    @PostMapping("/StyleInviteNew/GetInviteNewActivityCouponList")
    public BizResult getInviteNewActivityCouponList(@RequestBody InviteNewActivityCouponListRequest request){
         return  xtdService.getInviteNewActivityCouponList(request);
    }
    /**
     * 获取商户券信息
     * @return
     */
    @ApiOperation("获取商户券信息")
    @PostMapping("/StyleInviteNew/GetInviteNewActivityCoupon")
    public BizResult<InviteNewActivityCouponDto> getInviteNewActivityCoupon(@RequestBody IdRequest request){
        return  xtdService.getInviteNewActivityCoupon(request);
    }

    /**
     * 添加商户券信息
     * @return
     */
    @ApiOperation("添加商户券信息")
    @PostMapping("/StyleInviteNew/AddInviteNewActivityCoupon")
    public BizResult addInviteNewActivityCoupon(@RequestBody UpdateInviteNewActivityCouponRequest request){
        return  xtdService.addInviteNewActivityCoupon(request);
    }

    /**
     * 更新商户券信息
     * @param request
     * @return
     */
    @ApiOperation("更新商户券信息")
    @PostMapping("/StyleInviteNew/UpdateInviteNewActivityCoupon")
    public BizResult updateInviteNewActivityCoupon(@RequestBody UpdateInviteNewActivityCouponRequest request){
        if(request.getId()<=0){
            return  xtdService.addInviteNewActivityCoupon(request);
        }
        return  xtdService.updateInviteNewActivityCoupon(request);
    }

    /**
     * 更新活动状态
     *
     * @param request
     * @return
     */
    @ApiOperation("更新活动状态")
    @PostMapping("/StyleInviteNew/UpdateInviteNewActivityCouponStatus")
    public BizResult updateInviteNewActivityCouponStatus(@RequestBody  UpdateStatusRequest request) {
        return  xtdService.updateInviteNewActivityCouponStatus(request);
    }

    /**
     * 获取商户信息
     * @param request
     * @return
     */
    @ApiOperation("获取商户信息")
    @PostMapping("/StyleInviteNew/GetShopInfo")
    private BizResult<ShopInfoDto> getShopInfo(@RequestBody IdRequest request){
        return  xtdService.getShopInfo(request);
    }
    //region 领取记录

    /**
     * 领取记录
     * @param request
     * @return
     */
    @ApiOperation("领取记录")
    @PostMapping("/StyleInviteNew/GetInviteNewRecordList")
    public BizResult<Pager<InviteNewRecordDto>> getInviteNewRecordList(@RequestBody  ReceiverRecordListRequest request){
        return xtdService.getInviteNewRecordList(request);
    }
    //endregion
    //endregion

    //region 员工券
    /**
     * 导入员工
     * @param request
     * @return
     */
    @ApiOperation("导入员工")
    @PostMapping("/Employee/Import")
    @CheckPermission(PermissionList.XTD_EMPLOYEE_COUPON)
    public BizResult importEmployee(@RequestBody  ImportEmployeeRequest request) {
        return  xtdService.importEmployee(request);
    }
    /**
     * 获取员工分页数据
     * @return
     */
    @ApiOperation("获取员工分页数据")
    @PostMapping("/Employee/GetEmployeePage")
    public BizResult<Pager<EmployeeDto>> getEmployeePage(@RequestBody  EmployeePageRequest request){
        return  xtdService.getEmployeePage(request);
    }
    /**
     * 员工券领取记录
     * @return
     */
    @ApiOperation("员工券领取记录")
    @PostMapping("/Employee/GetEmployeeReceiveCouponRecordPage")
    public BizResult<Pager<EmployeeReceiveCouponRecordDto>>  getEmployeeReceiveCouponRecordPage(@RequestBody  EmployeeReceiveCouponRecordPageRequest request){
        return  xtdService.getEmployeeReceiveCouponRecordPage(request);
    }

    /**
     * 员工券领取记录
     * @return
     */
    @ApiOperation("删除员工")
    @PostMapping("/Employee/Delete")
    public BizResult deleteEmployee(@RequestBody  UpdateStatusRequest request){
        return  xtdService.deleteEmployee(request);
    }
    //endregion

    //region 朗廷活动记录列表
    @ApiOperation("获取朗廷活动记录列表")
    @PostMapping("/LangTing/GetActivityRecordList")
    public BizResult<Pager<GetActivityRecordResponse>>  GetActivityRecordList(@RequestBody GetActivityRecordRequest request){
        return xtdService.GetActivityRecordList(request);
    }

    /**
     * 逻辑删除朗廷活动记录
     * @param request
     * @return
     */
    @ApiOperation("逻辑删除朗廷活动记录")
    @PostMapping("/LangTing/DeleteActivityRecord")
    public BizResult deleteActivityRecord(@RequestBody DeleteActivityRecordRequest request){
        return xtdService.deleteActivityRecord(request);
    }
    //endregion

    //region 车牌绑定功能
    /**
     * 管理后台绑定车牌
     * @param request
     * @return
     */
    @ApiOperation("管理后台绑定车牌")
    @PostMapping("/BindCar/Bind")
    @CheckPermission(PermissionList.XTD_BIND_CAR)
    public BizResult adminBindCar(@RequestBody BindCarRequest request) {
        return xtdService.bindCar(request);
    }
    
    /**
     * 管理后台解绑车牌
     * @param request
     * @return
     */
    @ApiOperation("管理后台解绑车牌")
    @PostMapping("/BindCar/Unbind")
    @CheckPermission(PermissionList.XTD_BIND_CAR)
    public BizResult adminUnbindCar(@RequestBody UnBindCarRequest request) {
        if (request.getId() == 0) {
            return new BizResult(0, "绑定记录ID不能为空");
        }
        return xtdService.unBindCar(request);
    }
    
    /**
     * 获取车牌绑定列表
     * @param request
     * @return
     */
    @ApiOperation("获取车牌绑定列表")
    @PostMapping("/BindCar/GetBindCarList")
    @CheckPermission(PermissionList.XTD_BIND_CAR)
    public BizResult adminGetBindCarList(@RequestBody BindCarListRequest request) {
        return xtdService.getBindCarList(request);
    }
    
    /**
     * 获取XTD车牌绑定配置
     * @param request
     * @return
     */
    @ApiOperation("获取XTD车牌绑定配置")
    @PostMapping("/BindCar/GetSetting")
    @CheckPermission(PermissionList.XTD_BIND_CAR)
    public BizResult getBindCarSetting(@RequestBody BindCarSettingRequest request) {
        return xtdService.getBindCarSetting(request);
    }

    /**
     * 更新XTD车牌绑定配置
     * @param request
     * @return
     */
    @ApiOperation("更新XTD车牌绑定配置")
    @PostMapping("/BindCar/UpdateSetting")
    @CheckPermission(PermissionList.XTD_BIND_CAR)
    public BizResult updateBindCarSetting(@RequestBody UpdateBindCarSettingRequest request) {
        return xtdService.updateBindCarSetting(request);
    }
    //endregion

    //region 会籍
    /**
     * 获取会籍审核列表
     * @param request
     * @return
     */
    @ApiOperation("获取会籍审核列表")
    @PostMapping("/HJ/GetAuditRecordPageList")
    @CheckPermission(PermissionList.XTD_HJ_AUDIT)
    public BizResult<Pager<HJAuditRecordDto>> getHJAuditRecordPageList(@RequestBody HJAuditRecordPageRequest request){
        return xtdService.getHJAuditRecordPageList(request);
    }
    /**
     * 会籍审核
     * @param request
     * @return
     */
    @ApiOperation("会籍审核")
    @PostMapping("/HJ/UpdateAuditRecord")
    @CheckPermission(PermissionList.XTD_HJ_AUDIT)
    public BizResult updateAuditRecord(@RequestBody UpdateAuditRecordRequest request){
        return xtdService.updateAuditRecord(request);
    }
    //endregion


    //region 社区巴士配置

    /**
     * 更新社区巴士配置（富文本）
     *
     * @return
     */
    @ApiOperation("更新社区巴士配置")
    @PostMapping("/UpdateCommunityBusConfig")
    public BizResult updateCommunityBusConfig(@RequestBody UpdateCustomComponentRequest request) {
        return xtdService.updateCommunityBusConfig(request);
    }

    /**
     * 查询社区巴士配置（富文本）
     *
     * @return
     */
    @ApiOperation("查询社区巴士配置")
    @PostMapping("/GetCommunityBusConfig")
    public BizResult<String> getCommunityBusConfig(@RequestBody BaseMallIDRequest request) {
        return xtdService.getCommunityBusConfig(request);
    }
    //endregion

    //region 商户定制

    /**
     * 获取商户额外字段分页列表
     * @param request 分页查询请求
     * @return 分页结果
     */
    @ApiOperation("获取商户额外字段分页列表")
    @PostMapping("/Shop/GetShopExtraFieldPageList")
    @CheckPermission(PermissionList.XTD_Shop_Custom)
    public BizResult<Pager<ShopExtraFieldDto>> getShopExtraFieldPageList(@RequestBody ShopExtraFieldPageRequest request) {
        return xtdService.getShopExtraFieldPageList(request);
    }

    /**
     * 获取商户额外字段详情
     * @param request ID请求
     * @return 详情
     */
    @ApiOperation("获取商户额外字段详情")
    @PostMapping("/Shop/GetShopExtraField")
    @CheckPermission(PermissionList.XTD_Shop_Custom)
    public BizResult<ShopExtraFieldDto> getShopExtraField(@RequestBody IdRequest request) {
        return xtdService.getShopExtraField(request);
    }

    /**
     * 编辑商户额外字段（仅编辑非标准字段）
     * @param request 编辑请求
     * @return 操作结果
     */
    @ApiOperation("编辑商户额外字段")
    @PostMapping("/Shop/UpdateShopExtraField")
    @CheckPermission(PermissionList.XTD_Shop_Custom)
    public BizResult updateShopExtraField(@RequestBody UpdateShopExtraFieldRequest request) {
        return xtdService.updateShopExtraField(request);
    }

    /**
     * 删除商户额外字段
     * @param request 状态请求
     * @return 操作结果
     */
    @ApiOperation("删除商户额外字段")
    @PostMapping("/Shop/DeleteShopExtraField")
    @CheckPermission(PermissionList.XTD_Shop_Custom)
    public BizResult deleteShopExtraField(@RequestBody UpdateStatusRequest request) {
        return xtdService.deleteShopExtraField(request);
    }

    /**
     * 批量导入商户品牌 Banner 图片
     * <p>
     * 前端先上传 zip 包获取 FileUrl；zip 包解压后应包含多个文件夹，
     * 文件夹以 ShopID 命名，文件夹内部为该商户的 Banner 图片。
     * 后端会异步下载 zip、解压、将图片上传到 OSS，
     * 最终将图片地址写入对应 ShopExtraField 的 BrandBannerImages 字段。
     * @param request 导入请求（包含 zip 包 FileUrl）
     * @return 操作结果
     */
    @ApiOperation("批量导入商户品牌Banner图片(zip)")
    @PostMapping("/Shop/ImportBrandBannerImages")
    @CheckPermission(PermissionList.XTD_Shop_Custom)
    public BizResult importBrandBannerImages(@RequestBody ImportBrandBannerImagesRequest request) {
        return xtdService.importBrandBannerImages(request);
    }

    /**
     * 批量导入商户推荐菜
     * <p>
     * 前端先上传 zip 包获取 FileUrl；zip 包解压后应包含多个文件夹，
     * 文件夹以 ShopID 命名，文件夹内部为该商户的推荐菜图片，图片文件名即菜名。
     * 后端会异步下载 zip、解压、将图片上传到 OSS，最终将 (菜名, 图片地址)
     * 组装成 RecommendDish 列表写入对应 ShopExtraField 的 RecommendDishes 字段。
     * @param request 导入请求（包含 zip 包 FileUrl）
     * @return 操作结果
     */
    @ApiOperation("批量导入商户推荐菜(zip)")
    @PostMapping("/Shop/ImportRecommendDishes")
    @CheckPermission(PermissionList.XTD_Shop_Custom)
    public BizResult importRecommendDishes(@RequestBody ImportRecommendDishesRequest request) {
        return xtdService.importRecommendDishes(request);
    }

    /**
     * 批量导入商户餐饮标签
     * <p>
     * 前端先上传 zip 包获取 FileUrl；zip 包解压后应包含多个文件夹，
     * 文件夹以 ShopID 命名，文件夹内部为该商户的餐饮标签图片
     * （C 端展示的餐饮标签本身即为图片）。
     * 后端会异步下载 zip、解压、将图片上传到 OSS，最终将图片地址列表
     * 写入对应 ShopExtraField 的 CateringTags 字段。
     * @param request 导入请求（包含 zip 包 FileUrl）
     * @return 操作结果
     */
    @ApiOperation("批量导入商户餐饮标签(zip)")
    @PostMapping("/Shop/ImportCateringTags")
    @CheckPermission(PermissionList.XTD_Shop_Custom)
    public BizResult importCateringTags(@RequestBody ImportCateringTagsRequest request) {
        return xtdService.importCateringTags(request);
    }

    /**
     * 批量导入商户额外字段(Excel)
     * <p>
     * 前端先上传 Excel 获取 FileUrl；Excel 列结构：
     * 商户ID、开业时间(yyyy-MM-dd HH:mm:ss)、
     * 是否含包厢预定(是/否，仅餐饮商户 ShopType=2 生效)、
     * 品牌简介(不超过 200 字，仅非餐饮商户 ShopType!=2 生效)。
     * 后端会异步下载 Excel、按行解析并更新对应 ShopExtraField 的
     * OpeningTime、HasPrivateRoom、BrandIntroduction。
     * @param request 导入请求（包含 Excel FileUrl）
     * @return 操作结果
     */
    @ApiOperation("批量导入商户额外字段(Excel)")
    @PostMapping("/Shop/ImportShopExtraField")
    @CheckPermission(PermissionList.XTD_Shop_Custom)
    public BizResult importShopExtraField(@RequestBody ImportShopExtraFieldRequest request) {
        return xtdService.importShopExtraField(request);
    }

    /**
     * 获取一级业态分类列表（分页+名称模糊查询）
     */
    @ApiOperation("获取一级业态分类列表")
    @PostMapping("/Shop/GetShopCategoryList")
    public BizResult<com.jd.mallcoo.custom.mp.contract.base.Pager<com.jd.mallcoo.custom.mp.contract.dto.xtd.shop.ShopCategoryDto>> getShopCategoryList(
            @RequestBody com.jd.mallcoo.custom.mp.contract.request.xtd.shop.ShopCategoryPageRequest request) {
        return xtdService.getShopCategoryList(request);
    }

    /**
     * 更新一级业态分类增值服务
     */
    @ApiOperation("更新一级业态分类增值服务")
    @PostMapping("/Shop/UpdateShopCategory")
    @CheckPermission(PermissionList.XTD_Shop_Custom)
    public BizResult<com.jd.mallcoo.custom.mp.contract.dto.xtd.shop.ShopCategoryDto> updateShopCategory(
            @RequestBody com.jd.mallcoo.custom.mp.contract.request.xtd.shop.UpdateShopCategoryRequest request) {
        return xtdService.updateShopCategory(request);
    }

    /**
     * 批量导入一级业态增值服务
     */
    @ApiOperation("批量导入一级业态增值服务")
    @PostMapping("/Shop/ImportShopCategoryValueServices")
    @CheckPermission(PermissionList.XTD_Shop_Custom)
    public BizResult importShopCategoryValueServices(
            @RequestBody com.jd.mallcoo.custom.mp.contract.request.xtd.shop.ImportShopCategoryValueServicesRequest request) {
        return xtdService.importShopCategoryValueServices(request);
    }

    /**
     * 全量同步商户及业态数据
     * @param request 包含商场ID的请求
     * @return 操作结果
     */
    @ApiOperation("全量同步商户及业态数据")
    @PostMapping("/Shop/SyncShopData")
    @CheckPermission(PermissionList.XTD_Shop_Custom)
    public BizResult syncShopData(@RequestBody BaseMallIDRequest request) {
        return xtdService.syncShopData(request);
    }

    //endregion

    //region 服务管理

    /**
     * 查询主服务列表
     */
    @ApiOperation("查询主服务列表")
    @PostMapping("/Service/GetServiceList")
    @CheckPermission(PermissionList.XTD_Service_Custom)
    public BizResult<List<XTDServiceDto>> getServiceList(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> xtdService.queryServiceList(x), request);
    }

    /**
     * 新建或编辑主服务
     */
    @ApiOperation("新建或编辑主服务")
    @PostMapping("/Service/SaveService")
    @CheckPermission(PermissionList.XTD_Service_Custom)
    public BizResult<XTDServiceDto> saveService(@RequestBody XTDServiceRequest request) {
        return getResult(x -> xtdService.saveService(x), request);
    }

    /**
     * 删除服务
     */
    @ApiOperation("删除服务")
    @PostMapping("/Service/DeleteService")
    @CheckPermission(PermissionList.XTD_Service_Custom)
    public BizResult<Boolean> deleteService(@RequestBody XTDDeleteServiceRequest request) {
        return getResult(x -> xtdService.deleteService(x), request);
    }

    /**
     * 切换服务启用/禁用状态
     */
    @ApiOperation("切换服务状态")
    @PostMapping("/Service/ChangeServiceStatus")
    @CheckPermission(PermissionList.XTD_Service_Custom)
    public BizResult<Boolean> changeServiceStatus(@RequestBody XTDChangeServiceStatusRequest request) {
        return getResult(x -> xtdService.changeServiceStatus(x), request);
    }

    /**
     * 切换单个主服务置顶状态（一个商城下最多一个置顶主服务）
     */
    @ApiOperation("切换主服务置顶")
    @PostMapping("/Service/ChangeServiceTop")
    @CheckPermission(PermissionList.XTD_Service_Custom)
    public BizResult<Boolean> changeServiceTop(@RequestBody XTDChangeServiceTopRequest request) {
        return getResult(x -> xtdService.changeServiceTop(x), request);
    }

    /**
     * 拖拽排序
     */
    @ApiOperation("服务排序")
    @PostMapping("/Service/SortService")
    @CheckPermission(PermissionList.XTD_Service_Custom)
    public BizResult<Boolean> sortService(@RequestBody XTDSortServiceRequest request) {
        return getResult(x -> xtdService.sortService(x), request);
    }

    /**
     * 单条修改 SortOrder（主服务通用）
     */
    @ApiOperation("修改服务SortOrder")
    @PostMapping("/Service/UpdateSortOrder")
    @CheckPermission(PermissionList.XTD_Service_Custom)
    public BizResult<Boolean> updateSortOrder(@RequestBody XTDUpdateSortOrderRequest request) {
        return getResult(x -> xtdService.updateSortOrder(x), request);
    }

    //endregion

    //region 车场首页配置
    /**
     * 更新车场首页配置
     *
     * @return
     */
    @ApiOperation("更新车场首页配置")
    @PostMapping("/UpdateParkHomeConfig")
    public BizResult updateParkHomeConfig(@RequestBody UpdateCustomComponentRequest request) {
        return xtdService.updateParkHomeConfig(request);
    }

    /**
     * 查询车场首页配置
     *
     * @return
     */
    @ApiOperation("查询车场首页配置")
    @PostMapping("/GetParkHomeConfig")
    public BizResult<String> getParkHomeConfig(@RequestBody BaseMallIDRequest request) {
        return xtdService.getParkHomeConfig(request);
    }
    //endregion
    //region 停车场配置

    /**
     * 查询停车场配置分页列表
     * @param request 分页查询请求
     * @return 停车场配置分页结果
     */
    @ApiOperation("查询停车场配置列表")
    @PostMapping("/Park/GetParkExtendPageList")
    @CheckPermission(PermissionList.XTD_Park_Extend)
    public BizResult<Pager<com.jd.mallcoo.custom.mp.contract.dto.xtd.XTDParkExtendDto>> getParkExtendPageList(
            @RequestBody com.jd.mallcoo.custom.mp.contract.request.xtd.park.ParkExtendPageRequest request) {
        return xtdService.getParkExtendPageList(request);
    }

    /**
     * 获取停车场配置详情
     * @param request ID请求
     * @return 停车场配置详情
     */
    @ApiOperation("获取停车场配置详情")
    @PostMapping("/Park/GetParkExtend")
    @CheckPermission(PermissionList.XTD_Park_Extend)
    public BizResult<com.jd.mallcoo.custom.mp.contract.dto.xtd.XTDParkExtendDto> getParkExtend(
            @RequestBody IdRequest request) {
        return xtdService.getParkExtend(request);
    }

    /**
     * 新增或编辑停车场配置
     * @param request 新增/编辑请求，id=0 时为新增，id>0 时为编辑
     * @return 操作结果
     */
    @ApiOperation("新增或编辑停车场配置")
    @PostMapping("/Park/SaveParkExtend")
    @CheckPermission(PermissionList.XTD_Park_Extend)
    public BizResult<com.jd.mallcoo.custom.mp.contract.dto.xtd.XTDParkExtendDto> saveParkExtend(
            @RequestBody com.jd.mallcoo.custom.mp.contract.request.xtd.park.SaveParkExtendRequest request) {
        return xtdService.saveParkExtend(request);
    }

    /**
     * 调整停车场状态（启用/禁用）
     * @param request 状态调整请求，status: 0=禁用，1=启用
     * @return 操作结果
     */
    @ApiOperation("调整停车场状态")
    @PostMapping("/Park/UpdateParkExtendStatus")
    @CheckPermission(PermissionList.XTD_Park_Extend)
    public BizResult<Boolean> updateParkExtendStatus(@RequestBody UpdateStatusRequest request) {
        return xtdService.updateParkExtendStatus(request);
    }

    //endregion

    //region 内容配置

    /**
     * 新增/编辑内容配置
     *
     * @param request
     * @return
     */
    @ApiOperation("新增/编辑内容配置")
    @PostMapping("/ContentConfig/Save")
    @CheckPermission(PermissionList.XTD_CONTENT_CONFIG)
    public BizResult saveContentConfig(@RequestBody SaveXTDContentConfigRequest request) {
        return xtdService.saveContentConfig(request);
    }

    /**
     * 获取内容配置列表
     *
     * @param request
     * @return
     */
    @ApiOperation("获取内容配置列表")
    @PostMapping("/ContentConfig/GetList")
    @CheckPermission(PermissionList.XTD_CONTENT_CONFIG)
    public BizResult<Pager<XTDContentConfigDto>> getContentConfigList(@RequestBody XTDContentConfigListRequest request) {
        return xtdService.getContentConfigList(request);
    }

    /**
     * 获取内容配置详情
     *
     * @param request
     * @return
     */
    @ApiOperation("获取内容配置详情")
    @PostMapping("/ContentConfig/Get")
    @CheckPermission(PermissionList.XTD_CONTENT_CONFIG)
    public BizResult<XTDContentConfigDto> getContentConfig(@RequestBody IdRequest request) {
        return xtdService.getContentConfig(request);
    }

    /**
     * 删除内容配置（逻辑删除）
     *
     * @param request
     * @return
     */
    @ApiOperation("删除内容配置")
    @PostMapping("/ContentConfig/Delete")
    @CheckPermission(PermissionList.XTD_CONTENT_CONFIG)
    public BizResult deleteContentConfig(@RequestBody IdRequest request) {
        return xtdService.deleteContentConfig(request);
    }

    /**
     * 获取内容二级分类列表（代理 content 服务，原样透传返回结果）
     *
     * @param request
     * @return
     */
    @ApiOperation("获取内容二级分类列表")
    @PostMapping("/Article/GetSubCategoryList")
    @CheckPermission(PermissionList.XTD_CONTENT_CONFIG)
    public BizResult<Object> getSubCategoryList(@RequestBody ArticleSubCategoryRequest request) {
        return xtdService.getSubCategoryList(request);
    }

    //endregion

    //region 住宅积分转化
    /**
     * 获取住宅积分转化规则
     * @param request
     * @return
     */
    @ApiOperation("获取住宅积分转化规则")
    @PostMapping("/ExchangePoints/ExchangeRuleDetail")
    @CheckPermission(PermissionList.XTD_RESIDENTIAL_INTEGRAL_EXCHANGE)
    public BizResult<XTDExchangePointsRule> exchangeRuleDetail(@RequestBody BaseMallIDRequest request) {
        return xtdService.exchangeRuleDetail(request);
    }

    /**
     * 更新住宅积分转化规则
     * @param request
     * @return
     */
    @ApiOperation("更新住宅积分转化规则")
    @PostMapping("/ExchangePoints/UpdateExchangeRule")
    @CheckPermission(PermissionList.XTD_RESIDENTIAL_INTEGRAL_EXCHANGE)
    public BizResult updateExchangeRule(@RequestBody UpdateXTDExchangeRuleRequest request) {
        return xtdService.updateExchangeRule(request);
    }

    /**
     * 住宅积分转化记录分页查询
     * @param request
     * @return
     */
    @ApiOperation("住宅积分转化记录分页查询")
    @PostMapping("/ExchangePoints/ExchangeRecordList")
    @CheckPermission(PermissionList.XTD_RESIDENTIAL_INTEGRAL_EXCHANGE)
    public BizResult exchangeRecordList(@RequestBody XTDExchangeRecordRequest request) {
        return xtdService.exchangeRecordList(request);
    }

    /**
     * 住宅积分转化记录导出
     * @param request
     * @return
     */
    @ApiOperation("住宅积分转化记录导出")
    @PostMapping("/ExchangePoints/ExchangeRecordExport")
    @CheckPermission(PermissionList.XTD_RESIDENTIAL_INTEGRAL_EXCHANGE)
    public BizResult exchangeRecordExport(@RequestBody XTDExchangeRecordRequest request) {
        var dataList = xtdService.exchangeRecordExportList(request);
        AddExportRequest addExportRequest = new AddExportRequest();
        addExportRequest.setUserID(getCurrUser().getId());
        addExportRequest.setUserName(getCurrUser().getName());
        addExportRequest.setMallID(request.getMallID());
        addExportRequest.setExportType(20142);
        addExportRequest.setFilterExp(JsonUtil.obj2String(request));
        addExportRequest.setGroupID(0L);
        List<String> exportField = new ArrayList() {
            {
                add("exchangeNo");
                add("mobile");
                add("cardNo");
                add("originPoints");
                add("destPoints");
                add("status");
                add("createTime");
            }
        };
        commonUploadUtil.exportExcel(dataList, addExportRequest, exportField,
                "住宅积分转化记录" + DateTimeUtil.formatDateyyyyMMddHHmmss(DateTime.now()) + ".xlsx",
                XTDExchangePointsRecordDto.class);
        return new BizResult();
    }

    //endregion

}
