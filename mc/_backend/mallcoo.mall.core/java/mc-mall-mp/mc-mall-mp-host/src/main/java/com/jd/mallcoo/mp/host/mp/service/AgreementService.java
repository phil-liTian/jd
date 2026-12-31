package com.jd.mallcoo.mp.host.mp.service;

import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.host.mp.contract.request.agreement.DoUserAgreementSaveRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.agreement.UserAgreementListViewRequest;
import com.jd.mallcoo.mp.host.mp.contract.response.agreement.UserAgreementConfigResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.agreement.UserAgreementEditResponse;
import com.jd.mallcoo.mp.mp.contract.dto.AgreementConfirmViewModel;
import com.jd.mallcoo.mp.mp.contract.dto.CustomAgreementViewModel;
import com.jd.mallcoo.mp.mp.contract.response.agreement.CustomAgreementMapper;
import com.jd.mallcoo.mp.mp.contract.response.agreement.PrivacyAgreementAuthHistoryDto;
import com.jd.mallcoo.mp.mp.contract.response.agreement.PrivacyAgreementAuthHistoryMapper;
import com.jd.mallcoo.mp.mp.contract.response.agreement.UserAgreementConfigMapper;
import com.jd.mallcoo.mp.mp.contract.response.agreement.UserAgreementDto;
import com.jd.mallcoo.mp.mp.contract.response.agreement.UserAgreementMapper;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.CustomAgreementRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.GroupUserAgreementConfigRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.GroupUserAgreementRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.PrivacyAgreementAuthHistoryRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.UserAgreementConfigRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.UserAgreementConfirmationRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.UserAgreementRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.pojo.entity.agreement.CustomAgreement;
import com.jd.mallcoo.mp.pojo.entity.agreement.GroupUserAgreement;
import com.jd.mallcoo.mp.pojo.entity.agreement.GroupUserAgreementConfig;
import com.jd.mallcoo.mp.pojo.entity.agreement.PrivacyAgreementAuthHistory;
import com.jd.mallcoo.mp.pojo.entity.agreement.UserAgreement;
import com.jd.mallcoo.mp.pojo.entity.agreement.UserAgreementConfig;
import com.jd.mallcoo.mp.pojo.entity.agreement.UserAgreementConfirmation;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 项目层协议管理 Service
 * 对应三层架构：Controller → Service → Repository
 *
 * @author mallcoo
 */
@Service
public class AgreementService {

    private static final Logger logger = LoggerFactory.getLogger(AgreementService.class);

    @Autowired
    private UserAgreementConfigRepo userAgreementConfigRepo;

    @Autowired
    private UserAgreementRepo userAgreementRepo;

    @Autowired
    private UserAgreementConfirmationRepo userAgreementConfirmationRepo;

    @Autowired
    private MallRepository mallRepo;

    @Autowired
    private GroupUserAgreementConfigRepo groupUserAgreementConfigRepo;

    @Autowired
    private GroupUserAgreementRepo groupUserAgreementRepo;

    @Autowired
    private CustomAgreementRepo customAgreementRepo;

    @Autowired
    private PrivacyAgreementAuthHistoryRepo privacyAgreementAuthHistoryRepo;

