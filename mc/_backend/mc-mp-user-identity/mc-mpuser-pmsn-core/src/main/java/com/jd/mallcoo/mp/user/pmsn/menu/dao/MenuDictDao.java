package com.jd.mallcoo.mp.user.pmsn.menu.dao;

import com.jd.mallcoo.mp.user.pojo.MenuDict;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 菜单仓储
 *
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/13 19:08
 */
@Component
public class MenuDictDao {

    @Autowired
    @Qualifier("menuMongoTemplate")
    private MongoTemplate mongoTemplate;

    //region 菜单新增、修改、删除

    /**
     * 菜单新增
     *
     * @param entity 菜单实体
     * @return
     */
    public Boolean menuDictAdd(MenuDict entity) {
        mongoTemplate.insert(entity);
        return entity.getId() > 0;
    }

    /**
     * 菜单修改
     *
     * @param entity 实体
     * @return
     * @throws Exception
     */
    public Boolean updateMenuDict(MenuDict entity)
            throws Exception {

        Criteria criteria = Criteria.where("id").is(entity.getId());
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("MenuDictDesc", entity.getMenuDictDesc());
        update.set("TypeID", entity.getTypeId());
        update.set("TypeValue", entity.getTypeValue());
        update.set("UpdateTime", LocalDateTime.now());
        MenuDict model = mongoTemplate.findAndModify(query, update, MenuDict.class);
        return model != null;
    }


    /**
     * 菜单删除
     *
     * @param id 菜单ID
     */
    public void delMenuDict(long id) throws Exception {
        mongoTemplate.remove(new Query(Criteria.where("id").is(id)), MenuDict.class);
    }

    //endregion

    /**
     * 获取字典列表
     *
     * @return
     * @throws Exception
     */
    public List<MenuDict> getMenuDictList()
            throws Exception {
        Query query = new Query();
        query.with(Sort.by(Sort.Direction.ASC, "TypeID"));
        return mongoTemplate.find(query, MenuDict.class);
    }
}
