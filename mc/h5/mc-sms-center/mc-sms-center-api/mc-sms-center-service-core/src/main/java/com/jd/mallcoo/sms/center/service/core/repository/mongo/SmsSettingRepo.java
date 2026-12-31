package com.jd.mallcoo.sms.center.service.core.repository.mongo;

import com.jd.mallcoo.sms.center.common.enums.*;
import com.jd.mallcoo.sms.center.common.headerContext.HeaderContextUtil;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.pojo.mongo.base.DBConst;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.util.List;
import java.util.Map;

/**
 * @author lxq
 * @date 2023-05-23
 */
@Repository
public class SmsSettingRepo extends SMSCenterBaseRepo<SmsSetting, String> {

    public SmsSetting getSettingByMallIdAndId(long mallId,String id){
        Criteria criteria = Criteria.where(DBConst.MAll_ID).is(mallId).and(DBConst.ID).is(id)
                .and("Status").is(SmsState.NORMAL.getCode()).and(DBConst.IS_DEL).ne(true);
        return get(new Query(criteria), ReadPreference.primaryPreferred());
    }
    /**
     * 根据短信类型获取商场列表
     *
     * @param mallId      商场id
     * @param smsSendType 验证短信0/营销短信1/单发营销2/彩信3
     * @param smsType     0：国内；1:国际
     * @return
     */
    public SmsSetting GetMallByMallIdAndSendType(long mallId, int smsSendType, int smsType) {
        if (smsType == 0) {
            Criteria criteria = Criteria.where(DBConst.MAll_ID).is(mallId).and("SmsSendType").is(smsSendType)
                    .and("Status").is(SmsState.NORMAL.getCode()).and("SmsType")
                    .ne(SmsType.International.getCode()).and(DBConst.IS_DEL).ne(true).and("ProjectType").is(HeaderContextUtil.getProjectType());
            return get(new Query(criteria));
        }
        Criteria criteria = Criteria.where(DBConst.MAll_ID).is(mallId).and("SmsSendType").is(smsSendType)
                .and("Status").is(SmsState.NORMAL.getCode()).and("SmsType")
                .is(SmsType.International.getCode()).and(DBConst.IS_DEL).ne(true).and("ProjectType").is(HeaderContextUtil.getProjectType());
        return get(new Query(criteria));
    }

    /**
     * 根据发送类型获取支持该类型的商场列表（详细版）
     *
     * @param smsSendType
     * @return
     */
    public List<SmsSetting> GetMallListDetailBySendType(int smsSendType) {
        Criteria criteria = Criteria.where(DBConst.MAll_ID).gt(0).and("SmsSendType").is(smsSendType)
                .and("Status").is(SmsState.NORMAL.getCode()).and(DBConst.IS_DEL).ne(true).and("ProjectType").is(HeaderContextUtil.getProjectType());
        Query query = new Query(criteria);
        query.fields().include(DBConst.MAll_ID, "SmsNonstandard");
        return getList(query);
    }

    /**
     * @param mallId
     * @param smsSendType 发送类型
     * @param smsType     短信类型
     * @param mMSType     彩信配置类型
     * @return
     */
    public SmsSetting GetSmsSetting(long mallId, int smsSendType, int smsType, MMSType mMSType) {
        if (smsType == 0) {
            Criteria criteria = Criteria.where(DBConst.MAll_ID).is(mallId).and("SmsSendType").is(smsSendType)
                    .and("Status").is(SmsState.NORMAL.getCode())
                    .and("SmsType").ne(SmsType.International.getCode())
                    .and("MMSType").is(mMSType.getCode()).and(DBConst.IS_DEL).ne(true).and("ProjectType").is(HeaderContextUtil.getProjectType());
            return get(new Query(criteria));
        }
        Criteria criteria = Criteria.where(DBConst.MAll_ID).is(mallId).and("SmsSendType").is(smsSendType)
                .and("Status").is(SmsState.NORMAL.getCode()).and("SmsType").is(SmsType.International.getCode())
                .and("MMSType").is(mMSType.getCode()).and(DBConst.IS_DEL).ne(true).and("ProjectType").is(HeaderContextUtil.getProjectType());
        return get(new Query(criteria));
    }

    //region 视频彩信

