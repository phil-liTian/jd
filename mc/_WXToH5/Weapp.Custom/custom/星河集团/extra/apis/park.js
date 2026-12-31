import instance from  './instance'
import {customV3BaseUrl,customV3Options} from './apiConfig'

/**
 * @describe: https://yapi.mallcoo.cn/project/411/interface/api/54292
 * @user: holmes
 * @date: 2024/11/22
 * @params:
 * @return:
 */
export const getBindCar = data => instance(`${customV3BaseUrl}/XingHeAPI/GetBindCar`, data, false, customV3Options)
export const changeBindCar = data => instance(`${customV3BaseUrl}/XingHeAPI/ChangeBindCar`, data, true, customV3Options)
export const bindCar = data => instance(`${customV3BaseUrl}/XingHeAPI/BindCar`, data, true, customV3Options)
export const unBindCar = data => instance(`${customV3BaseUrl}/XingHeAPI/UnBindCar`, data, false, customV3Options)
export const freeParkingByPlateNo = data => instance(`${customV3BaseUrl}/XingHeAPI/FreeParkingByPlateNo`, data, true, customV3Options)



export const getCarLocation = data => instance('api/park/Park/GetCarLocation', data, false, customV3Options)
export const getBindCarInfo = data => instance('api/park/BindCar/GetBindCarInfo_min', data, false, customV3Options)
export const parkBaseInfoWithoutDesc = data => instance('api/park/Park/ParkBaseInfoWithoutDesc', data, false, customV3Options)
