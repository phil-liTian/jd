package com.jd.mallcoo.crm.objmapping;

import java.math.BigDecimal;

import com.google.common.collect.Lists;

import java.time.LocalDateTime;

import com.jd.mallcoo.crm.domain.*;
import com.jd.mallcoo.crm.pojo.GradeConditionShop;
import com.jd.mallcoo.crm.repository.GradeConditionShopRepository;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

public class GradeChangeRuleDeEntityMapping {
    public static List<GradeChangeRuleDeEntity> toGradeChangeRuleDeEntity(List<GradeChangeRuleEntity> list, GradeConditionShopRepository gradeConditionShopRepository) {
        List<GradeChangeRuleDeEntity> list1 = new ArrayList<>();
        if (CollectionUtils.isEmpty(list)) {
            return list1;
        }
        for (GradeChangeRuleEntity obj : list) {
            GradeChangeRuleDeEntity obj1 = new GradeChangeRuleDeEntity();
            //obj1.setGradeConditions(Lists.newArrayList());
            obj1.setId(obj.getId());
            obj1.setGroupId(obj.getGroupId());
            obj1.setMemberPoolId(obj.getMemberPoolId());
            obj1.setGradeType(obj.getGradeType());
            obj1.setCurrentMccId(obj.getCurrentMccId());
            obj1.setPositionMccId(obj.getPositionMccId());
            obj1.setCreaterId(obj.getCreaterId());
            obj1.setCreater(obj.getCreater());
            obj1.setCreateTime(obj.getCreateTime());
            obj1.setUpdaterId(obj.getUpdaterId());
            obj1.setUpdater(obj.getUpdater());
            obj1.setUpdateTime(obj.getUpdateTime());
            obj1.setBizStatus(obj.getBizStatus());
            obj1.setIsDelete(obj.getIsDelete());
            obj1.setConditionType(obj.getConditionType());
            List<GradeConditionDeEntity> gradeConditions = new ArrayList<>();
            if (!CollectionUtils.isEmpty(obj.getGradeConditions())) {
                for (var gc : obj.getGradeConditions()) {
                    List<GradeConditionShop> gradeConditionShops = gradeConditionShopRepository.GetGradeConditionShopList(gc.getId());
                    GradeConditionDeEntity objnode1 = GradeConditionMapping.INSTANCE.toGradeConditionDeEntity(gc); //new GradeConditionDeEntity();
                    //objnode1.setShopIds(Lists.newArrayList());
//                    objnode1.setId(gc.getId());
//                    objnode1.setGroupId(gc.getGroupId());
//                    objnode1.setMemberPoolId(gc.getMemberPoolId());
//                    objnode1.setGradeChangeRuleId(gc.getGradeChangeRuleId());
//                    objnode1.setDegradeTimeCondition(gc.getDegradeTimeCondition());
//                    objnode1.setUpgradeTimeCondition(gc.getUpgradeTimeCondition());
//                    objnode1.setDegradeCondition(gc.getDegradeCondition());
//                    objnode1.setUpgradeCondition(gc.getUpgradeCondition());
//                    objnode1.setConditionValue(gc.getConditionValue());
//                    objnode1.setGradetimeYearCondition(gc.getGradetimeYearCondition());
//                    objnode1.setCreaterId(gc.getCreaterId());
//                    objnode1.setCreater(gc.getCreater());
//                    objnode1.setCreateTime(gc.getCreateTime());
//                    objnode1.setUpdaterId(gc.getUpdaterId());
//                    objnode1.setUpdater(gc.getUpdater());
//                    objnode1.setUpdateTime(gc.getUpdateTime());
//                    objnode1.setBizStatus(gc.getBizStatus());
//                    objnode1.setIsDelete(gc.getIsDelete());
                    List<Long> shopIds = new ArrayList<>();
                    List<Long> noshopIds = new ArrayList<>();
                    List<Long> projectIds = new ArrayList<>();
                    List<Long> notProjectIds = new ArrayList<>();
                    if (!CollectionUtils.isEmpty(gradeConditionShops)) {
                        shopIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() > 0 && f.getProjectId().longValue() == 0 && f.getStatisticsType().intValue() == 1).map(m -> m.getShopId()).distinct().collect(Collectors.toList());
                        noshopIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() > 0 && f.getProjectId().longValue() == 0 && f.getStatisticsType().intValue() == 2).map(m -> m.getShopId()).distinct().collect(Collectors.toList());
                        projectIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() == 0 && f.getProjectId().longValue() > 0 && f.getStatisticsType().intValue() == 1).map(m -> m.getProjectId()).distinct().collect(Collectors.toList());
                        notProjectIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() == 0 && f.getProjectId().longValue() > 0 && f.getStatisticsType().intValue() == 2).map(m -> m.getProjectId()).distinct().collect(Collectors.toList());
                    }
                    objnode1.setShopIds(shopIds);
                    objnode1.setNotShopIds(noshopIds);
                    objnode1.setProjectIds(projectIds);
                    objnode1.setNotProjectIds(notProjectIds);
                    gradeConditions.add(objnode1);
                }
            }
            obj1.setGradeConditions(gradeConditions);
            list1.add(obj1);
        }
        return list1;
    }

    public static List<GradeChangeRuleUPEntity> ToGradeChangeRuleUPEntity(List<GradeChangeRuleEntity> gradechangerulelist, GradeConditionShopRepository gradeConditionShopRepository) {

        List<GradeChangeRuleUPEntity> sortList = new ArrayList<>();
        //region sortList(赋值)
        if (!CollectionUtils.isEmpty(gradechangerulelist)) {
            for (var gr : gradechangerulelist) {

                if (!CollectionUtils.isEmpty(gr.getGradeConditions())) {
                    if (gr.getConditionType() == 2 && gr.getGradeConditions().size() > 1) {
                        List<GradeConditionUPEntity> gradeConditions = new ArrayList<>();
                        GradeChangeRuleUPEntity sortItem = new GradeChangeRuleUPEntity();
                        for (var gc : gr.getGradeConditions()) {
                            List<GradeConditionShop> gradeConditionShops = gradeConditionShopRepository.GetGradeConditionShopList(gc.getId());
                            sortItem.setRuleId(gr.getId());
                            sortItem.setCurrentMccId(gr.getCurrentMccId());
                            sortItem.setPositionMccId(gr.getPositionMccId());
                            sortItem.setCurrentCardLevel(0);
                            sortItem.setPositionCardLevel(0);

                            List<Long> shopIds = new ArrayList<>();
                            List<Long> noshopIds = new ArrayList<>();
                            List<Long> projectIds = new ArrayList<>();
                            List<Long> notProjectIds = new ArrayList<>();
                            if (!CollectionUtils.isEmpty(gradeConditionShops)) {
                                shopIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() > 0 && f.getProjectId().longValue() == 0 && f.getStatisticsType().intValue() == 1).map(m -> m.getShopId()).distinct().collect(Collectors.toList());
                                noshopIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() > 0 && f.getProjectId().longValue() == 0 && f.getStatisticsType().intValue() == 2).map(m -> m.getShopId()).distinct().collect(Collectors.toList());
                                projectIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() == 0 && f.getProjectId().longValue() > 0 && f.getStatisticsType().intValue() == 1).map(m -> m.getProjectId()).distinct().collect(Collectors.toList());
                                notProjectIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() == 0 && f.getProjectId().longValue() > 0 && f.getStatisticsType().intValue() == 2).map(m -> m.getProjectId()).distinct().collect(Collectors.toList());
                            }
                            var myGc = GradeConditionMapping.INSTANCE.toGradeConditionUPEntity(gc);
                            myGc.setShopIds(shopIds);
                            myGc.setNotShopIds(noshopIds);
                            myGc.setProjectIds(projectIds);
                            myGc.setNotProjectIds(notProjectIds);
                            gradeConditions.add(myGc);
                        }
                        sortItem.setGradeConditions(gradeConditions);
                        sortList.add(sortItem);
                    } else {
                        for (var gc : gr.getGradeConditions()) {
                            List<GradeConditionUPEntity> gradeConditions = new ArrayList<>();
                            GradeChangeRuleUPEntity sortItem = new GradeChangeRuleUPEntity();
                            List<GradeConditionShop> gradeConditionShops = gradeConditionShopRepository.GetGradeConditionShopList(gc.getId());
                            sortItem.setRuleId(gr.getId());
                            sortItem.setCurrentMccId(gr.getCurrentMccId());
                            sortItem.setPositionMccId(gr.getPositionMccId());
                            sortItem.setCurrentCardLevel(0);
                            sortItem.setPositionCardLevel(0);
                            List<Long> shopIds = new ArrayList<>();
                            List<Long> noshopIds = new ArrayList<>();
                            List<Long> projectIds = new ArrayList<>();
                            List<Long> notProjectIds = new ArrayList<>();
                            if (!CollectionUtils.isEmpty(gradeConditionShops)) {
                                shopIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() > 0 && f.getProjectId().longValue() == 0 && f.getStatisticsType().intValue() == 1).map(m -> m.getShopId()).distinct().collect(Collectors.toList());
                                noshopIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() > 0 && f.getProjectId().longValue() == 0 && f.getStatisticsType().intValue() == 2).map(m -> m.getShopId()).distinct().collect(Collectors.toList());
                                projectIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() == 0 && f.getProjectId().longValue() > 0 && f.getStatisticsType().intValue() == 1).map(m -> m.getProjectId()).distinct().collect(Collectors.toList());
                                notProjectIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() == 0 && f.getProjectId().longValue() > 0 && f.getStatisticsType().intValue() == 2).map(m -> m.getProjectId()).distinct().collect(Collectors.toList());
                            }

                            var myGc = GradeConditionMapping.INSTANCE.toGradeConditionUPEntity(gc);
                            myGc.setShopIds(shopIds);
                            myGc.setNotShopIds(noshopIds);
                            myGc.setProjectIds(projectIds);
                            myGc.setNotProjectIds(notProjectIds);
                            gradeConditions.add(myGc);
                            sortItem.setGradeConditions(gradeConditions);
                            sortList.add(sortItem);
                        }
                    }
                }
            }
        }
        //endregion
        return sortList;
    }
}
