package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.MemberPreDeRetryTask;
import com.jd.mallcoo.crm.repository.dao.MemberPreDeRetryTaskMapper;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.List;

@Service
public class MemberPreDeRetryTaskRepository {
    @Resource
    private MemberPreDeRetryTaskMapper memberPreDeRetryTaskMapper;

    public List<MemberPreDeRetryTask> getMemberPreDeRetryTaskList() {
        LambdaQueryWrapper<MemberPreDeRetryTask> queryWrapper = new QueryWrapper<MemberPreDeRetryTask>().lambda();
        queryWrapper.eq(MemberPreDeRetryTask::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .and(t -> t.eq(MemberPreDeRetryTask::getRunStatus, 0).or().eq(MemberPreDeRetryTask::getRunStatus, 2))
                .orderByAsc(MemberPreDeRetryTask::getId);

        Page<MemberPreDeRetryTask> page = new Page<>(1, 10);

        var listpage = memberPreDeRetryTaskMapper.selectPage(page, queryWrapper);
        List<MemberPreDeRetryTask> list = listpage.getRecords();

        return list;

    }

    public void updateOne(Long id,Integer runStatus) {
        MemberPreDeRetryTask update=new MemberPreDeRetryTask();
        update.setId(id);
        update.setRunStatus(runStatus);
        update.setUpdateTime(LocalDateTime.now());
        memberPreDeRetryTaskMapper.updateById(update);
    }
    public void deleteOne(Long id)
    {
        memberPreDeRetryTaskMapper.deleteById(id);
    }
}
