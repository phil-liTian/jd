import instance from '../../../extra/apis/instance'
/**
 * @describe:
 *  "strType":"主车牌|副车牌",
 *     "strOriCarNo":"",//原车牌,修改时必填，前端要过滤原车牌和新车牌一样的信息的数据。这种一样信息修改不允许提交。
 *     "strNewCarNo":""//新车牌
 * @user: holmes
 * @date: 2024/1/19
 * @params:
 * @return:
 */
export const aJUpdateCar = data => instance('api/customv3/wushang/AJUpdateCar', data, false, {
  mallIdKey: 'MallID',
})
export const aJQueryCar = data => instance('api/customv3/wushang/AJQueryCar', data, false, {
  mallIdKey: 'MallID',
})
