package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.GradeChangeTypeEnum;
import com.jd.mallcoo.crm.enums.GradeTypeEnum;
import com.jd.mallcoo.crm.pojo.BonusClearRemindInform;
import com.jd.mallcoo.crm.pojo.GradeRecord;
import com.jd.mallcoo.crm.pojo.GradeRecordRemark;
import com.jd.mallcoo.crm.pojo.Member;
import com.jd.mallcoo.crm.repository.dao.GradeRecordMapper;
import com.jd.mallcoo.crm.repository.dao.GradeRecordRemarkMapper;
import com.jd.mallcoo.crm.repository.dao.MemberMapper;
import org.apache.ibatis.annotations.Param;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.time.temporal.ChronoUnit;
import java.util.List;

/**
 * @author zzc
 */
@Repository
public class GradeRecordRepository {
    @Resource
    private GradeRecordMapper gradeRecordMapper;
    @Resource
    private MemberMapper memberMapper;

    @Resource
    private GradeRecordRemarkMapper gradeRecordRemarkMapper;

    /**
     * @param memberPoolId
     * @param userId
     * @return
     */
    public List<GradeRecord> getByMemberPoolIdAndUserId(Long memberPoolId, Long userId) {
        LambdaQueryWrapper<GradeRecord> queryWrapper = new QueryWrapper<GradeRecord>().lambda();
        queryWrapper.eq(GradeRecord::getMemberPoolId, memberPoolId);
        queryWrapper.eq(GradeRecord::getUserId, userId);
        queryWrapper.eq(GradeRecord::getBizStatus, BizStatusEnum.NORMAL.getCode());
        List<GradeRecord> list = gradeRecordMapper.selectList(queryWrapper);
        return list;
    }

    public int insert(GradeRecord gradeRecord, String biRemark) {
        int i = gradeRecordMapper.insert(gradeRecord);
        GradeRecordRemark gradeRecordRemark = new GradeRecordRemark();
        //gradeRecordRemark.setId(0L);
        gradeRecordRemark.setGroupId(gradeRecord.getGroupId());
        gradeRecordRemark.setMemberPoolId(gradeRecord.getMemberPoolId());
        gradeRecordRemark.setGrId(gradeRecord.getId());
        gradeRecordRemark.setBiRemark(biRemark);
        gradeRecordRemark.setCreaterId(gradeRecord.getCreaterId());
        gradeRecordRemark.setCreater(gradeRecord.getCreater());
        gradeRecordRemark.setCreateTime(LocalDateTime.now());
        gradeRecordRemark.setUpdaterId(gradeRecord.getUpdaterId());
        gradeRecordRemark.setUpdater(gradeRecord.getUpdater());
        gradeRecordRemark.setUpdateTime(LocalDateTime.now());
        gradeRecordRemark.setLatestTime(LocalDateTime.now());
        gradeRecordRemark.setBizStatus(BizStatusEnum.NORMAL.getCode());
        gradeRecordRemark.setIsDelete(0);
        gradeRecordRemarkMapper.insert(gradeRecordRemark);
        return i;
    }

    //region 查询会员降级记录（降级重算使用）

