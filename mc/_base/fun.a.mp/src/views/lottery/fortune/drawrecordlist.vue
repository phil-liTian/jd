<template>
  <div class="app-container">
    <div class="pg-box">
      <el-form ref="form" label-width="140px">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="活动名称">
              <el-input v-model="searchData.LotteryName" placeholder="活动名称"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="开奖时间">
              <el-date-picker v-model="searchData.DateTime" type="daterange" range-separator="至" style="width:100%" value-format="yyyy-MM-dd"></el-date-picker>
            </el-form-item>
          </el-col>

          <el-col :span="8">
            <el-form-item label="手机号">
              <el-input v-model="searchData.UserMobile" placeholder="手机号"></el-input>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="活动状态">
              <el-select v-model="searchData.LotteryStatus" clearable placeholder="请选择">
                <el-option :value="1" label="未开奖"></el-option>
                <el-option :value="2" label="未中奖"></el-option>
                <el-option :value="3" label="已中奖"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="参与时间">
              <el-date-picker
                v-model="searchData.CreateDateTime"
                type="daterange"
                range-separator="至"
                style="width:100%"
                value-format="yyyy-MM-dd"
              ></el-date-picker>
            </el-form-item>
          </el-col>
        </el-row>

        <el-form-item>
          <el-button type="primary" @click="searchFuc" icon="el-icon-search">搜索</el-button>
        </el-form-item>
      </el-form>
      <div>
        <el-button type="primary" class="table-top-btn mg-b-10" @click="exportFuc">导出记录</el-button>
        <el-table v-loading="table.listLoading" :data="table.pageData" ref="multipleTable" border style="width: 99%">
          <!-- <el-table-column label="序号" width="60" prop="ID">
          </el-table-column>-->
          <el-table-column prop="LotteryID" label="活动ID" width="80"></el-table-column>
          <el-table-column prop="LotteryName" label="活动名称" width="140"></el-table-column>
          <el-table-column prop="CreateTime" label="参与时间" width="140"></el-table-column>

          <!-- <el-table-column prop="OrderID" label="订单编号" min-width="80"></el-table-column> -->
          <el-table-column prop="LotteryType" label="活动类型" min-width="80">
            <template slot-scope="scope">{{ convertLotteryType(scope.row.LotteryType) }}</template>
          </el-table-column>
          <el-table-column prop="LotteryStatus" label="中奖状态" min-width="80">
            <template slot-scope="scope">{{ convertLotteryStatus(scope.row.LotteryStatus) }}</template>
          </el-table-column>
          <el-table-column prop="UserID" label="用户ID" min-width="80"></el-table-column>
          <el-table-column prop="UserName" label="用户名称" min-width="140"></el-table-column>
          <el-table-column prop="UserMobile" label="用户手机号" min-width="140"></el-table-column>
          <el-table-column prop="PrizeTime" label="开奖时间" min-width="80"></el-table-column>
        </el-table>

        <pagination v-show="table.total > 0" :total="table.total" :page.sync="table.pageIndex" :limit.sync="table.pageSize" @pagination="paginationFunc" />
      </div>
    </div>
    <el-dialog title="提示" :visible.sync="dialogVisible" width="600px" :close-on-click-modal="false">
      {{ this.dialogText }}
      <span slot="footer" class="dialog-footer">
        <el-button type="primary" @click="openDownLoadPage" size="small">查看下载列表</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import config from "@/utils/config";
import Pagination from '@/components/Pagination' // Secondary package based on el-pagination
import { getDrawRecordList, exportDrawRecord } from '@/api/lottery/fortune'

export default {
  components: { Pagination },
  data() {
    return {
      searchData: { MallID: this.$route.query.mallID, LotteryType: 1 },
      formData: {}, //表单数据
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      formRules: {
        Content: [{ required: true, message: '请输入内容', trigger: 'blur' }],
      },
      dialogVisible: false,
      dialogText:'请等待一段时间后去下载页面下载'
    }
  },
  created() {
    this.getList()
  },
  mounted() {},
  methods: {
    openDownLoadPage() {
      window.open('https://'+config.mpHost+'/Export/ExportExcelList?mallId=' + this.$route.query.mallID+"&groupID=6")
    },
    convertLotteryType(state) {
      switch (state) {
        case 1:
          return '幸运抽奖'
        case 2:
          return '口红机'
        case 3:
          return '砸金蛋'
        case 4:
          return '扭蛋机'
        case 5:
          return '大转盘'
        case 6:
          return '盲盒'
        default:
          return '未知'
      }
    },
    convertLotteryStatus(state) {
      switch (state) {
        case 1:
          return '未开奖'
        case 2:
          return '未中奖'
        case 3:
          return '已中奖'
      }
    },
    exportFuc() {
      this.Export()
    },
    searchFuc() {
      this.table.pageIndex = 1
      this.table.listLoading = true
      this.getList()
    },
    async getList() {
      if (this.searchData.DateTime) {
        this.searchData.PrizeStartTime = this.searchData.DateTime[0]
        this.searchData.PrizeEndTime = this.searchData.DateTime[1]
      } else {
        this.searchData.PrizeStartTime = null
        this.searchData.PrizeEndTime = null
      }
      if (this.searchData.CreateDateTime) {
        this.searchData.CreateStartTime = this.searchData.CreateDateTime[0]
        this.searchData.CreateEndTime = this.searchData.CreateDateTime[1]
      } else {
        this.searchData.CreateStartTime = null
        this.searchData.CreateEndTime = null
      }

      this.searchData.pageIndex = this.table.pageIndex
      this.searchData.pageSize = this.table.pageSize
      let res = await getDrawRecordList(this.searchData)
      if (res.d) {
        this.table.pageData = res.d.DataList
        this.table.total = res.d.TotalCount
      } else {
        this.table.pageData = []
        this.table.total = 0
      }

      this.table.listLoading = false
    },
    async Export() {
      if (this.searchData.DateTime) {
        this.searchData.PrizeStartTime = this.searchData.DateTime[0]
        this.searchData.PrizeEndTime = this.searchData.DateTime[1]
      } else {
        this.searchData.PrizeStartTime = null
        this.searchData.PrizeEndTime = null
      }
      if (this.searchData.CreateDateTime) {
        this.searchData.CreateStartTime = this.searchData.CreateDateTime[0]
        this.searchData.CreateEndTime = this.searchData.CreateDateTime[1]
      } else {
        this.searchData.CreateStartTime = null
        this.searchData.CreateEndTime = null
      }

      this.searchData.pageIndex = this.table.pageIndex
      this.searchData.pageSize = this.table.pageSize
      let res = await exportDrawRecord(this.searchData)
      this.dialogText = res.e
      this.dialogVisible = true
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page
      this.table.pageSize = e.limit
      this.table.listLoading = true
      this.getList()
    },
  },
}
</script>
<style scoped>
</style>