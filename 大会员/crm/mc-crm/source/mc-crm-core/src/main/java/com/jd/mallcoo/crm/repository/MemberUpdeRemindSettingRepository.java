package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.MemberUpdeRemindSetting;
import com.jd.mallcoo.crm.repository.dao.MemberUpdeRemindSettingMapper;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.util.List;

@Service
public class MemberUpdeRemindSettingRepository {
    @Resource
    private MemberUpdeRemindSettingMapper memberUpdeRemindSettingMapper;

    //region 根据会员池ID 查询对象
    /**
     * 根据会员池ID 查询对象
     * @param memberPoolId
     * @return
     */
    public MemberUpdeRemindSetting getMemberUpdeRemindSetting(long memberPoolId)
    {
        LambdaQueryWrapper<MemberUpdeRemindSetting> queryWrapper = new QueryWrapper<MemberUpdeRemindSetting>().lambda();
        queryWrapper.eq(MemberUpdeRemindSetting::getMemberPoolId, memberPoolId)
                .eq(MemberUpdeRemindSetting::getBizStatus, BizStatusEnum.NORMAL.getCode());

        List<MemberUpdeRemindSetting> list = memberUpdeRemindSettingMapper.selectList(queryWrapper);
        if(CollectionUtils.isEmpty(list))
        {
            return null;
        }
        else {
            return list.get(0);
        }
    }
    //endregion

    /**
     * 查询降级预提醒记录
     * @return
     */
    public List<MemberUpdeRemindSetting> getMemberDeRemindSettingList()
    {
        //var mallCardUpDeRemindSettingList = await mallCardUpDeRemindSettingRepo.GetListAsync(g => g.Status == Status.Normal && g.MallCardDeRemindSwitch == true);

        LambdaQueryWrapper<MemberUpdeRemindSetting> queryWrapper = new QueryWrapper<MemberUpdeRemindSetting>().lambda();
        queryWrapper.eq(MemberUpdeRemindSetting::getDeRemindSwitch, 1)
                .eq(MemberUpdeRemindSetting::getBizStatus, BizStatusEnum.NORMAL.getCode());
        List<MemberUpdeRemindSetting> list = memberUpdeRemindSettingMapper.selectList(queryWrapper);
        return list;
    }
}
