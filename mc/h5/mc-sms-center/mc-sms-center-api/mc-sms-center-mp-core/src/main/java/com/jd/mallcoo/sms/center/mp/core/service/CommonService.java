package com.jd.mallcoo.sms.center.mp.core.service;

import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.JSONObject;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.sms.center.common.enums.BaseDataDict;
import com.jd.mallcoo.sms.center.common.enums.CommonEnum;
import com.jd.mallcoo.sms.center.common.headerContext.HeaderContextUtil;
import com.jd.mallcoo.sms.center.mp.contract.base.DataDictDTO;
import com.jd.mallcoo.sms.center.mp.contract.request.EnumConfigRequest;
import com.jd.mallcoo.sms.center.mp.contract.response.MallDto;
import com.jd.mallcoo.sms.center.mp.core.client.mall.MallClient;
import com.jd.mallcoo.sms.center.mp.core.client.mall.dto.GetAllMallListRequest;
import com.jd.mallcoo.sms.center.mp.core.client.redis.RedisClient;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.util.*;
import java.util.concurrent.TimeUnit;
import java.util.stream.Collectors;

/**
 * @author lxq
 * @date 2023-05-19
 * 存放一些跟数据库无关
 * 不需要用户信息
 * 单独无任务关联的方法
 */
@Service
public class CommonService {

    @Autowired
    private MallClient mallClient;

    @Autowired
    private RedisClient redisClient;

    //region 获取枚举信息
    /**
     * 获取枚举Dict
     * @param request
     * @return
     */
    public BizResult getEnumDataDict(EnumConfigRequest request){
        if(StringUtils.isEmpty(request.getClassName())){
            return new BizResult(0,"参数异常");
        }
        var classList=request.getClassName().split(",");
        if(classList.length==1){
           return new BizResult(getEnumConfig(BaseDataDict.AllDataDict.get(request.getClassName())));
        }
        Map<String ,List<DataDictDTO>> dataDictList=new HashMap<>();
        for (String classItem:classList) {
            dataDictList.put(classItem,getEnumConfig(BaseDataDict.AllDataDict.get(classItem)));
        }
        return new BizResult(dataDictList);
    }

    /**
     * 根据clazz获取List<DataDictDTO>
     * @param clazz
     * @return
     * @param <E>
     */
    private  <E extends Enum<E> & CommonEnum> List<DataDictDTO> getEnumConfig(Class<E> clazz){
        if(clazz==null){
             return  null;
        }
         EnumSet<E> allEnums =  CommonEnum.getEnumSet(clazz);
        return allEnums.stream().map(item->{
            DataDictDTO dataDict=new DataDictDTO();
            dataDict.setKey(item.getCode());
            dataDict.setValue(item.getDesc());
            return  dataDict;
        }).collect(Collectors.toList());
    }

    //endregion

    //region  获取商场

    /**
     * 获取全量商场
     * @param request
     * @return
     */
    public ResultVO getAllMallList(GetAllMallListRequest request){
        var result=mallClient.getAllMallList(request);
        return new ResultVO(result.getCode(),result.getMessage(),result.getData());
    }

    public List<MallDto> getAllMallList(){
        var malls=GetAllMalls();
        var user= AuthContextUtil.getCurrentUser();
        if (CollectionUtils.isEmpty(malls) || user == null)
        {
            new ArrayList<>();
        }
        if (user.isSupperAdmin() || user.getUserType().equals(1))
        {
            return malls;
        }
        var allowMalls_key = "3RDMP:UserAllowMalls_"+ (StringUtils.isEmpty(HeaderContextUtil.getProjectType())?"":HeaderContextUtil.getProjectType()+"_")+ user.getId();
        var mallList = getRedisList(allowMalls_key);
        if (!CollectionUtils.isEmpty(mallList))
        {
            return mallList;
        }
        else
        {
            if(CollectionUtils.isEmpty(user.getMallIdList())){
                user.setMallIdList(new ArrayList<>(Arrays.asList(-1l)));
            }
            mallList = malls.stream().filter(e ->user.getMallIdList().stream().anyMatch(x->x.equals(e.getMallId()))).collect(Collectors.toList());
            redisClient.set(allowMalls_key, mallList,10l, TimeUnit.MINUTES);
        }
        return mallList;
    }
    /**
     *获取商场列表
     * @return
     */
    public BizResult<List<MallDto>> getAllMallListV2(){
        return new BizResult<>(getAllMallList());
    }

