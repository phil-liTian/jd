package com.jd.mallcoo.sms.center.mp.core.repository.mongo;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.sms.center.common.enums.Owner;
import com.jd.mallcoo.sms.center.common.enums.SmsSendTypeEnum;
import com.jd.mallcoo.sms.center.common.enums.SmsState;
import com.jd.mallcoo.sms.center.common.enums.SmsType;
import com.jd.mallcoo.sms.center.common.headerContext.HeaderContextUtil;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.pojo.mongo.base.DBConst;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author lxq
 * @date 2023-04-25
 */
@Repository
public class SmsSettingRepo extends SMSCenterBaseRepo<SmsSetting, String> {

    /**
     * 变更状态
     *
     * @param Id
     * @param status
     * @return
     */
    public SmsSetting updateStatus(String Id, int status) {
        Criteria criteria = Criteria.where(DBConst.ID).is(Id).and(DBConst.IS_DEL).ne(true);
        if (status == -1) {
            criteria.and("Status").is(0);
        } else if (status == 0) {
            criteria.and("Status").is(-1);
        }
        Update update = new Update();
        update.set("Status", status);
        CMSUserDTO currentUser= AuthContextUtil.getCurrentUser();
        update.set(DBConst.UPDATER_ID,currentUser.getId());
        update.set(DBConst.UPDATER,currentUser.getName());
        update.set(DBConst.UPDATE_TIME, LocalDateTime.now());
        FindAndModifyOptions options = new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(criteria), update, options, SmsSetting.class);
    }

    /**
     * 删除
     *
     * @param Id
     * @return
     */
    public SmsSetting delete(String Id) {
        Criteria criteria = Criteria.where(DBConst.ID).is(Id).and(DBConst.IS_DEL).ne(true);
        Update update = new Update();
        update.set(DBConst.IS_DEL, true);
        CMSUserDTO currentUser= AuthContextUtil.getCurrentUser();
        update.set(DBConst.UPDATER_ID,currentUser.getId());
        update.set(DBConst.UPDATER,currentUser.getName());
        update.set(DBConst.UPDATE_TIME, LocalDateTime.now());
        FindAndModifyOptions options = new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(criteria), update, options, SmsSetting.class);
    }

    /**
     * 判断是否存在
     *
     * @param mallId
     * @return
     */
    public boolean exists(long mallId, String id, SmsSendTypeEnum smsSendType, SmsType smsType) {
        Criteria criteria = Criteria.where(DBConst.MAll_ID).is(mallId).and(DBConst.IS_DEL).ne(true)
                .and("SmsSendType").is(smsSendType).and("SmsType").is(smsType).and("ProjectType").is(HeaderContextUtil.getProjectType());
        if (id != null) {
            criteria = criteria.and(DBConst.ID).ne(id);
        }
        return mongoTemplate.exists(new Query(criteria), SmsSetting.class);
    }


    public List<SmsSetting> GetBalanceNoticeSmsSettings(List<String> suppliers)
    {
        Criteria criteria = Criteria.where("Supplier").in(suppliers).and(DBConst.IS_DEL).ne(true)
                .and("Status").is(SmsState.NORMAL.getCode()).and("Owner").is(Owner.MALL_COO);

        return mongoTemplate.find(new Query(criteria),SmsSetting.class);
    }

}
