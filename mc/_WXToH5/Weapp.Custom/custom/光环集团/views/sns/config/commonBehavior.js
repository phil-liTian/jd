import { getCommunityConfig, getCommunityContentList, getSelectTopicList} from '../apis/index'
import common from '../../../utils/common'
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2.js'

export default Behavior({
  data: {
    ...(function () {
      const now = new Date()
      const today = common.dateFormat(now, 'yyyy-MM-dd')
      now.setDate(now.getDate()-1)
      const yesterday = common.dateFormat(now, 'yyyy-MM-dd')
      now.setDate(now.getDate()-1)
      const dayBeforeYesterday = common.dateFormat(now, 'yyyy-MM-dd')
      return {
        icons: {},
        sort: 1,
        pageSize: 6,
        dateConfig: {
          [today]: '今天',
          [yesterday]: '昨天',
          [dayBeforeYesterday]: '前天',
        },
      }
    }()),
  },
  methods: {
    formatImgUrl (url) { 
      return common.formatImgUrl(url,null, null, 0, 100, '_raw' )
    },
    setBg () { 
      const iconsKey = ['pageBg', 'toTop', 'add', 'my', 'like','comment', 'draft', 'upload']
      return getDataByTemplate('snsConfig', 'photoConfigs', iconsKey).then(res => { 
        const item = res?.list?.[0] || {}
        const icons = iconsKey.reduce((res, n) => { 
          res[n] = this.formatImgUrl(item[n])
          return res
        }, {})
        this.setData({
          pageBgStyle: `background-image:url(${this.formatImgUrl(icons.pageBg)});`,
          icons,
        })
      })
    },
    async getListApi ({pageIndex:PageIndex, pageSize:PageSize}) {
      const {searchKey,selectedTopic,sort} = this.data
      const res = await getCommunityContentList({
        PageIndex,
        PageSize,
        Keyword: searchKey,
        TopicIDs: selectedTopic ? [selectedTopic] : [],
        IsFollowed: this.options.type === 'follow',
        sort,
      })
      return res.d
    },
    getConfig () {
      getCommunityConfig().then(res => {
        if(res.m !== 1) {
          return
        }
        const {BannerList} = res.d
        this.setData({
          bannerList: BannerList,
          imageList: BannerList?.map(n => n.Photo),
        })
      })
    },
    getTopList () {
      getSelectTopicList({
        PageIndex: 1,
        PageSize:99,
        IsHome: this.data.IsHome,
      }).then(res => {
        this.setData({
          topicList: res.d,
        })
      })
    },
    formatComment ({CreateTime,Comments, ...rest}) {
      const date = common.dateFormat(CreateTime, 'yyyy-MM-dd')
      const {dateConfig } = this.data
      return {
        dateStr: dateConfig[date] || date,
        timeStr: common.dateFormat(CreateTime, 'mm:ss'),
        Comments: Comments ?  Comments.map(n => this.formatComment(n)) : [],
        ...rest,
      }
    },
  },
})
