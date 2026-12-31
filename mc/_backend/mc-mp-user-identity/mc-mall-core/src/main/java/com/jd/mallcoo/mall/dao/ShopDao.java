package com.jd.mallcoo.mall.dao;

import com.jd.mallcoo.mall.pojo.Shop;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.enums.StatusEnum;
import org.apache.commons.collections4.ListUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;

/**
 * 商家仓储
 *
 * @author damon
 * @date 2020-08-14
 */
@Component
public class ShopDao {

   private static final String _id = "_id";
   private static final String ID = "_id";
   private static final String MALLID = "MallID";
   private static final String NAME = "Name";
   private static final String LOGO = "Logo";
   private static final String STATUS = "Status";

   @Autowired
   @Qualifier("mallMongoTemplate")
   private MongoTemplate mongoTemplateSP;

   /**
    * 查询商户信息
    *
    * @param shopId 商户id
    * @return
    */
   public Shop getShop(long shopId) {
      Query query = new Query(Criteria.where(_id).is(shopId));
      return mongoTemplateSP.findOne(query, Shop.class);
   }

   /**
    * 查询商户信息
    *
    * @param shopId   商户id
    * @param includes 查询字段
    * @return
    */
   public Shop getShop(long shopId, String[] includes) {
      Query query = new Query(Criteria.where(_id).is(shopId));
      if (includes != null && includes.length > 0) {
         for (String include : includes) {
            query.fields().include(include);
         }
      }
      return mongoTemplateSP.findOne(query, Shop.class);
   }

   /**
    * 根据商户id集合查询所有商户列表
    *
    * @param ids 商户id集合
    * @return List<Shop>
    */
   public List<Shop> getShopListByIds(List<Long> ids) {
      Query query = new Query(Criteria.where(_id).in(ids).and("Status").ne(StatusEnum.DELETED.getCode()));
      return mongoTemplateSP.find(query, Shop.class);
   }
   /**
    * 根据商户id集合查询所有商户列表
    *
    * @param ids 商户id集合
    * @return List<Shop>
    */
   public List<Shop> getShopSimpleListByIds(List<Long> ids) {
      Query query = new Query(Criteria.where(_id).in(ids).and("Status").ne(StatusEnum.DELETED.getCode()));
      query.fields().include(ID);
      query.fields().include(NAME);
      query.fields().include(MALLID);
      query.fields().include(LOGO);
      query.fields().include(STATUS);
      return mongoTemplateSP.find(query, Shop.class);
   }
   /**
    * 根据商户id集合查询所有商户列表[含删除的]
    *
    * @param ids 商户id集合
    * @return List<Shop>
    */
   public List<Shop> getShopListByIds2(List<Long> ids) {
      Query query = new Query(Criteria.where(_id).in(ids));
      query.fields().include(ID);
      query.fields().include(NAME);
      query.fields().include(MALLID);
      return mongoTemplateSP.find(query, Shop.class);
   }

   //region 商户模糊查询【searchShop】

   /**
    * 商户模糊查询
    *
    * @param key            搜索关键词
    * @param mallIds        所在商场
    * @param currentMallIds 商场权限集合，为空则不限制权限
    * @param currentShopIds 商户权限集合，为空则不限制权限
    * @param pageIndex      页索引，从0开始
    * @param pageSize       页大小
    * @author xyy
    * @date 2020-08-31
    */
   public Pager<Shop> searchShop(String key, List<Long> mallIds, List<Long> currentMallIds, List<Long> currentShopIds, int pageIndex, int pageSize) {
      List<Shop> shopList = new ArrayList<>();
      long totalCount = 0;
      Criteria criteria = new Criteria();
      // 忽略大小写全匹配商户ID，模糊匹配商户名称
      if (key != null && !key.isBlank()) {
         Pattern pattern = Pattern.compile("^.*" + key + ".*$", Pattern.CASE_INSENSITIVE);
         criteria.orOperator(Criteria.where(NAME).regex(pattern),
                 Criteria.where(_id).is(key)
         );
      }
      //限制商场的查询
      mallIds = ListUtils.intersection(mallIds, currentMallIds);
      if (!mallIds.isEmpty()) {
         criteria.and(MALLID).in(mallIds);
      }
      //所属商户，用于用户商户权限过滤
      if (currentShopIds != null && !currentShopIds.isEmpty()) {
         criteria.and(_id).in(currentShopIds);
      }
      Query query = new Query(criteria);
      totalCount = mongoTemplateSP.count(query, Shop.class);
      if (totalCount > 0) {
         query.fields().include(_id);
         query.fields().include(NAME);
         query.fields().include(LOGO);
         query.with(Sort.by(Sort.Direction.DESC, _id));
         query.limit(pageSize).skip((long) (pageIndex - 1) * pageSize);
         shopList = mongoTemplateSP.find(query, Shop.class);
      }
      return new Pager<>(pageIndex, pageSize, totalCount, shopList);
   }
   //endregion

   /**
    * 根据商场id集合查询所有商户
    * @param mallIds 商场id集合
    * @return List<Shop>
    */
   public List<Shop> getShopListByMallIds(List<Long> mallIds) {
      Criteria criteria = Criteria.where(MALLID).in(mallIds);
      return mongoTemplateSP.find(new Query(criteria), Shop.class);
   }
}
