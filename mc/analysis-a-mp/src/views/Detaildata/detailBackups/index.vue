<template>
  <div class="detailBackups">
    <div class="page-search">
      <el-input size="medium" clearable placeholder="请输入关键字" prefix-icon="el-icon-search" v-model="keywords" @input="onInput"></el-input>
    </div>
    <div class="actions">
      <el-button v-if="$commonJs._point('BI_F0057')" class="outline" size="small" round @click="addTask"><i class="plusicon">+</i>新建备份任务</el-button>
    </div>
    <div class="page-table">
      <el-table :data="tableData" :max-height="maxHeight" size="small" stripe border>
        <el-table-column prop="id" label="任务ID" width="90">
          <template slot-scope="scope">
            <el-button type="text" size="medium" @click.native.prevent="onRedirect(scope.row)">{{ scope.row.id }}</el-button>
          </template>
        </el-table-column>
        <el-table-column prop="code" label="任务名称"> </el-table-column>
        <el-table-column prop="name" label="中文描述"> </el-table-column>
        <el-table-column prop="content" label="描述" align="left"> </el-table-column>
        <el-table-column prop="lastBackupOn" label="最近一次数据备份" width="260"> </el-table-column>
        <el-table-column label="操作" fixed="right" width="320">
          <template slot-scope="scope">
            <el-button v-if="$commonJs._point('BI_F0058')" type="text" size="medium" @click.native.prevent="editTask(scope.row)">编辑</el-button>
            <el-button v-if="$commonJs._point('BI_F0059')" type="text" size="medium" @click.native.prevent="onDelete(scope.row)">删除</el-button>
            <el-button type="text" size="medium" @click.native.prevent="onSchema(scope.row)">导出数据字典</el-button>
            <!-- <el-button type="text" size="medium" @click.native.prevent="onRefresh(scope.row)">刷数据</el-button> -->
            <el-button type="text" size="medium" @click.native.prevent="onBackupLog(scope.row)">备份日志</el-button>
          </template>
        </el-table-column>
      </el-table>
      <el-pagination
        layout="total, sizes, prev, pager, next"
        :total="paging.availCnt"
        :page-size="paging.size"
        :page-sizes="sizes"
        :current-page="paging.index"
        @size-change="onSizeChanged"
        @current-change="onPageChanged"
      ></el-pagination>
    </div>

    <!-- 新增编辑任务 -->
    <el-drawer
      :title="edittask ? '编辑备份任务' : '新建备份任务'"
      custom-class="edittask-drawer"
      :visible.sync="edittaskdrawer"
      direction="rtl"
      :modal-append-to-body="true"
      :size="600"
      :wrapperClosable="false"
      @close="edittaskdrawer = false"
    >
      <div class="edittask-form">
        <el-form :model="ruleForm" :rules="rules" ref="ruleForm" label-width="100px">
          <el-form-item v-if="ruleForm.id" label="任务ID" prop="code">
            <el-input v-model="ruleForm.id" disabled size="small" />
          </el-form-item>
          <el-form-item label="任务名称" prop="code">
            <el-input v-model="ruleForm.code" size="small" />
          </el-form-item>
          <el-form-item label="中文描述" prop="name">
            <el-input v-model="ruleForm.name" size="small" />
          </el-form-item>
          <el-form-item label="描述">
            <el-input v-model="ruleForm.content" type="textarea" size="small" />
          </el-form-item>
        </el-form>
      </div>
      <div class="footbtns">
        <el-button class="cancel" size="small" @click="edittaskdrawer = false">取 消</el-button>
        <el-button type="primary" size="small" @click="submitForm('ruleForm')">保 存</el-button>
      </div>
    </el-drawer>
    <!-- 备份日志 -->
    <el-dialog title="备份日志" custom-class="backuplog-dialog" :visible.sync="backupLogVisible">
      <el-table :data="logTableData" :max-height="logMaxHeight" size="small" stripe border>
        <el-table-column prop="createTime" label="备份开始时间" min-width="160"> </el-table-column>
        <el-table-column prop="finishTime" label="备份完成时间" min-width="160"> </el-table-column>
        <el-table-column prop="sourceCnt" label="BI数据条数" min-width="140"></el-table-column>
        <el-table-column prop="backupCnt" label="数据库备份条数" min-width="140"></el-table-column>
      </el-table>
      <el-pagination
        layout="total,  prev, pager, next"
        :total="logpaging.availCnt"
        :page-size="logpaging.size"
        :page-sizes="[10, 20, 30]"
        :current-page="logpaging.index"
        @current-change="onLogPageChanged"
        style="margin-top: 10px;"
      ></el-pagination>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="backupLogVisible = false">关 闭</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import BI_config from '@/utils/config'
import {
  getDatabackupTaskList,
  postDatabackupTask,
  putDatabackupTask,
  deleteDatabackupTask,
  getDatabackupTaskSchema,
  postDatabackupTaskRefresh,
  getDatabackupLogList,
} from '@/api/details'

