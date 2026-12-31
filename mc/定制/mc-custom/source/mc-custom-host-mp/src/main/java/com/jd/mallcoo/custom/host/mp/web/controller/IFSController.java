package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.base.UpdateStatusRequest;
import com.jd.mallcoo.custom.mp.contract.dto.ifs.*;
import com.jd.mallcoo.custom.mpcore.service.custom.IFSService;
import com.jd.mallcoo.mp.user.auth.client.proxy.AuthApiClientProxy;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping("IFS")
@Api(tags = "IFS定制")
public class IFSController extends BaseController {
    @Autowired
    private IFSService ifsService;


    @ApiOperation("规则列表")
    @RequestMapping(value = "/getManzengRuleList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.IFS_ManzengRule)
    public BizResult<Pager<ManzengRuleListResponse>> getManzengRuleList(@RequestBody ManzengRuleListRequest request) {
        return getResult(x -> ifsService.getManzengRuleList(x), request);
    }

    @ApiOperation("保存规则")
    @RequestMapping(value = "/saveManzengRule", method = RequestMethod.POST)
    @CheckPermission(PermissionList.IFS_ManzengRule)
    public BizResult<Boolean> saveManzengRule(@RequestBody SaveManzengRuleRequest request) {
        return getResult(x -> ifsService.saveManzengRule(x), request);
    }

    @ApiOperation("删除规则")
    @RequestMapping(value = "/delManzengRule", method = RequestMethod.POST)
    @CheckPermission(PermissionList.IFS_ManzengRule)
    public BizResult<Boolean> delManzengRule(@RequestBody IdRequest request) {
        return getResult(x -> ifsService.delManzengRule(x), request);
    }

    @ApiOperation("IFS宝贝列表")
    @RequestMapping(value = "/babyList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.IFS_BabyList)
    public BizResult<Pager<BabyListResponse>> babyList(@RequestBody BabyListRequest request) {
        return getResult(x -> ifsService.babyList(x), request);
    }


    @ApiOperation("IFS宝贝列表")
    @RequestMapping(value = "/babyListExport", method = RequestMethod.GET)
    @CheckPermission(PermissionList.IFS_BabyList)
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> babyListExport(BabyListRequest request) throws Exception {
        request.cancelPage();
        var data = getResult(x -> ifsService.babyList(x), request);
        return exportV2(data.data.getData(), BabyListResponse.class, "宝贝信息");
    }


    //region 勋章权益优惠
    /**
     * 分页获取规则
     * @param request
     * @return
     */
    @ApiOperation("分页获取规则")
    @RequestMapping(value = "/GetMedalDiscountRuleList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.IFS_MEDAL_DISCOUNT)
    public BizResult<Pager<MedalDiscountRuleDto>> getMedalDiscountRuleList(@RequestBody  MedalDiscountRulePageRequest request) {
         return  ifsService.getMedalDiscountRuleList(request);
    }

    /**
     * 更新or新增勋章规则
     * @param request
     * @return
     */
    @ApiOperation("更新or新增勋章规则")
    @RequestMapping(value = "/UpdateMedalDiscountRule", method = RequestMethod.POST)
    @CheckPermission(PermissionList.IFS_MEDAL_DISCOUNT)
    public BizResult  updateMedalDiscountRule(@RequestBody UpdateMedalDiscountRuleRequest request)
    {
        return  ifsService.updateMedalDiscountRule(request);
    }

    /**
     * 获取勋章规则
     * @param request
     * @return
     */
    @ApiOperation("获取勋章规则")
    @RequestMapping(value = "/GetMedalDiscountRule", method = RequestMethod.POST)
    @CheckPermission(PermissionList.IFS_MEDAL_DISCOUNT)
    public BizResult<MedalDiscountRuleDto> getMedalDiscountRule(@RequestBody BaseIdRequest request){
        return  ifsService.getMedalDiscountRule(request);
    }

    /**
     * 变更规则状态
     * @return
     */
    @ApiOperation("变更规则状态")
    @RequestMapping(value = "/UpdateMedalDiscountRuleStatus", method = RequestMethod.POST)
    @CheckPermission(PermissionList.IFS_MEDAL_DISCOUNT)
    public BizResult updateMedalDiscountRuleStatus(@RequestBody UpdateStatusRequest request){
        return  ifsService.updateMedalDiscountRuleStatus(request);
    }

    /**
     * 分页获取抵扣订单
     * @param request
     * @return
     */
    @ApiOperation("分页获取抵扣订单")
    @RequestMapping(value = "/GetMedalDiscountOrderList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.IFS_MEDAL_DISCOUNT)
    public BizResult<Pager<MedalDiscountOrderDto>> getMedalDiscountOrderList(@RequestBody MedalDiscountOrderPageRequest request) {
        return  ifsService.getMedalDiscountOrderList(request);
    }
    //endregion

    //region 用户信息编辑
    @Autowired
    private AuthApiClientProxy clientProxy;
    @ApiOperation("获取用户资料")
    @RequestMapping(value = "User/GetUser", method = RequestMethod.POST)
    @CheckPermission({PermissionList.IFS_MODIFY_USER_INFO,PermissionList.IFS_ADMIN_MODIFY_USER_INFO})
    public ResultVO getUser(@RequestBody UserRequest request){
        var isHasPermission=clientProxy.appointHasPermission(String.valueOf(getCurrUser().getId()),PermissionList.IFS_ADMIN_MODIFY_USER_INFO,"");
        return ifsService.getUser(request,isHasPermission);
    }

    @ApiOperation("获取用户资料")
    @RequestMapping(value = "User/UpdateUser", method = RequestMethod.POST)
    @CheckPermission({PermissionList.IFS_MODIFY_USER_INFO,PermissionList.IFS_ADMIN_MODIFY_USER_INFO})
    public ResultVO updateUser(@RequestBody UpdateUserRequest request) throws IllegalAccessException {
        var isHasPermission=clientProxy.appointHasPermission(String.valueOf(getCurrUser().getId()),PermissionList.IFS_ADMIN_MODIFY_USER_INFO,"");
        return ifsService.updateUser(request,isHasPermission);
    }
    //endregion

    //region 【13001/13002】重庆IFS&时代广场-有客户经理的会员消费记录定制列表
    @ApiOperation("获取消费记录列表")
    @RequestMapping(value = "/GetConsumeBonus", method = RequestMethod.POST)
    @CheckPermission(PermissionList.IFS_GET_CONSUME_BONUS_LIST)
    public BizResult<Pager<ConsumeBonusDto>> getConsumeBonus(@RequestBody GetConsumeBonusRequest request){
        return ifsService.getConsumeBonus(request);
    }
    @ApiOperation("获取退积分列表")
    @RequestMapping(value = "/GetRefundConsumeBonus", method = RequestMethod.POST)
    @CheckPermission(PermissionList.IFS_GET_REFUND_CONSUME_BONUS_LIST)
    public BizResult<Pager<RefundConsumeBonusDto>> getRefundConsumeBonus(@RequestBody GetRefundConsumeBonusRequest request){
        return ifsService.getRefundConsumeBonus(request);
    }
    //endregion

}
