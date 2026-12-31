import master from '../../../utils/app/master'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import commonBehavior from '../config/commonBehavior'
import { headerTabList} from '../config/index'

Page(master.build({
  behaviors: [paginationBehaviors, commonBehavior],
  data: {
    IsHome: true,
    topicList: [],
    ...(function () {
      return {
        currentIndex: 1,
        rightIcons: [],
        selectedTopic: '',
        searchKey: '',
        typeTabList:  [{
          key: 'new',
          name: '最新',
        },{
          key: 'hot',
          name: '最热',
        }],
        headerTabList,
      }
    }()),
  },
  onLoad (options) {
    this.setData({
      pageType: options.type || 'recommend',
    })
    this.getConfig()
    this.getList()
    this.getTopList()
    this.setBg().then(() => { 
      this.setData({
        rightIcons: [
          {
            method: 'toTop',
            icon: this.data.icons.toTop ,
          },
        ],
      })
    })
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