export default {
  name: 'detailbackup',
  components: {},
  data() {
    return {
      keywords: '',

      criteria: {
        keywords: '',
        paging: {},
      },
      maxHeight: 0,
      tableData: [],
      paging: {
        availCnt: 10,
        size: 10,
        index: 1,
      },
      sizes: [10, 20, 30],

      // 新增编辑任务
      edittask: '',
      edittaskdrawer: false,
      ruleForm: {
        code: '',
        name: '',
        content: '',
      },
      rules: {
        code: [{ required: true, message: '请输入任务名称', trigger: 'blur' }],
        name: [{ required: true, message: '请输入中文描述', trigger: 'blur' }],
      },

      // 备份日志
      backupLogVisible: false,
      logParams: {
        taskCode: '',
        paging: {
          size: 10,
          index: 0,
        },
      },
      logpaging: {
        availCnt: 10,
        size: 10,
        index: 1,
      },
      logTableData: [],
      logMaxHeight: 0,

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
    }),
  },
  async created() {
    this.$trackView({ system: 'BI', module: '分析模型', pageName: '明细查询列表', path: this.$route.path })

    this.initHeight()
    this.criteria.paging = {
      size: this.sizes[0],
      index: 1,
    }
    await this.getList()
  },
  methods: {
    async getList() {
      this.criteria.paging.index--
      let result = await getDatabackupTaskList(this.criteria)
      this.tableData = result.data.list
      this.paging = result.data.paging
      this.paging.index++
    },
    onInput(val) {
      this.criteria.keywords = val
      this.debounce()
    },
    addTask() {
      this.edittask = ''
      this.edittaskdrawer = true
    },
    editTask(row) {
      this.edittask = row
      this.ruleForm = _.cloneDeep(row)
      this.edittaskdrawer = true
    },
    onRedirect(row) {
      const projectID = this.$route.params.projectID
      this.$router.push({ path: `${BI_config.analysisProxy}/backupList/${projectID}/${row.id}` })
    },

    onSizeChanged(size) {
      this.criteria.paging.size = size
      this.debounce()
    },
    onPageChanged(page) {
      this.criteria.paging.index = page
      this.debounce()
    },
    onDelete(row) {
      this.$confirm(`确定删除当前数据备份任务?`, '提示', {
        dangerouslyUseHTMLString: true,
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(async () => {
        await deleteDatabackupTask(row.id)
        this.$message.success('删除成功')
        this.getList()
      })
    },
    async onSchema(row) {
      const res = await getDatabackupTaskSchema(row.id)
      if (!res) return
      const filename = this.getFilename(res)
      const blob = new Blob([res.data], { type: 'application/octet-stream' })
      const url = URL.createObjectURL(blob)
      const link = document.createElement('a')
      link.href = url
      link.download = filename
      link.click()
      URL.revokeObjectURL(url)
    },
    getFilename(res) {
      const str = res.headers['content-disposition']
      var regex = /filename\*=UTF-8''(.+)/
      var result = regex.exec(str)
      if (result !== null) {
        return decodeURIComponent(result[1])
      }
    },
    onRefresh(row) {
      this.$confirm(`报表备份数据刷新后将不可恢复，确定继续操作?`, '提示', {
        dangerouslyUseHTMLString: true,
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(async () => {
        await postDatabackupTaskRefresh(row.id)
        this.$message.success('刷新成功')
        this.getList()
      })
    },
    // 备份日志
    onBackupLog(row) {
      this.logParams.taskCode = row.code
      this.logParams.paging = {
        size: this.sizes[0],
        index: 1,
      }
      this.backupLogVisible = true
      this.getLogList()
    },
    getLogList() {
      this.logParams.paging.index--
      getDatabackupLogList(this.logParams).then(v => {
        this.logTableData = v.data.list
        this.logpaging.availCnt = v.data.paging.availCnt
      })
    },
    onLogPageChanged(page) {
      this.logParams.paging.index = page
      this.getLogList()
    },
    submitForm(formName) {
      this.$refs[formName].validate(valid => {
        if (valid) {
          let param = {
            code: this.ruleForm.code,
            name: this.ruleForm.name,
            content: this.ruleForm.content,
          }
          if (this.ruleForm.id) {
            param.id = this.ruleForm.id
            putDatabackupTask(param).then(v => {
              this.$message.success('修改成功')
              this.edittaskdrawer = false
              this.getList()
            })
          } else {
            postDatabackupTask(param).then(v => {
              this.$message.success('新增成功')
              this.edittaskdrawer = false
              this.getList()
            })
          }
        } else {
          return false
        }
      })
    },

    initHeight() {
      let height = document.documentElement.clientHeight
      this.maxHeight = height - 340
      this.logMaxHeight = height - 350
    },
  },
  mounted() {
    const _this = this
    window.onresize = function() {
      _this.initHeight()
    }
  },
}
</script>
<style lang="scss" scoped>
.detailBackups {
}
</style>
