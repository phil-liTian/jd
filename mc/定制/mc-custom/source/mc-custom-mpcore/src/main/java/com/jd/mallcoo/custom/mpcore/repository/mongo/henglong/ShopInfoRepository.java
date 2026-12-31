package com.jd.mallcoo.custom.mpcore.repository.mongo.henglong;

import com.jd.mallcoo.custom.common.enums.hj.ServiceOrderPayStatusEnum;
import com.jd.mallcoo.custom.common.enums.hj.ServiceOrderRefundStatusEnum;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.henglong.GetShopListRequest;
import com.jd.mallcoo.custom.mp.contract.request.huiju.GetReceiveAggregationRequest;
import com.jd.mallcoo.custom.mp.contract.response.henglong.GetShopListRes;
import com.jd.mallcoo.custom.mp.contract.response.huiju.ServiceAggregationResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.henglong.HLShopInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.JGHStoredOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.XTDRelegationDetailed;
import io.swagger.annotations.ApiModelProperty;
import org.apache.commons.lang3.StringUtils;
import org.apache.kafka.common.protocol.types.Field;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:07
 */
@Repository
public class ShopInfoRepository extends BaseRepository<HLShopInfo> {

    @Autowired
    MongoTemplate mongoTemplate;

    public Boolean insertAll(List<HLShopInfo> entityList){

        mongoTemplate.insertAll(entityList);
        return true;
    }

