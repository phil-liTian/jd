import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_CustomV3

/**
 * @describe: https://yapi.mallcoo.cn/project/403/interface/api/57919
 * @user: holmes
 * @date: 2024/12/26
 * @params:
 * @return:
 */
export const updateCarConfig = (data) => request({
  url: baseUrl + "/HJCar/UpdateCarConfig",
  data,
});
export const getCarConfig = (data) => request({
  url: baseUrl + "/HJCar/GetCarConfig",
  data,
});
export const getOrderList = (data) => request({
  url: baseUrl + "/HJCar/GetOrderList",
  data,
});
export const getOrderLogs = (data) => request({
  url: baseUrl + "/HJCar/GetOrderLogs",
  data,
});
export const exportOrderList = (data) => request({
  url: baseUrl + "/HJCar/ExportOrderList",
  data,
});
export const getMonthCarAuthList = (data) => request({
  url: baseUrl + "/HJCar/GetMonthCarAuthList",
  data,
});