    /**
     * 获取短信配置
     * @param mallId
     * @return
     */
    public SmsSetting GetVideoSmsSetting(long mallId) {
        Criteria criteria = Criteria.where(DBConst.MAll_ID).is(mallId).and("SmsSendType").is(4)
                .and("Status").is(SmsState.NORMAL.getCode()).and(DBConst.IS_DEL).ne(true).and("ProjectType").is(HeaderContextUtil.getProjectType());
        return get(new Query(criteria));
    }

    public SmsSetting get(Map<String, Object> according) {
        Query query = Query.query(this.criteriaDefinition(according));
        return this.get(query);
    }
    //endregion


   //region 获取需要余额提醒的配置

    /**
     * 获取需要余额提醒的配置
     * @return
     */
    public List<SmsSetting> getBalanceNoticeSmsSettings(List<String> suppliers,List<Long> mallIds){
        Criteria criteria = Criteria.where("Status").is(SmsState.NORMAL.getCode())
                .and("Owner").is(Owner.MALL_COO.getCode())
                .and(DBConst.IS_DEL).ne(true);
        if(!CollectionUtils.isEmpty(suppliers)){
            criteria=criteria.and("Supplier").in(suppliers);
        }
        if(!CollectionUtils.isEmpty(mallIds)){
            criteria=criteria.and(DBConst.MAll_ID).in(mallIds);
        }
        Query query=new Query(criteria);
        query.fields().include(DBConst.ID,DBConst.MAll_ID,DBConst.MALL_NAME,"SmsSendType","Owner","Supplier","UserId","Password","SmsType");
        return mongoTemplate.find(query,SmsSetting.class);
    }
    //endregion

    //region 根据商场ID获取可使用的短信配置

    /**
     * 根据发送类型获取支持该类型的商场列表（详细版）
     *
     * @param mallId
     * @return
     */
    public List<SmsSetting> getSmsSettingListByMallID(long mallId) {
        Criteria criteria = Criteria.where(DBConst.MAll_ID).is(mallId)
                .and("Status").is(SmsState.NORMAL.getCode()).and(DBConst.IS_DEL).ne(true).and("ProjectType").is(HeaderContextUtil.getProjectType());
        Query query = new Query(criteria);
        query.fields().include(DBConst.MAll_ID, DBConst.ID,DBConst.MALL_NAME,"UserId","Supplier","SmsSendType","MMSType","SmsType");
        return getList(query);
    }
    //endregion
    /**
     * 根据短信类型获取商场列表
     *
     * @param mallId      商场id
     * @param smsSendType 验证短信0/营销短信1/单发营销2/彩信3
     * @param userId    账号
     * @return
     */
    public SmsSetting getSmsSetting(long mallId, int smsSendType, String  userId) {
        Criteria criteria = Criteria.where(DBConst.MAll_ID).is(mallId).and("SmsSendType").is(smsSendType).and("UserId").is(userId)
                .and("Status").is(SmsState.NORMAL.getCode()).and(DBConst.IS_DEL).ne(true).and("ProjectType").is(HeaderContextUtil.getProjectType());
        return get(new Query(criteria));
    }

    /**
     * 获取通知短信类型
     * @param mallId
     * @return
     */
    public  List<SmsSetting> getNoticeSmsSetting(long mallId){
        Criteria criteria = Criteria.where(DBConst.MAll_ID).is(mallId).and("SmsSendType").is(SmsSendTypeEnum.NOTICE_SMS.getCode())
                .and("Status").is(SmsState.NORMAL.getCode()).and(DBConst.IS_DEL).ne(true);
        return getList(new Query(criteria));
    }

    /**
     * 根据短信类型获取商场列表
     *
     * @param mallId      商场id
     * @param smsSendType 验证短信0/营销短信1/单发营销2/彩信3
     * @param settingId    配置id
     * @return
     */
    public SmsSetting getSmsSettingBySettingId(long mallId, int smsSendType, String  settingId) {
        Criteria criteria = Criteria.where(DBConst.MAll_ID).is(mallId).and("SmsSendType").is(smsSendType).and(DBConst.ID).is(settingId)
                .and("Status").is(SmsState.NORMAL.getCode()).and(DBConst.IS_DEL).ne(true).and("ProjectType").is(HeaderContextUtil.getProjectType());
        return get(new Query(criteria));
    }

}