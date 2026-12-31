package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.request.hj.HJParkingSpaceRequest;
import com.jd.mallcoo.custom.contract.request.hjCensent.ConsentRequest;
import com.jd.mallcoo.custom.contract.response.hjConsent.ConsentRes;
import com.jd.mallcoo.custom.contract.response.hjLease.CheckCabinetCreateOrderRes;
import com.jd.mallcoo.custom.contract.response.hjpark.GetParkPromotionConfigResponse;
import com.jd.mallcoo.custom.core.client.msg2.MessageCenterClient;
import com.jd.mallcoo.custom.core.client.msg2.dto.SendMessageRequest;
import com.jd.mallcoo.custom.core.client.msg2.dto.UserAuth;
import com.jd.mallcoo.custom.core.client.park.ClientPark;
import com.jd.mallcoo.custom.core.client.park.dto.GetParkFeeV2Request;
import com.jd.mallcoo.custom.core.client.parkapi.ParkAPIClient;
import com.jd.mallcoo.custom.core.client.parkapi.dto.GetUserInfoByPlateNoRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.repository.mongo.hj.HJParkPromotionConfigRepository;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Component;
import org.springframework.stereotype.Service;

import java.time.Duration;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.Map;
import java.util.concurrent.CompletableFuture;

@Service
@Component
public class HJConsentService extends ServiceBase {

    @Autowired
    private ThirdApi trdApiClient;

    //region 荟聚隐私接口
    public BizResult<Boolean> consent(ConsentRequest request)
    {
        try
        {
            request.setUserId(LoginUtil.getUserId());
            if((request.getUserId() == null || request.getUserId() == 0) && (StringUtils.isEmpty(request.getUuid()) || request.getUuid().equals("undefined"))){
                throw new BizException(-2, "参数异常");
            }
            String identityId = "";
            String identityType = "";
            if(request.getUserId() != null && request.getUserId() > 0){
                identityId = request.getUserId().toString();
                identityType = "LIVAT_USER_ID";
            }
            if(StringUtils.isEmpty(identityId)){
                identityId = request.getUuid();
                identityType = "WECHAT_UNION_ID";
            }

            //region 记录隐私
            String finalIdentityId = identityId;
            String finalIdentityType = identityType;
            var checkRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallID());
                setMethod("Consent");
                setArgs(new ArrayList<>() {{
                    add(finalIdentityId);
                    add(finalIdentityType);
                    add(String.valueOf(request.isAgreed()));
                }});
            }});
            if (checkRes.getCode() != 1 || checkRes.getData() == null){
//                return BizResultUtil.fail(0, checkRes.getMessage());
            }
            return BizResultUtil.success(true);
            //endregion
        }
        catch (Exception ex)
        {
//            return  new BizResult<>(0,ex.getMessage());
        }
        return BizResultUtil.success(true);

    }

    public BizResult<Boolean> getConsent(ConsentRequest request)
    {
        try
        {
            request.setUserId(LoginUtil.getUserId());
            if((request.getUserId() == null || request.getUserId() == 0) && (StringUtils.isEmpty(request.getUuid()) || request.getUuid().equals("undefined"))){
                throw new BizException(-2, "参数异常");
            }
            String identityId = "";
            String identityMethod = "";
            if(request.getUserId() != null && request.getUserId() > 0){
                identityId = request.getUserId().toString();
                identityMethod = "UserIdConsent";
            }
            if(StringUtils.isEmpty(identityId)){
                identityId = request.getUuid();
                identityMethod = "UnionIdConsent";
            }

            //region 记录隐私
            String finalIdentityId = identityId;
            String finalIdentityMethod = identityMethod;
            var checkRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallID());
                setMethod(finalIdentityMethod);
                setArgs(new ArrayList<>() {{
                    add(finalIdentityId);
                }});
            }});
            if (checkRes.getCode() != 1 || checkRes.getData() == null){
//                return BizResultUtil.fail(0, checkRes.getMessage());
                return BizResultUtil.success(true);

            }
            var resData = checkRes.getFormatData(ConsentRes.class);
            if(resData == null){
//                return BizResultUtil.fail(0, "获取隐私状态失败");
                return BizResultUtil.success(true);
            }
            return BizResultUtil.success(resData.getAgreed());
            //endregion
        }
        catch (Exception ex)
        {
//            return new BizResult<>(0, ex.getMessage());
            return BizResultUtil.success(true);
        }
    }
    //endregion

}

