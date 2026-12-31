import instance from './instance'

const uris = {
  getArticleList: 'api/content/article/GetList?_type=3',
  getCategoryList: 'api/content/Category/GetList?_type=3',
}

/**
 * 内容管理文章列表
 *
 * 返回 res.d.l 数组，字段为缩写：
 *   t 标题 / s 简介 / p 图片相对路径 / iol 是否外链 / olu 外链地址
 *   width height 原图尺寸（用于瀑布流占位，首页按固定比例裁切，用不到）
 *
 * @param {Object} opt
 * @param {number} opt.cid 一级分类 ID
 * @param {number} [opt.scid] 二级分类 ID
 * @param {number} [opt.ps] 每页条数
 * @param {string} [opt.showArt] 是否返回文章列表，默认 '1'
 */
export function getArticleList (opt) {
  const { cid, scid, pi = 1, ps = 10, showArt = '1' } = opt || {}
  return instance(uris.getArticleList, { pi, ps, cid, scid, showArt }, true, {
    mallIdKey: 'mallid', // 该接口用全小写 mallid
    noShowLoading: true,
    isSavePromise: true,
    apiName: `articleList_${cid}_${scid || 0}_${pi}`,
    cacheSeconds: 30000,
  })
}

/**
 * 图片路径还原
 *
 * 内容管理返回的是相对路径，平台约定的拼接方式见
 * Mall/utils/page/initPageData.js:1296，这里保持一致。
 */
export function resolveArticleImage (p) {
  if (!p) return ''
  const g = getApp().globalData
  return g.domain_dynamicImagePath + String(p).replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/')
}

/**
 * 内容管理分类列表（拉某一级分类下的二级分类）
 *
 * 返回 res.d.l 数组，字段缩写：ID 分类 ID / t 分类名 / p·ps 图 / st 颜色。
 * 文章列表接口不返回分类名，需用文章的 scid 匹配这里的 ID 拿二级分类名。
 *
 * @param {Object} opt
 * @param {number} opt.pid 一级分类 ID
 * @param {number} [opt.pi] 页码，默认 1
 * @param {number} [opt.ps] 每页条数，默认 999 拉全量
 */
export function getCategoryList (opt) {
  const { pid, pi = 1, ps = 999 } = opt || {}
  return instance(uris.getCategoryList, { pi, ps, pid }, true, {
    mallIdKey: 'mallid', // 与同系统 article 接口保持全小写 mallid
    noShowLoading: true,
  })
}
