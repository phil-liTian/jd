package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.enums.BonusActionEnum;
import com.jd.mallcoo.crm.mp.contract.request.BonusRule.GetBonusLimitsRequest;
import com.jd.mallcoo.crm.mp.contract.request.BonusRule.UpdateBonusLimitRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.BonusLimitDTO;
import com.jd.mallcoo.crm.mp.objmapping.BonusRuleMapping;
import com.jd.mallcoo.crm.mp.repository.BonusLimitRepository;
import com.jd.mallcoo.crm.mp.repository.BonusLimitShopRepository;
import com.jd.mallcoo.crm.mp.repository.ProjectRepository;
import com.jd.mallcoo.crm.pojo.BonusLimit;
import com.jd.mallcoo.crm.pojo.BonusLimitShop;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;
import java.util.Optional;
import java.util.stream.Collectors;

/**
 * 积分上限管理Service
 *
 * @author gelian
 * @date 2020/9/7 10:39
 */
@Service
public class BonusLimitService {

    @Resource
    private BonusLimitService self;

    @Resource
    private BonusLimitRepository bonusLimitRepository;

    @Resource
    private BonusLimitShopRepository bonusLimitShopRepository;

    @Resource
    private ProjectRepository projectRepository;

    /**
     * 获取指定项目下的积分上限规则配置
     *
     * @param request
     * @return
     */
    public BizResult<List<BonusLimitDTO>> getLimits(GetBonusLimitsRequest request) {
        //获取项目对应的积分上限规则配置
        List<BonusLimit> bonusLimits = bonusLimitRepository.getListByProject(request.getGroupId(), request.getProjectId());
        if (bonusLimits == null || bonusLimits.size() == 0) {
            return new BizResult<>();
        }

        //获取项目对应的积分上限（单商户）规则配置
        BonusLimitShop bonusLimitShop = bonusLimitShopRepository.getByProjection(request.getGroupId(), request.getProjectId());

        //拼接结果集
        List<BonusLimitDTO> bonusLimitDTOs = BonusRuleMapping.INSTANCE.toBonusLimitDTOs(bonusLimits);
        if (bonusLimitShop != null) {
            BonusLimitDTO bonusLimitShopDTO = BonusRuleMapping.INSTANCE.toBonusLimitShopDTO(bonusLimitShop);
            //999997：为了区分全部商场类型（之前老逻辑用的 CostMall（2））
            bonusLimitShopDTO.setBonusAction(999997);
            bonusLimitShopDTO.setBonusPoolId(bonusLimitDTOs.get(0).getBonusPoolId());
            bonusLimitDTOs.add(bonusLimitShopDTO);
        }

        //结果重排序
        bonusLimitDTOs = limitsSort(bonusLimitDTOs);
        return new BizResult<>(bonusLimitDTOs);
    }

    /**
     * 结果排序
     *
     * @param bonusLimitDTOs
     * @return
     */
    private List<BonusLimitDTO> limitsSort(List<BonusLimitDTO> bonusLimitDTOs) {
        bonusLimitDTOs.forEach(bonusLimitDTO -> {
            if (bonusLimitDTO.getBonusAction() == BonusActionEnum.BONUS_SUM.getCode()) {
                bonusLimitDTO.setWeight(0);
            } else if (bonusLimitDTO.getBonusAction() == 999997) {
                bonusLimitDTO.setWeight(2);
            } else {
                bonusLimitDTO.setWeight(bonusLimitDTO.getBonusAction());
            }
        });
        return bonusLimitDTOs.stream().sorted(Comparator.comparing(BonusLimitDTO::getWeight)).collect(Collectors.toList());
    }

    //region 编辑积分上限规则

    /**
     * 编辑积分上限规则
     *
     * @param request 接口入参
     * @return
     */
    public BizResult updateLimit(UpdateBonusLimitRequest request) {
        updateLimitRule(request);

        return new BizResult();
    }

    /**
     * 修改积分上限规则
     *
     * @param request 接口入参
     */
    public void updateLimitRule(UpdateBonusLimitRequest request) {
        self.updateBonusLimitShop(request);
        self.updateBonusLimit(request);
    }

