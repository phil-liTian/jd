package com.jd.mallcoo.crm.mp.service;

import cn.hutool.core.collection.CollUtil;
import com.baomidou.mybatisplus.annotation.TableField;
import com.jd.mallcoo.common.core.userinfochangehistory.UserInfoChangeFieldConfig;
import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.enums.CredentialTypeEnum;
import com.jd.mallcoo.crm.enums.SNSTypeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.contract.request.MemberServiceDesk.CustomJumpConfigDTO;
import com.jd.mallcoo.crm.mp.contract.request.MemberServiceDesk.GetMSDConfigRequest;
import com.jd.mallcoo.crm.mp.contract.request.MemberServiceDesk.GetSearchResultRequest;
import com.jd.mallcoo.crm.mp.contract.request.MemberServiceDesk.UpdateMSDConfigRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberServiceDesk.GetMSDConfigResponse;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberServiceDesk.LogOffSearchResponse;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberServiceDesk.MSDUserInfoViewModel;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberServiceDesk.MemberSearchResponse;
import com.jd.mallcoo.crm.mp.desensitize.DesensitizedUtils;
import com.jd.mallcoo.crm.mp.es.context.UserRepoContext;
import com.jd.mallcoo.crm.mp.export.converters.CredentialsTypeConverter;
import com.jd.mallcoo.crm.mp.objmapping.*;
import com.jd.mallcoo.crm.mp.repository.*;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.lang.reflect.Field;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.regex.Matcher;
import java.util.regex.Pattern;
import java.util.stream.Collectors;

/**
 * 积分上限管理Service
 *
 * @author gelian
 * @date 2020/9/7 10:39
 */
@Service
public class MemberServiceDeskService {

    @Resource
    private MemberServiceDeskService self;

    @Resource
    private MSDConfigRepository msdConfigRep;

    @Resource
    private MSDConfigCustomJumpRepository msdConfigCustomJumpRep;

    @Resource
    private ProjectRepository projectRep;

    @Resource
    @Qualifier("userRepository")
    private UserRepository userRep;

    @Resource
    @Qualifier("memberRepository")
    private MemberRepository memberRep;

    @Resource
    private UserInfoRepository userInfoRep;

    @Resource
    private UserSnsInfoRepository userSnsInfoRep;

    @Resource
    private UserLogoutHistoryRepository userLogoutHistoryRep;

    @Autowired
    private UserRepoContext userRepoContext;

    @Autowired
    private UserInfoFieldSettingRepository userInfoFieldSettingRepository;

    //region 会员客服台配置

    /**
     * 查询会员客服台配置
     * @param request
     * @return
     */
    public BizResult<GetMSDConfigResponse> getMSDConfig(GetMSDConfigRequest request){
        GetMSDConfigResponse response=new GetMSDConfigResponse();
        if(request.getGroupId()==null || request.getProjectId()==null){
            throw new BizException(BizCodeEnum.PARAMS_ERROR);
        }
        var config=msdConfigRep.getByProjectId(request.getGroupId(),request.getProjectId());
        if(config==null){
            config=new MemberServiceDeskConfig();
            config.setGroupId(request.getGroupId());
            config.setProjectId(request.getProjectId());
        }
        response.setConfig(MemberServiceDeskMapping.INSTANCE.toDTO(config));

        var customJumpList=msdConfigCustomJumpRep.getByMsdConfigId(request.getGroupId(),request.getProjectId(),config.getId());
        if(customJumpList.size()>0){
            var customJumpDtos= MemberServiceDeskMapping.INSTANCE.toCustomJumpConfigDtos(customJumpList);
            response.getConfig().setCustomJumpList(customJumpDtos);
        }

        response.setAllFieldsList(UserInfoChangeFieldConfig.UserInfo_ChangeFieldMap);
        response.setAllSensitiveFieldsList(UserInfoChangeFieldConfig.UserInfo_SensitiveFieldMap);

        return new BizResult<>(response);
    }

    /**
     * 编辑会员客服台配置
     * @param request
     * @return
     */
    public BizResult updateMSDConfig(UpdateMSDConfigRequest request) {
        if(request.getGroupId()==null || request.getProjectId()==null){
            throw new BizException(BizCodeEnum.PARAMS_ERROR);
        }
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        MemberServiceDeskConfig config = handleConfigEntityByUpdate(request,currentUser.getId(),currentUser.getName());
        //修改
        if (config.getId() != null && config.getId() > 0) {
            MemberServiceDeskConfig msdConfig = msdConfigRep.getById(config.getId());
            if (msdConfig == null) {
                throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "编辑失败，数据不存在");
            }
            if(request.getCustomJumpList()!=null && request.getCustomJumpList().size()>0){
                var updateItems=request.getCustomJumpList().stream().filter(x->x.getId()>0).map(x->x.getId()).collect(Collectors.toList());
                if(updateItems.size()>0){
                    var exitCustomJumps=msdConfigCustomJumpRep.getByIds(updateItems);
                    var anyWrong=exitCustomJumps.stream().anyMatch(x->!x.getGroupId().equals(msdConfig.getGroupId()) || !x.getProjectId().equals(msdConfig.getProjectId()) || !x.getMsdConfigId().equals(msdConfig.getId()));
                    if(anyWrong){
                        throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "编辑失败，自定义跳转业务异常");
                    }
                }
            }

