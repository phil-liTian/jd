package com.jd.mallcoo.custom.mpcore.repository.mongo;
import com.fasterxml.jackson.core.JsonProcessingException;
import com.fasterxml.jackson.databind.ObjectMapper;
import org.bson.Document;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.data.util.Pair;

import java.util.LinkedList;
import java.util.List;

public class MongoUtils {
    public static <T> List<Pair<Query, Update>> getPairList(List<T> list) throws JsonProcessingException {
        List<Pair<Query, Update>> pairList = new LinkedList<>();
        for (T t : list) {
            // 循环获取Pair对象
            Pair<Query, Update> pair = getPair(t);
            pairList.add(pair);
        }
        return pairList;
    }

    private static <T> Pair<Query, Update> getPair(T t) throws JsonProcessingException {
        Query query = new Query();
        Update update = new Update();
        ObjectMapper objectMapper = new ObjectMapper();
        String json = objectMapper.writeValueAsString(t);
        Document document = objectMapper.readValue(json, Document.class);
        // 删除key为“_id”的键值对，同时返回value
        Object id = document.remove("_id");
        // 指定查询字段
        query.addCriteria(Criteria.where("_id").is(id));
        // 指定更新字段
        document.forEach(update::set);
        // 如果你不想更新目标对象为null的字段，使用下列forEach函数替代上一行代码
        /*document.forEach((key, value)->{
            if(ObjectUtils.isNotEmpty(value)){
                update.set(key, value);
            }
        });*/
        // 返回Pair对象
        return Pair.of(query, update);
    }
}
