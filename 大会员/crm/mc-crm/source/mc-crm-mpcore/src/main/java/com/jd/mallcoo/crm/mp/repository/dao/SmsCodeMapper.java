package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.SmsCode;
import org.apache.ibatis.annotations.Param;

/**
 * <p>
 * Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-22
 */
public interface SmsCodeMapper extends BaseMapper<SmsCode> {

    SmsCode selectByMobile(@Param("groupId") Long groupId, @Param("mobile") String mobile, @Param("smsType") Integer smsType);

    SmsCode selectByCode(@Param("groupId") Long groupId, @Param("mobile") String mobile, @Param("code") String code, @Param("smsType") Integer smsType);
}