    /**
     * 编辑项目对应的积分上限（单商户）规则配置
     *
     * @param request 接口入参
     */
    public void updateBonusLimitShop(UpdateBonusLimitRequest request) {
        //获取项目对应的积分上限（单商户）规则配置
        BonusLimitShop limitShop = bonusLimitShopRepository.getByProjection(request.getGroupId(), request.getProjectId());
        if (limitShop != null) {
            if (!limitEquals(limitShop.getTotalBonusDay(), request.getShopCost())
                    || !limitEquals(limitShop.getTotalBonusPerDay(), request.getShopCostPer())
                    || !limitEquals(limitShop.getTotalTimesDay(), request.getShopCostLimit())
                    || !limitEquals(limitShop.getTotalTimesPerDay(), request.getShopCostPerLimit())
                    || !limitEquals(limitShop.getTotalTimesPerMonth(), request.getShopCostPerLimitMonth())
                    || !limitEquals(limitShop.getTotalBonusPerMonth(), request.getShopCostPerLimitMonthBonus())) {

                limitShop.setTotalBonusDay(request.getShopCost());
                limitShop.setTotalBonusPerDay(request.getShopCostPer());
                limitShop.setTotalTimesDay(request.getShopCostLimit());
                limitShop.setTotalTimesPerDay(request.getShopCostPerLimit());
                limitShop.setTotalTimesPerMonth(request.getShopCostPerLimitMonth());
                limitShop.setTotalBonusPerMonth(request.getShopCostPerLimitMonthBonus());

                bonusLimitShopRepository.updateById(limitShop);
            }
        } else {
            limitShop = new BonusLimitShop();
            limitShop.setGroupId(request.getGroupId());
            limitShop.setProjectId(request.getProjectId());
            limitShop.setTotalBonusDay(request.getShopCost());
            limitShop.setTotalBonusPerDay(request.getShopCostPer());
            limitShop.setTotalTimesDay(request.getShopCostLimit());
            limitShop.setTotalTimesPerDay(request.getShopCostPerLimit());
            limitShop.setTotalTimesPerMonth(request.getShopCostPerLimitMonth());
            limitShop.setTotalBonusPerMonth(request.getShopCostPerLimitMonthBonus());

            bonusLimitShopRepository.insert(limitShop);
        }
    }

    private BigDecimal getBigDecimal(Integer value) {
        BigDecimal valueBigDecimal = value != null ? new BigDecimal(value) : null;
        return valueBigDecimal;
    }

    private boolean limitEquals(BigDecimal first, BigDecimal second) {
        if (first != null && first.equals(second)) {
            return true;
        }
        if (second != null && second.equals(first)) {
            return true;
        }
        return false;
    }

    private boolean limitEquals(Integer first, Integer second) {
        return limitEquals(getBigDecimal(first), getBigDecimal(second));
    }

    /**
     * 更新积分上限规则配置信息
     *
     * @param request 接口入参
     */
    public void updateBonusLimit(UpdateBonusLimitRequest request) {
        //获取对应的积分上限规则集合
        List<BonusLimit> bonusLimits = bonusLimitRepository.getListByProject(request.getGroupId(), request.getProjectId());
        if (bonusLimits == null) {
            bonusLimits = new ArrayList<>();
        }
        //获取项目对应的积分池Id
        Long bonusPoolId = projectRepository.selectBonusPoolIdByProjectId(request.getProjectId());

        updateBonusSumLimit(request, bonusLimits, bonusPoolId);
        updateCostLimit(request, bonusLimits, bonusPoolId);
        updateManualLimit(request, bonusLimits, bonusPoolId);
        updateSignInLimit(request, bonusLimits, bonusPoolId);
        updateNewUserLimit(request, bonusLimits, bonusPoolId);
        updatePersonInfoLimit(request, bonusLimits, bonusPoolId);
        updateLotteryLimit(request, bonusLimits, bonusPoolId);
    }

    //region 各种类型的积分的规则修改

