package com.jd.mallcoo.sms.center.host.service.controller;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.sms.center.service.core.service.BalanceService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2024-02-23
 * 余额提醒
 */
@RestController
@Api(tags = "余额提醒")
@RequestMapping("SmsBalance")
public class BalanceController {
     @Autowired
     private BalanceService balanceNoticeService;

     /**
      * 发送通知
      * @return
      */
     @RequestMapping(value = "Notice", method = RequestMethod.POST)
     @ApiOperation("余额提醒")
     public BizResult notice() {
       return balanceNoticeService.notice();
     }

     /**
      * 销控余额提醒
      * @return
      */
     @RequestMapping(value = "OperateNotice", method = RequestMethod.POST)
     @ApiOperation("销控余额提醒")
     public BizResult operateNotice() {return balanceNoticeService.operateNotice();}
}
