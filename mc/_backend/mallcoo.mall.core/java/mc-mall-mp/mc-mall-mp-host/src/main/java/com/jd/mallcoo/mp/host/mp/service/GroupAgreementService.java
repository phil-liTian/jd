package com.jd.mallcoo.mp.host.mp.service;

import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.contract.dto.CustomAgreementViewModel;
import com.jd.mallcoo.mp.mp.contract.dto.GroupAgreementConfirmViewModel;
import com.jd.mallcoo.mp.mp.contract.response.agreement.GroupPrivacyAgreementAuthHistoryDTO;
import com.jd.mallcoo.mp.mp.contract.response.agreement.GroupUserAgreementMapper;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.GroupCustomAgreementRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.GroupPrivacyAgreementAuthHistoryRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.GroupUserAgreementConfigRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.GroupUserAgreementConfirmationRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.GroupUserAgreementRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.UserAgreementConfigRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.host.mp.contract.request.groupagreement.DoUserAgreementSaveRequest;
import com.jd.mallcoo.mp.pojo.entity.agreement.GroupCustomAgreement;
import com.jd.mallcoo.mp.pojo.entity.agreement.GroupPrivacyAgreementAuthHistory;
import com.jd.mallcoo.mp.pojo.entity.agreement.GroupUserAgreement;
import com.jd.mallcoo.mp.pojo.entity.agreement.GroupUserAgreementConfig;
import com.jd.mallcoo.mp.pojo.entity.agreement.GroupUserAgreementConfirmation;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 集团协议管理 Service
 * 对应三层架构：Controller → Service → Repository
 *
 * @author mallcoo
 */
@Service
public class GroupAgreementService {

    private static final Logger logger = LoggerFactory.getLogger(GroupAgreementService.class);

    @Autowired
    private MallRepository mallRepo;

    @Autowired
    private GroupUserAgreementConfigRepo groupUserAgreementConfigRepo;

    @Autowired
    private GroupUserAgreementRepo groupUserAgreementRepo;

    @Autowired
    private GroupUserAgreementConfirmationRepo groupUserAgreementConfirmationRepo;

    @Autowired
    private GroupCustomAgreementRepo groupCustomAgreementRepo;

    @Autowired
    private GroupPrivacyAgreementAuthHistoryRepo groupPrivacyAgreementAuthHistoryRepo;

    @Autowired
    private UserAgreementConfigRepo mallUserAgreementConfigRepo;

    /**
     * 保存集团用户协议配置
     *
     * @param id         配置ID（为空或0表示新增）
     * @param groupId    集团ID
     * @param isOpen     是否开启用户协议
     * @param operatorId 操作人ID
     * @param operator   操作人名称
     */
    public void saveAgreementConfig(Long id, Long groupId, Boolean isOpen, Long operatorId, String operator) {
        LocalDateTime now = LocalDateTime.now();

        if (id == null || id == 0) {
            // 新增
            GroupUserAgreementConfig model = new GroupUserAgreementConfig();
            model.setGroupID(groupId);
            model.setIsOpenUserAgreement(isOpen);
            model.setCreatorID(operatorId);
            model.setCreator(operator);
            model.setCreateTime(now);
            model.setUpdatorID(operatorId);
            model.setUpdator(operator);
            model.setUpdateTime(now);
            model.setStatus(Status.Normal.getCode());
            groupUserAgreementConfigRepo.insert(model);
        } else {
            // 更新
            GroupUserAgreementConfig entity = groupUserAgreementConfigRepo.findById(id);
            if (entity == null) {
                throw new IllegalArgumentException("配置不存在");
            }

            boolean updateMallUserAgreement = !isOpen && entity.getIsOpenUserAgreement();

            groupUserAgreementConfigRepo.updateIsOpen(id, isOpen, operatorId, operator, now);

            // 如果关闭了集团用户协议，需要更新下属商场的配置
            if (updateMallUserAgreement) {
                List<Mall> mallList = mallRepo.findListByGroupId(groupId);
                if (mallList != null && !mallList.isEmpty()) {
                    List<Long> mallIDList = mallList.stream()
                            .map(Mall::getId)
                            .collect(Collectors.toList());
                    mallUserAgreementConfigRepo.disableUseGroupUserAgreementByMallIds(mallIDList, operatorId, operator, now);
                }
            }
        }
    }

