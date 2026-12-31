package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.contract.base.mq.*;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Service;

import java.util.*;

/**
 * 航天科技-瑞安大辉会员MQ消息服务
 *
 * @author liuxiaoqing45
 * @date 2026-09-22
 */
@Service
public class XTDMQService extends ServiceBase {

    /** 新天地会员信息推送瑞安大会员 - ExtConfig 配置键 */
    private static final String XTD_RUI_AN_DA_HUI_YUAN_PUSH = "XTD_RuiAnDaHuiYuanPush";

    /**
     * 会员新注册（开绑卡事件）
     *
     * @param request
     * @return
     */
    public BizResult MQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request) {
        if (!getExtConfig(request.getMallId(), XTD_RUI_AN_DA_HUI_YUAN_PUSH, x -> x != null && x.equals("1"))) {
            return new BizResult(0, "未开通此功能");
        }
        Map<String, String> pushData = new HashMap<String, String>() {{
            put("businessMemberId", request.getCardNo());
            put("cardNo", request.getCardNo());
            put("mobile", request.getMobile());
            try {
                var mallCard = getMallcard(new BaseUserIdRequest(request.getUserId(), request.getMallId()), false);
                if (mallCard != null && StringUtils.isNotBlank(mallCard.getUserName())) {
                    put("memberName", mallCard.getUserName());
                }
            } catch (Exception ignored) {
            }
        }};
        var thirdRes = thirdApi.AnyMallCard(new AnyRequest("RuiAnDaHuiYuanMemberOperation",
                Arrays.asList("REGISTER", JsonUtil.obj2String(pushData)),
                request.getMallId()));
        return new BizResult(thirdRes.getCode(), thirdRes.getMessage());
    }

    /**
     * 会员注销
     *
     * @param request
     * @return
     */
    public BizResult MQMallCardLogOff(MQMallCardLogOffRequest request) {
        if (!getExtConfig(request.getMallId(), XTD_RUI_AN_DA_HUI_YUAN_PUSH, x -> x != null && x.equals("1"))) {
            return new BizResult(0, "未开通此功能");
        }
        Map<String, String> pushData = new HashMap<String, String>() {{
            put("businessMemberId", request.getCardNo());
        }};
        var thirdRes = thirdApi.AnyMallCard(new AnyRequest("RuiAnDaHuiYuanMemberOperation",
                Arrays.asList("CANCEL", JsonUtil.obj2String(pushData)),
                request.getMallId()));
        return new BizResult(thirdRes.getCode(), thirdRes.getMessage());
    }

    /**
     * 状态变更（冻结/解冻）
     *
     * @param request
     * @return
     */
    public BizResult MQMallCardChangeStatus(MQMallCardChangeStatusRequest request) {
        if (!getExtConfig(request.getMallId(), XTD_RUI_AN_DA_HUI_YUAN_PUSH, x -> x != null && x.equals("1"))) {
            return new BizResult(0, "未开通此功能");
        }
        if (request.getUpdateStatus() == null) {
            return new BizResult(0, "状态不存在");
        }
        // updateStatus: 1=解冻, 其他=冻结
        String operationType = request.getUpdateStatus().equals(1) ? "UNFREEZE" : "FREEZE";
        Map<String, String> pushData = new HashMap<String, String>() {{
            put("businessMemberId", request.getCardNo());
        }};
        var thirdRes = thirdApi.AnyMallCard(new AnyRequest("RuiAnDaHuiYuanMemberOperation",
                Arrays.asList(operationType, JsonUtil.obj2String(pushData)),
                request.getMallId()));
        return new BizResult(thirdRes.getCode(), thirdRes.getMessage());
    }

    /**
     * 修改手机号
     *
     * @param request
     * @return
     */
    public BizResult UserMobileChange(UserMobileChangeRequest request) {
        if (!getExtConfig(request.getMallID(), XTD_RUI_AN_DA_HUI_YUAN_PUSH, x -> x != null && x.equals("1"))) {
            return new BizResult(0, "未开通此功能");
        }
        var mallCard = getMallcard(new BaseUserIdRequest(request.getUserID(), request.getMallID()), false);
        if (mallCard == null || StringUtils.isBlank(mallCard.getCardNo())) {
            return new BizResult(0, "获取会员卡信息失败");
        }
        Map<String, String> pushData = new HashMap<String, String>() {{
            put("businessMemberId", mallCard.getCardNo());
            put("mobile", request.getNewMobile());
        }};
        var thirdRes = thirdApi.AnyMallCard(new AnyRequest("RuiAnDaHuiYuanMemberOperation",
                Arrays.asList("CHANGE_MOBILE", JsonUtil.obj2String(pushData)),
                request.getMallID()));
        return new BizResult(thirdRes.getCode(), thirdRes.getMessage());
    }
}