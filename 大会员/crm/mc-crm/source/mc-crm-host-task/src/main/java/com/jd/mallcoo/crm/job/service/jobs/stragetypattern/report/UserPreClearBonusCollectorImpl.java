package com.jd.mallcoo.crm.job.service.jobs.stragetypattern.report;

import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.crm.domain.UserBonusUserInfoEntity;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.repository.*;
import com.jd.mallcoo.framework.utils.JsonUtil;
import io.netty.util.internal.StringUtil;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;
import org.springframework.util.CollectionUtils;

import java.math.BigDecimal;
import java.math.BigInteger;
import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

@Component("ReportDataCollector-4")
public class UserPreClearBonusCollectorImpl implements ReportDataCollector {

    //region 仓储
    private static final Logger LOGGER = LoggerFactory.getLogger(UserPreClearBonusCollectorImpl.class);

    @Autowired
    private UserPreClearBonusCollectorImpl self;

    @Autowired
    private ProjectRepository projectRepository;

    @Autowired
    private ActiveProduceBonusRepository activeProduceBonusRepository;

    @Autowired
    private ProjectExpireBonusRepository projectExpireBonusRepository;

    @Autowired
    private BonusRepository bonusRepository;

    @Autowired
    private UserPreClearBonusCollectRepository userPreClearBonusCollectRepository;

    @Autowired
    private MemberRepository memberRepository;
    //endregion

    /**
     * 集团下的项目列表
     */
    private List<Project> projects = new ArrayList<>();

    private Project myProject = null;

    //region collectData
    @Override
    public void collectData(CrmReportFormsExport export) {
        if (!validParam(export)) {
            LOGGER.error("CrmReportFormsExport 参数错误，group_id或bonus_pool_id或project_id错误。错误数据：" + JsonUtil.serialize(export));
            return;
        }

        initProjects(export.getBonusPoolId());
        self.generateDataList(export);
    }
    //endregion

    //region generateDataList
    private void generateDataList(CrmReportFormsExport export) {
        long minId =bonusRepository.minId(export.getBonusPoolId()); //bonusRepository.getMinid(export.getGroupId(), export.getBonusPoolId());
        if (minId > 0) {
            minId = minId - 1;
        }
        long maxId =bonusRepository.maxId(export.getBonusPoolId()); //bonusRepository.getMaxId(export.getGroupId(), export.getBonusPoolId());
        if (maxId == 0) {
            return;
        }
        Map<Long, UserPreClearBonusCollect> dicUserPreClearBonusCollect = new LinkedHashMap<>();
        while (true) {
            List<UserBonusUserInfoEntity> list = bonusRepository.selectUserPreClearBonusList(minId, (minId + 500), export.getGroupId(), export.getBonusPoolId());
            if (!CollectionUtils.isEmpty(list)) {
                Map<String, Member> dicMember = new LinkedHashMap<>();

                queryMemberToDicMember(export, list, dicMember);

                for (var user : list) {
                    dicUserPreClearBonusCollect = basicExpireBonusAdd(export, dicUserPreClearBonusCollect, dicMember, user);

                    dicUserPreClearBonusCollect = activeProduceClearBonusAdd(export, dicUserPreClearBonusCollect, dicMember, user);

                }
            }
            minId = minId + 500;
            if (minId > maxId) {
                break;
            }
        }
        if (dicUserPreClearBonusCollect.size() > 0) {
            var saveList = dicUserPreClearBonusCollect.values();
            userPreClearBonusCollectRepository.saveBatch(saveList);
            dicUserPreClearBonusCollect = new LinkedHashMap<>();
        }
    }
    //endregion

    //region basicExpireBonusAdd

