package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.dto.wuyue.*;
import com.jd.mallcoo.custom.mp.contract.request.wuyue.QryWYApplicationFormInfoPageReq;
import com.jd.mallcoo.custom.mp.contract.request.wuyue.QryWYCarOwnerInfoPageReq;
import com.jd.mallcoo.custom.mp.contract.request.wuyue.QryWYMallManagerInfoPageReq;
import com.jd.mallcoo.custom.mp.contract.request.wuyue.QryWYPayOrderInfoPageReq;
import com.jd.mallcoo.custom.mp.contract.request.wuyue.SaveWYMallManagerInfoReq;
import com.jd.mallcoo.custom.mp.contract.request.wuyue.UpdateWYApplicationFormInfoReq;
import com.jd.mallcoo.custom.mp.contract.request.wuyue.UpdateWYCarOwnerInfoReq;
import com.jd.mallcoo.custom.mp.contract.request.wuyue.UpdateWYMallManagerInfoReq;
import com.jd.mallcoo.custom.mp.contract.response.wuyue.QryMonthlyRuleInfoRes;
import com.jd.mallcoo.custom.mp.contract.response.wuyue.QryWYApplicationFormInfoRes;
import com.jd.mallcoo.custom.mp.contract.response.wuyue.QryWYCarOwnerInfoRes;
import com.jd.mallcoo.custom.mp.contract.response.wuyue.QryWYMallManagerInfoRes;
import com.jd.mallcoo.custom.mp.contract.response.wuyue.QryWYPayOrderInfoRes;
import com.jd.mallcoo.custom.mpcore.client.custom.CustomClient;
import com.jd.mallcoo.custom.mpcore.service.custom.WuYueService;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.util.CollectionUtils;
import org.springframework.web.bind.annotation.*;

import java.util.ArrayList;
import java.util.List;

/**
 * @Autor： ygm
 * @date： 2022/1/10
 * @description：吾悦月租车相关后台接口
 */
@RestController
@RequestMapping("/WuYueMp")
@Api(tags = "吾悦月租车相关后台接口")
public class WuYueMpController extends BaseController {

    private static final Logger log = LoggerFactory.getLogger(WuYueMpController.class);

    @Autowired
    private WuYueService wuYueService;

    @RequestMapping(value = "/qryMallManagerInfoPage", method = RequestMethod.POST)
    @ApiOperation("吾悦月租车商场管理列表分页查询")
    public BizResult<PagerV2<QryWYMallManagerInfoRes>> qryMallManagerInfoPage(@RequestBody QryWYMallManagerInfoPageReq req) {
        checkPageInfo(req.getPageIndex(), req.getPageSize());
        if (req.getMallID() == null || req.getMallID() == 0) {
            req.setMallIds(this.getUserMallId());
        }
        return wuYueService.qryMallManagerInfoPage(req);
    }

    @PostMapping("saveMallParkNum")
    public BizResult<Boolean> saveMallParkNum(@RequestBody saveMallParkNumRequest req) {
        return getResult(x->wuYueService.saveMallParkNum(x),req);
    }

    @PostMapping("updateUserId")
    public BizResult<Boolean> updateUserId(@RequestBody UpdateUserIdRequest req) {
        return getResult(x->wuYueService.updateUserId(x),req);
    }


    @PostMapping("parkMallList")
    public  BizResult<List<ParkMallListResponse>> parkMallList(@RequestBody BaseMallIDRequest request){
        return  getResult(x->wuYueService.parkMallList(x),request);
    }

    @RequestMapping(value = "/saveMallManagerInfo", method = RequestMethod.POST)
    @ApiOperation("吾悦月租车商场管理新增商场")
    public BizResult<Boolean> saveMallManagerInfo(@RequestBody SaveWYMallManagerInfoReq req) {
        List<Long> userMallId = this.getUserMallId();
        return wuYueService.saveMallManagerInfo(req);
    }

    @RequestMapping(value = "/qryMallManagerInfoDetail", method = RequestMethod.POST)
    @ApiOperation("吾悦月租车商场管理详情")
    public BizResult<QryWYMallManagerInfoRes> qryMallManagerInfoDetail(@RequestBody QryWYMallManagerInfoPageReq req) {
        if (req.getId() == null) {
            throw new BizException(-1, "ID必传！");
        }
        return wuYueService.qryMallManagerInfoDetail(req);
    }

    @RequestMapping(value = "/updateMallManagerInfo", method = RequestMethod.POST)
    @ApiOperation("吾悦月租车商场管理更新修改")
    public BizResult<Boolean> updateMallManagerInfo(@RequestBody UpdateWYMallManagerInfoReq req) {
        return wuYueService.updateMallManagerInfo(req);
    }

    @RequestMapping(value = "/qryCarOwnerInfoPage", method = RequestMethod.POST)
    @ApiOperation("吾悦月租车车主车辆列表分页查询")
    public BizResult<Pager<QryWYCarOwnerInfoRes>> qryCarOwnerInfoPage(@RequestBody QryWYCarOwnerInfoPageReq req) {
        checkPageInfo(req.getPageIndex(), req.getPageSize());
        if (req.getMallID() == null || req.getMallID() == 0) {
            req.setMallIds(this.getUserMallId());
        }
        return wuYueService.qryCarOwnerInfoPage(req);
    }

