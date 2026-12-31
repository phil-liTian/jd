package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.UpdateMemberNotifyRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQUserLogin;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.MQConsumeBonus;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.contract.base.mq.MQBonusChangeModel;
import com.jd.mallcoo.custom.core.service.custom.XiAnDaYueChengService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

@RestController
@RequestMapping(value = "XADYC")
public class XiAnDaYueChengController extends BaseContoller {
    @Autowired
    private XiAnDaYueChengService xiAnDaYueChengService;

    @PostMapping("CreateMemberNotify")
    public BizResult<Boolean> CreateMemberNotify(@RequestBody MQOpenOrBindingMallCardModel request) {
        return xiAnDaYueChengService.openAndBindMallCard(request);
    }

    @PostMapping("UpdateMemberNotify")
    public BizResult<Boolean> UpdateMemberNotify(@RequestBody UpdateMemberNotifyRequest request) {
        return xiAnDaYueChengService.UpdateMemberNotify(request);
    }

    @PostMapping("ConsumeBonusNotify")
    public BizResult<Boolean> ConsumeBonusNotify(@RequestBody MQConsumeBonus request) {
        return xiAnDaYueChengService.ConsumeBonus(request);
    }

    @PostMapping("MQBonusChangeNotify")
    public BizResult<Boolean> MQBonusChangeNotify(@RequestBody MQBonusChangeModel request) {
        return xiAnDaYueChengService.MQBonusChange(request);
    }

    @PostMapping("bindMiniOpenId")
    public BizResult<Boolean> bindMiniOpenId(@RequestBody MQOpenOrBindingMallCardModel request) {
        return getResultV2(x -> xiAnDaYueChengService.bindMiniOpenId(x), new BaseUserIdRequest(request.getUID(), request.getMallID()));
    }
    @PostMapping("UpdateVipOpenId")
    public BizResult<Boolean> UpdateVipOpenId(@RequestBody MQUserLogin request){
        return getResult(x->xiAnDaYueChengService.bindMiniOpenId(x),new BaseUserIdRequest(request.UserID, request.MallID));
    }
}
