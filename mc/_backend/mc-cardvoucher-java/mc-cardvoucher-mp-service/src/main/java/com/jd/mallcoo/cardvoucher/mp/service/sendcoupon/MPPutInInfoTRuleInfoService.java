package com.jd.mallcoo.cardvoucher.mp.service.sendcoupon;

import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInInfoTRuleInfo;
import com.jd.mallcoo.cardvoucher.mp.repository.sendcoupon.MPPutInInfoTRuleInfoRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 后台发券详情信息服务
 * 对应 C#: Mc.CardVoucher.MP.Service.MPPutInInfoTRuleInfoService
 */
@Service
public class MPPutInInfoTRuleInfoService {

    @Autowired
    private MPPutInInfoTRuleInfoRepository infoRepository;

    /**
     * 根据条件查询数据
     *
     * @param mallID          商场ID
     * @param mpputRuleID     后台发券ID
     * @param userId          用户ID
     * @param userCard        用户卡号
     * @param userPhone       用户手机号
     * @param isExcptionUser  是否异常用户
     * @param sendStatus      发券状态
     * @param pageIndex       页码
     * @param pageSize        每页大小
     * @return 查询结果（列表和总数）
     */
    public MPPutInInfoTRuleInfoRepository.MPPutInInfoTRuleInfoQueryResult getList(long mallID, long mpputRuleID, Long userId,
                                                                                   String userCard, String userPhone,
                                                                                   Boolean isExcptionUser, Boolean sendStatus,
                                                                                   int pageIndex, int pageSize) {
        return infoRepository.getList(mallID, mpputRuleID, userId, userCard, userPhone,
                isExcptionUser, sendStatus, pageIndex, pageSize);
    }
}
