<template>
  <div class="home tagimport">
    <div class="home-top dis_flex" :style="{ width: closeLeft ? 'calc(100% - 0px)' : 'calc(100% - 0px)' }">
      <h2>Excel导入打标签</h2>
    </div>

    <div class="body">
      <div class="content" v-if="$commonJs._point('BI_F0025')">
        <el-radio-group v-model="content">
          <el-radio label="_mobile">手机号</el-radio>
          <!-- <el-radio label="_membercard_id">会员卡号</el-radio>
          <el-radio label="_shop_name">店铺名</el-radio> -->
        </el-radio-group>
      </div>
      <div class="upload" v-if="$commonJs._point('BI_F0025')">
        <el-upload
          ref="upload"
          action
          accept=".xlsx, .xls"
          :multiple="false"
          :file-list="files"
          :on-change="onFileChange"
          :auto-upload="false"
          :http-request="onFileUpload"
          :with-credentials="true"
        >
          <el-button slot="trigger" class="select-file outline" size="small" round>选取文件</el-button>
          <el-button type="text" size="small" slot="trigger" class="download-file" @click.native.prevent="onFileDownload">下载模板</el-button>
          <span class="filename">{{ filename }}</span>
          <div class="exceltips">Excel文件上传必须严格按照下载模板样式（Excel表头不能修改、表格中不能填写多列数据），否则保存标签失败！</div>
          <div class="confirm">
            <el-button size="small" type="primary" round @click="uplaod">提交</el-button>
          </div>
        </el-upload>
      </div>

      <div class="table" v-if="list && paging">
        <el-table :data="list" stripe border>
          <el-table-column prop="filename" label="文件名"></el-table-column>
          <el-table-column label="文件内容" align="left" width="160">
            <template slot-scope="scope">{{ getFileDecription(scope.row.content) }}</template>
          </el-table-column>
          <el-table-column prop="creator" label="更新人" width="160"></el-table-column>
          <el-table-column prop="createTime" label="数据上传时间" width="160"></el-table-column>
          <el-table-column label="操作" fixed="right" width="160">
            <template slot-scope="scope">
              <el-button
                v-if="$commonJs._point('BI_F0026')"
                type="text"
                size="medium"
                :disabled="scope.row.labelID > 0"
                @click.native.prevent="onFileImportConfirm(scope.row)"
                >保存为标签</el-button
              >

              <el-button v-if="$commonJs._point('BI_F0027')" type="text" size="medium" @click.native.prevent="onDeleteFile(scope.row)">删除</el-button>
            </template>
          </el-table-column>
        </el-table>
        <el-pagination
          layout="total, sizes, prev, pager, next"
          :total="paging.availCnt"
          :page-size="paging.size"
          :page-sizes="sizes"
          :current-page="paging.index + 1"
          @size-change="onSizeChanged"
          @current-change="onPageChanged"
        ></el-pagination>
      </div>
    </div>

    <el-dialog
      class="label-dialog thmemBottomMenu"
      width="600px"
      title="保存为标签"
      :visible.sync="visible"
      :append-to-body="true"
      :close-on-click-modal="false"
    >
      <div class="dialog-body">
        <el-form :model="spec" :rules="rules" ref="ruleForm" label-position="left" label-width="120px">
          <el-form-item prop="nameCN" label="标签名称">
            <el-input size="medium" autocomplete="off" maxlength="30" placeholder="30字以内" v-model="spec.nameCN" style="width: 400px;"></el-input>
          </el-form-item>
          <el-form-item prop="labelCategoryID" label="标签分类">
            <el-cascader
              v-model="spec.labelCategoryID"
              :options="labelCategories"
              :props="{ label: 'name', value: 'id', emitPath: false }"
              clearable
              style="display: block;width: 400px;"
            ></el-cascader>
            <!-- <el-select size="medium" v-model="spec.labelCategoryID" placeholder="请选择">
              <el-option v-for="option in labelCategories" :key="option.id" :label="option.name" :value="option.id"></el-option>
            </el-select> -->
          </el-form-item>
          <el-form-item label="标签描述">
            <el-input
              :rows="3"
              size="small"
              type="textarea"
              class="textarea"
              maxlength="100"
              placeholder="可输入备注信息，100字以内"
              v-model="spec.content"
              style="width: 400px;"
            ></el-input>
          </el-form-item>
        </el-form>
      </div>

      <div class="dialog-footer">
        <el-button size="small" class="cancel" @click="visible = false">取消</el-button>
        <el-button size="small" type="primary" @click="save('ruleForm')">保存</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import { getLabelFileList, uploadLabelFile, importLabelFile, deleteLabelFile, getTagCategoryDropdown } from '@/api/bi'
