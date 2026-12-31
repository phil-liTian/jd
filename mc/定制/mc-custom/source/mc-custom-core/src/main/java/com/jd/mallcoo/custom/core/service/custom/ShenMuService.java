package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.utils.ExtendHelper;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardRequest;
import com.jd.mallcoo.custom.contract.dto.shenmu.ShenMuUserByUserTokenDto;
import com.jd.mallcoo.custom.contract.request.shenmu.ShenMuUserByUserTokenRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.TrdHttpClient;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyHttpRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.response.HttpReturn;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;

/**
 * @author liuxiaoqing45
 * @date 2023-08-10
 */
@Service
public class ShenMuService extends ServiceBase {

     @Autowired
     private TrdHttpClient trdHttpClient;

    /**
     * 根据token获取神木用户
     * @return
     */
     public BizResult<ShenMuUserByUserTokenDto>  getShenMuUserByUserToken(ShenMuUserByUserTokenRequest request) {
         AnyHttpRequest anyHttpRequest = new AnyHttpRequest() {{
             setMethod("GetShenMuUserByUserToken");
             setMallID(request.getMallID());
             setRequestObjs(new ArrayList<>() {{
                 add(request.getShenMuToken());
             }});
         }};
         var anyRes = trdHttpClient.Any(anyHttpRequest);
         if (anyRes.code != 1) {
             return new BizResult(0, anyRes.Message);
         }
         var httpReturn=JsonUtil.string2Obj(anyRes.getData(), HttpReturn.class);
         try {
             if(StringUtils.isEmpty(httpReturn.getResponse())){
                 return new BizResult<>(0, httpReturn.getException());
             }
             var status = ExtendHelper.getJsonXmlStringPath(httpReturn.getResponse(), "json|rethead.status");
             if(status.equals("S")){
                  var result= JsonUtil.string2Obj(ExtendHelper.getJsonXmlStringPath(httpReturn.getResponse(), "json|user"),ShenMuUserByUserTokenDto.class);
                 return  new BizResult<>(result);
             }else{
                 return new BizResult<>(0, "获取用户信息失败");
             }
         } catch (Exception exception) {
             return new BizResult<>(0, "解析参数失败");
         }
     }


    /**
     *开绑卡事件(推送给神木，失败无需处理)
     * @return
     */
     public BizResult MQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request){
         if(StringUtils.isEmpty(request.getMobile())){
             return  new BizResult(0,"手机号不存在");
         }
         var userRes=getCurrUser(new BaseUserIdRequest(request.getUserId(),request.getMallId()));
         AnyHttpRequest anyHttpRequest=new AnyHttpRequest() {{
             setMethod("ShenMuUserSync");
             setMallID(request.getMallId());
             setRequestObjs(new ArrayList<>() {{
                 add(request.getMobile());
                 add(userRes.getNickName());
                 add(userRes.getUserName());
             }});
         }};
         var anyRes=trdHttpClient.Any(anyHttpRequest);
         if(anyRes.code!=1){
             return new BizResult(0,anyRes.Message);
         }
         return  new BizResult();
     }
}
