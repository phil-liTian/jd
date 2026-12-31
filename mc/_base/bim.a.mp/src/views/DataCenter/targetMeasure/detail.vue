<template>
  <div class="app-main" v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>数据明细</h1>
      </div>
      <div class="page-main detailList">
        <div class="page-search">
          <div v-if="$commJs._point('BIM_F0044')" class="page-btn">
            <el-button type="primary" class="addbtn" size="large" @click="showAddDialog()">+添加目标值数据</el-button>
            <el-button type="primary" class="addbtn" size="large" @click="openUploadDialog">批量导入</el-button>
            <el-button type="primary" class="addbtn" size="large" @click="batchDelete()">批量删除</el-button>
          </div>
          <div class="search-r">
            <el-select v-model="params.mallID" size="large" style="margin: 0 16px 0 0;" filterable clearable placeholder="请选择项目" @change="onSearch()">
              <el-option v-for="item in malls" :key="item.id" :label="item.name" :value="item.id" />
            </el-select>
            <el-date-picker
              v-model="params.timeRange"
              value-format="yyyy-MM-dd"
              type="daterange"
              size="large"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              @change="onSearch"
            >
            </el-date-picker>
          </div>
        </div>
        <div class="group_target">
          <span>{{ targetMeasure.groupName }} - {{ targetMeasure.nameCN }}</span>
        </div>
        <el-table :data="dataList" border style="width: 100%" @selection-change="handleSelectionChange">
          <el-table-column v-if="$commJs._point('BIM_F0044')" type="selection" width="55"> </el-table-column>
          <el-table-column label="项目名称" min-width="180" prop="mallName" />
          <el-table-column label="事件发生时间" min-width="180" prop="eventTime" />
          <el-table-column label="目标值" min-width="200" prop="measureValue" />
          <el-table-column align="center" fixed="right" label="操作" v-if="$commJs._point('BIM_F0044')" width="120">
            <template slot-scope="scope">
              <div class="operation">
                <el-button type="text" @click="showEditDialog(scope.row)">编辑</el-button>
                <el-button type="text" @click="deleteDetail(scope.row)">删除</el-button>
              </div>
            </template>
          </el-table-column>
        </el-table>
        <el-pagination
          :current-page="paging.index"
          :page-sizes="paging.sizes"
          :page-size="paging.size"
          layout="total, sizes, prev, pager, next, jumper"
          :total="paging.total"
          @size-change="handleSizeChange"
          @current-change="handleCurrentChange"
        />
      </div>
      <div v-if="editDialogVisible" class="editDialog">
        <el-dialog :destroy-on-close="true" :title="editDialogTitle" :close-on-click-modal="false" :visible.sync="editDialogVisible" width="30%">
          <el-form ref="detailModel" :model="detailModel" :rules="detailModelRules" label-width="120px" size="small" status-icon>
            <el-form-item label="项目名称" prop="mallID">
              <el-select v-model="detailModel.mallID" style="width: 100%;" size="small" filterable placeholder="请选择项目">
                <el-option v-for="item in malls" :key="item.id" :label="item.name" :value="item.id" />
              </el-select>
            </el-form-item>
            <el-form-item label="事件发生时间" prop="eventTime">
              <el-date-picker v-model="detailModel.eventTime" style="width:100%" type="date" value-format="yyyy-MM-dd" placeholder="事件发生时间">
              </el-date-picker>
            </el-form-item>
            <el-form-item label="目标值" prop="measureValue">
              <el-input v-model="detailModel.measureValue" size="small" clearable />
            </el-form-item>
          </el-form>
          <span slot="footer" class="dialog-footer">
            <el-button size="small" @click="closeEditDialog">取 消</el-button>
            <el-button size="small" type="primary" @click="submitForm('detailModel')">保 存</el-button>
          </span>
        </el-dialog>
      </div>
      <div v-if="uploadDialogVisible" class="uploadDialog">
        <el-dialog
          title="批量导入"
          :destroy-on-close="true"
          :close-on-click-modal="false"
          :visible.sync="uploadDialogVisible"
          :before-close="closeUploadDialog"
          width="30%"
        >
          <el-form ref="uploadModel" :model="uploadModel" :rules="uploadModelRules" label-width="120px" size="small">
            <el-form-item label="集团名称" prop="measureValue">
              <span>{{ targetMeasure.groupName }}</span>
            </el-form-item>
            <el-form-item label="经营目标值" prop="measureValue">
              <span>{{ targetMeasure.nameCN }}</span>
            </el-form-item>
            <el-form-item label="项目名称" prop="mallID">
              <el-select v-model="uploadModel.mallID" style="width: 100%;" size="small" filterable placeholder="请选择项目">
                <el-option v-for="item in malls" :key="item.id" :label="item.name" :value="item.id" />
              </el-select>
            </el-form-item>
            <el-form-item label="选择文件" prop="files">
              <div class="file_upload">
                <el-upload
                  ref="upload"
                  action="/api/ExcelImport/checkExcelHeaderAndTime"
                  :multiple="false"
                  accept=".xlsx,.xls"
                  :auto-upload="false"
                  :file-list="uploadModel.files"
                  :with-credentials="true"
                  :on-change="onSelectFile"
                  :on-remove="onRemoveFile"
                  :http-request="uploadSectionFile"
                >
                  <el-button size="small" type="text">+上传文件</el-button>
                  <div slot="tip" class="el-upload__tip el-upload__tip_btn"><el-button type="text" @click="onDownLoadTemplate">+下载模板</el-button></div>
                </el-upload>
              </div>
              <div class="el-uploadtip upload_tip">Excel文件大小不能超过50M, xls等老版本Excel文件大小不能超过5M。</div>
            </el-form-item>
          </el-form>
          <span slot="footer" class="dialog-footer">
            <el-button size="mini" @click="closeUploadDialog">取 消</el-button>
            <el-button size="mini" type="primary" @click="submitUpload('uploadModel')">保 存</el-button>
          </span>
        </el-dialog>
      </div>
    </div>
  </div>
