package com.jd.mallcoo.synccore.repository.information;

import com.jd.mallcoo.crm.pojo.information.TableSchemaEntity;
import com.jd.mallcoo.synccore.repository.information.dao.TableSchemaMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;
import java.util.Map;
import java.util.Optional;
import java.util.stream.Collectors;

@Repository
public class TableSchemaRepo {
    @Resource
    private TableSchemaMapper mapper;

    public Optional<Map<String, String>> getByDB(String db) {
        List<TableSchemaEntity> list = mapper.getByDB(db);
        Map<String, String> map = list.stream().collect(Collectors.toMap(TableSchemaEntity::getTableName,
                TableSchemaEntity::getTableComment, (p1, p2) -> p1));
        return Optional.ofNullable(map);
    }
}
