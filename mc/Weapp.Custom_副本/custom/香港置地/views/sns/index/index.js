import master from '../../../utils/app/master'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
import commonBehavior from '../config/commonBehavior'
const urls = getPageUrl([{
  pre: 'custom',
  name: 'add',
  next: 'sns/add',
}])

Page(master.build({
  behaviors: [paginationBehaviors, commonBehavior],
  data: {
    IsHome: true,

    topicList: [],
    ...(function () {
      return {
        currentIndex: 1,
        rightIcons: [{
          iconfont: 'icon-a-12dingbu',
          method: 'toTop',
        },{
          iconfont: 'icon-a-13xinzeng',
          method: 'gotoPage',
          url: urls.addUrl,
        }],
        selectedTopic: '',
        searchKey: '',
        typeTabList:  [{
          key: 'new',
          name: '最新',
        },{
          key: 'hot',
          name: '最热',
        }],
        headerTabList: [{
          key: 'my',
          name: '我的',
        },{
          key: 'index',
          name: '推荐',
        }],
      }
    }()),
  },
  onLoad () {
    this.getConfig()
    this.getList()
    this.getTopList()
  },
  swiperChange (e ) {
    this.setData({
      currentIndex: e.detail.current,
    })
  },
  tabChange ({detail}) {
    this.setData({
      typeTabIndex: detail,
      sort: this.data.typeTabList[detail]?.key === 'hot'? 2: 1,
    })
    this.searchHandler()
  },
  searchInput ({detail: {value}}) {
    this.data.searchKey = value
    this.data.selectedTopic = ''
  },
  topicSelectHandler ({detail}){
    this.setData({
      selectedTopic: detail.ID,
    })
    this.searchHandler()
  },
  searchHandler () {
    this.data.pageIndex = 1
    this.data.list = []
    this.getList()
  },

  execMethod (e) {
    const {method} = e.currentTarget.dataset
    this[method]?.(e)
  },
  toTop () {
    wx.pageScrollTo({
      scrollTop: 0,
    })
  },
}))
