package com.jd.mallcoo.synccore.service.kafka.mp.fullsync;

import com.jd.mallcoo.synccore.model.mp.spmall.MallCategoryRequest;
import com.jd.mallcoo.synccore.model.mp.spmall.MallGroupRequest;
import com.jd.mallcoo.synccore.model.mp.spmall.MallRequest;
import com.jd.mallcoo.synccore.model.mp.spmall.ShopRequest;
import com.jd.mallcoo.synccore.model.mp.usercenter.UserBusinessPoolRequest;
import com.jd.mallcoo.synccore.repository.spmall.SPMall_MallCategoryRepository;
import com.jd.mallcoo.synccore.repository.spmall.SPMall_MallGroupRepository;
import com.jd.mallcoo.synccore.repository.spmall.SPMall_MallRepository;
import com.jd.mallcoo.synccore.repository.spmall.SPMall_ShopRepository;
import com.jd.mallcoo.synccore.repository.usercenter.UserCenter_UserBusinessPoolRepository;
import com.jd.mallcoo.synccore.service.kafka.mp.spmall.MP_MallCategoryService;
import com.jd.mallcoo.synccore.service.kafka.mp.spmall.MP_MallGroupService;
import com.jd.mallcoo.synccore.service.kafka.mp.spmall.MP_MallService;
import com.jd.mallcoo.synccore.service.kafka.mp.spmall.MP_ShopService;
import com.jd.mallcoo.synccore.service.kafka.mp.usercenter.MP_UserBusinessPoolService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collector;
import java.util.stream.Collectors;

/**
 * 全量同步服务
 *
 * @author wangchongfei
 * @date 2021/7/22 15:54
 */
@Service
public class FullSyncService {

    @Autowired
    private SPMall_ShopRepository spMall_shopRep;

    @Autowired
    private MP_ShopService mp_shopService;

    @Autowired
    private SPMall_MallRepository spMall_mallRep;

    @Autowired
    private MP_MallService mp_mallService;

    @Autowired
    private SPMall_MallCategoryRepository spMall_mallCategoryRep;

    @Autowired
    private MP_MallCategoryService mp_mallCategoryService;

    @Autowired
    private SPMall_MallGroupRepository spMall_mallGroupRep;

    @Autowired
    private MP_MallGroupService mp_mallGroupService;

    @Autowired
    private UserCenter_UserBusinessPoolRepository userCenter_userBusinessPoolRep;

    @Autowired
    private MP_UserBusinessPoolService mp_userBusinessPoolService;

    private List<String> collections = new ArrayList<>();

    public FullSyncService()
    {
        collections.add("SpMALL_Shop");
        collections.add("SpMALL_Mall");
        collections.add("SpMALL_MallCategory");
        collections.add("SpMALL_MallGroup");
        collections.add("UserCenter_BusinessPool");
    }

    /**
     * 全量同步
     */
    public void fullSyncService()
    {
        for (String colName: collections)
        {
            System.out.println("开始同步数据："+ colName);
            try {
                switch (colName) {
                    case "SpMALL_Shop":
                        fullSync_shop2(1000);
                        break;
                    case "SpMALL_Mall":
                        fullSync_mall(1000);
                        break;
                    case "SpMALL_MallCategory":
                        fullSync_category(1000);
                        break;
                    case "SpMALL_MallGroup":
                        fullSync_group(1000);
                        break;
                    case "UserCenter_BusinessPool":
                        fullSync_businessPool(1000);
                        break;
                }
            }
            catch (Exception ex)
            {
                System.out.println("同步数据异常："+ ex);
                var err="err";
            }

            System.out.println("同步数据结束："+ colName);
        }
    }

    /**
     * 商户数据全量同步
     * @param pageSize
     */
    public void fullSync_shop(int pageSize)
    {
        long totalCount=spMall_shopRep.getTotalCount();
        if(totalCount<=0)
        {
            return;
        }

        long pageNo = (totalCount + pageSize - 1) / pageSize;

        for (int pageIndex=1;pageIndex<=pageNo;pageIndex++)
        {
            List<ShopRequest> dataList= spMall_shopRep.getPageList(pageIndex,pageSize);

            for (ShopRequest item: dataList)
            {
                //设置操作类型为create新增
                item.set__op("c");
                item.set__collection("shop");
                mp_shopService.syncUpdate(item);
            }
        }
    }

