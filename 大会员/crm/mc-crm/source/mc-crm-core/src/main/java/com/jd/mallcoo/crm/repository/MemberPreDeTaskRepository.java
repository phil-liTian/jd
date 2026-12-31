package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.jd.mallcoo.crm.domain.MemberEntity;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.MemberPreDeTask;
import com.jd.mallcoo.crm.repository.dao.MemberPreDeTaskMapper;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.List;

@Service
public class MemberPreDeTaskRepository {
    @Resource
    private MemberPreDeTaskMapper memberPreDeTaskMapper;

    //region 添加/修改预降级任务表


    /**
     * 添加/修改预降级任务表
     * @param memberPoolId
     * @param member
     * @param orderTime
     * @param calculateTime
     */
    //@Transactional(rollbackFor = Exception.class)
    public void insertMallCardPreDeTask(long memberPoolId, MemberEntity member, LocalDateTime orderTime, LocalDateTime calculateTime) {
        LambdaQueryWrapper<MemberPreDeTask> queryWrapper = new QueryWrapper<MemberPreDeTask>().lambda();
        queryWrapper.eq(MemberPreDeTask::getMemberPoolId, memberPoolId)
                .eq(MemberPreDeTask::getUserId, member.getUserId())
                .eq(MemberPreDeTask::getMemberId, member.getId())
                .eq(MemberPreDeTask::getBizStatus, BizStatusEnum.NORMAL.getCode());

        List<MemberPreDeTask> list = memberPreDeTaskMapper.selectList(queryWrapper);
        if (!CollectionUtils.isEmpty(list)) {
            MemberPreDeTask memberPreDeTask = list.get(0);
            MemberPreDeTask updateObj = new MemberPreDeTask();
            updateObj.setId(memberPreDeTask.getId());
            updateObj.setCalculateTime(calculateTime);
            updateObj.setOrderTime(orderTime);
            memberPreDeTaskMapper.updateById(updateObj);
        } else {
            MemberPreDeTask updateObj = new MemberPreDeTask();
            updateObj.setMemberPoolId(memberPoolId);
            updateObj.setMemberId(member.getId());
            updateObj.setBizStatus(BizStatusEnum.NORMAL.getCode());
            updateObj.setMobile(member.getMobile());
            updateObj.setUserId(member.getUserId());
            updateObj.setUpdateTime(LocalDateTime.now());
            updateObj.setCreateTime(LocalDateTime.now());
            updateObj.setGroupId(member.getGroupId());
            updateObj.setCalculateTime(calculateTime);
            updateObj.setOrderTime(orderTime);
            memberPreDeTaskMapper.insert(updateObj);
        }
    }
    //endregion

    public List<MemberPreDeTask> getMemberPreDeTaskList() {
        LambdaQueryWrapper<MemberPreDeTask> queryWrapper = new QueryWrapper<MemberPreDeTask>().lambda();
        queryWrapper.gt(MemberPreDeTask::getId, 0)
                .orderByAsc(MemberPreDeTask::getId)
                .last("limit " + 1000);
        //Page<MemberPreDeTask> page=new Page<>(1,200);
        //var pageObj=memberPreDeTaskMapper.selectPage(page,queryWrapper);
        //List<MemberPreDeTask> list = pageObj.getRecords();
        List<MemberPreDeTask> list = memberPreDeTaskMapper.selectList(queryWrapper);
        return list;

        /*
        *  .last("limit " + limit);
        return mapper.selectList(queryWrapper);
        * */
    }

    public void insert(MemberPreDeTask memberPreDeTask)
    {
        memberPreDeTaskMapper.insert(memberPreDeTask);
    }
}