    /**
     * 总积分 的规则修改
     *
     * @param request     接口入参
     * @param bonusLimits 积分上限规则集合
     * @param bonusPoolId 积分池Id
     */
    private void updateBonusSumLimit(UpdateBonusLimitRequest request, List<BonusLimit> bonusLimits, Long bonusPoolId) {
        Optional<BonusLimit> limitOptional = bonusLimits.stream().filter(x -> x.getBonusAction().equals(BonusActionEnum.BONUS_SUM.getCode())).findFirst();
        if (!limitOptional.isEmpty()) {
            BonusLimit limit = limitOptional.get();

            if (!limitEquals(limit.getTotalBonusDay(), request.getBonusSum())
                    || !limitEquals(limit.getTotalTimesDay(), request.getBonusSumLimit())) {

                limit.setTotalBonusDay(request.getBonusSum());
                limit.setTotalTimesDay(request.getBonusSumLimit());

                bonusLimitRepository.updateById(limit);
            }
        } else {
            BonusLimit limit = new BonusLimit();
            limit.setGroupId(request.getGroupId());
            limit.setProjectId(request.getProjectId());
            limit.setBonusPoolId(bonusPoolId);
            limit.setBonusAction(BonusActionEnum.BONUS_SUM.getCode());
            limit.setTotalBonusDay(request.getBonusSum());
            limit.setTotalTimesDay(request.getBonusSumLimit());

            bonusLimitRepository.insert(limit);
        }
    }

    /**
     * 消费积分 的规则修改
     *
     * @param request     接口入参
     * @param bonusLimits 积分上限规则集合
     * @param bonusPoolId 积分池Id
     */
    private void updateCostLimit(UpdateBonusLimitRequest request, List<BonusLimit> bonusLimits, Long bonusPoolId) {
        Optional<BonusLimit> limitOptional = bonusLimits.stream().filter(x -> x.getBonusAction().equals(BonusActionEnum.COST.getCode())).findFirst();
        if (!limitOptional.isEmpty()) {
            BonusLimit limit = limitOptional.get();

            if (!limitEquals(limit.getTotalBonusDay(), request.getCost())
                    || !limitEquals(limit.getTotalBonusPerDay(), request.getCostPer())
                    || !limitEquals(limit.getTotalTimesDay(), request.getCostLimit())
                    || !limitEquals(limit.getTotalTimesPerDay(), request.getCostPerLimit())
                    || !limitEquals(limit.getTotalTimesPerMonth(), request.getCostPerLimitMonth())
                    || !limitEquals(limit.getTotalBonusPerMonth(), request.getCostPerLimitMonthBonus())) {
                limit.setTotalBonusDay(request.getCost());
                limit.setTotalBonusPerDay(request.getCostPer());
                limit.setTotalTimesDay(request.getCostLimit());
                limit.setTotalTimesPerDay(request.getCostPerLimit());
                limit.setTotalTimesPerMonth(request.getCostPerLimitMonth());
                limit.setTotalBonusPerMonth(request.getCostPerLimitMonthBonus());

                bonusLimitRepository.updateById(limit);
            }
        } else {
            BonusLimit limit = new BonusLimit();
            limit.setGroupId(request.getGroupId());
            limit.setProjectId(request.getProjectId());
            limit.setBonusPoolId(bonusPoolId);
            limit.setBonusAction(BonusActionEnum.COST.getCode());
            limit.setTotalBonusDay(request.getCost());
            limit.setTotalBonusPerDay(request.getCostPer());
            limit.setTotalTimesDay(request.getCostLimit());
            limit.setTotalTimesPerDay(request.getCostPerLimit());
            limit.setTotalTimesPerMonth(request.getCostPerLimitMonth());
            limit.setTotalBonusPerMonth(request.getCostPerLimitMonthBonus());

            bonusLimitRepository.insert(limit);
        }
    }

