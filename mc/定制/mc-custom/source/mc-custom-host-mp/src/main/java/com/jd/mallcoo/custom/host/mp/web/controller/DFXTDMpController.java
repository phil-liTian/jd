package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.dfxtd.GetInviteActivityListRequest;
import com.jd.mallcoo.custom.mp.contract.request.dfxtd.GetInviteRecordListRequest;
import com.jd.mallcoo.custom.mp.contract.request.dfxtd.SaveInviteActivityRequest;
import com.jd.mallcoo.custom.mp.contract.request.dfxtd.UpdateActivityStatusRequest;
import com.jd.mallcoo.custom.mp.contract.request.xingheCZK.GetShoppingCardListRequest;
import com.jd.mallcoo.custom.mp.contract.request.xingheCZK.GetShoppingCardOrderListRequest;
import com.jd.mallcoo.custom.mp.contract.response.dfxtd.GetInviteRecordResponse;
import com.jd.mallcoo.custom.mp.contract.response.dfxtd.InviteActivityDtoResponse;
import com.jd.mallcoo.custom.mp.contract.response.xingheCZK.RewardRecordDTO;
import com.jd.mallcoo.custom.mp.contract.response.xingheCZK.ShoppingCardOrderResponse;
import com.jd.mallcoo.custom.mp.contract.response.xingheCZK.ShoppingCardResponse;
import com.jd.mallcoo.custom.mpcore.service.custom.DFXTDMpService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import javax.validation.Valid;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;


@RestController
@RequestMapping("/DongFangMP")
@Api(tags = "东方新天地定制邀新活动后台接口")
public class DFXTDMpController extends BaseController{

    @Autowired
    private DFXTDMpService dfxtdMpService;

    @ApiOperation("查询活动列表")
    @RequestMapping(value = "/GetActivityList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.DongFangXinTianDi_InviteActivity_List)
    public BizResult<Pager<InviteActivityDtoResponse>> GetActivityList(@RequestBody GetInviteActivityListRequest request){
        return getResult(x -> dfxtdMpService.getActivityList(x), request);
    }

    @ApiOperation("查询活动详情")
    @RequestMapping(value = "/GetActivityDetail", method = RequestMethod.POST)
    @CheckPermission(PermissionList.DongFangXinTianDi_InviteActivity_Detail)
    public BizResult<InviteActivityDtoResponse> GetActivityDetail(@RequestBody IdRequest request){
        return getResult(x -> dfxtdMpService.getActivityDetail(x), request);
    }

    @ApiOperation("保存/更新配置")
    @RequestMapping(value = "/SaveActivityConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.DongFangXinTianDi_InviteActivity_Edit)
    public BizResult<Boolean> SaveActivityConfig(@RequestBody SaveInviteActivityRequest request){
        return getResult(x -> dfxtdMpService.saveActivityConfig(x), request);
    }


    @ApiOperation("复制活动配置")
    @RequestMapping(value = "/CopyActivityByID", method = RequestMethod.POST)
    @CheckPermission(PermissionList.DongFangXinTianDi_InviteActivity_Edit)
    public BizResult<Long> CopyActivityByID(@RequestBody @Valid IdRequest request){
        return getResult(x -> dfxtdMpService.copyActivityByID(x), request);
    }

    @ApiOperation("修改活动状态")
    @RequestMapping(value = "/ChangeActivityStatus", method = RequestMethod.POST)
    @CheckPermission(PermissionList.DongFangXinTianDi_InviteActivity_ChangeStatus)
    public BizResult<Boolean> ChangeActivityStatus(@RequestBody @Valid UpdateActivityStatusRequest request){
        return getResult(x -> dfxtdMpService.changeActivityStatus(x), request);
    }

    @ApiOperation("获取参与记录列表")
    @RequestMapping(value = "/GetInviteRecordList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.DongFangXinTianDi_InviteRecord_List)
    public BizResult<Pager<GetInviteRecordResponse>> GetInviteRecordList(@RequestBody GetInviteRecordListRequest request){
        return getResult(x -> dfxtdMpService.getInviteRecordList(x), request);
    }

    @ApiOperation("获取订单奖励记录")
    @RequestMapping(value = "/GetInviteRecordRewardList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.DongFangXinTianDi_InviteRecord_List)
    public BizResult<List<RewardRecordDTO>> GetInviteRecordRewardList(@RequestBody IdRequest request) {
        return getResult(x -> dfxtdMpService.getInviteRecordRewardList(x), request);
    }


    @ApiOperation("导出参与记录列表")
    @GetMapping("/ExportInviteRecordList")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.DongFangXinTianDi_InviteRecordList_Export)
    public ResponseEntity<byte[]> exportInviteRecordList(GetInviteRecordListRequest request) throws Exception {
        request.setPageIndex(0);
        var data = dfxtdMpService.getInviteRecordList(request).getData();
        String fileName = "活动参与记录列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data, GetInviteRecordResponse.class, fileName);
    }


}
