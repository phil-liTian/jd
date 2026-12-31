<template>
  <div class="app-container">
       <div class="pg-tit-bar">
      <h1>{{ this.$route.meta.title }}</h1>
    </div>
    <div class="pg-box">
      <el-form ref="form" label-width="140px">
           <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="规则ID">
              <el-input v-model="searchData.PlanID" oninput="value=value.replace(/[^\d]/g,'')" placeholder="规则ID"></el-input>
            </el-form-item>
          </el-col>

          <el-col :span="8">
            <el-form-item label="规则名称">
              <el-input v-model="searchData.PlanName" placeholder="规则名称"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
           <el-form-item label="记录时间">
              <el-date-picker v-model="searchData.DateTime" type="daterange" range-separator="至" style="width:100%" value-format="yyyy-MM-dd"></el-date-picker>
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
            <el-form-item label="用户手机号">
              <el-input v-model="searchData.Mobile" placeholder="用户手机号"></el-input>
            </el-form-item>
          </el-col>
        </el-row>

        <el-form-item>
          <el-button type="primary" @click="searchFuc" icon="el-icon-search">搜索</el-button>
          <el-button type="primary" @click="clear" icon="el-icon-clear">重置</el-button>
        </el-form-item>
      </el-form>
      <div>
        <el-table v-loading="table.listLoading" :data="table.pageData" ref="multipleTable" border style="width: 99%">
          <!-- <el-table-column prop="MallID" label="商场ID" min-width="80"></el-table-column>
          <el-table-column prop="MallName" label="商场名称" min-width="120"></el-table-column> -->
          <el-table-column prop="PlanID" label="规则ID" min-width="80"></el-table-column>
          <el-table-column prop="PlanName" label="规则名称" min-width="140"></el-table-column>
          <el-table-column prop="UserID" label="用户ID" min-width="80"></el-table-column>
          <el-table-column prop="Mobile" label="用户手机号" min-width="100"></el-table-column>
          <el-table-column prop="CreateTime" label="记录时间" min-width="130"></el-table-column>
        </el-table>
        <pagination v-show="table.total > 0" :total="table.total" :page.sync="table.pageIndex" :limit.sync="table.pageSize" @pagination="paginationFunc" />
      </div>
  </div>
  </div>
</template>

<script>
import Pagination from '@/components/Pagination' // Secondary package based on el-pagination

import { GetRuleEngineList } from '@/api/lottery/ims'

export default {
  components: { Pagination },
  data() {
    return {
      searchData: {
      },
      formData: {}, //表单数据
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
    }
  },
  created() {
   this.getList()
  },
  mounted() {
  },
  methods: {
    searchFuc() {
      this.table.pageIndex = 1
      this.table.listLoading = true
      this.getList()
    },
    clear() {
      this.searchData.DateTime = null
      this.searchData.PlanID = ''
      this.searchData.PlanName = ''
      this.searchData.UserID = ''
      this.searchData.Mobile = ''
      this.searchData = Object.assign({}, this.searchData)
    },
    async getList() {
      if (this.searchData.DateTime) {
        this.searchData.RecordStartTime = this.searchData.DateTime[0]
        this.searchData.RecordEndTime = this.searchData.DateTime[1]
      } else {
        this.searchData.RecordStartTime = ''
        this.searchData.RecordEndTime = ''
      }
      this.searchData.pageIndex = this.table.pageIndex
      this.searchData.pageSize = this.table.pageSize
      this.getTableData(this.searchData)
    },
    async getTableData(data) {
      let res = await GetRuleEngineList(data)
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