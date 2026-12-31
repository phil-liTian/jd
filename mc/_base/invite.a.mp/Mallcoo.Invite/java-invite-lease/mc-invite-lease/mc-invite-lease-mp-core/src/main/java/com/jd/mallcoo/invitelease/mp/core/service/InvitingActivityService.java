package com.jd.mallcoo.invitelease.mp.core.service;

import com.jd.mallcoo.invitelease.common.Pager;
import com.jd.mallcoo.invitelease.common.enums.InviteActivityType;
import com.jd.mallcoo.invitelease.common.enums.InviteStatus;
import com.jd.mallcoo.invitelease.common.utils.DateTimeUtil;
import com.jd.mallcoo.invitelease.common.utils.ModelConverterUtil;
import com.jd.mallcoo.invitelease.mp.contract.base.BasePageRequest;
import com.jd.mallcoo.invitelease.mp.contract.base.ResponseModel;
import com.jd.mallcoo.invitelease.mp.contract.request.UpdateInvitingActivityRequest;
import com.jd.mallcoo.invitelease.mp.contract.response.InvitingActivityDto;
import com.jd.mallcoo.invitelease.mp.contract.response.ShareContentDto;
import com.jd.mallcoo.invitelease.mp.core.client.coupon.ClientCoupon;
import com.jd.mallcoo.invitelease.mp.core.client.coupon.dto.GetCouponRuleListParam;
import com.jd.mallcoo.invitelease.mp.core.client.coupon.dto.PutInCouponEntity;
import com.jd.mallcoo.invitelease.mp.core.client.coupon.dto.PutInCouponsParam;
import com.jd.mallcoo.invitelease.mp.core.client.enterprise.EnterpriseClient;
import com.jd.mallcoo.invitelease.mp.core.client.enterprise.dto.BusinessConfigUpdateStatusRequest;
import com.jd.mallcoo.invitelease.mp.core.repository.mongo.invite.InvitingActivityRepository;
import com.jd.mallcoo.invitelease.mp.core.repository.mongo.AutoIncrementedRepository;
import com.jd.mallcoo.invitelease.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.invitelease.pojo.mongo.invite.InviteRewardRule;
import com.jd.mallcoo.invitelease.pojo.mongo.invite.InvitingActivity;
import com.jd.mallcoo.invitelease.pojo.mongo.invite.ManZeng;
import com.jd.mallcoo.invitelease.pojo.mongo.invite.PutInCoupon;
import com.jd.mallcoo.invitelease.pojo.mongo.invite.RewardGame;
import com.jd.mallcoo.invitelease.pojo.mongo.invite.ShareContent;
import com.jd.mallcoo.invitelease.pojo.mongo.invite.Tuan;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.atomic.AtomicInteger;

@Service
public class InvitingActivityService extends ServiceBase {

    @Autowired
    private InvitingActivityRepository invitingActivityRepository;

    @Autowired
    private ClientCoupon clientCoupon;

    @Autowired
    private AutoIncrementedRepository autoIncrementedRepository;

    @Autowired
    private EnterpriseClient enterpriseClient;

    @Value("${enterprise.business.code}")
    private int enterpriseBusinessCode;

    /**
     * 获取邀新活动列表
     *
     * @param mallId 商场ID
     * @param name 活动名称（可选）
     * @param status 状态（可选）
     * @param startTime 开始时间（可选，字符串格式）
     * @param endTime 结束时间（可选，字符串格式）
     * @param activityType 活动类型（可选）
     * @param pageIndex 页码
     * @param pageSize 页大小
     * @return 包含总数和列表的Map对象
     */
    public ResponseModel<Pager<InvitingActivityDto>> geInvitingActivityList(Long mallId, String name, Integer status,
                                                                            String startTime, String endTime, Integer activityType,
                                                                            Integer pageIndex, Integer pageSize) {
        // 构建查询条件
        Criteria criteria = Criteria.where("MallID").is(mallId);

        // 处理活动类型
        if (activityType != null) {
            criteria = criteria.and("ActivityType").is(activityType);
        } else {
            // 默认活动类型：NormalInvite(0) 或 WXInvite(1)
            criteria = criteria.and("ActivityType").in(0, 1);
        }

        // 活动名称模糊查询
        if (name != null && !name.trim().isEmpty()) {
            criteria = criteria.and("Name").regex(name, "i"); // i表示不区分大小写
        }

        // 状态精确匹配
        if (status != null) {
            criteria = criteria.and("Status").is(status);
        }

//        // 开始时间过滤
//        if (startTime != null && !startTime.trim().isEmpty()) {
//            DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
//            LocalDateTime startDateTime = LocalDateTime.parse(startTime, formatter);
//            criteria = criteria.and("StartTime").gte(startDateTime);
//        }
//
//        // 结束时间过滤
//        if (endTime != null && !endTime.trim().isEmpty()) {
//            DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
//            LocalDateTime endDateTime = LocalDateTime.parse(endTime, formatter);
//            criteria = criteria.and("EndTime").lte(endDateTime);
//        }

        Criteria endTimeCriteria = new Criteria();
        if (StringUtils.isNotEmpty(startTime)) { //展示结束时间大于等于搜索开始时间
            endTimeCriteria = Criteria.where("EndTime").gte(DateTimeUtil.parse(startTime));
        }
        Criteria startTimeCriteria = new Criteria();
        if (StringUtils.isNotEmpty(endTime)) { //展示开始时间 小于【等于】 搜索结束时间
            startTimeCriteria = Criteria.where("StartTime").lt(DateTimeUtil.parse(endTime));
        }
        criteria.andOperator(endTimeCriteria, startTimeCriteria);



        var request = new BasePageRequest();
        request.setPageIndex(pageIndex);
        request.setPageSize(pageSize);
        var response = invitingActivityRepository.getPageList(criteria, request, "UpdateTime", Sort.Direction.DESC, InvitingActivityDto.class);

        return ResponseModel.success(response);
    }

    /**
     * 根据商场ID和活动ID获取邀新活动详情
     *
     * @param mallId 商场ID
     * @param id 活动ID
     * @return 邀新活动详情
     */
    public ResponseModel<InvitingActivityDto> getInvitingActivityById(Long mallId, Long id) {
        if(id == null || id == 0){
            InvitingActivityDto invite = new InvitingActivityDto();
            invite.setMallId(mallId);
            invite.setShareContent(new ShareContentDto());
            invite.setUserShareContent(new ShareContentDto());
            return ResponseModel.success(invite);
        }
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.ID).is(id);
        InvitingActivity activity = invitingActivityRepository.queryOne(criteria);
        if (activity == null) {
            return ResponseModel.error("邀新活动不存在");
        }

