package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.repository.dao.MemberPreDeRetryTaskMapper;
import com.jd.mallcoo.crm.pojo.MemberPreDeRetryTask;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-14
 */
@Repository
public class MemberPreDeRetryTaskRepository extends ServiceImpl<MemberPreDeRetryTaskMapper, MemberPreDeRetryTask> {
    @Resource
    private MemberPreDeRetryTaskMapper mapper;

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(MemberPreDeRetryTask memberPreDeRetryTask) {
        return super.save(memberPreDeRetryTask);
    }

    public boolean isExistTask(Long groupId, Long memberPoolId, int runStatus) {
        return mapper.isExistTask(groupId, memberPoolId, runStatus);
    }

    public MemberPreDeRetryTask selectOneByRunStatus(Long groupId, Long memberPoolId, int runStatus) {
        return mapper.selectOneByRunStatus(groupId, memberPoolId, runStatus);
    }
}
