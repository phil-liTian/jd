package com.jd.mallcoo.synccore.service.kafka.mp.spmall;

import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.CrmTypeEnum;
import com.jd.mallcoo.crm.pojo.saas.OrganizeSaas;
import com.jd.mallcoo.synccore.model.mp.spmall.MallGroupRequest;
import com.jd.mallcoo.synccore.repository.saas.DataSyncLogRepository;
import com.jd.mallcoo.synccore.repository.saas.OrganizeSaasRepository;
import com.jd.mallcoo.synccore.repository.spmall.SPMall_MallGroupRepository;
import com.jd.mallcoo.synccore.service.kafka.mp.SaasCommonUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * The Service for Mp.MallGroup syncing to SAAS
 *
 * @author wangchongfei
 * @date 2021/7/22 15:54
 */
@Service
public class MP_MallGroupService {

    @Autowired
    OrganizeSaasRepository organizeSaasRep;

    @Autowired
    SPMall_MallGroupRepository spMall_MallGroupRep;

    @Autowired
    private DataSyncLogRepository dataSyncLogRep;

    /**
     * 商场数据变更
     *
     * @param request
     */
    public void syncUpdate(MallGroupRequest request) {
        try
        {
            //数据被删除（物理删除）
            if (request.get__deleted()!=null && request.get__deleted()) {
                organizeSaasRep.delete(request.getId());
            }
            //创建或修改
            else if (request.get__op().equalsIgnoreCase("c") || request.get__op().equalsIgnoreCase("u")) {
                addOrUpdateToSaas(request);
            }
        }
        catch (Exception ex)
        {
            String message=ex.toString().substring(0,ex.toString().length()>256?255: ex.toString().length());

            dataSyncLogRep.insert(request.get__collection(),""+request.getId(),"organize",0,message);
        }
    }

    /**
     * 新增/更新
     * @param request
     */
    public void addOrUpdateToSaas(MallGroupRequest request)
    {
        request=spMall_MallGroupRep.getById(request.getId());
        if(request==null)
        {
            //spMall中不存在这条数据，则不需要更新
            return;
        }
        OrganizeSaas dataNew=dataBox(request);

        OrganizeSaas dataOld=organizeSaasRep.getById(request.getId());
        if(dataOld==null)
        {
            //设置默认值，并新增

            dataNew.setIsEmpty(0);
            dataNew.setBizStatus(BizStatusEnum.NORMAL.getCode());
            organizeSaasRep.insert(dataNew);
        }
        else
        {
            //更新
            organizeSaasRep.updateById(dataNew);
        }

        return;
    }

    /**
     * 数据封装
     * @param request
     * @return
     */
    public OrganizeSaas dataBox(MallGroupRequest request)
    {
        OrganizeSaas organizeSaas=new OrganizeSaas();
        organizeSaas.setId(request.getId());
        organizeSaas.setName(request.getName());

        //name指定长度32
        if(request.getName()!=null) {
            String name = request.getName().substring(0, request.getName().length() > 32 ? 32 : request.getName().length());
            organizeSaas.setName(name);
        }
        else
        {
            organizeSaas.setName("");
        }

        organizeSaas.setBizStatus(SaasCommonUtil.getBizStatus(request.getStatus()));
        organizeSaas.setCrmType(request.getCRMType()!=null?request.getCRMType(): CrmTypeEnum.NONE.getCode());
        //简介字段不同步，如果同步，需要考虑字符串长度问题
        //organizeSaas.setOgDesc(request.getDesc());
        if(request.getGroupBonusType()!=null)
        {
            organizeSaas.setBusinessPoolType(request.getGroupBonusType().intValue());
        }
        else
        {
            organizeSaas.setBusinessPoolType(0);
        }

        if(request.getProjectType()!=null && request.getProjectType().intValue()==2)
        {
            organizeSaas.setIsMultiProject(1);
        }
        else
        {
            organizeSaas.setIsMultiProject(0);
        }

        return organizeSaas;
    }
}
