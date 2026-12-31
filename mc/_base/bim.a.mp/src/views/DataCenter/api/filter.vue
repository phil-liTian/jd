<template>
  <div class="app-main" v-loading.fullscreen.lock="loading" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>API数据过滤</h1>
      </div>
      <div class="page-main">
        <div class="conditions">
          <div class="condition">
            <div class="item">
              <div class="lable">项目名称/ID：</div>
              <el-select v-model="mallID" filterable clearable size="small" placeholder="全部">
                <el-option v-for="(item, index) in mallOptions" :key="index" :label="item.label" :value="item.value" />
              </el-select>
            </div>
            <div class="item">
              <div class="lable">事件类型：</div>
              <el-select v-model="eventTypes" filterable clearable size="small" placeholder="全部">
                <el-option v-for="item in eventTypeOptions" :key="item.id" :label="item.name" :value="item.id" />
              </el-select>
            </div>
            <div class="item">
              <div class="lable">事件ID：</div>
              <el-input v-model="eventID" size="small" />
            </div>
          </div>
          <div class="search-btns">
            <el-button type="primary" size="small" @click="onSearch">查询</el-button>
            <el-button v-if="$commJs._point('BIM_F0057')" type="primary" size="small" @click="addDialogVisible = true">+ API 数据过滤</el-button>
            <span class="tips">注：添加 API 过滤数据后次日生效</span>
          </div>
        </div>
        <div class="datatable">
          <el-table v-if="maxHeight" :data="tableList" border size="mini" style="width: 100%" :max-height="maxHeight">
            <el-table-column prop="mallID" min-width="70" label="Mall ID" />
            <el-table-column prop="mallName" min-width="150" label="项目名称" />
            <el-table-column prop="eventTypeName" min-width="100" label="事件类型" />
            <el-table-column prop="eventID" min-width="300" label="事件ID" />
            <el-table-column prop="updater" min-width="100" label="更新人" />
            <el-table-column prop="updateTime" min-width="120" label="更新时间" />
            <el-table-column align="center" fixed="right" label="操作" width="120">
              <template slot-scope="scope">
                <!-- <el-button class="operation" type="text" @click="searchDetail(scope.row)">查询详情</el-button> -->
                <el-button v-if="$commJs._point('BIM_F0058')" type="text" @click.native="deleterow(scope.row)">移除</el-button>
              </template>
            </el-table-column>
          </el-table>
          <el-pagination
            :current-page="paging.index + 1"
            :page-sizes="paging.sizes"
            :page-size="paging.size"
            layout="total, sizes, prev, pager, next, jumper"
            :total="paging.availCnt || 0"
            @size-change="handleSizeChange"
            @current-change="handleCurrentChange"
          />
        </div>
      </div>
      <el-dialog
        custom-class="addFilterEvent"
        :close-on-click-modal="false"
        :append-to-body="true"
        title="添加 API 过滤数据"
        :visible.sync="addDialogVisible"
        width="35%"
      >
        <div class="dialog-main">
          <el-form :model="ruleForm" status-icon :rules="rules" ref="ruleForm" size="small" label-width="100px" class="demo-ruleForm">
            <el-form-item label="项目名称" prop="mallID">
              <el-select v-model="ruleForm.mallID" filterable clearable size="small" placeholder="请输入商城名称或 Mall ID">
                <el-option v-for="(item, index) in mallOptions" :key="index" :label="item.label" :value="item.value" />
              </el-select>
            </el-form-item>
            <el-form-item label="事件类型" prop="eventType">
              <el-select v-model="ruleForm.eventType" filterable clearable size="small" placeholder="请选择">
                <el-option v-for="item in eventTypeOptions" :key="item.id" :label="item.name" :value="item.id" />
              </el-select>
            </el-form-item>
            <el-form-item label="APP ID" prop="appID">
              <el-input v-model="ruleForm.appID" placeholder="请输入APP ID" />
            </el-form-item>
            <el-form-item label="事件ID" prop="eventIDs">
              <el-input v-model="ruleForm.eventIDs" type="textarea" placeholder="请输入数据唯一 ID（支持批量添加，每行一个，不能超过50个。）" />
            </el-form-item>
          </el-form>
        </div>
        <span slot="footer" class="dialog-footer">
          <el-button size="small" @click="addDialogVisible = false">取 消</el-button>
          <el-button size="small" type="primary" @click="submitForm('ruleForm')">确 定</el-button>
        </span>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import { getApiEventTaintList, deleteApiEventTaint, addApiEventTaint } from '@/api/apidata'
