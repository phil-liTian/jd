package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.contract.request.BonusRule.*;
import com.jd.mallcoo.crm.mp.contract.request.MemberServiceDesk.GetMSDConfigRequest;
import com.jd.mallcoo.crm.mp.contract.request.MemberServiceDesk.GetSearchResultRequest;
import com.jd.mallcoo.crm.mp.contract.request.MemberServiceDesk.UpdateMSDConfigRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.*;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberServiceDesk.GetMSDConfigResponse;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberServiceDesk.LogOffSearchResponse;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberServiceDesk.MemberSearchResponse;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.service.*;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RestController;

import javax.annotation.Resource;
import java.util.List;

/**
 * 会员客服台Controller
 *
 * @author wangchongfei
 * @date 2024/4/25 17:48
 */
@RestController
@Api(tags = "会员客服台")
@CheckMaint("XTCRM3.0")
public class MemberServiceDeskController {

    //region Init
    @Resource
    private MemberServiceDeskService memberServiceDeskService;

    //endregion

    //region 会员客服台配置

    /**
     * 查询会员客服台配置
     *
     * @param request 接口入参
     * @return
     */
    @PostMapping("/msd/getConfig")
    @ApiOperation("查询会员客服台配置")
    @CheckPermission(PermissionList.MSD_CONFIG)
    public BizResult<GetMSDConfigResponse> getMSDConfig(@RequestBody @Validated GetMSDConfigRequest request) {
        return memberServiceDeskService.getMSDConfig(request);
    }

    /**
     * 编辑会员客服台配置
     *
     * @param request 接口入参
     * @return
     */
    @PostMapping("/msd/uploadConfig")
    @ApiOperation("编辑会员客服台配置")
    @CheckPermission(PermissionList.MSD_CONFIG)
    public BizResult updateMSDConfig(@RequestBody @Validated UpdateMSDConfigRequest request) {
        return memberServiceDeskService.updateMSDConfig(request);
    }
    //endregion

    //region 会员客服台查询

    /**
     * 用户会员查询
     * @param request 接口入参
     * @return
     */
    @PostMapping("/msd/memberSearch")
    @ApiOperation("用户会员查询")
    @CheckPermission(PermissionList.MSD_SHOW)
    public BizResult<MemberSearchResponse> memberSearchResultView(@RequestBody @Validated GetSearchResultRequest request) {
        return memberServiceDeskService.memberSearchResultView(request);
    }

    /**
     * 注销日志查询
     * @param request
     * @return
     */
    @PostMapping("/msd/logOffSearch")
    @ApiOperation("注销日志查询")
    @CheckPermission(PermissionList.MSD_SHOW)
    public BizResult<LogOffSearchResponse> logOffSearchResultView(@RequestBody @Validated GetSearchResultRequest request) {
        return memberServiceDeskService.logOffSearchResultView(request);
    }
    //endregion


}