            msdConfigRep.updateById(config);

        } else {
            //新增
            msdConfigRep.insert(config);
        }

        //处理自定义跳转
        handleCustomJumpUpdate(request.getCustomJumpList(),config, currentUser.getId(), currentUser.getName());

        return new BizResult();
    }

    /**
     * 处理配置
     * @param request
     * @param cmsUserId
     * @param cmsUserName
     * @return
     */
    private MemberServiceDeskConfig handleConfigEntityByUpdate(UpdateMSDConfigRequest request,long cmsUserId,String cmsUserName) {
        MemberServiceDeskConfig config = new MemberServiceDeskConfig();
        config.setId(request.getId());
        config.setGroupId(request.getGroupId());
        config.setProjectId(request.getProjectId());
        config.setVisibleFieldsList(request.getVisibleFieldsList());
        config.setSensitiveFieldsList(request.getSensitiveFieldsList());
        config.setCanViewConsume(request.getCanViewConsume());
        config.setOperateList(request.getOperateList());
        config.setJumpList(request.getJumpList());

        config.setUpdater(cmsUserName);
        config.setUpdaterId(cmsUserId);
        config.setUpdateTime(LocalDateTime.now());

        return config;
    }

    /**
     * 处理自定义跳转
     * @param customJumpDtoList
     * @param config
     * @param cmsUserId
     * @param cmsUserName
     */
    private void handleCustomJumpUpdate(List<CustomJumpConfigDTO> customJumpDtoList,MemberServiceDeskConfig config, long cmsUserId, String cmsUserName) {
        if(customJumpDtoList==null || customJumpDtoList.size()==0){
            return;
        }
        List<CustomJumpConfig> customJumpList =new ArrayList<>();
        for(var request: customJumpDtoList) {
            CustomJumpConfig customJumpConfig = new CustomJumpConfig();
            customJumpConfig.setId(request.getId());
            customJumpConfig.setGroupId(config.getGroupId());
            customJumpConfig.setProjectId(config.getProjectId());
            customJumpConfig.setMsdConfigId(config.getId());
            customJumpConfig.setName(request.getName());
            customJumpConfig.setUrl(request.getUrl());
            customJumpConfig.setFieldList(request.getFieldList());
            customJumpConfig.setSort(request.getSort());
            customJumpConfig.setBizStatus(request.getBizStatus());

            customJumpConfig.setUpdater(cmsUserName);
            customJumpConfig.setUpdaterId(cmsUserId);
            customJumpConfig.setUpdateTime(LocalDateTime.now());
            customJumpList.add(customJumpConfig);
        }

        msdConfigCustomJumpRep.saveOrUpdateBatch(customJumpList);
    }

    //endregion

    /**
     * 用户会员查询
     * @param request
     * @return
     */
    public BizResult<MemberSearchResponse> memberSearchResultView(GetSearchResultRequest request){
        if(request.getProjectId()==null || request.getProjectId()<=0 || request.getType()<=0){
            throw new BizException(BizCodeEnum.PARAMS_ERROR);
        }

        User user=null;
        Member member=null;
        List<MSDUserInfoViewModel> userInfoViewModelList=null;

        Project project = projectRep.selectById(request.getProjectId());
        if (project == null) {
            throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS);
        }

        var config=msdConfigRep.getByProjectId(request.getGroupId(),request.getProjectId());
        if(config==null){
            config=new MemberServiceDeskConfig();
        }
        var configDto=MemberServiceDeskMapping.INSTANCE.toDTO(config);

        List<CustomJumpConfig> customJumpList=new ArrayList<>();
        if(config!=null){
            customJumpList=msdConfigCustomJumpRep.getByMsdConfigId(request.getGroupId(),request.getProjectId(),config.getId());
        }

        //region 根据不同的type，查询用户信息
        if(StringUtils.isNotBlank(request.getKey())) {
            if (request.getType() == 1) {
                //根据手机号查询
                user = userRep.selectUserByMobile(request.getGroupId(), request.getKey());
            } else if (request.getType() == 2) {
                //根据会员卡号查询
                member = memberRep.selectByCardNo(request.getGroupId(), project.getMemberPoolId(), request.getKey());
                if (member != null) {
                    user = userRep.selectById(member.getUserId());
                }
            } else if (request.getType() == 3) {
                //根据用户ID查询
                long myuserID = Long.parseLong(request.getKey());
                if (myuserID > 0) {
                    user = userRep.selectNotDeleteUserById(myuserID);
                }
            } else if (request.getType() == 4) {
                //根据外部编号查询
                user = userRep.getUserByRefId(request.getGroupId(), request.getKey());
            } else if (request.getType() == 5) {
                //根据动态会员卡号查询
                //crm3.0中没有此功能
            }
        }

        //endregion

        if(user!=null) {
            //查询用户资料信息
            var userInfo = userInfoRep.getUserInfoByUserId(user.getId());
            if (userInfo != null) {
                setAge(userInfo);
                userInfoViewModelList = getViewableUserInfo(userInfo, config.getVisibleFieldsList(), config.getSensitiveFieldsList());

                if (member == null) {
                    member = memberRep.selectOneByMemberPoolIdUserId(user.getId(), project.getMemberPoolId());
                }
            }
        }

        //对crm3.0来说，项目层如果查不到会员，也不允许查看用户信息
        if(member==null){
            user=null;
        }

        //客服台自定义跳转业务操作
        var userId=user!=null?user.getId() : 0;
        var mobile = user != null ? user.getMobile() :"";
        var cardNo = member != null ? member.getCardNo():"";
        var customJumplist = getCustomJumpConfig(userId, mobile, cardNo, customJumpList);
        configDto.setCustomJumpList(MemberServiceDeskMapping.INSTANCE.toCustomJumpConfigDtos(customJumplist));

        //返回实体
        MemberSearchResponse response=new MemberSearchResponse();
        response.setConfig(configDto);

        if(user!=null) {
            var userDto = UserMapping.INSTANCE.toDTO(user);
            Project registerProject = projectRep.selectById(user.getProjectId());
            userDto.setProjectName(registerProject == null ? null : registerProject.getPjName());
            response.setUser(userDto);
        }

        if(member!=null){
            response.setMember(MemberMapping.INSTANCE.toMemberDTO(member));
        }
        if(userInfoViewModelList!=null) {
            response.setUserInfoList(userInfoViewModelList);
        }

        return new BizResult<>(response);
    }

    /**
     * 注销日志查询
     * @param request
     * @return
     */
    public BizResult<LogOffSearchResponse> logOffSearchResultView(GetSearchResultRequest request){
        if(request.getProjectId()==null || request.getProjectId()<=0 || request.getType()<=0 || StringUtils.isBlank(request.getKey())){
            throw new BizException(BizCodeEnum.PARAMS_ERROR);
        }
        Project project = projectRep.selectById(request.getProjectId());
        if (project == null) {
            throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS);
        }

        LogOffSearchResponse response=new LogOffSearchResponse();
        if(request.getType()==1){
            //用户注销日志查询
            var list=userLogoutHistoryRep.getListByMobile(project.getGroupId(),request.getKey());
            if(list!=null && list.size()>0){
                var data= UserLogoutHistoryMapping.INSTANCE.toDTOList(list);
                data.forEach(x->{
                    x.setMobile(DesensitizedUtils.mobilePhone(x.getMobile()));
                });

                response.setUserLogoutHistoryDTOList(data);
            }
        } else if(request.getType()==2){
            //会员注销日志查询
            //暂不支持
        }

        return new BizResult<>(response);
    }

    /**
     * 设置年龄
     * @param userInfo
     */
    private void setAge(UserInfo userInfo) {
        if (userInfo != null) {
            Integer birthYear = userInfo.getBirthYear();
            if (birthYear == null) {
                LocalDate birthday = userInfo.getBirthday();
                if (birthday != null) {
                    birthYear = birthday.getYear();
                }
            }

            if (birthYear != null) {
                userInfo.setAge(LocalDate.now().getYear() - birthYear);
            }
        }
    }

    /**
     * 获取可见的用户资料
     * @param userinfo
     * @param visibleFieldsList
     * @param sensitiveFieldsList
     * @return
     */
    private List<MSDUserInfoViewModel> getViewableUserInfo(UserInfo userinfo, List<String> visibleFieldsList, List<String> sensitiveFieldsList)
    {
        List<MSDUserInfoViewModel> data = new ArrayList<>();
        if (visibleFieldsList == null) { return data; }
        if(sensitiveFieldsList==null){sensitiveFieldsList=new ArrayList<>();}

        var  userInfoFieldSettingList= userInfoFieldSettingRepository.getListByGroupId(userinfo.getGroupId());
        userInfoFieldSettingList=userInfoFieldSettingList==null?new ArrayList<>():userInfoFieldSettingList;

        try  {
            Class<?> clazz = userinfo.getClass();
            Field[] fields = clazz.getDeclaredFields();

            List<UserInfoChangeItem> userInfoChangeItemList=new ArrayList<>();
            for (Field field : fields) {
                MSDUserInfoViewModel model=new MSDUserInfoViewModel();
                try {
                    TableField tableField = field.getAnnotation(TableField.class);
                    if(tableField==null)
                    {
                        continue;
                    }
                    String fieldName = tableField.value();

                    if (!UserInfoChangeFieldConfig.UserInfo_ChangeFieldMap.containsKey(fieldName)) {
                        continue;
                    }
                    if(!visibleFieldsList.contains(fieldName)){
                        continue;
                    }

                    String fieldDesc=UserInfoChangeFieldConfig.UserInfo_ChangeFieldMap.get(fieldName);
                    field.setAccessible(true);
                    Object value = field.get(userinfo);

                    //敏感字段脱敏处理
                    if(fieldName.equals("user_name") && sensitiveFieldsList.contains("user_name")){
                        value= DesensitizedUtils.chineseName(value.toString());
                    }else if(fieldName.equals("id_num") && sensitiveFieldsList.contains("id_num")){
                        value= DesensitizedUtils.idCardNum(value.toString());
                    }else if(fieldName.equals("address") && sensitiveFieldsList.contains("address")){
                        value= DesensitizedUtils.address(value.toString(),3);
                    }else if(fieldName.equals("email") && sensitiveFieldsList.contains("email")){
                        value= DesensitizedUtils.email(value.toString());
                    }else if(fieldName.equals("car_no") && sensitiveFieldsList.contains("car_no")){
                        value= DesensitizedUtils.carNumber(value.toString());
                    }else if(fieldName.equals("credentials") && sensitiveFieldsList.contains("id_num")
                            && userinfo.getCredentialsType()!=null && userinfo.getCredentialsType().equals(CredentialTypeEnum.ID_CARD.getCode())){
                        value= DesensitizedUtils.idCardNum(value.toString());
                    }

                    if (field.getType().getTypeName().equals(List.class.getTypeName())) {
                        List<Object> list = (List<Object>) value;
                        if (CollUtil.isEmpty(list)) {
                            value="";
                        }
                    }
                    if(value.toString().equals("0")){
                        value="";
                    }

                    //备注字段调整
                    if(fieldName.startsWith("remark")){
                        var remarkI=userInfoFieldSettingList.stream().filter(x->x.getCodeName().equals(fieldName)).findFirst().orElse(null);
                        if(remarkI!=null){
                            fieldDesc=remarkI.getDisplayName();
                            //model.setKey(remarkI.getDisplayName());
                        }
                    }

                    value=UserInfoChangeFieldConfig.autoFillValueDesc(fieldName,value.toString());

                    model.setKey(fieldDesc);
                    model.setValue(value.toString());
                    data.add(model);

                }
                catch (Exception exception)
                {
                    //失败后不做记录
                    exception.printStackTrace();
                }
            }

        } catch (Exception e) {
            //失败后不做记录
            e.printStackTrace();
        }

        return data;
    }

    /**
     * 获取客服台自定义跳转业务操作
     * @param userId
     * @param mobile
     * @param cardNo
     * @param customJumpList
     * @return
     */
    private List<CustomJumpConfig> getCustomJumpConfig(long userId, String mobile, String cardNo, List<CustomJumpConfig> customJumpList)
    {
        if(customJumpList==null || customJumpList.size() == 0) {
            return new ArrayList<>();
        }
        for(var item : customJumpList)
        {
            item.setUrl(replaceUrlParameters(item.getUrl(), userId, mobile, cardNo));
        }

        return customJumpList;

    }

    /**
     * 替换带参url中的参数
     */
    private static Pattern pattern =  Pattern.compile("\\{([a-zA-Z0-9_]+)\\}");
    private static String replaceUrlParameters(String url, long userId, String mobile,String cardNo)
    {
        try {
            // 创建一个替换器，用于将{id}替换为实际的参数值
            Matcher matcher = pattern.matcher(url);
            StringBuilder sb = new StringBuilder();
            while (matcher.find()) {
                String parameterName = matcher.group(1);

                // 根据不同的参数名进行替换
                switch (parameterName.toLowerCase()) {
                    case "userid":
                        matcher.appendReplacement(sb, Long.toString(userId));
                        break;
                    case "mobile":
                        matcher.appendReplacement(sb, (mobile != null ? mobile : ""));
                        break;
                    case "cardno":
                        matcher.appendReplacement(sb, (cardNo != null ? cardNo : ""));
                        break;
                    default:
                        matcher.appendReplacement(sb,"");;
                }
            }

            // 将所有匹配项替换完成后，添加剩余的URL部分
            matcher.appendTail(sb);
            return sb.toString();
        } catch (Exception e) {
            return "#";
        }
    }
}