    /**
     * 手动调整积分 的规则修改
     *
     * @param request     接口入参
     * @param bonusLimits 积分上限规则集合
     */
    private void updateManualLimit(UpdateBonusLimitRequest request, List<BonusLimit> bonusLimits, Long bonusPoolId) {
        Optional<BonusLimit> limitOptional = bonusLimits.stream().filter(x -> x.getBonusAction().equals(BonusActionEnum.MANUAL.getCode())).findFirst();
        if (!limitOptional.isEmpty()) {
            BonusLimit limit = limitOptional.get();

            if (!limitEquals(limit.getTotalBonusDay(), request.getManual())
                    || !limitEquals(limit.getTotalBonusPerDay(), request.getManualPer())
                    || !limitEquals(limit.getTotalTimesDay(), request.getManualLimit())
                    || !limitEquals(limit.getTotalTimesPerDay(), request.getManualPerLimit())
                    || !limitEquals(limit.getTotalTimesPerMonth(), request.getManualPerLimitMonth())
                    || !limitEquals(limit.getTotalBonusPerMonth(), request.getManualPerLimitMonthBonus())) {
                limit.setTotalBonusDay(request.getManual());
                limit.setTotalBonusPerDay(request.getManualPer());
                limit.setTotalTimesDay(request.getManualLimit());
                limit.setTotalTimesPerDay(request.getManualPerLimit());
                limit.setTotalTimesPerMonth(request.getManualPerLimitMonth());
                limit.setTotalBonusPerMonth(request.getManualPerLimitMonthBonus());

                bonusLimitRepository.updateById(limit);
            }
        } else {
            BonusLimit limit = new BonusLimit();
            limit.setGroupId(request.getGroupId());
            limit.setProjectId(request.getProjectId());
            limit.setBonusPoolId(bonusPoolId);
            limit.setBonusAction(BonusActionEnum.MANUAL.getCode());
            limit.setTotalBonusDay(request.getManual());
            limit.setTotalBonusPerDay(request.getManualPer());
            limit.setTotalTimesDay(request.getManualLimit());
            limit.setTotalTimesPerDay(request.getManualPerLimit());
            limit.setTotalTimesPerMonth(request.getManualPerLimitMonth());
            limit.setTotalBonusPerMonth(request.getManualPerLimitMonthBonus());

            bonusLimitRepository.insert(limit);
        }
    }

    /**
     * 签到发放积分 的规则修改
     *
     * @param request     接口入参
     * @param bonusLimits 积分上限规则集合
     * @param bonusPoolId 积分池Id
     */
    private void updateSignInLimit(UpdateBonusLimitRequest request, List<BonusLimit> bonusLimits, Long bonusPoolId) {
        Optional<BonusLimit> limitOptional = bonusLimits.stream().filter(x -> x.getBonusAction().equals(BonusActionEnum.SIGNIN.getCode())).findFirst();
        if (!limitOptional.isEmpty()) {
            BonusLimit limit = limitOptional.get();

            if (!limitEquals(limit.getTotalBonusDay(), request.getSignIn())
                    || !limitEquals(limit.getTotalBonusPerDay(), request.getSignInPer())
                    || !limitEquals(limit.getTotalTimesDay(), request.getSignInLimit())
                    || !limitEquals(limit.getTotalTimesPerDay(), request.getSignInPerLimit())
                    || !limitEquals(limit.getTotalTimesPerMonth(), request.getSignInPerLimitMonth())
                    || !limitEquals(limit.getTotalBonusPerMonth(), request.getSignInPerLimitMonthBonus())) {
                limit.setTotalBonusDay(request.getSignIn());
                limit.setTotalBonusPerDay(request.getSignInPer());
                limit.setTotalTimesDay(request.getSignInLimit());
                limit.setTotalTimesPerDay(request.getSignInPerLimit());
                limit.setTotalTimesPerMonth(request.getSignInPerLimitMonth());
                limit.setTotalBonusPerMonth(request.getSignInPerLimitMonthBonus());

                bonusLimitRepository.updateById(limit);
            }
        } else {
            BonusLimit limit = new BonusLimit();
            limit.setGroupId(request.getGroupId());
            limit.setProjectId(request.getProjectId());
            limit.setBonusPoolId(bonusPoolId);
            limit.setBonusAction(BonusActionEnum.SIGNIN.getCode());
            limit.setTotalBonusDay(request.getSignIn());
            limit.setTotalBonusPerDay(request.getSignInPer());
            limit.setTotalTimesDay(request.getSignInLimit());
            limit.setTotalTimesPerDay(request.getSignInPerLimit());
            limit.setTotalTimesPerMonth(request.getSignInPerLimitMonth());
            limit.setTotalBonusPerMonth(request.getSignInPerLimitMonthBonus());

            bonusLimitRepository.insert(limit);
        }
    }

