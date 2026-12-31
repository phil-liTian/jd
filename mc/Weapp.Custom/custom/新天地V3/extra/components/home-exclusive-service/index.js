import { getHomeConfig } from '../../apis/config'
import { getArticleList } from '../../apis/article'
import { getPageUrl } from '../../extraUtils/extraUtils'
import { hasCategoryValue, firstCategoryPair } from '../../utilsv3/categoryValue'
import { goRoutePage } from '../../../utils/route/route.js'
import commonBehavior from '../commonBehavior'

// 标题图标
const TITLE_ICON = 'https://i1.mallcoo.cn/sp_mall/84cdkf61-d866-4091-ad4f-95436fbde93e.png'

// 每页拉取条数
const SERVICE_PAGE_SIZE = 10

// 文章详情页路径
const buildDetailUrl = () => {
  const urls = getPageUrl([{ name: 'detail', pre: 'content', next: 'article/detail' }])
  return urls.detailUrl
}

// 文章列表页地址：/a/content/{mallId}/article/List（用于「更多」）
const buildListUrl = () => {
  const urls = getPageUrl([{ name: 'list', pre: 'content', next: 'article/List' }])
  return urls.listUrl
}

// 文章项归一化为尊享服务卡片渲染数据
// img 取文章主图(p/ps/pm)；path 跳转文章详情（有外链时用外链）
const normalizeService = (item, detailUrl) => ({
  id: item.ID || item.Id || item.id || '',
  title: item.t || item.Title || '',
  img: item.ps || item.p || '',
  path: item.olu && item.iol ? item.olu : `${detailUrl}?id=${item.ID || item.Id || item.id || ''}`,
})

Component({
  behaviors: [commonBehavior],
  properties: {
    // 业态类型
    tabType: { type: String, value: '' },
  },
  data: {
    // 标题图标（组件内部维护）
    titleIcon: TITLE_ICON,
    // 尊享服务列表：{ id, img, title, path }
    serviceList: [],
    // 后台配置的分类ID（缓存用于「更多」跳转携带）
    cid: '',
    scid: '',
    // 组件显隐：配置中心未配置分类ID时不渲染
    showComponent: true,
  },
  lifetimes: {
    attached () {
      this._initVisibility()
    },
  },
  methods: {
    /**
     * 初始化组件显隐状态
     * 配置中心分类ID为空时，组件不渲染
     */
    _initVisibility () {
      getHomeConfig()
        .then(cfg => {
          // exclusiveServiceCategoryIds 为多选(multiple:true)，值形如 ["一级|二级", ...]；
          // 历史单选为字符串 "一级|二级"。统一归一为数组后判断是否有配置。
          const hasValue = hasCategoryValue(cfg && cfg.exclusiveServiceCategoryIds)
          this.setData({ showComponent: hasValue })
          if (!hasValue) {
            console.log('[home-exclusive-service] exclusiveServiceCategoryIds 未配置，组件不渲染')
            return
          }
          // 配置有效，继续加载数据
          this._loadServices()
        })
        .catch(err => {
          console.warn('[home-exclusive-service] 配置读取失败', err)
          this.setData({ showComponent: false })
        })
    },
    _loadServices () {
      getHomeConfig()
        .then(cfg => {
          const raw = (cfg && cfg.exclusiveServiceCategoryIds) || ''
          if (!hasCategoryValue(raw)) {
            console.warn('[home-exclusive-service] 后台未配置 exclusiveServiceCategoryIds，组件无内容')
            return
          }
          // 缓存首个分类对，供 onMoreTap 跳转列表页携带 cid/scid
          const first = firstCategoryPair(raw)
          this.setData({ cid: first ? first.cid : '', scid: first ? first.scid : '' })
          this._fetchServices(raw)
        })
        .catch(err => {
          console.warn('[home-exclusive-service] 配置读取失败，组件无内容', err)
        })
    },

    // 文章不支持多分类合并：值归一为数组后取首个分类对 {cid, scid}，调一次 getArticleList。
    _fetchServices (raw) {
      const detailUrl = buildDetailUrl()
      const pair = firstCategoryPair(raw)
      if (!pair) {
        console.warn('[home-exclusive-service] 解析 exclusiveServiceCategoryIds 失败，组件无内容')
        return
      }
      getArticleList({
        pi: 1,
        ps: SERVICE_PAGE_SIZE,
        cid: pair.cid,
        scid: pair.scid,
      })
        .then(res => (res && res.d && res.d.l) || [])
        .catch(err => {
          console.warn('[home-exclusive-service] 文章取数失败', err)
          return []
        })
        .then(list => {
          const serviceList = list
            .map(it => normalizeService(it, detailUrl))
            .filter(it => it.img)
          this.setData({ serviceList })
        })
    },

    // 「更多」跳文章列表，携带当前分类 cid/scid
    onMoreTap () {
      const listUrl = buildListUrl()
      const { cid, scid } = this.data
      if (!cid) {
        goRoutePage(listUrl)
        return
      }
      const query = scid ? `?cid=${cid}&scid=${scid}` : `?cid=${cid}`
      goRoutePage(`${listUrl}${query}`)
    },
  },
})