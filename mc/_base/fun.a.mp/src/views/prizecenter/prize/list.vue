<template>
<div class="app-container">
    <!-- title -->
    <div class="pg-tit-bar">
      <h1>奖品列表</h1>
      <div class="act">
      </div>
    </div>
    <!-- 容器 -->
    <div class="pg-box">
      <el-form ref="form" label-width="140px">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="创建时间">
              <el-date-picker
                v-model="searchData.DateTime"
                type="daterange"
                range-separator="至"
                style="width:100%"
                value-format="yyyy-MM-dd"
              ></el-date-picker>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="商品名称">
              <el-input v-model="searchData.Name" placeholder="商品名称"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="商品编号">
              <el-input v-model="searchData.Code" placeholder="商品编号"></el-input>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="类别">
              <el-select v-model="searchData.IsIncrease" clearable placeholder="请选择">
                <el-option :value="1" label="实物"></el-option>
                <el-option :value="2" v-if="isShowVPrize == true" label="虚拟商品"></el-option>
                <el-option :value="3" label="券"></el-option>
                <el-option :value="4" label="积分"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="操作人">
              <el-input v-model="searchData.Updator" placeholder="操作人账号"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="活动名称">
              <el-input v-model="searchData.LotteryName" placeholder="活动名称"></el-input>
            </el-form-item>
          </el-col>
        </el-row>

        <el-form-item>
          <el-button type="primary" @click="searchFuc" icon="el-icon-search">搜索</el-button>
        </el-form-item>
      </el-form>
      <div>
        <el-button v-if="checkPermission('Prize_Add')" type="primary" @click="addDialog" class="table-top-btn mg-b-10" icon="el-icon-plus">添加</el-button>
        <!-- <el-button @click="test" class="table-top-btn" icon="el-icon-plus">弹框</el-button> -->
        <Prize ref="prizeRef" @rowSelected="rowSelected($event)"></Prize>
        <el-table
          v-loading="table.listLoading"
          :data="table.pageData"
          ref="multipleTable"
          border
          style="width: 99%"
        >
          <el-table-column label="序号" width="60" prop="ID">
            <!-- <template slot-scope="scope">{{scope.$index+1}}</template> -->
          </el-table-column>
          <el-table-column prop="CreateTime" label="创建时间" width="140"></el-table-column>
          <el-table-column prop="Name" label="奖品名称" min-width="140"></el-table-column>
          <el-table-column prop="Code" label="奖品编号" min-width="80"></el-table-column>
          <el-table-column prop="PrizeType" label="类别" min-width="140">
            <template slot-scope="scope">{{convertPrizeType(scope.row.PrizeType)}}</template>
          </el-table-column>
          <!-- <el-table-column prop="ChangeCount" label="数量" min-width="80"></el-table-column>
          <el-table-column prop="StockCount" label="库存" min-width="100"></el-table-column>-->
          <el-table-column prop="Updator" label="操作人" min-width="140"></el-table-column>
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
  </div>
</template>

<script>
import Pagination from '@/components/Pagination'
import Prize from '@/components/Prize'

import { addApi, getPageListApi } from '@/api/prizecenter/prize'

export default {
  components: { Pagination, Prize},
  props:{
    isShowVPrize: {
      type: Boolean,
      default: process.env.VUE_APP_ISSHOW_VPRIZE=='1',
    },    
  },
  data() {
    return {
      searchData: { mallID: 10008 },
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
      dialogVisible1: false,
    }
  },
  created() {
    this.getList()
  },
  mounted() {},
  methods: {
    rowSelected(e) {
    },
    test() {
      this.$refs.prizeRef.showDialog()
    },
    addDialog() {
      this.$router.push({name:"prizeAdd",query:{mallID:this.$store.getters.mallInfo.MallID}})
    },
    convertPrizeType(state) {

      
      switch (state) {
        case 1:
          return '实物'
        case 2:
          return '虚拟商品'
        case 3:
          return '券'
        default:
          return '积分'
      }
    },
    searchFuc() {
      this.table.pageIndex =1
      this.table.listLoading = true
      this.getList()
    },
    async getList() {
      if (this.searchData.DateTime) {
        this.searchData.CreateStartTime = this.searchData.DateTime[0]
        this.searchData.CreateEndTime = this.searchData.DateTime[1]
      } else {
        this.searchData.CreateStartTime = ''
        this.searchData.CreateEndTime = ''
      }
      this.searchData.pageIndex = this.table.pageIndex
      this.searchData.pageSize = this.table.pageSize
      this.getTableData(this.searchData)
    },
    async getTableData(data) {
      let res = await getPageListApi(data)
      if (res.d) {
        this.table.pageData =res.d.DataList
        this.table.total =res.d.TotalCount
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