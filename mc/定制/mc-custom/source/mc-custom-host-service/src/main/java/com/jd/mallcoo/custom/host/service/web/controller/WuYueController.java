package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQUserLogin;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.core.service.custom.WYService;
import com.jd.mallcoo.custom.core.service.custom.WuYueMonthParkService;
import com.jd.mallcoo.custom.core.service.custom.YuBeiService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

@RestController
@RequestMapping("/WuYue")
@Api(tags = "吾悦服务")
public class WuYueController extends BaseContoller {
    @Autowired
    private WuYueMonthParkService wuYueMonthParkService;

    @Autowired
    private YuBeiService yuBeiService;

    @Autowired
    private WYService wyService;


    /**
     * 通知管理员审核月租车申请
     * @return
     */
    @RequestMapping(value = "/noticeReviewer", method = RequestMethod.POST)
    @ApiOperation("通知管理员审核月租车申请")
    public Boolean noticeReviewer()
    {
        return  wuYueMonthParkService.noticeReviewer();
    }


    /**
     * 抽签商品开奖服务
     * @return
     */
    @RequestMapping(value = "/RunTheLottery", method = RequestMethod.POST)
    @ApiOperation("抽签商品开奖服务")
    public Boolean runTheLottery()
    {
        return  yuBeiService.runTheLottery();
    }









    //region  渝北吾悦-到店打卡

    /**
     *实时计算状态
     * @return
     */
    @RequestMapping(value = "/ChangeStatusJob", method = RequestMethod.POST)
    @ApiOperation("实时计算状态")
    public BizResult changeStatusJob()
    {
        return  yuBeiService.changeStatusJob();
    }
    /**
     * 自动审核
     * @return
     */
    @RequestMapping(value = "/AutoAuditJob", method = RequestMethod.POST)
    @ApiOperation("自动审核")
    public BizResult  autoAuditJob()
    {
        return  yuBeiService.autoAuditJob();
    }

    /**
     * 券库存预警
     * @return
     */
    @RequestMapping(value = "/ReminderStockJob", method = RequestMethod.POST)
    @ApiOperation("券库存预警")
    public BizResult ReminderStockJob()
    {
        return  yuBeiService.ReminderStockJob();
    }
    //endregion

    //region  吾悦员工卡
    @RequestMapping(value = "/employeeSet", method = RequestMethod.POST)
    @ApiOperation("吾悦内部员工卡设置")
    public BizResult employeeSet(@RequestBody MQOpenOrBindingMallCardModel request) {
        return wyService.employeeSet(request);
    }
    //endregion

    //region  用户登录事件
    @PostMapping("userLogin")
    public BizResult userLogin(@RequestBody MQUserLogin request){
        return wyService.userLoginAsync(request);
    }

    /**
     * 用户登录失败用户重试
     * @return
     */
    @PostMapping("userLoginRetry")
    public BizResult userLoginRetry(){
        return wyService.userLoginRetry();
    }
    //endregion

}
