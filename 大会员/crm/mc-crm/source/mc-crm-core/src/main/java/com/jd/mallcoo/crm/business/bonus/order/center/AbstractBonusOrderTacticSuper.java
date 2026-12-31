package com.jd.mallcoo.crm.business.bonus.order.center;

import com.jd.mallcoo.crm.business.BonusOrderBiz;
import com.jd.mallcoo.crm.business.BonusOrderLockBusiness;
import com.jd.mallcoo.crm.pojo.BonusClearRule;
import com.jd.mallcoo.crm.pojo.BonusOrderTask;
import com.jd.mallcoo.crm.repository.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.util.List;

@Service
public abstract class AbstractBonusOrderTacticSuper {

    @Resource
    protected ProjectRepository projectRepository;
    @Resource
    protected  BusinessPoolRepository businessPoolRepository;
    @Resource
    protected MemberRepository memberRepository;

    @Resource
    protected BonusOrderLockBusiness bonusOrderLockBusiness;

//    @Resource
//    protected BonusClearRuleRepository bonusClearRuleRepository;

    @Resource
    protected BonusOrderBiz bonusOrderBusiness;

    @Resource
    protected BonusHistoryUserRepository bonusHistoryUserRepository;

    @Resource
    protected ProjectExpireBonusRepository projectExpireBonusRepository;
    @Resource
    protected ProjectBasicTotalBonusRepository projectBasicTotalBonusRepository;
    @Resource
    protected ActiveProduceBonusRepository activeProduceBonusRepository;
    @Resource
    protected BonusOrderErrorRepository bonusOrderErrorRepository;
    @Resource
    protected BonusOrderRepository bonusOrderRepository;
    @Resource
    protected BonusOrderTaskRepository bonusOrderTaskRepository;

    @Resource
    protected BonusOrderUserBackrollRepository bonusOrderUserBackrollRepository;

    @Resource
    protected UserRepository userRepository;

    public abstract BizResult handling(BonusOrderTask obj, long myHistoryMaxBonusHistoryUserId, List<BonusClearRule> listbonusClearRule);


}
