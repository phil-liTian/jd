package com.jd.mallcoo.service.core.service.othersys;


import com.jd.mallcoo.common.apidto.user.request.GetUserBatchModel;
import com.jd.mallcoo.common.apidto.user.request.GetUserBatchRequest;
import com.jd.mallcoo.common.apidto.user.response.UserBatchCModel;
import com.jd.mallcoo.common.business.MobileBusiness;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.core.client.UserClient;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.UUID;

/**
 * 用户service
 */
@Service
public class UserService {

    @Autowired
    private UserClient userClient;

    /**
     * 获取用户UID
     *
     * @param mallID                  商场ID
     * @param mobile                  用户手机号
     * @param internationalMobileCode 国际电话区号
     * @param cardNo                  用户会员卡号
     * @return APIResponse<UserBatchCModel>
     */
    public APIResponse<UserBatchCModel> getUser(long mallID, String mobile, String internationalMobileCode, String cardNo) {
        APIResponse<UserBatchCModel> response = new APIResponse<>();

        String refID = UUID.randomUUID().toString();
        mobile = MobileBusiness.getInternationalMobile(internationalMobileCode, mobile);
        GetUserBatchRequest getUserRequest = getUserRequest(mallID, mobile, cardNo, refID);

        var getUserResponse = userClient.getUserBatch(getUserRequest);
        if (!APIClientCode.Success.equals(getUserResponse.getCode())) {
            response.setCode(getUserResponse.getCode());
            response.setMessage(getUserResponse.getMessage());
            return response;
        }

        response.setData(getUserResponse.getData().getUserBatchDic().get(refID));
        if (response.getData() == null || response.getData().getUserID() <= 0) {
            response.setCode(APIClientCode.DataError.getCode());
            response.setMessage("未获取到用户信息");
        }

        return response;
    }

    /**
     * 获取用户查询的接口入参对象
     *
     * @param mallID 商场ID
     * @param mobile 用户手机号
     * @param cardNo 用户会员卡号
     * @param refID  唯一标识
     * @return GetUserBatchRequest
     */
    private GetUserBatchRequest getUserRequest(long mallID, String mobile, String cardNo, String refID) {
        GetUserBatchRequest getUserRequest = new GetUserBatchRequest();
        getUserRequest.setGetList(new ArrayList<>(1));
        GetUserBatchModel model = new GetUserBatchModel();
        model.setMallID(mallID);
        model.setRefID(refID);
        if (mobile != null && !mobile.trim().isEmpty()) {
            model.setParaType(2);
            model.setParaValue(mobile);
        } else if (cardNo != null && !cardNo.trim().isEmpty()) {
            model.setParaType(3);
            model.setParaValue(cardNo);
        }
        getUserRequest.getGetList().add(model);

        return getUserRequest;
    }
}
