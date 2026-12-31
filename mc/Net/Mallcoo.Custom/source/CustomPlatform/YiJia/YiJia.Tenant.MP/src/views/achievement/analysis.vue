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
          <el-col :span="10">
            <el-form-item label="选择店铺">
              <SelectShop v-model="ShopFilters" :singel="true"></SelectShop>
            </el-form-item>
          </el-col>
          <el-col :span="6">
            <el-form-item label="商户自定义编号">
              <span>
                <el-input placeholder="商户自定义编号" v-model="ShopCode" clearable></el-input>
              </span>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="6">
            <el-form-item label="选择月份">
              <el-date-picker v-model="StartDate" type="month" :clearable="false" placeholder="选择月"></el-date-picker>
            </el-form-item>
          </el-col>
          <el-col :span="18">
            <el-form-item label="店铺业态">
              <SelectCategory v-model="commFilters" :thirdCaSingel="true"></SelectCategory>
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
    <!--表格-店铺基本信息-->
    <div class="app-container">
      <div class="table-title">{{ ShowShopName }} 基本信息</div>
      <el-table border ref="tableA" :data="tableA.pageData" @sort-change="sortchange(table, $event)" @row-click="tableRowSelect">
        <!-- <el-table-column label="选择" width="50" type="selection"></el-table-column> -->
        <el-table-column prop="ShopName" label="租户名称" min-width="200"></el-table-column>
        <el-table-column prop="MallName" label="所在购物中心" min-width="150"></el-table-column>
        <el-table-column prop="OpenDate" label="开业日" min-width="100"></el-table-column>
        <el-table-column prop="AtructureArea" label="建筑面积(m²)" min-width="100"></el-table-column>
        <el-table-column prop="Commercial_1" label="一级业态" min-width="180"></el-table-column>
        <el-table-column prop="Commercial_2" label="二级业态" min-width="180"></el-table-column>
        <el-table-column prop="Commercial_3" label="三级业态" min-width="180"></el-table-column>
        <el-table-column prop="AvgAmount" :formatter="formatMoney" label="过去12个月平均营业额" min-width="160"></el-table-column>
        <el-table-column prop="Custommeasure" :formatter="formatMoney" label="过去12个月的月均坪效" min-width="150"></el-table-column>
        <el-table-column prop="Commercial_3_Custommeasure" :formatter="formatMoney" label="过去12个月所属三级业态的月均坪效" min-width="220"></el-table-column>
        <el-table-column label="过去12个月的月均坪效与所属三级业态的月均坪效对比" min-width="220">
          <template slot-scope="scope">{{
            (scope.row.Custommeasure / scope.row.Commercial_3_Custommeasure).toLocaleString('zh-CN', { style: 'percent', minimumFractionDigits: 2 })
          }}</template>
        </el-table-column>
      </el-table>
      <!-- <el-pagination
        layout="total, sizes, prev, pager, next, jumper"
        :total="tableA.total"
        :page-sizes="[3]"
        :page-size="tableA.pageSize"
        :current-page="tableA.pageIndex"
        @current-change="tableAChangePage($event)"
        @size-change="tableAChangePageSize($event)"
      ></el-pagination>-->
    </div>
    <br />
    <!--图表-店铺过去12个月业绩表现趋势-->
    <div class="app-container">
      <div class="table-title">{{ ShowShopName }} 过去12个月业绩表现趋势</div>
      <div v-if="echartA.hackReset" id="EchartA" style="height:500px;"></div>
    </div>
    <br />
    <!--表格-店铺过去12个月业绩明细-->
    <div class="app-container">
      <div class="table-title">{{ ShowShopName }} 过去12个月业绩表现趋势</div>
      <el-table v-if="tableB.hackReset" border ref="tableB" :data="tableB.pageData2" @sort-change="sortchange(table, $event)">
        <template></template>
        <!-- <el-table-column prop="ShopName" label="租户名称" min-width="200"></el-table-column>
        <el-table-column prop="MallName" label="所在购物中心" min-width="150"></el-table-column>-->
        <el-table-column prop="Type" label="过去12个月" min-width="150"></el-table-column>
        <template v-for="column in tableB.tableColumns">
          <el-table-column :key="'tableB_' + column.Title" :label="column.Title" min-width="100">
            <template slot-scope="scope">{{ scope.row.MonthDataDic[column.Value] ? scope.row.MonthDataDic[column.Value] : '' }}</template>
          </el-table-column>
        </template>
      </el-table>
      <el-table v-if="tableB2.hackReset" border ref="tableB2" :data="tableB2.pageData2" @sort-change="sortchange(table, $event)">
        <template></template>
        <!-- <el-table-column prop="ShopName" label="租户名称" min-width="200"></el-table-column>
        <el-table-column prop="MallName" label="所在购物中心" min-width="150"></el-table-column>-->
        <el-table-column prop="Type" label="过去13-24个月" min-width="150"></el-table-column>
        <template v-for="column in tableB2.tableColumns">
          <el-table-column :key="'tableB_' + column.Title" :label="column.Title" min-width="100">
            <template slot-scope="scope">{{ scope.row.MonthDataDic[column.Value] ? scope.row.MonthDataDic[column.Value] : '' }}</template>
          </el-table-column>
        </template>
      </el-table>
    </div>
    <br />
    <!--表格-三级业态店铺信息-->
    <div class="app-container">
      <div class="table-title">{{ ThirdCommercial }} 各租户业绩明细</div>
      <el-table border ref="tableC" :data="tableC.pageData" @sort-change="sortchange(tableC, $event)" @row-click="tableRowSelect">
        <!-- <el-table-column label="选择" width="50" type="selection"></el-table-column> -->
        <el-table-column type="index" label="编号"></el-table-column>
        <el-table-column prop="ShopName" label="租户名称" min-width="200"></el-table-column>
        <el-table-column prop="OpenTime" label="开业日" min-width="100"></el-table-column>
        <el-table-column prop="EndTime" label="到期日" min-width="100"></el-table-column>
        <el-table-column prop="StructureArea" label="建筑面积(m²)" min-width="100"></el-table-column>
        <el-table-column prop="AmountAvg12" :formatter="formatMoney" label="过去12个月月均营业额" min-width="160"></el-table-column>
        <el-table-column prop="AmountAvg24" :formatter="formatMoney" label="过去13-24个月月均营业额" min-width="180"></el-table-column>
        <el-table-column prop="Custommeasure12" :formatter="formatMoney" label="过去12个月月均坪效" min-width="180"></el-table-column>
        <el-table-column
          prop="Commercial_3_Custommeasure24"
          :formatter="formatMoney"
          label="过去13-24个月所属三级业态月均坪效"
          min-width="150"
        ></el-table-column>
        <el-table-column
          prop="Commercial_3_Custommeasure12_Rait"
          :formatter="formatMoney"
          label="过去12个月的月均坪效与所属三级业态的月均坪效对比"
          min-width="200"
        >
          <template slot-scope="scope">{{ (scope.row.Commercial_3_Custommeasure12_Rait * 100).toFixed(2) + '%' }}</template>
        </el-table-column>
      </el-table>
      <el-pagination
        layout="total, sizes, prev, pager, next, jumper"
        :total="tableC.total"
        :page-sizes="[5, 10]"
        :page-size="tableC.pageSize"
        :current-page="tableC.pageIndex"
        @current-change="changePage(tableC, $event)"
        @size-change="changePageSize(tableC, $event)"
      ></el-pagination>
    </div>
  </div>
