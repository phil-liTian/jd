package com.jd.mallcoo.invitelease.mp.core.service;

import com.jd.mallcoo.invitelease.common.Pager;
import com.jd.mallcoo.invitelease.common.enums.InviteRecordType;
import com.jd.mallcoo.invitelease.common.utils.ModelConverterUtil;
import com.jd.mallcoo.invitelease.mp.contract.base.BasePageRequest;
import com.jd.mallcoo.invitelease.mp.contract.base.ResponseModel;
import com.jd.mallcoo.invitelease.mp.contract.response.InvitingActivityDto;
import com.jd.mallcoo.invitelease.mp.contract.response.InvitingRecordDto;
import com.jd.mallcoo.invitelease.mp.contract.response.InvitingRewardLogDto;
import com.jd.mallcoo.invitelease.mp.contract.response.RewardedDetailResponse;
import com.jd.mallcoo.invitelease.mp.core.repository.mongo.invite.InvitingActivityRepository;
import com.jd.mallcoo.invitelease.mp.core.repository.mongo.invite.InvitingRecordRepository;
import com.jd.mallcoo.invitelease.mp.core.repository.mongo.invite.InvitingRewardLogRepository;
import com.jd.mallcoo.invitelease.mp.core.service.InvitingActivityService;
import com.jd.mallcoo.invitelease.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.invitelease.pojo.mongo.invite.InvitingActivity;
import com.jd.mallcoo.invitelease.pojo.mongo.invite.InvitingRecord;
import com.jd.mallcoo.invitelease.pojo.mongo.invite.InvitingRewardLog;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.List;

@Service
public class InvitingRecordService extends ServiceBase {

    @Autowired
    InvitingRecordRepository recordRepository;

    @Autowired
    InvitingRewardLogRepository rewardLogRepository;
    @Autowired
    private InvitingActivityRepository invitingActivityRepository;

    /**
     * 获取邀请记录列表
     * 对应 C# GeInvitingRecordList 方法
     *
     * @param mallId 商场ID
     * @param name 活动名称（可选）
     * @param status 邀请状态（可选）
     * @param iuid 邀请人ID（可选）
     * @param imobile 邀请人手机号（可选）
     * @param inviteType 邀请类型（可选）4-企微邀新 5-学生邀新 其他-普通邀新
     * @param iid 邀请活动ID（可选）
     * @param startDate 开始时间（可选）
     * @param endDate 结束时间（可选）
     * @param pageIndex 页码
     * @param pageSize 页大小
     * @return 包含总数和列表的Map对象
     */
    public ResponseModel<Pager<InvitingRecordDto>> getInvitingRecordList(Long mallId, String name, Integer status,
                                                                         Long iuid, String imobile, Integer inviteType, Long iid,
                                                                         LocalDateTime startDate, LocalDateTime endDate, Integer pageIndex, Integer pageSize, Boolean isExport) {
        
        // 构建查询条件
        Criteria criteria = Criteria.where("MallID").is(mallId);
        
        // 活动名称模糊查询
        if (name != null && !name.trim().isEmpty()) {
            criteria = criteria.and("ActivityName").regex(name, "i");
        }
        
        // 邀请状态精确匹配
        if (status != null) {
            criteria = criteria.and("RewardStatus").is(status);
        }
        
        // 邀请人ID
        if (iuid != null && iuid > 0) {
            criteria = criteria.and("InviteUID").is(iuid);
        }
        
        // 邀请人手机号模糊查询
        if (imobile != null && !imobile.trim().isEmpty()) {
            criteria = criteria.and("InviteMobile").is(imobile);
        }
        
        // 邀请类型过滤
        if (inviteType != null && inviteType >= 0) {
            if (inviteType == 4) {
                // 企微邀新
                criteria = criteria.and("InviteType").is(InviteRecordType.WX_INVITE.getCode());
            } else if (inviteType == 5) {
                // 学生邀新
                criteria = criteria.and("InviteType").is(InviteRecordType.STUDENT_INVITE.getCode());
            } else {
                // 普通邀新（不是企微也不是学生）
                criteria = criteria.and("InviteType").nin(InviteRecordType.WX_INVITE.getCode(), InviteRecordType.STUDENT_INVITE.getCode());
            }
        }
        
        // 邀请活动ID
        if (iid != null && iid > 0) {
            criteria = criteria.and("ActivityID").is(iid);
        }
        
        // 开始时间过滤
        if (startDate != null) {
            criteria = criteria.and("InviteTime").gte(startDate.toLocalDate());
        }
        
        // 结束时间过滤（C# 是 endDate + 1 天，所以用 lt）
        if (endDate != null) {
            criteria = criteria.and("InviteTime").lt(endDate.toLocalDate().plusDays(1));
        }

        var request = new BasePageRequest();
        request.setPageIndex(pageIndex);
        request.setPageSize(pageSize);
        var response = recordRepository.getPageList(criteria, request, DBConsts.ID, Sort.Direction.DESC, InvitingRecordDto.class);

        if(!CollectionUtils.isEmpty(response.getData())){
            response.getData().forEach(item -> {
                if(isExport){
                    if (isDataPermissionSensitiveFieldExport()) {
                        if(isDataPermissionSensitiveFieldForMobile()){
                            item.setInviteMobile(replaceWithSpecialChars(item.getInviteMobile()));
                            item.setBeInviteMobile(replaceWithSpecialChars(item.getBeInviteMobile()));
                        }
                    }
                }else{
                    if (isDataPermissionSensitiveFieldQuery()) {
                        if(isDataPermissionSensitiveFieldForMobile()){
                            item.setInviteMobile(replaceWithSpecialChars(item.getInviteMobile()));
                            item.setBeInviteMobile(replaceWithSpecialChars(item.getBeInviteMobile()));
                        }
                    }
                }

            });
        }

        return ResponseModel.success(response);

    }


