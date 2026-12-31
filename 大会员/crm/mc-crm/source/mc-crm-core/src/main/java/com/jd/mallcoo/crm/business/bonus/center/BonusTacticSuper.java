package com.jd.mallcoo.crm.business.bonus.center;

import cn.hutool.core.lang.Tuple;
import com.jd.mallcoo.common.core.message.MessageBuilder;
import com.jd.mallcoo.common.core.message.MessageKeeperContext;
import com.jd.mallcoo.crm.client.CrmRiskApi;
import com.jd.mallcoo.crm.client.vo.RiskCheckResult;
import com.jd.mallcoo.crm.client.vo.RiskSettingResult;
import com.jd.mallcoo.crm.common.utils.ResultVOUtil;
import com.jd.mallcoo.crm.contract.response.dto.ModifyMemberBonusDTO;
import com.jd.mallcoo.crm.domain.BonusCenterEntity;
import com.jd.mallcoo.crm.domain.ConsBonusLimitRuleEntity;
import com.jd.mallcoo.crm.enums.*;
import com.jd.mallcoo.crm.message.model.BonusLimitEvent;
import com.jd.mallcoo.crm.openapi.contract.RiskCheckRequest;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.repository.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;
import org.springframework.util.CollectionUtils;
import reactor.util.function.Tuple2;

import java.math.BigDecimal;
import java.text.MessageFormat;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;
import java.util.stream.Collectors;

@Component
public abstract class BonusTacticSuper {

    @Autowired
    private BonusLimitRepository bonusLimitRepository;
    @Autowired
    private BonusLimitShopRepository bonusLimitShopRepository;

    @Autowired
    private BonusActionStatRepository bonusActionStatRepository;
    @Autowired
    private MessageKeeperContext messageKeeperContext;
    @Autowired
    private CrmRiskApi crmRiskApi;

    @Autowired
    private ConsBonusStatisticsRepository consBonusStatisticsRepository;

    @Autowired
    private ConsBonusLimitRuleRepository consBonusLimitRuleRepository;

    DateTimeFormatter monthOne = DateTimeFormatter.ofPattern("yyyy-MM-01");
    DateTimeFormatter yearOne = DateTimeFormatter.ofPattern("yyyy-01-01");


    public abstract BizResult<ModifyMemberBonusDTO> Handling(BonusCenterEntity entity);

