package com.jd.mallcoo.synccore.service.kafka.mp.usercenter;

import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.saas.BusinessPoolSaas;
import com.jd.mallcoo.crm.pojo.saas.CategorySaas;
import com.jd.mallcoo.synccore.model.mp.spmall.MallCategoryRequest;
import com.jd.mallcoo.synccore.model.mp.usercenter.UserBusinessPoolRequest;
import com.jd.mallcoo.synccore.repository.saas.BusinessPoolSaasRepository;
import com.jd.mallcoo.synccore.repository.saas.CategorySaasRepository;
import com.jd.mallcoo.synccore.repository.saas.DataSyncLogRepository;
import com.jd.mallcoo.synccore.repository.spmall.SPMall_MallCategoryRepository;
import com.jd.mallcoo.synccore.repository.usercenter.UserCenter_UserBusinessPoolRepository;
import com.jd.mallcoo.synccore.service.kafka.mp.SaasCommonUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * The Service for UserCenter.UserBusinessPool syncing to SAAS
 *
 * @author wangchongfei
 * @date 2021/7/22 15:54
 */
@Service
public class MP_UserBusinessPoolService {

    @Autowired
    BusinessPoolSaasRepository businessPoolSaasRep;

    @Autowired
    UserCenter_UserBusinessPoolRepository userCenter_userBusinessPoolRep;

    @Autowired
    private DataSyncLogRepository dataSyncLogRep;

    /**
     * 商场数据变更
     *
     * @param request
     */
    public void syncUpdate(UserBusinessPoolRequest request) {
        try {
            //数据被删除（物理删除）
            if (request.get__deleted()!=null && request.get__deleted()) {
                businessPoolSaasRep.delete(request.getId());
            }
            //创建或修改
            else if (request.get__op().equalsIgnoreCase("c") || request.get__op().equalsIgnoreCase("u")) {
                addOrUpdateToSaas(request);
            }
        }
        catch (Exception ex)
        {
            String message=ex.toString().substring(0,ex.toString().length()>256?255: ex.toString().length());

            dataSyncLogRep.insert(request.get__collection(),""+request.getId(),"business_pool",0,message);
        }
    }

    /**
     * 新增/更新
     * @param request
     */
    public void addOrUpdateToSaas(UserBusinessPoolRequest request)
    {
        request=userCenter_userBusinessPoolRep.getById(request.getId());
        if(request==null)
        {
            //spMall中不存在这条数据，则不需要更新
            return;
        }
        BusinessPoolSaas dataNew=dataBox(request);

        BusinessPoolSaas dataOld=businessPoolSaasRep.getById(request.getId());
        if(dataOld==null)
        {
            //新增
            dataNew.setBizStatus(BizStatusEnum.NORMAL.getCode());
            businessPoolSaasRep.insert(dataNew);
        }
        else
        {
            //fix-20230628: 卓越需要新建一个项目，做成会员通积分不通，所以将卓越所有的积分池和会员池字段不做同步，交由人工维护
            Long zhuoyueGroupId=1818L;
            Long exculdeBusinessPoolId=1847L;
            if(dataNew.getGroupId().equals(zhuoyueGroupId) && dataNew.getId().equals(exculdeBusinessPoolId))
            {
                dataNew.setBusinessType(dataOld.getBusinessType());
            }
            //更新
            businessPoolSaasRep.updateById(dataNew);
        }

        return;
    }

    /**
     * 数据封装
     * @param request
     * @return
     */
    public BusinessPoolSaas dataBox(UserBusinessPoolRequest request)
    {
        BusinessPoolSaas businessPoolSaas=new BusinessPoolSaas();
        businessPoolSaas.setId(request.getId());
        businessPoolSaas.setGroupId(request.getGroupID());
        businessPoolSaas.setBusinessType(request.getBusinessType());
        businessPoolSaas.setName(request.getName());
        businessPoolSaas.setBizStatus(SaasCommonUtil.getBizStatus(request.getStatus()));

        return businessPoolSaas;
    }
}
