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
          <i v-if="permissions.WuYueWeChat_Basic" class="iconbtn icon-download" @click="download"></i>
        </div>
      </el-col>
    </el-row>
    <el-table border v-if="hackReset" :data="table.pageData" @sort-change="sortchange(table, $event)">
      <el-table-column width="150" label="时间">
        <template slot-scope="scope">
          <span>{{ scope.row.Date.split(' ')[0] }}</span>
        </template>
      </el-table-column>
      <el-table-column prop="MallID" label="商场ID"></el-table-column>
      <el-table-column prop="MallName" label="商场名称"></el-table-column>
      <el-table-column :sortable="true" prop="WxCount" label="粉丝数"></el-table-column>
      <el-table-column :sortable="true" prop="FollowCount" label="新增粉丝数"></el-table-column>
      <el-table-column :sortable="true" prop="CancelCount" label="取关粉丝"></el-table-column>
      <el-table-column :sortable="true" prop="NetFollowCount" label="净关注粉丝数"></el-table-column>

      <el-table-column :sortable="true" prop="TotalDisPathCount" label="文章总数"></el-table-column>
      <el-table-column :sortable="true" prop="DisPathCount" label="发文次数"></el-table-column>
      <el-table-column :sortable="true" prop="ReadCount" label="总阅读数"></el-table-column>
      <el-table-column :sortable="true" prop="HeadLineCount" label="头条阅读数"></el-table-column>
      <el-table-column :sortable="true" prop="AvgCount" label="平均阅读数"></el-table-column>
      <el-table-column :sortable="true" prop="CardOpenCount" label="新开卡会员数"></el-table-column>
    </el-table>
    <el-pagination
      layout="total, sizes, prev, pager, next, jumper"
      :total="table.total"
      :page-sizes="[5, 10, 15, 20]"
      :page-size="table.pageSize"
      :current-page="table.pageIndex"
      @current-change="changePage(table, $event)"
      @size-change="changePageSize(table, $event)"
    ></el-pagination>
  </div>
</template>
<script>
import DataFilter from '@/components/controls/DataFilter'
import { exportdownload } from '@/api/download'
import { allAppList } from '@/api/mall'
import { bitableChangePage, bitableSortFunc, bitablePaginationFunc, bitableSortChange } from '@/utils/bi-table'
import { checkpermissions } from '@/api/permission'
export default {
  name: 'daystable',
  components: { DataFilter },
  data() {
    return {
      permissions: {},
      hackReset: true,
      table: {
        pageIndex: 1,
        pageSize: 20,
        total: 0,
        data: [],
        pageData: [],
      },
      filter: {
        MallIDs: [],
        StartDate: this.$moment(new Date())
          .add(-1, 'day')
          .format('YYYY-MM-DD'),
        EndDate: this.$moment(new Date())
          .add(-1, 'day')
          .format('YYYY-MM-DD'),
        DateType: 'day',
        WeChatType: '0',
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
    $route(index) {
      let path = index.path.substr(1)
      this.handleSelect(path)
    },
  },
  methods: {
    handleSelect(index) {
      this.NavActive = index
    },
    indexMethod(index) {
      return index + 1
    },
    formatRate(row, column, prop) {
      if (prop < 0) {
        return '——'
      } else {
        return prop + '%'
      }
    },
    async load() {
      let res = await allAppList(this.filter)
      this.table.data = res.d.sort(bitableSortFunc('Date', true, 'MallID', false))
      this.table.total = res.d.length
      this.hackReset = false
      this.$nextTick(() => {
        this.hackReset = true
      })
      this.changePage(this.table, 1)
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
      let res = await exportdownload('download/appliststatic', this.filter)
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
