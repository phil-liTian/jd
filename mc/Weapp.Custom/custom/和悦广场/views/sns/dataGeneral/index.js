const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
import commonBehavior from '../../../extra/components/commonBehavior'
import {baseEcFn, originEcFn} from './options'
import {communityCircleOverview, communityCircleOverviewBIData} from './api'
import {getCreatedCircle} from '../../../extra/apis/sns'
function initData () {
  return {
    dataTabs: [{
      key: 'viewPanels',
      label: '观看',
    }, {
      key: 'actionPanels',
      label: '互动',
    }, {
      key: 'transformPanels',
      label: '转化',
    }],
    viewPanels: [{
      label: '帖浏览',
      value: 0,
      ratio: 0,
      key: 'ViewTotal',
    },{
      label: '帖观看',
      value: 0,
      ratio: 0,
      key: 'ViewTimeTotal',
    },{
      label: '塘订阅(人)',
      value: 0,
      ratio: 0,
      key: 'SubscribeTotal',
    }, {
      label: '塘访客(次)',
      value: 0,
      ratio: 0,
      key: 'HomeTotal',
    }, {
      label: '塘访客(人)',
      value: 0,
      ratio: 0,
      key: 'HomeDistinctTotal',
    }],
    actionPanels: [{
      label: '点赞',
      value: 0,
      ratio: 0,
      key: 'LikeTotal',
    }, {
      label: '收藏',
      value: 0,
      ratio: 0,
      key: 'FavoriteTotal',
    }, {
      label: '评论',
      value: 0,
      ratio: 0,
      key: 'CommentTotal',
    }],
    transformPanels:  [{
      label: '塘订阅(人)',
      value: 0,
      ratio: 0,
      key: 'SubscribeTotal',
    }, {
      label: '分享',
      value: 0,
      ratio: 0,
      key: 'ShareTotal',
    }],
    baseEcTimer: null,
    originalData: [{
      key: 'SourceSearch',
      label: '搜索',
    },{
      key: 'SourceRecommend',
      label: '推荐',
    },{
      key: 'SourceShare',
      label: '分享',
    }],
    dataOriginHasData7: false,
    dataOriginHasData30: false,
    dateTabs: [{
      key: 7,
      label: '近7日',
    }, {
      key: 30,
      label: '近30天',
    }],
  }
}
Page(
  master.build({
    behaviors: [commonBehavior],
    data: {
      homeUrl: getApp().globalData.homePageUrl,
      isShowPopup: true,
      typeList: ['','玩家塘', '店铺塘', '店铺分塘'],
      activeNorm: 0,
      baseEc: {
        onInit: null,

      },
      originEc: {
        onInit: null,
      },
      dateNorm: 7,
      dataOriginNorm: 7,
      dataNorm: 'viewPanels',
      ...(initData()),

    },
    changeTab (e) {
      const {type} = e.currentTarget.dataset
      this.data[`${type}Norm`] = e.detail
      this.setData({
        [`${type}Norm`]: e.detail,
      })
      if(type === 'date') {
        this.getBaseListData()
      }
      if(type === 'data') {
        this.setData({
          activeNorm: 0,
        })
        this.getBaseListData()
      }
      if(type === 'dataOrigin') {
        this.getOriginListData()
      }
    },
    changeNorm (e) {
      const {index} = e.currentTarget.dataset
      this.setData({
        activeNorm: index,
        baseEcLoading: true,
      })
      this.data.activeNorm = index
      this.data.baseEcTimer && clearTimeout(this.data.baseEcTimer)
      this.data.baseEcTimer = setTimeout(() => {
        this.initBaseCharts()
        this.setData({
          baseEcLoading: false,
        })
      }, 1000)
    },
    onLoad () {
      this.getCreatedCircle()
    },
    selectCircle (e) {
      const {index} = e.currentTarget.dataset
      const {circleList} = this.data
      this.setData({
        selectedCirclePopup: circleList[index],
      })
    },
    confirmSelect () {
      this.setData({
        selectedCircle: this.data.selectedCirclePopup,
        isShowPopup: false,
      })
      this.data = {
        ...this.data,
        ...initData(),
      }
      this.getBaseListData()
      this.getOriginListData()
    },
    /* 获取创建塘 */
    async getCreatedCircle () {
      return await getCreatedCircle({
        pageSize: 999,
        pageIndex: 1,
      }).then(res => {
        if (res?.d?.data) {
          const circleList = res.d.data?.filter(n => n.AuditStatus === 1)?.filter(n => n.Type !== 1)
          this.setData({
            circleList,
          })
        }
      })
    },
    initBaseCharts () {
      const { dateNorm, dataNorm, activeNorm} = this.data
      const {list30, list7} = this.data[dataNorm][activeNorm] || {}
      const list = dateNorm === 7 ? list7 : list30 || []
      this.setData({
        baseEc: {
          disableTouch: true,
          onInit: baseEcFn(list),
        },
      })
      this.selectComponent('#baseCanvas').init()
    },
    getBaseListData () {
      const {dataNorm} = this.data
      this.data[dataNorm].forEach((n, i) => {
        this.getBaseEcData(i)
      })
    },
    async getOriginListData () {
      const {dataOriginNorm,originalData,selectedCircle} = this.data
      if(!this.data[`dataOriginHasData${dataOriginNorm}`]) {
       const res = await Promise.all(originalData.map((n) => communityCircleOverviewBIData({
         id: selectedCircle.Id,
          type: n.key,
          Days: dataOriginNorm,
        })))
        res?.forEach((n, i) => {
          originalData[i][`data${dataOriginNorm}`] = n.d
        })
      }
      const sum = originalData.reduce((sum, n) => n[`data${dataOriginNorm}`] + sum , 0)
      const list = originalData.map(n => {
        const value =  n[`data${dataOriginNorm}`]
        return {
          value,
          name: `${n.label}    ${parseFloat((value/sum * 100 || 0).toFixed(2))}%`,
        }
      })
      this.setData({
        originEc: {
          onInit: originEcFn(list),
        },
      })
      this.selectComponent('#originCanvas').init()

    },
    getBaseEcData (activeNorm) {
      const {dataNorm, dateNorm,selectedCircle} = this.data
      const item =  this.data[dataNorm][activeNorm]
      const {key: type, hasData} = item || {}
      if(hasData) {
        if(activeNorm === this.data.activeNorm) {
          this.initBaseCharts()
        }
        const {sum7,sum30} = item
        this.setData({
          [`${dataNorm}[${activeNorm}].value`]: dateNorm === 7 ? sum7?.value : sum30?.value,
          [`${dataNorm}[${activeNorm}].ratio`]: parseFloat( ((dateNorm === 7 ? sum7?.loop : sum30?.loop) * 100).toFixed(2)),
        })
        return
      }
      communityCircleOverview({
        id: selectedCircle.Id,
        Type: type,
      }).then(res => {
        if(!res.d) {
          if(activeNorm === this.data.activeNorm) {
            this.initBaseCharts()
          }
          return
        }
        const {sum7, sum30, list7, list30} = res.d
        this.setData({
          [`${dataNorm}[${activeNorm}].value`]: dateNorm === 7 ? sum7.value : sum30.value,
          [`${dataNorm}[${activeNorm}].ratio`]: parseFloat( ((dateNorm === 7 ? sum7?.loop : sum30?.loop) * 100).toFixed(2)),
        })
        item.sum7 = sum7
        item.sum30 = sum30
        item.list7 = list7
        item.list30 = list30
        item.hasData = true
        if(activeNorm === this.data.activeNorm) {
          this.initBaseCharts()
        }
      })
    },
    openPopup () {
      this.setData({
        isShowPopup: true,
      })
    },
    closePopup () {
      wx.navigateBack()
      // if(!this.data.selectedCircle?.Id) {
      //   common.showToast('请先选择查看的塘')
      //   return
      // }
      // this.setData({
      //   isShowPopup: false,
      // })
    },
    knowHandler () {
      if (getCurrentPages().length === 1) {
        // 说明当前是第一页
        common.goRoutePage(this.data.homeUrl, 'reLaunch')
      } else {
        wx.navigateBack({
          delta: 1,
        })
      }
    },
  })
)
