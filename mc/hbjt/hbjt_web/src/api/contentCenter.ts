import request from '@/service';

export function getHighwayConditionsList(data: any) {
  return request({
    url: '/informationManage/highwayConditionsPage',
    method: 'post',
    data,
  });
}
export function addOrUpdate(data: any) {
  return request({
    url: '/informationManage/addOrUpdate',
    method: 'post',
    data,
  });
}
// 景区推荐列表
export function getScenicSpotRecommendList(data: any) {
  return request({
    url: '/informationManage/scenicSpotsPage',
    method: 'post',
    data,
  });
}
// 住宿餐饮列表
export function getAccommodationAndCateringList(data: any) {
  return request({
    url: '/informationManage/hotelDiningPage',
    method: 'post',
    data,
  });
}
