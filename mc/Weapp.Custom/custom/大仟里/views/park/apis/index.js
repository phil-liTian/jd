import instance from '../../../extra/apis/instance'
const baseUrl = 'api/park'
/**
 * @describe: 获取车辆绑定信息
 * @user: holmes
 * @date: 2023/11/28
 * @params:
 * @return:
 */
export const getBindInfo = (data) => instance(`${baseUrl}/BindCar/GetBindCarInfo_min`, data, false,{
  noShowLoading: true,
})