import { getApiEventTypes, getUserMalls } from '@/api/api'
export default {
  name: 'ApiStatistics',
  components: {},
  data() {
    return {
      loading: false,
      mallID: '',
      mallOriginList: [],
      mallOptions: [],
      eventTypes: '',
      eventTypeOptions: [],
      eventID: '',

      tableList: [],
      paging: {
        sizes: [10, 20, 30, 50],
        total: 0,
        index: 0,
        size: 10,
      },

      addDialogVisible: false,
      ruleForm: '',
      rules: '',

      maxHeight: 0,
    }
  },
  computed: {},
  created() {
    this.init()
    this.ruleForm = {
      mallID: '',
      eventType: '',
      appID: '',
      eventIDs: '',
    }
    this.rules = {
      mallID: [{ required: true, message: '请选择项目名称', trigger: 'blur' }],
      eventType: [{ required: true, message: '请选择事件类型', trigger: 'blur' }],
      appID: [{ required: true, message: '请添加 APP ID', trigger: 'blur' }],
      eventIDs: [{ required: true, message: '请添加事件 ID', trigger: 'blur' }],
    }
  },
  methods: {
    init() {
      const param = {
        paging: {
          index: 0,
          size: 10,
        },
      }
      this.loading = true
      Promise.all([getApiEventTypes(), getUserMalls(), getApiEventTaintList(param)]).then(values => {
        this.eventTypeOptions = values[0].data
        this.mallOriginList = values[1].data
        this.mallOptions = values[1].data.map(x => ({ label: `${x.name}(${x.id})`, value: x.id }))
        const listres = values[2].data && values[2].data
        const list = listres.list || []
        this.handleTableData(list)
        this.paging = { ...this.paging, ...listres.paging }
        this.loading = false
      })
    },
    onSearch() {
      this.paging.index = 1
      this.getEventTaintList()
    },
    async getEventTaintList(index) {
      const param = {
        mallID: this.mallID || undefined,
        eventType: this.eventTypes || undefined,
        eventID: this.eventID || undefined,
        paging: {
          index: index - 1 || 0,
          size: this.paging.size,
        },
      }
      this.loading = true
      const listres = await getApiEventTaintList(param)
      const list = listres?.data?.list ?? []
      this.handleTableData(list)
      this.paging = { ...this.paging, ...listres.data.paging }
      this.loading = false
    },
    handleTableData(list) {
      this.tableList = list.map(x => {
        const findmall = this.mallOriginList.find(m => m.id === x.mallID)
        const findevent = this.eventTypeOptions.find(m => m.id === x.eventType)
        x.mallName = findmall && findmall.name
        x.eventTypeName = findevent && findevent.name
        return x
      })
    },
    searchDetail() {},
    deleterow(row) {
      this.$confirm(`即将删除当前过滤数据?`, '确认', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(async () => {
          await deleteApiEventTaint(row.id)
          this.getEventTaintList()
        })
        .catch(() => {})
    },
    handleSizeChange(size) {
      this.paging.size = size
      this.getEventTaintList()
    },
    handleCurrentChange(index) {
      this.getEventTaintList(index)
    },
    closeDelPop() {},
    deleteRecord() {},
    submitForm(formName) {
      this.$refs[formName].validate(valid => {
        if (valid) {
          const eventIDs = this.ruleForm.eventIDs.split('\n')
          const param = {
            mallID: this.ruleForm.mallID,
            eventType: this.ruleForm.eventType,
            appID: this.ruleForm.appID,
            eventIDs,
          }
          addApiEventTaint(param).then(() => {
            this.$message.success('添加成功！')
            this.getEventTaintList(1)
            this.addDialogVisible = false
          })
        } else {
          return false
        }
      })
    },

    initHeight() {
      let height = document.documentElement.clientHeight
      this.maxHeight = height - 310
    },
  },
  mounted() {
    const _this = this
    _this.initHeight()
    window.onresize = function() {
      _this.initHeight()
    }
  },
}
</script>

<style lang="scss" scoped>
.page-main {
  .conditions {
    margin-bottom: 20px;
    .condition {
      display: flex;
      align-items: center;
      line-height: 30px;
      margin-bottom: 15px;
      .item {
        margin-right: 50px;
        display: flex;
        align-items: center;
        .lable {
          width: 100px;
          text-align: right;
        }
        > .el-range-editor {
          width: 230px;
        }
        > .el-input,
        .el-select {
          width: 230px;
        }
      }
    }
    .search-btns {
      position: relative;
    }
    .tips {
      position: absolute;
      right: 0;
      top: 10px;
      color: red;
    }
  }
}
</style>
<style lang="scss">
.operation {
  margin-right: 5px;
}
.el-popover {
  .popover-content {
    margin: 10px 0;
  }
  .popover-btns {
    float: right;
    margin-top: 10px;
  }
}
.addFilterEvent {
  .el-select {
    display: block;
  }
}
</style>
