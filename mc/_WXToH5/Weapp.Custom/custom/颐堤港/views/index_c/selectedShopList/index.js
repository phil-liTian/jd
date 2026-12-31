import {debounce} from '../../../extra/extraUtils/extraUtils'

const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
import {getShopList} from '../shopGetData'
import optionsBehavior from './options'
import '../../../extra/extraUtils/polyfill'

Page(master.build({
  behaviors: [optionsBehavior],
  data: {
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    activeIndex: '',
    wordList: 'ABCDEFGHIJKLMNOPQRSTUVWXYZ'.split(''),
    dropDownList: [
      {
        label: '全部业态',
        originLabel: '全部业态',
        title: '业态',
        name: 'CategoryID',
        list: [],
      },
      {
        label: '全部楼层',
        originLabel: '全部楼层',
        title: '楼层',
        name: 'floorID',
      },
    ],
    /* 商户列表 */
    list: [],
    params: {
      CategoryID: '',
      Key: '',
      floorID: '',
      OrderField: 0,
      pageIndex: 1,
      pageSize: 10,
    },
    wordPositionList: [],
    NavtopHeight: 0,
  },


  onLoad () {
    /* 楼层 */
    this.getBlockAndFloor()
    /* 分类 */
    this.getListMallCategory()
    this.getList()
  },
  inputHandler: debounce(function (e) {
    this.setData({
      ['params.key']: e.detail.value,
    })
    this.resetDataStatus()
  }, 500),
  changeIndex () {
    if (this.data.changeWordTimer) {
      clearTimeout(this.data.changeWordTimer)
    }
    this.data.changeWordTimer = setTimeout(() => {
      this.resetDataStatus()
    }, 200)
  },
  getList (clearList) {
    const {wordList, activeIndex} = this.data
    const {pageSize, pageIndex, floorID, CategoryID: commercialTypeID, key: name} = this.data.params
    getShopList.call(this, {
      resource: 'in',
      type: 1,
      pageSize,
      pageIndex,
      floorID,
      commercialTypeID,
      name,
      initial: wordList[activeIndex],
    }, clearList, 'selectShop')
  },

  onReady () {
    /* 设置字母位置 */
    wx.createSelectorQuery().in(this)
      .selectAll('.word-item')
      .boundingClientRect()
      .exec(res => {
        this.setData({
          wordPositionList: res?.[0].map(({top, bottom}) => ({
            top,
            bottom,
          })),
        })
      })
  },
  moveSelectedWord (e) {
    const clientY = e.touches[0]?.clientY
    const {wordPositionList} = this.data
    let activeIndex = 0

    if (clientY > wordPositionList.at(-1).bottom) {
      activeIndex = wordPositionList.length - 1
    } else {
      const index = wordPositionList.findIndex(({top, bottom}) => top < clientY && bottom > clientY)
      activeIndex = index !== -1 ? index : 0
    }

    this.setData({
      activeIndex,
    })
    this.changeIndex()
  },
  selectedWord (e) {
    const {index} = e.currentTarget.dataset
    const activeIndex = this.data.activeIndex
    this.setData({
      activeIndex: index === activeIndex ? -1 : index,
    })
    this.changeIndex(index)
  },

  clearDropDown () {
    this.selectComponent('#dropdown').close()
  },
  optionTapHandler (e) {
    const {index, i, name} = e.currentTarget.dataset
    const {list} = this.data.dropDownList[i]
    const item = list?.[index]
    this.clearDropDown()
    /* 如果是取消active的话 */
    if (item.active) {
      return
    }
    this.data.params[name] = item.ID || item.Code
    const activeIndex = list.findIndex(n => n.active)
    /* 如果有激活状态的话 */
    if (activeIndex === -1) {
      this.setData({
        [`dropDownList[${i}].list[${index}].active`]: !item.active,
        [`dropDownList[${i}].label`]: item.Name,
      })
    } else {
      this.setData({
        [`dropDownList[${i}].list[${activeIndex}].active`]: false,
        [`dropDownList[${i}].list[${index}].active`]: !item.active,
        [`dropDownList[${i}].label`]: item.Name,
      })
    }
    this.data.params.pageIndex = 1
    this.getList(true)
  },

  onReachBottom () {
    const {isAll} = this.data
    if (!isAll) {
      this.data.params.pageIndex += 1
      this.getList(false)
    }
  },

  // 点击跳转
  gotoPage (e) {
    let url = e.currentTarget.dataset.url
    common.goRoutePage(url)
  },
}))
