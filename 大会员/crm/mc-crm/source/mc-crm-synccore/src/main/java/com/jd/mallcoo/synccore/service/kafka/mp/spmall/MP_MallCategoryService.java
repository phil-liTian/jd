package com.jd.mallcoo.synccore.service.kafka.mp.spmall;

import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.saas.CategorySaas;
import com.jd.mallcoo.synccore.model.mp.spmall.MallCategoryRequest;
import com.jd.mallcoo.synccore.repository.saas.CategorySaasRepository;
import com.jd.mallcoo.synccore.repository.saas.DataSyncLogRepository;
import com.jd.mallcoo.synccore.repository.spmall.SPMall_MallCategoryRepository;
import com.jd.mallcoo.synccore.repository.spmall.SPMall_MallRepository;
import com.jd.mallcoo.synccore.service.kafka.mp.SaasCommonUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * The Service for Mp.MallCategory syncing to SAAS
 *
 * @author wangchongfei
 * @date 2021/7/22 15:54
 */
@Service
public class MP_MallCategoryService {

    @Autowired
    CategorySaasRepository categorySaasRep;

    @Autowired
    SPMall_MallCategoryRepository spMall_mallCategoryRep;

    @Autowired
    SPMall_MallRepository spMall_mallRep;

    @Autowired
    private DataSyncLogRepository dataSyncLogRep;

    /**
     * 商场数据变更
     *
     * @param request
     */
    public void syncUpdate(MallCategoryRequest request) {
        try
        {
            //数据被删除（物理删除）
            if (request.get__deleted()!=null && request.get__deleted()) {
                categorySaasRep.delete(request.getId());
            }
            //创建或修改
            else if (request.get__op().equalsIgnoreCase("c") || request.get__op().equalsIgnoreCase("u")) {
                addOrUpdateToSaas(request);
            }
        }
        catch (Exception ex)
        {
            String message=ex.toString().substring(0,ex.toString().length()>256?255: ex.toString().length());

            dataSyncLogRep.insert(request.get__collection(),""+request.getId(),"category",0,message);
        }
    }

    /**
     * 新增/更新
     * @param request
     */
    public void addOrUpdateToSaas(MallCategoryRequest request)
    {
        request=spMall_mallCategoryRep.getById(request.getId());
        if(request==null)
        {
            //spMall中不存在这条数据，则不需要更新
            return;
        }
        CategorySaas dataNew=dataBox(request);

        CategorySaas dataOld=categorySaasRep.getById(request.getId());
        if(dataOld==null)
        {
            //新增
            dataNew.setBizStatus(BizStatusEnum.NORMAL.getCode());
            categorySaasRep.insert(dataNew);
        }
        else
        {
            //更新
            categorySaasRep.updateById(dataNew);
        }

        return;
    }

    /**
     * 数据封装
     * @param request
     * @return
     */
    public CategorySaas dataBox(MallCategoryRequest request)
    {
        CategorySaas categorySaas=new CategorySaas();
        categorySaas.setId(request.getId());

        var mall=spMall_mallRep.getById(request.getMallID());
        if(mall!=null && mall.getGroupID()!=null)
        {
            categorySaas.setGroupId(mall.getGroupID());
        }
        else
        {
            categorySaas.setGroupId(0L);
        }

        categorySaas.setProjectId(request.getMallID());
        categorySaas.setParentId(request.getParentID());
        categorySaas.setCode(request.getCode());

        //name指定长度32
        String name="";
        if(request.getName()!=null) {
            name = request.getName().substring(0, request.getName().length() > 32 ? 32 : request.getName().length());
        }
        categorySaas.setName(name);

        categorySaas.setLevel(request.getLevel());
        categorySaas.setBizStatus(SaasCommonUtil.getBizStatus(request.getStatus()));

        return categorySaas;
    }
}
