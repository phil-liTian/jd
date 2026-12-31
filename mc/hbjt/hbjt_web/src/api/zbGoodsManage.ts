import request from '@/service';

export function getList(data: any) {
  return request({
    url: '/goodsManage/getBaiGoodsList',
    method: 'post',
    data,
  });
}

export function getZbGoodsDetail(data: any) {
  return request({
    url: '/goodsManage/getBaiGoodsById',
    method: 'get',
    params: data,
  });
}

//中百-图片-商品列表
export function getSupermarketList(query: any) {
  return request({
    url: '/goodsManage/getParamGoodsList',
    method: 'post',
    data: query,
  });
}

//设置中百图片
export function setGoodsImgBatch(query: any) {
  return request({
    url: '/goodsManage/setGoodsImgBatch',
    method: 'post',
    data: query,
  });
}





