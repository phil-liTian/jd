package com.jd.mallcoo.cardvoucher.mp.service.basic;

import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponRule;
import com.jd.mallcoo.cardvoucher.mp.repository.couponcenter.CouponRuleRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 自动补全提示服务
 * 对应 C#: Mc.CardVoucher.MP.Service.Basic.AutoCompleteSuggestService
 */
@Service
public class AutoCompleteSuggestService {


    @Autowired
    private CouponRuleRepository couponRuleRep;

    /**
     * 券模板 编号/名称 自动补全
     *
     * @param mallID       商场ID
     * @param ruleNo       券模板编号
     * @param name         券模板名称
     * @param platformType 券渠道类别
     * @param groupID      集团ID
     * @param blevelType   所属方类别查询
     * @param shopID       商户ID查询（商户券）
     * @return 卡券模板列表
     */
    public List<CouponRule> autoCompleteSuggestForRuleAll(long mallID, String ruleNo, String name,
                                                          int platformType, long groupID, int blevelType, long shopID) {
        return couponRuleRep.autoCompleteSuggest(mallID, ruleNo, name, platformType, groupID, blevelType, shopID);
    }
}
