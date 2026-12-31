package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.repository.dao.MemberPreDeTaskMapper;
import com.jd.mallcoo.crm.pojo.MemberPreDeTask;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-14
 */
@Repository
public class MemberPreDeTaskRepository extends ServiceImpl<MemberPreDeTaskMapper, MemberPreDeTask> {

    @Resource
    private MemberPreDeTaskMapper mapper;

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(MemberPreDeTask preDeTask) {
        return super.save(preDeTask);
    }

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(MemberPreDeTask preDeTask) {
        return super.updateById(preDeTask);
    }

    public long selectCountGroupId(Long groupId) {
        return mapper.selectCountGroupId(groupId);
    }
}
