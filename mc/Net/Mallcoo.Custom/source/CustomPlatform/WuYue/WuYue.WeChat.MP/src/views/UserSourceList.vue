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
           <i
              @click="changeTableShowType(tableDataA,'chart')"
              class="iconbtn icon-chart-bar"
              :class="tableDataA.ShowTable?'':'active'"
            ></i>
            <i
              @click="changeTableShowType(tableDataA,'table')"
              class="iconbtn icon-table"
              :class="tableDataA.ShowTable?'active':''"
            ></i>
          <i
            v-if="permissions.WuYueWeChat_Basic"
            class="iconbtn icon-download"
            @click="download"
          ></i>
        </div>
      </el-col>
 
    </el-row>
    
     <div v-show="tableDataA.ShowTable">
    <el-table
      border
     v-if="tableDataA.hackReset" ref="tablea" :data="tableDataA.pageData"
      @sort-change="sortchange(tableDataA,$event)"
    >
    <el-table-column width="150"  label="时间">
      <template slot-scope="scope">
            <span>{{ (scope.row.Date).split(' ')[0]}}</span>
        </template>
    </el-table-column>
     <el-table-column width="180" prop="MallName" label="商场名称"></el-table-column>
      <el-table-column width="120" prop="DirectAttention" :formatter="stateFormat"  label="直接关注公众号"></el-table-column>
      <el-table-column width="120" prop="QRCode" :formatter="stateFormat" label="固定带参二维码"></el-table-column>
     <el-table-column   :sortable="true" prop="AroundShake" :formatter="stateFormat" label="周边摇一摇"></el-table-column>
      <el-table-column   :sortable="true" prop="OneClickInternet" :formatter="stateFormat" label="一键上网"></el-table-column>
      <el-table-column   :sortable="true" prop="SharingAttention" :formatter="stateFormat" label="分享关注"></el-table-column>
      <el-table-column   :sortable="true" prop="CashBonus" :formatter="stateFormat" label="现金红包"></el-table-column>
      <el-table-column   :sortable="true" prop="AccumulatePoints" :formatter="stateFormat" label="扫码积分"></el-table-column>
    </el-table>
    <el-pagination
      layout="total, sizes, prev, pager, next, jumper"
      :total="tableDataA.total"
      :page-sizes="[5, 10, 15, 20]"
      :page-size="tableDataA.pageSize"
      :current-page="tableDataA.pageIndex"
      @current-change="changePage(tableDataA,$event)"
      @size-change="changePageSize(tableDataA,$event)"
    ></el-pagination>
  </div>
   <div v-show="!tableDataA.ShowTable" id="TemporaryParkingStableEchart" style="height:800px;">
    </div>
  </div>
</template>


