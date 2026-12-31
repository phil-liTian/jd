package com.jd.mallcoo.mp.mp.core.business;

import com.jd.mallcoo.mp.common.enums.SysfuncUsage;
import com.jd.mallcoo.mp.common.enums.common.MSysfunctionList;
import com.jd.mallcoo.mp.common.enums.common.CmsType;
import com.jd.mallcoo.mp.common.enums.common.SysfuncOptionType;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.SysfunctionResRepo;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Component;

import java.util.List;
import java.util.stream.Collectors;

@Component
public class SysfuncFixHelper {

    @Autowired
    private SysfunctionResRepo sysfunctionResRepo;

    @Autowired
    private SysfuncResHelper sysfuncResHelper;

    public void fixSysfunctionRes_SelfIntegral(Long userID, String userName) {
        Query query = new Query();
        query.addCriteria(Criteria.where("OptionLevel1").is(MSysfunctionList.UserCenter.getCode()));
        query.addCriteria(Criteria.where("OptionLevel2").is(MSysfunctionList.SelfIntegral.getCode()));
        List<SysfunctionRes> list = sysfunctionResRepo.getMongoTemplate().find(query, SysfunctionRes.class);
        for (SysfunctionRes item : list) {
            item.setOptionLevel1(MSysfunctionList.Integral.getCode());
            item.setResDesc("积分>自动积分");
            sysfuncResHelper.updateSysfunctionRes(item, userID, userName);
        }
    }

    public void fixSysfunctionRes_OptionType(Long userID, String userName) {
        Query query = new Query();
        query.addCriteria(Criteria.where("CmsType").is(CmsType.Sysfunc.getCode()));
        query.addCriteria(Criteria.where("OptionType").is(SysfuncOptionType.CustomUrl.getCode()));
        List<SysfunctionRes> list = sysfunctionResRepo.getMongoTemplate().find(query, SysfunctionRes.class);
        for (SysfunctionRes item : list) {
            item.setOptionType(SysfuncOptionType.Url.getCode());
            sysfuncResHelper.updateSysfunctionRes(item, userID, userName);
        }
    }

    public List<Long> fixSysfunctionRes_UCUrl(Long userID, String userName) {
        Query query = new Query();
        query.addCriteria(Criteria.where("Url").regex("m-p\\.mallcoo\\.cn"));
        List<SysfunctionRes> list = sysfunctionResRepo.getMongoTemplate().find(query, SysfunctionRes.class);
        for (SysfunctionRes item : list) {
            if (item.getUrl() != null) {
                item.setUrl(item.getUrl().replace("m-p.mallcoo.cn", "m.mallcoo.cn"));
            }
            if (item.getResDesc() != null) {
                item.setResDesc(item.getResDesc().replace("m-p.mallcoo.cn", "m.mallcoo.cn"));
            }
            sysfuncResHelper.updateSysfunctionRes(item, userID, userName);
        }
        return list.stream().map(SysfunctionRes::getId).collect(Collectors.toList());
    }

    public void fixSysfunctionRes_Notice(Long userID, String userName) {
        List<SysfunctionRes> list = getSysfunctionRes_RowNotice();
        for (SysfunctionRes item : list) {
            item.setOptionLevel1(MSysfunctionList.Notice.getCode());
            item.setOptionLevel2(null);
            item.setResDesc("消息中心");
            sysfuncResHelper.updateSysfunctionRes(item, userID, userName);
        }
    }

    public List<SysfunctionRes> getSysfunctionRes_RowNotice() {
        Query query = new Query();
        query.addCriteria(Criteria.where("OptionLevel2").is(MSysfunctionList.Notice.getCode()));
        query.addCriteria(Criteria.where("Usage").is(SysfuncUsage.ROW.getCode()));
        return sysfunctionResRepo.getMongoTemplate().find(query, SysfunctionRes.class);
    }
}