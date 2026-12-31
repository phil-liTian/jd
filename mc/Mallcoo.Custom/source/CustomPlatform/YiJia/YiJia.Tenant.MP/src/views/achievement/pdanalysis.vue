<template>
  <div>
    <div v-if="permissions.IngkaCentresTenant" class="app-container">
      <el-form class="filter-form" label-width="110px">
        <el-form-item label="选择月份">
          <el-date-picker v-model="StartDate" type="month" placeholder="选择月"></el-date-picker>
        </el-form-item>
        <!-- <el-form-item label="租户名称">
          <el-input placeholder="请输入租户名称" v-model="ShopName" clearable></el-input>
        </el-form-item> -->
        <el-form-item label="选择店铺">
          <SelectShop v-model="ShopFilters" :singel="true"></SelectShop>
        </el-form-item>
        <el-button icon="el-icon-search" type="primary" @click="submitFilter()">查询</el-button>
      </el-form>
    </div>
    <br />
    <!--表格-店铺基本信息-->
    <div class="app-container">
      <div class="table-title">店铺基本信息</div>
      <el-table
        border
        ref="tableA"
        :data="tableA.pageData"
        @sort-change="sortchange(table, $event)"
        @row-click="tableRowSelect"
        @selection-change="tableASelectChange"
      >
        <el-table-column label="选择" width="50" type="selection"></el-table-column>
        <el-table-column prop="ShopName" label="租户名称" min-width="200"></el-table-column>
        <el-table-column prop="MallName" label="所在购物中心" min-width="150"></el-table-column>
        <el-table-column prop="OpenDate" label="开业日" min-width="100"></el-table-column>
        <el-table-column prop="AtructureArea" label="建筑面积(m²)" min-width="100"></el-table-column>
        <el-table-column prop="Commercial_1" label="一级业态" min-width="180"></el-table-column>
        <el-table-column prop="Commercial_2" label="二级业态" min-width="180"></el-table-column>
        <el-table-column prop="Commercial_3" label="三级业态" min-width="180"></el-table-column>
        <el-table-column prop="AvgAmount" :formatter="formatMoney" label="过去12个月平均营业额" min-width="160"></el-table-column>
        <el-table-column prop="Custommeasure" :formatter="formatMoney" label="过去12个月的月均坪效" min-width="150"></el-table-column>
        <el-table-column prop="Commercial_3_Custommeasure" label="过去12个月所属三级业态的月均坪效" min-width="220"></el-table-column>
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
      <div class="table-title">店铺过去12个月业绩表现趋势</div>
      <div v-if="echartA.hackReset" id="EchartA" style="height:500px;"></div>
    </div>
    <br />
    <!--表格-店铺过去12个月业绩明细-->
    <div class="app-container">
      <div class="table-title">店铺过去12个月业绩明细</div>
      <el-table v-if="tableB.hackReset" border ref="tableB" :data="tableB.pageData2" @sort-change="sortchange(table, $event)">
        <template></template>
        <el-table-column prop="ShopName" label="租户名称" min-width="200"></el-table-column>
        <el-table-column prop="MallName" label="所在购物中心" min-width="150"></el-table-column>
        <el-table-column prop="Type" label="过去12个月业绩" min-width="150"></el-table-column>
        <template v-for="column in tableB.tableColumns">
          <el-table-column :key="'tableB_' + column.Title" :label="column.Title" min-width="100">
            <template slot-scope="scope">{{
              scope.row.MonthDataDic[column.Value] ? Number(scope.row.MonthDataDic[column.Value]).toLocaleString('zh-CN', { minimumFractionDigits: 2 }) : ''
            }}</template>
          </el-table-column>
        </template>
      </el-table>
    </div>
  </div>
</template>

