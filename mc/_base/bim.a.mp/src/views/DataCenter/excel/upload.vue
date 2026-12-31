<template>
  <div class="app-main" v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>Excel上传文件</h1>
      </div>
      <div class="page-main">
        <div class="step-item">
          <h3>
            <span>STEP1：添加数据表</span>
          </h3>
          <div class="step-main">
            <div class="row-item">
              <label>项目名称：</label>
              <el-select v-model="mallID" filterable size="small" placeholder="请选择项目">
                <el-option v-for="(item, index) in mallOptions" :key="index" :label="item.label" :value="item.value" />
              </el-select>
            </div>
            <div class="row-item">
              <label v-if="category == 'event'">事件类型：</label>
              <label v-if="category == 'entity'">实体类型：</label>
              <el-select v-model="code" filterable size="small" placeholder="请选择类型">
                <el-option v-for="item in dataTypes" :key="item.code" :label="item.nameCN" :value="item.code" />
              </el-select>
              <el-button v-if="code" type="text" @click="onDownLoadTemplate">下载模板</el-button>
            </div>
            <div class="row-item">
              <label>选择文件：</label>
              <el-upload
                ref="upload"
                action="/api/ExcelImport/checkExcelHeaderAndTime"
                :multiple="false"
                accept=".xlsx"
                :auto-upload="false"
                :file-list="fileList"
                :with-credentials="true"
                :on-change="onSelectFile"
                :on-remove="onRemoveFile"
                :http-request="uploadSectionFile"
              >
                <el-button size="small" type="text">+ 点击上传文件</el-button>
                <div class="el-upload__tip el-uploadtip">（Excel文件大小不能超过2M。）</div>
              </el-upload>
            </div>
            <div class="row-item ">
              <el-button class="nextbtn" size="small" type="primary" v-if="!step2visible" @click="submitUpload">下一步</el-button>
            </div>
          </div>
        </div>
        <div v-if="step2visible" class="step-item">
          <h3>
            <span>STEP2：确认数据表信息</span>
          </h3>
          <div class="step-main">
            <div class="tips">最多可预览30行数据</div>
            <el-table v-if="previewData.columns.length > 0" :data="previewData.rows" size="small" border max-height="500px" style="width: 100%">
              <el-table-column type="index" fixed="left" width="50" />
              <el-table-column
                v-for="column in previewData.columns"
                :key="column.value"
                :prop="column.value"
                :label="column.label"
                :min-width="colwidth(column.label)"
                align="center"
              >
                <template slot="header" slot-scope="scope">
                  <span>{{ column.label }}</span
                  ><br />
                  <i style="font-size: 10px;color: #5e6a828a;">{{ column.dataType }}</i>
                </template>
                <template slot-scope="scope">
                  <div v-if="scope.row[column.label].cellComment" style="color:#f56c6c;">
                    <el-tooltip effect="dark" :content="scope.row[column.label].cellComment" placement="right">
                      <span v-if="scope.row[column.label].cellValue"> {{ scope.row[column.label].cellValue }} <i class="iconfont iconwenhao"/></span>
                      <span v-else style="color: #c0c4cc;"> {{ scope.row[column.label].cellComment }} <i class="iconfont iconwenhao"/></span>
                    </el-tooltip>
                  </div>
                  <div v-else>
                    {{ scope.row[column.label].cellValue }}
                  </div>
                </template>
              </el-table-column>
            </el-table>
            <el-button class="save" size="small" type="primary" @click="saveFile">保 存</el-button>
          </div>
        </div>

        <el-dialog :close-on-click-modal="false" title="提示" :visible.sync="importModeDialogVisible" width="35%">
          <div v-if="category == 'event'" style="margin-left: 40px;">
            <span>数据库中已经存在相同的事件数据，请选择导入机制</span>
            <div style="margin-top: 20px">
              <el-radio v-model="importMode" label="Overwrite">覆盖</el-radio>
              <el-radio v-model="importMode" label="Into">追加</el-radio>
            </div>
          </div>
          <span slot="footer" class="dialog-footer">
            <el-button size="small" @click="closeImportModeDialog">取 消</el-button>
            <el-button size="small" type="primary" @click="importModeConfirm()">确 定</el-button>
          </span>
        </el-dialog>
      </div>
    </div>
  </div>
