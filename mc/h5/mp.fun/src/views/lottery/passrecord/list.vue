<template>
  <div class="app-container">
    <div class="pg-tit-bar">
      <h1>{{this.$route.meta.title}}</h1>
      <div class="act"></div>
    </div>
    <div class="pg-box">
      <el-form ref="form" label-width="140px">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="用户ID">
              <el-input
                v-model="searchData.userID"
                placeholder="用户ID"
                oninput="value=value.replace(/[^\d]/g,'')"
              ></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="用户昵称">
              <el-input v-model="searchData.userName" placeholder="用户昵称"></el-input>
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
            <el-form-item label="第几关">
              <el-input
                v-model="searchData.passNo"
                placeholder="第几关"
                oninput="value=value.replace(/[^\d]/g,'')"
              ></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="闯关时间">
              <el-date-picker
                v-model="searchData.passTime"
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
        <el-table
          v-loading="table.listLoading"
          :data="table.pageData"
          ref="multipleTable"
          border
          style="width: 99%"
        >
          <!-- <el-table-column label="序号" width="60" prop="ID">
          </el-table-column> -->
          <el-table-column prop="UserID" label="用户ID" width="140"></el-table-column>
          <el-table-column prop="UserName" label="用户昵称" min-width="80"></el-table-column>
          <el-table-column prop="UserMobile" label="用户手机号" min-width="80"></el-table-column>
          <el-table-column prop="CreateTime" label="闯关时间" min-width="80"></el-table-column>
          <el-table-column prop="LotteryName" label="游戏名称" min-width="80"></el-table-column>
          <el-table-column prop="Bonus" label="消耗积分" min-width="80"></el-table-column>
          <el-table-column prop="PassNo" label="第几关" min-width="40"></el-table-column>
          <el-table-column prop="PassRecordType" label="记录类型" min-width="80">
            <template slot-scope="scope">{{convertPassRecordType(scope.row.PassRecordType)}}</template>
          </el-table-column>
          <el-table-column prop="IsWin" label="是否闯关成功" min-width="80">
            <template slot-scope="scope">{{scope.row.IsWin == true?"是":"否"}}</template>
          </el-table-column>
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
import Pagination from '@/components/Pagination' // Secondary package based on el-pagination
import { getPageList } from '@/api/lottery/passrecord'

export default {
  components: { Pagination },
  data() {
    return {
      searchData: { MallID: this.$route.query.mallID },
      formData: {}, //表单数据
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      drawrecordID:''
    }
  },
  created() {
    this.drawrecordID = this.$route.query.drawrecordID
    this.getList()
  },
  mounted() {},
  methods: {
    convertPassRecordType(state) {
      switch (state) {
        case 1:
          return '游戏开始'
        case 2:
          return '复活'
        case 3:
          return '游戏结束'
      }
    },
    searchFuc() {
      this.table.pageIndex =1
      this.table.listLoading = true
      this.getList()
    },
    async getList() {
      if (this.searchData.passTime) {
        this.searchData.passStartTime = this.searchData.passTime[0]
        this.searchData.passEndTime = this.searchData.passTime[1]
      } else {
        this.searchData.passStartTime = null
        this.searchData.passEndTime = null
      }
      if (this.drawrecordID) {
        this.searchData.drawrecordID = this.drawrecordID
      }
      this.searchData.pageIndex = this.table.pageIndex
      this.searchData.pageSize = this.table.pageSize
      let res = await getPageList(this.searchData)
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