    /**
     * 保存用户协议配置
     *
     * @param id                      配置ID（为空或0表示新增）
     * @param mallId                  商场ID
     * @param isOpenUserAgreement     是否开启用户协议
     * @param isUseGroupUserAgreement 是否使用集团用户协议
     * @param operatorId              操作人ID
     * @param operator                操作人名称
     */
    public void saveAgreementConfig(Long id, Long mallId, Boolean isOpenUserAgreement,
                                    Boolean isUseGroupUserAgreement, Long operatorId, String operator) {
        LocalDateTime now = LocalDateTime.now();

        // 若启用集团用户协议，需校验集团是否已开启
        if (Boolean.TRUE.equals(isUseGroupUserAgreement)) {
            Mall mall = mallRepo.findByIdAndStatus(mallId, 1);
            if (mall == null) {
                throw new IllegalArgumentException("商场不存在");
            }
            boolean isOpenGroup = groupUserAgreementConfigRepo.isOpen(mall.getGroupID());
            if (!isOpenGroup) {
                throw new IllegalArgumentException("集团用户协议未开启，请同集团确认后，使用该功能");
            }
        }

        if (id == null || id == 0) {
            // 新增
            UserAgreementConfig model = new UserAgreementConfig();
            model.setMallID(mallId);
            model.setIsOpenUserAgreement(isOpenUserAgreement);
            model.setIsUseGroupUserAgreement(isUseGroupUserAgreement);
            model.setCreatorID(operatorId);
            model.setCreator(operator);
            model.setCreateTime(now);
            model.setUpdatorID(operatorId);
            model.setUpdator(operator);
            model.setUpdateTime(now);
            model.setStatus(Status.Normal.getCode());
            userAgreementConfigRepo.insert(model);
        } else {
            // 更新
            UserAgreementConfig entity = userAgreementConfigRepo.findById(id);
            if (entity == null) {
                throw new IllegalArgumentException("配置不存在");
            }
            entity.setIsOpenUserAgreement(isOpenUserAgreement);
            entity.setIsUseGroupUserAgreement(isUseGroupUserAgreement);
            entity.setUpdatorID(operatorId);
            entity.setUpdator(operator);
            entity.setUpdateTime(now);
            userAgreementConfigRepo.update(entity);
        }
    }

    /**
     * 保存用户协议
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
        UserAgreement temp = userAgreementRepo.getByMallIdAndAgreementVersionName(
                request.getMallId(), request.getAgreementVersionName());
        if (temp != null) {
            throw new IllegalArgumentException("协议版本名称已存在！");
        }

        // 禁用商场其他启用的协议
        userAgreementRepo.disableOtherEnabled(request.getMallId(), operatorId, operator);

        // 设置新协议为启用状态
        UserAgreement model = new UserAgreement();
        model.setMallID(request.getMallId());
        model.setAgreementName(request.getAgreementName());
        model.setAgreementVersionName(request.getAgreementVersionName());
        model.setAgreementShowType(request.getAgreementShowType());
        model.setIsEnable(true);
        model.setAgreementContent(request.getAgreementContent());
        model.setAgreementDiyContent(request.getAgreementDiyContent());
        model.setIsForcedConfirmation(request.getIsForcedConfirmation());
        model.setIsDefultChecked(request.getIsDefultChecked());
        model.setPrivacyAgreementName(request.getPrivacyAgreementName());
        model.setPrivacyAgreementContent(request.getPrivacyAgreementContent());
        model.setIsPrivacy(request.getIsPrivacy());
        model.setPrivacyTipsContent(request.getPrivacyTipsContent());
        model.setCreatorID(operatorId);
        model.setCreator(operator);
        model.setCreateTime(now);
        model.setUpdatorID(operatorId);
        model.setUpdator(operator);
        model.setUpdateTime(now);
        model.setStatus(Status.Normal.getCode());
        userAgreementRepo.insert(model);

        // 自定义2.0协议写入
        if (request.getAgreementShowType() != null && request.getAgreementShowType() == 2
                && request.getCustomAgreementList() != null && !request.getCustomAgreementList().isEmpty()) {
            List<CustomAgreement> customList = new ArrayList<>();
            for (DoUserAgreementSaveRequest.CustomAgreementItem item : request.getCustomAgreementList()) {
                CustomAgreement ca = new CustomAgreement();
                ca.setMallID(request.getMallId());
                ca.setAgreementVersionID(model.getId());
                ca.setAgreementName(item.getAgreementName());
                ca.setAgreementContent(item.getAgreementContent());
                ca.setTipsCopywritingPrefix(item.getTipsCopywritingPrefix());
                ca.setIsAgreementContent(item.getIsAgreementContent());
                ca.setIsForcedConfirmation(item.getIsForcedConfirmation());
                ca.setIsDefultChecked(item.getIsDefultChecked());
                ca.setIsPrivacy(item.getIsPrivacy());
                ca.setWeight(item.getWeight());
                ca.setStatus(Status.Normal.getCode());
                ca.setCreatorID(operatorId);
                ca.setCreator(operator);
                ca.setUpdatorID(operatorId);
                ca.setUpdator(operator);
                ca.setCreateTime(now);
                ca.setUpdateTime(now);
                customList.add(ca);
            }
            customAgreementRepo.insertBatch(customList);
        }
    }

    /**
     * 获取用户协议管理数据
     *
     * @param mallId 商场ID
     * @return 用户协议管理响应
     */
    public UserAgreementConfigResponse getUserAgreementConfig(Long mallId) {
        UserAgreementConfigResponse response = new UserAgreementConfigResponse();

        Mall mall = mallRepo.findByIdAndStatus(mallId, 1);
        if (mall == null) {
            return response;
        }

        UserAgreementConfig userAgreementConfig = userAgreementConfigRepo.getByMallId(mallId);
        if (userAgreementConfig != null && Boolean.TRUE.equals(userAgreementConfig.getIsUseGroupUserAgreement())) {
            // 若集团层用户协议开启后，需要显示集团层用户协议内容
            GroupUserAgreement groupUserAgreement = groupUserAgreementRepo.getEnabledByGroupId(mall.getGroupID());
            if (groupUserAgreement != null) {
                UserAgreement userAgreement = convertGroupToUserAgreement(groupUserAgreement, mallId);
                response.setCurUserAgreement(UserAgreementMapper.INSTANCE.toDTO(userAgreement));
                response.setUserAgreementConfig(UserAgreementConfigMapper.INSTANCE.toDTO(userAgreementConfig));
                response.setMallId(mallId);
                response.setGroupId(mall.getGroupID());
                return response;
            }
        }

        UserAgreement curUserAgreement = userAgreementRepo.getEnabledByMallId(mallId);
        response.setCurUserAgreement(UserAgreementMapper.INSTANCE.toDTO(curUserAgreement));
        response.setUserAgreementConfig(UserAgreementConfigMapper.INSTANCE.toDTO(userAgreementConfig));
        response.setMallId(mallId);
        response.setGroupId(mall.getGroupID());
        return response;
    }

