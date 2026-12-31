package com.jd.mallcoo.custom.core.service.custom;

import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.JSONObject;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.dto.wth.UserExpiredBounsModel;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.model.AnyInvokeBaseModel;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyHttpRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.UserExpiredBounsRequest;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.web.bind.annotation.RequestBody;

import java.time.LocalDateTime;
import java.util.Arrays;

/**
 * @author liuxiaoqing45
 * @date 2025/11/20
 */
@Service
public class WTHService extends ServiceBase {

    @Autowired
    private ThirdApi thirdApi;

    @Autowired
    private ClientUser clientUser;
    /**
     * 获取保级金额
     * @return
     */
    public BizResult<JSONObject> getRelegationDiffAmount(BaseMallIDRequest request){
        var card=getCurrUserCard(new BaseUserIdRequest(LoginUtil.getUserId(),request.getMallID()));
        var result = thirdApi.AnyMallCard(new AnyRequest("RelegationDiffAmount",Arrays.asList(card.getMobile()),request.getMallID()));
        if (result.getCode() == 1) {
            JSONObject jsonObject = JSON.parseObject(result.getData());
            return new BizResult<>(jsonObject);
        } else {
            return new BizResult<>(0, result.getMessage());
        }
    }

    /**
     * 获取升级进度
     * @return
     */
    public BizResult<JSONObject> getUpgradeProgress(BaseMallIDRequest request){
        var card=getCurrUserCard(new BaseUserIdRequest(LoginUtil.getUserId(),request.getMallID()));
        var result = thirdApi.AnyMallCard(new AnyRequest("UpgradeProgress",Arrays.asList(card.getMobile()),request.getMallID()));
        if (result.getCode() == 1) {
            JSONObject jsonObject = JSON.parseObject(result.getData());
            return new BizResult<>(jsonObject);
        } else {
            return new BizResult<>(0, result.getMessage());
        }
    }

    /**
     * 获取清零积分
     * @param request
     * @return
     */
    public BizResult<UserExpiredBounsModel> getUserExpiredBouns(BaseMallIDRequest request){
        UserExpiredBounsRequest userExpiredBounsRequest=new UserExpiredBounsRequest();
        userExpiredBounsRequest.setUserId(LoginUtil.getUserId());
        userExpiredBounsRequest.setMallId(request.getMallID());
        var res=clientUser.GetUserExpiredBouns(userExpiredBounsRequest);
        if(res.getCode()!=1){
            return  new BizResult<>(res.getCode(),res.getMessage());
        }
        UserExpiredBounsModel result=new UserExpiredBounsModel();
        result.setClearTime(res.getData().getClearTime());
        result.setRealClearTime(res.getData().getRealClearTime());
        result.setBonus(res.getData().getBonus());
        return  new BizResult<>(result);
    }
}
