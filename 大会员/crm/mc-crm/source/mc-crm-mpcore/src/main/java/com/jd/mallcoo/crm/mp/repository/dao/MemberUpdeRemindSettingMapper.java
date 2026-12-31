package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.MemberUpdeRemindSetting;
import org.apache.ibatis.annotations.Param;

/**
 * <p>
 * 升降级预提醒设置 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-09
 */
public interface MemberUpdeRemindSettingMapper extends BaseMapper<MemberUpdeRemindSetting> {

    /**
     * 查询会员池的升降级预提醒设置
     *
     * @param businessPoolId 会员池id
     * @return
     */
    MemberUpdeRemindSetting selectByBusinessPoolId(@Param("businessPoolId") Long businessPoolId);
}
