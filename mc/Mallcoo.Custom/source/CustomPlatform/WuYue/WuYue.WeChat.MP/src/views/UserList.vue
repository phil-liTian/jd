<template>
  <!--暂时取消权限验证-->
  <!-- <div v-if="permissions.WuYueParkBI_BIReportDayStable_Show" class="app-container"> -->
  <div class="app-container">
    <el-row :gutter="24">
      <el-col :span="20">
        <DataFilter v-model="filter" :hidedatetype="false" :daterange="true"></DataFilter>
      </el-col>
      <el-col :span="4">
        <div class="iconbtn-group">
          <i @click="changeTableShowType(tableDataA, 'chart')" class="iconbtn icon-chart-bar" :class="tableDataA.ShowTable ? '' : 'active'"></i>
          <i @click="changeTableShowType(tableDataA, 'table')" class="iconbtn icon-table" :class="tableDataA.ShowTable ? 'active' : ''"></i>
          <i v-if="permissions.WuYueWeChat_Basic" class="iconbtn icon-download" @click="download"></i>
        </div>
      </el-col>
    </el-row>
    <div v-show="!tableDataA.ShowTable" id="TemporaryParkingStableEchart" style="height:600px;"></div>
    <div v-show="tableDataA.ShowTable">
      <el-table width="100%" border v-if="tableDataA.hackReset" ref="tablea" :data="tableDataA.pageData" @sort-change="sortchange(table, $event)">
        <el-table-column width="150" label="时间">
          <template slot-scope="scope">
            <span>{{ scope.row.Date.split(' ')[0] }}</span>
          </template>
        </el-table-column>
        <el-table-column width="180" prop="MallName" label="商场名称"></el-table-column>
        <el-table-column width="100" prop="WXCount" :formatter="stateFormat" label="粉丝数"></el-table-column>
        <el-table-column prop="FollowCount" :formatter="stateFormat" label="新增粉丝数"></el-table-column>
        <!-- <el-table-column min-width="150" prop="ParkName" label="车场名称"></el-table-column> -->
        <el-table-column :sortable="true" :formatter="stateFormat" prop="CancelCount" label="取关粉丝数"></el-table-column>
        <el-table-column :sortable="true" :formatter="stateFormat" prop="NetFollowCount" label="净关注用户数"></el-table-column>
        <el-table-column :sortable="true" :formatter="stateFormat" prop="InstallCount" label="激活用户数"></el-table-column>
        <el-table-column :sortable="true" :formatter="stateFormat" prop="RegisterCount" label="注册用户数"></el-table-column>
        <el-table-column :sortable="true" :formatter="stateFormat" prop="CardCount" label="微信会员数"></el-table-column>

        <el-table-column :sortable="true" prop="RegRate" :formatter="formatRate" label="注册率">
          <template slot="header">
            <span>注册率</span>
            <el-tooltip content="注册用户数/激活用户数=注册率" placement="top" effect="light">
              <i class="el-icon-warning-outline" style></i>
            </el-tooltip>
          </template>
          <template slot-scope="scope">
            <div class="cell">{{ formatRate(scope.row, '', scope.row.RegRate) }}</div>
          </template>
        </el-table-column>
        <el-table-column :sortable="true" prop="CardRate" :formatter="formatRate" label="会员转化率">
          <template slot="header">
            <span>会员转化率</span>
            <el-tooltip content="微信会员数/激活用户数=会员转化率" placement="top" effect="light">
              <i class="el-icon-warning-outline" style></i>
            </el-tooltip>
          </template>
          <template slot-scope="scope">
            <div class="cell">{{ formatRate(scope.row, '', scope.row.CardRate) }}</div>
          </template>
        </el-table-column>
        <el-table-column :sortable="true" prop="CardOpenCount" label="新开卡会员数"></el-table-column>
        <el-table-column :sortable="true" prop="CardBindCount" label="绑定卡会员数"></el-table-column>
      </el-table>
      <el-pagination
        layout="total, sizes, prev, pager, next, jumper"
        :total="tableDataA.total"
        :page-sizes="[5, 10, 15, 20]"
        :page-size="tableDataA.pageSize"
        :current-page="tableDataA.pageIndex"
        @current-change="changePage(tableDataA, $event)"
        @size-change="changePageSize(tableDataA, $event)"
      ></el-pagination>
    </div>
  </div>
