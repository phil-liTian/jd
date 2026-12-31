package com.jd.mallcoo.tuan.api.core.service;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.api.contract.dto.MallCardTypeEntity;
import com.jd.mallcoo.tuan.api.core.client.MemberApiClient;
import com.jd.mallcoo.tuan.api.core.client.dto.CardLevel;
import com.jd.mallcoo.tuan.api.core.client.request.GetInfoByUIDRequest;
import com.jd.mallcoo.tuan.api.core.client.request.GetMallInfoRequest;
import com.jd.mallcoo.tuan.api.core.client.response.GetConfigByMallIDModel;
import com.jd.mallcoo.tuan.api.core.client.response.GetInfoByUIDModel;
import com.jd.mallcoo.tuan.common.enums.MemberPlusStatusC;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;

@Service
public class MemberService {

    private static final Logger logger = LoggerFactory.getLogger(MemberService.class);

    @Autowired
    private MemberApiClient memberApiClient;

    /**
     * 获取用户在某个商场是否开通过了会员专享服务
     */
    public boolean getPaidMembersOnlyByUID(long mallId, long userId) {
        try {
            GetInfoByUIDRequest request = new GetInfoByUIDRequest();
            request.setMallId(mallId);
            request.setUserId(userId);
            ResultVO<GetInfoByUIDModel> response = memberApiClient.getInfoByUID(request);
            return response != null && response.data.getMemberPlusStatus() == MemberPlusStatusC.Take_Effect.getCode();
        } catch (Exception ex) {
            logger.error("", ex);
            return false;
        }
    }

    /**
     * 获取某个商场设置的付费会员名称
     */
    public String getPaidMembersNameByUID(long mallId) {
        try {
            GetMallInfoRequest request = new GetMallInfoRequest(mallId);
            ResultVO<GetConfigByMallIDModel> response = memberApiClient.getConfigByMallID(request);
            return response == null ? "" : response.data.getName();
        } catch (Exception ex) {
            logger.error("", ex);
            return "";
        }
    }

    public boolean checkFitPaidMembersOnlyByUID(long mallId, long userId, List<Long> cardLevelIDs) {
        boolean flag = false;
        try {
            GetInfoByUIDRequest request = new GetInfoByUIDRequest();
            request.setMallId(mallId);
            request.setUserId(userId);
            ResultVO<GetInfoByUIDModel> response = memberApiClient.getInfoByUID(request);

            if (response != null && response.data.getMemberPlusStatus() == MemberPlusStatusC.Take_Effect.getCode()) {
                if (cardLevelIDs != null && !cardLevelIDs.isEmpty()) {
                    if (cardLevelIDs.contains(response.data.getCardLevelId())) {
                        flag = true;
                    }
                } else {
                    flag = true;
                }
            }
            return flag;
        } catch (Exception ex) {
            logger.error("", ex);
            return false;
        }
    }

    /**
     * 查询付费会员等级
     */
    public List<MallCardTypeEntity> getPaidMembersCardLevelList(long mallID) {
        List<MallCardTypeEntity> mallCardsLevel = new ArrayList<>();
        ResultVO<GetConfigByMallIDModel> res = memberApiClient.getConfigByMallID(new GetMallInfoRequest(mallID));
        if (res.code == 1) {
            if (res.data != null) {
                //付费会员名称
                String paidMembersName = StringUtils.isEmpty(res.data.getName()) ? "" : "(" + res.data.getName() + ")";
                for (CardLevel mcl : res.data.getCardLevelList()) {
                    MallCardTypeEntity mallCard = new MallCardTypeEntity();
                    mallCard.setId(mcl.getId());
                    mallCard.setName(mcl.getCardLevelName() + paidMembersName);
                    mallCardsLevel.add(mallCard);
                }
            }
        }
        return mallCardsLevel;
    }
}
