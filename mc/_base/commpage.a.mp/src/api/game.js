import { request } from "@/utils/request";

//post
//获取游戏类型
export function getTypeList(data) {
  return request({
    url: "/api/fun/Lottery/V1/LotteryType/GetLotteryTypeList",
    data
  });
}

//获取游戏列表
export function getInfoList(data) {
  return request({
    url: "/api/fun/Lottery/V1/LotteryType/GetLotteryInfoList",
    data
  });
}
