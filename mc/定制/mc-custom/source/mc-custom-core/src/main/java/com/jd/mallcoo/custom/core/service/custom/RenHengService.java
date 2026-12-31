package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.dto.renheng.CommunityInfoDto;
import com.jd.mallcoo.custom.contract.dto.renheng.HomeComponentConfigModel;
import com.jd.mallcoo.custom.contract.dto.renheng.UserCenterComponentConfigModel;
import com.jd.mallcoo.custom.contract.request.renheng.CommunityListRequest;
import com.jd.mallcoo.custom.contract.request.renheng.SelectCommunityRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.PostUserRequest;
import com.jd.mallcoo.custom.core.client.user.dto.UserPostCModel;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.core.repository.mongo.renheng.CommunityInfoRepository;
import com.jd.mallcoo.custom.core.repository.mongo.renheng.ComponentConfigRepository;
import com.jd.mallcoo.custom.core.repository.mongo.renheng.UserCommunityRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.renheng.UserCommunity;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.text.Collator;
import java.time.LocalDateTime;
import java.util.Comparator;

/**-
 * @author liuxiaoqing45
 * @date 2022-07-13
 */
@Service
public class RenHengService extends ServiceBase {
    @Autowired
    private ComponentConfigRepository componentConfigRepository;

    /**
     * 获取首页组件配置数据
     *
     * @return
     */
    public BizResult getHomeComponentConfig(BaseMallIDRequest request) {
        var config = componentConfigRepository.GetConfigByMallId(request.getMallID());
        if (config == null) {
            return new BizResult();
        }
        return new BizResult(ModelConverterUtil.toVo(config, HomeComponentConfigModel.class));
    }

    /**
     * 获取用户中心组件配置数据
     *
     * @param request
     * @return
     */
    public BizResult getUserCenterComponentConfig(BaseMallIDRequest request) {
        var config = componentConfigRepository.GetConfigByMallId(request.getMallID());
        if (config == null) {
            return new BizResult();
        }
        return new BizResult(ModelConverterUtil.toVo(config, UserCenterComponentConfigModel.class));
    }

    //region 我的社区
    @Autowired
    private UserCommunityRepository userCommunityRepository;

    @Autowired
    private CommunityInfoRepository communityInfoRepository;

    @Autowired
    private ClientUser clientUser;
    /**
     * 获取社区或者城市
     * @return
     */
    public BizResult getCommunityList(CommunityListRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        if (StringUtils.isNotEmpty(request.getCommunityName())) {
            criteria.and("CommunityName").regex(".*" + request.getCommunityName() + ".*");
        }
        if (request.getParentId()==null) {
            criteria.and("ParentId").ne(0);
        }else{
            criteria.and("ParentId").is(request.getParentId());
        }
        Sort sort = Sort.by(Sort.Direction.ASC, "CityName").and( Sort.by(Sort.Direction.ASC, "CommunityName"));
        ISortFunction sortFunction = x -> x.with(sort);
        var result= communityInfoRepository.getPage(request.getPageIndex(), request.getPageSize(), criteria, CommunityInfoDto.class, sortFunction, null);
        if(!CollectionUtils.isEmpty(result.getData())&&request.getParentId()!=null&&request.getParentId().equals(0L)){
            // 创建一个中文排序比较器
            Comparator<CommunityInfoDto> chineseComparator = Comparator.comparing(item -> item.getCityName(), Collator.getInstance(java.util.Locale.CHINA));

            // 使用中文排序比较器对列表进行排序
            result.getData().sort(chineseComparator);
        }
        return new BizResult(result);
    }

    /**
     * 选择社区更新昵称
     * @return
     */
    public BizResult selectCommunity(SelectCommunityRequest request)
    {
        if (StringUtils.isEmpty(request.getCommunityName())) {
            return  new BizResult(0,"请选择社区");
        }
        if (StringUtils.isEmpty(request.getCityName())) {
            return  new BizResult(0,"请选择城市");
        }
        var oldCommunity="";
        var userCommunity=userCommunityRepository.getUserCommunity(request.getMallID(), LoginUtil.getUserId());
        if(userCommunity==null){
            userCommunity= UserCommunity.CreateEntity(UserCommunity.class);
            userCommunity.setCreateTime(LocalDateTime.now());
        }else{
            oldCommunity=userCommunity.getCommunityName();
            userCommunity=userCommunity.CreateEntity(true);
        }
        userCommunity.setUpdateTime(LocalDateTime.now());
        userCommunity.setCommunityName(request.getCommunityName());
        userCommunity.setCityName(request.getCityName());
        userCommunity=userCommunityRepository.saveEntity(userCommunity);
        if(userCommunity==null||userCommunity.getId()<=0){//
            return new BizResult(0,"保存失败");
        }
        //region 更新昵称
        //region 会员用户
        var newNikeName="";
        var userRes=getCurrUser(new BaseUserIdRequest(LoginUtil.getUserId(),request.getMallID()));
        if(StringUtils.isEmpty(userRes.getNickName())){
            newNikeName="@"+userCommunity.getCommunityName();
        }else
        {
            var lastIndex=userRes.getNickName().lastIndexOf("@");
            if(lastIndex<0){
                newNikeName=userRes.getNickName()+"@"+userCommunity.getCommunityName();
            }else{
                newNikeName= userRes.getNickName().substring(0,lastIndex+1)+userCommunity.getCommunityName();
            }
        }
        //endregion
        PostUserRequest postUserRequest = new PostUserRequest();
        UserPostCModel userPostCModel = new UserPostCModel();
        userPostCModel.setMallID(request.getMallID());
        userPostCModel.setID(LoginUtil.getUserId());
        userPostCModel.setNickName(newNikeName);
        postUserRequest.setUserPostCModel(userPostCModel);
        var postUserRes=clientUser.postUser(postUserRequest);
        if(postUserRes.getCode()!=1){
            return new BizResult(postUserRes.getCode(),postUserRes.getMessage());
        }
        //endregion
        return new BizResult();
    }
    //endregion
}