    /**
     * 保存集团用户协议
     *
     * @param request    协议数据
     * @param operatorId 操作人ID
     * @param operator   操作人名称
     */
    public void saveAgreement(DoUserAgreementSaveRequest request, Long operatorId, String operator) {
        LocalDateTime now = LocalDateTime.now();

        if (request.getId() != null && request.getId() != 0) {
            throw new IllegalArgumentException("协议不支持修改！");
        }

        // 检查版本名称是否已存在
        GroupUserAgreement temp = groupUserAgreementRepo.getEnabledByGroupId(request.getGroupId());
        if (temp != null && temp.getAgreementVersionName().equals(request.getAgreementVersionName())) {
            throw new IllegalArgumentException("协议版本名称已存在！");
        }

        // 禁用该集团下其他启用的协议
        groupUserAgreementRepo.disableAllEnabledByGroupId(request.getGroupId(), operator, operatorId, now);

        // 设置新协议为启用状态
        GroupUserAgreement model = new GroupUserAgreement();
        model.setGroupId(request.getGroupId());
        model.setAgreementName(request.getAgreementName());
        model.setAgreementVersionName(request.getAgreementVersionName());
        model.setAgreementShowType(request.getAgreementShowType());
        model.setAgreementContent(request.getAgreementContent());
        model.setIsEnable(true);
        model.setAgreementDiyContent(request.getAgreementDiyContent());
        model.setIsForcedConfirmation(request.getIsForcedConfirmation());
        model.setIsDefultChecked(request.getIsDefultChecked());
        model.setIsPrivacy(request.getIsPrivacy());
        model.setPrivacyAgreementName(request.getPrivacyAgreementName());
        model.setPrivacyAgreementContent(request.getPrivacyAgreementContent());
        model.setCreatorId(operatorId);
        model.setCreator(operator);
        model.setCreateTime(now);
        model.setUpdatorId(operatorId);
        model.setUpdator(operator);
        model.setUpdateTime(now);
        model.setStatus(Status.Normal.getCode());
        groupUserAgreementRepo.insert(model);

        // 自定义2.0协议写入
        if (request.getAgreementShowType() != null && request.getAgreementShowType() == 2
                && request.getCustomAgreementList() != null && !request.getCustomAgreementList().isEmpty()) {
            List<GroupCustomAgreement> customList = new ArrayList<>();
            for (DoUserAgreementSaveRequest.CustomAgreementItem item : request.getCustomAgreementList()) {
                GroupCustomAgreement custom = new GroupCustomAgreement();
                custom.setGroupId(model.getGroupId());
                custom.setAgreementVersionId(model.getId());
                custom.setAgreementName(item.getAgreementName());
                custom.setAgreementContent(item.getAgreementContent());
                custom.setTipsCopywritingPrefix(item.getTipsCopywritingPrefix());
                custom.setIsAgreementContent(item.getIsAgreementContent());
                custom.setIsForcedConfirmation(item.getIsForcedConfirmation());
                custom.setIsDefultChecked(item.getIsDefultChecked());
                custom.setIsPrivacy(item.getIsPrivacy());
                custom.setWeight(item.getWeight());
                custom.setTitle(item.getTitle());
                custom.setContent(item.getContent());
                custom.setStatus(Status.Normal.getCode());
                custom.setCreateTime(now);
                custom.setUpdateTime(now);
                customList.add(custom);
            }
            groupCustomAgreementRepo.insertBatch(customList);
        }
    }

    /**
     * 获取集团协议确认列表
     *
     * @param groupId   集团ID
     * @param userId    用户ID
     * @param pageIndex 页码
     * @param pageSize  每页大小
     * @return 分页结果
     */
    public Pager<GroupAgreementConfirmViewModel> getConfirmList(Long groupId, Long userId, int pageIndex, int pageSize) {
        List<GroupUserAgreementConfirmation> userAgreementCList =
                groupUserAgreementConfirmationRepo.pageByGroupIdAndUserId(groupId, userId, 0L, pageIndex, pageSize);
        long count = groupUserAgreementConfirmationRepo.countByGroupIdAndUserId(groupId, userId, 0L);

        List<GroupAgreementConfirmViewModel> acvList = new ArrayList<>();
        if (userAgreementCList != null && !userAgreementCList.isEmpty()) {
            List<Long> agreementIDList = userAgreementCList.stream()
                    .map(GroupUserAgreementConfirmation::getUserAgreementID)
                    .collect(Collectors.toList());

            List<GroupUserAgreement> userAgreementList = groupUserAgreementRepo.findListByIds(agreementIDList);

            for (GroupUserAgreementConfirmation item : userAgreementCList) {
                GroupAgreementConfirmViewModel acvModel = new GroupAgreementConfirmViewModel();
                acvModel.setId(item.getId());
                acvModel.setGroupId(item.getGroupID());
                acvModel.setUserId(item.getUserID());
                acvModel.setUserAgreementId(item.getUserAgreementID());
                acvModel.setCreateTime(item.getCreateTime());
                acvModel.setUpdateTime(item.getUpdateTime());
                acvModel.setAgreementType(item.getAgreementType() != null ? item.getAgreementType() : 0);

                GroupUserAgreement userAgreement = userAgreementList.stream()
                        .filter(t -> t.getId().equals(item.getUserAgreementID()))
                        .findFirst()
                        .orElse(null);

                if (userAgreement != null) {
                    acvModel.setAgreementVersionName(userAgreement.getAgreementVersionName());
                }

                acvList.add(acvModel);
            }
        }

        return new Pager<>(pageIndex, pageSize, count, acvList);
    }

