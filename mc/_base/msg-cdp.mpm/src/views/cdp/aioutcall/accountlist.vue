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
                <el-form-item label="账号ID">
                  <el-input v-model="searchData.accountId" placeholder="请输入" clearable maxlength="32"></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="开通状态">
                  <el-select style="width: 100%" v-model="searchData.openStatus" clearable placeholder="请选择状态">
                    <el-option v-for="item in status.options" :value="item.value" :label="item.label" :key="item.value"></el-option>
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
          <el-button plain size="small" type="primary" @click="$router.push({ name: 'CdpMsgAccount' })">新增账号</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="table.data" ref="multipleTable" stripe>
            <el-table-column prop="vcAccountTypeName" label="类型"></el-table-column>
            <el-table-column prop="mallId" label="项目ID">
              <template slot-scope="{ row }">
                <span>{{ row.vcAccountType === 0 ? row.mallId : '' }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="mallName" label="项目名称">
              <template slot-scope="{ row }">
                <span>{{ row.vcAccountType === 0 ? row.mallName : '' }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="accountId" label="外呼账号ID"></el-table-column>
            <el-table-column prop="openedAppList" label="开通应用类型">
              <template slot-scope="{ row }">
                <span>{{ row.openedAppList ? row.openedAppList.map(m => m.appName).join(';') : '' }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="statusDesc" label="状态"></el-table-column>
            <el-table-column prop="remark" label="备注"></el-table-column>
            <el-table-column prop="" label="操作">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="$router.push({ name: 'CdpMsgAccount', query: { id: row.id } })">编辑</el-button>
                <el-button type="text" size="small" @click="handleStatus(row)">{{ status.statusBtnOptions[row.status] }}</el-button>
                <el-button type="text" size="small" @click="$router.push({ name: 'CdpMsgRechargelist', query: { mallId: row.mallId } })">额度查询</el-button>
              </template>
            </el-table-column>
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
import { getMallList, getAccountList, accountStatusUpdate } from '@/api/aioutcall'
const statusOptions = [
  { value: 1, label: '待激活' },
  { value: 2, label: '已激活' },
  { value: 3, label: '已冻结' }
]
const statusBtnOptions = {
  2: '冻结',
  3: '恢复'
}
export default {
  data() {
    return {
      searchData: {
        vcAccountType: '',
        mallId: '',
        accountId: '',
        openStatus: ''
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
        textOptions: statusOptions.reduce((a, b) => Object.assign(a, {[b.value]: b.label}), {}),
        statusBtnOptions
      },
      malls: []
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
      this.table.pageIndex = 1
      this.getList();
    },
    async getList() {
      this.table.listLoading = true;
      const { pageIndex, pageSize } = this.table
      const res = await getAccountList({...this.searchData, ...{ pageIndex, pageSize }})
      if(res.m === 1 && res.d) {
        this.table.data = (res.d.pageData || [])
        this.table.total = res.d.totalCount
      }
      this.table.listLoading = false;
    },
    handleStatus({id, status}) {
      const str = this.status.statusBtnOptions[status]
      this.$confirm(`是否${str}`, '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
      }).then(async () => {
        if(status === 3) status = 0
        if(status === 2) status = 1
        const res = await accountStatusUpdate({id, status})
        if(res.m === 1 && res.d?.res) {
          this.$message({
            type: 'success',
            message: `${str}成功!`
          });
          this.getList()
        }else {
          this.$message({
            type: 'error',
            message: res.e
          });
        }
        
      }).catch(() => {
        //  
      });
    }
  }
};
</script>
<style></style>
