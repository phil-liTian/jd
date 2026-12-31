package com.jd.mallcoo.synccore.repository.information.dao;

import com.jd.mallcoo.crm.pojo.information.ColumnConfigEntity;
import org.apache.ibatis.annotations.Param;
import org.apache.ibatis.annotations.Select;

import java.util.List;

public interface ColumnsMapper {

    @Select("SELECT TABLE_SCHEMA,TABLE_NAME,COLUMN_NAME columnName,DATA_TYPE dataType,CHARACTER_MAXIMUM_LENGTH maxLength,ORDINAL_POSITION ordinalPosition,COLUMN_COMMENT comment,COLUMN_KEY columnKey" +
            " FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = #{db} and TABLE_NAME = #{table}  ORDER BY ORDINAL_POSITION")
    List<ColumnConfigEntity> getByDBAndTable(@Param("db") String db, @Param("table") String table);

}