    public boolean BonusHistoryLimitCheck(BonusCenterEntity entity, StringBuilder sbMessage, List<BigDecimal> listBonusType) {
        if (listBonusType == null) {
            listBonusType = new ArrayList<>();
        }
        LocalDate myDataMonth = LocalDate.parse(entity.getBonusTime().toLocalDate().format(monthOne));
        BonusLimit bonusLimitSum = bonusLimitRepository.getBonusLimitByBonusAction(entity.getProjectID(), BonusActionEnum.BONUS_SUM);
        List<BonusActionStatistics> mallbah = new ArrayList<>();


        BonusLimitShop bonusLimitShop = null;

        var bonusLimit = bonusLimitRepository.getBonusLimitByBonusAction(entity.getProjectID(), entity.getBonusAction());

        //region 项目每商户【ID：{0}】每天每个人{1}上限:{2}次
        if (entity.getBonusAction() == BonusActionEnum.COST && entity.getShopID() != 0L) {
            bonusLimitShop = bonusLimitShopRepository.getByMallID(entity.getProjectID());
            if (bonusLimitShop != null && entity.getBonus().compareTo(BigDecimal.ZERO) > -1) {
                BonusActionStatistics bonusActionStat = null;
                String desc = "";

                //region 项目商户每天每个人（次）
                bonusActionStat = bonusActionStatRepository.GetBonusActionStatic(entity.getProjectID(), entity.getShopID(), entity.getUserID(), entity.getBonusTime().toLocalDate(), BonusActionStatEnum.SHOP_USER_DAY, entity.getBonusAction());
                desc = MessageFormat.format("项目每商户【ID：{0}】每天每个人{1}上限:{2}次", entity.getShopID(), entity.getBonusAction().getDesc(), bonusLimitShop.getTotalTimesPerDay());
                if (!TimesLimitBus(bonusLimitShop.getTotalTimesPerDay(), entity, bonusActionStat, sbMessage, desc, listBonusType)) {
                    return false;
                }
                //endregion
            }
        }
        //endregion

        //region 项目每商户【ID：{0}】每月每个人{1}上限:{2}次
        if (entity.getBonusAction() == BonusActionEnum.COST && entity.getShopID() != 0L) {
            if (bonusLimitShop != null && entity.getBonus().compareTo(BigDecimal.ZERO) > -1) {
                BonusActionStatistics bonusActionStat = null;
                String desc = "";
                //region 项目商户每月每个人（次）
                bonusActionStat = bonusActionStatRepository.GetBonusActionStatic(entity.getProjectID(), entity.getShopID(), entity.getUserID(), myDataMonth, BonusActionStatEnum.SHOP_USER_MONTH, entity.getBonusAction());
                desc = MessageFormat.format("项目每商户【ID：{0}】每月每个人{1}上限:{2}次", entity.getShopID(), entity.getBonusAction().getDesc(), bonusLimitShop.getTotalTimesPerMonth());
                if (!TimesLimitBus(bonusLimitShop.getTotalTimesPerMonth(), entity, bonusActionStat, sbMessage, desc, listBonusType)) {
                    return false;
                }
                //endregion
            }
        }
        //endregion

        //region 项目每天个人{0}上限:{1}次-全部商户
        if (bonusLimit != null && entity.getBonus().compareTo(BigDecimal.ZERO) > -1) {
            BonusActionStatistics bonusActionStat = null;
            String desc = "";
            //region 项目每天每人(次)
            bonusActionStat = bonusActionStatRepository.GetBonusActionStatic(entity.getProjectID(), entity.getShopID(), entity.getUserID(), entity.getBonusTime().toLocalDate(), BonusActionStatEnum.PROJECT_USER_DAY, entity.getBonusAction());
            desc = MessageFormat.format("项目每天个人{0}上限:{1}次", (entity.getBonusAction() == BonusActionEnum.COST ? entity.getBonusAction().getDesc() + "全部商户" : entity.getBonusAction().getDesc()), bonusLimit.getTotalTimesPerDay());
            if (!TimesLimitBus(bonusLimit.getTotalTimesPerDay(), entity, bonusActionStat, sbMessage, desc, listBonusType)) {
                return false;
            }
            //endregion
        }
        //endregion

        //region 项目每月每个人{0}上限:{1}次-全部商户

        if (bonusLimit != null && entity.getBonus().compareTo(BigDecimal.ZERO) > -1) {
            BonusActionStatistics bonusActionStat = null;
            String desc = "";
            //region 项目每月每人(次)
            bonusActionStat = bonusActionStatRepository.GetBonusActionStatic(entity.getProjectID(), entity.getShopID(), entity.getUserID(), myDataMonth, BonusActionStatEnum.PROJECT_USER_MONTH, entity.getBonusAction());
            desc = MessageFormat.format("项目每月每个人{0}上限:{1}次", (entity.getBonusAction() == BonusActionEnum.COST ? entity.getBonusAction().getDesc() + "全部商户" : entity.getBonusAction().getDesc()), bonusLimit.getTotalTimesPerMonth());
            if (!TimesLimitBus(bonusLimit.getTotalTimesPerMonth(), entity, bonusActionStat, sbMessage, desc, listBonusType)) {
                return false;
            }
            //endregion
        }
        //endregion

        //region 项目每商户【ID：{0}】每天{1}上限:{2}次
        if (entity.getBonusAction() == BonusActionEnum.COST && entity.getShopID() != 0L) {
            if (bonusLimitShop != null && entity.getBonus().compareTo(BigDecimal.ZERO) > -1) {
                BonusActionStatistics bonusActionStat = null;
                String desc = "";
                //region 项目商户每天（次）
                bonusActionStat = bonusActionStatRepository.GetBonusActionStatic(entity.getProjectID(), entity.getShopID(), entity.getUserID(), entity.getBonusTime().toLocalDate(), BonusActionStatEnum.SHOP_DAY, entity.getBonusAction());
                desc = MessageFormat.format("项目每商户【ID：{0}】每天{1}上限:{2}次", entity.getShopID(), entity.getBonusAction().getDesc(), bonusLimitShop.getTotalTimesDay());
                if (!TimesLimitBus(bonusLimitShop.getTotalTimesDay(), entity, bonusActionStat, sbMessage, desc, listBonusType)) {
                    return false;
                }
                //endregion
            }
        }
        //endregion

        //region 项目每天{0}上限:{1}次-全部商户
        if (bonusLimit != null && entity.getBonus().compareTo(BigDecimal.ZERO) > -1) {
            BonusActionStatistics bonusActionStat = null;
            String desc = "";
            //region 项目每天(次)
            bonusActionStat = bonusActionStatRepository.GetBonusActionStatic(entity.getProjectID(), entity.getShopID(), entity.getUserID(), entity.getBonusTime().toLocalDate(), BonusActionStatEnum.PROJECT_DAY, entity.getBonusAction());
            desc = MessageFormat.format("项目每天{0}上限:{1}次", (entity.getBonusAction() == BonusActionEnum.COST ? entity.getBonusAction().getDesc() + "全部商户" : entity.getBonusAction().getDesc()), bonusLimit.getTotalTimesDay());
            if (!TimesLimitBus(bonusLimit.getTotalTimesDay(), entity, bonusActionStat, sbMessage, desc, listBonusType)) {
                return false;
            }
            //endregion
        }
        //endregion

        //region 商场每天全部数量上限（次）
        if (entity.getBonus().compareTo(BigDecimal.ZERO) > -1) {
            if (bonusLimitSum != null && bonusLimitSum.getTotalTimesDay() != null && bonusLimitSum.getTotalTimesDay().compareTo(0) > -1) {
                if (mallbah == null || mallbah.size() == 0) {
                    mallbah = bonusActionStatRepository.GetProjectDateStaticList(entity.getProjectID(), entity.getBonusTime());
                }
                if (mallbah != null && mallbah.size() > 0) {
                    var limitCount = mallbah.stream().mapToInt(t -> t.getStatCount()).sum();
                    limitCount += 1;
                    if (limitCount > bonusLimitSum.getTotalTimesDay()) {
                        sbMessage.append(MessageFormat.format("项目每天全部数量上限:{0}次", bonusLimitSum.getTotalTimesDay()));

                        listBonusType.add(new BigDecimal(2));
                        listBonusType.add(BigDecimal.ZERO);
                        //#region 积分超上线事件发布订阅
                        var desc = MessageFormat.format("项目每天全部数量上限:{0}次", bonusLimitSum.getTotalTimesDay()).toString();
                        BonusLimitMqSend(entity, BonusActionEnum.BONUS_SUM, Integer.toString(limitCount), bonusLimitSum.getTotalTimesDay().toString(), desc, 1, 1, 2, 1);
                        //#endregion
                        return false;
                    }
                }
            }

        }
        //endregion

        //region 项目每商户【ID：{0}】每天每个人{1}上限:{2}分
        if (entity.getBonusAction() == BonusActionEnum.COST && entity.getShopID() != 0L) {
            if (bonusLimitShop != null && entity.getBonus().compareTo(BigDecimal.ZERO) > -1) {
                BonusActionStatistics bonusActionStat = null;
                String desc = "";
                //region 项目商户每天每个人（分）
                bonusActionStat = bonusActionStatRepository.GetBonusActionStatic(entity.getProjectID(), entity.getShopID(), entity.getUserID(), entity.getBonusTime().toLocalDate(), BonusActionStatEnum.SHOP_USER_DAY, entity.getBonusAction());
                desc = MessageFormat.format("项目每商户【ID：{0}】每天每个人{1}上限:{2}分", entity.getShopID(), entity.getBonusAction().getDesc(), bonusLimitShop.getTotalBonusPerDay());
                if (!BonusLimitBus(bonusLimitShop.getTotalBonusPerDay(), entity, bonusActionStat, sbMessage, desc, listBonusType)) {
                    return false;
                }
                //endregion
            }
        }
        //endregion

        //region 项目每商户【ID：{0}】每月每个人{1}上限:{2}分
        if (entity.getBonusAction() == BonusActionEnum.COST && entity.getShopID() != 0L) {
            if (bonusLimitShop != null && entity.getBonus().compareTo(BigDecimal.ZERO) > -1) {
                BonusActionStatistics bonusActionStat = null;
                String desc = "";
                //region 项目商户每月每个人（分）
                bonusActionStat = bonusActionStatRepository.GetBonusActionStatic(entity.getProjectID(), entity.getShopID(), entity.getUserID(), myDataMonth, BonusActionStatEnum.SHOP_USER_MONTH, entity.getBonusAction());
                desc = MessageFormat.format("项目每商户【ID：{0}】每月每个人{1}上限:{2}分", entity.getShopID(), entity.getBonusAction().getDesc(), bonusLimitShop.getTotalBonusPerMonth());
                if (!BonusLimitBus(bonusLimitShop.getTotalBonusPerMonth(), entity, bonusActionStat, sbMessage, desc, listBonusType)) {
                    return false;
                }
                //endregion
            }
        }
        //endregion

        //region 项目每天每个人{0}上限:{1}分-全部商户
        if (bonusLimit != null && entity.getBonus().compareTo(BigDecimal.ZERO) > -1) {
            BonusActionStatistics bonusActionStat = null;
            String desc = "";
            //region 项目每天每个人(分)
            bonusActionStat = bonusActionStatRepository.GetBonusActionStatic(entity.getProjectID(), entity.getShopID(), entity.getUserID(), entity.getBonusTime().toLocalDate(), BonusActionStatEnum.PROJECT_USER_DAY, entity.getBonusAction());
            desc = MessageFormat.format("项目每天每个人{0}上限:{1}分", (entity.getBonusAction() == BonusActionEnum.COST ? entity.getBonusAction().getDesc() + "全部商户" : entity.getBonusAction().getDesc()), bonusLimit.getTotalBonusPerDay());
            if (!BonusLimitBus(bonusLimit.getTotalBonusPerDay(), entity, bonusActionStat, sbMessage, desc, listBonusType)) {
                return false;
            }
            //endregion

        }
        //endregion

        //region 项目每月每个人{0}上限:{1}分-全部商户
        if (bonusLimit != null && entity.getBonus().compareTo(BigDecimal.ZERO) > -1) {
            BonusActionStatistics bonusActionStat = null;
            String desc = "";
            //region 项目每月每个人(分)
            bonusActionStat = bonusActionStatRepository.GetBonusActionStatic(entity.getProjectID(), entity.getShopID(), entity.getUserID(), myDataMonth, BonusActionStatEnum.PROJECT_USER_MONTH, entity.getBonusAction());
            desc = MessageFormat.format("项目每月每个人{0}上限:{1}分", entity.getBonusAction().getDesc(), bonusLimit.getTotalBonusPerMonth());
            if (!BonusLimitBus(bonusLimit.getTotalBonusPerMonth(), entity, bonusActionStat, sbMessage, desc, listBonusType)) {
                return false;
            }
            //endregion
        }
        //endregion

        //region 项目每商户【ID：{0}】每天{1}上限:{2}分"
        if (entity.getBonusAction() == BonusActionEnum.COST && entity.getShopID() != 0L) {
            if (bonusLimitShop != null && entity.getBonus().compareTo(BigDecimal.ZERO) > -1) {
                BonusActionStatistics bonusActionStat = null;
                String desc = "";

                //region 项目商户每天（分）
                bonusActionStat = bonusActionStatRepository.GetBonusActionStatic(entity.getProjectID(), entity.getShopID(), entity.getUserID(), entity.getBonusTime().toLocalDate(), BonusActionStatEnum.SHOP_DAY, entity.getBonusAction());
                desc = MessageFormat.format("项目每商户【ID：{0}】每天{1}上限:{2}分", entity.getShopID(), entity.getBonusAction().getDesc(), bonusLimitShop.getTotalBonusDay());
                if (!BonusLimitBus(bonusLimitShop.getTotalBonusDay(), entity, bonusActionStat, sbMessage, desc, listBonusType)) {
                    return false;
                }
                //endregion
            }
        }
        //endregion

        //region 项目每天{0}上限:{1}分-全部商户
        if (bonusLimit != null && entity.getBonus().compareTo(BigDecimal.ZERO) > -1) {
            BonusActionStatistics bonusActionStat = null;
            String desc = "";

            //region 项目每天(分)
            bonusActionStat = bonusActionStatRepository.GetBonusActionStatic(entity.getProjectID(), entity.getShopID(), entity.getUserID(), entity.getBonusTime().toLocalDate(), BonusActionStatEnum.PROJECT_DAY, entity.getBonusAction());
            desc = MessageFormat.format("项目每天{0}上限:{1}分", (entity.getBonusAction() == BonusActionEnum.COST ? entity.getBonusAction().getDesc() + "全部商户" : entity.getBonusAction().getDesc()), bonusLimit.getTotalBonusDay());
            if (!BonusLimitBus(bonusLimit.getTotalBonusDay(), entity, bonusActionStat, sbMessage, desc, listBonusType)) {
                return false;
            }
            //endregion
        }
        //endregion

        //region 项目每天全部数量上限（分）
        if (entity.getBonus().compareTo(BigDecimal.ZERO) > -1) {
            if (bonusLimitSum != null && bonusLimitSum.getTotalBonusDay() != null && bonusLimitSum.getTotalBonusDay().compareTo(BigDecimal.ZERO) > -1) {
                mallbah = bonusActionStatRepository.GetProjectDateStaticList(entity.getProjectID(), entity.getBonusTime());
                if (mallbah != null && mallbah.size() > 0) {
                    BigDecimal bonusTotal = mallbah.stream().map(t -> t.getStatBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
                    bonusTotal = bonusTotal.add(entity.getBonus());
                    if (bonusLimitSum.getTotalBonusDay() != null && bonusTotal.compareTo(bonusLimitSum.getTotalBonusDay()) > -1) {
                        sbMessage.append(MessageFormat.format("项目每天全部数量上限:{0}分", bonusLimitSum.getTotalBonusDay()));

                        var myZCBonus = (bonusTotal.subtract(entity.getBonus()).compareTo(bonusLimitSum.getTotalBonusDay()) > -1) ? BigDecimal.ZERO : (bonusLimitSum.getTotalBonusDay().subtract((bonusTotal.subtract(entity.getBonus()))));
                        if (myZCBonus.compareTo(BigDecimal.ZERO) < 1) myZCBonus = BigDecimal.ZERO;
                        listBonusType.add(new BigDecimal(1));
                        listBonusType.add(myZCBonus);

                        //#region 积分超上线事件发布订阅
                        var desc = MessageFormat.format("项目每天全部数量上限:{0}分", bonusLimitSum.getTotalBonusDay()).toString();
                        BonusLimitMqSend(entity, BonusActionEnum.BONUS_SUM, entity.getBonus().toString(), bonusLimitSum.getTotalBonusDay().toString(), desc, 1, 1, 1, 1);
                        //#endregion
                        return false;
                    }
                } else if (bonusLimitSum.getTotalBonusDay() != null && entity.getBonus().compareTo(bonusLimitSum.getTotalBonusDay()) == 1) {
                    sbMessage.append(MessageFormat.format("项目每天全部数量上限:{0}分", bonusLimitSum.getTotalBonusDay()));

                    listBonusType.add(new BigDecimal(1));
                    listBonusType.add(bonusLimitSum.getTotalBonusDay());

                    //#region 积分超上线事件发布订阅
                    var desc = MessageFormat.format("项目每天全部数量上限:{0}分", bonusLimitSum.getTotalBonusDay()).toString();
                    BonusLimitMqSend(entity, BonusActionEnum.BONUS_SUM, entity.getBonus().toString(), bonusLimitSum.getTotalBonusDay().toString(), desc, 1, 1, 1, 1);
                    //#endregion
                    return false;
                }
            }
        }

        //endregion

        return true;
    }


    public boolean updateBonusHistoryLimit(long bonusPoolId, long groupID, long projectID, long userID, BonusActionEnum bac, BigDecimal bonus, LocalDateTime bonusTime, long shopID, boolean isReturn, boolean isReturnAll) {
        LocalDate time = bonusTime.toLocalDate();
        if (bonus.compareTo(BigDecimal.ZERO) < 1 && !isReturn) {
            return true;
        }
        LocalDate myDataMonth = LocalDate.parse(bonusTime.toLocalDate().format(monthOne));
        //#region 项目全部
        UpdateBonusActionStat(bonusPoolId, groupID, projectID, 0, 0, bonusTime.toLocalDate(), BonusActionStatEnum.PROJECT_ALL, bac, bonus, isReturnAll);
        //#region 项目上限
        //商场上限
        UpdateBonusActionStat(bonusPoolId, groupID, projectID, 0, 0, bonusTime.toLocalDate(), BonusActionStatEnum.PROJECT_DAY, bac, bonus, isReturnAll);
        //#endregion

        //#region 个人上限
        //个人上限
        UpdateBonusActionStat(bonusPoolId, groupID, projectID, 0, userID, bonusTime.toLocalDate(), BonusActionStatEnum.PROJECT_USER_DAY, bac, bonus, isReturnAll);

        //#endregion

        //#region 个人上限(月)

        //个人上限
        UpdateBonusActionStat(bonusPoolId, groupID, projectID, 0, userID, myDataMonth, BonusActionStatEnum.PROJECT_USER_MONTH, bac, bonus, isReturnAll);
        //#endregion

        if (bac == BonusActionEnum.COST && shopID != 0) {
            //#region 商户上限
            UpdateBonusActionStat(bonusPoolId, groupID, projectID, shopID, userID, bonusTime.toLocalDate(), BonusActionStatEnum.SHOP_DAY, bac, bonus, isReturnAll);
            //个人上限

            //#endregion

            //#region 商户每个人上限（天）

            //个人上限
            UpdateBonusActionStat(bonusPoolId, groupID, projectID, shopID, userID, bonusTime.toLocalDate(), BonusActionStatEnum.SHOP_USER_DAY, bac, bonus, isReturnAll);

            //#endregion

            //#region 商户每个人上限（月）

            //个人上限
            UpdateBonusActionStat(bonusPoolId, groupID, projectID, shopID, userID, myDataMonth, BonusActionStatEnum.SHOP_USER_MONTH, bac, bonus, isReturnAll);

            //#endregion
        }

        return true;
    }

    public boolean UpdateBonusHistoryLimitReturnBonus(long projectID, long userID, BonusActionEnum bac, BigDecimal bonus, LocalDateTime bonusTime, long shopID, Integer isLimitDeduct) {
        if (bonus.compareTo(BigDecimal.ZERO) > -1) {
            return true;
        }
        LocalDate myDataMonth = LocalDate.parse(bonusTime.toLocalDate().format(monthOne));
        //region 项目上限
        var bonusActionStatistics = bonusActionStatRepository.GetBonusActionStatic(projectID, shopID, userID, bonusTime.toLocalDate(), BonusActionStatEnum.PROJECT_DAY, bac);
        if (bonusActionStatistics != null) {
            if (isLimitDeduct == 1) {
                bonusActionStatRepository.incBonusAndIncCount(bonusActionStatistics.getId(), bonus, 0);
            } else {
                bonusActionStatRepository.incBonusAndIncCount(bonusActionStatistics.getId(), bonus, -1);
            }
        }
        //endregion

        //region 个人上限
        var userbah = bonusActionStatRepository.GetBonusActionStatic(projectID, shopID, userID, bonusTime.toLocalDate(), BonusActionStatEnum.PROJECT_USER_DAY, bac);
        if (userbah != null) {
            if (isLimitDeduct == 1) {
                bonusActionStatRepository.incBonusAndIncCount(bonusActionStatistics.getId(), bonus, 0);
            } else {
                bonusActionStatRepository.incBonusAndIncCount(bonusActionStatistics.getId(), bonus, -1);
            }
        }
        //endregion

        //region个人上限（月）
        var userbahMonth = bonusActionStatRepository.GetBonusActionStatic(projectID, shopID, userID, myDataMonth, BonusActionStatEnum.PROJECT_USER_MONTH, bac);
        if (userbahMonth != null) {
            if (isLimitDeduct == 1) {
                bonusActionStatRepository.incBonusAndIncCount(bonusActionStatistics.getId(), bonus, 0);
            } else {
                bonusActionStatRepository.incBonusAndIncCount(bonusActionStatistics.getId(), bonus, -1);
            }
        }
        //endregion
        if (bac == BonusActionEnum.COST && shopID != 0) {
            //region 商户上限
            var userbahShop = bonusActionStatRepository.GetBonusActionStatic(projectID, shopID, userID, bonusTime.toLocalDate(), BonusActionStatEnum.SHOP_DAY, bac);
            if (userbahShop != null) {
                if (isLimitDeduct == 1) {
                    bonusActionStatRepository.incBonusAndIncCount(bonusActionStatistics.getId(), bonus, 0);
                } else {
                    bonusActionStatRepository.incBonusAndIncCount(bonusActionStatistics.getId(), bonus, -1);
                }
            }
            //endregion

            //region 商户每个人上限（天）
            var userbahShopDay = bonusActionStatRepository.GetBonusActionStatic(projectID, shopID, userID, bonusTime.toLocalDate(), BonusActionStatEnum.SHOP_USER_DAY, bac);
            if (userbahShopDay != null) {
                if (isLimitDeduct == 1) {
                    bonusActionStatRepository.incBonusAndIncCount(bonusActionStatistics.getId(), bonus, 0);
                } else {
                    bonusActionStatRepository.incBonusAndIncCount(bonusActionStatistics.getId(), bonus, -1);
                }
            }
            //endregion

            //region 商户每个人上限（月）
            var userbahShopMonth = bonusActionStatRepository.GetBonusActionStatic(projectID, shopID, userID, myDataMonth, BonusActionStatEnum.SHOP_USER_MONTH, bac);
            if (userbahShopMonth != null) {
                if (isLimitDeduct == 1) {
                    bonusActionStatRepository.incBonusAndIncCount(bonusActionStatistics.getId(), bonus, 0);
                } else {
                    bonusActionStatRepository.incBonusAndIncCount(bonusActionStatistics.getId(), bonus, -1);
                }
            }

            //endregion
        }
        return true;
    }


    private void UpdateBonusActionStat(long bonusPoolId, long groupID, long projectID, long shopID, long userID, LocalDate bonusTime, BonusActionStatEnum bonusActionStatEnum, BonusActionEnum bac, BigDecimal bonus, boolean isReturnAll) {
        var bonusActionStatistics = bonusActionStatRepository.GetBonusActionStatic(projectID, shopID, userID, bonusTime, bonusActionStatEnum, bac);
        if (bonusActionStatistics != null) {
            bonusActionStatistics.setStatBonus(bonusActionStatistics.getStatBonus().add(bonus));
            //userbahMonth.LimitCount += 1;
            if (bonus.compareTo(BigDecimal.ZERO) > -1) {
                bonusActionStatRepository.updateBonusAndIncCount(bonusActionStatistics.getId(), bonusActionStatistics.getStatBonus(), 1);
            } else {
                if (isReturnAll) {
                    bonusActionStatRepository.updateBonusAndIncCount(bonusActionStatistics.getId(), bonusActionStatistics.getStatBonus(), -1);
                } else {
                    bonusActionStatRepository.updateBonusAndIncCount(bonusActionStatistics.getId(), bonusActionStatistics.getStatBonus(), 0);
                }
            }
        } else {
            bonusActionStatistics = new BonusActionStatistics();
            bonusActionStatistics.setStatBonus(bonus);
            bonusActionStatistics.setStatCount(1);
            bonusActionStatistics.setBonusAction(bac.getCode());
            bonusActionStatistics.setStatDate(bonusTime);
            bonusActionStatistics.setProjectId(projectID);
            bonusActionStatistics.setStatisticType(bonusActionStatEnum.getCode());
            bonusActionStatistics.setGroupId(groupID);
            bonusActionStatistics.setBonusPoolId(bonusPoolId);
            bonusActionStatistics.setUserId(userID);
            bonusActionStatistics.setShopId(shopID);
            bonusActionStatRepository.insert(bonusActionStatistics);
        }
    }

    /**
     * 积分相关逻辑判断
     */
    private boolean BonusLimitBus(BigDecimal totalBonus, BonusCenterEntity entity, BonusActionStatistics bonusActionStat, StringBuilder sbMessage, String desc, List<BigDecimal> listBonusType) {
        if (totalBonus != null && totalBonus.compareTo(BigDecimal.ZERO) > -1 && entity.getBonus().compareTo(BigDecimal.ZERO) == 1) {

            if (bonusActionStat != null) {
                bonusActionStat.setStatBonus(bonusActionStat.getStatBonus().add(entity.getBonus()));
                if (bonusActionStat.getStatBonus().compareTo(totalBonus) == 1) {
                    sbMessage.append(desc);//(MessageFormat.format("商场每天{0}上限:{1}分", (entity.getBonusAction() == BonusActionEnum.COST ? entity.getBonusAction().getDesc() + "全部商户" : entity.getBonusAction().getDesc()), totalBonus));
                    var myZCBonus = (bonusActionStat.getStatBonus().subtract(entity.getBonus())).compareTo(totalBonus) > -1 ? BigDecimal.ZERO : (totalBonus.subtract((bonusActionStat.getStatBonus().subtract(entity.getBonus()))));
                    if (myZCBonus.compareTo(BigDecimal.ZERO) < 1) {
                        myZCBonus = BigDecimal.ZERO;
                    }
                    listBonusType.add(BigDecimal.valueOf(1L));
                    listBonusType.add(myZCBonus);

                    //#region 积分超上线事件发布订阅
                    //var desc = MessageFormat.format("商场每天{0}上限:{1}分", (entity.getBonusAction() == BonusActionEnum.COST ? entity.getBonusAction().getDesc() + "全部商户" : entity.getBonusAction().getDesc()), totalBonus).toString();
                    BonusLimitMqSend(entity, entity.getBonusAction(), entity.getBonus().toString(), totalBonus.toString(), desc, 1, 1, 1, 1);
                    //#endregion
                    return false;
                }
            } else if (entity.getBonus().compareTo(totalBonus) == 1) {
                sbMessage.append(desc);//(MessageFormat.format("商场每天{0}上限:{1}分", (entity.getBonusAction() == BonusActionEnum.COST ? entity.getBonusAction().getDesc() + "全部商户" : entity.getBonusAction().getDesc()), totalBonus));

                listBonusType.add(BigDecimal.valueOf(1L));
                listBonusType.add(totalBonus);

                //#region 积分超上线事件发布订阅
                //var desc = MessageFormat.format("商场每天{0}上限:{1}分", (entity.getBonusAction() == BonusActionEnum.COST ? entity.getBonusAction().getDesc() + "全部商户" : entity.getBonusAction().getDesc()), totalBonus).toString();
                BonusLimitMqSend(entity, entity.getBonusAction(), entity.getBonus().toString(), totalBonus.toString(), desc, 1, 1, 1, 1);
                //#endregion
                return false;
            }
            return true;
        } else {
            return true;
        }
    }

    /**
     * 次数相关逻辑判断
     */
    private Boolean TimesLimitBus(Integer totalTimes, BonusCenterEntity entity, BonusActionStatistics bonusActionStat, StringBuilder sbMessage, String desc, List<BigDecimal> listBonusType) {
        if (totalTimes != null && totalTimes.compareTo(0) > -1) {
            if (bonusActionStat != null) {
                bonusActionStat.setStatCount(bonusActionStat.getStatCount() + 1);
                if (bonusActionStat.getStatCount() > totalTimes) {
                    sbMessage.append(desc);

                    listBonusType.add(BigDecimal.valueOf(2L));
                    listBonusType.add(BigDecimal.ZERO);
                    BonusLimitMqSend(entity, entity.getBonusAction(), Integer.toString(bonusActionStat.getStatCount()), totalTimes.toString(), desc, 1, 2, 2, 1);
                    return false;
                }
            } else if (1 > totalTimes) {
                sbMessage.append(desc);
                listBonusType.add(BigDecimal.valueOf(2L));
                listBonusType.add(BigDecimal.ZERO);

                //#region 积分超上线事件发布订阅
                BonusLimitMqSend(entity, entity.getBonusAction(), "1", totalTimes.toString(), desc, 1, 2, 2, 1);
                //#endregion
                return false;
            }
        }
        return true;
    }

    private void BonusLimitMqSend(BonusCenterEntity entity, BonusActionEnum bonusAction, String value, String ruleValue, String desc, int bonusLimitSceneType, int bonusLimitObjType, int bonusLimitActionType, int bonusLimitTimeType) {
        messageKeeperContext.getKeeper(MessageTypeEnum.BONUS_LIMIT_EVENT)
                .save(MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                        entity.getShopID(), entity.getBonus(), ruleValue, BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                        bonusLimitSceneType, bonusLimitObjType, bonusLimitActionType, bonusLimitTimeType, desc));
    }

