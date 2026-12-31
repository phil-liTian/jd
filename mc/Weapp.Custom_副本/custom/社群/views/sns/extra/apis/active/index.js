import instance from '../instance'
import {ApiRootUrl_Hui_Promotion as ApiRootUrlHuiPromotion} from '../../../utils/config/api'
const uri = {
  getList: `${ApiRootUrlHuiPromotion}GetList`,
}
/**
 * @describe:
 * @user: holmes
 * @date: 2022/5/11
 * @params: 获取活动列表
 * @return:
 */
export const getList = data => instance(uri.getList, data, false, { mallIdKey: 'MallID' })