    /**
     * 新用户奖励积分 的规则修改
     *
     * @param request     接口入参
     * @param bonusLimits 积分上限规则集合
     * @param bonusPoolId 积分池Id
     */
    private void updateNewUserLimit(UpdateBonusLimitRequest request, List<BonusLimit> bonusLimits, Long bonusPoolId) {
        Optional<BonusLimit> limitOptional = bonusLimits.stream().filter(x -> x.getBonusAction().equals(BonusActionEnum.NEW_USER.getCode())).findFirst();
        if (!limitOptional.isEmpty()) {
            BonusLimit limit = limitOptional.get();

            if (!limitEquals(limit.getTotalBonusDay(), request.getNewUser())
                    || !limitEquals(limit.getTotalBonusPerDay(), request.getNewUserPer())
                    || !limitEquals(limit.getTotalTimesDay(), request.getNewUserLimit())
                    || !limitEquals(limit.getTotalTimesPerDay(), request.getNewUserPerLimit())
                    || !limitEquals(limit.getTotalTimesPerMonth(), request.getNewUserPerLimitMonth())
                    || !limitEquals(limit.getTotalBonusPerMonth(), request.getNewUserPerLimitMonthBonus())) {
                limit.setTotalBonusDay(request.getNewUser());
                limit.setTotalBonusPerDay(request.getNewUserPer());
                limit.setTotalTimesDay(request.getNewUserLimit());
                limit.setTotalTimesPerDay(request.getNewUserPerLimit());
                limit.setTotalTimesPerMonth(request.getNewUserPerLimitMonth());
                limit.setTotalBonusPerMonth(request.getNewUserPerLimitMonthBonus());

                bonusLimitRepository.updateById(limit);
            }
        } else {
            BonusLimit limit = new BonusLimit();
            limit.setGroupId(request.getGroupId());
            limit.setProjectId(request.getProjectId());
            limit.setBonusPoolId(bonusPoolId);
            limit.setBonusAction(BonusActionEnum.NEW_USER.getCode());
            limit.setTotalBonusDay(request.getNewUser());
            limit.setTotalBonusPerDay(request.getNewUserPer());
            limit.setTotalTimesDay(request.getNewUserLimit());
            limit.setTotalTimesPerDay(request.getNewUserPerLimit());
            limit.setTotalTimesPerMonth(request.getNewUserPerLimitMonth());
            limit.setTotalBonusPerMonth(request.getNewUserPerLimitMonthBonus());

            bonusLimitRepository.insert(limit);
        }
    }