</template>

<script>
import SelectMall from '@/components/controls/SelectMall'
import SelectFloor from '@/components/controls/SelectFloor'
import SelectCategory from '@/components/controls/SelectCategory'
import SelectShop from '@/components/controls/SelectShop'
import echarts from 'echarts'

import { tableChangePage, tableSortFunc, tablePaginationFunc, tableSortChange } from '@/utils/data-table'
import { parkmap, exportdownload } from '@/api/park'
import { mallshoplist, salesanalysis, searchshoplist } from '@/api/bi'
import { singelshopanalysis } from '@/api/analysis'
import { formatMoney } from '@/utils/index'
import { checkpermissions } from '@/api/permission'
export default {
  components: { SelectMall, SelectFloor, SelectCategory, SelectShop },
  data() {
    return {
      permissions: {},
      hackReset: true,
      MallID: 0,
      StartDate: this.$moment(new Date()).format('YYYY-MM'),
      EndDate: this.$moment(new Date()).format('YYYY-MM'),
      ShopName: '',
      ShopCode: 'SHC5923E015N01',
      ShowShopName: '',
      ThirdCommercial: '',
      filter: {},
      table: {
        pageIndex: 1,
        pageSize: 20,
        total: 0,
        data: [],
        pageData: [],
      },
      mallFilters: {
        MallID: null,
      },
      FloorFilters: {
        FloorName: null,
        Floors: [],
      },
      ShopFilters: {
        ShopID: null,
        ShopName: null,
        Shops: [],
      },
      exFilters: {
        SelectTime: null,
        CompareType: 0,
      },
      commFilters: {
        FirstCommercial: '',
        SecondCommercial: '',
        ThirdCommercial: null,
      },
      tableA: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        data: [],
        pageData: [],
      },
      tableB: {
        hackReset: true,
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        data: [],
        pageData: [],
        tableColumns: [],
      },
      tableB2: {
        hackReset: true,
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        data: [],
        pageData: [],
        tableColumns: [],
      },
      tableC: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        data: [],
        pageData: [],
      },
      echartA: {
        hackReset: true,
        Echarts: null,
        EchartsID: 'EchartA',
        data: [],
        color: ['rgba(196, 219, 239, 1)', 'rgba(192, 0, 0, 0.6)', 'rgba(255, 192, 0, 0.6)'],
        yAxis: [
          {
            type: 'value',
            name: '(CNY/Month)',
            nameGap: -250,
            nameTextStyle: {
              padding: [0, 0, 150, 0],
            },
            nameRotate: '90',
            min: 0,
            max: 0,
            minInterval: 50000,
            splitNumber: 6,
          },
          {
            type: 'value',
            name: '(CNY/Month/sqm)',
            nameGap: -250,
            nameTextStyle: {
              padding: [150, 0, 0, 0],
            },
            nameRotate: '90',
            min: 0,
            max: 0,
            minInterval: 500,
            splitNumber: 6,
          },
        ],
        EchartsSeriesSetting: [
          {
            type: 'bar',
            //name: "店铺营业额",
            x: 'Month',
            y: 'Amount',
            xIndex: 0,
            yIndex: 1,
            yAxis: 0,
            color: '',
            exName: ' T.O.',
          },
          {
            type: 'line',
            //name: "固定收入",
            x: 'Month',
            y: 'Custommeasure',
            xIndex: 0,
            yIndex: 1,
            yAxis: 1,
            color: '',
            exName: ' Eff.',
          },
        ],
      },
    }
  },
  mounted() {
    this.checkPermissions(this.load)
  },
  watch: {
    StartDate() {
      this.StartDate = this.$moment(this.StartDate).format('YYYY-MM-DD')
      this.EndDate = this.$moment(this.StartDate)
        .add(1, 'month')
        .add(-1, 'day')
        .format('YYYY-MM-DD')
    },
    ShopFilters() {
      if (this.ShopFilters.SelShops && this.ShopFilters.SelShops[0]) {
        this.ShopName = this.ShopFilters.ShopName
        this.ShopCode = this.ShopFilters.ShopCode
      } else {
        this.ShopName = ''
        this.ShopCode = ''
      }
    },
    mallFilters() {
      if (this.mallFilters) {
        this.MallID = this.mallFilters.MallID
      }
    },
    commFilters() {
      if (this.commFilters.ThirdCommercial && this.commFilters.ThirdCommercial[0]) {
        this.ShopFilters = {
          MallID: this.mallFilters.MallID,
          FirstCategory: this.commFilters.FirstCommercial,
          SecondCategory: this.commFilters.SecondCommercial,
          ThirdCategory: this.commFilters.ThirdCommercial,
        }
        ////加载商户
        //this.loadShop()
      } else {
        this.ShopFilters = {}
      }
    },
  },
  methods: {
    async changeMall(e) {
      // 商户切换查询对应的商户信息(从BI读取)
      console.log(e.MallID)
      let res = await mallshoplist({ MallID: e.MallID, Loading: false })
      // 楼层
      this.FloorFilters = { MallID: e.MallID, FloorName: null, Floors: res.d.Floors }
      // 商户
      this.ShopFilters = { MallID: e.MallID, ShopID: null, FloorName: this.FloorFilters.FloorName, ShopName: null, Shops: res.d.Shops }
      // 业态
      this.commFilters = { MallID: e.MallID, Commercials: res.d.Commercials, FirstCommercial: '', SecondCommercial: '', ThirdCommercial: null }
    },
    async load() {
      //var param = this.createParam()
      //console.log('param', param)
      // let res = await salesanalysis(param)
      // this.datas = res.d
      // this.pagedatas = res.d.slice((this.pageIndex - 1) * this.pageSize, this.pageIndex * this.pageSize)
      // this.total = this.datas.length
    },
    async loadShop() {
      let commFilters = this.commFilters
      let res = await searchshoplist({
        MallID: this.MallID,
        Loading: false,
        FirstCategory: commFilters.FirstCommercial,
        SecondCategory: commFilters.SecondCommercial,
        ThirdCategory: commFilters.ThirdCommercial,
      })
      // 商户
      this.ShopFilters = { MallID: this.MallID, ShopID: null, FloorName: this.FloorFilters.FloorName, ShopName: null, Shops: res.d }
    },
    submitFilter() {
      this.ShowShopName = this.ShopName
      if (!this.ShopCode) {
        return false
      }
      this.loadA()
    },
    formatRate(row, column, prop) {
      if (prop < 0) {
        return '——'
      } else {
        return prop + '%'
      }
    },
    formatMoney(row, column, prop) {
      if (Number(prop)) {
        return prop.toLocaleString()
      } else {
        return prop
      }
    },
    async loadA() {
      this.filter.StartDate = this.StartDate
      this.filter.EndDate = this.EndDate
      this.filter.ShopName = this.ShopName
      this.filter.ShopCode = this.ShopCode
      this.filter.MallID = this.MallID
      let res = await singelshopanalysis(this.filter)
      if (!res.d[0].Data) {
        res.d[0].Data = []
      }
      if (!res.d[1].Data) {
        res.d[1].Data = []
      }
      if (!res.d[2].Data) {
        res.d[2].Data = []
      }
      if (!res.d[3].Data) {
        res.d[3].Data = []
      }
      this.tableA.data = res.d[0].Data
      for (let i = 0; i < this.tableA.data.length; i++) {
        this.tableA.data[i].Index = i
      }
      this.tableA.total = res.d[0].Data.length
      if (this.tableA.data[0]) {
        this.ShowShopName = this.tableA.data[0].ShopName
        this.ThirdCommercial = this.tableA.data[0].Commercial_3
      }

      this.tableB.data = res.d[1].Data
      this.tableB2.data = res.d[2].Data
      let monthDataLength = 0
      let maxMonthLength = 12
      let _tableB = this.tableB
      //生成月份列
      for (let i = 0; i < maxMonthLength; i++) {
        let _title = this.$moment(this.StartDate)
          .add(i - maxMonthLength, 'month')
          .format('YYYY-MM')
        this.tableB.tableColumns[i] = { Title: _title, Value: _title + '-01' }
      }
      for (let i = 0; i < maxMonthLength; i++) {
        let _title = this.$moment(this.StartDate)
          .add(i - maxMonthLength - 12, 'month')
          .format('YYYY-MM')
        this.tableB2.tableColumns[i] = { Title: _title, Value: _title + '-01' }
      }
      //增加平均列
      this.tableB.tableColumns[maxMonthLength] = { Title: '平均', Value: 'AVG' }
      this.tableB2.tableColumns[maxMonthLength] = { Title: '平均', Value: 'AVG' }

      //转换店铺月数据为键值对
      this.tableB.data.forEach(o => {
        if (o.MonthData) {
          o.MonthDataDic = {}
          //let _total = { Amount: 0, Custommeasure: 0, Commercial_3_Custommeasure: 0 };
          o.MonthData.forEach(function(p) {
            p.Amount = Number(p.Amount.toFixed(2))
            p.Custommeasure = Number(p.Custommeasure.toFixed(2))
            p.Commercial_3_Custommeasure = Number(p.Commercial_3_Custommeasure.toFixed(2))
            o.MonthDataDic[p.Month] = { Amount: p.Amount, Custommeasure: p.Custommeasure, Commercial_3_Custommeasure: p.Commercial_3_Custommeasure }
          })
        }
      })
      _tableB.tableColumns.sort()
      this.tableB.total = res.d[1].Data.length

      //转换店铺月数据为键值对
      let _tableB2 = this.tableB2
      this.tableB2.data.forEach(o => {
        if (o.MonthData) {
          o.MonthDataDic = {}
          //let _total = { Amount: 0, Custommeasure: 0, Commercial_3_Custommeasure: 0 };
          o.MonthData.forEach(function(p) {
            p.Amount = Number(p.Amount.toFixed(2))
            p.Custommeasure = Number(p.Custommeasure.toFixed(2))
            p.Commercial_3_Custommeasure = Number(p.Commercial_3_Custommeasure.toFixed(2))
            o.MonthDataDic[p.Month] = { Amount: p.Amount, Custommeasure: p.Custommeasure, Commercial_3_Custommeasure: p.Commercial_3_Custommeasure }
          })
        }
      })
      _tableB2.tableColumns.sort()
      this.tableB2.total = res.d[2].Data.length

      //this.changePage(this.tableB, 1);

      this.tableAChangePage(1)
      this.tableC.data = res.d[3].Data.sort(this.sortFunc('ShopID'))
      this.tableC.total = res.d[3].Data.length
      this.changePage(this.tableC, 1)
      // console.log(res.d);
    },
    loadC() {},
    loadEchartA(table) {
      this.echartA.data = []
      //转换echaer内容
      for (let i = 0; i < table.pageData.length; i++) {
        let o = table.pageData[i]
        let _shop = { name: o.ShopName + '.' + o.MallName.substring(0, 2), data: [] }
        for (let _i = 0; _i < table.tableColumns.length - 1; _i++) {
          let p = table.tableColumns[_i]
          let _title = p.Title
          let _value = p.Value
          let _data = o.MonthDataDic[_value] ? o.MonthDataDic[_value] : {}
          let _item = { Month: _title, Amount: _data.Amount, Custommeasure: _data.Custommeasure, Commercial_3_Custommeasure: _data.Commercial_3_Custommeasure }
          _shop.data.push(_item)
        }
        table.tableColumns.forEach(function(p) {})
        this.echartA.data[i] = _shop
      }
      this.loadEchart(this.echartA)
    },
    //拆分tableB的pageData
    pdanalysistableData(table, echart) {
      table.pageData2 = []
      let _yAxis = []
      if (echart) {
        _yAxis = echart.yAxis
      }
      //重置y轴最大值
      _yAxis.forEach(o => {
        o.max = 0
      })

      let _total = { Amount: 0, Custommeasure: 0, Commercial_3_Custommeasure: 0 }

      let _maxY = 0
      table.pageData.forEach(o => {
        let _new = { ShopName: o.ShopName, MallName: o.MallName, Type: '店铺营业额', MonthDataDic: {} }
        o.MonthData.forEach(function(p) {
          _new.MonthDataDic[p.Month] = p.Amount
          _total.Amount += p.Amount
          if (echart) {
            //计算Y轴上限
            let _max1 = Math.ceil(p.Amount / _yAxis[0].minInterval)
            let _max2 = Math.ceil(p.Custommeasure / _yAxis[1].minInterval)
            let _max = _max1 > _max2 ? _max1 : _max2
            if (_maxY < _max) {
              _maxY = _max
            }
          }
        })
        if (echart) {
          //_yAxis[0].max = (_maxY * _yAxis[0].minInterval);
          //_yAxis[1].max = _maxY * _yAxis[1].minInterval;

          _yAxis[0].max = Math.ceil(_maxY / _yAxis[0].splitNumber) * _yAxis[0].splitNumber * _yAxis[0].minInterval
          _yAxis[1].max = Math.ceil(_maxY / _yAxis[1].splitNumber) * _yAxis[1].splitNumber * _yAxis[1].minInterval
        }
        _new.MonthDataDic['AVG'] = (_total.Amount / o.MonthData.length).toFixed(2)
        table.pageData2.push(_new)
        let _new2 = { ShopName: o.ShopName, MallName: o.MallName, Type: '店铺坪效', MonthDataDic: {} }
        o.MonthData.forEach(function(p) {
          _new2.MonthDataDic[p.Month] = p.Custommeasure
          _total.Custommeasure += p.Custommeasure
        })
        _new2.MonthDataDic['AVG'] = (_total.Custommeasure / o.MonthData.length).toFixed(2)
        table.pageData2.push(_new2)
        let _new3 = { ShopName: o.ShopName, MallName: o.MallName, Type: '所属三级业态平均坪效', MonthDataDic: {} }
        o.MonthData.forEach(function(p) {
          _new3.MonthDataDic[p.Month] = p.Commercial_3_Custommeasure
          _total.Commercial_3_Custommeasure += p.Commercial_3_Custommeasure
        })
        _new3.MonthDataDic['AVG'] = (_total.Commercial_3_Custommeasure / o.MonthData.length).toFixed(2)
        table.pageData2.push(_new3)
      })
    },
    tableRowSelect(row, column, event) {
      //console.log(row);
      this.$refs.tableA.toggleRowSelection(row)
      //console.log();
    },
    tableASelectChange(selection) {
      //刷新echartA和tableB
      this.tableB.hackReset = false
      this.$nextTick(() => {
        this.tableB.hackReset = true
      })
      if (selection.length) {
        let _tableBPageData = []
        selection.forEach(o => {
          this.tableB.data.forEach(p => {
            if (p.ShopID === o.ShopID) {
              _tableBPageData.push(p)
            }
          })
        })
        this.tableB.pageData = _tableBPageData
      } else {
        this.tableB.pageData = this.tableB.data
      }
      this.pdanalysistableData(this.tableB, this.echartA)
      this.pdanalysistableData(this.tableB2)
      this.loadEchartA(this.tableB)
    },
    tableAChangePage(page) {
      this.changePage(this.tableA, page)
      this.changePage(this.tableB, page)
      this.changePage(this.tableB2, page)
      this.pdanalysistableData(this.tableB, this.echartA)
      this.pdanalysistableData(this.tableB2)
      this.loadEchartA(this.tableB)
    },
    changePage(target, page) {
      tableChangePage(target, page)
    },
    changePageSize(target, pageSize) {
      target.pageSize = pageSize
      this.changePage(target, 1)
    },
    sortFunc(type, asc) {
      tableSortFunc(type, asc)
    },
    paginationFunc(data, pageIndex, pageSize) {
      tablePaginationFunc(data, pageIndex, pageSize)
    },
    sortchange(table, event) {
      tableSortChange(table, event)
    },
    loadEchart(echartData) {
      // echartData.hackReset = false;
      // this.$nextTick(() => {
      //   echartData.hackReset = true;
      // })
      if (echartData.Echarts !== null) {
        echartData.Echarts.dispose()
      } else {
      }
      echartData.Echarts = echarts.init(document.getElementById(echartData.EchartsID))
      echartData.Echarts.setOption(this.echartsOption(echartData))
    },
    echartsOption(echartData) {
      let series = echartData.EchartsSeriesSetting
      let data = echartData.data
      var option = {
        color: [],
        legend: {
          bottom: 0,
          data: [],
        },
        tooltip: {
          trigger: 'axis',
          axisPointer: {
            type: 'cross',
            crossStyle: {
              color: '#999',
            },
          },
        },
        // grid: {
        //   left: '3%',
        //   right: '4%',
        //   bottom: '3%',
        //   containLabel: true
        // },
        grid: {
          top: '5%',
          //bottom: '3%',
          containLabel: true,
        },
        xAxis: [
          {
            type: 'category',
            //data: ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'],
            axisTick: {
              alignWithLabel: true,
            },
            axisPointer: {
              type: 'shadow',
            },
          },
        ],
        yAxis: echartData.yAxis,
        //  [
        //   {
        //     min: 0,
        //     type: 'value',
        //     //splitNumber: 4
        //     interval: 50000,
        //   },
        //   {
        //     min: 0,
        //     //max: 10000,
        //     type: 'value',
        //     //splitNumber: 4
        //     interval: 500,
        //   }
        // ],
        series: [],
      }
      var barWidth = 32 / series.length
      series.forEach((o, i) => {
        data.forEach((p, j) => {
          if (i == 0) {
            option.color.push(echartData.color[j])
          }
          let _name = p.name + o.exName
          option.legend.data.push(_name)
          option.series.push({
            name: _name,
            type: o.type,
            yAxisIndex: o.yAxis,
            barWidth: barWidth + '%',
            //data: this.convertDataA(this.tableDataA.data),
            data: this.convertEchartsData(p.data, [o.x, o.y]),
            encode: {
              x: o.xIndex,
              y: o.yIndex,
            },
            // markLine: {
            //   precision: 2
            // }
          })
          //option.legend.data.push(o.name);
        })
      })
      return option
    },
    /*
    转换为EchartsData，[[data[0].elements[0],data[0].elements[1]...]]
    [
      [a1],[b1]...
      [a2],[b2]...
    ]
    */
    convertEchartsData(data, elements) {
      var _data = []
      data.forEach(p => {
        let _d = []
        elements.forEach(e => {
          _d.push(p[e])
        })
        _data.push(_d)
      })
      //console.log(elements[1]);
      //console.log(_data);
      return _data
    },
    async download() {
      let res = await exportdownload('indicatorstatistics', this.filter)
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
