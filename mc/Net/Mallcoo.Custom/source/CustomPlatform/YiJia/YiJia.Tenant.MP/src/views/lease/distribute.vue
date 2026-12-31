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
              <SelectFloor v-model="FloorFilters"></SelectFloor>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="到期时间">
              <el-date-picker
                v-model="exFilters.SelectTime"
                type="daterange"
                start-placeholder="开始日期"
                value-format="yyyy-MM-dd"
                end-placeholder="结束日期"
                :default-time="['00:00:00', '23:59:59']"
              ></el-date-picker>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="12">
            <el-form-item label="店铺业态">
              <SelectCategory v-model="commFilters"></SelectCategory>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="12">
            <el-form-item label>
              <el-button
                icon="el-icon-search"
                type="primary"
                style="margin-left: 0px;"
                @click="submitFilter()"
              >查询</el-button>
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
    </div>
    <br />
    <div class="app-container">
      <div class="table-title">租约店铺分布</div>
      <!-- <div style="color:red;">map</div> -->
      <BIMap :map-config="mapConfig"></BIMap>
    </div>
    <br />

    <div class="app-container">
      <div class="table-title">楼层店铺明细</div>
      <el-table border :data="pagedatas">
        <el-table-column sortable prop="MallName" label="购物中心"></el-table-column>
        <el-table-column sortable prop="FloorName" label="楼层"></el-table-column>
        <el-table-column sortable prop="DoorNo" label="铺位号"></el-table-column>
        <el-table-column sortable prop="ShopName" label="店铺名称"></el-table-column>
        <el-table-column sortable prop="HouseNo" label="单元号"></el-table-column>
        <el-table-column sortable prop="FirstCategory" label="一级业态"></el-table-column>
        <el-table-column sortable prop="SecondCategory" label="二级业态"></el-table-column>
        <el-table-column sortable prop="ThirdCategory" label="三级业态"></el-table-column>

        <el-table-column sortable prop="EfftiveDate" label="起租日"></el-table-column>
        <el-table-column sortable prop="ExpiredDate" label="到期日"></el-table-column>
        <el-table-column sortable prop="MonthDiff" width="156" label="到期剩余时间（月）"></el-table-column>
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
import BIMap from '@/components/controls/BIMap'
import moment from 'moment'

import { parkmap, exportdownload } from '@/api/park'
import { mallshoplist, distributeanalysis } from '@/api/bi'
import { formatMoney } from '@/utils/index'
import { checkpermissions } from '@/api/permission'
import { getsvg, getmallinfo } from '@/api/map.js'
export default {
  components: { SelectMall, SelectFloor, SelectCategory, BIMap },
  data() {
    return {
      permissions: {},
      mallFilters: {
        MallID: null,
      },
      FloorFilters: {
        FloorName: null,
        Floors: [],
      },
      exFilters: {
        SelectTime: null,
      },
      commFilters: {
        FirstCommercial: '',
        SecondCommercial: '',
        ThirdCommercial: null,
      },
      datas: [],
      pagedatas: [],
      total: 0,
      pageIndex: 1,
      pageSize: 10,

      mockSvg: '',
      mockShop: '',
      mapConfig: null,
    }
  },
  mounted() {
    this.checkPermissions(this.load)
    console.log('mounted')
    //this.$set(this.exFilters, 'SelectTime', [(this.$moment(new Date()).format("YYYY-MM") + "-01"),(this.$moment(new Date()).format("YYYY-MM-DD"))]);
  },
  watch: {},
  methods: {
    async changeMall(e) {
      // 商户切换查询对应的商户信息(从BI读取)
      console.log(e.MallID)
      let res = await mallshoplist({ MallID: e.MallID, Loading: false })
      // 楼层
      this.FloorFilters = { MallID: e.MallID, FloorName: null, Floors: res.d.Floors }
      // 业态
      this.commFilters = { MallID: e.MallID, Commercials: res.d.Commercials, FirstCommercial: '', SecondCommercial: '', ThirdCommercial: null }
    },
    async load() {
      var param = this.createParam()
      console.log('param', param)
      let res = await distributeanalysis(param)
      this.datas = res.d
      this.pagedatas = res.d.slice((this.pageIndex - 1) * this.pageSize, this.pageIndex * this.pageSize)
      this.total = this.datas.length

      await this.loadMap(param.MallID, this.FloorFilters.FloorID)
    },
    formatCompare(row, column) {
      return formatMoney(row.FiscalEfficiency, 2) + '/' + formatMoney(row.ThirdFiscalEfficiency, 2)
    },
    formateNum(row, column, cellValue, index) {
      return formatMoney(cellValue, 2)
    },
    createParam() {
      var param = {
        MallID: this.mallFilters.MallID,
        FloorName: this.FloorFilters.FloorName,
        FirstCategory: this.commFilters.FirstCommercial,
        SecondCategory: this.commFilters.SecondCommercial,
        ThirdCategorys: this.commFilters.ThirdCommercial,
      }
      if (this.exFilters.SelectTime) {
        param.ExpireStartTime = this.exFilters.SelectTime[0] + ' 00:00:00'
        param.ExpireEndTime = this.exFilters.SelectTime[1] + ' 23:59:59'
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
      if (mallId && (floorId + '').length > 0) {
        let res = await getsvg(mallId, floorId)
        this.mapSvg = res
        this.mockSvg = JSON.parse(res.d).res
        let res2 = await getmallinfo(mallId, floorId)
        this.mockShop = JSON.parse(res2.d)
        this.handleMap()
      }
    },
    handleMap() {
      let type = 2
      let labelData = []
      let markData = (this.mockShop.data.floorList && this.mockShop.data.floorList[0].bizList) || []
      let shopDic = {}
      markData.forEach(o => {
        shopDic[o.bizId] = o.mapAreaId
      })
      let svgData = this.mockSvg
      let shopData = []
      this.datas.forEach(o => {
        if (o.ShopID && shopDic[o.ShopID]) {
          shopData.push({
            bizId: o.ShopID,
            name: o.ShopName,
            mapAreaId: shopDic[o.ShopID],
            Price: o.MonthlyAvg,
            Type: o.ThirdCategory,
            //Area: o.StructureArea,
            OpenDate: o.EfftiveDate,
            //RentDate: o.EndTime,
            ExpiringDate: o.ExpiredDate,
            UnitNumber: o.HouseNo,
            //Compared: o.AmountLoop, //同环比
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