    /**
     * 商户数据全量同步
     * 使用id区间方式，用于大批量数据的获取
     * @param pageSize
     */
    public void fullSync_shop2(int pageSize)
    {
        //跳出循环标记
        var flag=true;
        //最后执行的id
        long lastId=0;

        do {

            System.out.println("开始同步id>"+lastId+" 后的"+pageSize+" 条数据");

            List<ShopRequest> dataList= spMall_shopRep.getPageListByLastId(lastId,pageSize);
            if(dataList==null || dataList.size()==0)
            {
                //设置跳出循环
                flag=false;
            }
            else
            {
                lastId=dataList.stream().mapToLong(x->x.getId()).max().getAsLong();

                for (ShopRequest item: dataList)
                {
                    //设置操作类型为create新增
                    item.set__op("c");
                    item.set__collection("shop");
                    mp_shopService.syncUpdate(item);
                }
            }

        }while (flag);

    }

    /**
     * 商场数据全量同步
     * @param pageSize
     */
    public void fullSync_mall(int pageSize)
    {
        long totalCount=spMall_mallRep.getTotalCount();
        if(totalCount<=0)
        {
            return;
        }

        long pageNo = (totalCount + pageSize - 1) / pageSize;

        for (int pageIndex=1;pageIndex<=pageNo;pageIndex++)
        {
            List<MallRequest> dataList= spMall_mallRep.getPageList(pageIndex,pageSize);

            for (MallRequest item: dataList)
            {
                //设置操作类型为create新增
                item.set__op("c");
                item.set__collection("mall");
                mp_mallService.syncUpdate(item);
            }
        }
    }

    /**
     * 业务数据全量同步
     * @param pageSize
     */
    public void fullSync_category(int pageSize)
    {
        long totalCount=spMall_mallCategoryRep.getTotalCount();
        if(totalCount<=0)
        {
            return;
        }

        long pageNo = (totalCount + pageSize - 1) / pageSize;

        for (int pageIndex=1;pageIndex<=pageNo;pageIndex++)
        {
            List<MallCategoryRequest> dataList= spMall_mallCategoryRep.getPageList(pageIndex,pageSize);

            for (MallCategoryRequest item: dataList)
            {
                //设置操作类型为create新增
                item.set__op("c");
                item.set__collection("category");
                mp_mallCategoryService.syncUpdate(item);
            }
        }
    }

    /**
     * 集团数据全量同步
     * @param pageSize
     */
    public void fullSync_group(int pageSize)
    {
        long totalCount=spMall_mallGroupRep.getTotalCount();
        if(totalCount<=0)
        {
            return;
        }

        long pageNo = (totalCount + pageSize - 1) / pageSize;

        for (int pageIndex=1;pageIndex<=pageNo;pageIndex++)
        {
            List<MallGroupRequest> dataList= spMall_mallGroupRep.getPageList(pageIndex,pageSize);

            for (MallGroupRequest item: dataList)
            {
                //设置操作类型为create新增
                item.set__op("c");
                item.set__collection("group");
                mp_mallGroupService.syncUpdate(item);
            }
        }
    }

    /**
     * 业务池数据全量同步
     * @param pageSize
     */
    public void fullSync_businessPool(int pageSize)
    {
        long totalCount=userCenter_userBusinessPoolRep.getTotalCount();
        if(totalCount<=0)
        {
            return;
        }

        long pageNo = (totalCount + pageSize - 1) / pageSize;

        for (int pageIndex=1;pageIndex<=pageNo;pageIndex++)
        {
            List<UserBusinessPoolRequest> dataList= userCenter_userBusinessPoolRep.getPageList(pageIndex,pageSize);

            for (UserBusinessPoolRequest item: dataList)
            {
                //设置操作类型为create新增
                item.set__op("c");
                item.set__collection("userBussinessPool");
                mp_userBusinessPoolService.syncUpdate(item);
            }
        }
    }
}
