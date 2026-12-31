package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.BusinessPool;
import com.jd.mallcoo.crm.pojo.MemberCardConfig;
import org.apache.ibatis.annotations.Mapper;
import org.apache.ibatis.annotations.Param;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author zzc
 *会员卡等级
 */
public interface MemberCardConfigMapper extends BaseMapper<MemberCardConfig> {
}