    /**
     * 获取奖励详情
     * 对应 C# Reward 方法
     *
     * @param mallId 商场ID
     * @param rid 邀请记录ID
     * @return 包含记录、活动和奖励日志的响应
     */
    public ResponseModel<RewardedDetailResponse> getRewardDetail(Long mallId, Long rid) {
        // 根据商场ID和记录ID查询邀请记录
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.ID).is(rid);
        InvitingRecord record = recordRepository.queryOne(criteria);

        if (record == null) {
            return ResponseModel.error("邀请记录不存在");
        }

        // 获取活动信息
        Criteria activityCriteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.ID).is(record.getActivityId());
        InvitingActivity activity = invitingActivityRepository.queryOne(activityCriteria);
        if (activity == null) {
            return ResponseModel.error("邀新活动不存在");
        }

        // 获取奖励日志列表
        Criteria logCriteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("RecordIDList").in(rid);
        List<InvitingRewardLog> rewardLogs = rewardLogRepository.query(new Query(logCriteria));

        // 对隐私字段进行加密
        if (isDataPermissionSensitiveFieldQuery()) {
            if (isDataPermissionSensitiveFieldForMobile()) {
                if (record.getInviteMobile() != null && !record.getInviteMobile().trim().isEmpty()) {
                    record.setInviteMobile(replaceWithSpecialChars(record.getInviteMobile(), 3, 3, '*', true));
                }
                if (record.getBeInviteMobile() != null && !record.getBeInviteMobile().trim().isEmpty()) {
                    record.setBeInviteMobile(replaceWithSpecialChars(record.getBeInviteMobile(), 3, 3, '*', true));
                }
                // 对奖励日志中的隐私字段进行加密
                for (InvitingRewardLog log : rewardLogs) {
                    if (log.getInviteMobile() != null && !log.getInviteMobile().trim().isEmpty()) {
                        log.setInviteMobile(replaceWithSpecialChars(log.getInviteMobile(), 3, 43, '*', true));
                    }
                }
            }
        }




        // 组装返回结果
        RewardedDetailResponse response = new RewardedDetailResponse();
        response.setRecord(ModelConverterUtil.toVo(record, InvitingRecordDto.class));
        response.setActivity(ModelConverterUtil.toVo(activity, InvitingActivityDto.class));
        response.setRewardLogs(ModelConverterUtil.toVos(rewardLogs, InvitingRewardLogDto.class));

        return ResponseModel.success(response);
    }

}
