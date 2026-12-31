package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.MemberPreDe;
import com.jd.mallcoo.crm.pojo.ProjectExpireBonus;
import com.jd.mallcoo.crm.repository.dao.MemberPreDeMapper;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

@Service
public class MemberPreDeRepository {
    @Resource
    private MemberPreDeMapper memberPreDeMapper;

    //@Transactional(rollbackFor = Exception.class)
    public void insert(MemberPreDe obj) {
        LambdaQueryWrapper<MemberPreDe> queryWrapper = new QueryWrapper<MemberPreDe>().lambda();
        queryWrapper.eq(MemberPreDe::getMemberPoolId, obj.getMemberId())
                .eq(MemberPreDe::getUserId, obj.getUserId())
                .eq(MemberPreDe::getMemberId, obj.getMemberId())
                .eq(MemberPreDe::getBizStatus, BizStatusEnum.NORMAL.getCode());

        List<MemberPreDe> list = memberPreDeMapper.selectList(queryWrapper);
        if (!CollectionUtils.isEmpty(list)) {
            MemberPreDe memberPreDek = list.get(0);
            obj.setId(memberPreDek.getId());
            memberPreDeMapper.updateById(obj);
        } else {
            memberPreDeMapper.insert(obj);
        }
    }

    public void logDeleteMemberPreDe(long userId, long memberId) {
        memberPreDeMapper.updateBizStatus(userId, memberId, BizStatusEnum.DELETED.getCode(), LocalDateTime.now());
    }

    public void deleteMemberPreDe(long userId, long memberId) {
        Map<String, Object> columnMap = new LinkedHashMap<>();
        columnMap.put("user_id", userId);
        columnMap.put("member_id", memberId);
        memberPreDeMapper.deleteByMap(columnMap);
    }

    public Long maxId(Long memberPoolId) {
        LambdaQueryWrapper<MemberPreDe> queryWrapper = new QueryWrapper<MemberPreDe>().lambda();
        queryWrapper.gt(MemberPreDe::getId, 0);
        if (memberPoolId != null) {
            queryWrapper.eq(MemberPreDe::getMemberPoolId, memberPoolId);
        }
        queryWrapper.orderByDesc(MemberPreDe::getId);
        queryWrapper.last("limit 1");
        List<MemberPreDe> list = memberPreDeMapper.selectList(queryWrapper);
        if (CollectionUtils.isEmpty(list)) {
            return Long.valueOf(0);
        }
        return list.get(0).getId();
    }

    public long minId(Long memberPoolId) {
        LambdaQueryWrapper<MemberPreDe> queryWrapper = new QueryWrapper<MemberPreDe>().lambda();
        queryWrapper.gt(MemberPreDe::getId, 0);
        if (memberPoolId != null) {
            queryWrapper.eq(MemberPreDe::getMemberPoolId, memberPoolId);
        }
        queryWrapper.orderByAsc(MemberPreDe::getId);
        queryWrapper.last("limit 1");
        List<MemberPreDe> list = memberPreDeMapper.selectList(queryWrapper);
        if (CollectionUtils.isEmpty(list)) {
            return Long.valueOf(0);
        }
        return list.get(0).getId();
    }

    public List<MemberPreDe> getMemberPreDeList(Long memberPoolId, Long minId, Long maxId, Integer status) {
        LambdaQueryWrapper<MemberPreDe> queryWrapper = new QueryWrapper<MemberPreDe>().lambda();
        queryWrapper.eq(MemberPreDe::getMemberPoolId, memberPoolId)
                .gt(MemberPreDe::getId, minId)
                .le(MemberPreDe::getId, maxId);
        if (status != null) {
            queryWrapper.eq(MemberPreDe::getBizStatus, status);
        }
        queryWrapper.select(MemberPreDe::getId,
                MemberPreDe::getGroupId,
                MemberPreDe::getMemberPoolId,
                MemberPreDe::getProjectId,
                MemberPreDe::getUserId,
                MemberPreDe::getMemberId,
                MemberPreDe::getBizStatus,
                MemberPreDe::getCardNo,
                MemberPreDe::getMobile,
                MemberPreDe::getCardTypeAfterId,
                MemberPreDe::getCardTypeBeforeId,
                MemberPreDe::getConditionValue,
                MemberPreDe::getEndTime,
                MemberPreDe::getStartTime,
                MemberPreDe::getCreateTime,
                MemberPreDe::getDeGradeCondition,
                MemberPreDe::getIsDe);
        List<MemberPreDe> list = memberPreDeMapper.selectList(queryWrapper);
        return list;
    }

