<template>
  <div class="app-container">
    <!-- title -->
    <div class="pg-box">
      <el-form ref="form" label-width="140px">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="参与时间">
              <el-date-picker
                v-model="searchData.DateTime"
                type="daterange"
                range-separator="至"
                style="width:100%"
                value-format="yyyy-MM-dd"
              ></el-date-picker>
            </el-form-item>
          </el-col>
          <!-- <el-col :span="8">
            <el-form-item label="活动ID">
              <el-input v-model="searchData.LotteryID" oninput="value=value.replace(/[^\d]/g,'')" placeholder="活动ID"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="活动名称">
              <el-input v-model="searchData.LotteryName" placeholder="活动名称"></el-input>
            </el-form-item>
          </el-col> -->
          <el-col :span="8">
           <el-form-item label="活动">
              <el-select v-model="searchData.LotteryID" placeholder="请输入活动名称或活动ID" filterable :filter-method="lotterySearch" clearable style="width: 100%">
                <el-option
                  v-for="item in searchLotterys"
                  :key="item.Code"
                  :label="item.Code+'_'+item.Name"
                  :value="item.Code"
                ></el-option> </el-select
            ></el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="中奖状态">
              <el-select
                v-model="searchData.WinStatus"
                style="width:100%"
                clearable
                placeholder="请选择"
              >
                <el-option :value="0" label="未中奖"></el-option>
                <el-option :value="1" label="已中奖"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          
          <el-col :span="8">
            <el-form-item label="用户ID">
              <el-input v-model="searchData.UserID" oninput="value=value.replace(/[^\d]/g,'')" placeholder="用户ID"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="用户名称">
              <el-input v-model="searchData.UserName" placeholder="用户名称"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="用户手机号">
              <el-input v-model="searchData.Mobile" placeholder="手机号"></el-input>
            </el-form-item>
          </el-col>
        </el-row>      

        <el-form-item>
          <el-button type="primary" @click="searchFuc" icon="el-icon-search">搜索</el-button>
          <el-button type="primary" @click="clear" icon="el-icon-clear">重置</el-button>
        </el-form-item>
      </el-form>
      <div>
        <el-button type="primary" class="table-top-btn mg-b-10" @click="exportFuc">导出记录</el-button>
        <el-table
          v-loading="table.listLoading"
          :data="table.pageData"
          ref="multipleTable"
          border
          style="width: 99%"
        >
          <el-table-column prop="LotteryID" label="活动ID" width="80"></el-table-column>
          <el-table-column prop="LotteryName" label="活动名称" width="140"></el-table-column>
           <el-table-column prop="CreateTime" label="参与时间" min-width="90"></el-table-column>
          <el-table-column prop="WinStatus" label="中奖状态" min-width="80">
            <template slot-scope="scope">{{convertWinStatus(scope.row.WinStatus)}}</template>
          </el-table-column>
          <el-table-column prop="UserID" label="用户ID" min-width="80"></el-table-column>
          <el-table-column prop="UserName" label="用户名称" min-width="80"></el-table-column>
          <el-table-column prop="Mobile" label="用户手机号" min-width="80"></el-table-column>
          <el-table-column prop="OptionName" label="选项" min-width="80"></el-table-column>
        </el-table>

        <pagination
          v-show="table.total > 0"
          :total="table.total"
          :page.sync="table.pageIndex"
          :limit.sync="table.pageSize"
          @pagination="paginationFunc"
        />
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
import { getDrawRecordPageList,exportDrawRecordList,getAllLotteryGuess } from '@/api/lottery/guess'

export default {
  components: { Pagination },
  data() {
    return {
      searchData: { MallID: this.$route.query.mallID, LotteryType: 20 },
      formData: {}, //表单数据
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      searchLotterys: [],
      formRules: {
        Content: [{ required: true, message: '请输入内容', trigger: 'blur' }],
      },
      dialogVisible: false,
      dialogText:'请等待一段时间后去下载页面下载'
    }
  },
  created() {
    if(this.$route.query.lotteryID){
      this.searchData.LotteryID =this.$route.query.lotteryID
    }
    this.initSearchLotterys();
    this.getList()
  },
  mounted() {},
  methods: {
    openDownLoadPage() {
      window.open('https://'+config.mpHost+'/Export/ExportExcelList?mallId=' + this.$route.query.mallID+"&groupID=6")
    },
     exportFuc() {
      this.Export()
    },
    async Export() {
      if (this.searchData.DateTime) {
        this.searchData.JoinStartTime = this.searchData.DateTime[0]
        this.searchData.JoinEndTime = this.searchData.DateTime[1]
      } else {
        this.searchData.JoinStartTime = null
        this.searchData.JoinEndTime = null
      }

      this.searchData.pageIndex = this.table.pageIndex
      this.searchData.pageSize = this.table.pageSize
      let res = await exportDrawRecordList(this.searchData)
      this.dialogText = res.e
      this.dialogVisible = true
    },
        async lotterySearch(val){
       let req ={};
       if(val){
         req.Keyword = val;
       }
       if (this.$route.query.mallID) {
      req.mallID = this.$route.query.mallID;
    }
      let res = await getAllLotteryGuess(req);
      if (res.d) {
        this.searchLotterys = res.d;
      }
    },
    async initSearchLotterys() {
      let req={};
      if(this.$route.query.mallID){
        req.mallID = this.$route.query.mallID
      }
      let res = await getAllLotteryGuess(req);
      if (res.d) {
        this.searchLotterys = res.d;
      }
    },
    async getPassRecord(id) {
      this.$router.push({ name: 'PassRecordList', query: { drawrecordID: id, mallID: this.$route.query.mallID } })
    },
    convertWinStatus(state) {
      switch (state) {
        case 1:
          return '已中奖'
        default:
          return '未中奖'
      }
    },
    searchFuc() {
      this.table.pageIndex = 1
      this.table.listLoading = true
      this.getList()
    },
    clear(){
      this.searchData.DateTime=null
      this.searchData.LotteryID=""
      this.searchData.LotteryName=""
      this.searchData.WinStatus=null
      this.searchData.UserID=null
      this.searchData.UserName=""
      this.searchData.Mobile=""
      this.searchData = Object.assign({}, this.searchData)
    },
    async getList() {
      if (this.searchData.DateTime) {
        this.searchData.JoinStartTime = this.searchData.DateTime[0]
        this.searchData.JoinEndTime = this.searchData.DateTime[1]
      } else {
        this.searchData.JoinStartTime = null
        this.searchData.JoinEndTime = null
      }

      this.searchData.pageIndex = this.table.pageIndex
      this.searchData.pageSize = this.table.pageSize
      let res = await getDrawRecordPageList(this.searchData)
      if (res.d) {
        this.table.pageData = res.d.DataList
        this.table.total = res.d.TotalCount
      } else {
        this.table.pageData = []
        this.table.total = 0
      }

      this.table.listLoading = false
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