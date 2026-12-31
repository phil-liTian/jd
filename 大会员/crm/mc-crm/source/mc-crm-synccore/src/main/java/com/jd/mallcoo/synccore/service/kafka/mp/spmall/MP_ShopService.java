package com.jd.mallcoo.synccore.service.kafka.mp.spmall;


import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.synccore.model.base.Mp_TelPhone;
import com.jd.mallcoo.synccore.model.mp.spmall.ShopRequest;
import com.jd.mallcoo.crm.pojo.json.TelPhone;
import com.jd.mallcoo.crm.pojo.saas.ShopSaas;
import com.jd.mallcoo.synccore.repository.saas.DataSyncLogRepository;
import com.jd.mallcoo.synccore.repository.saas.ShopSaasRepository;
import com.jd.mallcoo.synccore.repository.spmall.SPMall_MallRepository;
import com.jd.mallcoo.synccore.repository.spmall.SPMall_ShopRepository;
import com.jd.mallcoo.synccore.service.kafka.mp.SaasCommonUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import java.util.ArrayList;
import java.util.List;

/**
 * The Service for Mp.Shop syncing to SAAS
 *
 * @author wangchongfei
 * @date 2021/7/22 15:54
 */
@Service
public class MP_ShopService {

    @Autowired
    ShopSaasRepository shopSaasRep;

    @Autowired
    SPMall_ShopRepository spMall_shopRep;

    @Autowired
    SPMall_MallRepository spMall_mallRep;

    @Autowired
    private DataSyncLogRepository dataSyncLogRep;

    /**
     * 商户数据变更
     *
     * @param request
     */
    public boolean syncUpdate(ShopRequest request) {
        try
        {
            //商户数据被删除（物理删除）
            if (request.get__deleted()!=null && request.get__deleted()) {
                shopSaasRep.delete(request.getId());
                return true;
            }
            //创建或修改
            else if (request.get__op().equalsIgnoreCase("c") || request.get__op().equalsIgnoreCase("u")) {
                addOrUpdateToSaas(request);
            }
        }
        catch (Exception ex)
        {
            String message=ex.toString().substring(0,ex.toString().length()>256?255: ex.toString().length());

            dataSyncLogRep.insert(request.get__collection(),""+request.getId(),"shop",0,message);
        }

        return true;
    }


    /**
     * 新增/更新
     * @param request
     */
    public void addOrUpdateToSaas(ShopRequest request)
    {
        request=spMall_shopRep.getById(request.getId());
        if(request==null)
        {
            //spMall中不存在这条数据，则不需要更新
            return;
        }

        ShopSaas dataNew=dataBox(request);

        ShopSaas dataOld=shopSaasRep.getById(request.getId());

        if(dataOld==null)
        {
            //新增
            dataNew.setBizStatus(BizStatusEnum.NORMAL.getCode());
            shopSaasRep.insert(dataNew);
        }
        else
        {
            //更新
            shopSaasRep.updateById(dataNew);
        }

        return;
    }

    /**
     * 数据封装
     * @param request
     * @return
     */
    public ShopSaas dataBox(ShopRequest request)
    {
        ShopSaas shopSaas=new ShopSaas();

        shopSaas.setId(request.getId());
        shopSaas.setProjectId(request.getMallID());

        var mall=spMall_mallRep.getById(request.getMallID());
        if(mall!=null)
        {
            shopSaas.setGroupId(mall.getGroupID()==null?0:mall.getGroupID());
        }
        else
        {
            shopSaas.setGroupId(0L);
        }

        shopSaas.setName(request.getName());
        shopSaas.setSecondaryName(request.getSecondaryName());
        shopSaas.setSearchNum(request.getSearchNum());

        //pinyin指定长度128
        if(request.getPinYin()!=null) {
            String pinyin = request.getPinYin().substring(0, request.getPinYin().length() > 128 ? 128 : request.getPinYin().length());
            shopSaas.setPinyin(pinyin);
        }
        else
        {
            shopSaas.setPinyin("");
        }

        shopSaas.setShopCode(request.getShopCode());
        shopSaas.setCommercialTypeId(request.getCommercialTypeID());
        shopSaas.setCommercialTypeName(request.getCommercialTypeName());
        shopSaas.setSubCommercialTypeId(request.getSubCommercialTypeID());
        shopSaas.setSubCommercialTypeName(request.getSubCommercialTypeName());
        shopSaas.setShopType(request.getShopType()!=null?request.getShopType().intValue():0);
        shopSaas.setShopMode(request.getShopMode()!=null?request.getShopMode().intValue():0);
        shopSaas.setLogo(request.getLogo());
        shopSaas.setPhoto(request.getPhoto());
        //简介字段不同步，如果同步，需要考虑字符串长度问题
        //shopSaas.setBizDesc(request.getDesc());
        shopSaas.setWeight(request.getRank());
        shopSaas.setAddress(request.getAddress());
        shopSaas.setThirdShopId("0");
        shopSaas.setBizStatus(SaasCommonUtil.getBizStatus(request.getStatus()));
        shopSaas.setIsDelete(0);

        List<TelPhone> telPhoneList = new ArrayList<>();
        if(request.getTelphoneList()!=null && request.getTelphoneList().size()>0) {

            for (Mp_TelPhone mp_telPhone : request.getTelphoneList()) {
                TelPhone telPhone = new TelPhone();
                telPhone.phone = mp_telPhone.phone;
                telPhone.phoneRemark = mp_telPhone.phoneRemark;
                ;
                telPhoneList.add(telPhone);
            }
        }
        shopSaas.setTelPhoneList(telPhoneList);

        return shopSaas;
    }
}
