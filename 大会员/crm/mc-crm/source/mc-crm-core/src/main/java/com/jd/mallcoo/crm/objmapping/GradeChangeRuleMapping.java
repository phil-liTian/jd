package com.jd.mallcoo.crm.objmapping;

import com.jd.mallcoo.crm.contract.response.dto.GradeChangeRuleDTO;
import com.jd.mallcoo.crm.contract.response.dto.GradeConditionDTO;
import com.jd.mallcoo.crm.domain.GradeChangeRuleEntity;
import com.jd.mallcoo.crm.domain.GradeConditionShopEntity;
import com.jd.mallcoo.crm.enums.DeGradeTimeConditionEnum;
import com.jd.mallcoo.crm.enums.GradeTypeEnum;
import com.jd.mallcoo.crm.enums.GradeYearConditionEnum;
import com.jd.mallcoo.crm.pojo.GradeCondition;
import com.jd.mallcoo.crm.pojo.GradeConditionShop;
import com.jd.mallcoo.crm.pojo.MemberCardConfig;
import com.jd.mallcoo.crm.repository.GradeConditionShopRepository;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;


/**
 * @author zzc
 */
public class GradeChangeRuleMapping {

    public static GradeChangeRuleDTO toDTO(GradeChangeRuleEntity rule, long projectId,
                                           MemberCardConfig currentCard, MemberCardConfig targetCard, int version, GradeConditionShopRepository gradeConditionShopRepository) {
        GradeChangeRuleDTO dto = new GradeChangeRuleDTO();
        dto.setCurrentMemberCardConfigId(rule.getCurrentMccId());
        dto.setGradeType(rule.getGradeType());
        dto.setProjectId(projectId);
        dto.setPositionMemberCardConfigId(rule.getPositionMccId());
        dto.setConditionType(rule.getConditionType());
        if (currentCard != null) {
            dto.setCurrentMemberCardConfigTitle(currentCard.getTitle());
        }
        if (targetCard != null) {
            dto.setPositionMemberCardConfigTitle(targetCard.getTitle());
            dto.setPositionCardLevel(targetCard.getCardLevel());
        }

        //List<GradeConditionDTO> gradeConditions = GradeConditionMapping.INSTANCE.toDTO(rule.getGradeConditions());
        if (version == 1) {
            List<GradeConditionDTO> gradeConditions = GradeChangeRuleMapping.toGradeConditionDTOList(rule.getGradeConditions(), rule.getGradeType());
            dto.setGradeConditionList(gradeConditions);
        } else {
            List<GradeConditionDTO> gradeConditions = GradeChangeRuleMapping.toGradeConditionDTOListV2(rule, projectId, rule.getGradeConditions(), rule.getGradeType(), gradeConditionShopRepository);
            dto.setGradeConditionList(gradeConditions);
        }
        return dto;
    }

    public static List<GradeConditionDTO> toGradeConditionDTOList(List<GradeCondition> list, int gradeType) {
        List<GradeConditionDTO> gradeConditionDTOList = new ArrayList<>();
        if (!CollectionUtils.isEmpty(list)) {
            for (GradeCondition t : list) {

                if (gradeType == GradeTypeEnum.DEGRADE.getCode() && t.getDegradeTimeCondition() == DeGradeTimeConditionEnum.CURRENTTOTALYEAR.getCode()) {
                    int myGradeTimeYearCondition = t.getGradetimeYearCondition();
                    if (myGradeTimeYearCondition == GradeYearConditionEnum.CUSTOM_YEAR.getCode()) {
                        if (t.getCustomNumber() == 1) {
                            myGradeTimeYearCondition = GradeYearConditionEnum.ONE_YEAR.getCode();
                        } else if (t.getCustomNumber() == 2) {
                            myGradeTimeYearCondition = GradeYearConditionEnum.TWO_YEAR.getCode();
                        } else if (t.getCustomNumber() == 3) {
                            myGradeTimeYearCondition = GradeYearConditionEnum.THREE_YEAR.getCode();
                        } else if (t.getCustomNumber() == 4) {
                            myGradeTimeYearCondition = GradeYearConditionEnum.FOUR_YEAR.getCode();
                        } else if (t.getCustomNumber() == 5) {
                            myGradeTimeYearCondition = GradeYearConditionEnum.FIVE_YEAR.getCode();
                        }
                    } else if (myGradeTimeYearCondition == GradeYearConditionEnum.CUSTOM_MONTH.getCode()) {
                        if (t.getCustomNumber() == 3) {
                            myGradeTimeYearCondition = GradeYearConditionEnum.THREE_MONTH.getCode();
                        } else if (t.getCustomNumber() == 6) {
                            myGradeTimeYearCondition = GradeYearConditionEnum.SIX_MONTH.getCode();
                        } else if (t.getCustomNumber() == 9) {
                            myGradeTimeYearCondition = GradeYearConditionEnum.NINE_MONTH.getCode();
                        }
                    }
                    if (myGradeTimeYearCondition != GradeYearConditionEnum.CUSTOM_MONTH.getCode() &&
                            myGradeTimeYearCondition != GradeYearConditionEnum.CUSTOM_YEAR.getCode() &&
                            myGradeTimeYearCondition != GradeYearConditionEnum.CUSTOM_DAY.getCode()) {
                        GradeConditionDTO dto = new GradeConditionDTO();
                        dto.setDeGradeTimeCondition(t.getDegradeTimeCondition());
                        dto.setUpGradeTimeCondition(t.getUpgradeTimeCondition());
                        dto.setDeGradeCondition(t.getDegradeCondition());
                        dto.setUpGradeCondition(t.getUpgradeCondition());
                        dto.setConditionValue(t.getConditionValue());
                        dto.setGradeTimeYearCondition(myGradeTimeYearCondition);
                        dto.setCurrentConditionValue(new BigDecimal("0"));
                        dto.setConditionSumValue(new BigDecimal("0"));
                        dto.setProgressRate(0.0D);
                        gradeConditionDTOList.add(dto);

                    }
                } else {
                    GradeConditionDTO dto = new GradeConditionDTO();
                    dto.setDeGradeTimeCondition(t.getDegradeTimeCondition());
                    dto.setUpGradeTimeCondition(t.getUpgradeTimeCondition());
                    dto.setDeGradeCondition(t.getDegradeCondition());
                    dto.setUpGradeCondition(t.getUpgradeCondition());
                    dto.setConditionValue(t.getConditionValue());
                    dto.setGradeTimeYearCondition(t.getGradetimeYearCondition());
                    dto.setCurrentConditionValue(new BigDecimal("0"));
                    dto.setConditionSumValue(new BigDecimal("0"));
                    dto.setProgressRate(0.0D);
                    gradeConditionDTOList.add(dto);
                }
            }
        }
        return gradeConditionDTOList;
    }

