package com.jd.mallcoo.open.api.web.controllers.message.v1;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.message.ChangeScoreParam;
import com.jd.mallcoo.open.api.web.model.message.ConsumeChangeScoreParam;
import com.jd.mallcoo.open.api.web.model.message.ExpireScoreParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.message.MessageService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.time.LocalDate;
import java.time.ZoneId;

/**
 * 用户消息推送控制器
 */
@Api(tags = "用户消息推送接口")
@RestController
@RequestMapping("Message/User/V1")
public class UserController extends BaseController {

    @Autowired
    private MessageService messageService;

    /**
     * 会员积分变更
     *
     * @param param 积分变更参数
     * @return 响应结果
     */
    @ApiOperation("会员积分变更")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/ChangeScore")
    public APIResponse<Void> changeScore(@RequestBody ChangeScoreParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        try {
            MessageService.ChangeScoreParam serviceParam = new MessageService.ChangeScoreParam();
            serviceParam.setMobile(param.getMobile());
            serviceParam.setMallCardNo(param.getMallCardNo());
            serviceParam.setCurScore(param.getCurScore());
            serviceParam.setChangeScore(param.getChangeScore());
            serviceParam.setChangeTime(param.getChangeTime());
            serviceParam.setScoreEvent(param.getScoreEvent());
            serviceParam.setChangeRemark(param.getChangeRemark());
            serviceParam.setSendTime(param.getSendTime());

            return messageService.changeScore(basicInfo.getMallID(), serviceParam);
        } catch (Exception ex) {
            logger.error("会员积分变更消息异常", ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
        }
    }

    /**
     * 消费积分变更
     *
     * @param param 消费积分变更参数
     * @return 响应结果
     */
    @ApiOperation("消费积分变更")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Consume/ChangeScore")
    public APIResponse<Void> consumeChangeScore(@RequestBody ConsumeChangeScoreParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        try {
            MessageService.ConsumeChangeScoreParam serviceParam = new MessageService.ConsumeChangeScoreParam();
            serviceParam.setMobile(param.getMobile());
            serviceParam.setMallCardNo(param.getMallCardNo());
            serviceParam.setAmount(param.getAmount());
            serviceParam.setTradeTime(param.getTradeTime());
            serviceParam.setCurScore(param.getCurScore());
            serviceParam.setChangeScore(param.getChangeScore());
            serviceParam.setChangeRemark(param.getChangeRemark());
            serviceParam.setShopName(param.getShopName());
            serviceParam.setMcShopID(param.getMcShopID());
            serviceParam.setCrmShopID(param.getCrmShopID());
            serviceParam.setDevShopID(param.getDevShopID());

            return messageService.consumeChangeScore(basicInfo, serviceParam);
        } catch (Exception ex) {
            logger.error("消费积分变更消息异常", ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
        }
    }

    /**
     * 积分过期提醒
     *
     * @param param 积分过期参数
     * @return 响应结果
     */
    @ApiOperation("积分过期提醒")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/ExpireScore")
    public APIResponse<Void> expireScore(@RequestBody ExpireScoreParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (param.getCurExpireScore() == null || param.getCurExpireScore() <= 0
            || param.getTotalExpireScore() == null || param.getTotalExpireScore() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "请传入大于0的积分");
        }

        if (param.getExpireTime() != null) {
            LocalDate today = LocalDate.now();
            LocalDate expireDate = param.getExpireTime().toInstant()
                .atZone(ZoneId.systemDefault())
                .toLocalDate();
            if (expireDate.isBefore(today)) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "请传入大于当天时间的过期时间");
            }
        }

        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        try {
            MessageService.ExpireScoreParam serviceParam = new MessageService.ExpireScoreParam();
            serviceParam.setMobile(param.getMobile());
            serviceParam.setMallCardNo(param.getMallCardNo());
            serviceParam.setCurExpireScore(param.getCurExpireScore());
            serviceParam.setTotalExpireScore(param.getTotalExpireScore());
            serviceParam.setExpireTime(param.getExpireTime());
            serviceParam.setSendTime(param.getSendTime());

            return messageService.expireScore(basicInfo.getMallID(), serviceParam);
        } catch (Exception ex) {
            logger.error("积分过期提醒消息异常", ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
        }
    }
}
