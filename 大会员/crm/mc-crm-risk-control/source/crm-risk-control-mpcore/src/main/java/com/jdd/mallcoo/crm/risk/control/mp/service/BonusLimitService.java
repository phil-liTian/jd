package com.jdd.mallcoo.crm.risk.control.mp.service;

import com.jdd.mallcoo.crm.risk.control.entity.BonusLimit;
import com.jdd.mallcoo.crm.risk.control.entity.BonusLimitShop;
import com.jdd.mallcoo.crm.risk.control.entity.Project;
import com.jdd.mallcoo.crm.risk.control.enums.BonusActionEnum;
import com.jdd.mallcoo.crm.risk.control.mp.objmapping.BonusLimitMapping;
import com.jdd.mallcoo.crm.risk.control.mp.repository.BonusLimitRepository;
import com.jdd.mallcoo.crm.risk.control.mp.repository.BonusLimitShopRepository;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.ProjectDataService;
import com.jdd.mallcoo.risk.control.common.constant.BizConstant;
import com.jdd.mallcoo.risk.control.mp.contract.request.BonusLimitUpdateRequest;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.BonusLimitDTO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;
import java.util.Optional;
import java.util.stream.Collectors;

/**
 * 积分上限
 *
 * @author yuanchengman
 * @date 2020-12-08
 */
@Service
public class BonusLimitService {

    @Value("${crm.version}")
    private String crmVersion;

    @Autowired
    private BonusLimitService self;

    @Autowired
    private BonusLimitRepository bonusLimitRepository;

    @Autowired
    private BonusLimitShopRepository bonusLimitShopRepository;

    @Autowired
    private ProjectDataService projectDataService;

    /**
     * 查询项目下的积分上限规则
     *
     * @param projectId 项目id
     * @return
     */
    public List<BonusLimitDTO> getBonusLimitList(Long projectId) {
        //获取项目对应的积分上限规则配置
        List<BonusLimit> bonusLimits = bonusLimitRepository.getListByProject(projectId);
        if (bonusLimits == null || bonusLimits.size() == 0) {
            return new ArrayList<>();
        }

        //获取项目对应的积分上限（单商户）规则配置
        BonusLimitShop bonusLimitShop = bonusLimitShopRepository.getByProjectId(projectId);

        //拼接结果集
        List<BonusLimitDTO> bonusLimitDTOs = BonusLimitMapping.INSTANCE.toBonusLimitDTOs(bonusLimits);
        if (bonusLimitShop != null) {
            BonusLimitDTO bonusLimitShopDTO = BonusLimitMapping.INSTANCE.toBonusLimitShopDTO(bonusLimitShop);
            //999997：为了区分全部商场类型（之前老逻辑用的 CostMall（2））
            bonusLimitShopDTO.setBonusAction(999997);
            bonusLimitShopDTO.setBonusPoolId(bonusLimitDTOs.get(0).getBonusPoolId());
            bonusLimitDTOs.add(bonusLimitShopDTO);
        }

        //结果重排序
        return limitsSort(bonusLimitDTOs);
    }

    /**
     * 更新积分上限规则
     *
     * @param request
     * @return
     */
    @Transactional(rollbackFor = Exception.class)
    public boolean updateLimit(BonusLimitUpdateRequest request) {
        self.updateBonusLimitShop(request);
        self.updateBonusLimit(request);
        return true;
    }

    /**
     * 编辑项目对应的积分上限（单商户）规则配置
     *
     * @param request 接口入参
     */
    public void updateBonusLimitShop(BonusLimitUpdateRequest request) {
        //获取项目对应的积分上限（单商户）规则配置
        BonusLimitShop limitShop = bonusLimitShopRepository.getByProjectId(request.getProjectId());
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

    /**
     * 更新积分上限规则配置信息
     *
     * @param request 接口入参
     */
    public void updateBonusLimit(BonusLimitUpdateRequest request) {
        //获取对应的积分上限规则集合
        List<BonusLimit> bonusLimits = bonusLimitRepository.getListByProject(request.getProjectId());
        if (bonusLimits == null) {
            bonusLimits = new ArrayList<>();
        }
        //获取项目对应的积分池Id
        Long bonusPoolId = 0L;
        if (crmVersion.equals(BizConstant.CRM_V3)) {
            Project project = projectDataService.getById(request.getProjectId());
            bonusPoolId = project == null ? 0L : project.getBonusPoolId();
        }

        updateBonusSumLimit(request, bonusLimits, bonusPoolId);
        updateCostLimit(request, bonusLimits, bonusPoolId);
        updateManualLimit(request, bonusLimits, bonusPoolId);
        updateSignInLimit(request, bonusLimits, bonusPoolId);
        updateNewUserLimit(request, bonusLimits, bonusPoolId);
        updatePersonInfoLimit(request, bonusLimits, bonusPoolId);
        updateLotteryLimit(request, bonusLimits, bonusPoolId);
    }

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
        BigDecimal b1 = first == null ? null : BigDecimal.valueOf(first);
        BigDecimal b2 = second == null ? null : BigDecimal.valueOf(second);
        return limitEquals(b1, b2);
    }

    /**
     * 总积分 的规则修改
     *
     * @param request     接口入参
     * @param bonusLimits 积分上限规则集合
     * @param bonusPoolId 积分池Id
     */
    private void updateBonusSumLimit(BonusLimitUpdateRequest request, List<BonusLimit> bonusLimits, Long bonusPoolId) {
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
    private void updateCostLimit(BonusLimitUpdateRequest request, List<BonusLimit> bonusLimits, Long bonusPoolId) {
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
    private void updateManualLimit(BonusLimitUpdateRequest request, List<BonusLimit> bonusLimits, Long bonusPoolId) {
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
    private void updateSignInLimit(BonusLimitUpdateRequest request, List<BonusLimit> bonusLimits, Long bonusPoolId) {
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
    private void updateNewUserLimit(BonusLimitUpdateRequest request, List<BonusLimit> bonusLimits, Long bonusPoolId) {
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
    private void updatePersonInfoLimit(BonusLimitUpdateRequest request, List<BonusLimit> bonusLimits, Long bonusPoolId) {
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
    private void updateLotteryLimit(BonusLimitUpdateRequest request, List<BonusLimit> bonusLimits, Long bonusPoolId) {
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
}
