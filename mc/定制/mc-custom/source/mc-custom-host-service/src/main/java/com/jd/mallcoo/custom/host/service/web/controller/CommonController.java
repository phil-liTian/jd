package com.jd.mallcoo.custom.host.service.web.controller;


import com.jd.mallcoo.custom.contract.base.SendMsgRequest;
import com.jd.mallcoo.custom.contract.base.SendMsgV2Request;
import com.jd.mallcoo.custom.contract.dto.comm.AdListModel;
import com.jd.mallcoo.custom.contract.dto.comm.AdListRequest;
import com.jd.mallcoo.custom.contract.dto.comm.MallCardUpGradeInfoRequest;
import com.jd.mallcoo.custom.contract.request.LoginOffRequest;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.custom.core.service.comm.CustomPageService;
import com.jd.mallcoo.custom.core.service.comm.MessageService;
import com.jd.mallcoo.custom.core.service.comm.SharedService;
import com.jd.mallcoo.custom.core.service.custom.UserService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;


@RestController
@RequestMapping("/Common")
@Api(tags = "公用服务")
public class CommonController extends BaseContoller {
    @Autowired
    private MessageService messageService;

    @Autowired
    private UserService userService;

    @Autowired
    private CustomPageService customPageService;

    @Autowired
    private SharedService sharedService;

    /**
     * 消息中心2.0发送消息
     *
     * @return
     */
    @PostMapping(value = "/sendMsg")
    @ApiOperation("消息中心2.0发送消息")
    public BizResult<Boolean> sendMsg(@RequestBody SendMsgRequest request) {
        return getResult(x -> messageService.sendMsg(x), request);
    }

    /**
     * 消息中心2.0发送消息
     *
     * @return
     */
    @PostMapping(value = "/SendMsgV2")
    @ApiOperation("恒隆 - 消息中心2.0发送消息")
    public BizResult<Boolean> sendMsgV2(@RequestBody SendMsgV2Request request) {
        return getResult(x -> messageService.sendMsgV2(x), request);
    }

    /**
     * 注销用户
     * @param request
     * @return
     */
    @RequestMapping(value = "/LoginOff", method = RequestMethod.POST)
    @ApiOperation("注销用户")
    public  BizResult loginOff(@RequestBody LoginOffRequest request){
        return  userService.loginOff(request);
    }

    /**
     * 分页查询用户消费流水
     *
     * @return
     */
    @PostMapping(value = "/GetConsumeBonusList")
    @ApiOperation("分页查询用户消费流水")
    public BizResult<ConsumeBonusListModel> getConsumeBonusList(@RequestBody GetConsumeBonusListRequest request) {
        return userService.getConsumeBonusList(request);
    }

    /**
     * 校验消费是否参与过满赠
     *
     * @return 消费信息
     */
    @PostMapping(value = "/CheckConsumeForIMS")
    @ApiOperation("校验消费是否参与过满赠")
    public BizResult<ConsumeBonusListModel.ConsBonusDetailModel> checkConsumeForIMS(@RequestBody GetConsumeBonusRequest request) {
        return userService.checkConsumeForIMS(request);
    }

    /**
     * 查询广告位
     * @param request
     * @return
     */
    @PostMapping("/AdList")
    @ApiOperation("查询手机号购买的权益")
    public BizResult<List<AdListModel>> adList(@RequestBody AdListRequest request)
    {
        return getResult((x)->customPageService.adList(x), request);
    }

    /**
     * 查询用户升降级信息
     * @param request
     * @return
     */
    @PostMapping("/MallCardUpGradeInfo")
    @ApiOperation("查询用户升降级信息")
    public BizResult<MallCardUpGradeInfoResponse> mallCardUpGradeInfo(@RequestBody MallCardUpGradeInfoRequest request)
    {
        return getResult((x)->sharedService.mallCardUpGradeInfo(x), request);
    }
}
