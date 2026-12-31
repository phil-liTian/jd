<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
        <div>
          <el-button v-if="checkPermission('XTD3ServiceManage')" size="small" type="primary" @click="handleAdd">新建卡片</el-button>
        </div>
      </div>
      <div class="mg-con-box">
        <el-table
          :data="tableData"
          v-loading="tableLoading"
          border
          style="width: 100%"
        >
          <el-table-column label="排序" width="60" align="center">
            <template slot-scope="{ $index }">{{ $index + 1 }}</template>
          </el-table-column>
          <el-table-column label="卡片图片" align="center">
            <template slot-scope="{ row }">
              <img v-if="row.image" :src="formatImgUrl(row.image, 180, 60)" class="card-img" />
              <span v-else>-</span>
            </template>
          </el-table-column>
          <el-table-column label="类型" width="120" align="center">
            <template slot-scope="{ row }">
              <el-tag v-if="row.type === 'poster'">海报</el-tag>
              <el-tag v-else-if="row.type === 'nearbyOffice'" type="success">周边办公认证</el-tag>
            </template>
          </el-table-column>
       
          <el-table-column label="状态" width="100" align="center">
            <template slot-scope="{ row }">
              <el-tag :type="row.bizStatus === 1 ? 'success' : 'info'">
                {{ row.bizStatus === 1 ? '启用' : '停用' }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="createTime" label="创建时间" width="170"></el-table-column>
          <el-table-column prop="updateTime" label="更新时间" width="170"></el-table-column>
          <el-table-column label="操作" fixed="right" width="240">
            <template slot-scope="{ row, $index }">
              <el-button
                v-if="checkPermission('XTD3ServiceManage')"
                type="text"
                size="small"
                @click="handleEdit(row)"
              >编辑</el-button>
              <el-button
                v-if="checkPermission('XTD3ServiceManage')"
                type="text"
                size="small"
                @click="handleStatus(row)"
              >{{ row.bizStatus === 1 ? '停用' : '启用' }}</el-button>
              <el-button
                v-if="checkPermission('XTD3ServiceManage') && $index > 0"
                type="text"
                size="small"
                @click="handleMoveUp($index)"
              >上移</el-button>
              <el-button
                v-if="checkPermission('XTD3ServiceManage') && $index < tableData.length - 1"
                type="text"
                size="small"
                @click="handleMoveDown($index)"
              >下移</el-button>
              <el-button
                v-if="checkPermission('XTD3ServiceManage')"
                type="text"
                size="small"
                class="danger-btn"
                @click="handleDelete(row)"
              >删除</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
    </div>

    <!-- 新建/编辑对话框 -->
    <el-dialog
      :title="dialogTitle"
      :visible.sync="dialogVisible"
      width="700px"
      :close-on-click-modal="false"
    >
      <el-form ref="configForm" :model="formData" :rules="formRules" label-width="100px">
        <el-form-item label="卡片类型" prop="type">
          <el-radio-group v-model="formData.type" @change="handleTypeChange">
            <el-radio label="poster">海报</el-radio>
            <el-radio label="nearbyOffice">周边办公认证</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item
          label="卡片图片"
          prop="image"
          :rules="[{ required: true, message: '请上传图片', trigger: 'change' }]"
        >
          <custom-upload
            :height="240"
            :width="718"
            :check="false"
            :ShowSty="{ width: 359, height: 120 }"
            fKey="image"
            v-model="formData"
          />
          <div class="upload-tip">图片尺寸：718×240，支持 PNG / JPG / JPEG，不超过 4M</div>
        </el-form-item>
        <template v-if="formData.type === 'poster'">
          <el-form-item label="跳转链接">
            <custom-system
              ref="editSys"
              :sysId="formData.sysfunctionID"
              v-model="formData.sysfunctionID"
            ></custom-system>
          </el-form-item>
        </template>
      </el-form>
      <span slot="footer">
        <el-button size="small" @click="dialogVisible = false">取消</el-button>
        <el-button size="small" type="primary" @click="submitForm" :loading="submitLoading">保存</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import { getConfigList, saveConfig, deleteConfig, changeConfigStatus, sortConfig } from '@/api/xtd3-community-config-api'
import { formatImgUrl } from '@/utils'
import customUpload from '@/components/customUpload'
import customSystem from '@/components/custom-system'
import { mapGetters } from 'vuex'

export default {
  name: 'XTD3CommunityConfigList',
  components: { customUpload, customSystem },
  data() {
    return {
      tableData: [],
      tableLoading: false,
      dialogVisible: false,
      submitLoading: false,
      formData: {
        id: null,
        type: 'poster',
        image: '',
        sysfunctionID: '',
        cmsType: 0,
        url: ''
      },
      formRules: {
        type: [{ required: true, message: '请选择卡片类型', trigger: 'change' }]
      }
    }
  },
  computed: {
    ...mapGetters(['mallId']),
    dialogTitle() {
      return this.formData.id ? '编辑卡片' : '新建卡片'
    }
  },
  mounted() {
    this.getList()
  },
  methods: {
    formatImgUrl,
    getList() {
      this.tableLoading = true
      getConfigList({ MallID: this.mallId }).then(res => {
        this.tableLoading = false
        if (res.d.bizCode === 1) {
          this.tableData = res.d.data.list || []
        } else {
          this.$message.error(res.d.msg || '获取列表失败')
        }
      }).catch(() => {
        this.tableLoading = false
      })
    },
    handleAdd() {
      this.formData = {
        id: null,
        type: 'poster',
        image: '',
        sysfunctionID: '',
        cmsType: 0,
        url: ''
      }
      this.dialogVisible = true
      this.$nextTick(() => {
        this.$refs.configForm.clearValidate()
      })
    },
    handleEdit(row) {
      this.formData = {
        id: row.id,
        type: row.type,
        image: row.image || '',
        sysfunctionID: row.sysfunctionID || '',
        cmsType: row.cmsType || 0,
        url: row.url || ''
      }
      this.dialogVisible = true
      this.$nextTick(() => {
        this.$refs.configForm.clearValidate()
      })
    },
    handleTypeChange() {
      // nearbyOffice 不需要跳转，清空
      if (this.formData.type === 'nearbyOffice') {
        this.formData.sysfunctionID = ''
        this.formData.cmsType = 0
        this.formData.url = ''
      }
    },
    async submitForm() {
      this.$refs.configForm.validate(async valid => {
        if (!valid) return
        this.submitLoading = true
        try {
          let sysfunctionID = ''
          let cmsType = 0
          let url = ''
          if (this.formData.type === 'poster' && this.$refs.editSys) {
            const sysData = await this.$refs.editSys.getSysfunctionData()
            if (sysData) {
              sysfunctionID = sysData.SysId || ''
              cmsType = sysData.CmsType || 0
              url = sysData.Url || ''
            }
          }
          const params = {
            MallID: this.mallId,
            ID: this.formData.id || 0,
            Type: this.formData.type,
            Image: this.formData.image,
            SysfunctionID: sysfunctionID,
            CmsType: cmsType,
            Url: url
          }
          const res = await saveConfig(params)
          this.submitLoading = false
          if (res.d.bizCode === 1) {
            this.$message.success('保存成功')
            this.dialogVisible = false
            this.getList()
          } else {
            this.$message.error(res.d.msg || '保存失败')
          }
        } catch (err) {
          this.submitLoading = false
          this.$message.error(err.message || '保存失败')
        }
      })
    },
    handleStatus(row) {
      changeConfigStatus({ MallID: this.mallId, ID: row.id }).then(res => {
        if (res.d.bizCode === 1) {
          this.$message.success('操作成功')
          this.getList()
        } else {
          this.$message.error(res.d.msg || '操作失败')
        }
      })
    },
    handleDelete(row) {
      this.$confirm('确认删除该卡片？', '提示', {
        type: 'warning'
      }).then(() => {
        deleteConfig({ MallID: this.mallId, ID: row.id }).then(res => {
          if (res.d.bizCode === 1) {
            this.$message.success('删除成功')
            this.getList()
          } else {
            this.$message.error(res.d.msg || '删除失败')
          }
        })
      }).catch(() => {})
    },
    handleMoveUp(index) {
      const ids = this.tableData.map(c => c.id)
      const temp = ids[index - 1]
      ids[index - 1] = ids[index]
      ids[index] = temp
      this.doSort(ids)
    },
    handleMoveDown(index) {
      const ids = this.tableData.map(c => c.id)
      const temp = ids[index + 1]
      ids[index + 1] = ids[index]
      ids[index] = temp
      this.doSort(ids)
    },
    doSort(ids) {
      sortConfig({ MallID: this.mallId, IDs: ids }).then(res => {
        if (res.d.bizCode === 1) {
          this.getList()
        } else {
          this.$message.error(res.d.msg || '排序失败')
        }
      })
    },
    goBuilding() {
      this.$router.push({ path: '/a/custom/xtd/communityConfig/building', query: this.$route.query })
    }
  }
}
</script>

<style scoped lang="scss">
.card-img {
  width: 180px;
  height: 60px;
  object-fit: cover;
  border-radius: 4px;
}
.upload-tip {
  color: #909399;
  font-size: 12px;
  line-height: 1.5;
}
.danger-btn {
  color: #f56c6c;
}
</style>