    public Pager<GetShopListRes> qryShopPage(GetShopListRequest req) {

        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        List<Criteria> criteriaList=new ArrayList<>();

        if (StringUtils.isNotEmpty(req.getShopName())) {
            try {
                criteriaList.add(new Criteria().orOperator(Criteria.where("ShopID").is(Long.parseLong(req.getShopName())),Criteria.where("ShopName").regex(".*" + req.getShopName() + ".*")));
            }catch (Exception ex){
                criteriaList.add(Criteria.where("ShopName").regex(".*" + req.getShopName() + ".*"));
            }
        }
        if(req.getStatus() != null){
            if(req.getStatus() == 1){
                criteriaList.add(Criteria.where("Status").is(1));
            }else if(req.getStatus() == 0){
                criteriaList.add(Criteria.where("Status").is(0));
            }else{
                criteriaList.add(Criteria.where("Status").ne(1));
            }
        }
        if(req.getHiddenStatus() != null){
            if(req.getHiddenStatus() == 0){
                criteriaList.add(Criteria.where("HiddenStatus").ne(1));
            }else if(req.getHiddenStatus() == 1){
                criteriaList.add(Criteria.where("HiddenStatus").is(1));
            }
        }

        if(req.getCategoryID() != null){
            criteriaList.add(Criteria.where("SubCommercialTypeID").is(req.getCategoryID()));
        }
        if(req.getCategoryThemeID() != null){
            criteriaList.add(Criteria.where("ThemeCommercialTypeID").is(req.getCategoryThemeID()));
        }
        if(req.getSyncStatus() != null){
            if(req.getSyncStatus() == 1){
                criteriaList.add(new Criteria().orOperator(Criteria.where("SyncStatus").is(1),Criteria.where("CrmSyncStatus").is(1)));
            }else if(req.getSyncStatus() == 2 || req.getSyncStatus() == 3){
                criteriaList.add(Criteria.where("SyncStatus").is(req.getSyncStatus()));
            }else if(req.getSyncStatus() == 4){
                criteriaList.add(Criteria.where("CrmSyncStatus").is(2));
            }
        }
        if(!CollectionUtils.isEmpty(criteriaList))
        {
            criteria=criteria.andOperator(criteriaList);
        }
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GetShopListRes.class, "UpdateTime");
    }

    /**
     * 更新 shopID  /  shopCode
     * @param
     * @return
     */
    public boolean updateShopInfo(long mallId, long id, Long shopId) {
        return updateShopInfo(mallId, id, shopId, null,1,null,null, null);
    }

    public boolean updateShopInfo(long mallId, long id, Integer syncCode) {
        return updateShopInfo(mallId, id, null, null, syncCode,null,null, null);
    }

    public boolean updateCRMShopInfo(long mallId, long id, Integer crmSyncCode, Integer status) {
        return updateShopInfo(mallId, id, null, null,null, crmSyncCode, null, status);
    }

    public boolean updateShopInfo(long mallId, long id, Long shopId, String shopCode, Integer syncCode, Integer crmSyncCode, Boolean hasCreate, Integer status) {
        Update update = new Update();
        if(shopId != null && shopId > 0){
            update.set("ShopID", shopId);
        }
        if(StringUtils.isNotEmpty(shopCode)){
            update.set("ShopCode", shopCode);
        }
        if(syncCode != null){
            update.set("SyncStatus", syncCode);
        }
        if(crmSyncCode != null){
            update.set("CrmSyncStatus", crmSyncCode);
        }
        if(status != null){
            update.set("Status", status);
        }
        if(hasCreate != null){
            update.set("HasCreateTenant", hasCreate);
        }
        // 检查是否设置了更新字段
        if (update.getUpdateObject().isEmpty()) {
            // 未设置更新字段
            return false;
        }
        Query query = new Query(Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.ID).is(id)
                .and(DBConsts.IS_DEL).ne(true));
        var updateResult = mongoTemplate.updateFirst(query, update, HLShopInfo.class);
        return updateResult.getModifiedCount() > 0;
    }

    public boolean updateShopInfoDoorNo(long mallId, long id, String doorNo, String pinYin, String desc, List<String>  phoneList, List<String>  photoList) {
        Update update = new Update();
        if(StringUtils.isNotEmpty(doorNo)){
            update.set("DoorNo", doorNo);
        }
        if(StringUtils.isNotEmpty(pinYin)){
            update.set("ShopPinYin", pinYin);
            //首字母
            char initial = Character.toUpperCase(pinYin.charAt(0));
            update.set("Initial", String.valueOf(initial));
        }
        if(StringUtils.isNotEmpty(desc)){
            update.set("Desc", desc);
        }
        if(!CollectionUtils.isEmpty(phoneList)){
            update.set("TelPhoneList", phoneList);
        }
        if(!CollectionUtils.isEmpty(photoList)){
            update.set("BannerList", photoList);
        }
        // 检查是否设置了更新字段
        if (update.getUpdateObject().isEmpty()) {
            // 未设置更新字段
            return false;
        }
        Query query = new Query(Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.ID).is(id)
                .and(DBConsts.IS_DEL).ne(true));
        var updateResult = mongoTemplate.updateFirst(query, update, HLShopInfo.class);
        return updateResult.getModifiedCount() > 0;
    }

    public boolean updateCategoryName(long mallID, List<Long> idList, String categoryName, String subCategoryName){
        if(mallID < 0 || CollectionUtils.isEmpty(idList)){
            return false;
        }
        Update update = new Update();
        if(StringUtils.isNotEmpty(categoryName)){
            update.set("CommercialTypeName", categoryName);
        }
        if(StringUtils.isNotEmpty(subCategoryName)){
            update.set("SubCommercialTypeName", subCategoryName);
        }
        // 检查是否设置了更新字段
        if (update.getUpdateObject().isEmpty()) {
            // 未设置更新字段
            return false;
        }
        Query query = new Query(Criteria.where(DBConsts.MAll_ID).is(mallID).and(DBConsts.ID).in(idList)
                .and(DBConsts.IS_DEL).ne(true));
        var updateResult = mongoTemplate.updateMulti(query, update, HLShopInfo.class);
        return updateResult.getModifiedCount() > 0;
    }


    public boolean batchDeleteShopInfo(long mallID, long updateId, String updateName){
        if(mallID < 0 || updateId < 0 || StringUtils.isEmpty(updateName)){
            return false;
        }
        Update update = new Update();
        update.set("UpdatorID", updateId);
        update.set("Updator", updateName);
        update.set("UpdateTime", LocalDateTime.now());
        update.set("IsDel", true);

        Query query = new Query(Criteria.where(DBConsts.MAll_ID).is(mallID).and(DBConsts.IS_DEL).ne(true));
        var updateResult = mongoTemplate.updateMulti(query, update, HLShopInfo.class);
        return updateResult.getModifiedCount() > 0;
    }

}