</template>
<script>
import { getUserMalls, getExcelImportDataTypes, checkExcelFile, saveFile } from '../../../api/api'
import BI_config from '@/utils/config'
export default {
  name: 'ExcelUpload',
  components: {},
  data() {
    return {
      category: this.$route.params.category,
      loading: false,
      step2visible: false,
      excelRowHasError: false,
      importModeDialogVisible: false,
      fileList: [],
      mallOptions: [],
      malls: [],
      mallID: '',
      dataTypes: [],
      code: '',
      importMode: 'Overwrite',
      formData: null,
      previewData: {
        columns: [],
        rows: [],
      },
      excelImportTask: {
        mallID: '',
        code: '',
        eventName: '',
        fileName: '',
        filePath: '',
        importCount: 0,
        previewData: [],
      },
      loadingText: '',
    }
  },
  created() {
    this.init()
  },
  methods: {
    async init() {
      this.loading = true
      if (this.category == 'event') {
        this.importMode = 'Into'
      } else {
        this.importMode = 'Overwrite'
      }
      await this.getMallList()
      this.loading = false
      this.getDataTypes()
    },

    async getMallList() {
      let res = await getUserMalls()
      this.malls = res.data
      this.mallOptions = res.data.map(x => ({ label: `${x.name}(${x.id})`, value: x.id }))
    },

    async getDataTypes() {
      let res = await getExcelImportDataTypes(this.category)
      this.dataTypes = res.data
    },

    submitUpload() {
      let self = this
      if (!this.mallID) {
        this.$message('请选择项目!')
        return
      }
      if (!this.code) {
        this.$message('请选择事件类型!')
        return
      }
      if (this.fileList.length == 0) {
        this.$message('请选择上传文件!')
        return
      }
      if (self.formData) {
        self.upload(self.formData)
      } else {
        this.$refs.upload.submit()
      }
    },

    onSelectFile(file, fileList) {
      if (file && this.fileList.length == 1 && file.name == this.fileList[0].name) {
        return
      }
      this.formData = null
      this.fileList = fileList.slice(-1)
      this.excelImportTask = {}
      this.step2visible = false
      this.excelRowHasError = false
      this.previewData = {
        columns: [],
        rows: [],
      }
    },

    onRemoveFile() {
      this.formData = null
      this.fileList = []
      this.excelImportTask = {}
      this.step2visible = false
      this.excelRowHasError = false
      this.previewData = {
        columns: [],
        rows: [],
      }
    },

    colwidth(v) {
      if (v == 'time') return 103
      let $span = document.createElement('span')
      document.body.appendChild($span)
      $span.innerText = v
      let w = $span.offsetWidth + 40
      document.body.removeChild($span)
      return w > 120 ? w : 120
    },

    onDownLoadTemplate() {
      window.location.href = `${BI_config.bimapi}/dataCenter/excel/download/${this.category}/template?code=${this.code}`
    },

    async uploadSectionFile(params) {
      let self = this
      self.loading = true
      self.loadingText = '导入数据正在校验中，先不要离开，马上就好~'
      self.$forceUpdate()
      let file = params.file
      let filename = file.name
      var isGt2M = file.size / 1024 / 1024 > 2
      if (isGt2M) {
        self.fileList = []
        self.$refs.upload.uploadFiles = []
        self.$message.error('Excel文件大小不能超过2M')
        self.loading = false
        self.loadingText = ''
        return
      }
      self.excelImportTask.fileName = filename
      let formData = new FormData()
      formData.append('file', file)
      formData.append('code', self.code)
      formData.append('fileName', filename)
      formData.append('mallID', self.mallID)
      formData.append('category', self.category)
      try {
        await self.upload(formData)
      } catch (error) {
        this.fileList = []
        self.loading = false
        self.loadingText = ''
      }
    },

    async importModeConfirm() {
      this.importModeDialogVisible = false
      this.excelImportTask.importMode = this.importMode
      this.step2visible = true
    },

    closeImportModeDialog() {
      this.importModeDialogVisible = false
    },

    downErrorFile() {
      let url = `${BI_config.bimapi}/dataCenter/excel/download/error/file?filePath=${this.excelImportTask.filePath}&fileName=${this.excelImportTask.fileName}`
      this.$confirm(`导入数据有误，请点击【下载】查看问题数据，修改后重新上传！`, '提示', {
        confirmButtonText: '下载',
        closeOnClickModal: false,
        type: 'warning',
        showCancelButton: false,
      })
        .then(() => {
          window.location.href = url
        })
        .catch(() => {})
    },

    async saveFile() {
      if (this.excelRowHasError) {
        this.downErrorFile()
        return
      }
      this.loading = true
      this.loadingText = '数据保存中，先不要离开，马上就好~'
      await saveFile(this.excelImportTask)
      this.loading = false
      this.$message.success('保存成功')
      this.$router.push({ path: `${BI_config.manageProxy}/manage/dataCenter/import/excel/files?category=${this.category}` })
    },

    async upload(formData) {
      let self = this
      self.formData = formData
      try {
        let res = await checkExcelFile(formData)
        if (res.data.headerErrorMsg) {
          self.$message({
            showClose: true,
            message: res.data.headerErrorMsg,
            type: 'error',
          })

          return
        } else if (res.data.rowCount == 0) {
          self.$message.error('上传Excel文件没有数据')
          return
        } else if (res.data.dupInExcel) {
          self.$message({
            showClose: true,
            message: 'Excel文件中存在相同的数据，请检查文件',
            type: 'error',
          })
          return
        } else {
          self.excelImportTask.importMode = self.importMode
          self.excelImportTask.importCount = res.data.rowCount
          self.excelImportTask.previewData = res.data.previewData
          self.excelImportTask.filePath = res.data.filePath
          self.excelImportTask.mallID = self.mallID
          self.excelImportTask.category = self.category
          self.excelImportTask.code = self.code
          let previewDataCopy = JSON.parse(JSON.stringify(res.data.previewData))
          previewDataCopy.rows = previewDataCopy.rows.map(x => {
            let obj = {}
            x.forEach(c => {
              obj[c.columnName] = c
            })
            return obj
          })
          self.previewData = previewDataCopy

          self.step2visible = true
          if (res.data.bodyErrorMsg) {
            self.excelRowHasError = true
          } else if (res.data.dupInDb) {
            self.importModeDialogVisible = true
            self.step2visible = false
          }
        }
        if (self.excelRowHasError) {
          self.downErrorFile()
        }
      } catch (error) {
        self.onRemoveFile()
      } finally {
        self.loading = false
        self.loadingText = ''
      }
    },
  },
}
</script>

