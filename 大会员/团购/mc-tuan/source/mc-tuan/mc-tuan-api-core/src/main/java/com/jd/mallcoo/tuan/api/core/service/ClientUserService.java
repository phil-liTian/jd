package com.jd.mallcoo.tuan.api.core.service;

import com.jd.mallcoo.tuan.api.contract.dto.MallCardTypeEntity;
import com.jd.mallcoo.tuan.api.contract.response.MallCardGetResponse;
import com.jd.mallcoo.tuan.api.core.client.UserApiClient;
import com.jd.mallcoo.tuan.api.core.client.request.GetMallInfoRequest;
import com.jd.mallcoo.tuan.api.core.client.request.MallCardGetRequest;
import com.jd.mallcoo.tuan.common.enums.CodeEnum;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;

@Service
public class ClientUserService {

    @Autowired
    private UserApiClient userApiClient;

    /**
     * 查询用户积分
     */
    public ResponseModel<MallCardGetResponse> getMallCard(long mallId, long userId, boolean getReal) {
        MallCardGetRequest reqMCard = new MallCardGetRequest();
        reqMCard.setMallID(mallId);
        reqMCard.setUserID(userId);
        reqMCard.setIsRealBonus(getReal);
        reqMCard.setIsDynamicCode(false);
        var resMCard = userApiClient.getMallCard(reqMCard);
        if (resMCard != null && resMCard.data != null) {
            MallCardGetResponse response = new MallCardGetResponse();
            response.setBonus(resMCard.data.getBonus());
            response.setCardLevel(resMCard.data.getCardLevel());
            response.setCardTypeId(resMCard.data.getCardTypeID());
            return new ResponseModel<>(resMCard.code, resMCard.msg, response);
        }
        return new ResponseModel<>(CodeEnum.FAIL);
    }

    /**
     * 查询用户会员信息
     */
    public List<MallCardTypeEntity> getMemberCardList(long mallID) {
        List<MallCardTypeEntity> mallCards = new ArrayList<>();
        var res = userApiClient.getMemberCardConfig(new GetMallInfoRequest(mallID));
        if (res.code == 1) {
            if (res.data != null) {
                for (var mcc : res.data) {
                    MallCardTypeEntity mallCard = new MallCardTypeEntity();
                    mallCard.setId(mcc.getId());
                    mallCard.setName(mcc.getTitle());
                    mallCards.add(mallCard);
                }
            }
        }
        return mallCards;
    }
}