    /**
     * 风控检查
     *
     * @param request
     * @return
     */
    public RiskCheckResult BasicRiskCheck(RiskCheckRequest request) {
        ResultVO<BizResult<RiskCheckResult>> riskCheckRes = crmRiskApi.riskCheck(request);
        return ResultVOUtil.getData(riskCheckRes);
    }


    //region 消费积分上限判断

    /**
     * 消费积分上限判断
     *
     * @return
     */
    public Tuple ConsBonusLimitCheck(BonusCenterEntity entity, Long memberPoolCardId, Shop shop, StringBuilder sbMessage, List<BonusLimitEvent> bonusLimitEvent_list, List<BigDecimal> listBonusType) {

        if (listBonusType == null) {
            listBonusType = new ArrayList<>();
        }
        if (bonusLimitEvent_list == null) {
            bonusLimitEvent_list = new ArrayList<>();
        }

        List<ConsBonusLimitRuleEntity> consBonusLimitRuleEntities = consBonusLimitRuleRepository.GetConsBonusLimitRuleList(entity.getProjectID(), memberPoolCardId, shop.getSubCommercialTypeId().longValue(), shop.getId());
        if (!CollectionUtils.isEmpty(consBonusLimitRuleEntities)) {
            LocalDate myDateDay = entity.getBonusTime().toLocalDate();
            LocalDate myDataMonth = LocalDate.parse(entity.getBonusTime().toLocalDate().format(monthOne));
            LocalDate myDataYear = LocalDate.parse(entity.getBonusTime().toLocalDate().format(yearOne));

            List<ConsBonusStatistics> consBonusStatistics = consBonusStatisticsRepository.GetConsBonusStatisticsList(entity.getUserID(), entity.getProjectID(), shop.getSubCommercialTypeId().longValue(), shop.getId(), myDataYear, myDataMonth, myDateDay);
            consBonusLimitRuleEntities = consBonusLimitRuleEntities.stream().sorted(Comparator.comparing(ConsBonusLimitRuleEntity::getRuleType).reversed()).collect(Collectors.toList());

            for (var rule : consBonusLimitRuleEntities) {
                //商户
                if (rule.getRuleType().equals(StatisticRuleTypeEnum.SHOP.getCode())) {

                    //region 每自然日，商户

                    var dayItem = consBonusStatistics.stream().filter(f -> f.getRuleType().equals(StatisticRuleTypeEnum.SHOP.getCode()) && f.getStatisticType().equals(StatisticTypeEnum.DAY.getCode()) &&
                            f.getStatDate().equals(myDateDay) && f.getBizId().equals(shop.getId())).findFirst().orElse(null);

                    //region 次数

                    //次数
                    if (rule.getFrequencyDayMax().compareTo(BigDecimal.ZERO) == 1) {
                        var myFrequencyDayMax = dayItem == null ? new BigDecimal(1) : dayItem.getStatCount().add(new BigDecimal(1));
                        //myFrequencyDayMax>rule.getFrequencyDayMax() 超上限
                        if (myFrequencyDayMax.compareTo(rule.getFrequencyDayMax()) == 1) {
                            sbMessage.append(MessageFormat.format("商户消费次数每天全部数量上限:{0}次", rule.getFrequencyDayMax()));
                            var desc = MessageFormat.format("商户消费次数每天全部数量上限:{0}次", rule.getFrequencyDayMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), new BigDecimal(1), rule.getFrequencyDayMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    2, 2, 2, 1, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);
                            listBonusType.add(BigDecimal.valueOf(0L));
                            listBonusType.add(BigDecimal.ZERO);
                            listBonusType.add(BigDecimal.ZERO);
                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }

                    //endregion

                    //region 金额
                    //金额
                    if (rule.getAmountDayMax().compareTo(BigDecimal.ZERO) == 1) {
                        var myAmountDayMax = dayItem == null ? entity.getCost() : dayItem.getStatAmount().add(entity.getCost());
                        //myAmountDayMax>rule.getAmountDayMax() 超上限
                        if (myAmountDayMax.compareTo(rule.getAmountDayMax()) == 1) {
                            sbMessage.append(MessageFormat.format("商户消费金额每天全部数量上限:{0}元", rule.getAmountDayMax()));
                            var desc = MessageFormat.format("商户消费金额每天全部数量上限:{0}元", rule.getAmountDayMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), entity.getCost(), rule.getAmountDayMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    2, 2, 3, 1, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);

                            var myDqSy = rule.getAmountDayMax().subtract(dayItem == null ? BigDecimal.ZERO : dayItem.getStatAmount());
                            listBonusType.add(BigDecimal.valueOf(2L));
                            listBonusType.add(BigDecimal.ZERO);
                            listBonusType.add(myDqSy.compareTo(BigDecimal.ZERO) == 1 ? myDqSy : BigDecimal.ZERO);

                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }
                    //endregion

                    //region 积分
                    //积分
                    if (rule.getBonusDayMax().compareTo(BigDecimal.ZERO) == 1) {
                        //var myBonusDayMax=rule.getBonusDayMax().add(entity.getBonus());
                        var myBonusDayMax = dayItem == null ? entity.getBonus() : dayItem.getStatBonus().add(entity.getBonus());
                        //myBonusDayMax>rule.getBonusDayMax() 超上限
                        if (myBonusDayMax.compareTo(rule.getBonusDayMax()) == 1) {
                            sbMessage.append(MessageFormat.format("商户消费积分每天全部数量上限:{0}分", rule.getBonusDayMax()));
                            var desc = MessageFormat.format("商户消费积分每天全部数量上限:{0}分", rule.getBonusDayMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), entity.getBonus(), rule.getBonusDayMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    2, 2, 1, 1, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);

                            var myDqSy = rule.getBonusDayMax().subtract(dayItem == null ? BigDecimal.ZERO : dayItem.getStatBonus());
                            listBonusType.add(BigDecimal.valueOf(1L));
                            listBonusType.add(myDqSy.compareTo(BigDecimal.ZERO) == 1 ? myDqSy : BigDecimal.ZERO);
                            listBonusType.add(BigDecimal.ZERO);

                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }
                    //endregion

                    //endregion

                    //region 每自然月，商户

                    var monthItem = consBonusStatistics.stream().filter(f -> f.getRuleType().equals(StatisticRuleTypeEnum.SHOP.getCode()) && f.getStatisticType().equals(StatisticTypeEnum.MONTH.getCode()) &&
                            f.getStatDate().equals(myDataMonth) && f.getBizId().equals(shop.getId())).findFirst().orElse(null);
                    //次数
                    if (rule.getFrequencyMonthMax().compareTo(BigDecimal.ZERO) == 1) {
                        var myFrequencyMonthMax = monthItem == null ? new BigDecimal(1) : monthItem.getStatCount().add(new BigDecimal(1));
                        //myFrequencyMonthMax>rule.getFrequencyMonthMax() 超上限
                        if (myFrequencyMonthMax.compareTo(rule.getFrequencyMonthMax()) == 1) {
                            sbMessage.append(MessageFormat.format("商户消费次数每月全部数量上限:{0}次", rule.getFrequencyMonthMax()));
                            var desc = MessageFormat.format("商户消费次数每月全部数量上限:{0}次", rule.getFrequencyMonthMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), entity.getBonus(), rule.getBonusDayMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    2, 2, 2, 2, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);
                            listBonusType.add(BigDecimal.valueOf(0L));
                            listBonusType.add(BigDecimal.ZERO);
                            listBonusType.add(BigDecimal.ZERO);
                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }
                    //金额
                    if (rule.getAmountMonthMax().compareTo(BigDecimal.ZERO) == 1) {
                        var myAmountMonthMax = monthItem == null ? entity.getCost() : monthItem.getStatAmount().add(entity.getCost());
                        //myAmountMonthMax>rule.getAmountMonthMax() 超上限
                        if (myAmountMonthMax.compareTo(rule.getAmountMonthMax()) == 1) {
                            sbMessage.append(MessageFormat.format("商户消费金额每月全部数量上限:{0}元", rule.getAmountMonthMax()));
                            var desc = MessageFormat.format("商户消费金额每月全部数量上限:{0}元", rule.getAmountMonthMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), entity.getBonus(), rule.getBonusDayMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    2, 2, 3, 2, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);

                            var myDqSy = rule.getAmountMonthMax().subtract(monthItem == null ? BigDecimal.ZERO : monthItem.getStatAmount());
                            listBonusType.add(BigDecimal.valueOf(2L));
                            listBonusType.add(BigDecimal.ZERO);
                            listBonusType.add(myDqSy.compareTo(BigDecimal.ZERO) == 1 ? myDqSy : BigDecimal.ZERO);

                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }
                    //积分
                    if (rule.getBonusMonthMax().compareTo(BigDecimal.ZERO) == 1) {
                        //var myBonusMonthMax=rule.getBonusMonthMax().add(entity.getBonus());
                        var myBonusMonthMax = monthItem == null ? entity.getBonus() : monthItem.getStatBonus().add(entity.getBonus());
                        //myBonusMonthMax>rule.getBonusMonthMax() 超上限
                        if (myBonusMonthMax.compareTo(rule.getBonusMonthMax()) == 1) {
                            sbMessage.append(MessageFormat.format("商户消费积分每月全部数量上限:{0}分", rule.getBonusMonthMax()));
                            var desc = MessageFormat.format("商户消费积分每月全部数量上限:{0}分", rule.getBonusMonthMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), entity.getBonus(), rule.getBonusDayMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    2, 2, 1, 2, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);

                            var myDqSy = rule.getBonusMonthMax().subtract(monthItem == null ? BigDecimal.ZERO : monthItem.getStatBonus());
                            listBonusType.add(BigDecimal.valueOf(1L));
                            listBonusType.add(myDqSy.compareTo(BigDecimal.ZERO) == 1 ? myDqSy : BigDecimal.ZERO);
                            listBonusType.add(BigDecimal.ZERO);
                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }

                    //endregion

                    //region 每自然年，商户
                    var yearItem = consBonusStatistics.stream().filter(f -> f.getRuleType().equals(StatisticRuleTypeEnum.SHOP.getCode()) && f.getStatisticType().equals(StatisticTypeEnum.YEAR.getCode()) &&
                            f.getStatDate().equals(myDataYear) && f.getBizId().equals(shop.getId())).findFirst().orElse(null);

                    //次数
                    if (rule.getFrequencyYearMax().compareTo(BigDecimal.ZERO) == 1) {
                        var myFrequencyYearMax = yearItem == null ? new BigDecimal(1) : yearItem.getStatCount().add(new BigDecimal(1));
                        //myFrequencyYearMax>rule.getFrequencyYearMax() 超上限
                        if (myFrequencyYearMax.compareTo(rule.getFrequencyYearMax()) == 1) {
                            sbMessage.append(MessageFormat.format("商户消费次数每年全部数量上限:{0}次", rule.getFrequencyYearMax()));
                            var desc = MessageFormat.format("商户消费次数每年全部数量上限:{0}次", rule.getFrequencyYearMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), entity.getBonus(), rule.getBonusDayMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    2, 2, 2, 3, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);
                            listBonusType.add(BigDecimal.valueOf(0L));
                            listBonusType.add(BigDecimal.ZERO);
                            listBonusType.add(BigDecimal.ZERO);
                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }
                    //金额
                    if (rule.getAmountYearMax().compareTo(BigDecimal.ZERO) == 1) {
                        var myAmountYearMax = yearItem == null ? entity.getCost() : yearItem.getStatAmount().add(entity.getCost());
                        //myAmountYearMax>rule.getAmountYearMax() 超上限
                        if (myAmountYearMax.compareTo(rule.getAmountYearMax()) == 1) {
                            sbMessage.append(MessageFormat.format("商户消费金额每年全部数量上限:{0}元", rule.getAmountYearMax()));
                            var desc = MessageFormat.format("商户消费金额每年全部数量上限:{0}元", rule.getAmountYearMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), entity.getBonus(), rule.getBonusDayMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    2, 2, 3, 3, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);

                            var myDqSy = rule.getAmountYearMax().subtract(yearItem == null ? BigDecimal.ZERO : yearItem.getStatAmount());
                            listBonusType.add(BigDecimal.valueOf(2L));
                            listBonusType.add(BigDecimal.ZERO);
                            listBonusType.add(myDqSy.compareTo(BigDecimal.ZERO) == 1 ? myDqSy : BigDecimal.ZERO);
                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }
                    //积分
                    if (rule.getBonusYearMax().compareTo(BigDecimal.ZERO) == 1) {
                        var myBonusYearMax = yearItem == null ? entity.getBonus() : yearItem.getStatBonus().add(entity.getBonus());
                        //myBonusYearMax>rule.getBonusYearMax() 超上限
                        if (myBonusYearMax.compareTo(rule.getBonusYearMax()) == 1) {
                            sbMessage.append(MessageFormat.format("商户消费积分每年全部数量上限:{0}分", rule.getBonusYearMax()));
                            var desc = MessageFormat.format("商户消费积分每年全部数量上限:{0}分", rule.getBonusYearMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), entity.getBonus(), rule.getBonusDayMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    2, 2, 1, 3, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);

                            var myDqSy = rule.getBonusYearMax().subtract(yearItem == null ? BigDecimal.ZERO : yearItem.getStatBonus());
                            listBonusType.add(BigDecimal.valueOf(1L));
                            listBonusType.add(myDqSy.compareTo(BigDecimal.ZERO) == 1 ? myDqSy : BigDecimal.ZERO);
                            listBonusType.add(BigDecimal.ZERO);

                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }

                    //endregion
                }
                //业态
                else if (rule.getRuleType().equals(StatisticRuleTypeEnum.CATEGORY.getCode())) {
                    //region 每自然日，业态

                    var dayItem = consBonusStatistics.stream().filter(f -> f.getRuleType().equals(StatisticRuleTypeEnum.CATEGORY.getCode()) && f.getStatisticType().equals(StatisticTypeEnum.DAY.getCode()) &&
                            f.getStatDate().equals(myDateDay) && f.getBizId().equals(shop.getSubCommercialTypeId().longValue())).findFirst().orElse(null);
                    //次数
                    if (rule.getFrequencyDayMax().compareTo(BigDecimal.ZERO) == 1) {
                        var myFrequencyDayMax = dayItem == null ? new BigDecimal(1) : dayItem.getStatCount().add(new BigDecimal(1));
                        //myFrequencyDayMax>rule.getFrequencyDayMax() 超上限
                        if (myFrequencyDayMax.compareTo(rule.getFrequencyDayMax()) == 1) {
                            sbMessage.append(MessageFormat.format("业态消费次数每天全部数量上限:{0}次", rule.getFrequencyDayMax()));
                            var desc = MessageFormat.format("业态消费次数每天全部数量上限:{0}次", rule.getFrequencyDayMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), new BigDecimal(1), rule.getFrequencyDayMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    3, 2, 2, 1, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);
                            listBonusType.add(BigDecimal.valueOf(0L));
                            listBonusType.add(BigDecimal.ZERO);
                            listBonusType.add(BigDecimal.ZERO);
                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }
                    //金额
                    if (rule.getAmountDayMax().compareTo(BigDecimal.ZERO) == 1) {
                        var myAmountDayMax = dayItem == null ? entity.getCost() : dayItem.getStatAmount().add(entity.getCost());
                        //myAmountDayMax>rule.getAmountDayMax() 超上限
                        if (myAmountDayMax.compareTo(rule.getAmountDayMax()) == 1) {
                            sbMessage.append(MessageFormat.format("业态消费金额每天全部数量上限:{0}元", rule.getAmountDayMax()));
                            var desc = MessageFormat.format("业态消费金额每天全部数量上限:{0}元", rule.getAmountDayMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), entity.getCost(), rule.getAmountDayMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    3, 2, 3, 1, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);

                            var myDqSy = rule.getAmountDayMax().subtract(dayItem == null ? BigDecimal.ZERO : dayItem.getStatAmount());
                            listBonusType.add(BigDecimal.valueOf(2L));
                            listBonusType.add(BigDecimal.ZERO);
                            listBonusType.add(myDqSy.compareTo(BigDecimal.ZERO) == 1 ? myDqSy : BigDecimal.ZERO);

                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }
                    //积分
                    if (rule.getBonusDayMax().compareTo(BigDecimal.ZERO) == 1) {
                        //var myBonusDayMax=rule.getBonusDayMax().add(entity.getBonus());
                        var myBonusDayMax = dayItem == null ? entity.getBonus() : dayItem.getStatBonus().add(entity.getBonus());
                        //myBonusDayMax>rule.getBonusDayMax() 超上限
                        if (myBonusDayMax.compareTo(rule.getBonusDayMax()) == 1) {
                            sbMessage.append(MessageFormat.format("业态消费积分每天全部数量上限:{0}分", rule.getBonusDayMax()));
                            var desc = MessageFormat.format("业态消费积分每天全部数量上限:{0}分", rule.getBonusDayMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), entity.getBonus(), rule.getBonusDayMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    3, 2, 1, 1, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);

                            var myDqSy = rule.getBonusDayMax().subtract(dayItem == null ? BigDecimal.ZERO : dayItem.getStatBonus());
                            listBonusType.add(BigDecimal.valueOf(1L));
                            listBonusType.add(myDqSy.compareTo(BigDecimal.ZERO) == 1 ? myDqSy : BigDecimal.ZERO);
                            listBonusType.add(BigDecimal.ZERO);
                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }

                    //endregion

                    //region 每自然月，业态
                    var monthItem = consBonusStatistics.stream().filter(f -> f.getRuleType().equals(StatisticRuleTypeEnum.CATEGORY.getCode()) && f.getStatisticType().equals(StatisticTypeEnum.MONTH.getCode()) &&
                            f.getStatDate().equals(myDataMonth) && f.getBizId().equals(shop.getSubCommercialTypeId().longValue())).findFirst().orElse(null);

                    //次数
                    if (rule.getFrequencyMonthMax().compareTo(BigDecimal.ZERO) == 1) {
                        var myFrequencyMonthMax = monthItem == null ? new BigDecimal(1) : monthItem.getStatCount().add(new BigDecimal(1));
                        //myFrequencyMonthMax>rule.getFrequencyMonthMax() 超上限
                        if (myFrequencyMonthMax.compareTo(rule.getFrequencyMonthMax()) == 1) {
                            sbMessage.append(MessageFormat.format("业态消费次数每月全部数量上限:{0}次", rule.getFrequencyMonthMax()));
                            var desc = MessageFormat.format("业态消费次数每月全部数量上限:{0}次", rule.getFrequencyMonthMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), new BigDecimal(1), rule.getFrequencyMonthMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    3, 2, 2, 2, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);
                            listBonusType.add(BigDecimal.valueOf(0L));
                            listBonusType.add(BigDecimal.ZERO);
                            listBonusType.add(BigDecimal.ZERO);
                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }
                    //金额
                    if (rule.getAmountMonthMax().compareTo(BigDecimal.ZERO) == 1) {
                        var myAmountMonthMax = monthItem == null ? entity.getCost() : monthItem.getStatAmount().add(entity.getCost());
                        //myAmountMonthMax>rule.getAmountMonthMax() 超上限
                        if (myAmountMonthMax.compareTo(rule.getAmountMonthMax()) == 1) {
                            sbMessage.append(MessageFormat.format("业态消费金额每月全部数量上限:{0}元", rule.getAmountMonthMax()));
                            var desc = MessageFormat.format("业态消费金额每月全部数量上限:{0}元", rule.getAmountMonthMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), entity.getCost(), rule.getAmountMonthMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    3, 2, 3, 2, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);

                            var myDqSy = rule.getAmountMonthMax().subtract(monthItem == null ? BigDecimal.ZERO : monthItem.getStatAmount());
                            listBonusType.add(BigDecimal.valueOf(2L));
                            listBonusType.add(BigDecimal.ZERO);
                            listBonusType.add(myDqSy.compareTo(BigDecimal.ZERO) == 1 ? myDqSy : BigDecimal.ZERO);

                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }
                    //积分
                    if (rule.getBonusMonthMax().compareTo(BigDecimal.ZERO) == 1) {
                        //var myBonusMonthMax=rule.getBonusMonthMax().add(entity.getBonus());
                        var myBonusMonthMax = monthItem == null ? entity.getBonus() : monthItem.getStatBonus().add(entity.getBonus());
                        //myBonusMonthMax>rule.getBonusMonthMax() 超上限
                        if (myBonusMonthMax.compareTo(rule.getBonusMonthMax()) == 1) {
                            sbMessage.append(MessageFormat.format("业态消费积每月全部数量上限:{0}分", rule.getBonusMonthMax()));
                            var desc = MessageFormat.format("业态消费积每月全部数量上限:{0}分", rule.getBonusMonthMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), entity.getBonus(), rule.getBonusMonthMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    3, 2, 1, 2, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);

                            var myDqSy = rule.getBonusMonthMax().subtract(monthItem == null ? BigDecimal.ZERO : monthItem.getStatBonus());
                            listBonusType.add(BigDecimal.valueOf(1L));
                            listBonusType.add(myDqSy.compareTo(BigDecimal.ZERO) == 1 ? myDqSy : BigDecimal.ZERO);
                            listBonusType.add(BigDecimal.ZERO);
                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }
                    //endregion

                    //region 每自然年，业态
                    var yearItem = consBonusStatistics.stream().filter(f -> f.getRuleType().equals(StatisticRuleTypeEnum.CATEGORY.getCode()) && f.getStatisticType().equals(StatisticTypeEnum.YEAR.getCode()) &&
                            f.getStatDate().equals(myDataYear) && f.getBizId().equals(shop.getSubCommercialTypeId().longValue())).findFirst().orElse(null);

                    //次数
                    if (rule.getFrequencyYearMax().compareTo(BigDecimal.ZERO) == 1) {
                        var myFrequencyYearMax = yearItem == null ? new BigDecimal(1) : yearItem.getStatCount().add(new BigDecimal(1));
                        //myFrequencyYearMax>rule.getFrequencyYearMax() 超上限
                        if (myFrequencyYearMax.compareTo(rule.getFrequencyYearMax()) == 1) {
                            sbMessage.append(MessageFormat.format("业态消费次数每年全部数量上限:{0}次", rule.getFrequencyYearMax()));
                            var desc = MessageFormat.format("业态消费次数每年全部数量上限:{0}次", rule.getFrequencyYearMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), new BigDecimal(1), rule.getFrequencyYearMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    3, 2, 2, 3, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);
                            listBonusType.add(BigDecimal.valueOf(0L));
                            listBonusType.add(BigDecimal.ZERO);
                            listBonusType.add(BigDecimal.ZERO);
                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }
                    //金额
                    if (rule.getAmountYearMax().compareTo(BigDecimal.ZERO) == 1) {
                        var myAmountYearMax = yearItem == null ? entity.getCost() : yearItem.getStatAmount().add(entity.getCost());
                        //myAmountYearMax>rule.getAmountYearMax() 超上限
                        if (myAmountYearMax.compareTo(rule.getAmountYearMax()) == 1) {
                            sbMessage.append(MessageFormat.format("业态消费金额每年全部数量上限:{0}元", rule.getAmountYearMax()));
                            var desc = MessageFormat.format("业态消费金额每年全部数量上限:{0}元", rule.getAmountYearMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), entity.getCost(), rule.getAmountYearMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    3, 2, 3, 3, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);

                            var myDqSy = rule.getAmountYearMax().subtract(yearItem == null ? BigDecimal.ZERO : yearItem.getStatAmount());
                            listBonusType.add(BigDecimal.valueOf(2L));
                            listBonusType.add(BigDecimal.ZERO);
                            listBonusType.add(myDqSy.compareTo(BigDecimal.ZERO) == 1 ? myDqSy : BigDecimal.ZERO);

                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }
                    //积分
                    if (rule.getBonusYearMax().compareTo(BigDecimal.ZERO) == 1) {
                        var myBonusYearMax = yearItem == null ? entity.getBonus() : yearItem.getStatBonus().add(entity.getBonus());
                        //myBonusYearMax>rule.getBonusYearMax() 超上限
                        if (myBonusYearMax.compareTo(rule.getBonusYearMax()) == 1) {
                            sbMessage.append(MessageFormat.format("业态消费积分每年全部数量上限:{0}分", rule.getBonusYearMax()));
                            var desc = MessageFormat.format("业态消费积分每年全部数量上限:{0}分", rule.getBonusYearMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), entity.getBonus(), rule.getBonusYearMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    3, 2, 1, 3, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);

                            var myDqSy = rule.getBonusYearMax().subtract(yearItem == null ? BigDecimal.ZERO : yearItem.getStatBonus());
                            listBonusType.add(BigDecimal.valueOf(1L));
                            listBonusType.add(myDqSy.compareTo(BigDecimal.ZERO) == 1 ? myDqSy : BigDecimal.ZERO);
                            listBonusType.add(BigDecimal.ZERO);
                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }

                    //endregion
                }
                //商场
                else if (rule.getRuleType().equals(StatisticRuleTypeEnum.PROJECT.getCode())) {

                    //region 每自然日，商场

                    var dayItem = consBonusStatistics.stream().filter(f -> f.getRuleType().equals(StatisticRuleTypeEnum.PROJECT.getCode()) && f.getStatisticType().equals(StatisticTypeEnum.DAY.getCode()) &&
                            f.getStatDate().equals(myDateDay) && f.getBizId().equals(entity.getProjectID())).findFirst().orElse(null);

                    //次数
                    if (rule.getFrequencyDayMax().compareTo(BigDecimal.ZERO) == 1) {
                        var myFrequencyDayMax = dayItem == null ? new BigDecimal(1) : dayItem.getStatCount().add(new BigDecimal(1));
                        //myFrequencyDayMax>rule.getFrequencyDayMax() 超上限
                        if (myFrequencyDayMax.compareTo(rule.getFrequencyDayMax()) == 1) {
                            sbMessage.append(MessageFormat.format("项目消费次数每天全部数量上限:{0}次", rule.getFrequencyDayMax()));
                            var desc = MessageFormat.format("项目消费次数每天全部数量上限:{0}次", rule.getFrequencyDayMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), new BigDecimal(1), rule.getFrequencyDayMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    1, 2, 2, 1, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);
                            listBonusType.add(BigDecimal.valueOf(0L));
                            listBonusType.add(BigDecimal.ZERO);
                            listBonusType.add(BigDecimal.ZERO);
                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }
                    //金额
                    if (rule.getAmountDayMax().compareTo(BigDecimal.ZERO) == 1) {
                        var myAmountDayMax = dayItem == null ? entity.getCost() : dayItem.getStatAmount().add(entity.getCost());
                        //myAmountDayMax>rule.getAmountDayMax() 超上限
                        if (myAmountDayMax.compareTo(rule.getAmountDayMax()) == 1) {
                            sbMessage.append(MessageFormat.format("项目消费金额每天全部数量上限:{0}元", rule.getAmountDayMax()));
                            var desc = MessageFormat.format("项目消费金额每天全部数量上限:{0}元", rule.getAmountDayMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), entity.getCost(), rule.getAmountDayMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    1, 2, 3, 1, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);

                            var myDqSy = rule.getAmountDayMax().subtract(dayItem == null ? BigDecimal.ZERO : dayItem.getStatAmount());
                            listBonusType.add(BigDecimal.valueOf(2L));
                            listBonusType.add(BigDecimal.ZERO);
                            listBonusType.add(myDqSy.compareTo(BigDecimal.ZERO) == 1 ? myDqSy : BigDecimal.ZERO);

                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }
                    //积分
                    if (rule.getBonusDayMax().compareTo(BigDecimal.ZERO) == 1) {
                        //var myBonusDayMax=rule.getBonusDayMax().add(entity.getBonus());
                        var myBonusDayMax = dayItem == null ? entity.getBonus() : dayItem.getStatBonus().add(entity.getBonus());
                        //myBonusDayMax>rule.getBonusDayMax() 超上限
                        if (myBonusDayMax.compareTo(rule.getBonusDayMax()) == 1) {
                            sbMessage.append(MessageFormat.format("项目消费积分每天全部数量上限:{0}分", rule.getBonusDayMax()));
                            var desc = MessageFormat.format("项目消费积分每天全部数量上限:{0}分", rule.getBonusDayMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), entity.getBonus(), rule.getBonusDayMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    1, 2, 1, 1, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);

                            var myDqSy = rule.getBonusDayMax().subtract(dayItem == null ? BigDecimal.ZERO : dayItem.getStatBonus());
                            listBonusType.add(BigDecimal.valueOf(1L));
                            listBonusType.add(myDqSy.compareTo(BigDecimal.ZERO) == 1 ? myDqSy : BigDecimal.ZERO);
                            listBonusType.add(BigDecimal.ZERO);

                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }

                    //endregion

                    //region 每自然月，商场
                    var monthItem = consBonusStatistics.stream().filter(f -> f.getRuleType().equals(StatisticRuleTypeEnum.PROJECT.getCode()) && f.getStatisticType().equals(StatisticTypeEnum.MONTH.getCode()) &&
                            f.getStatDate().equals(myDataMonth) && f.getBizId().equals(entity.getProjectID())).findFirst().orElse(null);
                    //次数
                    if (rule.getFrequencyMonthMax().compareTo(BigDecimal.ZERO) == 1) {
                        var myFrequencyMonthMax = monthItem == null ? new BigDecimal(1) : monthItem.getStatCount().add(new BigDecimal(1));
                        //myFrequencyMonthMax>rule.getFrequencyMonthMax() 超上限
                        if (myFrequencyMonthMax.compareTo(rule.getFrequencyMonthMax()) == 1) {
                            sbMessage.append(MessageFormat.format("项目消费次数每月全部数量上限:{0}次", rule.getFrequencyMonthMax()));
                            var desc = MessageFormat.format("项目消费次数每月全部数量上限:{0}次", rule.getFrequencyMonthMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), new BigDecimal(1), rule.getFrequencyMonthMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    1, 2, 2, 2, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);
                            listBonusType.add(BigDecimal.valueOf(0L));
                            listBonusType.add(BigDecimal.ZERO);
                            listBonusType.add(BigDecimal.ZERO);
                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }
                    //金额
                    if (rule.getAmountMonthMax().compareTo(BigDecimal.ZERO) == 1) {
                        var myAmountMonthMax = monthItem == null ? entity.getCost() : monthItem.getStatAmount().add(entity.getCost());
                        //myAmountMonthMax>rule.getAmountMonthMax() 超上限
                        if (myAmountMonthMax.compareTo(rule.getAmountMonthMax()) == 1) {
                            sbMessage.append(MessageFormat.format("项目消费金额每月全部数量上限:{0}元", rule.getAmountMonthMax()));
                            var desc = MessageFormat.format("项目消费金额每月全部数量上限:{0}元", rule.getAmountMonthMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), entity.getCost(), rule.getAmountMonthMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    1, 2, 3, 2, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);

                            var myDqSy = rule.getAmountMonthMax().subtract(monthItem == null ? BigDecimal.ZERO : monthItem.getStatAmount());
                            listBonusType.add(BigDecimal.valueOf(2L));
                            listBonusType.add(BigDecimal.ZERO);
                            listBonusType.add(myDqSy.compareTo(BigDecimal.ZERO) == 1 ? myDqSy : BigDecimal.ZERO);

                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }
                    //积分
                    if (rule.getBonusMonthMax().compareTo(BigDecimal.ZERO) == 1) {
                        //var myBonusMonthMax=rule.getBonusMonthMax().add(entity.getBonus());
                        var myBonusMonthMax = monthItem == null ? entity.getBonus() : monthItem.getStatBonus().add(entity.getBonus());
                        //myBonusMonthMax>rule.getBonusMonthMax() 超上限
                        if (myBonusMonthMax.compareTo(rule.getBonusMonthMax()) == 1) {
                            sbMessage.append(MessageFormat.format("项目消费积分每月全部数量上限:{0}分", rule.getBonusMonthMax()));
                            var desc = MessageFormat.format("项目消费积分每月全部数量上限:{0}分", rule.getBonusMonthMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), entity.getBonus(), rule.getBonusMonthMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    1, 2, 1, 2, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);

                            var myDqSy = rule.getBonusMonthMax().subtract(monthItem == null ? BigDecimal.ZERO : monthItem.getStatBonus());
                            listBonusType.add(BigDecimal.valueOf(1L));
                            listBonusType.add(myDqSy.compareTo(BigDecimal.ZERO) == 1 ? myDqSy : BigDecimal.ZERO);
                            listBonusType.add(BigDecimal.ZERO);

                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }

                    //endregion

                    //region 每自然年，商场
                    var yearItem = consBonusStatistics.stream().filter(f -> f.getRuleType().equals(StatisticRuleTypeEnum.PROJECT.getCode()) && f.getStatisticType().equals(StatisticTypeEnum.YEAR.getCode()) &&
                            f.getStatDate().equals(myDataYear) && f.getBizId().equals(entity.getProjectID())).findFirst().orElse(null);

                    //次数
                    if (rule.getFrequencyYearMax().compareTo(BigDecimal.ZERO) == 1) {
                        var myFrequencyYearMax = yearItem == null ? new BigDecimal(1) : yearItem.getStatCount().add(new BigDecimal(1));
                        //myFrequencyYearMax>rule.getFrequencyYearMax() 超上限
                        if (myFrequencyYearMax.compareTo(rule.getFrequencyYearMax()) == 1) {
                            sbMessage.append(MessageFormat.format("项目消费次数每年全部数量上限:{0}次", rule.getFrequencyYearMax()));
                            var desc = MessageFormat.format("项目消费次数每年全部数量上限:{0}次", rule.getFrequencyYearMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), new BigDecimal(1), rule.getFrequencyYearMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    1, 2, 2, 3, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);
                            listBonusType.add(BigDecimal.valueOf(0L));
                            listBonusType.add(BigDecimal.ZERO);
                            listBonusType.add(BigDecimal.ZERO);
                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }
                    //金额
                    if (rule.getAmountYearMax().compareTo(BigDecimal.ZERO) == 1) {
                        var myAmountYearMax = yearItem == null ? entity.getCost() : yearItem.getStatAmount().add(entity.getCost());
                        //myAmountYearMax>rule.getAmountYearMax() 超上限
                        if (myAmountYearMax.compareTo(rule.getAmountYearMax()) == 1) {
                            sbMessage.append(MessageFormat.format("项目消费金额每年全部数量上限:{0}元", rule.getAmountYearMax()));
                            var desc = MessageFormat.format("项目消费金额每年全部数量上限:{0}元", rule.getAmountYearMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), entity.getCost(), rule.getAmountYearMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    1, 2, 3, 3, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);

                            var myDqSy = rule.getAmountYearMax().subtract(yearItem == null ? BigDecimal.ZERO : yearItem.getStatAmount());
                            listBonusType.add(BigDecimal.valueOf(2L));
                            listBonusType.add(BigDecimal.ZERO);
                            listBonusType.add(myDqSy.compareTo(BigDecimal.ZERO) == 1 ? myDqSy : BigDecimal.ZERO);

                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }
                    //积分
                    if (rule.getBonusYearMax().compareTo(BigDecimal.ZERO) == 1) {
                        var myBonusYearMax = yearItem == null ? entity.getBonus() : yearItem.getStatBonus().add(entity.getBonus());
                        //myBonusYearMax>rule.getBonusYearMax() 超上限
                        if (myBonusYearMax.compareTo(rule.getBonusYearMax()) == 1) {
                            sbMessage.append(MessageFormat.format("项目消费积分每年全部数量上限:{0}分", rule.getBonusYearMax()));
                            var desc = MessageFormat.format("项目消费积分每年全部数量上限:{0}分", rule.getBonusYearMax()).toString();
                            var bonusLimitEvent = MessageBuilder.buildBonusLimitEvent(entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getRefId(),
                                    entity.getShopID(), entity.getBonus(), rule.getBonusYearMax().toString(), BonusActionEnum.BONUS_SUM, entity.getBonusAction(),
                                    1, 2, 1, 3, desc);
                            bonusLimitEvent_list.add(bonusLimitEvent);

                            var myDqSy = rule.getBonusYearMax().subtract(yearItem == null ? BigDecimal.ZERO : yearItem.getStatBonus());
                            listBonusType.add(BigDecimal.valueOf(1L));
                            listBonusType.add(myDqSy.compareTo(BigDecimal.ZERO) == 1 ? myDqSy : BigDecimal.ZERO);
                            listBonusType.add(BigDecimal.ZERO);
                            return new Tuple(false, rule.getBonusRiskSetting(), rule.getConsBonusLimitSetting());
                        }
                    }

                    //endregion
                }
            }
        }
        return new Tuple(true, 0, 0);
    }

