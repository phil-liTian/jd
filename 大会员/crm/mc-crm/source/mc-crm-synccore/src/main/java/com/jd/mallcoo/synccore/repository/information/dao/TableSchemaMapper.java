package com.jd.mallcoo.synccore.repository.information.dao;

import com.jd.mallcoo.crm.pojo.information.TableSchemaEntity;
import org.apache.ibatis.annotations.Param;
import org.apache.ibatis.annotations.Select;

import java.util.List;

public interface TableSchemaMapper {

    @Select("SELECT TABLE_NAME tableName,TABLE_COMMENT tableComment FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA =#{db}")
    List<TableSchemaEntity> getByDB(@Param("db") String db);
}
