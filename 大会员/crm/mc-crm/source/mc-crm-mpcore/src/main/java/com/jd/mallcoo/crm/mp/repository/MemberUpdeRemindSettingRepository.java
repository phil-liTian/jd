package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.repository.dao.MemberUpdeRemindSettingMapper;
import com.jd.mallcoo.crm.pojo.MemberUpdeRemindSetting;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-27
 */
@Repository
public class MemberUpdeRemindSettingRepository extends ServiceImpl<MemberUpdeRemindSettingMapper, MemberUpdeRemindSetting> {

    @Resource
    private MemberUpdeRemindSettingMapper mapper;

    public MemberUpdeRemindSetting selectByBusinessPoolId(Long memberPoolId) {
        return mapper.selectByBusinessPoolId(memberPoolId);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(MemberUpdeRemindSetting setting) {
        return super.save(setting);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    @Override
    public boolean updateById(MemberUpdeRemindSetting setting){
        return super.updateById(setting);
    }

    public MemberUpdeRemindSetting selectById(Long id) {
        return mapper.selectById(id);
    }
}
