package com.jd.mallcoo.common.core.userinfochangehistory;

import com.baomidou.mybatisplus.annotation.TableField;
import com.google.common.base.Joiner;
import com.jd.mallcoo.common.core.repository.UserInfoChangeHistoryRepository;
import com.jd.mallcoo.common.core.repository.UserInfoChangeItemRepository;
import com.jd.mallcoo.crm.common.converter.HasChildrenEnumValueConverter;
import com.jd.mallcoo.crm.contract.response.dto.UserInfoChangeItemDTO;
import com.jd.mallcoo.crm.enums.*;
import com.jd.mallcoo.crm.pojo.*;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import javax.annotation.Resource;
import java.lang.reflect.Field;
import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

@Service
public class UserInfoChangeBiz {

    @Resource(name = "userInfoChangeHistoryRepositorySecond")
    private UserInfoChangeHistoryRepository userInfoChangeHistoryRepository;

    @Resource(name = "userInfoChangeItemRepositorySecond")
    private UserInfoChangeItemRepository userInfoChangeItemRepository;

    private static final Logger logger = LoggerFactory.getLogger(UserInfoChangeBiz.class);

    /**
     * 用户变更记录
     * @param newUserInfo
     * @param oldUserInfo
     * @param modifySource
     * @param createrId
     * @param creater
     */
    public void userInfoChangeHistory(UserInfo newUserInfo, UserInfo oldUserInfo,Integer modifySource,Long createrId,String creater)
    {
        //默认移动端
        if(modifySource==null || modifySource==0)
        {
            modifySource=2;
        }

        LocalDateTime createTime=LocalDateTime.now();
        try  {
            Class<?> clazz = oldUserInfo.getClass();
            Field[] fields = clazz.getDeclaredFields();

            List<UserInfoChangeItem> userInfoChangeItemList=new ArrayList<>();
            for (Field field : fields) {
                try {
                    //String fieldName = field.getName();
                    TableField tableField = field.getAnnotation(TableField.class);
                    if(tableField==null)
                    {
                        continue;
                    }
                    String fieldName = tableField.value();

                    if (!UserInfoChangeFieldConfig.UserInfo_ChangeFieldMap.containsKey(fieldName)) {
                        continue;
                    }
                    String fieldDesc=UserInfoChangeFieldConfig.UserInfo_ChangeFieldMap.get(fieldName);

                    field.setAccessible(true);
                    Object oldValue = field.get(oldUserInfo);
                    Object newValue = field.get(newUserInfo);

                    if (!areObjectsEqual(oldValue, newValue)) {

                        UserInfoChangeItem userInfoChangeItem = new UserInfoChangeItem();
                        userInfoChangeItem.setGroupId(oldUserInfo.getGroupId());
                        userInfoChangeItem.setUserId(oldUserInfo.getUserId());
                        userInfoChangeItem.setModifySource(modifySource);
                        userInfoChangeItem.setHistoryId(0L);
                        userInfoChangeItem.setFieldName(fieldName);
                        userInfoChangeItem.setFieldDesc(fieldDesc);
                        userInfoChangeItem.setNewValue(newValue==null?"":newValue.toString());
                        userInfoChangeItem.setOldValue(oldValue==null?"":oldValue.toString());
                        userInfoChangeItem.setCreater(creater);
                        userInfoChangeItem.setCreaterId(createrId);
                        userInfoChangeItem.setCreateTime(createTime);

                        userInfoChangeItemList.add(userInfoChangeItem);
                    }
                }
                catch (Exception exception)
                {
                    //失败后不做记录
                    exception.printStackTrace();
                }
            }

            if(userInfoChangeItemList.size()==0)
            {
                //无字段变化时，不记录变更历史
                return;
            }

            UserInfoChangeHistory userInfoChangeHistory=new UserInfoChangeHistory();
            userInfoChangeHistory.setGroupId(oldUserInfo.getGroupId());
            userInfoChangeHistory.setUserId(oldUserInfo.getUserId());
            userInfoChangeHistory.setModifySource(modifySource);
            userInfoChangeHistory.setCreater(creater);
            userInfoChangeHistory.setCreaterId(createrId);
            userInfoChangeHistory.setCreateTime(createTime);

            var historyRes=userInfoChangeHistoryRepository.insert(userInfoChangeHistory);
            if(historyRes)
            {
                userInfoChangeItemList.forEach(x->{
                    x.setHistoryId(userInfoChangeHistory.getId());
                });

                userInfoChangeItemRepository.insertBatch(userInfoChangeItemList);
            }

        } catch (Exception e) {
            //失败后不做记录
            e.printStackTrace();
        }
    }

    private boolean areObjectsEqual(Object obj1, Object obj2) {
        return obj1 == null ? obj2 == null : obj1.equals(obj2);
    }