    //endregion

    //region updateConsBonusLimit
    public boolean updateConsBonusLimit(Long groupId, Long bonusPoolId, Long projectId, Long userId, LocalDateTime bonusTime, BigDecimal bonus, BigDecimal amount, Shop shop) {
        if (shop == null) {
            return true;
        }
        if (bonus.compareTo(BigDecimal.ZERO) < 1 && amount.compareTo(BigDecimal.ZERO) < 1) {
            return true;
        }
        LocalDate myDateDay = bonusTime.toLocalDate();
        LocalDate myDataMonth = LocalDate.parse(bonusTime.toLocalDate().format(monthOne));
        LocalDate myDataYear = LocalDate.parse(bonusTime.toLocalDate().format(yearOne));
        //商场年月日
        consBonusStatisticsRepository.UpdateConsBonusStatistics(groupId, bonusPoolId, projectId, userId, projectId, myDateDay, StatisticTypeEnum.DAY, StatisticRuleTypeEnum.PROJECT, bonus, amount);
        consBonusStatisticsRepository.UpdateConsBonusStatistics(groupId, bonusPoolId, projectId, userId, projectId, myDataMonth, StatisticTypeEnum.MONTH, StatisticRuleTypeEnum.PROJECT, bonus, amount);
        consBonusStatisticsRepository.UpdateConsBonusStatistics(groupId, bonusPoolId, projectId, userId, projectId, myDataYear, StatisticTypeEnum.YEAR, StatisticRuleTypeEnum.PROJECT, bonus, amount);

        //业态年月日
        consBonusStatisticsRepository.UpdateConsBonusStatistics(groupId, bonusPoolId, projectId, userId, shop.getSubCommercialTypeId().longValue(), myDateDay, StatisticTypeEnum.DAY, StatisticRuleTypeEnum.CATEGORY, bonus, amount);
        consBonusStatisticsRepository.UpdateConsBonusStatistics(groupId, bonusPoolId, projectId, userId, shop.getSubCommercialTypeId().longValue(), myDataMonth, StatisticTypeEnum.MONTH, StatisticRuleTypeEnum.CATEGORY, bonus, amount);
        consBonusStatisticsRepository.UpdateConsBonusStatistics(groupId, bonusPoolId, projectId, userId, shop.getSubCommercialTypeId().longValue(), myDataYear, StatisticTypeEnum.YEAR, StatisticRuleTypeEnum.CATEGORY, bonus, amount);

        //商户年月日
        consBonusStatisticsRepository.UpdateConsBonusStatistics(groupId, bonusPoolId, projectId, userId, shop.getId(), myDateDay, StatisticTypeEnum.DAY, StatisticRuleTypeEnum.SHOP, bonus, amount);
        consBonusStatisticsRepository.UpdateConsBonusStatistics(groupId, bonusPoolId, projectId, userId, shop.getId(), myDataMonth, StatisticTypeEnum.MONTH, StatisticRuleTypeEnum.SHOP, bonus, amount);
        consBonusStatisticsRepository.UpdateConsBonusStatistics(groupId, bonusPoolId, projectId, userId, shop.getId(), myDataYear, StatisticTypeEnum.YEAR, StatisticRuleTypeEnum.SHOP, bonus, amount);
        return true;
    }
    //endregion

