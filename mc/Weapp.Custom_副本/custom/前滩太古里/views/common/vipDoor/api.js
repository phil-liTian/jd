import instance from '../../../extra/apis/instance'
const baseUrl = 'api/customv3'
/**
 * @describe: 获取配置
 * @user: holmes
 * @date: 2023/12/21
 * @params:
 * @return:
 */
export const getConfig = data => instance(`${baseUrl}/TaikooLi/DoorConfigByID`, data, false, {
  mallIdKey: 'MallID',
})
/**
 * @describe: 开门
 * @user: holmes
 * @date: 2023/12/21
 * @params:
 * @return:
 */
export const openDoorByID = data => instance(`${baseUrl}/TaikooLi/OpenDoorByID`, data, true, {
  mallIdKey: 'MallID',
})
