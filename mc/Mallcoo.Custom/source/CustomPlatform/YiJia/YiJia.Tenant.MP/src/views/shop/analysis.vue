<template>
  <div>
    <div v-if="permissions.IngkaCentresTenant" class="app-container">
      <el-form class="filter-form" label-width="110px">
        <el-row :gutter="24">
          <el-col :span="6">
            <el-form-item label="购物中心">
              <SelectMall v-model="mallFilters" @change="changeMall"></SelectMall>
            </el-form-item>
          </el-col>
          <el-col :span="6">
            <el-form-item label="选择楼层">
              <SelectFloor v-model="FloorFilters" @change="changeFloor"></SelectFloor>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="选择时间">
              <el-date-picker
                v-model="exFilters.SelectTime"
                type="daterange"
                start-placeholder="开始日期"
                value-format="yyyy-MM-dd"
                end-placeholder="结束日期"
                :default-time="['00:00:00', '23:59:59']"
              ></el-date-picker>

              <el-select v-model="exFilters.CompareType" placeholder="请选择" style="width:100px;padding-left:10px;">
                <el-option v-for="item in dbOptions" :key="item.value" :label="item.label" :value="item.value"></el-option>
              </el-select>
              <el-date-picker
                v-if="exFilters.CompareType == 1"
                v-model="exFilters.CompareTime"
                start-placeholder="开始日期"
                value-format="yyyy-MM-dd"
                end-placeholder="结束日期"
                type="daterange"
              ></el-date-picker>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="24">
            <el-form-item label="店铺业态">
              <SelectCategory v-model="commFilters"></SelectCategory>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="24">
            <el-form-item label="选择店铺">
              <SelectShop v-model="ShopFilters"></SelectShop>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="12">
            <el-form-item label>
              <el-button icon="el-icon-search" type="primary" style="margin-left: 0px;" @click="submitFilter()">查询</el-button>
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
    </div>
    <!-- <div class="iconbtn-group">
      <i
        v-if="permissions.WuYueParkBI_ParkMap_Export"
        class="iconbtn icon-download"
        @click="download"
      ></i>
    </div>-->
    <br />
    <div class="app-container">
      <div class="table-title">店铺销售分布</div>
      <!-- <div style="color:red;">map</div> -->
      <BIMap :map-config="mapConfig"></BIMap>
    </div>
    <br />
    <div class="app-container">
      <div class="table-title">楼层店铺明细</div>
      <el-table border :data="pagedatas">
        <el-table-column sortable prop="MallName" width="110" label="商场名称"></el-table-column>
        <el-table-column sortable prop="ShopName" width="140" label="店铺名称"></el-table-column>
        <el-table-column sortable prop="ShopID" width="90" label="店铺ID"></el-table-column>
        <el-table-column sortable prop="FloorName" width="70" label="楼层"></el-table-column>
        <el-table-column sortable prop="DoorNo" width="100" label="铺位号"></el-table-column>
        <el-table-column sortable prop="HouseNo" width="100" label="单元号"></el-table-column>
        <el-table-column sortable prop="FirstCategory" width="140" label="一级业态"></el-table-column>
        <el-table-column sortable prop="SecondCategory" width="140" label="二级业态"></el-table-column>
        <el-table-column sortable prop="ThirdCategory" width="160" label="三级业态"></el-table-column>
        <el-table-column sortable prop="Efficiency" width="142" :formatter="formateNum" label="时间段内月均坪效"></el-table-column>
        <el-table-column sortable prop="MonthlyAvg" width="156" :formatter="formateNum" label="时间段内月均销售额"></el-table-column>
        <el-table-column sortable prop="ThirdComEfficiency" width="220" :formatter="formateNum" label="时间段内所属三级业态月均坪效"></el-table-column>
        <el-table-column sortable prop="FiscalAmountAvg" width="156" :formatter="formateNum" label="财年至今月均销售额"></el-table-column>
        <el-table-column sortable prop="LastFiscalAmountAvg" width="156" :formatter="formateNum" label="上一财年月均销售额"></el-table-column>
        <el-table-column sortable prop="FiscalMonthlyEfficiency" width="142" :formatter="formateNum" label="财年至今月均坪效"></el-table-column>
        <el-table-column sortable prop="LastFiscalMonthlyEfficiency" width="142" :formatter="formateNum" label="上一财年月均坪效"></el-table-column>
        <el-table-column sortable prop="ThirdComMonthlyEfficiency" width="216" :formatter="formateNum" label="财年至今所属三级业态月均坪效"></el-table-column>
        <el-table-column
          sortable
          prop="LastFiscalThirdComMonthlyEfficiency"
          width="216"
          :formatter="formateNum"
          label="上一财年所属三级业态月均坪效"
        ></el-table-column>
        <el-table-column sortable prop="FiscalEfficiency" width="242" :formatter="formatCompare" label="财年至今坪效/所属三级业态平均坪效"></el-table-column>
      </el-table>
      <el-pagination
        layout="total, sizes, prev, pager, next, jumper"
        :total="total"
        :page-sizes="[5, 10, 15, 20]"
        :page-size="pageSize"
        :current-page="pageIndex"
        @current-change="changePage($event)"
        @size-change="changePageSize($event)"
      ></el-pagination>
    </div>
  </div>