    public  List<MallDto> GetAllMalls()
    {
        var mallList = getRedisList("3RDMP:AllMalls"+ (StringUtils.isEmpty(HeaderContextUtil.getProjectType())?"":"_"+HeaderContextUtil.getProjectType()));
        if (!CollectionUtils.isEmpty(mallList))
        {
            return mallList;
        }
        else
        {
            var list = GetAllMallsByMallServiceAsync();
            mallList = list.stream().sorted(Comparator.comparing(MallDto::getMallId)).collect(Collectors.toList());
            redisClient.set("3RDMP:AllMalls"+ (StringUtils.isEmpty(HeaderContextUtil.getProjectType())?"":"_"+HeaderContextUtil.getProjectType()), mallList, 5l, TimeUnit.MINUTES);
        }
        return mallList;
    }

    public  List<MallDto> GetAllMallsByMallServiceAsync(){
        GetAllMallListRequest request=new GetAllMallListRequest();
        request.setGetMallType(1);
        var result=mallClient.getAllMallList(request);
        if(result.getCode()==1&&!CollectionUtils.isEmpty(result.getData())){
            return result.getData().stream().map(item->{
                MallDto mall=new MallDto();
                mall.setMallId(item.getMallId());
                mall.setMallName(item.getMallName());
                return mall;
            }).collect(Collectors.toList());
        }
        return new ArrayList<>();
    }

    /**
     * object转成List<MallDto>
     * @param obj
     * @return
     */
    private List<MallDto> objToList(Object obj) {
        List<MallDto> result = new ArrayList<MallDto>();
        try {
            if (obj instanceof ArrayList<?>) {
                for (Object o : (List<?>) obj) {
                    MallDto  json = JSONObject.parseObject(JSON.toJSONString(o), MallDto.class);
                    result.add(json);
                }
            }
        } catch (Exception e) {
            e.printStackTrace();
        }
        return result;
    }

    /**
     * 获取redis数据
     * @param key
     * @return
     */
    private   List<MallDto> getRedisList(String key){
        try {
            var mallListObj = redisClient.get(key);
           return objToList(mallListObj);
        }catch (Exception ex){
            return new ArrayList<>();
        }

    }
    //endregion

    //region 获取集团
    /**
     *获取商场列表
     * @return
     */
    public BizResult<List<MallDto>> getAllGroupListV2(){
        return new BizResult<>(getAllGroupList());
    }
    public List<MallDto> getAllGroupList(){
        var malls=GetAllGroups();
        var user= AuthContextUtil.getCurrentUser();
        if (CollectionUtils.isEmpty(malls) || user == null)
        {
            new ArrayList<>();
        }
        if (user.isSupperAdmin() || user.getUserType().equals(1))
        {
            return malls;
        }
        var allowMalls_key = "3RDMP:UserAllowGroups_" + (StringUtils.isEmpty(HeaderContextUtil.getProjectType())?"":HeaderContextUtil.getProjectType()+"_")+ user.getId();
        var mallList = getRedisList(allowMalls_key);
        if (!CollectionUtils.isEmpty(mallList))
        {
            return mallList;
        }
        else
        {
            if(CollectionUtils.isEmpty(user.getMallIdList())){
                user.setMallIdList(new ArrayList<>(Arrays.asList(-1l)));
            }
            mallList = malls.stream().filter(e ->user.getGroupIdList().stream().anyMatch(x->x.equals(e.getMallId()))).collect(Collectors.toList());
            redisClient.set(allowMalls_key, mallList,10l, TimeUnit.MINUTES);
        }
        return mallList;
    }
    public List<MallDto> GetAllGroups() {
        var mallList = getRedisList("3RDMP:AllGroups"+ (StringUtils.isEmpty(HeaderContextUtil.getProjectType())?"":"_"+HeaderContextUtil.getProjectType()));
        if (!CollectionUtils.isEmpty(mallList)) {
            return mallList;
        } else {
            var list = GetAllGroupsByMallServiceAsync();
            mallList = list.stream().sorted(Comparator.comparing(MallDto::getMallId)).collect(Collectors.toList());
            redisClient.set("3RDMP:AllGroups"+ (StringUtils.isEmpty(HeaderContextUtil.getProjectType())?"":"_"+HeaderContextUtil.getProjectType()), mallList, 5l, TimeUnit.MINUTES);
        }
        return mallList;
    }
    public  List<MallDto> GetAllGroupsByMallServiceAsync(){
        var result=mallClient.getAllMallGroup();
        if(result.getCode()==1&&!CollectionUtils.isEmpty(result.getData())){
            return result.getData().stream().map(item->{
                MallDto mall=new MallDto();
                mall.setMallId(item.getId());
                mall.setMallName(item.getName());
                return mall;
            }).collect(Collectors.toList());
        }
        return new ArrayList<>();
    }
    //endregion

}
