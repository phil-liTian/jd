package com.jd.mallcoo.crm.mp.repository.dao;

import com.jd.mallcoo.crm.pojo.DataDic;

public interface DataDicMapper {
    int deleteByPrimaryKey(Long id);

    int insert(DataDic record);

    int insertSelective(DataDic record);

    DataDic selectByPrimaryKey(Long id);

    int updateByPrimaryKeySelective(DataDic record);

    int updateByPrimaryKey(DataDic record);
}