    /**
     * 查询会员降级记录（降级重算使用）
     *
     * @param memberPoolId
     * @param userId
     * @param memberId
     * @return
     */
    public List<GradeRecord> getUserDeRecord(long memberPoolId, long userId, long memberId) {
        LambdaQueryWrapper<GradeRecord> queryWrapper = new QueryWrapper<GradeRecord>().lambda();
        queryWrapper.eq(GradeRecord::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(GradeRecord::getIsInvalid, 0)
                .eq(GradeRecord::getUserId, userId)
                .eq(GradeRecord::getMemberId, memberId)
                .eq(GradeRecord::getMemberPoolId, memberPoolId)
                .eq(GradeRecord::getGradeType, GradeTypeEnum.DEGRADE.getCode());
        List<GradeRecord> list = gradeRecordMapper.selectList(queryWrapper);
        return list;
    }
    //endregion

    public GradeRecord getOneGradeRecord(long memberPoolId, long userId, long memberId, LocalDateTime calculateTime) {
        LambdaQueryWrapper<GradeRecord> queryWrapper = new QueryWrapper<GradeRecord>().lambda();
        queryWrapper.eq(GradeRecord::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(GradeRecord::getIsInvalid, 0)
                .eq(GradeRecord::getUserId, userId)
                .eq(GradeRecord::getMemberId, memberId)
                .eq(GradeRecord::getMemberPoolId, memberPoolId)
                .and(t -> t.gt(GradeRecord::getCreateTime, calculateTime).or().gt(GradeRecord::getEndTime, calculateTime))
                .last("limit 1");
        return gradeRecordMapper.selectOne(queryWrapper);
    }

    //region 升降级操作的时候查询用户升降级记录

    /**
     * 升降级操作的时候查询用户升降级记录
     *
     * @param memberPoolId
     * @param userId
     * @param cardTypeId
     * @param createTime
     * @return
     */
    public GradeRecord getGradeRecord(Long memberPoolId, Long userId, Long cardTypeId, LocalDateTime createTime) {
        LambdaQueryWrapper<GradeRecord> queryWrapper = new QueryWrapper<GradeRecord>().lambda();
        queryWrapper.eq(GradeRecord::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .ne(GradeRecord::getIsInvalid, true);
        ;
        if (memberPoolId != null) {
            queryWrapper.eq(GradeRecord::getMemberPoolId, memberPoolId);
        }
        if (userId != null) {
            queryWrapper.eq(GradeRecord::getUserId, userId);
        }
        if (cardTypeId != null) {
            queryWrapper.eq(GradeRecord::getCardTypeAfterId, cardTypeId);
        }
        if (createTime != null) {
            queryWrapper.lt(GradeRecord::getCreateTime, createTime);
        }
        queryWrapper.orderByDesc(GradeRecord::getCreateTime).orderByDesc(GradeRecord::getIsRecalculateCreate);//.orderByDesc(p -> p.getCreateTime()).orderByDesc(p -> p.getIsRecalculateCreate());
//        Page<GradeRecord> page = new Page<>(1, 1);
//        var pageObj = gradeRecordMapper.selectPage(page, queryWrapper);
//        List<GradeRecord> list = pageObj.getRecords();
        queryWrapper.last("limit 1");
        List<GradeRecord> list = gradeRecordMapper.selectList(queryWrapper);

        // var list = gradeRecordMapper.selectList(queryWrapper);
        //list = list.stream().sorted(Comparator.comparing(GradeRecord::getEndTime).reversed()).sorted(Comparator.comparing(GradeRecord::getCreateTime).reversed()).sorted(Comparator.comparing(GradeRecord::getIsRecalculateCreate).reversed()).collect(Collectors.toList());
        var obj = list.stream().findFirst().orElse(null);
        return obj;
    }
    //endregion

    /**
     * 查询开卡记录
     *
     * @param memberPoolId
     * @param userId
     * @return
     */
    public GradeRecord getGradeRecordCreateCard(Long memberPoolId, Long userId) {
        LambdaQueryWrapper<GradeRecord> queryWrapper = new QueryWrapper<GradeRecord>().lambda();
        queryWrapper.eq(GradeRecord::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(GradeRecord::getMemberPoolId, memberPoolId)
                .eq(GradeRecord::getUserId, userId)
                .eq(GradeRecord::getIsCreateCard, 1)
                .ne(GradeRecord::getIsInvalid, 1);
        queryWrapper.last("limit 1");
        List<GradeRecord> list = gradeRecordMapper.selectList(queryWrapper);
        var obj = list.stream().findFirst().orElse(null);
        return obj;
    }

    /**
     * 获取首次变更记录的第一条
     *
     * @param memberPoolId
     * @param userId
     * @return
     */
    public GradeRecord getGradeRecord_One(Long memberPoolId, Long userId) {
        LambdaQueryWrapper<GradeRecord> queryWrapper = new QueryWrapper<GradeRecord>().lambda();
        queryWrapper.eq(GradeRecord::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(GradeRecord::getMemberPoolId, memberPoolId)
                .eq(GradeRecord::getUserId, userId);
        queryWrapper.orderByAsc(GradeRecord::getCreateTime);
        queryWrapper.last("limit 1");
        List<GradeRecord> list = gradeRecordMapper.selectList(queryWrapper);
        var obj = list.stream().findFirst().orElse(null);
        if (obj != null) {
            if (obj.getEndTime() == null) {
                obj.setEndTime(obj.getCreateTime());
            }
            if (obj.getCardTypeBeforeId() <= 0) {
                obj.setCardTypeBeforeId(obj.getCardTypeAfterId());
                obj.setTitleBefore(obj.getTitleAfter());
            }
        }
        return obj;
    }


    //region 获取手动调整的变更记录

    /**
     * 获取手动调整的变更记录
     *
     * @param memberPoolId
     * @param userId
     * @param createTime
     * @return
     */
    public GradeRecord getGradeRecord(Long memberPoolId, Long userId, LocalDateTime createTime) {
        LambdaQueryWrapper<GradeRecord> queryWrapper = new QueryWrapper<GradeRecord>().lambda();
        queryWrapper.eq(GradeRecord::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .ne(GradeRecord::getGradeChangeType, GradeChangeTypeEnum.AUTO_GRADE.getCode())
                .ne(GradeRecord::getIsCreateCard, 1)
                .ne(GradeRecord::getIsInvalid, 1);
        if (memberPoolId != null) {
            queryWrapper.eq(GradeRecord::getMemberPoolId, memberPoolId);
        }
        if (userId != null) {
            queryWrapper.eq(GradeRecord::getUserId, userId);
        }

        if (createTime != null) {
            queryWrapper.ge(GradeRecord::getCreateTime, createTime);
        }

        queryWrapper.orderByDesc(GradeRecord::getCreateTime).orderByDesc(GradeRecord::getIsRecalculateCreate);
//        Page<GradeRecord> page = new Page<>(1, 1);
//        var pageObj = gradeRecordMapper.selectPage(page, queryWrapper);
//        List<GradeRecord> list = pageObj.getRecords();
        queryWrapper.last("limit 1");
        List<GradeRecord> list = gradeRecordMapper.selectList(queryWrapper);
        return list.stream().findFirst().orElse(null);
    }
    //endregion

    public GradeRecord getGradeRecord2(Long memberPoolId, Long userId, LocalDateTime createTime) {
        LambdaQueryWrapper<GradeRecord> queryWrapper = new QueryWrapper<GradeRecord>().lambda();
        queryWrapper.eq(GradeRecord::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .ne(GradeRecord::getGradeChangeType, GradeChangeTypeEnum.AUTO_GRADE.getCode())
                .ne(GradeRecord::getIsInvalid, 1);
        if (memberPoolId != null) {
            queryWrapper.eq(GradeRecord::getMemberPoolId, memberPoolId);
        }
        if (userId != null) {
            queryWrapper.eq(GradeRecord::getUserId, userId);
        }

        if (createTime != null) {
            queryWrapper.ge(GradeRecord::getCreateTime, createTime);
        }
        queryWrapper.orderByAsc(GradeRecord::getCreateTime).orderByDesc(GradeRecord::getIsRecalculateCreate);
        queryWrapper.last("limit 1");
//        Page<GradeRecord> page = new Page<>(1, 1);
//        var pageObj = gradeRecordMapper.selectPage(page, queryWrapper);
        List<GradeRecord> list = gradeRecordMapper.selectList(queryWrapper);  //pageObj.getRecords();
        return list.stream().findFirst().orElse(null);
    }


    //region 插入等级变更记录并修改Member信息

    /**
     * 插入等级变更记录并修改Member信息
     *
     * @param gradeRecord
     * @param memberId
     * @param cardTypeId
     * @param cardTitle
     * @return
     */
    //@Transactional(rollbackFor = Exception.class)
    public boolean insertGradeRecordAndUpdateMember(GradeRecord gradeRecord, long memberId, long cardTypeId, String cardTitle, String biRemark) {
        Member member = new Member();
        member.setId(memberId);
        member.setMemberCardConfigId(cardTypeId);
        member.setTitle(cardTitle);
        int rowsMember = memberMapper.updateById(member);
        if (rowsMember == 0) {
            return false;
        }
        int rowsInset = gradeRecordMapper.insert(gradeRecord);

        GradeRecordRemark gradeRecordRemark = new GradeRecordRemark();
        //gradeRecordRemark.setId(0L);
        gradeRecordRemark.setGroupId(gradeRecord.getGroupId());
        gradeRecordRemark.setMemberPoolId(gradeRecord.getMemberPoolId());
        gradeRecordRemark.setGrId(gradeRecord.getId());
        gradeRecordRemark.setBiRemark(biRemark);
        gradeRecordRemark.setCreaterId(gradeRecord.getCreaterId());
        gradeRecordRemark.setCreater(gradeRecord.getCreater());
        gradeRecordRemark.setCreateTime(LocalDateTime.now());
        gradeRecordRemark.setUpdaterId(gradeRecord.getUpdaterId());
        gradeRecordRemark.setUpdater(gradeRecord.getUpdater());
        gradeRecordRemark.setUpdateTime(LocalDateTime.now());
        gradeRecordRemark.setLatestTime(LocalDateTime.now());
        gradeRecordRemark.setBizStatus(BizStatusEnum.NORMAL.getCode());
        gradeRecordRemark.setIsDelete(0);
        gradeRecordRemarkMapper.insert(gradeRecordRemark);
        return true;
    }

    //endregion

    public GradeRecord getRecentlyGradeRecordDesc(Long memberPoolId, Long userId, LocalDateTime createTime) {
        LambdaQueryWrapper<GradeRecord> queryWrapper = new LambdaQueryWrapper<GradeRecord>()
                .eq(GradeRecord::getMemberPoolId, memberPoolId)
                .eq(GradeRecord::getUserId, userId)
                .eq(GradeRecord::getIsRecalculateCreate, false)
                .eq(GradeRecord::getIsCreateCard, false)
                .eq(GradeRecord::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .lt(GradeRecord::getCreateTime, createTime)
                .orderByDesc(GradeRecord::getCreateTime)
                .last("limit 1");
        return gradeRecordMapper.selectOne(queryWrapper);
    }

    public GradeRecord getRecentlyGradeRecordAsc(Long memberPoolId, Long userId, LocalDateTime createTime) {
        LambdaQueryWrapper<GradeRecord> queryWrapper = new LambdaQueryWrapper<GradeRecord>()
                .eq(GradeRecord::getMemberPoolId, memberPoolId)
                .eq(GradeRecord::getUserId, userId)
                .eq(GradeRecord::getIsRecalculateCreate, false)
                .eq(GradeRecord::getIsCreateCard, false)
                .eq(GradeRecord::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .ge(GradeRecord::getCreateTime, createTime)
                .orderByAsc(GradeRecord::getCreateTime)
                .last("limit 1");
        return gradeRecordMapper.selectOne(queryWrapper);
    }

    public GradeRecord getLastGradeRecord(Long memberPoolId, Long userId) {
        LambdaQueryWrapper<GradeRecord> queryWrapper = new LambdaQueryWrapper<GradeRecord>()
                .eq(GradeRecord::getMemberPoolId, memberPoolId)
                .eq(GradeRecord::getUserId, userId)
                .eq(GradeRecord::getIsRecalculateCreate, false)
                .eq(GradeRecord::getIsCreateCard, false)
                .eq(GradeRecord::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .orderByDesc(GradeRecord::getCreateTime)
                .last("limit 1");
        return gradeRecordMapper.selectOne(queryWrapper);
    }

    public GradeRecord gradeRecord_Begin(Long memberPoolId, Long userId, LocalDateTime createTime) {
        return gradeRecordMapper.gradeRecord_Begin(memberPoolId, userId, createTime);
    }

    public int updateMallCardIsInvalid(Long memberPoolId, Long userId, LocalDateTime createTime) {
        return gradeRecordMapper.updateMallCardIsInvalid(memberPoolId, userId, createTime);
    }

    public void updateGradeRecordEndTime(Long memberPoolId, Long userId, LocalDateTime endTime) {
        LambdaQueryWrapper<GradeRecord> queryWrapper = new LambdaQueryWrapper<GradeRecord>()
                .eq(GradeRecord::getMemberPoolId, memberPoolId)
                .eq(GradeRecord::getUserId, userId)
                .eq(GradeRecord::getIsCreateCard, 0)
                .eq(GradeRecord::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .orderByDesc(GradeRecord::getCreateTime)
                .last("limit 1");
        var one = gradeRecordMapper.selectOne(queryWrapper);
        if (one != null) {
            one.setEndTime(endTime);
            one.setIsInvalid(0);
            one.setUpdateTime(LocalDateTime.now());
            gradeRecordMapper.updateById(one);
        }

        // await gradeRecordRepo.UpdateOneAsync(g => g.SubGroupID == subGroupID && g.IsInvalid != true&& && g.UserID == userID && g.Status == Status.Normal, GradeRecordRepo.Update.Set(s => s.EndTime, endTime).Set(s => s.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
    }

    public void updateGradeRecordEndTime_DGRADING(Long memberPoolId, Long userId, LocalDateTime endTime) {
        LambdaQueryWrapper<GradeRecord> queryWrapper = new LambdaQueryWrapper<GradeRecord>()
                .eq(GradeRecord::getMemberPoolId, memberPoolId)
                .eq(GradeRecord::getUserId, userId)
                .eq(GradeRecord::getIsCreateCard, 0)
                .eq(GradeRecord::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .orderByDesc(GradeRecord::getCreateTime)
                .last("limit 1");
        var one = gradeRecordMapper.selectOne(queryWrapper);
        if (one != null) {
            if (one.getGradeType() == GradeTypeEnum.DEGRADE.getCode() || one.getGradeType() == GradeTypeEnum.GRADING.getCode()) {
                if (one.getEndTime() != null) {
                    if (endTime.plus(-1, ChronoUnit.MILLIS).equals(one.getEndTime())) {
                        one.setIsInvalid(0);
                        one.setUpdateTime(LocalDateTime.now());
                        gradeRecordMapper.updateById(one);
                        return;
                    }
                }
            }
            one.setEndTime(endTime);
            one.setIsInvalid(0);
            one.setUpdateTime(LocalDateTime.now());
            gradeRecordMapper.updateById(one);
        }

        // await gradeRecordRepo.UpdateOneAsync(g => g.SubGroupID == subGroupID && g.IsInvalid != true&& && g.UserID == userID && g.Status == Status.Normal, GradeRecordRepo.Update.Set(s => s.EndTime, endTime).Set(s => s.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
    }
}
