package com.jd.paas.custom.api.core.service;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.api.contract.base.BaseIdRequest;
import com.jd.paas.custom.api.contract.base.BaseMallIdRequest;
import com.jd.paas.custom.api.contract.request.longPicture.GetLongPictureRequest;
import com.jd.paas.custom.api.contract.response.UserExpiredBonusResponse;
import com.jd.paas.custom.api.contract.response.longpicture.LongPictureDto;
import com.jd.paas.custom.api.core.client.usercenter.ClientUser;
import com.jd.paas.custom.api.core.client.usercenter.dto.UserExpiredBonusModel;
import com.jd.paas.custom.api.core.client.usercenter.dto.UserExpiredBonusRequest;
import com.jd.paas.custom.api.core.repository.mongo.LongPictureRepository;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.common.utils.ModelConverterUtil;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-03-27
 */
@Service
public class CommonService {

    @Autowired
    private ClientUser clientUser;

    /**
     * 获取清零积分
     * @param request
     * @return
     */
    public BizResult<UserExpiredBonusResponse> getUserExpiredBonus(BaseMallIdRequest request){

        UserExpiredBonusRequest userExpiredBounsRequest=new UserExpiredBonusRequest();
        userExpiredBounsRequest.setUserId(LoginUtil.getUserId());
        userExpiredBounsRequest.setMallId(request.getMallId());
        var res = clientUser.getUserExpiredBouns(userExpiredBounsRequest);
        if(res.getCode()!=1){
            return new BizResult<>(res.getCode(),res.getMessage());
        }
        UserExpiredBonusResponse response = new UserExpiredBonusResponse();
        response.setBonus(res.getData().getBonus());
        response.setClearTime(res.getData().getClearTime());
        response.setRealClearTime(res.getData().getRealClearTime());
        if(!CollectionUtils.isEmpty(res.getData().getExpiredBounsDetails())){
            response.setExpiredBonusDetails(ModelConverterUtil.toVos(res.getData().getExpiredBounsDetails(), UserExpiredBonusResponse.ExpiredBonusDetailModel.class));
        }

        return new BizResult<>(response);
    }
}
