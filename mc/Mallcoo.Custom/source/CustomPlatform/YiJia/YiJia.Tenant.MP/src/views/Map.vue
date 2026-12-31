<template>
  <div id="app">
    <bi-map :map-config="mapConfig"></bi-map>
  </div>
</template>

<script>
import BiMap from '@/components/controls/BIMap'
//import mockSvg from '@/views/mock-svg-data.js' //模拟地图数据
//import mockShop from '@/views/mock-shop-data.js' //模拟商户数据
import moment from 'moment'

import { getsvg, getmallinfo } from '@/api/map.js'

export default {
  name: 'app',
  components: {
    BiMap,
  },
  data() {
    return {
      mapSvg: null,
      mockSvg: '',
      mockShop: '',
      mapConfig: null,
      shopData: null,
    }
  },
  mounted() {
    this.loadMap(this.handleMap)
    //this.handleMap();
  },
  methods: {
    async loadMap(callback) {
      let res = await getsvg(10229, 0)
      this.mapSvg = res
      this.mockSvg = JSON.parse(res.d).res
      let res2 = await getmallinfo(10229, 0)
      this.mockShop = JSON.parse(res2.d)

      this.shopData=[
        {
          bizId: 1113439,
          name: 'ZARA',
          mapAreaId: 'F1S1009',
          Price: 2345,
          Type: '服装',
          Area: '180㎡',
          OpenDate: '2018-07-10 00:00:00',
          RentDate: '2018-07-10 00:00:00',
          ExpiringDate: '2018-07-20 00:00:00',
          UnitNumber: '2-782',
          Compared: 0.2313, //同环比
          FloorName: 'F2',
        },
        {
          bizId: 1161826,
          name: 'YITIAO 一条生活馆',
          mapAreaId: 'F1S1006',
          Price: 2345,
          Type: '服装',
          Area: '180㎡',
          OpenDate: '2018-07-10 00:00:00',
          RentDate: '2018-07-10 00:00:00',
          ExpiringDate: '2019-12-01 00:00:00',
          UnitNumber: '2-804',
          Compared: 0.9011,
          FloorName: 'F2',
        },
        {
          bizId: 1091354,
          name: 'Miao Xiao Tan苗小坛',
          mapAreaId: 'F2S2051',
          Price: 2346,
          Type: '服装111',
          Area: '180㎡',
          OpenDate: '2018-07-10 00:00:00',
          RentDate: '2018-07-10 00:00:00',
          ExpiringDate: '2018-11-02 00:00:00',
          UnitNumber: '2-803',
          Compared: -0.2011,
          FloorName: 'F2',
        },
      ];

      callback()
    },
    handleMap() {
      let type = 1
      let labelData = []
      //let markData = (mockShop.data.floorList && mockShop.data.floorList[0].bizList) || []
      let markData = (this.mockShop.data.floorList && this.mockShop.data.floorList[0].bizList) || []
      //let svgData = JSON.parse(JSON.stringify(mockSvg.res))
      let svgData = this.mockSvg
      let shopData = this.shopData;

      if (type == 1) {
        labelData = [
          {
            bgColor: '#EF676A',
            labelName: '＜-45%',
            min: '',
            max: -0.45,
          },
          {
            bgColor: '#F18470',
            labelName: '-45%~-35%',
            min: -0.45,
            max: -0.35,
          },
          {
            bgColor: '#F4A276',
            labelName: '-35%~-25%',
            min: -0.35,
            max: -0.25,
          },
          {
            bgColor: '#F8BF7C',
            labelName: '-25%~-15%',
            min: -0.25,
            max: -0.15,
          },
          {
            bgColor: '#FCDC81',
            labelName: '-15%~0',
            min: -0.15,
            max: 0,
          },
          {
            bgColor: '#EDE683',
            labelName: '0~15%',
            min: 0,
            max: 0.15,
          },
          {
            bgColor: '#CBDC81',
            labelName: '15%~25%',
            min: 0.15,
            max: 0.25,
          },
          {
            bgColor: '#A8D27F',
            labelName: '25%~35%',
            min: 0.25,
            max: 0.35,
          },
          {
            bgColor: '#85C87D',
            labelName: '35%~45%',
            min: 0.35,
            max: 0.45,
          },
          {
            bgColor: '#63BE7B',
            labelName: '≥45%',
            min: 0.45,
            max: '',
          },
        ]
      } else if (type == 2) {
        labelData = [
          {
            bgColor: '#EF676A',
            labelName: '＜1个月',
            min: '',
            max: 1,
          },
          {
            bgColor: '#F39C74',
            labelName: '1~3个月',
            min: 1,
            max: 3,
          },
          {
            bgColor: '#FBD280',
            labelName: '3-6个月',
            min: 3,
            max: 6,
          },
          {
            bgColor: '#DFE282',
            labelName: '6-12个月',
            min: 6,
            max: 12,
          },
          {
            bgColor: '#A1D07E',
            labelName: '12-24个月',
            min: 12,
            max: 24,
          },
          {
            bgColor: '#63BE7B',
            labelName: '≥24个月',
            min: 24,
            max: '',
          },
        ]
      }
      shopData.forEach((item, index) => {
        item.Price = new Number(item.Price).toFixed(2)
        item.OpenDate = moment(item.OpenDate).format('YYYY.MM.DD')
        item.RentDate = moment(item.RentDate).format('YYYY.MM.DD')
        item.ExpiringDate = moment(item.ExpiringDate).format('YYYY.MM.DD')
        if (type == 1) {
          item.limit = item.Compared //同比
          item.toastHtml = `<dl>
            <dt>${item.FloorName} ${item.name}</dt>
            <dd>月均销售额：${item.Price}元</dd>
            <dd>同比：${item.Compared * 100}%</dd>
            <dd>单元号：${item.UnitNumber}</dd>
            <dd>面积：${item.Area}</dd>
            <dd>开业日：${item.OpenDate}</dd>
            <dd>到期日：${item.ExpiringDate}</dd>
            <dd>所属三级业态：${item.Type}</dd>
          </dl>`
        } else if (type == 2) {
          //租期
          let start = moment(item.RentDate.split('.').join('-'))
          let end = moment(item.ExpiringDate.split('.').join('-'))
          item.limit = end.diff(start, 'months') //相隔月份
          item.toastHtml = `<dl>
            <dt>${item.FloorName} ${item.name}</dt>
            <dd>单元号：${item.UnitNumber}</dd>
            <dd>面积：${item.Area}</dd>
            <dd>起租日：${item.RentDate}</dd>
            <dd>到期日：${item.ExpiringDate}</dd>
            <dd>所属三级业态：${item.Type}</dd>
          </dl>`
        }
        labelData.forEach((label, index) => {
          if (item.limit < label.max && label.min === '') {
            item.Fill = label.bgColor
          } else if (item.limit >= label.min && label.max === '') {
            item.Fill = label.bgColor
          } else if (label.min && label.max && item.limit >= label.min && item.limit < label.max) {
            item.Fill = label.bgColor
          }
        })
      })

      let mapConfig = {
        //width: 1200,
        height: 555,
        maxScale: 20,
        zoomScale: 0.2,
        txtGap: 10,
        mapGap: 150,
        defaultFill: '#eeeeee',
        gTxtColor: '#666666',
        labelData: labelData,
        shopData: shopData,
        markData: markData,
        svg: svgData,
      }

      this.mapConfig = mapConfig
    },
  },
}
</script>

<style lang="scss">
* {
  margin: 0;
  padding: 0;
  box-sizing: border-box;
}
</style>
