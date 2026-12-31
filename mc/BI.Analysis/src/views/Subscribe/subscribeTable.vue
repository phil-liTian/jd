<template>
  <div class="subscribeTable">
    <el-table :data="showTable" :max-height="maxHeight" size="small" stripe border>
      <el-table-column prop="planID" label="订阅ID" width="100"> </el-table-column>
      <el-table-column prop="name" label="订阅名称"> </el-table-column>
      <el-table-column label="数据面板">
        <template slot-scope="scope">
          <div v-if="scope.row.dashboardID" class="dashboardname">
            {{ scope.row.dashboardName }}
            <a :href="baseUrl + dashboardProxy + '/Index/' + projectID + '#/' + scope.row.dashboardID" target="_blank"><i class="el-icon-view"></i></a>
          </div>
          <div v-else style="color:#606266;">（该数据面板已删除）</div>
        </template>
      </el-table-column>
      <el-table-column prop="pushTime" label="推送时间" width="180"> </el-table-column>
      <el-table-column label="订阅账号">
        <template slot-scope="scope">
          <ul v-for="(item, index) in scope.row.accounts" :key="index">
            <li v-for="(ac, acidx) in item.accounts" :key="acidx">{{ ac }}</li>
          </ul>
        </template>
      </el-table-column>
      <el-table-column label="订阅状态" width="100">
        <template slot-scope="scope">
          <span :class="scope.row.isEnable ? 'enable' : 'disabled'" v-text="scope.row.isEnable ? '启用' : '禁用'"></span>
        </template>
      </el-table-column>
      <el-table-column label="操作" fixed="right" width="250">
        <template slot-scope="scope">
          <!-- <el-button v-if="$commonJs._point('BI_F0038') && scope.row.hasDashboard" type="text" size="medium" @click.native.prevent="edit(scope.row)"
            >编辑</el-button
          > -->
          <el-button v-if="$commonJs._point('BI_F0038') && scope.row.hasDashboard" type="text" size="medium" @click.native.prevent="toSet(scope.row)"
            >去设置</el-button
          >
          <!-- <el-button v-if="$commonJs._point('BI_F0038') && !scope.row.hasDashboard" type="text" size="medium" @click.native.prevent="edit(scope.row, 'lookup')"
            >查看</el-button
          > -->
          <el-button
            v-if="$commonJs._point('BI_F0040') && scope.row.isEnable && scope.row.hasDashboard"
            type="text"
            size="medium"
            @click.native.prevent="handelPush(scope.row)"
            >手动推送</el-button
          >
          <el-button v-if="$commonJs._point('BI_F0041') && scope.row.hasPushed" type="text" size="medium" @click.native.prevent="pushStatistic(scope.row)"
            >推送统计</el-button
          >
          <el-button v-if="$commonJs._point('BI_F0039') && !scope.row.hasPushed" type="text" size="medium" @click.native.prevent="onDelete(scope.row)"
            >删除</el-button
          >
        </template>
      </el-table-column>
    </el-table>
    <el-pagination
      layout="total, sizes, prev, pager, next"
      :total="paging.availCnt"
      :page-size="paging.size"
      :page-sizes="paging.sizes"
      :current-page="paging.index"
      @size-change="onSizeChanged"
      @current-change="onPageChanged"
    ></el-pagination>

    <el-drawer
      title="订阅推送统计"
      :visible.sync="pushdrawer"
      direction="rtl"
      :modal-append-to-body="true"
      :size="550"
      :wrapperClosable="false"
      @close="pushdrawerclose"
    >
      <pushComp v-if="pushdrawer" :currow="currow" />
      <div class="footbtns">
        <el-button class="cancel" size="small" @click="pushdrawer = false">关 闭</el-button>
      </div>
    </el-drawer>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import pushComp from './pushComp.vue'
import BI_config from '@/utils/config'
import { putSubscriptionPush, deleteSubscription } from '@/api/subscrip'

export default {
  name: 'subscribeTable',
  props: ['tableData', 'pagings'],
  components: { pushComp },
  data() {
    return {
      keywords: '',
      subscribeState: '',

      pushdrawer: false,
      currow: '',

      maxHeight: 0,
      showTable: [],
      paging: {},

      baseUrl: BI_config.dashboardUrl,
      dashboardProxy: BI_config.dashboardProxy,
      projectID: this.$route.params.projectID,
    }
  },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
    }),
  },
  async created() {
    this.showTable = this.tableData
    this.paging = this.pagings
    this.init()
    this.initHeight()
  },
  methods: {
    init() {},
    stateSelected() {},
    onInput() {},

    toDashboard(id) {
      window.location.href = BI_config.dashboardUrl + BI_config.dashboardProxy + '/Index/' + this.$route.params.projectID + '#/' + id
    },
    add() {
      this.plandrawer = true
    },
    edit(row, lookup) {
      this.$emit('edit', { row, lookup })
    },
    toSet(row) {
      let href = BI_config.dashboardUrl + BI_config.dashboardProxy + '/Index/' + this.$route.params.projectID + '#/' + row.dashboardID
      window.open(href, '_blank')
    },
    handelPush(row) {
      this.$confirm(`确认手动推送当前订阅 ?`, '提示', {
        dangerouslyUseHTMLString: true,
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(async () => {
        await putSubscriptionPush(row.planID)
        this.$message.success('数据面板推送成功')
      })
    },
    pushStatistic(row) {
      this.currow = row
      this.pushdrawer = true
    },
    pushdrawerclose() {},
    onDelete(row) {
      this.$confirm(`确认删除 ${row.name}?`, '提示', {
        dangerouslyUseHTMLString: true,
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(async () => {
        await deleteSubscription(row.planID)
        this.$message.success('删除成功')
        this.$emit('changetable', this.paging)
      })
    },

    onSizeChanged(size) {
      this.paging.size = size
      this.$emit('changetable', this.paging)
    },
    onPageChanged(page) {
      this.paging.index = page
      this.$emit('changetable', this.paging)
    },
    initHeight() {
      let height = document.documentElement.clientHeight
      this.maxHeight = height - 293
    },
  },
  mounted() {
    let _this = this
    window.addEventListener('resize', function() {
      _this.initHeight()
    })
  },
}
</script>

<style lang="scss" scoped>
.subscribeTable {
  .el-table {
    .enable {
      color: #03b615;
    }
    .disabled {
      color: #d9001b;
    }
    .dashboardname {
      a {
        margin-left: 3px;
        @include high_color1($highcolor-cheng);
      }
    }
  }
}
</style>
