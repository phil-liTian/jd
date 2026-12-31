<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ isEdit ? '编辑配置' : '新增配置' }}</h1>
      </div>
      <div class="mg-con-box">
        <el-form ref="configForm" :model="formData" :rules="formRules" label-width="120px" size="medium">
          <!-- 基本配置信息 -->
          <div class="form-section">
            <h3 class="section-title">基本信息</h3>
            <el-row :gutter="20">
              <el-col :span="12">
                <el-form-item label="配置Key" prop="configKey">
                  <el-input v-model="formData.configKey" placeholder="请输入配置Key" :disabled="isEdit"></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="配置名称" prop="configName">
                  <el-input v-model="formData.configName" placeholder="请输入配置名称"></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item label="配置描述" prop="description">
                  <el-input type="textarea" v-model="formData.description" placeholder="请输入配置描述" :rows="3"></el-input>
                </el-form-item>
              </el-col>
            </el-row>
          </div>

          <!-- 配置项列表 -->
          <div class="form-section">
            <div class="section-header">
              <h3 class="section-title">配置项</h3>
              <el-button type="primary" icon="el-icon-plus" @click="addConfigItem">
                新增配置项
              </el-button>
            </div>

            <div class="config-items-container" v-if="formData.configItems.length > 0">
              <el-table :data="formData.configItems" border style="width: 100%" class="config-table">
                <el-table-column type="index" label="序号" width="60" align="center"></el-table-column>
                
                <el-table-column label="配置项名称" align="center" min-width="200">
                  <template slot-scope="scope">
                    <el-form-item :prop="`configItems.${scope.$index}.name`" :rules="configItemRules.name" class="table-form-item">
                      <el-input v-model="scope.row.name" placeholder="请输入配置项名称"></el-input>
                    </el-form-item>
                  </template>
                </el-table-column>
                
                <el-table-column label="配置项Key" align="center" min-width="180">
                  <template slot-scope="scope">
                    <el-form-item :prop="`configItems.${scope.$index}.key`" :rules="configItemRules.key" class="table-form-item">
                      <el-input v-model="scope.row.key" placeholder="请输入配置项Key"></el-input>
                    </el-form-item>
                  </template>
                </el-table-column>
                
                <el-table-column align="center" label="配置项类型" min-width="150">
                  <template slot-scope="scope">
                    <el-form-item :prop="`configItems.${scope.$index}.type`" :rules="configItemRules.type" class="table-form-item">
                      <el-select v-model="scope.row.type" placeholder="请选择类型" style="width: 100%" 
                       >
                        <el-option v-for="type in configItemTypes" :key="type.value" :label="type.label"
                          :value="type.value"></el-option>
                      </el-select>
                    </el-form-item>
                  </template>
                </el-table-column>
                
                <el-table-column label="配置项描述" min-width="200">
                  <template slot-scope="scope">
                    <el-input v-model="scope.row.description" placeholder="请输入配置项描述（可选）" ></el-input>
                  </template>
                </el-table-column>
                
                <el-table-column label="操作" width="80" align="center">
                  <template slot-scope="scope">
                    <el-button type="text" icon="el-icon-delete" class="table-delete-btn"
                      @click="removeConfigItem(scope.$index)">
                      删除
                    </el-button>
                  </template>
                </el-table-column>
              </el-table>
            </div>

            <div v-else class="empty-state">
              <p>暂无配置项，点击"新增配置项"按钮添加</p>
            </div>
          </div>

          <!-- 操作按钮 -->
          <div class="form-actions">
            <el-button type="primary" @click="saveConfig" :loading="saving">
              {{ saving ? '保存中...' : '保存' }}
            </el-button>
            <el-button type="success" @click="showSyncDialog" :disabled="!formData.configKey || formData.configItems.length === 0">
              同步到其他商场
            </el-button>
            <el-button type="warning" @click="copyConfig" :disabled="!formData.configKey || formData.configItems.length === 0">
              复制配置
            </el-button>
            <el-button type="success" @click="pasteConfig">
              粘贴配置
            </el-button>
            <el-button type="info" @click="copyConfigLink($event)" :disabled="!formData.configKey">
              复制配置链接
            </el-button>
          </div>
        </el-form>
      </div>
    </div>

    <!-- 同步配置对话框 -->
    <el-dialog
      title="同步配置到其他商场"
      :visible.sync="syncDialogVisible"
      width="600px"
      :close-on-click-modal="false"
    >
      <div class="sync-dialog-content">
        <div class="sync-info">
          <p><strong>当前配置：</strong>{{ formData.configName }} ({{ formData.configKey }})</p>
          <p><strong>配置项数量：</strong>{{ formData.configItems.length }} 个</p>
        </div>
        
        <el-form :model="syncForm" :rules="syncRules" ref="syncForm" label-width="120px">
          <el-form-item label="目标商场ID" prop="targetMallId">
            <el-input
              v-model="syncForm.targetMallId"
              placeholder="请输入目标商场ID"
              type="number"
            />
          </el-form-item>
          
        </el-form>
      </div>
      
      <div slot="footer" class="dialog-footer">
        <el-button @click="syncDialogVisible = false">取消</el-button>
        <el-button
          type="primary"
          @click="syncConfig"
          :loading="syncing"
          :disabled="!syncForm.targetMallId"
        >
          {{ syncing ? '同步中...' : '开始同步' }}
        </el-button>
      </div>
    </el-dialog>

  </div>
