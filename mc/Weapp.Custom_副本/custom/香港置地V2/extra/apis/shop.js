import instance from './instance'

const uris = {
  getShop: 'api/home/shop/get',
}

/**
 * 商户详情
 *
 * 新店推荐只存商户 ID，主/副标题兜底与失效过滤都依赖这个接口。
 * notShowError 传 true：首页卡片拿不到商户详情时静默降级，不弹 Toast。
 *
 * @param {number} id 商户 ID
 * @returns {Promise} res.d 为商户对象，商户已下架时为 null
 */
export function getShop (id) {
  return instance(uris.getShop, { ID: id, Source: 1 }, true, {
    mallIdKey: 'MallID',
    noShowLoading: true,
    isSavePromise: true,
    apiName: `getShop_${id}`,
    cacheSeconds: 60000,
  })
}
