package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.request.zhonghuan.ReservationEnterNotifyRequest;
import com.jd.mallcoo.custom.core.service.custom.ZhongHuanService;
import com.jd.mallcoo.custom.core.service.custom.ZhuoYueService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2025/11/19
 */
@RestController
@RequestMapping("ZhongHuan")
public class ZhongHuanController extends  BaseContoller {
    @Autowired
    private ZhongHuanService zhongHuanService;


    /**
     * 预约车位推送
     * @return
     */
    @RequestMapping(value = "/ReservationEnterNotify", method = RequestMethod.POST)
    @ApiOperation("预约车位推送")
    public BizResult reservationEnterNotify(@RequestBody ReservationEnterNotifyRequest request){
        return  zhongHuanService.reservationEnterNotify(request);
    }
}
