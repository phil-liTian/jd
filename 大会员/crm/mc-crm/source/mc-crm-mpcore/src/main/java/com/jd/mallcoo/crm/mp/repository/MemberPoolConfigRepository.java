package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.repository.dao.MemberPoolConfigMapper;
import com.jd.mallcoo.crm.pojo.MemberPoolConfig;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-27
 */
@Repository
public class MemberPoolConfigRepository extends ServiceImpl<MemberPoolConfigMapper, MemberPoolConfig> {

    @Resource
    private MemberPoolConfigMapper mapper;

    public MemberPoolConfig selectByMemberPoolId(Long memberPoolId) {
        return mapper.selectByMemberPoolId(memberPoolId);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(MemberPoolConfig memberPoolConfig) {
        return super.save(memberPoolConfig);
    }

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(MemberPoolConfig memberPoolConfig) {
        return super.updateById(memberPoolConfig);
    }

    public MemberPoolConfig selectById(Long id) {
        return mapper.selectById(id);
    }
}