<style lang="scss" scoped>
.page-main {
  .step-item {
    margin-bottom: 30px;
    > h3 {
      margin-bottom: 10px;
      border-bottom: 1px solid #dcdfe6;
      span {
        font-weight: normal;
        font-size: 14px;
        line-height: 32px;
        position: relative;
        display: inline-block;
        text-decoration: none;
        padding: 0 10px;
        z-index: 1;
        &::after {
          content: '';
          position: absolute;
          top: 0;
          left: 0;
          right: 0;
          bottom: 0;
          background: #eee;
          transform: perspective(15px) scale(1, 1) rotateX(4deg);
          -webkit-transform: perspective(15px) scale(1, 1) rotateX(4deg);
          z-index: -1;
          transform-origin: left;
          -webkit-transform-origin: left;
          border-radius: 5px 5px 0 0;
        }
      }
    }
  }
  .step-main {
    padding-left: 10px;
    margin-bottom: 10px;
    margin-top: 18px;
    > .tips {
      margin-bottom: 10px;
    }
    .row-item {
      margin-bottom: 10px;
      > label {
        font-size: 14px;
        line-height: 32px;
        margin-right: 10px;
        float: left;
      }
      > .el-input,
      .el-select {
        width: 200px;
        margin-right: 5px;
      }

      .nextbtn {
        margin-top: 10px;
        margin-left: 82px;
      }
    }
    .el-table {
      .cell {
        div {
          white-space: nowrap;
        }
      }
    }
    .save {
      margin-left: 70px;
      margin-top: 35px;
    }
  }
}
</style>
<style lang="scss">
.row-item {
  .el-upload {
    display: block;
    text-align: left;
    .el-uploadtip {
      margin-left: 10px;
      font-size: 12px;
      display: inline-block;
      color: #7b829e;
    }
  }
  .el-upload-list {
    margin-left: 77px;
    display: inline-block;
    li {
      line-height: none;
      padding: 5px 0;
      .el-upload-list__item-name {
        display: inline-block;
      }
      .el-icon-close {
        top: 8px;
      }
    }
  }
}
</style>
