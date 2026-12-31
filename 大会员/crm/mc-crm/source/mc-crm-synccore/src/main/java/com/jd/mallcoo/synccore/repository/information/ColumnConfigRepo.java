package com.jd.mallcoo.synccore.repository.information;

import com.jd.mallcoo.crm.pojo.information.ColumnConfigEntity;
import com.jd.mallcoo.synccore.repository.information.dao.ColumnsMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

@Repository
public class ColumnConfigRepo {
    @Resource
    private ColumnsMapper mapper;

    public Map<String, ColumnConfigEntity> getColMap(String db, String table) {
        Map<String, ColumnConfigEntity> map = new LinkedHashMap<>(32);
        List<ColumnConfigEntity> list = mapper.getByDBAndTable(db, table);
        for (ColumnConfigEntity columnConfig : list) {
            if (columnConfig.columnName != null && columnConfig.ordinalPosition >= 1) {
                columnConfig.ordinalPosition = columnConfig.ordinalPosition - 1;
                map.put(columnConfig.columnName, columnConfig); // sql的位置从1开始
            }
        }
        return map;
    }
}