</template>

<script>
import SelectMall from '@/components/controls/SelectMall'
import SelectFloor from '@/components/controls/SelectFloor'
import SelectCategory from '@/components/controls/SelectCategory'
import SelectShop from '@/components/controls/SelectShop'
import BIMap from '@/components/controls/BIMap'
import moment from 'moment'

import { parkmap, exportdownload } from '@/api/park'
import { mallshoplist, salesanalysis } from '@/api/bi'
import { tableChangePage, tableSortFunc, tablePaginationFunc, tableSortChange } from '@/utils/data-table'
import { formatMoney } from '@/utils/index'
import { checkpermissions } from '@/api/permission'
import { getsvg, getmallinfo } from '@/api/map.js'
export default {
  components: { SelectMall, SelectFloor, SelectCategory, SelectShop, BIMap },
  data() {
    return {
      permissions: {},
      mallFilters: {
        MallID: null,
      },
      FloorFilters: {
        FloorName: null,
        FloorID: null,
        Floors: [],
      },
      ShopFilters: {
        ShopID: null,
        ShopName: null,
        Shops: [],
      },
      exFilters: {
        SelectTime: null,
        CompareTime: null,
        CompareType: 3,
      },
      commFilters: {
        FirstCommercial: '',
        SecondCommercial: '',
        ThirdCommercial: null,
      },
      dbOptions: [
        //{ label: '无对比', value: 0 },
        { label: '对比', value: 1 },
        { label: '同比', value: 2 },
        { label: '环比', value: 3 },
      ],

      mockSvg: '',
      mockShop: '',
      mapConfig: null,

      datas: [],
      pagedatas: [],
      total: 0,
      pageIndex: 1,
      pageSize: 10,
    }
  },
  mounted() {
    this.checkPermissions(this.load)
    //console.log('mounted')
    this.$set(this.exFilters, 'SelectTime', [this.$moment(new Date()).format('YYYY-MM') + '-01', this.$moment(new Date()).format('YYYY-MM-DD')])
  },
  watch: {
    commFilters() {
      if (this.commFilters.ThirdCommercial && this.commFilters.ThirdCommercial[0]) {
        // this.ShopFilters.FirstCategory = this.commFilters.FirstCommercial
        // this.ShopFilters.SecondCategory = this.commFilters.SecondCommercial
        let _tc = []
        this.commFilters.ThirdCommercial.forEach(o => {
          _tc.push(o)
        })
        this.ShopFilters = {
          MallID: this.mallFilters.MallID,
          FirstCategory: this.commFilters.FirstCommercial,
          SecondCategory: this.commFilters.SecondCommercial,
          ThirdCategory: _tc,
        }
      } else {
        this.ShopFilters = {}
      }
    },
  },
  methods: {
    async changeMall(e) {
      // 商户切换查询对应的商户信息(从BI读取)
      //console.log(e.MallID)
      let res = await mallshoplist({ MallID: e.MallID, Loading: true })
      // 楼层
      if (res.d.Floors) {
        res.d.Floors.sort((a, b) => {
          return b > a
        })
      }
      this.FloorFilters = { MallID: e.MallID, FloorName: null, Floors: res.d.Floors }
      // 商户
      this.ShopFilters = { MallID: e.MallID, ShopID: null, FloorName: this.FloorFilters.FloorName, ShopName: null, Shops: res.d.Shops }
      // 业态
      this.commFilters = { MallID: e.MallID, Commercials: res.d.Commercials, FirstCommercial: '', SecondCommercial: '', ThirdCommercial: null }
    },
    changeFloor(e) {
      this.ShopFilters = Object.assign({}, this.ShopFilters, { FloorName: e.FloorName, SelShops: [] })
      console.log(e)
    },
    async load() {
      var param = this.createParam()
      //console.log('param', param)
      let res = await salesanalysis(param)
      this.datas = res.d
      this.pagedatas = res.d.slice((this.pageIndex - 1) * this.pageSize, this.pageIndex * this.pageSize)
      this.total = this.datas.length
      await this.loadMap(param.MallID, this.FloorFilters.FloorID)
    },
    formatCompare(row, column) {
      return (Number(row.FiscalMonthlyEfficiency) / Number(row.ThirdComMonthlyEfficiency)).toLocaleString('zh-CN', {
        style: 'percent',
        minimumFractionDigits: 2,
      })
    },
    formateNum(row, column, cellValue, index) {
      //return formatMoney(cellValue, 2)
      return Number(cellValue).toLocaleString('zh-CN')
    },
    getDBOptions(dbOptions) {
      switch (dbOptions) {
        case 1:
          return '对比'
        case 2:
          return '同比'
        case 3:
          return '环比'
      }
    },
    createParam() {
      var param = {
        MallID: this.mallFilters.MallID,
        FloorName: this.FloorFilters.FloorName,
        FirstCategory: this.commFilters.FirstCommercial,
        SecondCategory: this.commFilters.SecondCommercial,
        ThirdCategorys: this.commFilters.ThirdCommercial,
        Shops: this.ShopFilters.SelShops,
        ContrastType: this.exFilters.CompareType,
      }
      if (!this.exFilters.SelectTime) {
        this.$message({ message: '请选择时间', type: 'error' })
        return
      }
      param.StartTime = this.exFilters.SelectTime[0] + ' 00:00:00'
      param.EndTime = this.exFilters.SelectTime[1] + ' 23:59:59'
      if (param.ContrastType == 1) {
        param.CompareStartTime = this.exFilters.CompareTime[0] + ' 00:00:00'
        param.CompareEndTime = this.exFilters.CompareTime[1] + ' 00:00:00'
      }
      return param
    },
    submitFilter() {
      this.pageIndex = 1
      this.load()
    },
    changePage(page) {
      this.pageIndex = page
      this.pagedatas = this.datas.slice((this.pageIndex - 1) * this.pageSize, this.pageIndex * this.pageSize)
    },
    changePageSize(pageSize) {
      this.pageSize = pageSize
      this.changePage(1)
    },
    async loadMap(mallId, floorId) {
      if (mallId) {
        let res = await getsvg(mallId, floorId)
        this.mapSvg = res
        this.mockSvg = JSON.parse(res.d).res
        let res2 = await getmallinfo(mallId, floorId)
        this.mockShop = JSON.parse(res2.d)
        this.handleMap()
      }
    },
    handleMap() {
      let type = 1
      let labelData = []
      let markData = (this.mockShop.data.floorList && this.mockShop.data.floorList[0].bizList) || []
      let shopDic = {}
      markData.forEach(o => {
        shopDic[o.bizId] = o.mapAreaId
      })
      let svgData = this.mockSvg
      let shopData = [
        // {
        //   bizId: 1026558,
        //   name: 'ZARA',
        //   mapAreaId: 'F2S2098',
        //   Price: 2345,
        //   Type: '服装',
        //   Area: '180㎡',
        //   OpenDate: '2018-07-10 00:00:00',
        //   RentDate: '2018-07-10 00:00:00',
        //   ExpiringDate: '2018-07-20 00:00:00',
        //   UnitNumber: '2-782',
        //   Compared: 0.2313, //同环比
        //   FloorName: 'F2',
        // }
      ]
      this.datas.forEach(o => {
        if (o.ShopID && shopDic[o.ShopID]) {
          shopData.push({
            bizId: o.ShopID,
            name: o.ShopName,
            mapAreaId: shopDic[o.ShopID],
            Price: o.MonthlyAvg,
            Type: o.ThirdCategory,
            Area: o.StructureArea,
            OpenDate: o.OpenTime,
            //RentDate: o.EndTime,
            ExpiringDate: o.EndTime,
            UnitNumber: o.HouseNo,
            Compared: o.AmountLoop, //同环比
            FloorName: o.FloorName,
          })
        }
      })

      if (type == 1) {
        labelData = [
          {
            bgColor: '#EF676A',
            labelName: '＜-45%',
            min: Number.NEGATIVE_INFINITY,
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
            max: Number.POSITIVE_INFINITY,
          },
        ]
      } else if (type == 2) {
        labelData = [
          {
            bgColor: '#EF676A',
            labelName: '＜1个月',
            min: Number.NEGATIVE_INFINITY,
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
            max: Number.POSITIVE_INFINITY,
          },
        ]
      }
      shopData.forEach((item, index) => {
        item.Price = new Number(item.Price).toFixed(2)
        //item.OpenDate = moment(item.OpenDate).format('YYYY.MM.DD')
        item.OpenDate = this.$moment(item.OpenDate).format('YYYY.MM.DD')
        item.RentDate = this.$moment(item.RentDate).format('YYYY.MM.DD')
        item.ExpiringDate = this.$moment(item.ExpiringDate).format('YYYY.MM.DD')
        if (type == 1) {
          item.limit = item.Compared //同比
          item.toastHtml = `<dl>
            <dt>${item.FloorName} ${item.name}</dt>
            <dd>月均销售额：${item.Price}元</dd>
            <dd>${this.getDBOptions(this.exFilters.CompareType)}：${item.Compared.toLocaleString('zh-CN', { style: 'percent', minimumFractionDigits: 2 })}</dd>
            <dd>单元号：${item.UnitNumber}</dd>
            <dd>面积：${item.Area}m<sup>2</sup></dd>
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
            <dd>面积：${item.Area}m<sup>2</sup></dd>
            <dd>起租日：${item.RentDate}</dd>
            <dd>到期日：${item.ExpiringDate}</dd>
            <dd>所属三级业态：${item.Type}</dd>
          </dl>`
        }
        labelData.forEach((label, index) => {
          // if (item.limit < label.max && label.min === '') {
          //   item.Fill = label.bgColor
          // } else if (item.limit >= label.min && label.max === '') {
          //   item.Fill = label.bgColor
          // } else if (label.min && label.max && item.limit >= label.min && item.limit < label.max) {
          //   item.Fill = label.bgColor
          // }
          if (item.limit < label.max && item.limit >= label.min) {
            item.Fill = label.bgColor
            return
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

    async download() {
      let res = await exportdownload('parkmap', {
        PageIndex: this.pageIndex,
        PageSize: this.pageSize,
      })
      switch (res.m) {
        case 1:
          this.$alert('下载任务创建成功，稍后请在下载中心查看', '提示', {
            confirmButtonText: '下载中心',
            callback: action => {
              if (action == 'confirm') {
                this.$router.push('/baseset/downloadcenter/')
              }
            },
          })
          break
        case 2:
          this.$alert('30分钟内已导出过，请在下载中心查看', '提示', {
            confirmButtonText: '下载中心',
            callback: action => {
              if (action == 'confirm') {
                this.$router.push('/baseset/downloadcenter/')
              }
            },
          })
          break
        default:
          this.$message({ message: '导出失败', type: 'error' })
          break
      }
    },
    async checkPermissions(callback) {
      let res = await checkpermissions({
        Permissions: ['IngkaCentresTenant'],
      })
      this.permissions = res.d
      var ispass = false
      Object.keys(this.permissions).forEach(element => {
        if (this.permissions[element] === true) {
          callback()
          ispass = true
          return
        }
      })
      if (ispass === false) {
        this.$message({ message: '没有权限', type: 'error' })
      }
    },
  },
}
</script>
