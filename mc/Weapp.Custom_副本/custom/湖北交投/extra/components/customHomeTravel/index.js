import commonBehavior from '../commonBehavior.js'
import { getList } from '../../apis/article.js'
import { getPageUrl } from '../../extraUtils/extraUtils'

Component({
  behaviors: [commonBehavior],
  properties: {
    customConfig: {
      type: Object,
      value: {},
      observer (val) {
        const conf = val && val.homeTravel
        if (!conf) {
          return
        }
        this.setData({
          travelConfig: conf,
          bgImage: conf.bg || this.data.bgImage,
          refreshIcon: conf.refreshIcon || this.data.refreshIcon,
        })
        this.getList()
      },
    },
  },
  data: {
    ...getPageUrl([{
      pre: 'content', next: 'article/detail?id=', name: 'articleDetail',
    }]),
    // 楼层配置：contentId 为「文章分类id|子分类id」
    travelConfig: {},
    // 文章数据池（接口按权重降序返回）
    allList: [],
    // 当前展示的 3 篇文章
    travelList: [],
    // 默认素材（配置中心可覆盖）
    bgImage: 'https://i1.mallcoo.cn/sp_mall/84d5lf73-c760-4a34-ab26-c8360c605f0b_686x481_null_null.png',
    refreshIcon: 'https://i1.chudy.cn/sp_mall/8dd4f6d3-43ea-4bad-8bd3-fdbed3bae75d.png',
  },
  methods: {
    // 文章列表：默认展示权重最高的 3 篇
    getList () {
      const { contentId } = this.data.travelConfig
      if (!contentId) {
        return
      }
      const idArr = contentId.split('|') || []
      const params = {
        cid: idArr[0],
        scid: idArr[1] || 0,
        pi: 1,
        ps: 30,
        showArt: '',
      }
      getList(params).then(res => {
        const allList = res.d.l || []
        this.setData({
          allList,
          travelList: allList.slice(0, 3).map(n => this.formatItem(n)),
        })
      }).catch(err => {
        console.log('[customHomeTravel] getList 异常:', JSON.stringify(err))
      })
    },
    // 文章条目 → 卡片数据
    formatItem (item) {
      const { articleDetailUrl } = this.data
      return {
        id: item.ID,
        title: item.t || '',
        image: item.p || '',
        url: item.url || `${articleDetailUrl}${item.ID}`,
      }
    },
    // 换一批：从数据池随机取另外 3 篇（排除当前展示的）
    onRefreshTap () {
      const { allList, travelList } = this.data
      if (!allList.length) {
        return
      }
      const currentIds = travelList.map(n => n.id)
      const rest = allList.filter(n => !currentIds.includes(n.ID))
      const pool = rest.length >= 3 ? rest : allList
      const picked = []
      const copy = pool.slice()
      while (picked.length < 3 && copy.length) {
        picked.push(copy.splice(Math.floor(Math.random() * copy.length), 1)[0])
      }
      this.setData({
        travelList: picked.map(n => this.formatItem(n)),
      })
    },
  },
})
