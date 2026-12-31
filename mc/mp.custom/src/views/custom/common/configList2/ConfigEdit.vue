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

          <!-- Tab导航 -->
          <div class="form-section">
            <div class="section-header">
              <h3 class="section-title">配置项</h3>
              <div class="tab-actions">
                <el-button type="primary" icon="el-icon-plus" @click="addConfigTab" size="small">
                  新增Tab
                </el-button>
              </div>
            </div>
            <!-- Tab标签页 -->
            <el-tabs
              v-model="formData.activeTab"
              type="card"
              editable
              @edit="handleTabEdit"
            >
              <el-tab-pane
                v-for="(tab, index) in formData.configTabs"
                :key="index"
                :label="tab.name"
                :name="String(index)"
              >
                <template #label>
                  <span
                      v-if="!tab.editing"
                      @dblclick="startEditTabName(tab)"
                      class="tab-label"
                      :title="'双击编辑Tab名称'"
                    >
                      {{ tab.name }}
                    </span>
                    <el-input
                      v-else
                      v-model="tab.editName"
                      size="mini"
                      class="tab-name-input"
                      ref="tabNameInput"
                      @keydown.8.native.stop="handleTabNameInputKeydown"
                      @blur="finishEditTabName(tab)"
                    />
                </template>
                <div class="tab-content">
                  <div class="tab-header">
                    <div>
                    </div>
                    <el-button type="primary" icon="el-icon-plus" @click="addConfigItem(String(index))" size="small">
                      新增配置项
                    </el-button>
                  </div>
                  
                  <div class="config-items-container" v-if="getCurrentTabItems(String(index)).length > 0">
                    <config-item-table
                      :config-items="getCurrentTabItems(String(index))"
                      :config-item-types="configItemTypes"
                      :config-item-rules="configItemRules"
                      @remove-item="(itemIndex) => removeConfigItem(tab.name, itemIndex)"
                      @add-item="handleAddSubItem"
                      @sort-data="(event) => handleConfigItemSort(String(index), event)"
                    />
                  </div>

                  <div v-else class="empty-state">
                    <p>暂无配置项，点击"新增配置项"按钮添加</p>
                  </div>
                </div>
              </el-tab-pane>
            </el-tabs>
          </div>

          <!-- 权限点设置 -->
          <div class="form-section">
            <h3 class="section-title">权限点设置</h3>
            <el-row>
              <el-col :span="24">
                <el-form-item label="权限点" prop="permissions">
                  <el-input
                    v-model="formData.permissions"
                    placeholder="请输入权限点，多个权限点用逗号分隔"
                    type="textarea"
                    :rows="2"
                  ></el-input>
                </el-form-item>
              </el-col>
            </el-row>
          </div>

          <!-- 操作按钮 -->
          <div class="form-actions">
            <el-button type="primary" @click="saveConfig" :loading="saving">
              {{ saving ? '保存中...' : '保存' }}
            </el-button>
            <el-button type="success" @click="showSyncDialog" :disabled="!formData.configKey || getTotalConfigItems() === 0">
              同步到其他商场
            </el-button>
            <el-button type="warning" @click="copyConfig($event)" :disabled="!formData.configKey || getTotalConfigItems() === 0">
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
          <p><strong>配置项数量：</strong>{{ getTotalConfigItems() }} 个</p>
        </div>
        
        <el-form :model="syncForm" :rules="syncRules" ref="syncForm" label-width="120px">
          <el-form-item label="目标商场ID" prop="targetMallIds">
            <el-input
              v-model="syncForm.targetMallIds"
              placeholder="请输入目标商场ID，多个用逗号分隔"
            />
            <div class="form-item-tip">
              <i class="el-icon-info"></i>
              支持输入多个商场ID，用逗号分隔，如：1001,1002,1003
            </div>
          </el-form-item>
          
        </el-form>
      </div>
      
      <div slot="footer" class="dialog-footer">
        <el-button @click="syncDialogVisible = false">取消</el-button>
        <el-button
          type="primary"
          @click="syncConfig"
          :loading="syncing"
          :disabled="!syncForm.targetMallIds || !syncForm.targetMallIds.trim()"
        >
          {{ syncing ? '同步中...' : '开始同步' }}
        </el-button>
      </div>
    </el-dialog>

  </div>