<script>
import DataFilter from '@/components/controls/DataFilter'
import { exportdownload } from '@/api/download'
import { allSourceChannelList } from '@/api/mall'
import { bitableChangePage, bitableSortFunc, bitablePaginationFunc, bitableSortChange } from '@/utils/bi-table'
import { checkpermissions } from '@/api/permission'
import echarts from 'echarts'
export default {
  name: "daystable",
  components: { DataFilter },
   props: {
   PieInfo: {
      type: Object,
     
    }},
  data() {
    return {
      permissions: {},
      hackReset: true,
   
     tableDataA: {
        hackReset: true,
        ShowTable: true,
        Echarts: null,
        EchartsID: "TemporaryParkingStableEchart",
        EchartsSetting: [
          {
            name: "直接关注公众号",
            x: "Date",
            y: "DirectAttention",
            color: "",
          },
          {
            name: "固定带参二维码",
            x: "Date",
            y: "QRCode",
            color: "",
          },
           {
            name: "周边摇一摇",
            x: "Date",
            y: "AroundShake",
            color: "",
          },
           {
            name: "一键上网",
            x: "Date",
            y: "OneClickInternet",
            color: "",
          },
           {
            name: "分享关注",
            x: "Date",
            y: "SharingAttention",
            color: "",
          },
           {
            name: "现金红包",
            x: "Date",
            y: "CashBonus",
            color: "",
          },
          {
            name: "扫码积分",
            x: "Date",
            y: "AccumulatePoints",
            color: "",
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
        StartDate: this.$moment(new Date()).add(-6, "day").format("YYYY-MM-DD"),
        EndDate: this.$moment(new Date()).add(-1, "day").format("YYYY-MM-DD"),
        DateType: "day",
      },
    }
  },
  mounted() {
    this.checkPermissions(this.load);
  },
  watch: {
    filter() {
      this.load();
    },
  },
  methods: {
    stateFormat(row, column, cellValue) {
			cellValue += '';
			if (!cellValue.includes('.')) cellValue += '.';
			return cellValue.replace(/(\d)(?=(\d{3})+\.)/g, function ($0, $1) {
				return $1 + ',';
			}).replace(/\.$/, '');
		},
    indexMethod(index){
      return index+1;
    },
    formatRate(row, column, prop) {
      if (prop < 0) {
        return "——"
      } else {
        return prop + "%"
      }
    },
    async load() {
      let res = await allSourceChannelList(this.filter)
      this.tableDataA.data = res.d.sort(bitableSortFunc("Date"));
      this.tableDataA.total = res.d.length;
      this.hackReset = false
      this.$nextTick(() => {
        this.hackReset = true
      })
       if (!this.tableDataA.ShowTable) {
         this.loadEchart2(this.tableDataA);
      }
     
      this.changePage(this.tableDataA, 1);
    },
      changeTableShowType(tableData, type) {
      if (type === "table") {
        tableData.ShowTable = true;
      } else {
        tableData.ShowTable = false;
      }
      if (!tableData.ShowTable) {
        this.$nextTick(() => {
          this.loadEchart2(tableData);
        });
      }
    },
    changePage(target, page) {
      bitableChangePage(target, page);
    },
    changePageSize(target, pageSize) {
      target.pageSize = pageSize;
      this.changePage(target, 1);
    },
    sortFunc(type, asc) {
      bitableSortFunc(type, asc);
    },
    paginationFunc(data, pageIndex, pageSize) {
      bitablePaginationFunc(data, pageIndex, pageSize);
    },
    sortchange(table, event) {
      bitableSortChange(table, event);
    },
    async download() {
      let res = await exportdownload("download/usersourcestatistics", this.filter);
      switch (res.m) {
        case 1:
          this.$alert('下载任务创建成功，稍后请在下载中心查看', '提示', {
            confirmButtonText: '下载中心',
            callback: action => {
              if (action == "confirm") {
                this.$router.push("/baseset/downloadcenter/")
              }
            }
          });
          break;
        case 2:
          this.$alert('10分钟内已导出过，请在下载中心查看', '提示', {
            confirmButtonText: '下载中心',
            callback: action => {
              if (action == "confirm") {
                this.$router.push("/baseset/downloadcenter/")
              }
            }
          });
          break;
        default:
          this.$message({ message: res.e, type: 'error' });
          break;
      }
    },
     echartsOption(data, setting) {
     
      var option = {
        color: ['#3398db', '#61a0a8', '#c23531', '#d48265', '#91c7ae', '#749f83', '#ca8622', '#bda29a', '#6e7074', '#546570', '#c4ccd3'],
        legend: {
          data: []
        },
        tooltip: {
          trigger: 'axis',
          axisPointer: {            // 坐标轴指示器，坐标轴触发有效
            type: 'line'        // 默认为直线，可选为：'line' | 'shadow'
          }
        },
        grid: {
          left: '3%',
          right: '4%',
          bottom: '3%',
          top:'35%',
          containLabel: true
        },
        xAxis: [
          {
            type: 'category',
            //data: ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'],
            axisTick: {
              alignWithLabel: true
            },
          }
        ],
        yAxis: [
          {
            type: 'value',
            splitNumber: 4
          }
        ],
        series: [
         {
          tooltip:{
              trigger: 'item',
              formatter: "{a} <br/>{b} : {c} ({d}%)"
          },
            name: '来源分布',
            type: 'pie',
            radius : '25%',
            center: ['50%', '21%'],
            data: this.convertDataA(data),
           //data: [{name:'直接关注公众号',value:1},{name:'b',value:2,}],
            itemStyle: {
                emphasis: {
                    shadowBlur: 10,
                    shadowOffsetX: 0,
                    shadowColor: 'rgba(0, 0, 0, 0.5)'
                }
            }
        }
        ]
      }
      var barWidth = 60 / setting.length;
      setting.forEach(o => {
         console.log("yy0"+ this.convertEchartsData(data, [o.x, o.y]));
        option.series.push({
          name: o.name,
          type: 'line',
      
          //data: this.convertDataA(this.tableDataA.data),
          data: this.convertEchartsData(data, [o.x, o.y]),
          markLine: {
            precision: 100000
          }
        });
        option.legend.data.push(o.name);
      });
      return option;
    },
    loadEchart2(tableData) {
      if (tableData.Echarts === null) {
        tableData.Echarts = echarts.init(document.getElementById(tableData.EchartsID));
      }
      tableData.Echarts.setOption(this.echartsOption(tableData.data, tableData.EchartsSetting));
    },
    loadEchart() {
      if (this.echartTemporaryParkingStable === null) {
        this.echartTemporaryParkingStable = echarts.init(document.getElementById('TemporaryParkingStableEchart'));
      }
      this.echartTemporaryParkingStable.setOption({
        color: ['#3398DB'],
        tooltip: {
          trigger: 'axis',
          axisPointer: {            // 坐标轴指示器，坐标轴触发有效
            type: 'line'        // 默认为直线，可选为：'line' | 'shadow'
          }
        },
        grid: {
          left: '3%',
          right: '4%',
          bottom: '3%',
          containLabel: true
        },
        xAxis: [
          {
            type: 'category',
            //data: ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'],
            axisTick: {
              alignWithLabel: true
            },
          }
        ],
        yAxis: [
          {
            type: 'value',
            splitNumber: 4
          }
        ],
        series: [
        ]
      });
    },
    convertDataA(data) {
     
  var DirectAttention=0;
  var QRCode=0;
  var AroundShake=0;
  var OneClickInternet=0;
   var  SharingAttention=0;
   var CashBonus=0;
  var  AccumulatePoints=0;
var _data=[];
      data.forEach(function (o) {
        DirectAttention+=o.DirectAttention;
       QRCode+= o.QRCode;
       AroundShake+=AroundShake;
       OneClickInternet+=OneClickInternet;
       SharingAttention+=SharingAttention;
      })
     
      _data= [{name:'直接关注公众号',value:DirectAttention},{name:'固定带参二维码',value:QRCode},{name:'周边摇一摇',value:AroundShake},{name:'一键上网',value:OneClickInternet},{name:'分享关注',value:SharingAttention},{name:'现金红包',value:CashBonus},{name:'扫码积分',value:AccumulatePoints}];
     
      return _data;
    },
    convertEchartsData(data, elements) {
      var _data = [];
      data.forEach(o => {
        var _item = [];
        elements.forEach(e => {
          _item.push(o[e]);
        })
        _data.push(_item);
      });
     
      return _data;
    },
    async checkPermissions(callback) {
      let res = await checkpermissions(
        {
          Permissions: [
            "WuYueWeChat_Basic"
          ]
        });
      this.permissions = res.d;
      var ispass = false;
      Object.keys(this.permissions).forEach(element => {
        if (this.permissions[element] === true) {
          callback();
          ispass = true;
          return;
        }
      });
      if (ispass === false) {
        this.$message({ message: '没有权限', type: 'error' });
      }
    },
  }
}
</script>