    private Map<Long, UserPreClearBonusCollect> basicExpireBonusAdd(CrmReportFormsExport export, Map<Long, UserPreClearBonusCollect> dicUserPreClearBonusCollect, Map<String, Member> dicMember, UserBonusUserInfoEntity user) {
        List<ProjectExpireBonus> projectExList = projectExpireBonusRepository.getBonusPoolIdMemberIdList(export.getBonusPoolId(), user.getUserId());
        if (!CollectionUtils.isEmpty(projectExList)) {

            for (var pEx : projectExList) {
                if (dicUserPreClearBonusCollect.containsKey(pEx.getUserId())) {
                    UserPreClearBonusCollect userPreClearBonusCollect = dicUserPreClearBonusCollect.get(pEx.getUserId());
                    List<Long> projecList = toListLong(userPreClearBonusCollect.getClearSourceProjectIds());

                    if (pEx.getProjectId().equals(export.getProjectId())) {
                        userPreClearBonusCollect.setProjectTotalBonus(userPreClearBonusCollect.getProjectTotalBonus().add(pEx.getSurplusBonus()));
                        if (pEx.getExpireTime() != null && (pEx.getExpireTime().isBefore(export.getEndTime()) || pEx.getExpireTime().equals(export.getEndTime()))) {
                            userPreClearBonusCollect.setProjectClearBonus(userPreClearBonusCollect.getProjectClearBonus().add(pEx.getSurplusBonus()));
                        }
                    }

                    if (pEx.getExpireTime() != null && (pEx.getExpireTime().isBefore(export.getEndTime()) || pEx.getExpireTime().equals(export.getEndTime()))) {
                        userPreClearBonusCollect.setBonusPoolClearBonus(userPreClearBonusCollect.getBonusPoolClearBonus().add(pEx.getSurplusBonus()));
                        projecList.add(pEx.getProjectId());
                    }
                    userPreClearBonusCollect.setBonusPoolTotalBonus(userPreClearBonusCollect.getBonusPoolTotalBonus().add(pEx.getSurplusBonus()));
                    userPreClearBonusCollect.setClearSourceProjectIds(toJson(projecList.stream().distinct().collect(Collectors.toList())));
                    dicUserPreClearBonusCollect.remove(pEx.getUserId());
                    dicUserPreClearBonusCollect.put(pEx.getUserId(), userPreClearBonusCollect);

                } else {
                    UserPreClearBonusCollect userPreClearBonusCollect = new UserPreClearBonusCollect();
                    userPreClearBonusCollect.setReportId(export.getId());
                    userPreClearBonusCollect.setGroupId(export.getGroupId());
                    userPreClearBonusCollect.setUserName(user.getUserName());
                    userPreClearBonusCollect.setUserId(user.getUserId());
                    userPreClearBonusCollect.setMobile(user.getMobile());
                    userPreClearBonusCollect.setBonusPoolTotalBonus(pEx.getSurplusBonus());
                    if (pEx.getProjectId().equals(export.getProjectId())) {
                        userPreClearBonusCollect.setProjectTotalBonus(pEx.getSurplusBonus());
                        if (pEx.getExpireTime() != null && (pEx.getExpireTime().isBefore(export.getEndTime()) || pEx.getExpireTime().equals(export.getEndTime()))) {
                            userPreClearBonusCollect.setProjectClearBonus(pEx.getSurplusBonus());
                        } else {
                            userPreClearBonusCollect.setProjectClearBonus(new BigDecimal(BigInteger.ZERO));
                        }

                    } else {
                        userPreClearBonusCollect.setProjectTotalBonus(new BigDecimal(BigInteger.ZERO));
                        userPreClearBonusCollect.setProjectClearBonus(new BigDecimal(BigInteger.ZERO));
                    }
                    List<Long> projecList = new ArrayList<>();
                    if (pEx.getExpireTime() != null && (pEx.getExpireTime().isBefore(export.getEndTime()) || pEx.getExpireTime().equals(export.getEndTime()))) {
                        userPreClearBonusCollect.setBonusPoolClearBonus(pEx.getSurplusBonus());
                        projecList.add(pEx.getProjectId());
                    } else {
                        userPreClearBonusCollect.setBonusPoolClearBonus(new BigDecimal(BigInteger.ZERO));
                    }
                    userPreClearBonusCollect.setClearSourceProjectIds(toJson(projecList));

                    //region 填充Member信息
                    Member member = getMember(pEx.getUserId(), dicMember);
                    userPreClearBonusCollect.setMemberPoolId(export.getMemberPoolId());
                    if (member != null) {
                        userPreClearBonusCollect.setSourceProjectId(member.getProjectId());
                        userPreClearBonusCollect.setMemberCardConfigId(member.getMemberCardConfigId());
                    } else {
                        userPreClearBonusCollect.setSourceProjectId(0L);
                        userPreClearBonusCollect.setMemberCardConfigId(0L);
                    }
                    //endregion

                    dicUserPreClearBonusCollect.put(pEx.getUserId(), userPreClearBonusCollect);
                }

                if (dicUserPreClearBonusCollect.size() >= 200) {
                    var saveList = dicUserPreClearBonusCollect.values();
                    userPreClearBonusCollectRepository.saveBatch(saveList);
                    dicUserPreClearBonusCollect = new LinkedHashMap<>();
                }
            }
        }
        return dicUserPreClearBonusCollect;
    }

