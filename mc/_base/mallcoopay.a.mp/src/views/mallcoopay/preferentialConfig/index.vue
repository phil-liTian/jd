<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>买单优惠配置</h1>
      </div>
      <div class="mg-con-box">
        <el-table :data="tableData" v-loading="loading" style="width: 100%">
          <el-table-column prop="TypeName" label="规则属性" width="140"></el-table-column>
          <el-table-column prop="RightName" label="优惠规则名称" width="200"></el-table-column>
          <el-table-column prop="RightTypeName" label="规则类型" width="200"></el-table-column>
          <el-table-column prop="Status" label="启用状态" width="120">
            <template slot-scope="scope">
              <el-dropdown @command="handleCommand($event)" v-if="isHasEdit">
                <el-tag style="cursor: pointer;" :type="scope.row.Status == 0 ? 'warning' : 'success'">{{ scope.row.Status == 1 ? '正常' : '停用' }}</el-tag>
                <el-dropdown-menu slot="dropdown">
                  <el-dropdown-item v-if="scope.row.Status == 0" :command="[scope.$index, 1]">正常</el-dropdown-item>
                  <el-dropdown-item v-if="scope.row.Status == 1" :command="[scope.$index, 0]">停用</el-dropdown-item>
                </el-dropdown-menu>
              </el-dropdown>
              <el-tag v-else :type="scope.row.Status == 0 ? 'warning' : 'success'">{{ scope.row.Status == 1 ? '正常' : '停用' }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column fixed="right" label="操作" min-width="200">
            <template v-if="isHasEdit" slot-scope="scope">
              <router-link :to="{ path: scope.row.Href, query: { ID: scope.row.ID, mallID: mallId } }">
                <el-link type="primary">配置</el-link>
              </router-link>
            </template>
          </el-table-column>
        </el-table>
      </div>
    </div>
  </div>
</template>

<script>
import { getDiscountSet, setDiscountSet } from '@/api/pay'
export default {
  components: {},
  data() {
    return {
      mallId: 0,
      tableData: [],
      loading: true,
      isHasEdit: false,
    }
  },
  created() {
    let { MallID, mallID } = this.$route.query
    this.mallId = MallID || mallID
    this.getList()
  },
  methods: {
    async getList() {
      let res = await getDiscountSet({ MallID: this.mallId })
      if (res.m == 1) {
        if (res.d) {
          this.isHasEdit = res.d.IsHasEdit
          this.tableData = res.d.List || []
          this.loading = false
        }
      } else if (res.m == 320) {
        this.$router.push({ name: 'noauthIndex', query: { mallID: this.mallId } })
      }
    },
    async handleCommand(e) {
      var item = this.tableData[e[0]]
      var status = e[1]
      var postData = {
        MallID: this.mallId,
        OrderRecord: item.OrderRecord,
        Status: status,
      }
      let res = await setDiscountSet(postData)
      if (res.m == 1) {
        this.$message({
          message: '操作成功',
          type: 'success',
          offset: 80,
        })
        this.getList()
      } else {
        this.$message({
          message: res.e,
          type: 'error',
          offset: 80,
        })
      }
    },
  },
}
</script>

<style lang="scss" scoped></style>
