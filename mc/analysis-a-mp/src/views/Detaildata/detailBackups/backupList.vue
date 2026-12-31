<template>
  <div class="page-content editDetail">
    <div class="home-top dis_flex" :style="{ width: 'calc(100% - 30px)' }">
      <h2>
        备份报表列表<span v-if="taskInfo">（{{ taskInfo.name }}）</span>
      </h2>
    </div>
    <div class="page-container">
      <div class="actions">
        <el-button class="outline" size="small" round @click="addBackup"><i class="plusicon">+</i>新建备份报表</el-button>
      </div>
      <div class="page-table">
        <el-table :data="tableData" :max-height="maxHeight" size="small" stripe border>
          <el-table-column prop="id" label="报表ID" width="90">
            <template slot-scope="scope">
              <el-button type="text" size="medium" @click.native.prevent="onRedirect(scope.row)">{{ scope.row.id }}</el-button>
            </template>
          </el-table-column>
          <el-table-column prop="nameCN" label="报表名称"> </el-table-column>
          <el-table-column prop="actor" label="明细类型" align="left">
            <template slot-scope="scope">
              <span v-if="scope.row.actor == 'EntityProperty'">用户明细</span>
              <span v-if="scope.row.actor == 'EventProperty'">事件明细</span>
              <span v-if="scope.row.actor == 'EventMeasuresGroupByEntity'">用户明细 + 事件指标</span>
            </template>
          </el-table-column>
          <el-table-column prop="content" label="描述" align="left"> </el-table-column>
          <el-table-column prop="updateTime" label="更新时间" width="160"> </el-table-column>
          <el-table-column prop="updater" label="更新人" width="140"></el-table-column>
          <el-table-column label="操作" fixed="right" width="120">
            <template slot-scope="scope">
              <el-button type="text" size="medium" @click.native.prevent="onDelete(scope.row)">删除</el-button>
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
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import BI_config from '@/utils/config'
import { getDatabackupTask, getDatabackupBookmarkList, deleteDatabackupTask } from '@/api/details'
import { deleteBookmark } from '@/api/bi'

export default {
  name: 'detailbackup',
  components: {},
  data() {
    return {
      taskInfo: '',
      criteria: {
        taskID: '',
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
    ...mapState({}),
  },
  async created() {
    this.$trackView({ system: 'BI', module: '分析模型', pageName: '明细查询列表', path: this.$route.path })

    this.initHeight()
    this.criteria.taskID = this.$route.params.taskId
    this.criteria.paging = {
      size: this.sizes[0],
      index: 1,
    }
    this.getTaskDetail()
    await this.getList()
  },
  methods: {
    getTaskDetail() {
      getDatabackupTask(this.criteria.taskID).then(v => {
        this.taskInfo = v.data
      })
    },
    async getList() {
      this.criteria.paging.index--
      let result = await getDatabackupBookmarkList(this.criteria)
      this.tableData = result.data.list
      this.paging = result.data.paging
      this.paging.index++
    },
    addBackup() {
      const projectID = this.$route.params.projectID
      const taskId = this.$route.params.taskId
      this.$router.push({ path: `${BI_config.analysisProxy}/editDetail/${projectID}`, query: { backupID: taskId } })
    },
    onRedirect(row) {
      const projectID = this.$route.params.projectID
      const taskId = this.$route.params.taskId
      this.$router.push({ path: `${BI_config.analysisProxy}/editDetail/${projectID}/${row.id}`, query: { backupID: taskId } })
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
        await deleteBookmark(row.id)
        this.$message.success('删除成功')
        this.getList()
      })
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
      this.maxHeight = height - 400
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
.home-top {
  span {
    font-weight: normal;
    font-size: 16px;
  }
}
</style>
<style lang="scss">
.backuplog-dialog {
  .el-dialog__body {
    padding-bottom: 5px;
  }
}
</style>