</template>

<script>
import { saveConfig, getConfig } from '@/api/customPage/customPageApi'
import handleClipboard from '@/utils/clipboard'
import ConfigItemTable from './ConfigItemTable.vue'
import { CONFIG_ITEM_TYPES } from './constants'

export default {
  name: 'ConfigDetail',
  components: {
    ConfigItemTable
  },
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
        targetMallIds: ''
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
        configTabs: [
          {
            id: 1,
            name: '默认配置',
            configItems: [],
            editName: '默认配置',
            editing: false
          }
        ],
        activeTab: '0',
        permissions: ''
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
        type: [
          { required: true, message: '请选择配置项类型', trigger: 'change' }
        ]
      },
      syncRules: {
        targetMallIds: [
          { required: true, message: '请输入目标商场ID', trigger: 'blur' },
          {
            validator: (rule, value, callback) => {
              if (!value || !value.trim()) {
                callback(new Error('请输入目标商场ID'))
                return
              }
              const ids = value.split(',').map(s => s.trim()).filter(Boolean)
              if (ids.length === 0) {
                callback(new Error('请输入目标商场ID'))
                return
              }
              const invalidIds = ids.filter(id => !/^\d+$/.test(id))
              if (invalidIds.length > 0) {
                callback(new Error(`商场ID必须为数字，无效值：${invalidIds.join(', ')}`))
                return
              }
              callback()
            },
            trigger: 'blur'
          }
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
      configItemTypes: CONFIG_ITEM_TYPES,
    }
  },
  computed: {
    // 获取当前激活的tab索引
    currentTabIndex() {
      return parseInt(this.formData.activeTab) || 0
    },
    // 获取当前激活的tab
    currentTab() {
      return this.formData.configTabs[this.currentTabIndex] || null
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

          const response = await getConfig({
            key: params.key
          })
          
      
          if (response.d && response.d.data) {
       
            // 解析返回的配置数据
            const res = response.d.data
            let configData = {}
            try {
              configData = JSON.parse(response.d.data.configItemsJson || '{}')
            } catch (e) {
              console.warn('解析配置数据失败，使用空配置', e)
              configData = {}
            }
            
            // 确保配置项有children属性（递归处理）
            const ensureChildrenProperty = (items) => {
              return items.map((item, i) => ({
                id: i + 1,
                ...item,
                key: item.key || '',
                supportLink: item.supportLink || false,
                required: item.required || false,
                multiple: item.multiple || false,
                hidden: item.hidden || false,
                imageCheck: item.imageCheck || null,
                children: item.children ? ensureChildrenProperty(item.children) : []
              }))
            }

            let configTabs
            // 检查是新格式（tabs）还是旧格式（configItems）
            if (configData.tabs && Array.isArray(configData.tabs)) {
              // 新格式：处理tabs
              configTabs = configData.tabs.map(tab => ({
                id: tab.id || Math.random(),
                name: tab.name || '未命名Tab',
                configItems: ensureChildrenProperty(tab.configItems || []),
                editing: false,
                editName: tab.name || '未命名Tab'
              }))
            } else if (Array.isArray(configData)) {
              // 旧格式：转换为新格式
              configTabs = [{
                id: 1,
                name: '默认配置',
                configItems: ensureChildrenProperty(configData),
                editing: false,
                editName: '默认配置'
              }]
            } else {
              // 空配置或其他情况
              configTabs = [{
                id: 1,
                name: '默认配置',
                configItems: [],
                editing: false,
                editName: '默认配置'
              }]
            }

            this.formData = {
              configKey: params.key,
              configName: res.keyName ,
              description: res.keyDescription ,
              configTabs: configTabs,
              activeTab: '0',
              permissions: configData.permissions || ''
            }
            
          
          } else {
            // 如果没有找到配置，使用默认结构
            this.formData = {
              configKey: params.key,
              configName: '',
              description: '',
              configTabs: [
                {
                  id: 1,
                  name: '默认配置',
                  key: 'default',
                  configItems: [],
                  editing: false,
                  editName: '默认配置'
                }
              ],
              activeTab: 'default',
              permissions: ''
            }
          }
        }
      } catch (error) {
        console.error('加载配置数据失败:', error)
      }
    },

    // 获取当前tab的配置项
    getCurrentTabItems(tabIndex) {
      const tab = this.formData.configTabs[parseInt(tabIndex)]
      return tab && tab.configItems ? tab.configItems : []
    },

  
    // 获取总配置项数量
    getTotalConfigItems() {
      let total = 0
      this.formData.configTabs.forEach(tab => {
        total += tab.configItems ? tab.configItems.length : 0
      })
      return total
    },

    // 新增配置tab
    addConfigTab() {
      const newTabId = Math.max(...this.formData.configTabs.map(t => t.id), 0) + 1
      let tabName = `配置${newTabId}`
      
      // 确保name唯一
      let counter = newTabId
      while (this.formData.configTabs.some(t => t.name === tabName)) {
        counter++
        tabName = `配置${counter}`
      }
      
      const newTab = {
        id: newTabId,
        name: tabName,
        configItems: [],
        editing: false,
        editName: tabName
      }
      this.formData.configTabs.push(newTab)
      this.formData.activeTab = String(this.formData.configTabs.length - 1)
      this.$message.success('新增Tab成功')
    },

    // 处理tab编辑（删除）
    handleTabEdit(targetName, action) {
      if (action === 'remove') {
        if (this.formData.configTabs.length <= 1) {
          this.$message.warning('至少需要保留一个Tab')
          return
        }
        
        this.$confirm('确定要删除这个Tab吗？Tab内的所有配置项也会被删除。', '确认删除', {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning'
        }).then(() => {
          const tabIndex = +targetName
          console.log('%c ===>', 'font-size:20px;color:#5c5c;', this.formData.configTabs, targetName)
          if (tabIndex !== -1) {
            this.formData.configTabs.splice(tabIndex, 1)
            // 如果删除的是当前激活的tab，切换到第一个tab
            if (this.formData.activeTab === String(tabIndex)) {
              this.formData.activeTab = '0'
            }
            this.$message.success('Tab删除成功')
          }
        }).catch(() => {
          // 取消删除
        })
      }
    },

    // 开始编辑Tab名称
    startEditTabName(tab) {
      // 初始化editName为当前name值
      tab.editName = tab.name
      tab.editing = true
      this.$nextTick(() => {
        const input = this.$refs.tabNameInput
        if (input && input[0]) {
          input[0].focus()
          input[0].select()
        }
      })
    },

  

    // 取消编辑Tab名称
    cancelEditTabName(tab) {
      // 清空editName，恢复原始状态
      tab.editName = ''
      tab.editing = false
    },

    // 完成编辑Tab名称
    finishEditTabName(tab) {
      // 将editName的值赋给name，在失去焦点时设置
      if (tab.editName && tab.editName.trim()) {
        // 使用 Vue.set 确保响应式更新，避免重新渲染整个组件
        this.$set(tab, 'name', tab.editName.trim())
      }
      tab.editing = false
    },

    // 验证Tab Key唯一性
    validateTabKeyUnique(rule, value, callback) {
      if (!value) {
        callback(new Error('请输入Tab Key'))
        return
      }
      
      const tabIndex = parseInt(rule.field.split('.')[1])
      const currentTab = this.formData.configTabs[tabIndex]
      
      // 检查是否有重复的key
      const duplicateCount = this.formData.configTabs.filter(
        (tab, index) => tab.key === value && index !== tabIndex
      ).length
      
      if (duplicateCount > 0) {
        callback(new Error('Tab Key已存在，请使用其他值'))
      } else {
        callback()
      }
    },

    // 新增配置项（指定tab）
    addConfigItem(tabIndex) {
      const tab = this.formData.configTabs[parseInt(tabIndex)]
      if (tab) {
        const maxId = tab.configItems.length > 0
          ? Math.max(...tab.configItems.map(item => Number(item.id) || 0))
          : 0
        const newItem = {
          id: maxId + 1,
          name: '',
          key: '',
          type: '',
          description: '',
          supportLink: false,
          required: false,
          multiple: false,
          hidden: false,
          imageCheck: null,
          children: []
        }
        tab.configItems.push(newItem)
      }
    },

    // 处理添加子项事件
    handleAddSubItem(data) {
      // 子项添加由组件内部处理，这里可以添加额外的逻辑
      console.log('添加子项:', data)
    },

    // 处理配置项拖拽排序（指定tab）
    handleConfigItemSort(tabIndex, sortEvent) {
      const tab = this.formData.configTabs[parseInt(tabIndex)]
      if (tab) {
        tab.configItems = sortEvent.data
      }
    },

    // 删除配置项（指定tab）
    removeConfigItem(tabName, itemIndex) {
      this.$confirm('确定要删除这个配置项吗？', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(() => {
        // 根据tab名称查找对应的tab索引
        const tabIndex = this.formData.configTabs.findIndex(tab => tab.name === tabName)
        if (tabIndex !== -1) {
          const tab = this.formData.configTabs[tabIndex]
          tab.configItems.splice(itemIndex, 1)
          this.$message.success('删除成功')
        } else {
          this.$message.error('未找到对应的Tab')
        }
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

        // 验证配置项 - 检查所有tab
        let totalItems = 0
        this.formData.configTabs.forEach(tab => {
          totalItems += tab.configItems.length
        })
        
        if (totalItems === 0) {
          this.$message.warning('请至少添加一个配置项')
          return
        }

        // 验证每个配置项（递归：信息完整 + Key 格式 + 同级 Key 唯一）
        const keyPattern = /^[a-zA-Z][a-zA-Z0-9_]*$/
        const validateConfigItems = (items, parentPath = '') => {
          const seenKeys = {}
          for (let i = 0; i < items.length; i++) {
            const item = items[i]
            const itemPath = parentPath ? `${parentPath} -> 第${i + 1}项` : `第${i + 1}个配置项`
            if (!item.name || !item.type) {
              this.$message.warning(`${itemPath}信息不完整`)
              return false
            }
            if (!item.key) {
              this.$message.warning(`${itemPath}的Key不能为空`)
              return false
            }
            if (!keyPattern.test(item.key)) {
              this.$message.warning(`${itemPath}的Key「${item.key}」格式错误：须以字母开头，仅含字母、数字、下划线`)
              return false
            }
            if (seenKeys[item.key]) {
              this.$message.warning(`${itemPath}的Key「${item.key}」与同级配置项重复`)
              return false
            }
            seenKeys[item.key] = true
            // list / group 类型递归校验子项
            if ((item.type === 'list' || item.type === 'group') && item.children && item.children.length > 0) {
              if (!validateConfigItems(item.children, itemPath)) {
                return false
              }
            }
          }
          return true
        }

        // 验证所有tab的配置项
        for (let tabIndex = 0; tabIndex < this.formData.configTabs.length; tabIndex++) {
          const tab = this.formData.configTabs[tabIndex]
          if (!validateConfigItems(tab.configItems, `Tab "${tab.name}"`)) {
            return
          }
        }

        // 跨 Tab 顶层 Key 唯一性校验（配置值存储在同一 flat 对象，跨 Tab 重复会冲突）
        const crossTabKeys = {}
        for (const tab of this.formData.configTabs) {
          for (const item of tab.configItems) {
            if (!item.key) continue
            if (crossTabKeys[item.key]) {
              this.$message.warning(`Key「${item.key}」在「${crossTabKeys[item.key]}」与「${tab.name}」两个 Tab 下重复，请改为唯一`)
              return
            }
            crossTabKeys[item.key] = tab.name
          }
        }

    
        this.saving = true

        // 构造多tab配置数据
        const tabConfigData = {
          tabs: this.formData.configTabs,
          permissions: this.formData.permissions
        }

        // 构造 configvalue - 将表格数据和配置名称组合
        const configValue = {
          configName: this.formData.configName,
          tabs: this.formData.configTabs,
          permissions: this.formData.permissions
        }

        // 构造保存数据，匹配 API 接口要求
        const saveData = {
          key: this.formData.configKey,
          keyName: this.formData.configName,
          keyDescription: this.formData.description,
          configItemsJson: JSON.stringify(tabConfigData),
          configValuesJson: JSON.stringify(configValue),
          permissionPoint: this.formData.permissions
        }

        // 调用 saveConfig API
        const result = await saveConfig(saveData)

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
      
      // 检查所有tab是否有配置项
      let totalItems = 0
      this.formData.configTabs.forEach(tab => {
        totalItems += tab.configItems.length
      })
      
      if (totalItems === 0) {
        this.$message.warning('请先添加配置项')
        return
      }
      
      // 重置同步表单
      this.syncForm = {
        targetMallIds: ''
      }
      
      this.syncDialogVisible = true
    },

    // 执行同步配置（支持批量同步到多个商场）
    async syncConfig() {
      try {
        // 表单验证
        const valid = await this.$refs.syncForm.validate()
        if (!valid) {
          return
        }

        // 解析目标商场ID列表
        const mallIds = this.syncForm.targetMallIds
          .split(',')
          .map(s => s.trim())
          .filter(Boolean)

        if (mallIds.length === 0) {
          this.$message.warning('请输入目标商场ID')
          return
        }

        // 确认操作
        const mallIdList = mallIds.join('、')
        const confirmMessage = `确定要将配置"${this.formData.configName}"同步到以下${mallIds.length}个商场吗？\n商场ID：${mallIdList}`

        await this.$confirm(confirmMessage, '确认批量同步', {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning'
        })

        this.syncing = true

        // 批量同步结果统计
        let successCount = 0
        let failCount = 0
        const failMallIds = []

        // 循环同步到每个商场
        for (const mallId of mallIds) {
          try {
            const syncData = {
              key: this.formData.configKey,
              MallID: mallId,
              keyName: this.formData.configName,
              keyDescription: this.formData.description,
              configItemsJson: JSON.stringify({ tabs: this.formData.configTabs, permissions: this.formData.permissions }),
              permissionPoint: this.formData.permissions
            }

            await saveConfig(syncData)
            successCount++
          } catch (error) {
            failCount++
            failMallIds.push(mallId)
            console.error(`同步到商场${mallId}失败:`, error)
          }
        }

        // 显示结果汇总
        if (failCount === 0) {
          this.$message.success(`配置已成功同步到${successCount}个商场`)
        } else {
          this.$message.warning(
            `同步完成：成功${successCount}个，失败${failCount}个（${failMallIds.join('、')}）`
          )
        }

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
    copyConfig(event) {
      try {
        if (!this.formData.configKey) {
          this.$message.warning('请先输入配置Key')
          return
        }
        
        // 检查所有tab是否有配置项
        let totalItems = 0
        this.formData.configTabs.forEach(tab => {
          totalItems += tab.configItems.length
        })
        
        if (totalItems === 0) {
          this.$message.warning('请先添加配置项')
          return
        }

        // 构造要复制的配置数据（递归处理子项）
        const deepCloneConfigItems = (items) => {
          return items.map(item => {
            const clonedItem = {
              id: item.id,
              name: item.name,
              key: item.key,
              type: item.type,
              description: item.description,
              supportLink: item.supportLink || false,
              required: item.required || false,
              multiple: item.multiple || false,
              hidden: item.hidden || false,
              imageCheck: item.imageCheck ? { ...item.imageCheck } : null,
              options: item.options ? JSON.parse(JSON.stringify(item.options)) : []
            }

            // 如果有子项，递归处理
            if (item.children && item.children.length > 0) {
              clonedItem.children = deepCloneConfigItems(item.children)
            }

            return clonedItem
          })
        }

        // 复制多tab配置
        const clonedTabs = this.formData.configTabs.map(tab => ({
          id: tab.id,
          name: tab.name,
          key: tab.key,
          configItems: deepCloneConfigItems(tab.configItems)
        }))

        const configData = {
          configKey: this.formData.configKey,
          configName: this.formData.configName,
          description: this.formData.description,
          permissions: this.formData.permissions,
          configTabs: clonedTabs
        }

        // 将配置数据转换为JSON字符串并复制到剪切板
        const configJson = JSON.stringify(configData, null, 2)
        
        // 使用项目中的clipboard工具函数
        handleClipboard(configJson, event)

      } catch (error) {
        console.error('复制配置失败:', error)
        this.$message.error('复制配置失败: ' + (error.message || '未知错误'))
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
        
        // 验证数据结构 - 支持新旧格式
        if (!configData.configKey || !configData.configName) {
          throw new Error('无效的配置数据格式')
        }
        
        // 检查是新格式（tabs）还是旧格式（configItems）
        const hasTabs = configData.configTabs && Array.isArray(configData.configTabs)
        const hasItems = Array.isArray(configData.configItems)
        
        if (!hasTabs && !hasItems) {
          throw new Error('无效的配置数据格式')
        }

        // 确认粘贴操作
        await this.$confirm('确定要粘贴配置数据吗？这将覆盖当前表单内容。', '确认粘贴', {
          confirmButtonText: '确定粘贴',
          cancelButtonText: '取消',
          type: 'warning'
        })

        // 重新生成配置项ID（递归处理子项）
        const regenerateIds = (items) => {
          return items.map((item, index) => {
            const newItem = {
              id: index + 1,
              name: item.name || '',
              key: item.key || '',
              type: item.type || '',
              description: item.description || '',
              supportLink: item.supportLink || false,
              required: item.required || false,
              multiple: item.multiple || false,
              hidden: item.hidden || false,
              imageCheck: item.imageCheck || null,
              options: item.options ? JSON.parse(JSON.stringify(item.options)) : [],
              children: []
            }

            // 如果有子项，递归处理
            if (item.children && Array.isArray(item.children) && item.children.length > 0) {
              newItem.children = regenerateIds(item.children)
            }
            
            return newItem
          })
        }

        let configTabs
        if (hasTabs) {
          // 新格式：处理tabs
          configTabs = configData.configTabs.map(tab => ({
            id: tab.id || Math.random(),
            name: tab.name || '未命名Tab',
            key: tab.key || `tab_${Math.random()}`,
            configItems: regenerateIds(tab.configItems || []),
            editing: false,
            editName: tab.name || '未命名Tab'
          }))
        } else {
          // 旧格式：转换为新格式
          configTabs = [{
            id: 1,
            name: '默认配置',
            key: 'default',
            configItems: regenerateIds(configData.configItems || []),
            editing: false,
            editName: '默认配置'
          }]
        }

        // 更新表单数据
        this.formData = {
          configKey: configData.configKey,
          configName: configData.configName,
          description: configData.description || '',
          permissions: configData.permissions || '',
          configTabs: configTabs,
          activeTab: '0'
        }

 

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

    
      const baseUrl = '/a/custom'
      
      // 构造ConfigDetail页面的路由链接
      const configDetailUrl = `${window.location.origin}${baseUrl}/common/configDetail2/${this.formData.configKey}${window.location.search}`
      
      // 使用项目中的clipboard工具函数
      handleClipboard(configDetailUrl, event)
    },
    handleTabNameInputKeydown(e) {
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', e)
      if (e.key === 'Enter') {
        e.target.blur()
      }
      if (e.key === 'Escape') {
        const tab = this.formData.configTabs.find(t => t.editing)
        if (tab) {
          tab.editing = false
        }
      }
    },
    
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

.form-item-tip {
  margin-top: 5px;
  font-size: 12px;
  color: #909399;
  line-height: 1.4;
}

.form-item-tip .el-icon-info {
  margin-right: 4px;
  color: #409EFF;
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

.tab-content {
  padding: 20px 0;
}

.tab-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
  padding-bottom: 10px;
  border-bottom: 1px solid #e4e7ed;
}

.item-count {
  color: #909399;
  font-size: 14px;
}





.tab-name-input {
  width: 120px;
  height: 24px;
  line-height: 24px;
}

.tab-name-input .el-input__inner {
  height: 24px;
  line-height: 24px;
  padding: 0 8px;
}


.form-tip {
  font-size: 12px;
  color: #909399;
  margin-left: 10px;
}
</style>