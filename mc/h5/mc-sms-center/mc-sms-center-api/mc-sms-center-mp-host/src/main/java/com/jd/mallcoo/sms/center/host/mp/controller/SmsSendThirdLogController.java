package com.jd.mallcoo.sms.center.host.mp.controller;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.sms.center.common.Pager;
import com.jd.mallcoo.sms.center.mp.contract.request.SmsSendThirdLogRequest;
import com.jd.mallcoo.sms.center.mp.contract.response.SmsSendThirdLogDto;
import com.jd.mallcoo.sms.center.mp.core.service.SmsSendThirdLogService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author lxq
 * @date 2023-05-29
 */
@RestController
@Api(tags = "第三方日志")
@RequestMapping("SmsSendThirdLog")
public class SmsSendThirdLogController {
    @Autowired
    private SmsSendThirdLogService smsSendThirdLogService;

    /**
     * 分页获取短信第三方调用日志
     * @param request
     * @return
     */
    @RequestMapping(value = "/GetSmsSendThirdLogPage", method = RequestMethod.POST)
    @ApiOperation("分页获取短信第三方调用日志")
    @CheckPermission(value = "ManageSmsSetting")
    public BizResult<Pager<SmsSendThirdLogDto>> getSmsSendThirdLogPage(@RequestBody SmsSendThirdLogRequest request){
         return smsSendThirdLogService.getSmsSendThirdLogPage(request);
    }
}
