package com.jd.mallcoo.crm.common.sequence.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.AutoIncrement;

import java.util.Map;


/**
 * @author zzc
 */
public interface AutoIncrementMapper extends BaseMapper<AutoIncrement> {

    /**
     * @param map
     * @return
     */
    int updateMaxId(Map<String, Object> map);

    /**
     * @param map
     * @return
     */
    AutoIncrement getMaxId(Map<String, Object> map);


}
