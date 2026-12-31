//package com.jd.mallcoo.mall.dao;
//
//import com.jd.mallcoo.mp.user.common.Pager;
//import com.jd.mallcoo.mp.user.pojo.Menu;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.beans.factory.annotation.Qualifier;
//import org.springframework.data.domain.Sort;
//import org.springframework.data.mongodb.core.MongoTemplate;
//import org.springframework.data.mongodb.core.query.Criteria;
//import org.springframework.data.mongodb.core.query.Query;
//import org.springframework.data.mongodb.core.query.Update;
//import org.springframework.stereotype.Component;
//
//import java.util.List;
//import java.util.Optional;
//
///**
// * 菜单仓储
// *
// * @Author: JIANGTAIZHOU
// * @Date: 2020/8/13 18:32
// */
//@Component
//public class MenuDao {
//
//    @Autowired
//    @Qualifier("mallMongoTemplate")
//    private MongoTemplate mongoTemplate;
//
//    //region 菜单新增、修改、删除
//
//    /**
//     * 菜单新增
//     *
//     * @param entity 菜单实体
//     * @return
//     */
//    public Boolean menuAdd(Menu entity) throws Exception {
//        mongoTemplate.insert(entity);
//        if (entity.getId() > 0) {
//            return true;
//        } else {
//            return false;
//        }
//    }
//
//    /**
//     * 查询菜单是否存在
//     *
//     * @param appID
//     * @param siteID
//     * @return
//     * @throws Exception
//     */
//    public Boolean isMenuExists(int appID, int siteID) throws Exception {
//        return mongoTemplate.exists(new Query(Criteria.where("appID").is(appID).and("SiteID").is(siteID)), Menu.class);
//    }
//
//    /**
//     * 获取菜单
//     *
//     */
//    public Menu getMenu(int appId, int siteId) {
//        List<Menu> menuList = mongoTemplate.find(new Query(Criteria.where("AppID").is(appId)), Menu.class);
//        Menu menu = new Menu();
//        Optional<Menu> optionMenu;
//        optionMenu = menuList.stream()
//                .filter(item -> item.getAppId() == appId && item.getSiteId() == siteId)
//                .findAny();
//        if (optionMenu.isEmpty()) {
//            optionMenu = menuList.stream()
//                    .filter(item -> item.getAppId() == appId && item.getSiteId() == 0)
//                    .findAny();
//        }
//        if (optionMenu.isEmpty()) {
//            return menu;
//        } else {
//            return optionMenu.get();
//        }
//
//    }
//
//    /**
//     * 菜单修改
//     *
//     * @param entity 实体
//     * @return
//     * @throws Exception
//     */
//    public Boolean updateMenu(Menu entity) throws Exception {
//
//        Criteria criteria = Criteria.where("id").is(entity.getId());
//        Query query = new Query(criteria);
//        Update update = new Update();
//        update.set("MenuName", entity.getMenuName());
//        update.set("SiteID", entity.getSiteId());
//        update.set("AppID", entity.getAppId());
//        update.set("MenuXML", entity.getMenuXml());
//        update.set("UpdatorID", entity.getUpdatorId());
//        update.set("Updator", entity.getUpdator());
//        update.set("UpdateTime", entity.getUpdateTime());
//        Menu model = mongoTemplate.findAndModify(query, update, Menu.class);
//        return model != null;
//    }
//
//    /**
//     * 根据菜单名称查询
//     *
//     * @param menuName
//     * @return
//     * @throws Exception
//     */
//    public Menu getMenuByName(String menuName) throws Exception {
//        return mongoTemplate.findOne(new Query(Criteria.where("id").is(menuName)), Menu.class);
//    }
//
//    /**
//     * 菜单删除
//     *
//     * @param id 菜单ID
//     * @throws Exception
//     */
//    public void delMenu(long id) throws Exception {
//        mongoTemplate.remove(new Query(Criteria.where("id").is(id)), Menu.class);
//    }
//
//    //endregion
//
//    /**
//     * 查询所有
//     *
//     * @param keyword   模糊
//     * @param ifPadding 分页
//     * @param pageIndex 页
//     * @param pageSize  每页
//     * @return 菜单集合
//     */
//    public Pager<Menu> getMenuList(String keyword, Boolean ifPadding, int pageIndex, int pageSize)
//            throws Exception {
//        Query query = new Query();
//        long count = mongoTemplate.count(query, Menu.class);
//
//        query.skip((pageIndex - 1) * pageSize);
//        query.limit(pageSize);
//        query.with(Sort.by(Sort.Direction.ASC, "ID"));
//        List<Menu> list = mongoTemplate.find(query, Menu.class);
//        Pager<Menu> pager = new Pager<>(pageIndex, pageSize, count, list);
//
//        return pager;
//    }
//}