</template>

<script>
import { addMallExtentionConfig, getMallExtentionConfig } from '@/api/common'
import handleClipboard from '@/utils/clipboard'

export default {
  name: 'ConfigDetail',
  data() {
    return {
      isEdit: false,
      saving: false,
      syncing: false,
      mallId: '',
      mallName: '',
      // 同步功能相关数据
      syncDialogVisible: false,
      syncForm: {
        targetMallId: ''
      },
      // 复制配置相关数据
      copyConfigDialogVisible: false,
      copyForm: {
        newConfigKey: '',
        newConfigName: '',
        newDescription: '',
        copyAllItems: true
      },
      formData: {
        configKey: '',
        configName: '',
        description: '',
        configItems: []
      },
      formRules: {
        configKey: [
          { required: true, message: '请输入配置Key', trigger: 'blur' },
          { pattern: /^[a-zA-Z][a-zA-Z0-9_]*$/, message: 'Key必须以字母开头，只能包含字母、数字和下划线', trigger: 'blur' }
        ],
        configName: [
          { required: true, message: '请输入配置名称', trigger: 'blur' }
        ],
        description: [
          { required: true, message: '请输入配置描述', trigger: 'blur' }
        ]
      },
      configItemRules: {
        name: [
          { required: true, message: '请输入配置项名称', trigger: 'blur' }
        ],
        key: [
          { required: true, message: '请输入配置项Key', trigger: 'blur' },
          { pattern: /^[a-zA-Z][a-zA-Z0-9_]*$/, message: 'Key必须以字母开头，只能包含字母、数字和下划线', trigger: 'blur' }
        ],
        type: [
          { required: true, message: '请选择配置项类型', trigger: 'change' }
        ]
      },
      syncRules: {
        targetMallId: [
          { required: true, message: '请输入目标商场ID', trigger: 'blur' },
          { pattern: /^\d+$/, message: '商场ID必须为数字', trigger: 'blur' }
        ]
      },
      copyRules: {
        newConfigKey: [
          { required: true, message: '请输入新配置Key', trigger: 'blur' },
          { pattern: /^[a-zA-Z][a-zA-Z0-9_]*$/, message: 'Key必须以字母开头，只能包含字母、数字和下划线', trigger: 'blur' }
        ],
        newConfigName: [
          { required: true, message: '请输入新配置名称', trigger: 'blur' }
        ],
        newDescription: [
          { required: true, message: '请输入配置描述', trigger: 'blur' }
        ]
      },
      configItemTypes: [
        { label: '文本输入', value: 'input' },
        { label: '图片上传', value: 'image' },
        { label: '富文本编辑', value: 'richtext' },
        { label: '时间选择', value: 'datetime' },
        { label: '颜色选择', value: 'color' },
        { label: '链接选择', value: 'link' }
      ],
      nextItemId: 1
    }
  },

  created() {
    this.loadConfigData()
  },

  methods: {
    // 加载配置数据（编辑模式）
    async loadConfigData() {
      try {
        const params = this.$route.params
  
        if (params.key) {

          const response = await getMallExtentionConfig({
            ConfigKey: params.key + '_Config',
          })
          
      
          if (response.d && response.d.d) {
            // 解析返回的配置数据
            const configData = JSON.parse(response.d.d.configValue)
            this.formData = {
              configKey: params.key,
              configName: configData.configName || '配置名称',
              description: configData.description || '配置描述',
              configItems: configData.configItems || []
            }
            this.nextItemId = (configData.configItems || []).length + 1
          } else {
            // 如果没有找到配置，使用默认结构
            this.formData = {
              configKey: params.key,
              configName: '',
              description: '',
              configItems: []
            }
            this.nextItemId = 1
          }
        }
      } catch (error) {
        console.error('加载配置数据失败:', error)
      }
    },

    // 新增配置项
    addConfigItem() {
      const newItem = {
        id: this.nextItemId++,
        name: '',
        key: '',
        type: '',
        description: ''
      }
      this.formData.configItems.push(newItem)
    },

    // 删除配置项
    removeConfigItem(index) {
      this.$confirm('确定要删除这个配置项吗？', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(() => {
        this.formData.configItems.splice(index, 1)
        this.$message.success('删除成功')
      }).catch(() => {
        // 取消删除
      })
    },


    // 保存配置
    async saveConfig() {
      try {
        // 表单验证
        const valid = await this.$refs.configForm.validate()
        if (!valid) {
          return
        }

        // 验证配置项
        if (this.formData.configItems.length === 0) {
          this.$message.warning('请至少添加一个配置项')
          return
        }

        // 验证每个配置项
        for (let i = 0; i < this.formData.configItems.length; i++) {
          const item = this.formData.configItems[i]
          if (!item.name || !item.type) {
            this.$message.warning(`第${i + 1}个配置项信息不完整`)
            return
          }
        }

    
        this.saving = true

        // 构造 configvalue - 将表格数据和配置名称组合
        const configValue = {
          configName: this.formData.configName,
          configItems: this.formData.configItems
        }

        // 构造保存数据，匹配 API 接口要求
        const saveData = {
          id: this.$route.query.id,
          configkey: this.formData.configKey + '_Config',
          description: this.formData.description,
          configvalue: JSON.stringify(configValue),
          valuetype: 0,
          mallid: this.mallId,
          mallName: this.mallName
        }

        // 调用 addMallExtentionConfig API
        const result = await addMallExtentionConfig(saveData)

        this.$message.success(this.isEdit ? '更新成功' : '保存成功')

      } catch (error) {
        console.error('保存配置失败:', error)
        this.$message.error('保存配置失败: ' + (error.message || '未知错误'))
      } finally {
        this.saving = false
      }
    },

    // 返回列表页
    goBack() {
      this.$router.go(-1)
    },

    // 显示同步对话框
    showSyncDialog() {
      if (!this.formData.configKey) {
        this.$message.warning('请先输入配置Key')
        return
      }
      if (this.formData.configItems.length === 0) {
        this.$message.warning('请先添加配置项')
        return
      }
      
      // 重置同步表单
      this.syncForm = {
        targetMallId: ''
      }
      
      this.syncDialogVisible = true
    },

    // 执行同步配置
    async syncConfig() {
      try {
        // 表单验证
        const valid = await this.$refs.syncForm.validate()
        if (!valid) {
          return
        }

        // 确认操作
        const confirmMessage = `确定要将配置"${this.formData.configName}"同步到商场ID"${this.syncForm.targetMallId}"吗？`
          
        await this.$confirm(confirmMessage, '确认同步', {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning'
        })

        this.syncing = true

        // 构造同步数据
        const configValue = {
          configName: this.formData.configName,
          configItems: this.formData.configItems
        }

        const syncData = {
          configkey: this.formData.configKey + '_Config',
          description: this.formData.description,
          configvalue: JSON.stringify(configValue),
          valuetype: 0,
          MallID: this.syncForm.targetMallId,
        }

        // 执行同步
        await addMallExtentionConfig(syncData)

        this.$message.success(`配置已成功同步到商场ID"${this.syncForm.targetMallId}"`)
        this.syncDialogVisible = false

      } catch (error) {
        if (error === 'cancel') {
          // 用户取消操作
          return
        }
        console.error('同步配置失败:', error)
        this.$message.error('同步配置失败: ' + (error.message || '未知错误'))
      } finally {
        this.syncing = false
      }
    },

    // 复制配置到剪切板
    copyConfig() {
      try {
        if (!this.formData.configKey) {
          this.$message.warning('请先输入配置Key')
          return
        }
        if (this.formData.configItems.length === 0) {
          this.$message.warning('请先添加配置项')
          return
        }

        // 构造要复制的配置数据
        const configData = {
          configKey: this.formData.configKey,
          configName: this.formData.configName,
          description: this.formData.description,
          configItems: this.formData.configItems.map(item => ({
            name: item.name,
            key: item.key,
            type: item.type,
            description: item.description
          }))
        }

        // 将配置数据转换为JSON字符串并复制到剪切板
        const configJson = JSON.stringify(configData, null, 2)
        
        if (navigator.clipboard && window.isSecureContext) {
          // 使用现代剪切板API
          navigator.clipboard.writeText(configJson).then(() => {
            this.$message.success('配置已复制到剪切板')
          }).catch(err => {
            console.error('复制失败:', err)
            this.fallbackCopyToClipboard(configJson)
          })
        } else {
          // 降级方案
          this.fallbackCopyToClipboard(configJson)
        }

      } catch (error) {
        console.error('复制配置失败:', error)
        this.$message.error('复制配置失败: ' + (error.message || '未知错误'))
      }
    },

    // 降级复制方案
    fallbackCopyToClipboard(text) {
      const textArea = document.createElement('textarea')
      textArea.value = text
      textArea.style.position = 'fixed'
      textArea.style.left = '-999999px'
      textArea.style.top = '-999999px'
      document.body.appendChild(textArea)
      textArea.focus()
      textArea.select()
      
      try {
        document.execCommand('copy')
        this.$message.success('配置已复制到剪切板')
      } catch (err) {
        console.error('降级复制失败:', err)
        this.$message.error('复制失败，请手动复制配置内容')
      } finally {
        document.body.removeChild(textArea)
      }
    },

    // 从剪切板粘贴配置
    async pasteConfig() {
      try {
        let clipboardText = ''
        
        if (navigator.clipboard && window.isSecureContext) {
          // 使用现代剪切板API
          clipboardText = await navigator.clipboard.readText()
        } else {
          // 降级方案 - 提示用户手动粘贴
          clipboardText = prompt('请粘贴配置数据:')
          if (!clipboardText) {
            return
          }
        }

        // 解析JSON数据
        const configData = JSON.parse(clipboardText)
        
        // 验证数据结构
        if (!configData.configKey || !configData.configName || !Array.isArray(configData.configItems)) {
          throw new Error('无效的配置数据格式')
        }

        // 确认粘贴操作
        await this.$confirm('确定要粘贴配置数据吗？这将覆盖当前表单内容。', '确认粘贴', {
          confirmButtonText: '确定粘贴',
          cancelButtonText: '取消',
          type: 'warning'
        })

        // 重新生成配置项ID
        const configItems = configData.configItems.map((item, index) => ({
          id: index + 1,
          name: item.name || '',
          key: item.key || '',
          type: item.type || '',
          description: item.description || ''
        }))

        // 更新表单数据
        this.formData = {
          configKey: configData.configKey,
          configName: configData.configName,
          description: configData.description || '',
          configItems: configItems
        }

        // 更新nextItemId
        this.nextItemId = configItems.length + 1

        // 设置为新增状态
        this.isEdit = false

        this.$message.success('配置已从剪切板粘贴成功')

      } catch (error) {
        console.error('粘贴配置失败:', error)
        if (error.name === 'SyntaxError') {
          this.$message.error('剪切板内容不是有效的JSON格式')
        } else if (error.message === '无效的配置数据格式') {
          this.$message.error('剪切板内容不是有效的配置数据格式')
        } else {
          this.$message.error('粘贴配置失败: ' + (error.message || '未知错误'))
        }
      }
    },

    // 复制配置链接
    copyConfigLink(event) {
      if (!this.formData.configKey) {
        this.$message.warning('请先输入配置Key')
        return
      }

      // 动态获取baseUrl，从当前路径中提取
      const currentPath = window.location.pathname
      const baseUrl = '/a/custom'
      
      // 构造ConfigDetail页面的路由链接
      const configDetailUrl = `${window.location.origin}${baseUrl}/common/configDetail/${this.formData.configKey}${window.location.search}`
      
      // 使用项目中的clipboard工具函数
      handleClipboard(configDetailUrl, event)
    }
  }
}
</script>

<style scoped>
.form-section {
  background: #fff;
  border-radius: 4px;
  padding: 20px;
  margin-bottom: 20px;
}

.section-title {
  font-size: 16px;
  font-weight: 600;
  color: #303133;
  margin: 0 0 20px 0;
  padding-bottom: 10px;
  border-bottom: 1px solid #e4e7ed;
}

.section-header {
  display: flex;
  align-items: center;
  margin-bottom: 20px;
  gap: 20px;
}

.section-header .section-title {
  margin: 0;
  border: none;
  padding: 0;
}

.config-items-container {
  max-height: 600px;
  overflow-y: auto;
}

.config-table {
  margin-bottom: 20px;
}

.config-table .el-table__body-wrapper {
  max-height: 500px;
  overflow-y: auto;
}

.table-form-item {
  margin-bottom: 0;
}

.table-form-item .el-form-item__content {
  line-height: normal;
}

.table-form-item .el-form-item__error {
  position: static;
  padding-top: 2px;
}

.table-default-value {
  min-height: 32px;
  display: flex;
  align-items: center;
}

.table-delete-btn {
  color: #f56c6c;
  padding: 0;
}

.table-delete-btn:hover {
  color: #f56c6c;
  background: rgba(245, 108, 108, 0.1);
}

.empty-state {
  text-align: center;
  padding: 40px 0;
  color: #909399;
}

.empty-state i {
  font-size: 48px;
  margin-bottom: 16px;
  display: block;
}

.form-actions {
  text-align: center;
  padding: 30px 0;
  border-top: 1px solid #e4e7ed;
  margin-top: 20px;
}

.form-actions .el-button {
  margin: 0 10px;
  min-width: 100px;
}

/* 同步功能样式 */
.sync-dialog-content {
  padding: 20px 0;
}

.sync-info {
  background: #f5f7fa;
  border-radius: 4px;
  padding: 15px;
  margin-bottom: 20px;
  border-left: 4px solid #409eff;
}

.sync-info p {
  margin: 5px 0;
  color: #606266;
}

.mall-info {
  display: flex;
  align-items: center;
  gap: 8px;
  color: #67c23a;
  font-weight: 500;
}

.sync-warning {
  background: #fef0f0;
  border: 1px solid #fbc4c4;
  border-radius: 4px;
  padding: 12px;
  margin-top: 15px;
  display: flex;
  align-items: center;
  gap: 8px;
  color: #f56c6c;
}

.sync-warning i {
  font-size: 16px;
}



/* 表格内图片上传样式 */
.table-image-upload {
  text-align: center;
  width: 100%;
}

.table-image-uploader {
  border: 1px dashed #d9d9d9;
  border-radius: 4px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
  width: 60px;
  height: 60px;
  display: inline-block;
}

.table-image-uploader:hover {
  border-color: #409EFF;
}

.table-image-uploader-icon {
  font-size: 20px;
  color: #8c939d;
  width: 60px;
  height: 60px;
  line-height: 60px;
  text-align: center;
}

.table-uploaded-image {
  width: 60px;
  height: 60px;
  display: block;
  object-fit: cover;
}

/* 表格内富文本编辑样式 */
.table-richtext {
  width: 100%;
}

.table-richtext-toolbar {
  margin-top: 4px;
  text-align: left;
}

/* 表格内颜色选择器样式 */
.table-color-picker {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
}

.table-color-picker .el-color-picker {
  margin-right: 8px;
}

/* 原有图片上传样式（保留兼容性） */
.image-upload-container {
  text-align: center;
}

.image-uploader {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
  width: 100px;
  height: 100px;
  display: inline-block;
}

.image-uploader:hover {
  border-color: #409EFF;
}

.image-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 100px;
  height: 100px;
  line-height: 100px;
  text-align: center;
}

.uploaded-image {
  width: 100px;
  height: 100px;
  display: block;
  object-fit: cover;
}

/* 富文本编辑样式 */
.richtext-container {
  width: 100%;
}

.richtext-toolbar {
  margin-top: 8px;
  text-align: left;
}

/* 颜色选择器样式 */
.color-picker-container {
  display: flex;
  align-items: center;
}
.config-items-container .el-form-item /deep/.el-form-item__content{
  margin-left: 0!important;
}
</style>