    //endregion

    //region activeProduceClearBonusAdd

    private Map<Long, UserPreClearBonusCollect> activeProduceClearBonusAdd(CrmReportFormsExport export, Map<Long, UserPreClearBonusCollect> dicUserPreClearBonusCollect, Map<String, Member> dicMember, UserBonusUserInfoEntity user) {
        List<ActiveProduceBonus> activeProduceBonusList =activeProduceBonusRepository.getBonusPoolIdMemberIdList(export.getBonusPoolId(), user.getUserId());

        if (!CollectionUtils.isEmpty(activeProduceBonusList)) {
            for (var pEx : activeProduceBonusList) {
                if (dicUserPreClearBonusCollect.containsKey(pEx.getUserId())) {
                    UserPreClearBonusCollect userPreClearBonusCollect = dicUserPreClearBonusCollect.get(pEx.getUserId());
                    List<Long> projecList = toListLong(userPreClearBonusCollect.getClearSourceProjectIds());

                    if (pEx.getProjectId().equals(export.getProjectId())) {
                        userPreClearBonusCollect.setProjectTotalBonus(userPreClearBonusCollect.getProjectTotalBonus().add(pEx.getSurplusBonus()));
                        if (pEx.getExpireTime() != null && (pEx.getExpireTime().isBefore(export.getEndTime()) || pEx.getExpireTime().equals(export.getEndTime()))) {
                            userPreClearBonusCollect.setProjectClearBonus(userPreClearBonusCollect.getProjectClearBonus().add(pEx.getSurplusBonus()));
                        }
                    }

                    if (pEx.getExpireTime() != null && (pEx.getExpireTime().isBefore(export.getEndTime()) || pEx.getExpireTime().equals(export.getEndTime()))) {
                        userPreClearBonusCollect.setBonusPoolClearBonus(userPreClearBonusCollect.getBonusPoolClearBonus().add(pEx.getSurplusBonus()));
                        projecList.add(pEx.getProjectId());
                    }
                    userPreClearBonusCollect.setBonusPoolTotalBonus(userPreClearBonusCollect.getBonusPoolTotalBonus().add(pEx.getSurplusBonus()));
                    userPreClearBonusCollect.setClearSourceProjectIds(toJson(projecList.stream().distinct().collect(Collectors.toList())));
                    dicUserPreClearBonusCollect.remove(pEx.getUserId());
                    dicUserPreClearBonusCollect.put(pEx.getUserId(), userPreClearBonusCollect);

                } else {
                    UserPreClearBonusCollect userPreClearBonusCollect = new UserPreClearBonusCollect();
                    userPreClearBonusCollect.setReportId(export.getId());
                    userPreClearBonusCollect.setGroupId(export.getGroupId());
                    userPreClearBonusCollect.setUserName(user.getUserName());
                    userPreClearBonusCollect.setUserId(user.getUserId());
                    userPreClearBonusCollect.setMobile(user.getMobile());
                    userPreClearBonusCollect.setBonusPoolTotalBonus(pEx.getSurplusBonus());
                    if (pEx.getProjectId().equals(export.getProjectId())) {
                        userPreClearBonusCollect.setProjectTotalBonus(pEx.getSurplusBonus());
                        if (pEx.getExpireTime() != null && (pEx.getExpireTime().isBefore(export.getEndTime()) || pEx.getExpireTime().equals(export.getEndTime()))) {
                            userPreClearBonusCollect.setProjectClearBonus(pEx.getSurplusBonus());
                        } else {
                            userPreClearBonusCollect.setProjectClearBonus(new BigDecimal(BigInteger.ZERO));
                        }

                    } else {
                        userPreClearBonusCollect.setProjectTotalBonus(new BigDecimal(BigInteger.ZERO));
                        userPreClearBonusCollect.setProjectClearBonus(new BigDecimal(BigInteger.ZERO));
                    }
                    List<Long> projecList = new ArrayList<>();
                    if (pEx.getExpireTime() != null && (pEx.getExpireTime().isBefore(export.getEndTime()) || pEx.getExpireTime().equals(export.getEndTime()))) {
                        userPreClearBonusCollect.setBonusPoolClearBonus(pEx.getSurplusBonus());
                        projecList.add(pEx.getProjectId());
                    } else {
                        userPreClearBonusCollect.setBonusPoolClearBonus(new BigDecimal(BigInteger.ZERO));
                    }
                    userPreClearBonusCollect.setClearSourceProjectIds(toJson(projecList));

                    //region 填充Member信息
                    Member member = getMember(pEx.getUserId(), dicMember);
                    userPreClearBonusCollect.setMemberPoolId(export.getMemberPoolId());
                    if (member != null) {
                        userPreClearBonusCollect.setSourceProjectId(member.getProjectId());
                        userPreClearBonusCollect.setMemberCardConfigId(member.getMemberCardConfigId());
                    } else {
                        userPreClearBonusCollect.setSourceProjectId(0L);
                        userPreClearBonusCollect.setMemberCardConfigId(0L);
                    }
                    //endregion

                    dicUserPreClearBonusCollect.put(pEx.getUserId(), userPreClearBonusCollect);
                }

                if (dicUserPreClearBonusCollect.size() >= 200) {
                    var saveList = dicUserPreClearBonusCollect.values();
                    userPreClearBonusCollectRepository.saveBatch(saveList);
                    dicUserPreClearBonusCollect = new LinkedHashMap<>();
                }
            }
        }
        return dicUserPreClearBonusCollect;
    }

