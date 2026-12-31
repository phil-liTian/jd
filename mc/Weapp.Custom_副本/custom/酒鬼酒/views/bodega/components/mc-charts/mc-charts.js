import common from '../../../../utils/common.js'
import * as echarts from '../ec-canvas/echarts'
const api = require('../../../../utils/config/api.js')

function initChart(canvas, xdata, yodata, yndata, pagetypes) {
  var option = {
    xAxis: {
      type: 'category',
      data: xdata, // ['2022-08-08', '2022-08-09', '2022-08-10', '2022-08-11', '2022-08-12', '2022-08-13', '2022-08-14'],
      axisLine: {
        show: true,
        lineStyle: {
          color: '#838688',
        },
      },
      axisTick: {
        show: true,
        lineStyle: {
          color: '#838688',
        },
      },
      axisLabel: {
        color: '#838688',
        // formatter:function(e){
        //   return common.dateFormat(e,'yyyy-MM-dd');
        // },
      },
      axisPointer: {
        type: 'line',
        lineStyle: {
          color: pagetypes == 1 ? '#D4380D' : '#C0A56B',
        },
        label: {
          show: true,
          backgroundColor: pagetypes == 1 ? '#D4380D' : '#C0A56B',
        },
      },
    },
    yAxis: {
      type: 'value',
      axisPointer: {
        type: 'line',
        label: {
          show: true,
          backgroundColor: pagetypes == 1 ? '#D4380D' : '#C0A56B',
        },
      },
    },
    series: [
      {
        name: pagetypes == 1 ? '原价' : '官方零售价',
        data: yodata, // [399, 399, 399, 399, 399, 399, 399],
        type: 'line',
        symbol: 'circle',
        showSymbol: false,
        // stack: '原价',
        // 图形的样式
        itemStyle: {
          color: pagetypes == 1 ? '#C0A56B' : '#D4380D',
        },
        // 线的样式, 修改 lineStyle 中的颜色不会影响图例颜色, 一般不设置线的样式
        lineStyle: {
          type: 'solid', // 线的类型 'solid', 'dashed', 'dotted'
          color: pagetypes == 1 ? '#C0A56B' : '#D4380D',
          width: 1,
        },
      },
      {
        name: '指导价',
        data: yndata, // [199, 299, 399, 499, 599, 699, 799], // yndata,
        type: 'line',
        symbol: 'circle',
        showSymbol: false,
        lineStyle: {
          type: 'solid', // 线的类型 'solid', 'dashed', 'dotted'
          color: pagetypes == 1 ? '#D4380D' : '#C0A56B',
          width: 1,
        },
        // stack: '原价',
        // 图形的样式
        itemStyle: {
          color: pagetypes == 1 ? '#D4380D' : '#C0A56B',
        },
        // 区域填充样式
        areaStyle: {
          color: {
            // 填充的颜色
            type: 'linear', // linear 线性渐变  radial 径向渐变
            x: 0,
            y: 0,
            x2: 0,
            y2: 1,
            colorStops: [
              {
                offset: 0,
                color: '#FDEAE5', // 0% 处的颜色
              },
              {
                offset: 1,
                color: '#FDEAE5', // 100% 处的颜色
              },
            ],
          },
        },
      },
    ],
    tooltip: {
      trigger: 'axis',
      axisPointer: {
        type: 'cross',
      },
      showContent: true,
      position: function (pos, params, el, elRect, size) {
        var obj = {
          top: 10,
        }
        obj[['left', 'right'][+(pos[0] < size.viewSize[0] / 2)]] = 30
        return obj
      },
    },
    grid: {
      top: 20,
      bottom: 40,
      left: '14%',
    },
    // legend: {
    //   data: ['原价', '指导价'],
    // },
  }
  console.log(option)
  canvas.setOption(option)
}
Component({
  properties: {
    code: {
      type: Object,
      value: {},
      observer: function (newVal) {
        if (!common.isNullOrEmpty(newVal?.pagetype)) {
          this.setData({
            batchCode: newVal,
            pagetype: newVal.pagetype,
          })
          this.oneComponent = this.selectComponent('#mychartdombar')
          this.getLineData(1)
        }
      },
    },
  },
  data: {
    curDateBtnIndex: 0, // 数据查询范围
    batchCode: '',
    pagetype: 1,
    charbtns: [
      {
        tit: '近1月',
        value: '1',
      },
      {
        tit: '近3月',
        value: '2',
      },
      {
        tit: '近6月',
        value: '3',
      },
      {
        tit: '近1年',
        value: '4',
      },
      {
        tit: '近3年',
        value: '5',
      },
    ],
    tooltipData: [],
    ec: {
      lazyLoad: true,
    },
    charList: [],
  },
  observers: {},
  methods: {
    getLineData(datetype) {
      let url = ''
      let postData = {}
      if (this.data.pagetype == 2) {
        url = `${api.ApiRootUrl_Shopping}CustomOrder/GetCurveData`
        postData = {
          MallID: getApp().globalData.mallId,
          COrderID: this.data.batchCode.COrderID,
          COrderDetailID: this.data.batchCode.COrderDetailID,
          Batch: this.data.batchCode.BatchList[0],
          DataType: datetype,
        }
      } else {
        url = `${api.ApiRootUrl_Shopping}QRCodeActivity/GetCurveData`
        postData = {
          MallID: getApp().globalData.mallId,
          Code: this.data.batchCode?.code,
          DataType: datetype,
        }
      }
      let self = this
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res?.m == 1 && res?.d?.length) {
            let xdata = []
            let yodata = []
            let yndata = []
            res.d.forEach(item => {
              xdata.push(common.dateFormat(item.Date, 'yyyy-MM-dd'))
              yodata.push(item.SalePrice)
              yndata.push(item.GuidePrice)
            })
            if (self.data.pagetype == 1) {
              self.setData({
                tooltipData: [
                  {
                    tit: '原价', // 原价
                    dotbg: 'bgyellow', // 销售价
                    textclass: 'yellow',
                    value: res.d[res.d.length - 1].SalePrice, // 指导价格
                  },
                  {
                    tit: '指导价', // 原价
                    dotbg: 'bgred', // 销售价
                    textclass: 'red',
                    value: res.d[res.d.length - 1].GuidePrice, // 指导价格
                  },
                ],
              })
            } else {
              self.setData({
                tooltipData: [
                  {
                    tit: '官方零售价', // 原价
                    dotbg: 'bgred', // 销售价
                    textclass: 'red',
                    value: res.d[res.d.length - 1].SalePrice, // 指导价格
                  },
                  {
                    tit: '指导价', // 原价
                    dotbg: 'bgyellow', // 销售价
                    textclass: 'yellow',
                    value: res.d[res.d.length - 1].GuidePrice, // 指导价格
                  },
                ],
              })
            }

            // 获取像素比
            const getPixelRatio = () => {
              let pixelRatio = 0
              wx.getSystemInfo({
                success: function (res) {
                  pixelRatio = res.pixelRatio
                },
                fail: function () {
                  pixelRatio = 0
                },
              })
              return pixelRatio
            }
            var dpr = getPixelRatio()
            this.oneComponent.init((canvas, width, height) => {
              const chart = echarts.init(canvas, null, {
                width: width,
                height: height,
                devicePixelRatio: dpr,
              })
              initChart(chart, xdata, yodata, yndata, self.data.pagetype)
              chart.on('click', '', function (params) {
                console.log(params)
              })
              this.chart = chart
              return chart
            })
          } else {
            common.showToast(res?.e || '请求失败请重试!')
          }
        },
      })
    },

    handleChooceDate(e) {
      let index = e.currentTarget.dataset.index
      this.setData({
        curDateBtnIndex: index,
      })
      this.getLineData(this.data.charbtns[index].value)
    },
  },
})