<script>
import SelectShop from '@/components/controls/SelectShop'
import { pdanalysis } from '@/api/analysis'
import { tableChangePage, tableSortFunc, tablePaginationFunc, tableSortChange } from '@/utils/data-table'
import { checkpermissions } from '@/api/permission'
import echarts from 'echarts'
export default {
  components: { SelectShop },
  data() {
    return {
      permissions: {},
      StartDate: this.$moment(new Date()).format('YYYY-MM'),
      EndDate: this.$moment(new Date()).format('YYYY-MM'),
      ShopName: 'Starbucks',
      filter: {},
      total: 0,
      pageIndex: 1,
      pageSize: 5,
      ShopFilters: {
        ShopID: null,
        ShopName: null,
        Shops: [],
        Num: 15,
        AutoLoad: true,
        Remote:true,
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
      echartA: {
        hackReset: true,
        Echarts: null,
        EchartsID: 'EchartA',
        data: [],
        color: ['rgba(196, 219, 239, 1)', 'rgba(192, 0, 0, 0.6)', 'rgba(255, 192, 0, 0.6)'],
        color2: { 无锡荟聚中心: 'rgba(0, 112, 192, 1)', 北京荟聚中心: 'rgba(255, 0, 0, 1)', 武汉荟聚中心: 'rgba(255, 255, 0, 1)' },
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
    this.checkPermissions(o => {
      // this.loadC();
    })
  },
  watch: {
    StartDate() {
      this.StartDate = this.$moment(this.StartDate).format('YYYY-MM-DD')
      this.EndDate = this.$moment(this.StartDate)
        .add(1, 'month')
        .add(-1, 'day')
        .format('YYYY-MM-DD')
    },
  },
  methods: {
    async loadA() {
      this.filter.StartDate = this.StartDate
      this.filter.EndDate = this.EndDate
      this.filter.ShopName = this.ShopFilters.ShopName
      let res = await pdanalysis(this.filter)
      this.tableA.data = res.d[0].Data
      for (let i = 0; i < this.tableA.data.length; i++) {
        this.tableA.data[i].Index = i
      }
      this.tableA.total = res.d[0].Data.length

      this.tableB.data = res.d[1].Data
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
      //转换店铺月数据为键值对
      this.tableB.data.forEach(function(o) {
        if (o.MonthData) {
          o.MonthDataDic = {}
          o.MonthData.forEach(function(p) {
            o.MonthDataDic[p.Month] = { Amount: p.Amount, Custommeasure: p.Custommeasure, Commercial_3_Custommeasure: p.Commercial_3_Custommeasure }
          })
        }
      })
      _tableB.tableColumns.sort()
      this.tableB.total = res.d[1].Data.length
      //this.changePage(this.tableB, 1);

      this.tableAChangePage(1)

      // console.log(res.d);
    },
    loadEchartA(table) {
      this.echartA.data = []
      //转换echaer内容
      for (let i = 0; i < table.pageData.length; i++) {
        let o = table.pageData[i]
        let _shop = { name: o.ShopName + '.' + o.MallName.substring(0, 2), mallName: o.MallName, data: [] }
        table.tableColumns.forEach(function(p) {
          let _title = p.Title
          let _value = p.Value
          let _data = o.MonthDataDic[_value] ? o.MonthDataDic[_value] : {}
          let _item = { Month: _title, Amount: _data.Amount, Custommeasure: _data.Custommeasure, Commercial_3_Custommeasure: _data.Commercial_3_Custommeasure }
          _shop.data.push(_item)
        })
        this.echartA.data[i] = _shop
      }
      this.loadEchart(this.echartA)
    },
    //拆分tableB的pageData
    pdanalysisTableBData(tableB) {
      tableB.pageData2 = []
      let _yAxis = this.echartA.yAxis
      //重置y轴最大值
      _yAxis.forEach(o => {
        o.max = 0
      })
      let _maxY = 0
      tableB.pageData.forEach(o => {
        let _new = { ShopName: o.ShopName, MallName: o.MallName, Type: '店铺营业额', MonthDataDic: {} }
        o.MonthData.forEach(function(p) {
          _new.MonthDataDic[p.Month] = p.Amount

          //计算Y轴上限
          let _max1 = Math.ceil(p.Amount / _yAxis[0].minInterval)
          let _max2 = Math.ceil(p.Custommeasure / _yAxis[1].minInterval)
          let _max = _max1 > _max2 ? _max1 : _max2
          if (_maxY < _max) {
            _maxY = _max
            // _yAxis[0].max = _max * _yAxis[0].minInterval;
            // _yAxis[1].max = _max * _yAxis[1].minInterval;
            _yAxis[0].max = Math.ceil(_max / _yAxis[0].splitNumber) * _yAxis[0].splitNumber * _yAxis[0].minInterval
            _yAxis[1].max = Math.ceil(_max / _yAxis[1].splitNumber) * _yAxis[1].splitNumber * _yAxis[1].minInterval
          }
        })
        tableB.pageData2.push(_new)
        let _new2 = { ShopName: o.ShopName, MallName: o.MallName, Type: '店铺坪效', MonthDataDic: {} }
        o.MonthData.forEach(function(p) {
          _new2.MonthDataDic[p.Month] = p.Custommeasure
        })
        tableB.pageData2.push(_new2)
        let _new3 = { ShopName: o.ShopName, MallName: o.MallName, Type: '所属三级业态平均坪效', MonthDataDic: {} }
        o.MonthData.forEach(function(p) {
          _new3.MonthDataDic[p.Month] = p.Commercial_3_Custommeasure
        })
        tableB.pageData2.push(_new3)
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
      this.pdanalysisTableBData(this.tableB)
      this.loadEchartA(this.tableB)
    },
    tableAChangePage(page) {
      this.changePage(this.tableA, page)
      this.changePage(this.tableB, page)
      this.pdanalysisTableBData(this.tableB)
      this.loadEchartA(this.tableB)
    },
    tableAChangePageSize(pageSize) {
      this.tableA.pageSize = pageSize
      this.tableB.pageSize = pageSize
      this.tableAChangePage(1)
    },
    submitFilter(e) {
      this.loadA()
    },
    changeShop(e) {
      console.log(e)
    },
    changePage(target, page) {
      tableChangePage(target, page)
    },
    changePageSize(target, pageSize) {
      target.pageSize = pageSize
      //console.log(target.pageSize);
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
    formatOnline(row) {
      return row.OnlineRate + '%'
    },
    formatOffline(row) {
      return row.OfflineRate + '%'
    },
    formatMoney(row, column, prop) {
      if (Number(prop)) {
        return prop.toLocaleString()
      } else {
        return prop
      }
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
            if (j <= 2) {
              option.color.push(echartData.color[j])
            } else if (j > 2 && j < 6) {
              option.color.push(echartData.color2[p.mallName])
            }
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
    async download(action, filter) {
      let res = await exportdownload(action, filter)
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
