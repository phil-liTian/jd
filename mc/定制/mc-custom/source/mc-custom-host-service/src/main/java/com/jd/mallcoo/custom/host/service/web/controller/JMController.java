package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.IdRequestExtendsRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.contract.dto.jm.SyncCategoryRequest;
import com.jd.mallcoo.custom.contract.dto.jm.SyncShopRequest;
import com.jd.mallcoo.custom.core.service.custom.JinMaoService;
import com.jd.mallcoo.mallservice.contract.service.dto.ShopSimDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.ApiOperation;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import javax.annotation.Resource;

@RestController
@RequestMapping("JM")
public class JMController extends BaseContoller {
    @Resource
    private JinMaoService jinMaoService;

    @ApiOperation("金茂会员开卡绑定事件")
    @PostMapping("CreateMemberNotify")
    public BizResult<Boolean> CreateMemberNotify(@RequestBody MQOpenOrBindingMallCardModel request) {
        return getResult(x -> jinMaoService.CreateMemberNotify(x), request);
    }

    @PostMapping("SyncCategory")
    public BizResult<Boolean> SyncCategory(@RequestBody SyncCategoryRequest request) {
        return getResult(x -> jinMaoService.SyncCategory(x), request);
    }
    @PostMapping("SyncCategoryMallcoo")
    public BizResult<Boolean> SyncCategoryMallcoo(@RequestBody IdRequestExtendsRequest request) {
        return getResult(() -> jinMaoService.SyncCategoryMallcooV2(request));
    }



    @PostMapping("SyncShop")
    public BizResult<ShopSimDTO> SyncShop(@RequestBody SyncShopRequest request) {
        return getResult(x -> jinMaoService.SyncShop(x), request);
    }
}
