<template>
  <div class="apitable">
    <div class="page-search">
      <div v-if="$commonJs._point('BI_F0048')" class="addbtn">
        <el-button class="outline" size="small" round @click="add"><i class="plusicon">+</i>API预警计划</el-button>
      </div>
      <el-select size="small" clearable v-model="enable" @change="stateSelected" placeholder="预警状态">
        <el-option :value="true" label="启用"></el-option>
        <el-option :value="false" label="禁用"></el-option>
      </el-select>
      <el-select size="small" clearable v-model="EventType" @change="typeSelected" placeholder="事件类型">
        <el-option v-for="(item, index) in eventTypeList" :key="index" :value="item.eventID" :label="item.nameCN"></el-option>
      </el-select>
    </div>
    <div class="page-table">
      <el-table :data="tableData" :max-height="maxTableHeight" size="small" stripe style="width: 100%" border>
        <el-table-column prop="id" label="预警ID" width="80"></el-table-column>
        <el-table-column prop="name" label="预警名称" width="150"></el-table-column>
        <el-table-column prop="eventType" label="事件类型" width="150">
          <template slot-scope="scope">
            <span v-text="getEvent(scope.row.eventType)"></span>
          </template>
        </el-table-column>
        <el-table-column label="项目名称（ID）">
          <template slot-scope="scope">
            <span>{{ scope.row.mallName }} ({{ scope.row.mallID }})</span>
          </template>
        </el-table-column>
        <el-table-column prop="appID" label="开发者APP" width="210"></el-table-column>
        <el-table-column label="预警时间" width="110">
          <template>
            数据更新后
          </template>
        </el-table-column>
        <el-table-column label="预警对象">
          <template slot-scope="scope">
            <ul v-for="(item, index) in scope.row.accountGroups" :key="index">
              <li v-for="(ac, acidx) in item.accounts" :key="acidx">{{ ac }}</li>
            </ul>
          </template>
        </el-table-column>
        <el-table-column label="有效期" width="200">
          <template slot-scope="scope">
            <div v-if="scope.row.end">{{ scope.row.start }} - {{ scope.row.end }}</div>
            <div v-else>自{{ scope.row.start }}开始</div>
          </template>
        </el-table-column>
        <el-table-column label="预警状态" width="90">
          <template slot-scope="scope">
            <div :class="scope.row.isEnable ? 'enable' : 'disabled'" v-text="scope.row.isEnable ? '启用' : '禁用'"></div>
          </template>
        </el-table-column>
        <el-table-column
          v-if="$commonJs._point('BI_F0049') || $commonJs._point('BI_F0051') || $commonJs._point('BI_F0050')"
          label="操作"
          fixed="right"
          :width="tableeditwidth"
        >
          <template slot-scope="scope">
            <el-button v-if="$commonJs._point('BI_F0049')" type="text" size="medium" @click="edit(scope.row)">编辑 </el-button>
            <el-button
              v-if="$commonJs._point('BI_F0049')"
              type="text"
              size="medium"
              @click="checkenable(scope.row)"
              v-text="scope.row.isEnable ? '禁用' : '启用'"
            >
            </el-button>
            <el-button v-if="$commonJs._point('BI_F0051')" type="text" size="medium" @click="pushStatistic(scope.row)">推送明细 </el-button>
            <el-button v-if="$commonJs._point('BI_F0050')" type="text" size="medium" @click="del(scope.row)">删除 </el-button>
          </template>
        </el-table-column>
      </el-table>
      <el-pagination
        @size-change="onSizeChanged"
        @current-change="onPageChanged"
        :total="paging.availCnt"
        :page-size="paging.size"
        :page-sizes="sizes"
        :current-page="paging.index"
        layout="total, sizes, prev, pager, next"
      ></el-pagination>
    </div>

    <el-drawer
      :title="currow ? '编辑API预警 ' : '新建API预警 '"
      custom-class="elplandrawer"
      :visible.sync="warndrawer"
      direction="rtl"
      :modal-append-to-body="true"
      :size="600"
      :wrapperClosable="false"
      @close="drawerclose"
    >
      <warnPlan v-if="warndrawer" ref="planref" class="drawer-main" :currow="currow" :warnEvents="warnEvents" :projectMalls="projectMalls" />
      <div class="footbtns">
        <el-button class="cancel" size="small" @click="warndrawer = false">取 消</el-button>
        <el-button type="primary" size="small" @click="save">保 存</el-button>
      </div>
    </el-drawer>
    <el-drawer title="推送明细" :visible.sync="pushdrawer" direction="rtl" :modal-append-to-body="true" :size="550" :wrapperClosable="false">
      <pushComp v-if="pushdrawer" :currow="currow" />
      <div class="footbtns">
        <el-button class="cancel" size="small" @click="pushdrawer = false">关 闭</el-button>
      </div>
    </el-drawer>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import pushComp from './pushComp.vue'