</template>

<script>
import {
  getMalls,
  addTargetMeasureDetail,
  updateTargetMeasureDetail,
  targetMeasureDetailValidate,
  deleteTargetMeasureDetail,
  getTargetMeasureDetails,
  getTargetMeasure,
  saveFile,
  checkfile,
} from '../../../api/targetMeasureApi'
import BI_config from '@/utils/config'
import moment from 'moment'
export default {
  name: 'TargetValueDetail',
  components: {},
  data() {
    let vm = this
    return {
      loadingText: '',
      loading: false,
      targetMeasure: {},
      measureCode: this.$route.params.code,
      dataList: [],
      timer: null,
      malls: [],
      multipleSelection: [],
      detailModel: {
        id: '',
        measureCode: this.$route.params.code,
        mallID: '',
        eventTime: '',
        measureValue: '',
      },
      uploadModel: {
        files: [],
        mallID: '',
      },
      detailModelRules: {
        mallID: [
          {
            validator: (rule, value, callback) => {
              let model = vm.detailModel
              if (!model.mallID) {
                callback('请选择项目')
                return
              }
              if (model.eventTime.trim()) {
                this.$refs.detailModel.validateField('eventTime')
              }
              callback()
            },
            required: true,
            trigger: 'change',
          },
        ],
        eventTime: [
          { required: true, message: '请选择事件发生时间', trigger: 'change' },
          {
            validator: (rule, value, callback) => {
              let model = vm.detailModel
              if (!model.eventTime) {
                callback('请选择事件发生时间')
                return
              }
              if (!model.mallID) {
                callback()
                return
              }
              return targetMeasureDetailValidate(model).then(res => {
                if (res.data == false) {
                  callback('已存在相同时间的目标值数据')
                } else {
                  callback()
                }
              })
            },
            required: true,
            trigger: 'change',
          },
        ],
        measureValue: [
          { required: true, message: '请输入目标值', trigger: 'change' },
          {
            validator: (rule, value, callback) => {
              let pattern = /^-?((0|([1-9][0-9]*))([.]([0-9]+))?)$/
              if (!pattern.test(value)) {
                callback('仅限输入数值(包括正数、负数、小数、整数)')
              } else {
                callback()
              }
            },
            required: true,
            trigger: 'blur',
          },
        ],
      },
      uploadModelRules: {
        mallID: [{ required: true, message: '请选择项目', trigger: 'change' }],
        files: [{ required: true, message: '请上传文件', trigger: 'change' }],
      },
      editDialogVisible: false,
      editDialogTitle: '',
      uploadDialogVisible: false,
      params: {
        mallID: null,
        timeRange: [],
      },
      paging: {
        sizes: [10, 20, 30],
        size: 0,
        index: 1,
        total: 0,
      },
    }
  },

  mounted() {},
  async created() {
    this.loading = true
    this.paging.size = this.paging.sizes[0]
    let aWeekAgo = moment().add('d', -7)
    let defaultStart = `${aWeekAgo.year()}-${aWeekAgo.month() + 1}-${aWeekAgo.date()}`
    let defaultEnd = `${moment().year()}-${moment().month() + 1}-${moment().date()}`
    this.params.timeRange = [defaultStart, defaultEnd]

    let mallRes = await getMalls({ targetmeasurecode: this.measureCode })
    mallRes.data.forEach(x => {
      x.name = `${x.name}(${x.id})`
    })
    this.malls = mallRes.data

    let targetMeasureRes = await getTargetMeasure({ code: this.measureCode })
    if (!targetMeasureRes.data) {
      this.$message({
        message: '经营目标值不存在',
        type: 'warning',
      })
      this.loading = false
      return
    }
    this.targetMeasure = targetMeasureRes.data
    await this.getDataList()
    this.loading = false
  },

  methods: {
    onInput() {
      if (this.timer != null) clearTimeout(this.timer)
      let self = this
      this.timer = setTimeout(() => {
        self.onSearch()
      }, 1000)
    },

    onSearch() {
      this.paging.index = 1
      this.getDataList()
    },

    async getDataList() {
      this.loading = true
      let param = {
        measureCode: this.measureCode,
        mallID: this.params.mallID || 0,
        paging: {
          index: this.paging.index - 1,
          size: this.paging.size,
        },
      }
      if (this.params.timeRange && this.params.timeRange.length == 2) {
        param.timeRange = {
          start: moment(this.params.timeRange[0]).format('YYYY-MM-DD 00:00:00'),
          end: moment(this.params.timeRange[1]).format('YYYY-MM-DD 23:59:59'),
        }
      }
      let res = await getTargetMeasureDetails(param)
      let dataList = res.data.list
      dataList.forEach(x => {
        let matched = this.malls.find(g => g.id == x.mallID)
        x.mallName = matched.name
      })
      this.dataList = dataList
      this.paging.total = res.data.paging.availCnt
      this.loading = false
    },

    handleSelectionChange(val) {
      this.multipleSelection = val
    },

    handleSizeChange(size) {
      this.paging.size = size
      this.paging.index = 1
      this.getDataList()
    },

    handleCurrentChange(index) {
      this.paging.index = index
      this.getDataList()
    },

    async showAddDialog() {
      this.editDialogTitle = '新增目标值数据'
      this.editDialogVisible = true
    },

    async showEditDialog(row) {
      this.editDialogTitle = '编辑目标值数据'
      Object.assign(this.detailModel, row)
      this.editDialogVisible = true
    },

    onDownLoadTemplate() {
      window.location.href = `${BI_config.bimapi}/targetMeasure/template`
    },

    async submitForm(formName) {
      let self = this
      await self.$refs[formName].validate(async valid => {
        if (valid) {
          try {
            self.detailModel.measureCode = self.measureCode
            self.detailModel.measureValue = self.detailModel.measureValue.toString().trim()
            if (self.detailModel.id) {
              await updateTargetMeasureDetail(self.detailModel)
              self.$message.success('修改成功！')
            } else {
              await addTargetMeasureDetail(self.detailModel)
              self.$message.success('新增成功！')
            }
            self.onSearch()
            self.closeEditDialog()
            self.loading = false
          } catch (error) {
            self.loading = false
          }
        } else {
          console.log('error submit!!')
          return false
        }
      })
    },

    async deleteDetail(row) {
      this.$confirm(`确定要删除该经营目标值数据吗？`, '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(async () => {
          await deleteTargetMeasureDetail({ ids: [row.id] })
          await this.onSearch()
        })
        .catch(() => {})
    },

    async batchDelete() {
      if (this.multipleSelection.length == 0) {
        this.$message({
          message: '请先选择需要删除的目标值！',
          type: 'warning',
        })
        return
      }
      this.$confirm(`确定要删除选择的目标值数据吗？`, '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(async () => {
          await deleteTargetMeasureDetail({ ids: this.multipleSelection.map(x => x.id) })
          await this.onSearch()
        })
        .catch(() => {})
    },

    closeEditDialog() {
      this.editDialogVisible = false
      this.detailModel = {
        id: '',
        measureCode: this.measureCode,
        mallID: '',
        eventTime: '',
        measureValue: '',
      }
    },

    openUploadDialog() {
      this.uploadModel.files = []
      this.uploadDialogVisible = true
    },

    closeUploadDialog() {
      this.uploadModel.files = []
      this.uploadModel.mallID = null
      this.uploadDialogVisible = false
    },

    onSelectFile(files, fileList) {
      this.uploadModel.files = fileList.slice(-1)
    },

    onRemoveFile() {
      this.uploadModel.files = []
    },

    async submitUpload(formName) {
      let self = this
      await self.$refs[formName].validate(async valid => {
        if (valid) {
          self.$refs.upload.submit()
        } else {
          console.log('error submit!!')
          return false
        }
      })
    },
    async uploadSectionFile(params) {
      let self = this
      self.loading = true
      self.loadingText = '导入数据正在校验中，先不要离开，马上就好~'
      self.$forceUpdate()
      let file = params.file
      let limit = file.name.endsWith('.xls') ? 5 : 50
      var isGt = file.size / 1024 / 1024 > limit
      if (isGt) {
        self.uploadModel.files = []
        self.$refs.upload.uploadFiles = []
        self.$message.error('Excel文件大小不能超过50M, xls等老版本Excel文件大小不能超过5M。')
        self.loading = false
        self.loadingText = ''
        return
      }
      let formData = new FormData()
      formData.append('file', file)
      formData.append('mallID', self.uploadModel.mallID)
      formData.append('measureCode', self.measureCode)
      try {
        await self.upload(formData)
      } catch (error) {
        self.loading = false
        self.closeUploadDialog()
      } finally {
        self.loading = false
        self.closeUploadDialog()
      }
    },

    async upload(formData) {
      let self = this
      let res = await checkfile(formData)
      if (res.data.headerErrorMsg || res.data.bodyErrorMsg) {
        self.$message({
          showClose: true,
          message: res.data.headerErrorMsg || res.data.bodyErrorMsg,
          type: 'error',
        })
        return
      }
      if (res.data.dupInExcel) {
        self.$message({
          showClose: true,
          message: 'Excel文件中存在相同的数据，请检查文件',
          type: 'error',
        })
        return
      }
      if (res.data.dupInDb) {
        self
          .$confirm(`该项目已存在同一时间相同的经营目标值数据，确定要用正在上传的数据替换它吗？`, '提示', {
            confirmButtonText: '确定',
            cancelButtonText: '取消',
            type: 'warning',
          })
          .then(async () => {
            self.loadingText = ''
            formData.append('coverDB', true)
            await saveFile(formData)
            await self.onSearch()
            self.uploadDialogVisible = false
            self.closeUploadDialog()
          })
          .catch(() => {
            self.closeUploadDialog()
          })
        return
      }
      self.closeUploadDialog()
      await saveFile(formData)
      self.$message.success('保存成功！')
      await self.onSearch()
    },
  },
}
</script>
<style lang="scss">
.editDialog {
  .display_tip {
    color: red;
  }
}
.uploadDialog {
  .file_upload {
    display: inline-block;
    margin-right: 10px;
  }
  .el-uploadtip {
    line-height: normal;
    font-size: 10px;
  }
  .el-upload__tip_btn {
    display: inline-block;
    margin-left: 10px;
    margin-top: 0px !important;
  }
}
</style>

<style lang="scss" scoped>
.detailList {
  .search-r {
    .el-date-editor,
    .el-input {
      width: 250px !important;
    }
  }

  .div_col {
    display: inline-block;
    &:nth-child(1) {
      margin-right: 300px;
    }
    .item {
      display: flex;
      line-height: 20px;
      &:nth-child(1) {
        margin-bottom: 8px;
      }
      label {
        width: 80px;
        text-align: right;
        color: #7b829e;
      }
    }
    .event_list {
      display: flex;
      div {
        span {
          display: inline-block;
          border: solid 1px #e7e1cd;
          background-color: #ecf5ff;
          border-radius: 16px;
          text-align: center;
          margin-right: 10px;
          padding: 3px 5px;
        }
      }
    }
  }
  .group_target {
    margin-bottom: 10px;
    span {
      color: #7b829e;
    }
  }
  .operation {
    display: flex;
    justify-content: space-evenly;
  }
}
:deep(.el-button) {
  height: fit-content;
}
</style>
