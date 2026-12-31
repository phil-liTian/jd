
package com.jd.mallcoo.mp.user.pmsn.core.service;

import com.jd.mallcoo.mp.user.enums.UserTypeEnum;
import lombok.NonNull;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;

/**
 * 公用服务
 *
 * @author xyy
 * @date 2020-09-01
 */
@Service
public class CommonService {
    //region 用户类型校验
    /*
     * 查看当前用户类型可访问的用户类型数据
     *
     * @return List<Integer>
     */
    public List<Integer> buildAvailableUserTypes(@NonNull UserTypeEnum userType) {
        if (userType == null) {
            throw new NullPointerException("userType is marked non-null but is null");
        } else {
            List<Integer> userTypes = new ArrayList<>();
            switch (userType) {
                case INNER_USER:
                    userTypes.add(UserTypeEnum.INNER_USER.getCode());
                    userTypes.add(UserTypeEnum.OPERATION_USER.getCode());
                    //userTypes.add(UserTypeEnum.GROUP_MALL_USER.getCode());
                    userTypes.add(UserTypeEnum.MALL_USER.getCode());
                    //userTypes.add(UserTypeEnum.GROUP_SHOP_USER.getCode());
                    userTypes.add(UserTypeEnum.SHOP_USER.getCode());
                    userTypes.add(UserTypeEnum.MALL_GROUP_USER.getCode());
                    break;
                case OPERATION_USER:
                    userTypes.add(UserTypeEnum.OPERATION_USER.getCode());
                    //userTypes.add(UserTypeEnum.GROUP_MALL_USER.getCode());
                    userTypes.add(UserTypeEnum.MALL_USER.getCode());
                    //userTypes.add(UserTypeEnum.GROUP_SHOP_USER.getCode());
                    userTypes.add(UserTypeEnum.SHOP_USER.getCode());
                    userTypes.add(UserTypeEnum.MALL_GROUP_USER.getCode());
                    break;
                case GROUP_MALL_USER:
                    //userTypes.add(UserTypeEnum.GROUP_MALL_USER.getCode());
                    userTypes.add(UserTypeEnum.MALL_USER.getCode());
                    //userTypes.add(UserTypeEnum.GROUP_SHOP_USER.getCode());
                    userTypes.add(UserTypeEnum.SHOP_USER.getCode());
                    break;
                case MALL_USER:
                    userTypes.add(UserTypeEnum.MALL_USER.getCode());
                    //userTypes.add(UserTypeEnum.GROUP_SHOP_USER.getCode());
                    userTypes.add(UserTypeEnum.SHOP_USER.getCode());
                    break;
                case GROUP_SHOP_USER:
                    //userTypes.add(UserTypeEnum.GROUP_SHOP_USER.getCode());
                    userTypes.add(UserTypeEnum.SHOP_USER.getCode());
                    break;
                case SHOP_USER:
                    userTypes.add(UserTypeEnum.SHOP_USER.getCode());
                    break;
                case MALL_GROUP_USER:
                    userTypes.add(UserTypeEnum.MALL_GROUP_USER.getCode());
                    userTypes.add(UserTypeEnum.MALL_USER.getCode());
                    //userTypes.add(UserTypeEnum.GROUP_SHOP_USER.getCode());
                    userTypes.add(UserTypeEnum.SHOP_USER.getCode());
                    break;
                default:
                    break;
            }
            return userTypes;
        }
    }