        // 阶梯奖励规则，实时更新 券库存
        if ( activity.getInviteRewardRuleList() != null && !activity.getInviteRewardRuleList().isEmpty())
        {
            for (var ruleModel : activity.getInviteRewardRuleList()) {

                if(ruleModel.isRewardCoupon()){
                    if(ruleModel.getCouponRuleList() != null && !ruleModel.getCouponRuleList().isEmpty()){

                        GetCouponRuleListParam param = new GetCouponRuleListParam();
                        List<GetCouponRuleListParam.GetCouponRuleList_In> ruleInList = ruleModel.getCouponRuleList().stream()
                                .map(coupon -> {
                                    GetCouponRuleListParam.GetCouponRuleList_In in = new GetCouponRuleListParam.GetCouponRuleList_In();
                                    in.CVRID = coupon.getRuleId();
                                    return in;
                                })
                                .collect(java.util.stream.Collectors.toList());
                        param.GetCouponRuleInList = ruleInList;
                        var rulesRes = clientCoupon.GetCouponRuleList(param);
                        if(rulesRes.getCode() == 1){
                            for (var ruleCoupon : rulesRes.getData().GetCouponRuleOutList)
                            {
                                PutInCoupon inviteCoupon = ruleModel.getCouponRuleList().stream()
                                        .filter(e -> e.getRuleId().equals(ruleCoupon.ID))
                                        .findFirst()
                                        .orElse(null);

                                if (inviteCoupon != null)
                                {
                                    inviteCoupon.setStoreCount(ruleCoupon.StoreCount);
                                    inviteCoupon.setStoreOverCount(ruleCoupon.StoreOverGount);
                                }
                            }
                        }
                    }
                }
            }
        }