import { getCategoryCascading } from '@/api/tagtree'

export default {
  name: 'tagImport',
  data() {
    return {
      list: null,
      paging: null,
      visible: false,
      content: '_mobile',
      filename: '',
      criteria: {
        paging: {},
      },

      spec: {},
      files: [],
      sizes: [10, 20, 50, 100],
      fileLinks: [
        { content: '_mobile', description: '手机号', link: 'https://mallcoobiimg.oss-cn-shanghai.aliyuncs.com/bi_example_file/mobile.xls' },
        { content: '_shop_name', description: '店铺名', link: 'https://mallcoobiimg.oss-cn-shanghai.aliyuncs.com/bi_example_file/shopname.xls' },
        { content: '_membercard_id', description: '会员卡号', link: 'https://mallcoobiimg.oss-cn-shanghai.aliyuncs.com/bi_example_file/membercard.xls' },
      ],
      labelCategories: [],
      save: _.debounce(
        formName => {
          this.onFileImport(formName)
        },
        300,
        {
          trailing: true,
        }
      ),
      uplaod: _.debounce(
        () => {
          this.onFileUploadConfirm()
        },
        300,
        {
          trailing: true,
        }
      ),

      rules: {
        nameCN: [{ required: true, message: '标签名称不能为空', trigger: 'blur' }],
        labelCategoryID: [{ required: true, message: '请选择标签分类', trigger: 'blur' }],
      },
    }
  },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
    }),
  },
  methods: {
    async getList() {
      let result = await getLabelFileList(this.criteria)
      this.list = result.data.list
      this.paging = result.data.paging
    },
    onSizeChanged(size) {
      this.criteria.paging.size = size
      this.getList()
    },
    onPageChanged(page) {
      this.criteria.paging.index = page - 1
      this.getList()
    },
    getFileDecription: function(content) {
      var matched = this.fileLinks.find(x => x.content == content)
      return matched ? matched.description : ''
    },

    onFileChange(file) {
      if (file.size > 50 * 1024 * 1024) {
        this.$message.warning('Excel文件不能超过50MB')
        this.files = []
        this.filename = ''
        return
      }

      this.files = [file]
      this.filename = file.name
    },
    onFileDownload(e) {
      e.preventDefault()
      e.stopPropagation()
      let matched = this.fileLinks.find(x => x.content == this.content)
      location.href = matched.link
    },
    onFileUploadConfirm() {
      if (!this.$commonJs._point('BI_F0025')) {
        this.$alert(`您的权限不足`, '提示', {
          confirmButtonText: '我知道了',
        })
        return false
      }

      this.$refs.upload.submit()
    },
    async onFileImportConfirm(row) {
      if (!this.$commonJs._point('BI_F0026')) {
        this.$alert(`您的权限不足`, '提示', {
          confirmButtonText: '我知道了',
        })
        return false
      }

      const param = {
        actor: ['_mobile', '_membercard_id'].includes(row.content) ? 'user' : 'shop',
        labelType: 'custom',
      }
      let labelCategories = await getCategoryCascading(param)
      this.labelCategories = this.initLabels(labelCategories.data)

      this.visible = true
      this.spec = {
        actor: ['_mobile', '_membercard_id'].includes(row.content) ? 'user' : 'shop',
        nameCN: null,
        uniqueID: row.uniqueID,
        filename: row.filename,
        filepath: row.filepath,
        fileContent: row.content,
        labelCategoryID: null,
      }
    },
    onDeleteFile(row) {
      if (!this.$commonJs._point('BI_F0027')) {
        this.$alert(`您的权限不足, 无法删除`, '提示', {
          confirmButtonText: '我知道了',
        })
        return false
      }
      let that = this
      this.$confirm(`确认删除?`, '确认', {
        dangerouslyUseHTMLString: true,
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      }).then(async () => {
        let response = await deleteLabelFile(row.uniqueID)
        if (response.code == 200) {
          await that.getList()
        }
      })
    },
    async onFileUpload(params) {
      let that = this
      let formData = new FormData()
      formData.append('file', params.file)
      formData.append('content', that.content)

      let response = await uploadLabelFile(formData)
      if (response.code == 200) {
        that.files = []
        this.filename = ''
        await that.getList()
      }
    },
    async onFileImport(formName) {
      this.$refs[formName].validate(async valid => {
        if (valid) {
          if (!this.spec.labelCategoryID) {
            this.$message.warning('请填写标签分类')
            return
          }

          if (!this.spec.nameCN) {
            this.$message.warning('请填写标签名称')
            return
          }

          let nameValidation = this.$commonJs.containsSpecialCharacters(this.spec.nameCN)
          if (!nameValidation.isValid) {
            this.$message.warning(`标签名称不能包含${nameValidation.pattern}等特殊符号`)
            return
          }

          let response = await importLabelFile(this.spec)
          if (response.code == 200) {
            this.$message.success('保存成功')
            this.visible = false
            await this.getList()
          }
        }
      })
    },
    initLabels(list = []) {
      return list.map(node => {
        if (node.children.length) {
          const children = this.initLabels(node.children)
          return {
            ...node,
            children,
          }
        } else {
          return {
            ...node,
            children: null,
          }
        }
      })
    },
  },
  async created() {
    this.criteria.paging = {
      size: this.sizes[0],
    }
    await this.getList()

    // let labelCategories = await getTagCategoryDropdown()

    this.$trackView({ system: 'BI', module: '标签管理', pageName: this.$route.meta.name, path: this.$route.path })
  },
}
</script>