    /*
     * 查看当前用户类型可查看的用户类型数据，用于下拉框选择
     *
     * @return List<UserTypeEnum>
     */
    public List<UserTypeEnum> getAvailableUserTypes(@NonNull UserTypeEnum userType) {

        List<UserTypeEnum> userTypes = new ArrayList<>();
        switch (userType) {
            case INNER_USER:
                userTypes.add(UserTypeEnum.INNER_USER);
                userTypes.add(UserTypeEnum.OPERATION_USER);
                userTypes.add(UserTypeEnum.MALL_GROUP_USER);
                //userTypes.add(UserTypeEnum.GROUP_MALL_USER);
                userTypes.add(UserTypeEnum.MALL_USER);
                //userTypes.add(UserTypeEnum.GROUP_SHOP_USER);
                userTypes.add(UserTypeEnum.SHOP_USER);
                break;
            case OPERATION_USER:
                userTypes.add(UserTypeEnum.OPERATION_USER);
                userTypes.add(UserTypeEnum.MALL_GROUP_USER);
                //userTypes.add(UserTypeEnum.GROUP_MALL_USER);
                userTypes.add(UserTypeEnum.MALL_USER);
                //userTypes.add(UserTypeEnum.GROUP_SHOP_USER);
                userTypes.add(UserTypeEnum.SHOP_USER);
                break;
            case GROUP_MALL_USER:
                //userTypes.add(UserTypeEnum.GROUP_MALL_USER);
                userTypes.add(UserTypeEnum.MALL_USER);
                //userTypes.add(UserTypeEnum.GROUP_SHOP_USER);
                userTypes.add(UserTypeEnum.SHOP_USER);
                break;
            case MALL_USER:
                userTypes.add(UserTypeEnum.MALL_USER);
                //userTypes.add(UserTypeEnum.GROUP_SHOP_USER);
                userTypes.add(UserTypeEnum.SHOP_USER);
                break;
            case GROUP_SHOP_USER:
                //userTypes.add(UserTypeEnum.GROUP_SHOP_USER);
                userTypes.add(UserTypeEnum.SHOP_USER);
                break;
            case SHOP_USER:
                userTypes.add(UserTypeEnum.SHOP_USER);
                break;
            case MALL_GROUP_USER:
                userTypes.add(UserTypeEnum.MALL_GROUP_USER);
                userTypes.add(UserTypeEnum.MALL_USER);
                //userTypes.add(UserTypeEnum.GROUP_SHOP_USER);
                userTypes.add(UserTypeEnum.SHOP_USER);
                break;
            default:
                break;
        }
        return userTypes;
    }

    /*
     * 查看当前用户类型可操作的用户类型数据，用于开户及编辑
     *
     * @return List<UserTypeEnum>
     */
    public List<UserTypeEnum> getAvailableOptionUserTypes(@NonNull UserTypeEnum userType) {

        List<UserTypeEnum> userTypes = new ArrayList<>();
        switch (userType) {
            case INNER_USER:
                userTypes.add(UserTypeEnum.INNER_USER);
                userTypes.add(UserTypeEnum.OPERATION_USER);
                break;
            case OPERATION_USER:
                userTypes.add(UserTypeEnum.MALL_GROUP_USER);
                //userTypes.add(UserTypeEnum.GROUP_MALL_USER);
                userTypes.add(UserTypeEnum.MALL_USER);
                //userTypes.add(UserTypeEnum.GROUP_SHOP_USER);
                userTypes.add(UserTypeEnum.SHOP_USER);
                break;
            case GROUP_MALL_USER:
                //userTypes.add(UserTypeEnum.GROUP_MALL_USER);
                userTypes.add(UserTypeEnum.MALL_USER);
                //userTypes.add(UserTypeEnum.GROUP_SHOP_USER);
                userTypes.add(UserTypeEnum.SHOP_USER);
                break;
            case MALL_USER:
                userTypes.add(UserTypeEnum.MALL_USER);
                //userTypes.add(UserTypeEnum.GROUP_SHOP_USER);
                userTypes.add(UserTypeEnum.SHOP_USER);
                break;
            case MALL_GROUP_USER:
                userTypes.add(UserTypeEnum.MALL_GROUP_USER);
                userTypes.add(UserTypeEnum.MALL_USER);
                //userTypes.add(UserTypeEnum.GROUP_SHOP_USER);
                userTypes.add(UserTypeEnum.SHOP_USER);
                break;
            default:
                break;
        }
        return userTypes;
    }
    //endregion
}