    @RequestMapping(value = "/exportWYCarOwnerInfo", method = RequestMethod.GET)
    @ApiOperation("吾悦月租车车主车辆列表导出")
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> exportWYCarOwnerInfo(QryWYCarOwnerInfoPageReq req) throws Exception {
        if (req.getMallID() == null || req.getMallID() == 0) {
            req.setMallIds(this.getUserMallId());
        }
        req.setPageIndex(0);
        List<QryWYCarOwnerInfoRes> data = wuYueService.qryCarOwnerInfoPage(req).getData().getData();
        return exportV2(data, QryWYCarOwnerInfoRes.class, "车主车辆记录");
    }

    @RequestMapping(value = "/updateCarOwnerInfo", method = RequestMethod.POST)
    @ApiOperation("吾悦月租车车主车辆信息更新修改")
    public BizResult<Boolean> updateCarOwnerInfo(@RequestBody UpdateWYCarOwnerInfoReq req) {
        return wuYueService.updateCarOwnerInfo(req);
    }

    @RequestMapping(value = "/qryCarOwnerInfoDetail", method = RequestMethod.POST)
    @ApiOperation("吾悦月租车车主车辆详情查询")
    public BizResult<QryWYCarOwnerInfoRes> qryCarOwnerInfoDetail(@RequestBody QryWYCarOwnerInfoPageReq req) {
        if (req.getId() == null) {
            throw new BizException(-1, "ID必传！");
        }
        return wuYueService.qryCarOwnerInfoDetail(req);
    }

    @RequestMapping(value = "/qryApplicationFormInfoPage", method = RequestMethod.POST)
    @ApiOperation("吾悦月租车申请单列表分页查询")
    public BizResult<Pager<QryWYApplicationFormInfoRes>> qryApplicationFormInfoPage(@RequestBody QryWYApplicationFormInfoPageReq req) {
        checkPageInfo(req.getPageIndex(), req.getPageSize());
        if (req.getMallID() == null || req.getMallID() == 0) {
            req.setMallIds(this.getUserMallId());
        }
        return wuYueService.qryApplicationFormInfoPage(req);
    }

    @RequestMapping(value = "/exportWYApplicationFormInfo", method = RequestMethod.GET)
    @ApiOperation("吾悦月租车申请单列表导出")
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> exportWYApplicationFormInfo(QryWYApplicationFormInfoPageReq req) throws Exception {
        if (req.getMallID() == null || req.getMallID() == 0) {
            req.setMallIds(this.getUserMallId());
        }
        req.setPageIndex(0);
        List<QryWYApplicationFormInfoRes> data = wuYueService.qryApplicationFormInfoPage(req).getData().getData();
        return exportV2(data, QryWYApplicationFormInfoRes.class, "申请单记录");
    }

    @RequestMapping(value = "/qryApplicationFormDetail", method = RequestMethod.POST)
    @ApiOperation("吾悦月租车申请单详情")
    public BizResult<QryWYApplicationFormInfoRes> qryApplicationFormDetail(@RequestBody QryWYApplicationFormInfoPageReq req) {
        if (req.getId() == null) {
            throw new BizException(-1, "请传入ID信息");
        }
        return wuYueService.qryApplicationFormDetail(req);
    }

    @RequestMapping(value = "/qryMonthlyRuleInfo", method = RequestMethod.POST)
    @ApiOperation("吾悦月租车查询用户组、包月规则信息")
    public BizResult<QryMonthlyRuleInfoRes> qryMonthlyRuleInfo(@RequestBody QryWYApplicationFormInfoPageReq req) {
        try {
            if (req.getId() == null) {
                throw new BizException(-1, "请传入ID信息");
            }
            return wuYueService.qryMonthlyRuleInfo(req);
        } catch (RuntimeException e) {
            log.warn("查询用户组、包月规则信息异常:" + e.getMessage());
            throw new BizException(-1, "查询用户组、包月规则信息失败");
        }
    }

    @RequestMapping(value = "/qryMonthlyRuleInfoV2", method = RequestMethod.POST)
    @ApiOperation("吾悦月租车查询用户组、包月规则信息")
    public BizResult<QryMonthlyRuleInfoRes> qryMonthlyRuleInfoV2(@RequestBody BaseMallIDRequest req) {
        try {
            return wuYueService.qryMonthlyRuleInfoV2(req);
        } catch (RuntimeException e) {
            log.warn("查询用户组、包月规则信息异常:" + e.getMessage());
            throw new BizException(-1, "查询用户组、包月规则信息失败");
        }
    }


    @RequestMapping(value = "/updateApplicationFormInfo", method = RequestMethod.POST)
    @ApiOperation("吾悦月租车申请单更新")
    public BizResult<Boolean> updateApplicationFormInfo(@RequestBody UpdateWYApplicationFormInfoReq req) {
        return wuYueService.updateApplicationFormInfo(req);
    }