    public MemberPreDe getUserMemberPreDeList(Long memberPoolId, Long userId, long memberId) {
        LambdaQueryWrapper<MemberPreDe> queryWrapper = new QueryWrapper<MemberPreDe>().lambda();
        queryWrapper.eq(MemberPreDe::getMemberPoolId, memberPoolId)
                .eq(MemberPreDe::getUserId, userId)
                .eq(MemberPreDe::getMemberId, memberId)
                .eq(MemberPreDe::getBizStatus, BizStatusEnum.NORMAL.getCode());
        queryWrapper.last("limit 1");

        MemberPreDe memberPreDe = memberPreDeMapper.selectOne(queryWrapper);
        return memberPreDe;
    }


    /**
     * 查询预降级记录
     *
     * @param minId
     * @param maxId
     * @return
     */
    public List<MemberPreDe> getDemotionList(Long minId, Long maxId) {
        LambdaQueryWrapper<MemberPreDe> queryWrapper = new QueryWrapper<MemberPreDe>().lambda();
        queryWrapper.gt(MemberPreDe::getId, minId)
                .le(MemberPreDe::getId, maxId)
                .eq(MemberPreDe::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .and(t -> t.le(MemberPreDe::getRunTime, LocalDateTime.now()).or().eq(MemberPreDe::getIsRelegation, 1));
        //region 测试现加到时候要去除
        //todo 测试现加到时候要去除
//        queryWrapper.ne(MemberPreDe::getMemberPoolId,147);
        //endregion
        List<MemberPreDe> list = memberPreDeMapper.selectList(queryWrapper);
        return list;
    }

    /**
     * 查询预降级记录()
     *
     * @param minId
     * @param maxId
     * @return
     */
    public List<MemberPreDe> getMallCardDeRemindList(Long minId, Long maxId) {
        LambdaQueryWrapper<MemberPreDe> queryWrapper = new QueryWrapper<MemberPreDe>().lambda();
        queryWrapper.gt(MemberPreDe::getId, minId)
                .le(MemberPreDe::getId, maxId)
                .eq(MemberPreDe::getBizStatus, BizStatusEnum.NORMAL.getCode());
        //region 测试现加到时候要去除
        //todo 测试现加到时候要去除
//        queryWrapper.ne(MemberPreDe::getMemberPoolId,147);
        //endregion
        List<MemberPreDe> list = memberPreDeMapper.selectList(queryWrapper);
        return list;
    }

    public long maxId() {
        Long max = memberPreDeMapper.selectMaxId();
        if (max == null) {
            return 0;
        }
        return max.longValue();
//        LambdaQueryWrapper<MemberPreDe> queryWrapper = new QueryWrapper<MemberPreDe>().lambda();
//        queryWrapper.gt(MemberPreDe::getId, 0);
//        queryWrapper.orderByDesc(MemberPreDe::getId);
//        queryWrapper.last("limit 1");
//        List<MemberPreDe> list = memberPreDeMapper.selectList(queryWrapper);
//        if (CollectionUtils.isEmpty(list)) {
//            return Long.valueOf(0);
//        }
//        return list.get(0).getId();
    }

    public long minId() {
        Long min = memberPreDeMapper.selectMinId();
        if (min == null) {
            return 0;
        }
        return min.longValue();
//        LambdaQueryWrapper<MemberPreDe> queryWrapper = new QueryWrapper<MemberPreDe>().lambda();
//        queryWrapper.gt(MemberPreDe::getId, 0);
//        queryWrapper.orderByAsc(MemberPreDe::getId);
//        queryWrapper.last("limit 1");
//        List<MemberPreDe> list = memberPreDeMapper.selectList(queryWrapper);
//        if (CollectionUtils.isEmpty(list)) {
//            return Long.valueOf(0);
//        }
//        return list.get(0).getId();
    }


    public List<MemberPreDe> getMemberPreDeRemoveListIds(long minId, long maxId) {
        LocalDateTime updateTime = LocalDateTime.now();
        updateTime = updateTime.plusDays(-10);
        LambdaQueryWrapper<MemberPreDe> queryWrapper = new QueryWrapper<MemberPreDe>().lambda();
        queryWrapper.eq(MemberPreDe::getBizStatus, BizStatusEnum.DELETED.getCode())
                .le(MemberPreDe::getUpdateTime, updateTime)
                .gt(MemberPreDe::getId, minId)
                .le(MemberPreDe::getId, maxId);
        queryWrapper.select(MemberPreDe::getId);
        List<MemberPreDe> list = memberPreDeMapper.selectList(queryWrapper);
        return list;
    }


    public void logDeleteBatchIds(List<Long> ids) {
        if (CollectionUtils.isEmpty(ids)) {
            return;
        }
        //deleteBatchIds
        //memberPreDeMapper.deleteBatchIds(ids);
        memberPreDeMapper.updateBizStatusIds(ids, BizStatusEnum.DELETED.getCode(), LocalDateTime.now());
    }

    public void deleteBatchIds(List<Long> ids) {
        if (CollectionUtils.isEmpty(ids)) {
            return;
        }
        memberPreDeMapper.deleteBatchIds(ids);
    }
}