import warnPlan from './warnPlan.vue'
import {
  postEarlyWarningList,
  getApiWarningEvents,
  postApiWarning,
  putApiWarning,
  deleteApiWarning,
  putApiWarningEnable,
  putApiWarningEnabledisable,
} from '@/api/subscrip'

export default {
  name: 'subscribe',
  components: { pushComp, warnPlan },
  data() {
    return {
      warncode: 'api',
      warntabs: [],
      keywords: '',
      eventTypeList: [],
      enable: '',
      EventType: '',
      warnEvents: [],

      tableData: [],
      maxTableHeight: 0,
      tableeditwidth: 0,
      paging: {
        size: 20,
        index: 1,
      },
      sizes: [10, 20, 30],

      warndrawer: false,
      currow: '',
      pushdrawer: false,
      debounce: _.debounce(
        () => {
          this.getList()
        },
        300,
        {
          trailing: true,
        }
      ),
    }
  },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
      basicInfo: state => state.basicInfo,
      news: state => state.news,
      projectMalls: state => state.projectMalls,
    }),
  },
  watch: {
    news: {
      handler() {
        this.getMaxHeight()
      },
      deep: true,
      immediate: true,
    },
  },
  async created() {
    this.init()
    this.inittablewidth()
  },
  methods: {
    async init() {
      this.warntabs = [
        {
          name: 'API预警',
          code: 'api',
        },
        // {
        //   name: '卡片预警',
        //   code: 'card',
        // },
      ]
      const events = await getApiWarningEvents()
      this.warnEvents = events.data
      await this.getList()
    },
    inittablewidth() {
      if (this.$commonJs._point('BI_F0049')) {
        this.tableeditwidth += 80
      }
      if (this.$commonJs._point('BI_F0050')) {
        this.tableeditwidth += 40
      }
      if (this.$commonJs._point('BI_F0051')) {
        this.tableeditwidth += 80
      }
    },
    async getList() {
      let param = {
        enable: this.enable,
        keywords: '',
        paging: {
          size: this.paging.size,
          index: this.paging.index - 1,
        },
      }
      if (this.EventType) {
        param.EventType = this.EventType
      }
      const res = await postEarlyWarningList(param)
      this.tableData = res.data.list
      this.paging = res.data.paging
      this.paging.index++
      let eventSet = [...new Set(this.tableData.map(x => x.eventType))]
      this.eventTypeList = this.warnEvents.filter(x => eventSet.includes(x.eventID))
    },
    add() {
      this.currow = ''
      this.warndrawer = true
    },
    getEvent(eventType) {
      const event = this.warnEvents.find(x => x.eventID == eventType)
      return event.nameCN
    },

    stateSelected() {
      this.getList()
    },
    typeSelected() {
      this.getList()
    },
    edit(row) {
      this.currow = row
      this.warndrawer = true
    },
    checkenable(row) {
      const param = {
        id: row.id,
      }
      if (row.isEnable) {
        putApiWarningEnabledisable(param)
          .then(() => {
            this.$message({
              message: '禁用成功',
              type: 'success',
            })
            row.isEnable = false
          })
      } else {
        putApiWarningEnable(param)
          .then(() => {
            this.$message({
              message: '启用成功',
              type: 'success',
            })
            row.isEnable = true
          })
      }
    },
    pushStatistic(row) {
      this.currow = row
      this.pushdrawer = true
    },
    onSizeChanged(size) {
      this.paging.size = size
      this.debounce()
    },
    onPageChanged(page) {
      this.paging.index = page
      this.debounce()
    },

    getMaxHeight() {
      const height = document.documentElement.clientHeight
      this.maxTableHeight = this.news && this.news.isShow && this.news.detailUrl ? height - 360 : height - 320
    },
    drawerclose() {
      this.currow = ''
      this.warndrawer = false
    },
    async save() {
      const params = this.$refs['planref'].exportParam()
      if (params) {
        if (params.id) {
          putApiWarning(params).then(v => {
            this.$message({
              message: '更新成功',
              type: 'success',
            })
            this.warndrawer = false
            this.getList()
          })
        } else {
          postApiWarning(params).then(v => {
            this.$message({
              message: '创建成功',
              type: 'success',
            })
            this.warndrawer = false
            this.getList()
          })
        }
      }
    },
    async del(row) {
      this.$confirm(`确认删除 ${row.name}?`, '提示', {
        dangerouslyUseHTMLString: true,
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(async () => {
        await deleteApiWarning(row.id)
        this.$message.success('删除成功')
        this.getList()
      })
    },
  },
  mounted() {
    let _this = this
    window.addEventListener('resize', function() {
      _this.getMaxHeight()
    })
  },
}
</script>

<style lang="scss" scoped>
.apitable {
  .page-search {
    width: 100%;
    display: flex;
    .addbtn {
      flex: 1;
    }
  }
  .el-table {
    .enable {
      color: #03b615;
    }
    .disabled {
      color: #d9001b;
    }
  }
}
</style>