    /**
     * 获取自定义协议确认详情
     *
     * @param userAgreementCID 用户协议确认ID
     * @return 自定义协议视图列表
     */
    public List<CustomAgreementViewModel> getCustomAgreementConfirmDetail(Long userAgreementCID) {
        GroupUserAgreementConfirmation userAgreementConfirmation =
                groupUserAgreementConfirmationRepo.findById(userAgreementCID);

        if (userAgreementConfirmation == null) {
            return new ArrayList<>();
        }

        List<GroupCustomAgreement> list = groupCustomAgreementRepo
                .findListByAgreementVersionId(userAgreementConfirmation.getUserAgreementID());

        if (list == null || list.isEmpty()) {
            return new ArrayList<>();
        }

        List<CustomAgreementViewModel> customAgreementList = new ArrayList<>();
        for (GroupCustomAgreement item : list) {
            CustomAgreementViewModel custom = new CustomAgreementViewModel();
            custom.setId(item.getId());
            custom.setForcedConfirmation(item.getIsForcedConfirmation() != null ? item.getIsForcedConfirmation() : false);

            // TipsCopywriting: TipsCopywritingPrefix + 《AgreementName》
            String tipsCopywriting = "";
            if (!StringUtils.isEmpty(item.getTipsCopywritingPrefix())) {
                tipsCopywriting = item.getTipsCopywritingPrefix();
            }
            if (!StringUtils.isEmpty(item.getAgreementName())) {
                tipsCopywriting += "《" + item.getAgreementName() + "》";
            }
            custom.setTipsCopywriting(tipsCopywriting);

            // 检查是否已确认
            boolean isConfirmation = false;
            if (userAgreementConfirmation.getCustomAgreementIDList() != null
                    && !userAgreementConfirmation.getCustomAgreementIDList().isEmpty()) {
                isConfirmation = userAgreementConfirmation.getCustomAgreementIDList().contains(item.getId());
            }
            custom.setConfirmation(isConfirmation);

            customAgreementList.add(custom);
        }

        return customAgreementList;
    }

    /**
     * 获取集团隐私协议授权列表
     *
     * @param groupId        集团ID
     * @param userId         用户ID
     * @param userAgreementId 协议ID
     * @param lightUserID    轻会员ID
     * @param startTime      授权开始时间
     * @param endTime        授权结束时间
     * @param authDataSource 授权数据来源
     * @param pageIndex      页码
     * @param pageSize       每页大小
     * @return 分页结果
     */
    public Pager<GroupPrivacyAgreementAuthHistoryDTO> getPrivacyAuthHistory(
            Long groupId, Long userId, Long userAgreementId, String lightUserID,
            LocalDateTime startTime, LocalDateTime endTime, Integer authDataSource,
            int pageIndex, int pageSize) {
        List<GroupPrivacyAgreementAuthHistory> list = groupPrivacyAgreementAuthHistoryRepo.pageByGroupId(
                groupId, userId, userAgreementId, lightUserID, startTime, endTime, authDataSource,
                pageIndex, pageSize);
        long count = groupPrivacyAgreementAuthHistoryRepo.countByGroupId(
                groupId, userId, userAgreementId, lightUserID, startTime, endTime, authDataSource);

        return new Pager<>(pageIndex, pageSize, count, GroupUserAgreementMapper.INSTANCE.toPrivacyAuthHistoryDTOList(list));
    }
}
