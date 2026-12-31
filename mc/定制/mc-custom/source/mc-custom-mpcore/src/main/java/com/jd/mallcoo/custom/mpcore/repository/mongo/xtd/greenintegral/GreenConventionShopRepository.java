package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.greenintegral;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.greenintegral.ConventionShopDto;
import com.jd.mallcoo.custom.mp.contract.request.xtd.greenintegral.ConventionShopListRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.GreenConventionShop;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;
import java.util.regex.Pattern;
import java.util.stream.Collectors;

/**
 * @author liuxiaoqing45
 * @date 2022-08-12
 */
@Repository
public class GreenConventionShopRepository extends BaseRepository<GreenConventionShop> {
    /**
     * 添加商户
     * @return
     */
      public GreenConventionShop addShop(GreenConventionShop shop){
          var where = Criteria.where("ShopId").is(shop.getShopId()).and(DBConsts.MAll_ID).is(shop.getMallid()).and("IsDel").is(false);
          var greenConventionShop = mongoTemplate.findOne(new Query(where),GreenConventionShop.class);
          if (greenConventionShop == null) {
              shop.setIsDel(false);
              shop.setStatus(1);
              greenConventionShop= mongoTemplate.save(shop);
          } else {
              Update update = new Update();
              update.set("ShopName",shop.getShopName());
              update.set("ShopLogo",shop.getShopLogo());
              update.set("ShopPhoto",shop.getShopPhoto());
              update.set("CommercialTypeID",shop.getCommercialTypeID());
              update.set("CommercialTypeName",shop.getCommercialTypeName());
              update.set(DBConsts.UPDATOR_ID,shop.getUpdatorId());
              update.set(DBConsts.UPDATOR,shop.getUpdator());
              update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
              var options=new FindAndModifyOptions();
              options.returnNew(true);
              //options.upsert(true);
              greenConventionShop= mongoTemplate.findAndModify(new Query(where),update,options, GreenConventionShop.class);
          }
          return greenConventionShop;
      }

    /**
     * 更新定制内容
     * @return
     */
      public boolean updateShop(GreenConventionShop shop){
          var where = Criteria.where(DBConsts.ID).is(shop.getId());
          Update update = new Update();
          update.set("Introduce",shop.getIntroduce());
          update.set("ShopPhoto",shop.getShopPhoto());
          update.set("ShopLogo",shop.getShopLogo());
          update.set("Rank",shop.getRank());
          update.set(DBConsts.UPDATOR_ID,shop.getUpdatorId());
          update.set(DBConsts.UPDATOR,shop.getUpdator());
          update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
          return mongoTemplate.findAndModify(new Query(where),update, GreenConventionShop.class)!=null;
      }

    /**
     * 分页获取数据内容
     * @param request
     * @return
     */
      public Pager<ConventionShopDto> getConventionShopList(ConventionShopListRequest request){
          Criteria criteria = Criteria.where("MallID").is(request.getMallID()).and(DBConsts.IS_DEL).ne(true);
          var now=LocalDateTime.now();
          if(request.getStatus()!=null){
              criteria.and("Status").is(request.getStatus());
          }
          if(StringUtils.isNotEmpty(request.getShopName())){
              Pattern pattern = Pattern.compile("^.*" + request.getShopName() + ".*$", Pattern.CASE_INSENSITIVE);
              criteria=criteria.and("ShopName").regex(pattern);
          }
          if(request.getTypeId()!=null){
              criteria.and("Status").is(request.getTypeId());
          }

          Query query = new Query(criteria);
          long totalCount = mongoTemplate.count(query, GreenConventionShop.class);
          query.skip((request.getPageIndex() - 1) * request.getPageSize());
          query.limit(request.getPageSize());
          query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

          List<GreenConventionShop> list = mongoTemplate.find(query, GreenConventionShop.class);
          var dto = ModelConverterUtil.toVos(list, ConventionShopDto.class);
          return new Pager<ConventionShopDto>(request.getPageIndex(), request.getPageSize(), totalCount, dto);
      }
    /**
     * 根据ID获取详情数据
     * @param id
     * @param mallId
     * @return
     */
    public GreenConventionShop getShopById(long id, long mallId){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId);
        return mongoTemplate.findOne(new Query(criteria), GreenConventionShop.class);
    }
    /**
     * 更新状态
     * @return
     */
    public boolean updateStatus(int status,long id){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        if(status==-1){
            update.set("IsDel",true);
        }
        update.set("Status",status);
        var result = mongoTemplate.findAndModify(new Query(criteria), update, GreenConventionShop.class);
        return result !=null;
    }

    /**
     * 获取商户ID
     * @param mallId
     * @return
     */
    public List<Long> getShopIds(long mallId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL).ne(true);
        List<GreenConventionShop> list = mongoTemplate.find(new Query(criteria), GreenConventionShop.class);
        return  list.stream().map(GreenConventionShop::getShopId).collect(Collectors.toList());
    }
}
