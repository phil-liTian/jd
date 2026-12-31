package com.jd.mallcoo.crm.business.bonus.order.center.tactics;

import com.jd.mallcoo.crm.business.bonus.order.center.AbstractBonusOrderTacticSuper;
import com.jd.mallcoo.crm.domain.MemberEntity;
import com.jd.mallcoo.crm.enums.BonusOrderTaskTypeEnum;
import com.jd.mallcoo.crm.pojo.BonusClearRule;
import com.jd.mallcoo.crm.pojo.BonusOrderTask;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

@Service
public class ActivityBonusProductTac extends AbstractBonusOrderTacticSuper {
    @Resource
    private ActivityBonusProductTac activityBonusProductTac;

    @Override
    public BizResult handling(BonusOrderTask obj, long myHistoryMaxBonusHistoryUserId, List<BonusClearRule> listbonusClearRule) {
        BizResult res = new BizResult();

        //region 参数判断

//        var project = projectRepository.selectById(obj.getProjectId());
//        if (project == null) {
//            res.setBizCode(-1);
//            res.setMsg("MallID不存在");
//            return res;
//        }

        if (obj.getTaskType() != BonusOrderTaskTypeEnum.ACTIVITYBONUSPRODUCT.getCode() || obj.getBonusTime() == null || obj.getBonusExpireTime() == null) {
            res.setBizCode(-1);
            res.setMsg("参数错误，对应的类型错误");
            return res;

        }

        if (obj.getBonus().compareTo(new BigDecimal("0")) == -1) {
            res.setBizCode(-1);
            res.setMsg("积分值为-1");
            return res;

        }
        if (obj.getBonus().compareTo(new BigDecimal("0")) == 0) {
            res.setBizCode(-1);
            res.setMsg("积分值为0");
            return res;

        }

//        var member = memberRepository.getMemberId(obj.getMemberId(),obj.getBonusPoolId(),obj.getUserId(),obj.getCardNo());
//        if (member == null) {
//            res.setBizCode(-20);
//            res.setMsg("会员未查到");
//            bonusOrderTaskRepository.deleteById(obj.getId());
//            return res;
//        }
        //endregion

        LocalDateTime currentTime = LocalDateTime.now();
        activityBonusProductTac.activityBonusProductaSave(obj, currentTime);

        return res;

    }

    //region 保存

    /**
     * 保存
     *
     * @param obj
     * @param currentTime
     */
    @Transactional(rollbackFor = Exception.class)
    public void activityBonusProductaSave(BonusOrderTask obj, LocalDateTime currentTime) {
        activeProduceBonusRepository.insert(obj, currentTime);
        if (obj.getId() != null) {
            if (obj.getId() != 0) {
                bonusOrderTaskRepository.deleteById(obj.getId());
            }
        }
    }
    //endregion
}
