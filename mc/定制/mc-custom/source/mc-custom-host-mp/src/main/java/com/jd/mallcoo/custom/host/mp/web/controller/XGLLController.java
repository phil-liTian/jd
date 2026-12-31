package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.RelegationDetailedDto;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.UpdateCardLevelRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.greenintegral.*;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.styleinvitenew.*;
import com.jd.mallcoo.custom.mp.contract.request.xgll.ExchangeRecordRequest;
import com.jd.mallcoo.custom.mp.contract.request.xgll.SLCBindCardListRequest;
import com.jd.mallcoo.custom.mp.contract.request.xgll.UpdateExchangeRuleRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.*;
import com.jd.mallcoo.custom.mp.contract.request.xtd.greenintegral.*;
import com.jd.mallcoo.custom.mp.contract.request.xtd.styleinvitenew.*;
import com.jd.mallcoo.custom.mpcore.client.user.dto.MemberCardConfigModel;
import com.jd.mallcoo.custom.mpcore.client.user.dto.MemberTagCModel;
import com.jd.mallcoo.custom.mpcore.service.custom.XGLLService;
import com.jd.mallcoo.custom.mpcore.service.custom.XTDService;
import com.jd.mallcoo.custom.pojo.mongo.custom.xgll.ExchangePointsRule;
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

import java.util.List;

/**
 * @author penghaiqin3
 * @date 2023-06-12
 */
@RestController
@RequestMapping("/XGLL")
@Api(tags = "香格里拉相关定制接口")
public class XGLLController extends BaseController
{
    @Autowired
    private XGLLService xgllService;

    /**
     * 获取兑换规则
     * @param request
     * @return
     */
    @ApiOperation("获取兑换规则")
    @PostMapping("/exchangeRuleDetail")
    public BizResult<ExchangePointsRule> exchangeRuleDetail(@RequestBody BaseMallIDRequest request) {
        return xgllService.exchangeRuleDetail(request);
    }
    /**
     * 更新兑换规则
     * @param request
     * @return
     */
    @ApiOperation("更新兑换规则")
    @PostMapping("/updateExchangeRule")
    public BizResult updateExchangeRule(@RequestBody UpdateExchangeRuleRequest request){
        return xgllService.updateExchangeRule(request);
    }

    /**
     * 兑换记录
     * @param request
     * @return
     */
    @ApiOperation("兑换记录")
    @PostMapping("/exchangeRecordList")
    public BizResult exchangeRecordList(@RequestBody ExchangeRecordRequest request){
        return xgllService.exchangeRecordList(request);
    }

    /**
     * slc会员绑定记录
     * @param request
     * @return
     */
    @ApiOperation("slc会员绑定记录")
    @PostMapping("/slcBindCardList")
    public BizResult slcBindCardList(@RequestBody SLCBindCardListRequest request){
        return xgllService.slcBindCardList(request);
    }

    /**
     * slc会员绑定记录导出
     * @param request
     * @return
     */
    @ApiOperation("slc会员绑定记录导出")
    @PostMapping("/downloadSlcBindCard")
    public BizResult slcBindCardListExport(@RequestBody SLCBindCardListRequest request){
        return xgllService.slcBindCardListExport(request);
    }

    /**
     * 兑换记录导出
     * @param request
     * @return
     */
    @ApiOperation("兑换记录导出")
    @PostMapping("/exchangeRecordExport")
    public BizResult exchangeRecordExport(@RequestBody ExchangeRecordRequest request){
        return xgllService.exchangeRecordExport(request);
    }
}