    //endregion

    //region queryMemberToDicMember
    private void queryMemberToDicMember(CrmReportFormsExport export, List<UserBonusUserInfoEntity> list, Map<String, Member> dicMember) {
        List<Long> userIds = list.stream().map(m -> m.getUserId()).distinct().collect(Collectors.toList());
        List<Member> memberList = memberRepository.getMemberList(export.getMemberPoolId(), userIds);
        if (!CollectionUtils.isEmpty(memberList)) {
            for (Member member : memberList) {
                String memberKey = member.getUserId() + "_" + member.getBizStatus();
                if (!dicMember.containsKey(memberKey)) {
                    dicMember.put(memberKey, member);
                }
            }
        }
    }
    //endregion

    //region toJson
    private String toJson(List<Long> projectIds) {
        if (CollectionUtils.isEmpty(projectIds)) {
            return "[]";
        }
        String strjosn = JSON.toJSONString(projectIds); //JsonUtil.serialize(listtest);
        return strjosn;
    }
    //endregion

    //region toListLong
    private List<Long> toListLong(String strJosn) {
        if (StringUtil.isNullOrEmpty(strJosn)) {
            return new ArrayList<>();
        }
        try {
            return JSON.parseArray(strJosn, Long.class);
        } catch (Exception ex) {
            return new ArrayList<>();
        }
    }
    //endregion

    //region getMember
    private Member getMember(Long userId, Map<String, Member> dicMember) {
        if (userId == null || userId <= 0) {
            return null;
        }
        String key = userId + "_" + BizStatusEnum.NORMAL.getCode();
        if (dicMember.containsKey(key)) {
            return dicMember.get(key);
        }
        key = userId + "_" + BizStatusEnum.FREEZED.getCode();
        if (dicMember.containsKey(key)) {
            return dicMember.get(key);
        }
        return null;
    }
    //endregion

    //region validParam

    private boolean validParam(CrmReportFormsExport export) {
        if (export.getGroupId() == null || export.getGroupId() == 0) {
            return false;
        }

        if (export.getBonusPoolId() == null || export.getBonusPoolId() == 0) {
            return false;
        }

        if (export.getProjectId() == null || export.getProjectId() == 0) {
            return false;
        }

        myProject = projectRepository.getMallById(export.getProjectId());
        if (myProject == null) {
            return false;
        }

        return true;
    }

    //endregion

    //region initProjects

    private void initProjects(Long bonusPoolId) {
        if (bonusPoolId == null || bonusPoolId == 0) {
            return;
        }

        List<Project> list = projectRepository.getProjectList(bonusPoolId);
        projects = list.stream()
                .filter(t -> !t.getBizStatus().equals(BizStatusEnum.DELETED.getCode()))
                .collect(Collectors.toList());
    }

    //endregion

}
