<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="90px" >
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="用户ID">
                  <el-input type="number" v-model="searchForm.userId" placeholder="请输入" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="会员卡号">
                  <el-input v-model="searchForm.cardNo" placeholder="请输入" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input v-model="searchForm.mobile" placeholder="请输入" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button  type="primary" plain icon="Search" round @click="getList(1)">查询</el-button>
              <el-button  type="primary" plain icon="RefreshLeft" round @click="resetSearchForm()">重置</el-button>
            </el-form-item>
            <el-form-item label-width="40px">
              <el-button icon="Download"  type="primary" @click="exportExcel()">导出</el-button>
              <el-button icon="Refresh"   type="primary" @click="getList(1)">刷新</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe row-key="uid">
            <el-table-column label="用户ID" width="180" show-overflow-tooltip>
              <template v-slot="scope">
                <el-button type="primary" link @click="toUserDetail(scope.row)">{{ scope.row.userId }}</el-button>
              </template>
            </el-table-column>
            <el-table-column prop="cardNo" min-width="180" label="会员卡号" show-overflow-tooltip></el-table-column>
            <el-table-column prop="mobile" width="150" label="手机号"></el-table-column>
            <el-table-column prop="fundSumCount" label="专用金总数"></el-table-column>
            <el-table-column prop="normalFundSumCount" label="可用专用金总数"></el-table-column>
            <el-table-column width="180" label="钱包总额（元）">
              <template v-slot="scope">
                {{ scope.row.totalAmount }}
                <el-button type="primary" link @click="getAmountTotal(scope.row)"> &#x21bb; </el-button>
              </template>
            </el-table-column>
            <el-table-column width="180" label="钱包余额（元）">
              <template v-slot="scope">
                <el-button type="primary" link @click="getCardList(scope.row)">{{ scope.row.totalOverAmount }}</el-button>
                <el-button type="primary" link @click="getAmountOver(scope.row)"> &#x21bb; </el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination v-show="table.total > 0" :total="table.total" :page.sync="table.pageIndex" :limit.sync="table.pageSize" @pagination="paginationFunc" />
        </div>

        <!-- 用户专用金信息 -->
        <el-dialog align-center title="专用金" v-model="visible" width="40%">
          <el-table :data="cardList" ref="multipleTable" style="height: 500px">
            <el-table-column prop="templateName" label="专用金名称" width="180"></el-table-column>
            <el-table-column prop="accountNo" label="专用金账号" width="180"></el-table-column>
            <el-table-column prop="overAmount" label="余额"></el-table-column>
          </el-table>
          <div style="text-align: right; margin: 0">
            <el-button  text @click="visible = false">关闭</el-button>
          </div>
        </el-dialog>
      </div>
    </div>
  </div>
</template>

<script>
import { Search } from '@element-plus/icons-vue'
import Pagination from '@/components/Pagination/index.vue' // Secondary package based on el-pagination
import { getUserWalletListAPI, getAmountAPI, getDetailListAPI, downloadUserWalletListAPI } from '@/api/alipayFund'
export default {
  components: { Pagination },
  data() {
    return {
      searchForm: {
        mallId: 0,
        userId: '',
        cardNo: '',
        mobile: '',
        pageIndex: 1,
        pageSize: 10,
      },
      formData: {}, //表单数据
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true,
      },
      formRules: {
        ID: [{ required: true, message: '必填', trigger: 'change' }],
        ExpNo: [{ required: true, message: '必填', trigger: 'blur' }],
      },
      visible: false,
      tableData: [],
      cardList: [],
      mallID: 0,
      groupId:0,
      iconSearch: Search,
    }
  },
  created() {},
  mounted() {
    this.mallID = this.$route.query.mallID
    this.groupId = this.$route.query.mgroupID
    this.searchForm.mallId = this.mallID
    this.searchForm.groupId = this.groupId
    this.getList(1)
  },
  methods: {
    searchFuc() {
      this.table.pageIndex = 1
      this.table.listLoading = true
      this.getList()
    },
    async getList(pageIndex = 1) {
      this.searchForm.pageIndex = pageIndex
      this.table.listLoading = true
      let res = await getUserWalletListAPI({ ...this.searchForm, mallId: this.mallID,groupId:this.groupId })

      if (res?.bizCode === 1) {
        this.tableData = res?.data.data
        this.table.pageIndex = pageIndex
        this.table.pageSize = res?.data.pageSize
        this.table.total = res?.data.totalCount
      }
      this.table.listLoading = false
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page
      this.table.pageSize = e.limit
      this.table.listLoading = true
      this.searchForm.pageSize = e.limit
      this.getList(this.table.pageIndex)
    },
    async getAmountTotal(row) {
      let res = await getAmountAPI({
        id: row.id,
        mallID: this.mallID,
        groupId:this.groupId,
      })
      if (res?.bizCode === 1) {
        row.totalAmount = res?.data.totalAmount
      }
    },
    async getAmountOver(row) {
      let res = await getAmountAPI({
        id: row.id,
        mallID: this.mallID,
        groupId:this.groupId,
      })
      if (res?.bizCode === 1) {
        row.totalOverAmount = res?.data.totalOverAmount
      }
    },
    async getCardList(row) {
      this.cardList = []
      let res = await getDetailListAPI({
        id: row.id,
        mallID: this.mallID,
        groupId:this.groupId,
      })

      if (res?.bizCode === 1) {
        this.cardList = res?.data
      }
      this.visible = true
    },
    resetSearchForm() {
      this.searchForm.userId = ''
      this.searchForm.cardNo = ''
      this.searchForm.mobile = ''
    },
    toUserDetail(row) {
      const url = `${config.user}userid=${row.userId}&mallid=${row.mallId}&groupID=5`
      window.open(url)
      console.log('跳转到会员详情')
    },
    async exportExcel() {
      this.$confirm('请等待一段时间去下载中心下载', '导出提示', {
        confirmButtonText: '去下载',
        cancelButtonText: '取消',
      })
        .then(() => {
          // 跳转到下载中心
          var url = `${config.local}/a/home/export/list?mgroupID=${groupId.value}`
          window.open(url)
          console.log('跳转到下载中心')
        })
        .catch(() => {})
      let res = await downloadUserWalletListAPI({
        ...this.searchForm,
        mallID: this.mallID,
        groupId:this.groupId,
      })
    },
  },
}
</script>
<style>
.dialogTable.el-table--fit {
  border: none;
}
</style>
