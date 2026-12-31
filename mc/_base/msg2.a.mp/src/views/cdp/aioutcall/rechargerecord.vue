<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="100px">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="类型">
                  <el-select style="width: 100%" v-model="searchData.vcAccountType" placeholder="请选择" clearable>
                    <el-option label="项目账号" :value="0">项目账号</el-option>
                    <el-option label="集团账号" :value="1">集团账号</el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="项目">
                  <el-select style="width: 100%" v-model="searchData.mallId" filterable placeholder="请选择" clearable>
                    <el-option
                      v-for="(item, index) in malls"
                      :key="index"
                      :label="`[${item.id}]${item.name}`"
                      :value="item.id">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="应用类型">
                  <el-select style="width: 100%" v-model="searchData.chargeAppType" clearable placeholder="请选择">
                    <el-option v-for="item in status.options" :value="item.value" :label="item.label" :key="item.value"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="操作类型">
                  <el-select style="width: 100%" v-model="searchData.opType" clearable placeholder="请选择">
                    <el-option v-for="item in status.opTypeOptions" :value="item.value" :label="item.label" :key="item.value"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="searchFuc()">查 询</el-button>
              <el-button size="small" round @click="resetFunc">重 置</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button plain size="small" type="primary" @click="exportHandle" :loading="exportLoading">导出</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="table.data" ref="multipleTable" stripe>
            <el-table-column prop="id" label="编号"></el-table-column>
            <el-table-column prop="vcAccountTypeName" label="类型"></el-table-column>
            <el-table-column prop="mallId" label="项目ID"></el-table-column>
            <el-table-column prop="mallName" label="项目名称"></el-table-column>
            <el-table-column prop="chargeAppName" label="应用类型"></el-table-column>
            <el-table-column prop="opType" label="操作类型">
              <template slot-scope="{ row }">
                <span>{{ status.textopTypeOptions[row.opType] }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="status" label="操作结果">
              <template slot-scope="{ row }">
                <span>{{ status.textStatus[row.status] }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="value" label="额度">
              <template slot-scope="{ row }">
                <span>{{ row.value + row.chargeUnit }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="chargeTime" label="充值时间" width="180"></el-table-column>
            <el-table-column prop="creater" label="充值人员"></el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <el-pagination v-show="table.total > 0" :total="table.total" :current-page.sync="table.pageIndex"
            :page-size.sync="table.pageSize" layout="total, prev, pager, next, jumper" @size-change="getList" @current-change="getList" />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { getMallList, getRecordList, recordListExport } from '@/api/aioutcall'
const statusOptions = [
  { value: 1, label: '语音外呼机器人' },
  { value: 2, label: '短信中心' },
]
const opTypeOptions = [
  { value: 1, label: '充值' },
]
export default {
  data() {
    return {
      searchData: {
        chargeAppType: '',
        mallId: '',
        opType: '',
        vcAccountType: '',
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: false,
        data: []
      },
      status: {
        options: statusOptions,
        opTypeOptions: opTypeOptions,
        textopTypeOptions: opTypeOptions.reduce((a, b) => Object.assign(a, {[b.value]: b.label}), {}),
        textStatus: { 1: '成功', 2: '失败' }
      },
      malls: [],
      exportLoading: false
    }
  },
  mounted() {
    this.getMalls()
    this.getList()
  },
  methods: {
    async getMalls() {
      const res = await getMallList()
      if(res.m === 1 && res.d) {
        this.malls = res.d?.data || []
      }
    },
    resetFunc() {
      Object.assign(this.searchData, this.$options.data().searchData)
      this.table.pageIndex = 1
      this.table.pageSize = 10
      this.getList()
    },
    searchFuc() {
      this.table.pageIndex = 1;
      this.getList();
    },
    async getList() {
      this.table.listLoading = true;
      const { pageIndex, pageSize } = this.table
      const res = await getRecordList({...this.searchData, ...{ pageIndex, pageSize }})
      if(res.m === 1 && res.d) {
        this.table.data = (res.d.pageData || [])
        this.table.total = res.d.totalCount
      }
      this.table.listLoading = false;
    },
    async exportHandle() {
      this.exportLoading = true;
      const res = await recordListExport(this.searchData)
      if(res.m === 1 && res.d?.res) {
        this.$confirm('导出成功，是否前往下载中心下载？', '提示', {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
        }).then(() => {
          window.open(`${process.env.VUE_APP_local}a/console/bim/manage/downCenter`)
        }).catch(() => {
          //         
        });
      }
      this.exportLoading = false;
    }
  }
};
</script>
<style></style>