    /**
     * 获取用户协议列表
     *
     * @param request 列表请求
     * @return 分页结果
     */
    public Pager<UserAgreementDto> getUserAgreementListView(UserAgreementListViewRequest request) {
        List<UserAgreement> userAgreementList = userAgreementRepo.pageByMallId(
                request.getMallId(), request.getPageIndex(), request.getPageSize());
        long count = userAgreementRepo.countByMallId(request.getMallId());
        return new Pager<>(request.getPageIndex(), request.getPageSize(), count,
                UserAgreementMapper.INSTANCE.toDTOList(userAgreementList));
    }

    /**
     * 获取用户协议编辑数据
     *
     * @param mallId 商场ID
     * @param id      协议ID
     * @param isCopy  是否复制
     * @param operator 当前操作人
     * @return 编辑响应
     */
    public UserAgreementEditResponse getUserAgreementEdit(Long mallId, Long id, Boolean isCopy, String operator) {
        UserAgreementEditResponse response = new UserAgreementEditResponse();

        Mall mall = mallRepo.findByIdAndStatus(mallId, 1);
        if (mall == null) {
            return response;
        }

        if (id != null && id > 0) {
            UserAgreement userAgreement = userAgreementRepo.findById(id);
            if (userAgreement != null && userAgreement.getMallID().equals(mallId)
                    && Status.Normal.getCode() == userAgreement.getStatus()) {
                // 协议自定义2.0
                if (userAgreement.getAgreementShowType() != null
                        && userAgreement.getAgreementShowType() == 2) {
                    List<CustomAgreement> customList = customAgreementRepo.findListByAgreementVersionId(userAgreement.getId());
                    response.setCustomAgreementList(CustomAgreementMapper.INSTANCE.toDTOList(customList));
                }

                if (Boolean.TRUE.equals(isCopy)) {
                    userAgreement.setId(0L);
                }
                response.setUserAgreement(UserAgreementMapper.INSTANCE.toDTO(userAgreement));
            }
        }

        response.setHandleUser(operator);
        response.setMallId(mallId);
        return response;
    }