        // 转换为DTO
        InvitingActivityDto dto = ModelConverterUtil.toVo(activity, InvitingActivityDto.class);
        return ResponseModel.success(dto);
    }

    /**
     * 新增邀新活动
     * 对应 C# 的 DoInviteEdit 方法
     *
     * @param request 邀新活动信息
     * @return 操作结果
     */
    public ResponseModel<Void> doInviteEdit(UpdateInvitingActivityRequest request) {
        try {
            AtomicInteger cindex = new AtomicInteger(1);

            InvitingActivity model = ModelConverterUtil.toVo(request, InvitingActivity.class);
            // 生成活动编号
            model.setActivityNo(generateActivityNo(model.getMallId()));
            
            // 处理阶梯奖励规则
            if (model.getInviteRewardRuleList() != null && !model.getInviteRewardRuleList().isEmpty()) {
                List<PutInCouponEntity> putInCouponList = new ArrayList<>();
                
                for (InviteRewardRule ruleModel : model.getInviteRewardRuleList()) {
                    // 生成邀请奖励规则编号
                    ruleModel.setInviteRewardRuleNo(generateInviteRewardRuleNo(model.getMallId()));
                    
                    // 处理奖励券
                    if (Boolean.TRUE.equals(ruleModel.isRewardCoupon())) {
                        var putInCoupons = ruleModel.getCouponRuleList().stream().map(e -> {
                            e.setThirdPartyItemId(cindex.getAndIncrement());
                            PutInCouponEntity entity = new PutInCouponEntity();
                            entity.setCardVoucherRuleID(e.getRuleId());
                            entity.setePMaxGet(e.getPutInCount());
                            entity.seteDMaxGet(e.getPutInCount());
                            entity.setIsEPMaxGetInfinite(true);
                            entity.setIsEDMaxGetInfinite(true);
                            entity.setPutInChannelID(18L);
                            entity.setStoreCount(e.getPutInCount());
                            entity.setThirdPartyID(ruleModel.getInviteRewardRuleNo());
                            entity.setThirdPartyItemID(String.valueOf(e.getThirdPartyItemId()));
                            entity.setThirdPartyName(model.getName());
                            entity.setType(4); // Coupon类型
                            return entity;
                        }).collect(java.util.stream.Collectors.toList());
                        
                        putInCouponList.addAll(putInCoupons);
                    }
                }
                
                // 批量投放券
                if (!putInCouponList.isEmpty()) {
                    var putInRes = clientCoupon.putInCouponBatch(buildPutInCouponsParam(
                        model.getMallId(), putInCouponList, null, null));
                    
                    if (putInRes.getCode() != 1 || putInRes.getData() == null) {
                        return ResponseModel.error("券投放失败" + putInRes.getMessage());
                    }
                    
                    if (putInRes.getData().getFailKey() != null && !putInRes.getData().getFailKey().isEmpty()) {
                        return ResponseModel.error("券投放失败" + putInRes.getMessage());
                    }
                    
                    // 更新投放ID
                    for (var entry : putInRes.getData().getItemResult().entrySet()) {
                        for (InviteRewardRule ruleModel : model.getInviteRewardRuleList()) {
                            if (ruleModel.getCouponRuleList() != null && !ruleModel.getCouponRuleList().isEmpty()) {
                                var putInCoupon = ruleModel.getCouponRuleList().stream()
                                    .filter(e -> (ruleModel.getInviteRewardRuleNo() + e.getThirdPartyItemId()).equals(entry.getKey())
                                        && e.getRuleId().equals(entry.getValue().getPutInID()))
                                    .findFirst()
                                    .orElse(null);
                                if (putInCoupon != null) {
                                    putInCoupon.setPutId(entry.getValue().getPutInID());
                                }
                            }
                        }
                    }
                }
            }
            
            // 处理受邀请人奖励券
            if (Boolean.TRUE.equals(model.isRewardCouponFriends())) {
                var putInCoupons = model.getCouponRuleListFriends().stream().map(e -> {
                    e.setThirdPartyItemId(cindex.getAndIncrement());
                    PutInCouponEntity entity = new PutInCouponEntity();
                    entity.setCardVoucherRuleID(e.getRuleId());
                    entity.setePMaxGet(e.getPutInCount());
                    entity.seteDMaxGet(e.getPutInCount());
                    entity.setIsEPMaxGetInfinite(true);
                    entity.setIsEDMaxGetInfinite(true);
                    entity.setPutInChannelID(18L);
                    entity.setStoreCount(e.getPutInCount());
                    entity.setThirdPartyID(model.getActivityNo());
                    entity.setThirdPartyItemID(String.valueOf(e.getThirdPartyItemId()));
                    entity.setThirdPartyName(model.getName());
                    entity.setType(4); // Coupon类型
                    return entity;
                }).collect(java.util.stream.Collectors.toList());
                
                // 批量投放券
                var putInRes = clientCoupon.putInCouponBatch(buildPutInCouponsParam(
                    model.getMallId(), putInCoupons, null, null));
                
                if (putInRes.getCode() != 1 || putInRes.getData() == null) {
                    return ResponseModel.error("受邀请人券投放失败" + putInRes.getMessage());
                }
                
                if (putInRes.getData().getFailKey() != null && !putInRes.getData().getFailKey().isEmpty()) {
                    return ResponseModel.error("受邀请人券投放失败" + putInRes.getMessage());
                }
                
                // 更新投放ID
                for (var entry : putInRes.getData().getItemResult().values()) {
                    var putInCoupon = model.getCouponRuleListFriends().stream()
                        .filter(e -> e.getRuleId().equals(entry.getPutInID()))
                        .findFirst()
                        .orElse(null);
                    if (putInCoupon != null) {
                        putInCoupon.setPutId(entry.getPutInID());
                    }
                }
            }
            
            // 设置活动基础信息
            model.setBusinessCode(enterpriseBusinessCode);
            LocalDateTime now = LocalDateTime.now();
            model.setUpdateTime(now);
            model.setCreateTime(now);
            
            // 保存活动
            invitingActivityRepository.insert(model);
            
            // 激活企微状态
            if (model.getActivityType() != null && model.getActivityType() == 2 && model.getBusinessConfigId() != null) {
                businessConfigUpdateStatus(model.getBusinessConfigId(), model.getId(), 1);
            }
            
            // 如果状态是上线，更新在线状态
            if (model.getStatus() != null && model.getStatus() == InviteStatus.ON_LINE.getCode()) {
                if(model.getActivityType() == InviteActivityType.STUDENT_INVITE.getCode()){
                    updateStudentInvitingActivityOffline(model.getMallId(), model.getId());
                }else{
                    updateInvitingActivityOffline(model.getMallId(), model.getId());
                }
            }
            
            return ResponseModel.success(null);
            
        } catch (Exception ex) {
            logger.error("新增邀新活动失败", ex);
            return ResponseModel.error(ex.getMessage());
        }
    }
    
    /**
     * 生成活动编号
     */
    private String generateActivityNo(Long mallId) {
        return autoIncrementedRepository.getNextCode(""+mallId, mallId, "InvitingActivity",
                "ActivityNo", "0000");
    }
    
    /**
     * 生成邀请奖励规则编号
     */
    private String generateInviteRewardRuleNo(Long mallId) {
        return autoIncrementedRepository.getNextCode(""+mallId, mallId, "InvitingActivity",
                "InviteRewardRuleNo", "000000");
    }
    
    /**
     * 构建投放券参数
     */
    private PutInCouponsParam buildPutInCouponsParam(Long mallId, List<PutInCouponEntity> addList, 
                                                     List<PutInCouponEntity> updateList, List<PutInCouponEntity> deleteList) {
        PutInCouponsParam param = new PutInCouponsParam();
        param.setMallId(mallId);
        param.setUserId(getCurrUser().getId());
        param.setUserName(getCurrUser().getName());
        param.setAddPutInCoupon(addList);
        param.setUpdatePutInCoupon(updateList);
        param.setDeletePutInCoupon(deleteList);
        return param;
    }
    
    /**
     * 更新企微配置状态
     * 对应 C# BusinessConfigUpdateStatus
     * @param businessConfigId 企微配置ID
     * @param activityId 邀新活动ID
     * @param status 状态 0-初始化 1-激活 2-未激活
     */
    private void businessConfigUpdateStatus(Long businessConfigId, Long activityId, int status) {
        try {
            // 获取当前用户信息（TODO: 从上下文获取）
            long userId = getCurrUser().getId();
            String userName = getCurrUser().getName();
            
            // 构建请求参数
            BusinessConfigUpdateStatusRequest request = new BusinessConfigUpdateStatusRequest();
            request.setBusinessConfigId(businessConfigId);
            request.setStatus(status);
            request.setUpdator(userName);
            request.setUpdatorId(userId);
            // 将活动ID作为channelIdList传入
            request.setChannelIdList(java.util.Collections.singletonList(activityId));
            
            // 调用企微接口
            var response = enterpriseClient.businessConfigUpdateStatus(request);
            
            // 检查返回结果
            if (response.getCode() == 1 && response.getData() != null) {
                logger.info("更新企微配置状态成功: businessConfigId={}, activityId={}, status={}",
                    businessConfigId, activityId, status);
            } else {
                logger.warn("更新企微配置状态失败: businessConfigId={}, activityId={}, status={}, code={}",
                    businessConfigId, activityId, status, response.getCode());
            }
        } catch (Exception ex) {
            logger.error("更新企微配置状态异常: businessConfigId={}, activityId={}, status={}",
                businessConfigId, activityId, status, ex);
        }
    }
    
    /**
     * 更新邀新活动上线状态
     * 对应 C# UpdateInvitingActivityOffline
     * 将同一商场下其他非学生邀新活动设置为下线状态
     * @param mallId 商场ID
     * @param activityId 当前活动ID
     */
    private void updateInvitingActivityOffline(Long mallId, Long activityId) {
        try {
            // 构建查询条件：同一商场、不同ID、非学生邀新活动
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.ID).ne(activityId)
                .and("ActivityType").ne(3); // 学生邀新类型为3
            
            // 构建更新条件：状态设置为下线
            Update update =
                new Update()
                    .set("Status", InviteStatus.OFF_LINE.getCode());
            
            // 执行批量更新
            var updateResult = invitingActivityRepository.getMongoTemplate()
                .updateMulti(Query.query(criteria), update, InvitingActivity.class);
            
            logger.info("更新邀新活动上线状态完成: mallId={}, activityId={}, 修改数量={}",
                mallId, activityId, updateResult.getModifiedCount());
        } catch (Exception ex) {
            logger.error("更新邀新活动上线状态异常: mallId={}, activityId={}",
                mallId, activityId, ex);
        }
    }

    /**
     * 编辑邀新活动
     * 对应 C# DoInviteEditV2 方法
     *
     * @param request 邀新活动信息
     * @return 操作结果
     */
    public ResponseModel<Void> doInviteEditV2(UpdateInvitingActivityRequest request) {
        try {
            InvitingActivity inputModel = ModelConverterUtil.toVo(request, InvitingActivity.class);

            // 获取原有活动信息
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(inputModel.getMallId())
                .and(DBConsts.ID).is(inputModel.getId());
            InvitingActivity inviteInfo = invitingActivityRepository.queryOne(criteria);
            
            if (inviteInfo == null) {
                return ResponseModel.error("编辑的邀请活动不存在");
            }
            
            if (inviteInfo.getStatus() != null && inviteInfo.getStatus() == InviteStatus.ON_LINE.getCode()) {
//                return ResponseModel.error("邀请活动已上线不可编辑");
            }
            
            // 使用代理对象跟踪变更
            InvitingActivity entityForUpdate = inviteInfo.ProxyClass();
            entityForUpdate.setMallId(inviteInfo.getMallId());
            // 保留原有活动信息
            entityForUpdate.setActivityNo(inviteInfo.getActivityNo());
            entityForUpdate.setCreator(inviteInfo.getCreator());
            entityForUpdate.setCreatorId(inviteInfo.getCreatorId());
            entityForUpdate.setCreateTime(inviteInfo.getCreateTime());
            entityForUpdate.setUpdateTime(LocalDateTime.now());
            entityForUpdate.setUpdatorId(getCurrUser().getId());
            entityForUpdate.setUpdator(getCurrUser().getName());
            entityForUpdate.setActivityType(inviteInfo.getActivityType());
            entityForUpdate.setBusinessCode(enterpriseBusinessCode);
            
            // 从输入模型复制需要更新的字段
            if (inputModel.getName() != null) entityForUpdate.setName(inputModel.getName());
            if (inputModel.getPhoto() != null) entityForUpdate.setPhoto(inputModel.getPhoto());
            if (inputModel.getInviteDetail() != null) entityForUpdate.setInviteDetail(inputModel.getInviteDetail());
            if (inputModel.getStartTime() != null) entityForUpdate.setStartTime(inputModel.getStartTime());
            if (inputModel.getEndTime() != null) entityForUpdate.setEndTime(inputModel.getEndTime());
            if (inputModel.getRewardRule() != null) entityForUpdate.setRewardRule(inputModel.getRewardRule());
            if (inputModel.getRewardNote() != null) entityForUpdate.setRewardNote(inputModel.getRewardNote());
            if (inputModel.getShareContent() != null) entityForUpdate.setShareContent(ModelConverterUtil.toVo(inputModel.getShareContent(), ShareContent.class));
            if (inputModel.getUserShareContent() != null) entityForUpdate.setUserShareContent(ModelConverterUtil.toVo(inputModel.getUserShareContent(), ShareContent.class));
            // 邀请人积分奖励
            entityForUpdate.setHasRewardBonus(inputModel.isHasRewardBonus());
            if (inputModel.getRewardBonus() != null) entityForUpdate.setRewardBonus(inputModel.getRewardBonus());
            // 邀请人券奖励
            entityForUpdate.setRewardCoupon(inputModel.isRewardCoupon());
            if (inputModel.getCouponRuleList() != null) entityForUpdate.setCouponRuleList(inputModel.getCouponRuleList());
            // 邀请人游戏奖励
            entityForUpdate.setRewardGame(inputModel.isRewardGame());
            if (inputModel.getRewardGameList() != null) entityForUpdate.setRewardGameList(ModelConverterUtil.toVos(inputModel.getRewardGameList(), RewardGame.class));
            // 阶梯奖励规则
            if (inputModel.getInviteRewardRuleList() != null) entityForUpdate.setInviteRewardRuleList(inputModel.getInviteRewardRuleList());
            // 被邀请人积分奖励
            entityForUpdate.setHasRewardBonusFriends(inputModel.isHasRewardBonusFriends());
            if (inputModel.getRewardBonusFriends() != null) entityForUpdate.setRewardBonusFriends(inputModel.getRewardBonusFriends());
            // 被邀请人券奖励
            entityForUpdate.setRewardCouponFriends(inputModel.isRewardCouponFriends());
            if (inputModel.getCouponRuleListFriends() != null) entityForUpdate.setCouponRuleListFriends(inputModel.getCouponRuleListFriends());
            // 被邀请人游戏奖励
            entityForUpdate.setRewardGameFriends(inputModel.isRewardGameFriends());
            if (inputModel.getRewardGameListFriends() != null) entityForUpdate.setRewardGameListFriends(ModelConverterUtil.toVos(inputModel.getRewardGameListFriends(), RewardGame.class));
            // 被邀请人团购奖励
            entityForUpdate.setRewardTuanFriends(inputModel.isRewardTuanFriends());
            if (inputModel.getRewardTuanListFriends() != null) entityForUpdate.setRewardTuanListFriends(ModelConverterUtil.toVos(inputModel.getRewardTuanListFriends(), Tuan.class));
            // 被邀请人满赠奖励
            entityForUpdate.setRewardManZengFriends(inputModel.isRewardManZengFriends());
            if (inputModel.getRewardManZengListFriends() != null) entityForUpdate.setRewardManZengListFriends(ModelConverterUtil.toVos(inputModel.getRewardManZengListFriends(), ManZeng.class));
            // 其他字段
            if (inputModel.getStatus() != null) entityForUpdate.setStatus(inputModel.getStatus());
            if (inputModel.getQrCodeId() != null) entityForUpdate.setQrCodeId(inputModel.getQrCodeId());
            if (inputModel.getBusinessConfigId() != null) entityForUpdate.setBusinessConfigId(inputModel.getBusinessConfigId());
            entityForUpdate.setItSelf(inputModel.isItSelf());
            if (inputModel.getInvitingCount() != null) entityForUpdate.setInvitingCount(inputModel.getInvitingCount());
            if (inputModel.getRewardUpperLimit() != null) entityForUpdate.setRewardUpperLimit(inputModel.getRewardUpperLimit());
            
            // 删除被移除的券
            var deleteCouponResult = deleteCoupon(entityForUpdate, inviteInfo);
            if (!deleteCouponResult.success()) {
                return ResponseModel.error(deleteCouponResult.errorMessage());
            }
            
            AtomicInteger cindex = new AtomicInteger(1);
            
            // 处理阶梯奖励规则
            if (entityForUpdate.getInviteRewardRuleList() != null && !entityForUpdate.getInviteRewardRuleList().isEmpty()) {
                List<PutInCouponEntity> updatePutInCouponList = new ArrayList<>();
                List<PutInCouponEntity> addPutInCouponList = new ArrayList<>();
                
                for (InviteRewardRule ruleModel : entityForUpdate.getInviteRewardRuleList()) {
                    // 生成规则编号（如果为空）
                    if (ruleModel.getInviteRewardRuleNo() == null || ruleModel.getInviteRewardRuleNo().isEmpty()) {
                        ruleModel.setInviteRewardRuleNo(generateInviteRewardRuleNo(inviteInfo.getMallId()));
                    }
                    
                    // 券相关操作
                    if (!Boolean.TRUE.equals(ruleModel.isRewardCoupon())) {
                        ruleModel.setCouponRuleList(new ArrayList<>());
                    }
                    
                    if (ruleModel.getCouponRuleList() != null && !ruleModel.getCouponRuleList().isEmpty()) {
                        // 调整库存
                        List<PutInCoupon> updateCoupons = ruleModel.getCouponRuleList().stream()
                            .filter(e -> e.getUpdatePutInCount() != null && e.getUpdatePutInCount() != 0)
                            .toList();
                        
                        if (!updateCoupons.isEmpty()) {
                            final List<PutInCouponEntity> updatePutInCouponsRef = updateCoupons.stream().map(e -> {
                                e.setThirdPartyItemId(cindex.getAndIncrement());
                                PutInCouponEntity entity = new PutInCouponEntity();
                                entity.setId(e.getPutId());
                                entity.setCardVoucherRuleID(e.getRuleId());
                                entity.seteDMaxGet(e.getRemainCount() + e.getUpdatePutInCount());
                                entity.setePMaxGet(e.getRemainCount() + e.getUpdatePutInCount());
                                entity.setIsEDMaxGetInfinite(true);
                                entity.setIsEPMaxGetInfinite(true);
                                entity.setPutInChannelID(18L);
                                entity.setStoreCount(e.getUpdatePutInCount());
                                entity.setThirdPartyID(ruleModel.getInviteRewardRuleNo());
                                entity.setThirdPartyItemID(String.valueOf(e.getThirdPartyItemId()));
                                entity.setThirdPartyName(entityForUpdate.getName());
                                entity.setType(4);
                                return entity;
                            }).toList();
                            
                            updatePutInCouponList.addAll(updatePutInCouponsRef);
                        }
                        
                        // 投放量不做调整
                        final List<PutInCoupon> unchangeCoupons = ruleModel.getCouponRuleList().stream()
                            .filter(e -> (e.getUpdatePutInCount() == null || e.getUpdatePutInCount() == 0) && e.getPutId() != null && e.getPutId() > 0)
                            .toList();
                        
                        if (!unchangeCoupons.isEmpty()) {
                            for (PutInCoupon unchangeCouponInfo : unchangeCoupons) {
                                InviteRewardRule dbRuleModel = inviteInfo.getInviteRewardRuleList().stream()
                                    .filter(e -> ruleModel.getInviteRewardRuleNo().equals(unchangeCouponInfo.getRuleId()))
                                    .findFirst()
                                    .orElse(null);
                                
                                if (dbRuleModel != null && dbRuleModel.getCouponRuleList() != null) {
                                    PutInCoupon couponInfo = dbRuleModel.getCouponRuleList().stream()
                                        .filter(e -> e.getRuleId().equals(unchangeCouponInfo.getRuleId()))
                                        .findFirst()
                                        .orElse(null);
                                    if (couponInfo != null) {
                                        unchangeCouponInfo.setRemainCount(couponInfo.getRemainCount());
                                        unchangeCouponInfo.setPutInCount(couponInfo.getPutInCount());
                                    }
                                }
                            }
                        }
                        
                        // 新增投放券
                        final List<PutInCoupon> addCoupons = ruleModel.getCouponRuleList().stream()
                            .filter(e -> e.getPutId() == null || e.getPutId() <= 0)
                            .toList();
                        
                        if (!addCoupons.isEmpty()) {
                            List<PutInCouponEntity> putInCoupons = addCoupons.stream().map(e -> {
                                e.setThirdPartyItemId(cindex.getAndIncrement());
                                PutInCouponEntity entity = new PutInCouponEntity();
                                entity.setCardVoucherRuleID(e.getRuleId());
                                entity.seteDMaxGet(e.getPutInCount());
                                entity.setePMaxGet(e.getPutInCount());
                                entity.setIsEDMaxGetInfinite(true);
                                entity.setIsEPMaxGetInfinite(true);
                                entity.setPutInChannelID(18L);
                                entity.setStoreCount(e.getPutInCount());
                                entity.setThirdPartyID(ruleModel.getInviteRewardRuleNo());
                                entity.setThirdPartyItemID(String.valueOf(e.getThirdPartyItemId()));
                                entity.setThirdPartyName(entityForUpdate.getName());
                                entity.setType(4);
                                return entity;
                            }).toList();
                            
                            addPutInCouponList.addAll(putInCoupons);
                        }
                    }
                }
                
                // 统一投放券处理
                if (!updatePutInCouponList.isEmpty() || !addPutInCouponList.isEmpty()) {
                    var putInRes = clientCoupon.putInCouponBatch(buildPutInCouponsParam(
                            inviteInfo.getMallId(), addPutInCouponList, updatePutInCouponList, null));
                    
                    if (putInRes.getCode() != 1 || putInRes.getData() == null) {
                        return ResponseModel.error("券投放失败" + putInRes.getMessage());
                    }
                    
                    if (putInRes.getData().getFailKey() != null && !putInRes.getData().getFailKey().isEmpty()) {
                        return ResponseModel.error("券投放失败" + putInRes.getMessage());
                    }
                    
                    // 更新投放ID
                    for (var entry : putInRes.getData().getItemResult().entrySet()) {
                        for (InviteRewardRule ruleModelItem : entityForUpdate.getInviteRewardRuleList()) {
                            if (ruleModelItem.getCouponRuleList() != null && !ruleModelItem.getCouponRuleList().isEmpty()) {
                                PutInCoupon putInCoupon = ruleModelItem.getCouponRuleList().stream()
                                    .filter(e -> (ruleModelItem.getInviteRewardRuleNo() + e.getThirdPartyItemId()).equals(entry.getKey())
                                        && e.getRuleId().equals(entry.getValue().getCardVoucherRuleID()))
                                    .findFirst()
                                    .orElse(null);
                                
                                if (putInCoupon != null) {
                                    if (putInCoupon.getPutId() == null || putInCoupon.getPutId() <= 0) {
                                        putInCoupon.setPutId(entry.getValue().getPutInID());
                                    } else {
                                        putInCoupon.setRemainCount(putInCoupon.getRemainCount() + putInCoupon.getUpdatePutInCount());
                                        putInCoupon.setPutInCount(putInCoupon.getPutInCount() + putInCoupon.getUpdatePutInCount());
                                    }
                                }
                            }
                        }
                    }
                }
            }
            
            // 处理受邀请人券
            if (!Boolean.TRUE.equals(entityForUpdate.isRewardCouponFriends())) {
                entityForUpdate.setCouponRuleListFriends(new ArrayList<>());
            }
            
            if (entityForUpdate.getCouponRuleListFriends() != null && !entityForUpdate.getCouponRuleListFriends().isEmpty()) {
                List<PutInCouponEntity> updatePutInCouponList = new ArrayList<>();
                List<PutInCouponEntity> addPutInCouponList = new ArrayList<>();
                
                // 调整库存
                List<PutInCoupon> updateCoupons = entityForUpdate.getCouponRuleListFriends().stream()
                    .filter(e -> e.getUpdatePutInCount() != null && e.getUpdatePutInCount() != 0)
                    .toList();
                
                if (!updateCoupons.isEmpty()) {
                    List<PutInCouponEntity> updatePutInCoupons = updateCoupons.stream().map(e -> {
                        e.setThirdPartyItemId(cindex.getAndIncrement());
                        PutInCouponEntity entity = new PutInCouponEntity();
                        entity.setId(e.getPutId());
                        entity.setCardVoucherRuleID(e.getRuleId());
                        entity.seteDMaxGet(e.getRemainCount() + e.getUpdatePutInCount());
                        entity.setePMaxGet(e.getRemainCount() + e.getUpdatePutInCount());
                        entity.setIsEDMaxGetInfinite(true);
                        entity.setIsEPMaxGetInfinite(true);
                        entity.setPutInChannelID(18L);
                        entity.setStoreCount(e.getUpdatePutInCount());
                        entity.setThirdPartyID(entityForUpdate.getActivityNo());
                        entity.setThirdPartyItemID(String.valueOf(e.getThirdPartyItemId()));
                        entity.setThirdPartyName(entityForUpdate.getName());
                        entity.setType(4);
                        return entity;
                    }).toList();
                    
                    updatePutInCouponList.addAll(updatePutInCoupons);
                }
                
                // 投放量不做调整
                List<PutInCoupon> unchangeCoupons = entityForUpdate.getCouponRuleListFriends().stream()
                    .filter(e -> (e.getUpdatePutInCount() == null || e.getUpdatePutInCount() == 0) && e.getPutId() != null && e.getPutId() > 0)
                    .toList();
                
                if (!unchangeCoupons.isEmpty()) {
                    for (PutInCoupon unchangeCouponInfo : unchangeCoupons) {
                        PutInCoupon couponInfo = inviteInfo.getCouponRuleListFriends().stream()
                            .filter(e -> e.getRuleId().equals(unchangeCouponInfo.getRuleId()))
                            .findFirst()
                            .orElse(null);
                        if (couponInfo != null) {
                            unchangeCouponInfo.setRemainCount(couponInfo.getRemainCount());
                            unchangeCouponInfo.setPutInCount(couponInfo.getPutInCount());
                        }
                    }
                }
                
                // 新增投放券
                List<PutInCoupon> addCoupons = entityForUpdate.getCouponRuleListFriends().stream()
                    .filter(e -> e.getPutId() == null || e.getPutId() <= 0)
                    .toList();
                
                if (!addCoupons.isEmpty()) {
                    List<PutInCouponEntity> putInCoupons = addCoupons.stream().map(e -> {
                        e.setThirdPartyItemId(cindex.getAndIncrement());
                        PutInCouponEntity entity = new PutInCouponEntity();
                        entity.setCardVoucherRuleID(e.getRuleId());
                        entity.seteDMaxGet(e.getPutInCount());
                        entity.setePMaxGet(e.getPutInCount());
                        entity.setIsEDMaxGetInfinite(true);
                        entity.setIsEPMaxGetInfinite(true);
                        entity.setPutInChannelID(18L);
                        entity.setStoreCount(e.getPutInCount());
                        entity.setThirdPartyID(entityForUpdate.getActivityNo());
                        entity.setThirdPartyItemID(String.valueOf(e.getThirdPartyItemId()));
                        entity.setThirdPartyName(entityForUpdate.getName());
                        entity.setType(4);
                        return entity;
                    }).toList();
                    
                    addPutInCouponList.addAll(putInCoupons);
                }
                
                // 统一券投放处理
                if (!updatePutInCouponList.isEmpty() || !addPutInCouponList.isEmpty()) {
                    var putInRes = clientCoupon.putInCouponBatch(buildPutInCouponsParam(
                            inviteInfo.getMallId(), addPutInCouponList, updatePutInCouponList, null));
                    
                    if (putInRes.getCode() != 1 || putInRes.getData() == null) {
                        return ResponseModel.error("受邀请人券投放失败" + putInRes.getMessage());
                    }
                    
                    if (putInRes.getData().getFailKey() != null && !putInRes.getData().getFailKey().isEmpty()) {
                        return ResponseModel.error("受邀请人券投放失败" + putInRes.getMessage());
                    }
                    
                    // 更新投放ID
                    for (var entry : putInRes.getData().getItemResult().entrySet()) {
                        if (entityForUpdate.getCouponRuleListFriends() != null && !entityForUpdate.getCouponRuleListFriends().isEmpty()) {
                            PutInCoupon putInCoupon = entityForUpdate.getCouponRuleListFriends().stream()
                                .filter(e -> (entityForUpdate.getActivityNo() + e.getThirdPartyItemId()).equals(entry.getKey())
                                    && e.getRuleId().equals(entry.getValue().getCardVoucherRuleID()))
                                .findFirst()
                                .orElse(null);
                            if (putInCoupon != null) {
                                if (putInCoupon.getPutId() == null || putInCoupon.getPutId() <= 0) {
                                    putInCoupon.setPutId(entry.getValue().getPutInID());
                                } else {
                                    putInCoupon.setRemainCount(putInCoupon.getRemainCount() + putInCoupon.getUpdatePutInCount());
                                    putInCoupon.setPutInCount(putInCoupon.getPutInCount() + putInCoupon.getUpdatePutInCount());
                                }
                            }
                        }
                    }
                }
            }
            
            // 更新活动信息（使用 saveEntity 方法自动跟踪变更）
            invitingActivityRepository.saveEntity(entityForUpdate);
            
            // 处理企微配置状态变更
            if (entityForUpdate.getBusinessConfigId() != null && inviteInfo.getBusinessConfigId() != null
                && !inviteInfo.getBusinessConfigId().equals(entityForUpdate.getBusinessConfigId())) {
                // 冻结旧企微配置状态
                businessConfigUpdateStatus(inviteInfo.getBusinessConfigId(), inviteInfo.getId(), 2);
                // 激活新企微配置状态
                businessConfigUpdateStatus(entityForUpdate.getBusinessConfigId(), entityForUpdate.getId(), 1);
            } else if (entityForUpdate.getBusinessConfigId() != null && inviteInfo.getBusinessConfigId() == null) {
                // 激活企微配置状态
                businessConfigUpdateStatus(entityForUpdate.getBusinessConfigId(), entityForUpdate.getId(), 1);
            }
            
            // 如果状态是上线，更新其他活动为下线
            if (entityForUpdate.getStatus() != null && entityForUpdate.getStatus() == InviteStatus.ON_LINE.getCode()) {
                if(inviteInfo.getActivityType() == InviteActivityType.STUDENT_INVITE.getCode()){
                    updateStudentInvitingActivityOffline(inviteInfo.getMallId(), inviteInfo.getId());
                }else{
                    updateInvitingActivityOffline(inviteInfo.getMallId(), inviteInfo.getId());
                }
            }
            
            return ResponseModel.success(null);
            
        } catch (Exception ex) {
            logger.error("编辑邀新活动失败", ex);
            return ResponseModel.error(ex.getMessage());
        }
    }
    
    /**
     * 删除券，调用券中心客户端
     * 对应 C# DeleteCoupon 方法
     *
     * @param newActivity 新的活动信息
     * @param oldActivity 原有活动信息
     * @return 操作结果
     */
    private DeleteCouponResult deleteCoupon(InvitingActivity newActivity, InvitingActivity oldActivity) {
        List<PutInCouponEntity> deleteList = new ArrayList<>();
        
        // 数据处理
        if (oldActivity.getInviteRewardRuleList() == null) {
            oldActivity.setInviteRewardRuleList(new ArrayList<>());
        }
        if (newActivity.getInviteRewardRuleList() == null) {
            newActivity.setInviteRewardRuleList(new ArrayList<>());
        }
        if (!Boolean.TRUE.equals(newActivity.isRewardCoupon()) || newActivity.getCouponRuleList() == null) {
            newActivity.setCouponRuleList(new ArrayList<>());
        }
        if (!Boolean.TRUE.equals(oldActivity.isRewardCoupon()) || oldActivity.getCouponRuleList() == null) {
            oldActivity.setCouponRuleList(new ArrayList<>());
        }
        if (!Boolean.TRUE.equals(newActivity.isRewardCouponFriends())) {
            newActivity.setCouponRuleListFriends(new ArrayList<>());
        }
        if (!Boolean.TRUE.equals(oldActivity.isRewardCouponFriends())) {
            oldActivity.setCouponRuleListFriends(new ArrayList<>());
        }
        
        // 处理阶梯奖励规则中的券删除
        if (oldActivity.getInviteRewardRuleList() != null && !oldActivity.getInviteRewardRuleList().isEmpty()) {
            // 被删除的规则 - 使用 InviteRewardRuleNo 比较（对应 InviteRewardRuleComparer）
            List<InviteRewardRule> oldInviteRewardRuleList = oldActivity.getInviteRewardRuleList();
            List<InviteRewardRule> newInviteRewardRuleList = newActivity.getInviteRewardRuleList();
            List<InviteRewardRule> exceptList = oldInviteRewardRuleList.stream()
                .filter(oldRule -> newInviteRewardRuleList.stream()
                    .noneMatch(newRule -> StringUtils.equals(newRule.getInviteRewardRuleNo(), oldRule.getInviteRewardRuleNo())))
                .toList();
            
            for (InviteRewardRule ruleModel : exceptList) {
                if (Boolean.TRUE.equals(ruleModel.isRewardCoupon())
                    && ruleModel.getCouponRuleList() != null && !ruleModel.getCouponRuleList().isEmpty()) {
                    for (PutInCoupon item : ruleModel.getCouponRuleList()) {
                        PutInCouponEntity entity = new PutInCouponEntity();
                        entity.setCardVoucherRuleID(item.getRuleId());
                        entity.setId(item.getPutId());
                        entity.setPutInChannelID(18L);
                        entity.setThirdPartyID(newActivity.getActivityNo());
                        entity.setThirdPartyItemID(ruleModel.getInviteRewardRuleNo() + "_" + item.getRuleId());
                        entity.setThirdPartyName(newActivity.getName());
                        entity.setType(4);
                        deleteList.add(entity);
                    }
                }
            }
            
            // 没有被删除的老规则
            List<InviteRewardRule> remainingOldRules = oldInviteRewardRuleList.stream()
                .filter(oldRule -> exceptList.stream()
                    .noneMatch(exceptRule -> StringUtils.equals(exceptRule.getInviteRewardRuleNo(), oldRule.getInviteRewardRuleNo())))
                .toList();
            
            for (InviteRewardRule oldRuleItem : remainingOldRules) {
                InviteRewardRule ruleItem = newInviteRewardRuleList.stream()
                    .filter(x -> StringUtils.equals(x.getInviteRewardRuleNo(), oldRuleItem.getInviteRewardRuleNo()))
                    .findFirst()
                    .orElse(null);
                
                if (ruleItem != null) {
                    if (!Boolean.TRUE.equals(oldRuleItem.isRewardCoupon()) || oldRuleItem.getCouponRuleList() == null) {
                        oldRuleItem.setCouponRuleList(new ArrayList<>());
                    }
                    if (!Boolean.TRUE.equals(ruleItem.isRewardCoupon()) || ruleItem.getCouponRuleList() == null) {
                        ruleItem.setCouponRuleList(new ArrayList<>());
                    }
                    
                    // 被删除的券 - 使用 PutID 比较（对应 PutInCouponComparer）
                    if (oldRuleItem.getCouponRuleList() != null && !oldRuleItem.getCouponRuleList().isEmpty()
                        && ruleItem.getCouponRuleList() != null && !ruleItem.getCouponRuleList().isEmpty()) {
                        List<PutInCoupon> exceptCouponList = oldRuleItem.getCouponRuleList().stream()
                            .filter(oldCoupon -> oldCoupon.getPutId() != null && oldCoupon.getPutId() > 0
                                && ruleItem.getCouponRuleList().stream()
                                    .noneMatch(newCoupon ->
                                        newCoupon.getPutId() != null && newCoupon.getPutId() > 0 &&
                                        newCoupon.getPutId().equals(oldCoupon.getPutId())))
                            .toList();
                        
                        for (PutInCoupon item : exceptCouponList) {
                            PutInCouponEntity entity = new PutInCouponEntity();
                            entity.setCardVoucherRuleID(item.getRuleId());
                            entity.setId(item.getPutId());
                            entity.setPutInChannelID(18L);
                            entity.setThirdPartyID(newActivity.getActivityNo());
                            entity.setThirdPartyItemID(oldRuleItem.getInviteRewardRuleNo() + "_" + item.getRuleId());
                            entity.setThirdPartyName(newActivity.getName());
                            entity.setType(4);
                            deleteList.add(entity);
                        }
                    }
                }
            }
        }
        
        // 处理非阶梯奖励的券删除 - 使用 PutID 比较（对应 PutInCouponComparer）
        if (oldActivity.getCouponRuleList() != null && !oldActivity.getCouponRuleList().isEmpty()) {
            List<PutInCoupon> deleteCouponList = oldActivity.getCouponRuleList().stream()
                .filter(oldCoupon -> oldCoupon.getPutId() != null && oldCoupon.getPutId() > 0
                    && newActivity.getCouponRuleList().stream()
                        .noneMatch(newCoupon ->
                            newCoupon.getPutId() != null && newCoupon.getPutId() > 0 &&
                            newCoupon.getPutId().equals(oldCoupon.getPutId())))
                .toList();
            
            for (PutInCoupon item : deleteCouponList) {
                PutInCouponEntity entity = new PutInCouponEntity();
                entity.setCardVoucherRuleID(item.getRuleId());
                entity.setId(item.getPutId());
                entity.setPutInChannelID(18L);
                entity.setThirdPartyID(newActivity.getActivityNo());
                entity.setThirdPartyItemID(newActivity.getActivityNo() + "_" + item.getRuleId());
                entity.setThirdPartyName(newActivity.getName());
                entity.setType(4);
                deleteList.add(entity);
            }
        }
        
        // 处理受邀请人券删除 - 使用 PutID 比较（对应 PutInCouponComparer）
        if (oldActivity.getCouponRuleListFriends() != null && !oldActivity.getCouponRuleListFriends().isEmpty()) {
            List<PutInCoupon> deleteCouponList = oldActivity.getCouponRuleListFriends().stream()
                .filter(oldCoupon -> oldCoupon.getPutId() != null && oldCoupon.getPutId() > 0
                    && newActivity.getCouponRuleListFriends().stream()
                        .noneMatch(newCoupon ->
                            newCoupon.getPutId() != null && newCoupon.getPutId() > 0 &&
                            newCoupon.getPutId().equals(oldCoupon.getPutId())))
                .toList();
            
            for (PutInCoupon item : deleteCouponList) {
                PutInCouponEntity entity = new PutInCouponEntity();
                entity.setCardVoucherRuleID(item.getRuleId());
                entity.setId(item.getPutId());
                entity.setPutInChannelID(18L);
                entity.setThirdPartyID(newActivity.getActivityNo());
                entity.setThirdPartyItemID(newActivity.getActivityNo() + "_" + item.getRuleId());
                entity.setThirdPartyName(newActivity.getName());
                entity.setType(4);
                deleteList.add(entity);
            }
        }
        
        // 执行券删除操作
        if (!deleteList.isEmpty()) {
            var putInRes = clientCoupon.putInCouponBatch(buildPutInCouponsParam(
                newActivity.getMallId(), null, null, deleteList));
            
            if (putInRes.getCode() != 1) {
                return new DeleteCouponResult(false, "券删除失败" + putInRes.getMessage());
            }
            
            if (putInRes.getData().getFailKey() != null && !putInRes.getData().getFailKey().isEmpty()) {
                return new DeleteCouponResult(false, "券删除失败" + putInRes.getMessage());
            }
        }
        
        return new DeleteCouponResult(true, "");
    }
    
    /**
     * 券删除操作结果
     */
    private static class DeleteCouponResult {
        private final boolean success;
        private final String errorMessage;
        
        public DeleteCouponResult(boolean success, String errorMessage) {
            this.success = success;
            this.errorMessage = errorMessage;
        }
        
        public boolean success() {
            return success;
        }
        
        public String errorMessage() {
            return errorMessage;
        }
    }

    /**
     * 检查是否有在线的邀新活动
     * 对应 C# IsHasOnlineActivity 方法
     *
     * @param mallId 商场ID
     * @param id 活动ID（可选，用于排除当前活动）
     * @return true-存在在线活动，false-不存在
     */
    public ResponseModel<Boolean>  isHasOnlineActivity(Long mallId, Long id) {
        try {
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("Status").is(InviteStatus.ON_LINE.getCode());

            // 如果提供了活动ID，排除该活动
            if (id != null && id > 0) {
                criteria = criteria.and(DBConsts.ID).ne(id);
            }

            // 查询是否存在在线活动
            boolean isExist = invitingActivityRepository.exist(new Query(criteria));
            return ResponseModel.success(isExist);

        } catch (Exception ex) {
            logger.error("检查在线活动失败: mallId={}, id={}", mallId, id, ex);
            return ResponseModel.error(ex.getMessage());
        }
    }

    /**
     * 更新邀新活动状态
     * 对应 C# ChangeInviteActivityStatus 方法
     *
     * @param mallId 商场ID
     * @param id 活动ID
     * @param status 状态值（2-上线，其他-下线）
     * @return 操作结果
     */
    public ResponseModel<Boolean> changeInviteActivityStatus(Long mallId, Long id, Long status) {
        try {
            if (id == null || id <= 0 || status == null) {
                return ResponseModel.error("参数不完整");
            }

            // 获取活动信息
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.ID).is(id);
            InvitingActivity inviteInfo = invitingActivityRepository.queryOne(criteria);

            if (inviteInfo == null) {
                return ResponseModel.error("编辑的邀请活动不存在");
            }

            // 使用代理对象跟踪变更
            InvitingActivity entityForUpdate = inviteInfo.ProxyClass();
            
            // 设置状态
            if (status == 2) {
                entityForUpdate.setStatus(InviteStatus.ON_LINE.getCode());
            } else {
                entityForUpdate.setStatus(InviteStatus.OFF_LINE.getCode());
            }

            // 更新时间
            entityForUpdate.setUpdateTime(LocalDateTime.now());
            entityForUpdate.setUpdatorId(getCurrUser().getId());
            entityForUpdate.setUpdator(getCurrUser().getName());

            // 保存变更
            invitingActivityRepository.saveEntity(entityForUpdate);

            // 如果是上线状态，更新其他活动为下线
            if (inviteInfo.getStatus() == InviteStatus.ON_LINE.getCode()) {
                // 根据活动类型选择不同的下线逻辑
                if (entityForUpdate.getActivityType() != null && inviteInfo.getActivityType() == InviteActivityType.STUDENT_INVITE.getCode()) {
                    // 学生邀新活动：将其他学生邀新活动设为下线
                    updateStudentInvitingActivityOffline(mallId, id);
                } else {
                    // 普通邀新活动：将其他非学生邀新活动设为下线
                    updateInvitingActivityOffline(mallId, id);
                }
            }

            return ResponseModel.success(null);

        } catch (Exception ex) {
            logger.error("更新邀新活动状态失败: mallId={}, id={}, status={}", mallId, id, status, ex);
            return ResponseModel.error(ex.getMessage());
        }
    }

    /**
     * 更新学生邀新活动上线状态
     * 对应 C# UpdateStudentInvitingActivityOffline
     * 将同一商场下其他学生邀新活动设置为下线状态
     * @param mallId 商场ID
     * @param activityId 当前活动ID
     */
    private void updateStudentInvitingActivityOffline(Long mallId, Long activityId) {
        try {
            // 构建查询条件：同一商场、不同ID、学生邀新活动
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.ID).ne(activityId)
                .and("ActivityType").is(InviteActivityType.STUDENT_INVITE.getCode()); // 学生邀新类型为3
            
            // 构建更新条件：状态设置为下线
            Update update = new Update().set("Status", InviteStatus.OFF_LINE.getCode());
            
            // 执行批量更新
            var updateResult = invitingActivityRepository.getMongoTemplate()
                .updateMulti(Query.query(criteria), update, InvitingActivity.class);
            
            logger.info("更新学生邀新活动上线状态完成: mallId={}, activityId={}, 修改数量={}",
                mallId, activityId, updateResult.getModifiedCount());
        } catch (Exception ex) {
            logger.error("更新学生邀新活动上线状态异常: mallId={}, activityId={}",
                mallId, activityId, ex);
        }
    }

}