    public static List<GradeConditionDTO> toGradeConditionDTOListV2(GradeChangeRuleEntity rule, Long projectId, List<GradeCondition> list, int gradeType, GradeConditionShopRepository gradeConditionShopRepository) {
        List<GradeConditionDTO> gradeConditionDTOList = new ArrayList<>();
        List<Boolean> listNotProjectId = new ArrayList<>();
        List<Boolean> listProjectId_ShopId = new ArrayList<>();
        if (!CollectionUtils.isEmpty(list)) {
            for (GradeCondition t : list) {
                //List<GradeConditionShopEntity> gradeConditionShops = gradeConditionShopRepository.GradeConditionShopList2(t.getId());
                List<GradeConditionShop> gradeConditionShops = gradeConditionShopRepository.GetGradeConditionShopList(t.getId());
                if (gradeType == GradeTypeEnum.DEGRADE.getCode() && t.getDegradeTimeCondition() == DeGradeTimeConditionEnum.CURRENTTOTALYEAR.getCode()) {
                    int myGradeTimeYearCondition = t.getGradetimeYearCondition();
                    int myCustomNumber = t.getCustomNumber() == null ? 0 : t.getCustomNumber();
                    if (myGradeTimeYearCondition >= 1 && myGradeTimeYearCondition <= 5) {
                        myCustomNumber = myGradeTimeYearCondition;
                        myGradeTimeYearCondition = GradeYearConditionEnum.CUSTOM_YEAR.getCode();
                    } else if (myGradeTimeYearCondition == GradeYearConditionEnum.THREE_MONTH.getCode()) {
                        myCustomNumber = 3;
                        myGradeTimeYearCondition = GradeYearConditionEnum.CUSTOM_MONTH.getCode();
                    } else if (myGradeTimeYearCondition == GradeYearConditionEnum.SIX_MONTH.getCode()) {
                        myCustomNumber = 6;
                        myGradeTimeYearCondition = GradeYearConditionEnum.CUSTOM_MONTH.getCode();
                    } else if (myGradeTimeYearCondition == GradeYearConditionEnum.NINE_MONTH.getCode()) {
                        myCustomNumber = 9;
                        myGradeTimeYearCondition = GradeYearConditionEnum.CUSTOM_MONTH.getCode();
                    }

                    GradeConditionDTO dto = new GradeConditionDTO();
                    dto.setDeGradeTimeCondition(t.getDegradeTimeCondition());
                    dto.setUpGradeTimeCondition(t.getUpgradeTimeCondition());
                    dto.setDeGradeCondition(t.getDegradeCondition());
                    dto.setUpGradeCondition(t.getUpgradeCondition());
                    dto.setConditionValue(t.getConditionValue());
                    dto.setGradeTimeYearCondition(myGradeTimeYearCondition);
                    dto.setCurrentConditionValue(new BigDecimal("0"));
                    dto.setConditionSumValue(new BigDecimal("0"));
                    dto.setProgressRate(0.0D);
                    dto.setCustomNumber(myCustomNumber);
                    List<Long> shopIds1 = new ArrayList<>();
                    if (!CollectionUtils.isEmpty(gradeConditionShops)) {
                        shopIds1 = gradeConditionShops.stream().map(m -> m.getShopId()).distinct().collect(Collectors.toList());
                    }
                    dto.setShopIds(shopIds1);
                    gradeConditionDTOList.add(dto);

                } else {
                    GradeConditionDTO dto = new GradeConditionDTO();
                    dto.setDeGradeTimeCondition(t.getDegradeTimeCondition());
                    dto.setUpGradeTimeCondition(t.getUpgradeTimeCondition());
                    dto.setDeGradeCondition(t.getDegradeCondition());
                    dto.setUpGradeCondition(t.getUpgradeCondition());
                    dto.setConditionValue(t.getConditionValue());
                    dto.setGradeTimeYearCondition(t.getGradetimeYearCondition());
                    dto.setCurrentConditionValue(new BigDecimal("0"));
                    dto.setConditionSumValue(new BigDecimal("0"));
                    dto.setProgressRate(0.0D);
                    dto.setCustomNumber(t.getCustomNumber());
                    List<Long> shopIds1 = new ArrayList<>();

                    List<Long> shopIds = new ArrayList<>();
                    List<Long> noshopIds = new ArrayList<>();
                    List<Long> projectIds = new ArrayList<>();
                    List<Long> notProjectIds = new ArrayList<>();
                    if (!CollectionUtils.isEmpty(gradeConditionShops)) {
                        if (gradeType == GradeTypeEnum.DEGRADE.getCode()) {
                            shopIds1 = gradeConditionShops.stream().map(m -> m.getShopId()).distinct().collect(Collectors.toList());
                            dto.setShopIds(shopIds1);
                            gradeConditionDTOList.add(dto);
                        } else {
                            shopIds1 = gradeConditionShops.stream().map(m -> m.getShopId()).distinct().collect(Collectors.toList());

                            shopIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() > 0 && f.getProjectId().longValue() == 0 && f.getStatisticsType().intValue() == 1).map(m -> m.getShopId()).distinct().collect(Collectors.toList());
                            noshopIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() > 0 && f.getProjectId().longValue() == 0 && f.getStatisticsType().intValue() == 2).map(m -> m.getShopId()).distinct().collect(Collectors.toList());
                            projectIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() == 0 && f.getProjectId().longValue() > 0 && f.getStatisticsType().intValue() == 1).map(m -> m.getProjectId()).distinct().collect(Collectors.toList());
                            notProjectIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() == 0 && f.getProjectId().longValue() > 0 && f.getStatisticsType().intValue() == 2).map(m -> m.getProjectId()).distinct().collect(Collectors.toList());

                            boolean isupjs_notproject = true;
                            if (!CollectionUtils.isEmpty(notProjectIds)) {
                                if (notProjectIds.contains(projectId)) {
                                    isupjs_notproject = false;
                                }
                            }
                            listNotProjectId.add(isupjs_notproject);

                            boolean isupjs_shop_project = true;
                            if (!CollectionUtils.isEmpty(shopIds) || !CollectionUtils.isEmpty(projectIds)) {
                                isupjs_shop_project = false;
                                if (!CollectionUtils.isEmpty(shopIds)) {
                                    var gradeConditionShops0 = gradeConditionShopRepository.GradeConditionShopList(t.getId());
                                    var gradeConditionShops2 = gradeConditionShops0.stream().filter(f -> f.getProjectId().equals(projectId)).collect(Collectors.toList());
                                    if (!CollectionUtils.isEmpty(gradeConditionShops2)) {
                                        isupjs_shop_project = true;
                                    }
                                }
                                if (!CollectionUtils.isEmpty(projectIds)) {
                                    if (projectIds.contains(projectId)) {
                                        isupjs_shop_project = true;
                                    }
                                }
                            }
                            listProjectId_ShopId.add(isupjs_shop_project);
                            if (list.size() == 1 || (list.size() > 1 && rule.getConditionType() == 1)) {
                                if (!isupjs_notproject) {
                                    continue;
                                }
                                if (!isupjs_shop_project) {
                                    continue;
                                }
                            }


//                            List<GradeConditionShopEntity> gradeConditionShops2 = gradeConditionShops.stream().filter(f -> f.getProjectId().equals(projectId)).collect(Collectors.toList());
//                            if (CollectionUtils.isEmpty(gradeConditionShops2)) {
//
//                            } else {
//                                shopIds1 = gradeConditionShops2.stream().map(m -> m.getShopId()).distinct().collect(Collectors.toList());
//                                dto.setShopIds(shopIds1);
//                                gradeConditionDTOList.add(dto);
//                            }
                        }
                        dto.setShopIds(shopIds1);
                        gradeConditionDTOList.add(dto);
                    } else {
                        listNotProjectId.add(true);
                        listProjectId_ShopId.add(true);
                        dto.setShopIds(shopIds1);
                        gradeConditionDTOList.add(dto);
                    }
                }
            }
        }
        if (gradeType == GradeTypeEnum.DEGRADE.getCode()) {
            return gradeConditionDTOList;
        } else {
            if (list.size() > 1 && rule.getConditionType() == 2) {
                if (!listNotProjectId.contains(true)) {
                    return new ArrayList<>();
                }
                if (!listProjectId_ShopId.contains(true)) {
                    return new ArrayList<>();
                }
            }
            return gradeConditionDTOList;
        }
    }
}
