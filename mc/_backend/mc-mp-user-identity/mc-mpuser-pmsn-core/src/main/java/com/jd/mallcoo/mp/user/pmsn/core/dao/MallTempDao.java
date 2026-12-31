package com.jd.mallcoo.mp.user.pmsn.core.dao;

import com.jd.mallcoo.mp.user.pojo.MallTemp;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Component;

import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 临时商场仓储
 *
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/13 18:28
 */
@Component
public class MallTempDao {

    @Autowired
    private MongoTemplate mongoTemplate;

    //region 获取临时表下所有数据

    /**
     * 获取临时表下所有数据
     *
     * @param pageIndex 页数
     * @param pageSize  每页数
     * @return
     */
    public Map<Long, List<MallTemp>> getList(int pageIndex, int pageSize) throws Exception {
        Query query = new Query();
        long totalCount = mongoTemplate.count(query, MallTemp.class);
        query.skip((pageIndex - 1) * pageSize);
        query.limit(pageSize);
        query.with(Sort.by(Sort.Direction.ASC, "ID"));
        List<MallTemp> list = mongoTemplate.find(query, MallTemp.class);
        Map<Long, List<MallTemp>> map = new HashMap<>(1);
        map.put(totalCount, list);
        return map;
    }
    //endregion

    //region 通过mallIdList查询重复数据

    /**
     * 通过mallIdList查询重复数据
     *
     * @param ids
     * @return
     */
    public List<Long> getListByIds(List<Long> ids) throws Exception {
        Query query = new Query();
        if (ids != null) {
            query = new Query(Criteria.where("MallID").in(ids));
        }
        List<MallTemp> list = mongoTemplate.find(query, MallTemp.class);
        return list.stream().map(MallTemp::getMallID).collect(Collectors.toList());
    }
    //endregion

    //region 菜单新增、删除

    /**
     * 商场新增(单个)
     *
     * @param entity 菜单实体
     * @return
     */
    public Boolean mallTempAdd(MallTemp entity) {
        mongoTemplate.insert(entity);
        return entity.getId() != null && entity.getId().length() > 0;
    }


    /**
     * 商场新增(批量)
     *
     * @param entities 菜单实体
     * @return
     */
    public Boolean mallTempListAdd(List<MallTemp> entities) {

        try {
            //region 新增 如果跳转到Catch说明有存在有MallID在数据库中已存在
            return mongoTemplate.insert(entities)!=null;
            //endregion
        } catch (Exception e) {
            return false;
        }
    }


    /**
     * 商场单个删除
     *
     * @param id 菜单ID
     * @return 返回结果
     */
    public Boolean delMallTemp(String id) {
        return mongoTemplate.remove(new Query(Criteria.where("id").is(id)), MallTemp.class) != null;
    }

    /**
     * 商场多条删除
     *
     * @return 返回结果
     */
    public Boolean delAllMallTemp() {
        try {
            return mongoTemplate.remove(new Query(Criteria.where("id").ne(null)))!=null;
        } catch (Exception e) {
            return false;
        }
    }


    //endregion

}
