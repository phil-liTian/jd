package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQMallCardChangeStatusRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQMallCardLogOffRequest;
import com.jd.mallcoo.custom.contract.base.mq.UserMobileChangeRequest;
import com.jd.mallcoo.custom.contract.request.xhj.UnbindMemberNoticeRequest;
import com.jd.mallcoo.custom.contract.request.xhj.UpdateMemberStatusNoticeRequest;
import com.jd.mallcoo.custom.core.service.custom.XHJService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * @author liuxiaoqing45
 * @date 2025-06-26
 */
@RestController
@RequestMapping("/XHJ")
@Api(tags = "新鸿基")
public class XHJController extends  BaseContoller {

    //region The Point第三方推送

    @Autowired
    private XHJService xhjService;
    /**
     * 解绑
     * @param request
     * @return
     */
    @RequestMapping(value = "/UnbindMemberNotice", method = RequestMethod.POST)
    @ApiOperation("The Point解绑通知")
    public BizResult unbindMemberNotice(@RequestBody UnbindMemberNoticeRequest request){
        return xhjService.unbindMemberNotice(request);
    }

    /**
     * 更新会员信息
     * @param request
     * @return
     */
    @RequestMapping(value = "/UpdateMemberStatusNotice", method = RequestMethod.POST)
    @ApiOperation("The Point更新会员信息状态通知")
    public BizResult updateMemberStatusNotice(@RequestBody UpdateMemberStatusNoticeRequest request){
        return xhjService.updateMemberStatusNotice(request);
    }

    /**
     *状态变更
     * @param request
     * @return
     */
    @RequestMapping(value = "/MQMallCardChangeStatus", method = RequestMethod.POST)
    @ApiOperation("状态变更")
    public BizResult MQMallCardChangeStatus(@RequestBody MQMallCardChangeStatusRequest request){
        return xhjService.MQMallCardChangeStatus(request);
    }

    /**
     * 会员注销
     * @param request
     * @return
     */
    @RequestMapping(value = "/MQMallCardLogOff", method = RequestMethod.POST)
    @ApiOperation("会员注销")
    public BizResult MQMallCardLogOff(@RequestBody MQMallCardLogOffRequest request){
        return xhjService.MQMallCardLogOff(request);
    }

    /**
     * 手机号变更
     * @param request
     * @return
     */
    @PostMapping("/MQMobileChange")
    @ApiOperation("手机号变更")
    public BizResult<Boolean> MQMobileChange(@RequestBody UserMobileChangeRequest request){
        return xhjService.MQMobileChange(request);
    }
    //endregion
}