    /**
     * 获取集团用户协议配置（商场视角）
     *
     * @param mallId 商场ID
     * @return 用户协议DTO，若未启用集团协议返回 null
     */
    public UserAgreementDto getGroupUserAgreementConfig(Long mallId) {
        Mall mall = mallRepo.findByIdAndStatus(mallId, 1);
        if (mall == null) {
            throw new IllegalArgumentException("商场不存在");
        }

        UserAgreementConfig userAgreementConfig = userAgreementConfigRepo.getByMallId(mallId);

        if (userAgreementConfig != null && Boolean.TRUE.equals(userAgreementConfig.getIsUseGroupUserAgreement())) {
            GroupUserAgreement groupUserAgreement = groupUserAgreementRepo.getEnabledByGroupId(mall.getGroupID());
            if (groupUserAgreement != null) {
                UserAgreement userAgreement = convertGroupToUserAgreement(groupUserAgreement, mallId);
                return UserAgreementMapper.INSTANCE.toDTO(userAgreement);
            }
        }

        throw new IllegalArgumentException("商场未启用集团用户协议");
    }

    /**
     * 获取协议确认列表
     *
     * @param mallId          商场ID
     * @param userId          用户ID
     * @param userAgreementId 协议ID
     * @param pageIndex       页码
     * @param pageSize        每页大小
     * @return 分页结果
     */
    public Pager<AgreementConfirmViewModel> getConfirmList(
            Long mallId, Long userId, Long userAgreementId, int pageIndex, int pageSize) {
        List<UserAgreementConfirmation> userAgreementCList =
                userAgreementConfirmationRepo.pageByMallIdAndUserIdAndUserAgreementId(
                        mallId, userId, userAgreementId, pageIndex, pageSize);
        long count = userAgreementConfirmationRepo.countByMallIdAndUserIdAndUserAgreementId(
                mallId, userId, userAgreementId);

        List<AgreementConfirmViewModel> acvList = new ArrayList<>();
        if (userAgreementCList != null && !userAgreementCList.isEmpty()) {
            List<Long> agreementIDList = userAgreementCList.stream()
                    .map(UserAgreementConfirmation::getUserAgreementID)
                    .collect(Collectors.toList());
            List<UserAgreement> userAgreementList = userAgreementRepo.findListByIds(agreementIDList);

            for (UserAgreementConfirmation item : userAgreementCList) {
                AgreementConfirmViewModel acvModel = new AgreementConfirmViewModel();
                acvModel.setId(item.getId());
                acvModel.setMallId(item.getMallID());
                acvModel.setUserId(item.getUserID());
                acvModel.setUserAgreementId(item.getUserAgreementID());
                acvModel.setCreateTime(item.getCreateTime());
                acvModel.setUpdateTime(item.getUpdateTime());
                acvModel.setAgreementType(item.getAgreementType() != null ? item.getAgreementType() : 0);

                UserAgreement userAgreement = userAgreementList.stream()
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
        UserAgreementConfirmation userAgreementConfirmation = userAgreementConfirmationRepo.findById(userAgreementCID);
        if (userAgreementConfirmation == null) {
            return new ArrayList<>();
        }

        List<CustomAgreement> list = customAgreementRepo.findListByAgreementVersionId(
                userAgreementConfirmation.getUserAgreementID());
        if (list == null || list.isEmpty()) {
            return new ArrayList<>();
        }

        List<CustomAgreementViewModel> customAgreementList = new ArrayList<>();
        for (CustomAgreement item : list) {
            CustomAgreementViewModel custom = new CustomAgreementViewModel();
            custom.setId(item.getId());
            custom.setForcedConfirmation(item.getIsForcedConfirmation() != null && item.getIsForcedConfirmation());

            String tipsCopywriting = "";
            if (item.getTipsCopywritingPrefix() != null && !item.getTipsCopywritingPrefix().isEmpty()) {
                tipsCopywriting = item.getTipsCopywritingPrefix();
            }
            if (item.getAgreementName() != null && !item.getAgreementName().isEmpty()) {
                tipsCopywriting += String.format("《%s》", item.getAgreementName());
            }
            custom.setTipsCopywriting(tipsCopywriting);

            if (userAgreementConfirmation.getCustomAgreementIDList() != null
                    && !userAgreementConfirmation.getCustomAgreementIDList().isEmpty()) {
                custom.setConfirmation(userAgreementConfirmation.getCustomAgreementIDList().contains(item.getId()));
            }
            customAgreementList.add(custom);
        }

        return customAgreementList;
    }

    /**
     * 获取隐私协议授权列表
     *
     * @param mallId          商场ID
     * @param userId          用户ID
     * @param userAgreementId 协议ID
     * @param lightUserID    轻会员ID
     * @param startTime      授权开始时间
     * @param endTime        授权结束时间
     * @param authDataSource 授权数据来源
     * @param pageIndex      页码
     * @param pageSize       每页大小
     * @return 分页结果
     */
    public Pager<PrivacyAgreementAuthHistoryDto> getPrivacyAuthHistory(
            Long mallId, Long userId, Long userAgreementId, String lightUserID,
            LocalDateTime startTime, LocalDateTime endTime, Integer authDataSource,
            int pageIndex, int pageSize) {
        // 结束时间设置为当天最后一秒
        if (endTime != null) {
            endTime = endTime.plusDays(1).minusSeconds(1);
        }

        List<PrivacyAgreementAuthHistory> list = privacyAgreementAuthHistoryRepo.pageByMallId(
                mallId, userId, userAgreementId, lightUserID, startTime, endTime, authDataSource, pageIndex, pageSize);
        long count = privacyAgreementAuthHistoryRepo.countByMallId(
                mallId, userId, userAgreementId, lightUserID, startTime, endTime, authDataSource);

        return new Pager<>(pageIndex, pageSize, count,
                PrivacyAgreementAuthHistoryMapper.INSTANCE.toDTOList(list));
    }

    /**
     * 将集团用户协议转换为商场用户协议
     *
     * @param groupUserAgreement 集团用户协议
     * @param mallID             商场ID
     * @return 用户协议
     */
    private UserAgreement convertGroupToUserAgreement(GroupUserAgreement groupUserAgreement, Long mallID) {
        UserAgreement userAgreement = new UserAgreement();
        userAgreement.setId(groupUserAgreement.getId());
        userAgreement.setMallID(mallID);
        userAgreement.setAgreementName(groupUserAgreement.getAgreementName());
        userAgreement.setAgreementVersionName(groupUserAgreement.getAgreementVersionName());
        userAgreement.setAgreementShowType(groupUserAgreement.getAgreementShowType());
        userAgreement.setAgreementContent(groupUserAgreement.getAgreementContent());
        userAgreement.setIsEnable(groupUserAgreement.getIsEnable());
        userAgreement.setAgreementDiyContent(groupUserAgreement.getAgreementDiyContent());
        userAgreement.setIsForcedConfirmation(groupUserAgreement.getIsForcedConfirmation());
        userAgreement.setIsDefultChecked(groupUserAgreement.getIsDefultChecked());
        userAgreement.setIsPrivacy(groupUserAgreement.getIsPrivacy());
        userAgreement.setPrivacyAgreementName(groupUserAgreement.getPrivacyAgreementName());
        userAgreement.setPrivacyAgreementContent(groupUserAgreement.getPrivacyAgreementContent());
        userAgreement.setCreatorID(groupUserAgreement.getCreatorId());
        userAgreement.setCreator(groupUserAgreement.getCreator());
        userAgreement.setCreateTime(groupUserAgreement.getCreateTime());
        userAgreement.setUpdatorID(groupUserAgreement.getUpdatorId());
        userAgreement.setUpdator(groupUserAgreement.getUpdator());
        userAgreement.setUpdateTime(groupUserAgreement.getUpdateTime());
        return userAgreement;
    }
}
