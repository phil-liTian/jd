import commonBehavior from '../commonBehavior'
import {getGiftInfoList, getGiftCategoryList} from '../../apis/gift.js'
import {getPageUrl} from '../../extraUtils/extraUtils'
Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    // 积分商城数据
    pointsMallData: {
      type: Object,
      value: {},
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    ...getPageUrl([
      {pre: 'gift', name: 'detail', next: 'detail?gid='},
      {pre: 'gift', name: 'list', next: 'list'},
    ]),  
    
    jifen: '积分',
    activeTab: 0, // 当前选中的标签
    list: [], // 商品列表
    tabs: [], // 标签页列表
  },

  /**
   * 组件生命周期函数
   */
  lifetimes: {
    attached () {
      // 初始化数据
      this.initData()
    },
  },

  /**
   * 组件的方法列表
   */
  methods: {
    /**
     * 初始化数据
     */
    async initData () {
      await getGiftCategoryList().then(res => {
        this.setData({
          tabs: res.d.splice(0, 4),
        })
      })
      this.getList()
     
    },
    getList () {
      getGiftInfoList({
        pi: 1,
        ps: 4,
        cid: this.data.tabs[this.data.activeTab].ID,
      }).then(res => {
        this.setData({
          list: res.d,
        })
      })
    },

    /**
     * 切换标签
     */
    onTabClick (e) {
      const { tab } = e.currentTarget.dataset
      this.setData({
        activeTab: tab,
      })
      this.initData()
    },

    
  },
})