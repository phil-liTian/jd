package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.pojo.MemberPreUpdeLock;
import com.jd.mallcoo.crm.repository.dao.MemberPreUpdeLockMapper;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.List;

@Service
public class MemberPreUpdeLockRepository {
    @Resource
    private MemberPreUpdeLockMapper memberPreUpdeLockMapper;

    public void insert(String id,Long valueLong,String valueStr,Long groupId)
    {
        LambdaQueryWrapper<MemberPreUpdeLock> queryWrapper = new QueryWrapper<MemberPreUpdeLock>().lambda();
        queryWrapper.eq(MemberPreUpdeLock::getId, id);

        List<MemberPreUpdeLock> list = memberPreUpdeLockMapper.selectList(queryWrapper);
        if (!CollectionUtils.isEmpty(list)) {
            MemberPreUpdeLock obj = list.get(0);
            obj.setUpdateTime(LocalDateTime.now());
            obj.setValueLong(valueLong);
            obj.setValueStr(valueStr);
            memberPreUpdeLockMapper.updateById(obj);
        } else {
            MemberPreUpdeLock obj=new MemberPreUpdeLock();
            obj.setUpdateTime(LocalDateTime.now());
            obj.setGroupId(groupId);
            obj.setValueLong(valueLong);
            obj.setValueStr(valueStr);
            obj.setId(id);
            obj.setCreateTime(LocalDateTime.now());
            memberPreUpdeLockMapper.insert(obj);
        }
    }
}
