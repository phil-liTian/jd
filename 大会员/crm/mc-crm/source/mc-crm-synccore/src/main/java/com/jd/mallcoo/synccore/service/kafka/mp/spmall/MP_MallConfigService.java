package com.jd.mallcoo.synccore.service.kafka.mp.spmall;

import com.jd.mallcoo.crm.pojo.saas.ProjectSaas;
import com.jd.mallcoo.synccore.model.mp.spmall.MallConfigRequest;
import com.jd.mallcoo.synccore.repository.saas.DataSyncLogRepository;
import com.jd.mallcoo.synccore.repository.saas.ProjectSaasRepository;
import com.jd.mallcoo.synccore.repository.spmall.SPMall_MallConfigRepository;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;


/**
 * The Service for Mp.MallConfig syncing to SAAS
 *
 * @author wangchongfei
 * @date 2021/7/22 15:54
 */
@Service
public class MP_MallConfigService {

    @Autowired
    ProjectSaasRepository projectSaasRep;

    @Autowired
    SPMall_MallConfigRepository spMall_mallConfigRep;

    @Autowired
    private DataSyncLogRepository dataSyncLogRep;
    /**
     * 商场数据变更
     *
     * @param request
     */
    public void syncUpdate(MallConfigRequest request) {
        try
        {
            //数据被删除（物理删除）
            if (request.get__deleted()!=null && request.get__deleted()) {
                //删除不做处理
                //projectSaasRep.delete(request.getId());
            }
            //创建或修改
            else if (request.get__op().equalsIgnoreCase("c") || request.get__op().equalsIgnoreCase("u")) {
                addOrUpdateToSaas(request);
            }
        }
        catch (Exception ex)
        {
            String message=ex.toString().substring(0,ex.toString().length()>256?255: ex.toString().length());

            dataSyncLogRep.insert(request.get__collection(),""+request.getId(),"mallConfig",0,message);
        }
    }

    /**
     * 新增/更新
     * @param request
     */
    public void addOrUpdateToSaas(MallConfigRequest request)
    {
        request=spMall_mallConfigRep.getById(request.getId());
        if(request==null)
        {
            //spMall中不存在这条数据，则不需要更新
            return;
        }

        //通过mallId获取project
        ProjectSaas dataOld=projectSaasRep.getById(request.getMallID());

        if(dataOld!=null)
        {
            //更新是否支持国际手机号，以及国际手机号的配置
            dataOld.setSupportInterMobile(request.isInternationalMobileNumber());

            if(request.getInternationalMobileIDList()==null || request.getInternationalMobileIDList().size()==0){
                dataOld.setInterMobileList("");
            }
            var interMobileListStr= StringUtils.join(request.getInternationalMobileIDList(),",");
            dataOld.setInterMobileList(interMobileListStr);
            projectSaasRep.updateById(dataOld);
        }

        return;
    }
}