    @RequestMapping(value = "/pushApplicationFormInfo", method = RequestMethod.POST)
    @ApiOperation("吾悦月租车申请单重新推送")
    public BizResult<Boolean> pushApplicationFormInfo(@RequestBody UpdateWYApplicationFormInfoReq req) {
        try {
            if (req.getId() == null) {
                throw new BizException(-1, "请传入ID信息");
            }
            return wuYueService.pushApplicationFormInfo(req);
        } catch (RuntimeException e) {
            log.warn("重新推送失败：" + e.getMessage());
            throw new BizException(-1, "推送失败");
        }
    }

    @RequestMapping(value = "/qryWYPayOrderInfoPage", method = RequestMethod.POST)
    @ApiOperation("吾悦月租车支付订单列表分页查询")
    public BizResult<Pager<QryWYPayOrderInfoRes>> qryWYPayOrderInfoPage(@RequestBody QryWYPayOrderInfoPageReq req) {
        checkPageInfo(req.getPageIndex(), req.getPageSize());
        if (req.getMallID() == null || req.getMallID() == 0) {
            req.setMallIds(this.getUserMallId());
        }
        return wuYueService.qryWYPayOrderInfoPage(req);
    }

    @RequestMapping(value = "/exportWYPayOrderInfo", method = RequestMethod.GET)
    @ApiOperation("吾悦月租车支付订单列表导出")
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> exportWYPayOrderInfo(QryWYPayOrderInfoPageReq req) throws Exception {
        if (req.getMallID() == null || req.getMallID() == 0) {
            req.setMallIds(this.getUserMallId());
        }
        req.setPageIndex(0);
        List<QryWYPayOrderInfoRes> data = wuYueService.qryWYPayOrderInfoPage(req).getData().getData();
        return exportV2(data, QryWYPayOrderInfoRes.class, "支付订单记录");
    }

    /*private Long getUserMallId(){
        if (AuthContextUtil.getCurrentUser() == null) {
            throw new BizException(-1, "请重新登录！");
        }
        log.info("吾悦MP用户信息：" + AuthContextUtil.getCurrentUser());
        GetMallExtentionConfigRequest request = new GetMallExtentionConfigRequest();
        request.setMallID(10000L);
        request.setConfigKey("Custom_WuYueMonthCar_RoleIds");
        CustomBaseResponse<GetMallExtentionConfigDto> response = customClient.GetMallExtentionConfig(request);
        if (response.getCode() != 1 ) {
            throw new BizException(-1, "获取配置信息异常！");
        }
        if (response.getData() == null || response.getData().getConfigValue() == null) {
            return null;
        }
        List<String> list = Arrays.asList(response.getData().getConfigValue().split(","));
        if (!CollectionUtils.isEmpty(AuthContextUtil.getCurrentUser().getRoleIdList())) {
            for (Long roleId : AuthContextUtil.getCurrentUser().getRoleIdList()) {
                if (list.contains(roleId.toString())) {
                    return null;
                }
            }
        }else {
            throw new BizException(-1, "获取用户角色信息不存在！");
        }
        if (AuthContextUtil.getCurrentUser().getMallIdList().size() > 1) {
            throw new BizException(-1, "该角色存在多个商场信息，请配置！");
        }
        if (!CollectionUtils.isEmpty(AuthContextUtil.getCurrentUser().getMallIdList())) {
            return AuthContextUtil.getCurrentUser().getMallIdList().get(0);
        }
//        return null;
        throw new BizException(-1, "角色异常！");
    }*/

    private List<Long> getUserMallId() {
        List<Long> mallIds = new ArrayList<>();
        if (AuthContextUtil.getCurrentUser() == null) {
            throw new BizException(-1, "请重新登录！");
        }
        log.info("吾悦MP用户信息：" + AuthContextUtil.getCurrentUser());
        if (AuthContextUtil.getCurrentUser().getUserType() == 1) {//内部用户
            return mallIds;
        }
        mallIds = AuthContextUtil.getCurrentUser().getMallIdList();
        if (CollectionUtils.isEmpty(mallIds)) {
            throw new BizException(-1, "该用户无商场管理权限");
        }
        return mallIds;
    }

    public void checkPageInfo(Integer pageIndex, Integer pageSize) {
        if (pageIndex == null || pageSize == null) {
            throw new BizException(-1, "分页信息不能为空");
        }
        if (pageIndex == 0 || pageSize == 0) {
            throw new BizException(-1, "请传入正确的分页信息");
        }
    }


    @RequestMapping(value = "/applicationCopy", method = RequestMethod.POST)
    @ApiOperation("员工月租信息同步")
    public BizResult<Boolean> applicationCopy(@RequestBody ApplicationCopyRequest req) {
        return getResult(x -> wuYueService.applicationCopy(x), req);
    }

    @RequestMapping(value = "/applicationCopyList", method = RequestMethod.POST)
    @ApiOperation("员工月租信息同步列表")
    public BizResult<Pager<ApplicationCopyListResponse>> applicationCopyList(@RequestBody ApplicationCopyListRequest req) {
        return getResult(x -> wuYueService.applicationCopyList(x), req);
    }
}