    /**
     * 完善个人资料 的规则修改
     *
     * @param request     接口入参
     * @param bonusLimits 积分上限规则集合
     * @param bonusPoolId 积分池Id
     */
    private void updatePersonInfoLimit(UpdateBonusLimitRequest request, List<BonusLimit> bonusLimits, Long bonusPoolId) {
        Optional<BonusLimit> limitOptional = bonusLimits.stream().filter(x -> x.getBonusAction().equals(BonusActionEnum.PERSON_INFO.getCode())).findFirst();
        if (!limitOptional.isEmpty()) {
            BonusLimit limit = limitOptional.get();

            if (!limitEquals(limit.getTotalBonusDay(), request.getPersonInfo())
                    || !limitEquals(limit.getTotalBonusPerDay(), request.getPersonInfoPer())
                    || !limitEquals(limit.getTotalTimesDay(), request.getPersonInfoLimit())
                    || !limitEquals(limit.getTotalTimesPerDay(), request.getPersonInfoPerLimit())
                    || !limitEquals(limit.getTotalTimesPerMonth(), request.getPersonInfoPerLimitMonth())
                    || !limitEquals(limit.getTotalBonusPerMonth(), request.getPersonInfoPerLimitMonthBonus())) {
                limit.setTotalBonusDay(request.getPersonInfo());
                limit.setTotalBonusPerDay(request.getPersonInfoPer());
                limit.setTotalTimesDay(request.getPersonInfoLimit());
                limit.setTotalTimesPerDay(request.getPersonInfoPerLimit());
                limit.setTotalTimesPerMonth(request.getPersonInfoPerLimitMonth());
                limit.setTotalBonusPerMonth(request.getPersonInfoPerLimitMonthBonus());

                bonusLimitRepository.updateById(limit);
            }
        } else {
            BonusLimit limit = new BonusLimit();
            limit.setGroupId(request.getGroupId());
            limit.setProjectId(request.getProjectId());
            limit.setBonusPoolId(bonusPoolId);
            limit.setBonusAction(BonusActionEnum.PERSON_INFO.getCode());
            limit.setTotalBonusDay(request.getPersonInfo());
            limit.setTotalBonusPerDay(request.getPersonInfoPer());
            limit.setTotalTimesDay(request.getPersonInfoLimit());
            limit.setTotalTimesPerDay(request.getPersonInfoPerLimit());
            limit.setTotalTimesPerMonth(request.getPersonInfoPerLimitMonth());
            limit.setTotalBonusPerMonth(request.getPersonInfoPerLimitMonthBonus());

            bonusLimitRepository.insert(limit);
        }
    }

    /**
     * 抽奖发放积分 的规则修改
     *
     * @param request     接口入参
     * @param bonusLimits 积分上限规则集合
     * @param bonusPoolId 积分池Id
     */
    private void updateLotteryLimit(UpdateBonusLimitRequest request, List<BonusLimit> bonusLimits, Long bonusPoolId) {
        Optional<BonusLimit> limitOptional = bonusLimits.stream().filter(x -> x.getBonusAction().equals(BonusActionEnum.LOTTERY.getCode())).findFirst();
        if (!limitOptional.isEmpty()) {
            BonusLimit limit = limitOptional.get();

            if (!limitEquals(limit.getTotalBonusDay(), request.getLottery())
                    || !limitEquals(limit.getTotalBonusPerDay(), request.getLotteryPer())
                    || !limitEquals(limit.getTotalTimesDay(), request.getLotteryLimit())
                    || !limitEquals(limit.getTotalTimesPerDay(), request.getLotteryPerLimit())
                    || !limitEquals(limit.getTotalTimesPerMonth(), request.getLotteryPerLimitMonth())
                    || !limitEquals(limit.getTotalBonusPerMonth(), request.getLotteryPerLimitMonthBonus())) {
                limit.setTotalBonusDay(request.getLottery());
                limit.setTotalBonusPerDay(request.getLotteryPer());
                limit.setTotalTimesDay(request.getLotteryLimit());
                limit.setTotalTimesPerDay(request.getLotteryPerLimit());
                limit.setTotalTimesPerMonth(request.getLotteryPerLimitMonth());
                limit.setTotalBonusPerMonth(request.getLotteryPerLimitMonthBonus());

                bonusLimitRepository.updateById(limit);
            }
        } else {
            BonusLimit limit = new BonusLimit();
            limit.setGroupId(request.getGroupId());
            limit.setProjectId(request.getProjectId());
            limit.setBonusPoolId(bonusPoolId);
            limit.setBonusAction(BonusActionEnum.LOTTERY.getCode());
            limit.setTotalBonusDay(request.getLottery());
            limit.setTotalBonusPerDay(request.getLotteryPer());
            limit.setTotalTimesDay(request.getLotteryLimit());
            limit.setTotalTimesPerDay(request.getLotteryPerLimit());
            limit.setTotalTimesPerMonth(request.getLotteryPerLimitMonth());
            limit.setTotalBonusPerMonth(request.getLotteryPerLimitMonthBonus());

            bonusLimitRepository.insert(limit);
        }
    }
    //endregion

    //endregion
}
