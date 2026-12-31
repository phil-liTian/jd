import { request } from "@/utils/request";


//积分上限规则管理 START
//获取指定项目下的积分上限规则配置
export function getMemberCardConfigs(data) {
    return request({
        url: "/membercardconfig/getlist/byprojectid",
        data
    });
}

//获取项目下的所有可用商户列表
export function getShopList(data) {
    return request({
      url: "/shop/getbaselist",
      data,
    });
  }
  //获取项目下的所有可用业态列表
  export function getCategoryList(data) {
    return request({
      url: "/category/getbaselist",
      data,
    });
  }