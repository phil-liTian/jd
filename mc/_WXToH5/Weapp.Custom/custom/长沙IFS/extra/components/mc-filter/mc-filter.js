// components/mc-canlender_xtd/mc-canlender_xtd.js
const common = require('../../../utils/common.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    sortData: {
      type: Array,
      value: [],
      observer: function (val) {
        this.setData({
          _sortData: val,
        })
      },
    },
    firstCateData: {
      type: Array,
      value: [],
      observer: function (val) {
        console.log('val = ', val)
        this.setData({
          _firstCateData: val,
        })
      },
    },
    secondCateData: {
      type: Array,
      value: [],
      observer: function (val) {
        this.setData({
          _secondCateData: val,
        })
      },
    },
    firstFilterData: {
      type: Array,
      value: [],
      observer: function (val) {
        this.setData({
          _firstFilterData: val,
        })
      },
    },
    secondFilterData: {
      type: Array,
      value: [],
      observer: function (val) {
        this.setData({
          _secondFilterData: val,
        })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    _hiddenFilter: true,
    _sortData: [], // 默认排序数据
    _firstCateData: [], // 活动左侧数据
    _secondCateData: [], // 活动右侧数据
    _firstFilterData: [], // 筛选左侧数据
    _secondFilterData: [], // 筛选右侧数据
    _hiddenCateBox: true, //是否隐藏活动分类弹窗框
    _hiddenFilterBox: true, //是否隐藏筛选弹窗框
    _hiddenSortBox: true, //是否隐藏排序弹窗框
  },

  /**
   * 组件的方法列表
   */
  methods: {
    showCateData() {
      this.setData({
        _hiddenFilter: false,
        _hiddenCateBox: false,
        _hiddenFilterBox: true,
        _hiddenSortBox: true,
      })
    },
    showFilterData() {
      this.setData({
        _hiddenFilter: false,
        _hiddenCateBox: true,
        _hiddenFilterBox: false,
        _hiddenSortBox: true,
      })
    },
    showSortData() {
      this.setData({
        _hiddenFilter: false,
        _hiddenCateBox: true,
        _hiddenFilterBox: true,
        _hiddenSortBox: false,
      })
    },
    hiddenFilter() {
      this.setData({
        _hiddenFilter: true,
      })
    },
    _stopPageScroll() {
      return
    },
    selectedFirstCateMenu(e) {
      this.triggerEvent('selectedFirstCateMenu', { data: e })
    },
    selectedSecondCateMenu(e) {
      this.triggerEvent('selectedSecondCateMenu', { data: e })
    },
    selectedFirstFilterMenu(e) {
      this.triggerEvent('selectedFirstFilterMenu', { data: e })
    },
    selectedSecondFilterMenu(e) {
      this.triggerEvent('selectedSecondFilterMenu', { data: e })
    },
    selectedSortMenu(e) {
      this.triggerEvent('selectedSortMenu', { data: e })
    },
    reset() {
      this.triggerEvent('reset')
    },
  },
})