    /**
     * 补全变更字段的详细信息
     * @param itemDTOS
     */
    public void autoFillValueDesc(List<UserInfoChangeItemDTO> itemDTOS)
    {
        for(var item : itemDTOS)
        {
            var modifySourceDesc=item.getModifySource().toString();
            var newValueDesc=item.getNewValue();
            var oldValueDesc=item.getOldValue();
            try {
                modifySourceDesc=ModifySourceEnum.getEnum(item.getModifySource()).getDesc();

                switch (item.getFieldName()){
                    case "gender":
                        newValueDesc= !StringUtils.hasText(item.getNewValue())?"":
                                CommonEnum.getEnum(Integer.valueOf(item.getNewValue()), GenderEnum.class).getDesc();
                        oldValueDesc= !StringUtils.hasText(item.getOldValue())?"":
                                CommonEnum.getEnum(Integer.valueOf(item.getOldValue()), GenderEnum.class).getDesc();
                        break;
                    case "education":
                        newValueDesc=  !StringUtils.hasText(item.getNewValue())?"":
                                EducationEnum.getEnum(Integer.valueOf(item.getNewValue())).getDesc();
                        oldValueDesc= !StringUtils.hasText(item.getOldValue())?"":
                                EducationEnum.getEnum(Integer.valueOf(item.getOldValue())).getDesc();
                        break;
                    case "marital":
                        newValueDesc=  !StringUtils.hasText(item.getNewValue())?"":
                                MaritalEnum.getEnum(Integer.valueOf(item.getNewValue())).getDesc();
                        oldValueDesc= !StringUtils.hasText(item.getOldValue())?"":
                                MaritalEnum.getEnum(Integer.valueOf(item.getOldValue())).getDesc();
                        break;
                    case "has_children":
                        newValueDesc=  !StringUtils.hasText(item.getNewValue())?"":
                                HasChildrenEnum.getEnum(Integer.valueOf(item.getNewValue())).getDesc();
                        oldValueDesc= !StringUtils.hasText(item.getOldValue())?"":
                                HasChildrenEnum.getEnum(Integer.valueOf(item.getOldValue())).getDesc();
                        break;
                    case "income":
                        newValueDesc=  !StringUtils.hasText(item.getNewValue())?"":
                                IncomeEnum.getEnum(Integer.valueOf(item.getNewValue())).getDesc();
                        oldValueDesc= !StringUtils.hasText(item.getOldValue())?"":
                                IncomeEnum.getEnum(Integer.valueOf(item.getOldValue())).getDesc();
                        break;
                    case "conveyance":
                        newValueDesc=  !StringUtils.hasText(item.getNewValue())?"":
                                ConveyanceEnum.getEnum(Integer.valueOf(item.getNewValue())).getDesc();
                        oldValueDesc= !StringUtils.hasText(item.getOldValue())?"":
                                ConveyanceEnum.getEnum(Integer.valueOf(item.getOldValue())).getDesc();
                        break;
                    case "is_postal":
                        newValueDesc=  !StringUtils.hasText(item.getNewValue())?"":
                                Integer.valueOf(item.getNewValue())==0?"未配置":Integer.valueOf(item.getNewValue())==1?"否":"是";
                        oldValueDesc= !StringUtils.hasText(item.getOldValue())?"":
                                Integer.valueOf(item.getOldValue())==0?"未配置":Integer.valueOf(item.getOldValue())==1?"否":"是";
                        break;
                    case "credentials_type":
                        newValueDesc=  !StringUtils.hasText(item.getNewValue())?"":
                                CredentialTypeEnum.getEnum(Integer.valueOf(item.getNewValue())).getDesc();
                        oldValueDesc= !StringUtils.hasText(item.getOldValue())?"":
                                CredentialTypeEnum.getEnum(Integer.valueOf(item.getOldValue())).getDesc();
                        break;
                    case "hobby_list":
                        newValueDesc = parseEnumListValues(item.getNewValue(),HobbyEnum.class);
                        oldValueDesc = parseEnumListValues(item.getOldValue(),HobbyEnum.class);
                        break;
                    case "focus_info_list":
                        newValueDesc = parseEnumListValues(item.getNewValue(),FocusEnum.class);
                        oldValueDesc = parseEnumListValues(item.getOldValue(),FocusEnum.class);
                        break;
                    case "accept_info_type_list":
                        newValueDesc = parseEnumListValues(item.getNewValue(),AcceptInfoTypeEnum.class);
                        oldValueDesc = parseEnumListValues(item.getOldValue(),AcceptInfoTypeEnum.class);
                        break;
                    case "shopping_interest_list":
                        newValueDesc = parseEnumListValues(item.getNewValue(),ShoppingInterestEnum.class);
                        oldValueDesc = parseEnumListValues(item.getOldValue(),ShoppingInterestEnum.class);
                        break;
                    case "active_interest_list":
                        newValueDesc = parseEnumListValues(item.getNewValue(),ActiveInterestEnum.class);
                        oldValueDesc = parseEnumListValues(item.getOldValue(),ActiveInterestEnum.class);
                        break;
                    default:
                        break;
                }

            }catch (Exception exception){
                //失败后不做记录
                exception.printStackTrace();
            }

            item.setModifySourceDesc(modifySourceDesc);
            item.setNewValueDesc(newValueDesc);
            item.setOldValueDesc(oldValueDesc);
        }


    }

    private static <E extends Enum<E> & CommonEnum> String parseEnumListValues(String enumCodeListStr, Class<E> clazz) {

        if(!StringUtils.hasText(enumCodeListStr)){
            return enumCodeListStr;
        }
        try {
            List<Integer> codeList = Arrays.stream(enumCodeListStr.replaceAll("\\[|\\]", "").split(","))
                    .map(String::trim)
                    .filter(token -> !token.isEmpty())
                    .map(Integer::parseInt)
                    .collect(Collectors.toList());

            List<String> codeListStr = codeList.stream()
                    .map(code -> CommonEnum.getEnum(code, clazz).getDesc())
                    .collect(Collectors.toList());

            return String.join(",", codeListStr);
        }catch (Exception exception)
        {
            //失败后不做记录
            exception.printStackTrace();
        }

        return enumCodeListStr;
    }
}