    //region updateConsBonusLimit_return
    public boolean updateConsBonusLimit_return(long projectID, long userID, BigDecimal bonus, BigDecimal amount, LocalDateTime bonusTime, Shop shop, boolean isReturnAll) {
        if (shop == null) {
            return true;
        }
        LocalDate myDateDay = bonusTime.toLocalDate();
        LocalDate myDataMonth = LocalDate.parse(bonusTime.toLocalDate().format(monthOne));
        LocalDate myDataYear = LocalDate.parse(bonusTime.toLocalDate().format(yearOne));
        BigDecimal count = new BigDecimal(0);
        if (isReturnAll) {
            count = new BigDecimal(-1);
        }
        //商场年月日
        consBonusStatisticsRepository.consBonusStatisticsInc2(projectID, userID, projectID, myDateDay, StatisticTypeEnum.DAY.getCode(), StatisticRuleTypeEnum.PROJECT.getCode(), bonus, amount, count);
        consBonusStatisticsRepository.consBonusStatisticsInc2(projectID, userID, projectID, myDataMonth, StatisticTypeEnum.MONTH.getCode(), StatisticRuleTypeEnum.PROJECT.getCode(), bonus, amount, count);
        consBonusStatisticsRepository.consBonusStatisticsInc2(projectID, userID, projectID, myDataYear, StatisticTypeEnum.YEAR.getCode(), StatisticRuleTypeEnum.PROJECT.getCode(), bonus, amount, count);


        //业态年月日
        consBonusStatisticsRepository.consBonusStatisticsInc2(projectID, userID, shop.getSubCommercialTypeId().longValue(), myDateDay, StatisticTypeEnum.DAY.getCode(), StatisticRuleTypeEnum.CATEGORY.getCode(), bonus, amount, count);
        consBonusStatisticsRepository.consBonusStatisticsInc2(projectID, userID, shop.getSubCommercialTypeId().longValue(), myDataMonth, StatisticTypeEnum.MONTH.getCode(), StatisticRuleTypeEnum.CATEGORY.getCode(), bonus, amount, count);
        consBonusStatisticsRepository.consBonusStatisticsInc2(projectID, userID, shop.getSubCommercialTypeId().longValue(), myDataYear, StatisticTypeEnum.YEAR.getCode(), StatisticRuleTypeEnum.CATEGORY.getCode(), bonus, amount, count);

        //商户年月日
        consBonusStatisticsRepository.consBonusStatisticsInc2(projectID, userID, shop.getId(), myDateDay, StatisticTypeEnum.DAY.getCode(), StatisticRuleTypeEnum.SHOP.getCode(), bonus, amount, count);
        consBonusStatisticsRepository.consBonusStatisticsInc2(projectID, userID, shop.getId(), myDataMonth, StatisticTypeEnum.MONTH.getCode(), StatisticRuleTypeEnum.SHOP.getCode(), bonus, amount, count);
        consBonusStatisticsRepository.consBonusStatisticsInc2(projectID, userID, shop.getId(), myDataYear, StatisticTypeEnum.YEAR.getCode(), StatisticRuleTypeEnum.SHOP.getCode(), bonus, amount, count);
        return false;
    }
    //endregion
}