</template>

<script>
import DataFilter from '@/components/controls/DataFilter'
import { exportdownload } from '@/api/download'
import { allUserList } from '@/api/mall'
import { bitableChangePage, bitableSortFunc, bitablePaginationFunc, bitableSortChange } from '@/utils/bi-table'
import { checkpermissions } from '@/api/permission'
import echarts from 'echarts'
export default {
  name: 'daystable',
  components: { DataFilter },
  data() {
    return {
      permissions: {},
      hackReset: true,
      tableDataA: {
        hackReset: true,
        ShowTable: true,
        Echarts: null,
        EchartsID: 'TemporaryParkingStableEchart',
        EchartsSetting: [
          {
            name: '粉丝数',
            x: 'Date',
            y: 'WXCount',
            color: '',
          },
          {
            name: '新增粉丝数',
            x: 'Date',
            y: 'FollowCount',
            color: '',
          },
          {
            name: '取关粉丝数',
            x: 'Date',
            y: 'CancelCount',
            color: '',
          },
          {
            name: '激活用户数',
            x: 'Date',
            y: 'InstallCount',
            color: '',
          },
          {
            name: '注册用户数',
            x: 'Date',
            y: 'WXCount',
            color: '',
          },
          {
            name: '注册率',
            x: 'Date',
            y: 'RegRate',
            color: '',
          },
          {
            name: '会员转化率',
            x: 'Date',
            y: 'CardRate',
            color: '',
          },
          {
            name: '新开卡会员数',
            x: 'Date',
            y: 'CardOpenCount',
            color: '',
          },
          {
            name: '绑定卡会员数',
            x: 'Date',
            y: 'CardBindCount',
            color: '',
          },
        ],
        pageIndex: 1,
        pageSize: 20,
        total: 0,
        data: [],
        pageData: [],
      },
      filter: {
        MallIDs: [],
        StartDate: this.$moment(new Date())
          .add(-6, 'day')
          .format('YYYY-MM-DD'),
        EndDate: this.$moment(new Date())
          .add(-1, 'day')
          .format('YYYY-MM-DD'),
        DateType: 'day',
      },
    }
  },
  mounted() {
    this.checkPermissions(this.load)
  },
  watch: {
    filter() {
      this.load()
    },
  },
  methods: {
    stateFormat(row, column, cellValue) {
      cellValue += ''
      if (!cellValue.includes('.')) cellValue += '.'
      return cellValue
        .replace(/(\d)(?=(\d{3})+\.)/g, function($0, $1) {
          return $1 + ','
        })
        .replace(/\.$/, '')
    },
    indexMethod(index) {
      return index + 1
    },
    formatRate(row, column, prop) {
      if (prop < 0) {
        return '——'
      } else {
        prop = prop * 100
        return prop.toFixed(2) + '%'
      }
    },
    async load() {
      let res = await allUserList(this.filter)
      this.tableDataA.data = res.d.sort(bitableSortFunc('Date'))
      this.tableDataA.total = res.d.length
      this.hackReset = false
      this.$nextTick(() => {
        this.hackReset = true
      })
      if (!this.tableDataA.ShowTable) {
        this.loadEchart2(this.tableDataA)
      }

      this.changePage(this.tableDataA, 1)
    },
    changeTableShowType(tableData, type) {
      if (type === 'table') {
        tableData.ShowTable = true
      } else {
        tableData.ShowTable = false
      }
      if (!tableData.ShowTable) {
        this.$nextTick(() => {
          this.loadEchart2(tableData)
        })
      }
    },
    changePage(target, page) {
      bitableChangePage(target, page)
    },
    changePageSize(target, pageSize) {
      target.pageSize = pageSize
      this.changePage(target, 1)
    },
    sortFunc(type, asc) {
      bitableSortFunc(type, asc)
    },
    paginationFunc(data, pageIndex, pageSize) {
      bitablePaginationFunc(data, pageIndex, pageSize)
    },
    sortchange(table, event) {
      bitableSortChange(table, event)
    },
    async download() {
      let res = await exportdownload('download/userstatistics', this.filter)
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
          this.$alert('10分钟内已导出过，请在下载中心查看', '提示', {
            confirmButtonText: '下载中心',
            callback: action => {
              if (action == 'confirm') {
                this.$router.push('/baseset/downloadcenter/')
              }
            },
          })
          break
        default:
          this.$message({ message: res.e, type: 'error' })
          break
      }
    },
    echartsOption(data, setting) {
      var option = {
        color: ['#3398db', '#61a0a8', '#c23531', '#d48265', '#91c7ae', '#749f83', '#ca8622', '#bda29a', '#6e7074', '#546570', '#c4ccd3'],
        legend: {
          data: [],
        },
        tooltip: {
          trigger: 'axis',
          axisPointer: {
            // 坐标轴指示器，坐标轴触发有效
            type: 'line', // 默认为直线，可选为：'line' | 'shadow'
          },
        },
        grid: {
          left: '3%',
          right: '4%',
          bottom: '3%',
          containLabel: true,
        },
        xAxis: [
          {
            type: 'category',
            //data: ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'],
            axisTick: {
              alignWithLabel: true,
            },
          },
        ],
        yAxis: [
          {
            type: 'value',
            splitNumber: 4,
          },
        ],
        series: [],
      }
      var barWidth = 60 / setting.length
      setting.forEach(o => {
        option.series.push({
          name: o.name,
          type: 'line',

          //data: this.convertDataA(this.tableDataA.data),
          data: this.convertEchartsData(data, [o.x, o.y]),
          markLine: {
            precision: 100000,
          },
        })
        option.legend.data.push(o.name)
      })
      return option
    },
    loadEchart2(tableData) {
      if (tableData.Echarts === null) {
        tableData.Echarts = echarts.init(document.getElementById(tableData.EchartsID))
      }
      tableData.Echarts.setOption(this.echartsOption(tableData.data, tableData.EchartsSetting))
    },
    loadEchart() {
      if (this.echartTemporaryParkingStable === null) {
        this.echartTemporaryParkingStable = echarts.init(document.getElementById('TemporaryParkingStableEchart'))
      }
      this.echartTemporaryParkingStable.setOption({
        color: ['#3398DB'],
        tooltip: {
          trigger: 'axis',
          axisPointer: {
            // 坐标轴指示器，坐标轴触发有效
            type: 'line', // 默认为直线，可选为：'line' | 'shadow'
          },
        },
        grid: {
          left: '3%',
          right: '4%',
          bottom: '3%',
          containLabel: true,
        },
        xAxis: [
          {
            type: 'category',
            //data: ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'],
            axisTick: {
              alignWithLabel: true,
            },
          },
        ],
        yAxis: [
          {
            type: 'value',
            splitNumber: 4,
          },
        ],
        series: [],
      })
    },
    convertDataA(data) {
      var _data = []
      data.forEach(function(o) {
        _data.push([o.Date, o.FollowCount])
      })
      return _data
    },
    convertEchartsData(data, elements) {
      var _data = []
      data.forEach(o => {
        var _item = []
        elements.forEach(e => {
          _item.push(o[e])
        })
        _data.push(_item)
      })
      return _data
    },
    async checkPermissions(callback) {
      let res = await checkpermissions({
        Permissions: ['WuYueWeChat_Basic'],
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