<style lang="scss" scoped>
.home {
  width: calc(100% - 40px) !important;
  position: relative;
  margin: 0 20px;
  .body {
    background: #fff;
    margin-bottom: 20px;
    padding: 60px 20px 20px;
    z-index: 222;
    border-top: 1px solid #e8ecf6;
  }

  .content {
    margin: 10px 0;
  }

  .filename {
    color: #606266;
    overflow: hidden;
    font-size: 12px;
    transition: color 0.3s;
    white-space: nowrap;
    margin-left: 20px;
    padding-left: 4px;
    text-overflow: ellipsis;
  }
  .exceltips {
    margin: 5px 0;
    font-size: 14px;
    color: #adb5bd;
  }
  .confirm {
    border-top: 1px solid #e8ecf6;
    padding-top: 10px;
    margin: 10px 0;
  }

  .table {
    margin-top: 5px;

    .el-button {
      padding: 0;
    }
  }

  .el-pagination {
    margin-top: 20px;
  }
}
</style>

<style lang="scss">
.table {
  .el-table td,
  .el-table th {
    padding: 10px 0;
    .cell {
      line-height: 36px;
    }
  }
}

.tagimport {
  .el-upload-list {
    display: none;
  }
}

.label-dialog {
  .el-select {
    width: 100%;
  }
  .dialog-body {
    margin: 0 auto;
    padding: 0 20px !important;
  }
  .el-form-item {
    .el-form-item__label {
      text-align: right;
    }
  }
}
</style>
