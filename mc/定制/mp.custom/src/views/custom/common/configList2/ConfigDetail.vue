<template>
  <div class="app-container cl2">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ configName || '配置详情' }}</h1>
      </div>
      <div class="mg-con-box">
        <!-- 配置项表单 -->
        <div class="config-form-section">
          <el-form ref="configForm" :model="formData" label-width="170px" size="medium">
            <template>
              <el-tabs v-model="activeTab" type="card">
                <el-tab-pane
                  v-for="tab in configData.configTabs"
                  :key="tab.key"
                  :label="tab.name"
                  :name="tab.key"
                >
                  <div v-if="activeTab === tab.key" class="tab-content">
                    <template v-if="tab.configItems && tab.configItems.length > 0">
                      <!-- 使用 ConfigListItem 组件渲染当前tab的表单项 -->
                      <config-list-item
                        :config-items="tab.configItems"
                        :form-data="formData.values"
                        :item-prefix="tab.key"
                        :is-init="isInit"
                        :field-errors="fieldErrors"
                      />
                    </template>
                    
                    <div v-else class="empty-config">
                      <i class="el-icon-info"></i>
                      <p>该Tab暂无配置项</p>
                    </div>
                  </div>
                </el-tab-pane>
              </el-tabs>
            </template>
          </el-form>
          
          <!-- 操作按钮 -->
          <div class="form-actions">
            <el-button 
              type="primary" 
              :loading="saving"
              @click="saveConfigValues"
            >
              保存配置
            </el-button>
            <el-button @click="resetForm">重置</el-button>
            <el-button @click="goBack">返回</el-button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import {  getValue, saveValue } from '@/api/customPage/customPageApi'
import ConfigListItem from './ConfigListItem.vue'
import { initFormDataRecursive } from './utils.js'
import './tokens.css'

export default {
  name: 'ConfigDetail',
  components: {
    ConfigListItem
  },
  data() {
    return {
      configKey: '',
      configName: '',
      configData: {
        configName: '',
        description: '',
        configItems: [],
        configTabs: []
      },
      activeTab: 'default',
      isInit: false,
      formData: {
        values: {}
      },
      saving: false,
      fieldErrors: {},
      predefineColors: [
        '#ff4500',
        '#ff8c00',
        '#ffd700',
        '#90ee90',
        '#00ced1',
        '#1e90ff',
        '#c71585',
        '#ff1493',
        '#000000',
        '#ffffff'
      ],
      configItemTypes: [
        { label: '文本输入', value: 'input' },
        { label: '图片上传', value: 'image' },
        { label: '富文本编辑', value: 'richtext' },
        { label: '时间选择', value: 'datetime' },
        { label: '颜色选择', value: 'color' },
        { label: '链接选择', value: 'link' },
        { label: '列表', value: 'list' },
        { label: '下拉选择', value: 'select' },
        { label: '单选按钮', value: 'radio-group' }
      ]
    }
  },

  created() {
    this.loadConfigDetail()
  },

  methods: {
    // 加载配置详情
    async loadConfigDetail() {
      try {
        const configKey = this.$route.params.key
        if (!configKey) {
          this.$message.error('配置Key不能为空')
          return
        }

        this.configKey = configKey

        // 一次性获取配置结构（包含配置值）
        const configResponse = await getValue({
          key: configKey
        })
   
        if (configResponse.d && configResponse.d.data) {
          const data = configResponse.d.data
          this.configName = data.keyName
          let configItemsJson = {}
          try {
            configItemsJson = JSON.parse(configResponse.d.data.configItemsJson || '{}')
          } catch (e) {
            console.warn('解析配置数据失败，使用空配置', e)
            configItemsJson = {}
          }

          // 处理新格式（tabs）和旧格式（configItems）的兼容
          let configTabs = []

          // 检查是新格式（tabs）还是旧格式（configItems）
          if (configItemsJson.tabs && Array.isArray(configItemsJson.tabs)) {
            // 新格式：处理tabs
            configTabs = configItemsJson.tabs.map(tab => ({
              id: tab.id || Math.random(),
              name: tab.name || '未命名Tab',
              key: tab.key || `tab_${Math.random()}`,
              configItems: tab.configItems || []
            }))
          } else if (Array.isArray(configItemsJson)) {
            // 旧格式：转换为新格式
            configTabs = [{
              id: 1,
              name: '配置',
              configItems: configItemsJson
            }]
          } else {
            // 空配置或其他情况
            configTabs = [{
              id: 1,
              name: '配置',
              configItems: []
            }]
          }

          this.configData = {
            configName: data.key,
            description: data.keyDescription || '',
            configTabs: configTabs
          }

          // 设置默认激活的tab
          if (configTabs.length > 0) {
            this.activeTab = configTabs[0].key
          }

          // 处理配置值
          let configValues = {}
          try {
            const configValuesJson = JSON.parse(data.configValuesJson || '{}')
        
            const {default: defaultValue, ...rest} = configValuesJson
            configValues = {
              ...rest,
              ...defaultValue
            }
            console.log('%c ===>', 'font-size:20px;color:#5c5c;', configValues)
          } catch (e) {
            console.log('暂无已保存的配置值')
          }

          // 初始化表单数据（包含配置值）
          this.initFormData(configValues)
          this.isInit = true
        } else {
          this.$message.error('配置不存在')
        }
      } catch (error) {
        console.error('加载配置详情失败:', error)
        this.$message.error('加载配置详情失败')
      }
    },

    // 初始化表单数据 - 支持按tab分组
    initFormData(configValues = {}) {
      const values = {}
      // 检查是否有tab分组
      if (this.configData.configTabs && this.configData.configTabs.length > 0) {
        // 按tab分组初始化
        this.configData.configTabs.forEach(tab => {
          if (tab.configItems && tab.configItems.length > 0) {
            this.initFormDataRecursive(tab.configItems, configValues, values)
          }
        })
      }

      this.formData.values = values
    },

    // 递归初始化表单数据（委托给 utils.initFormDataRecursive）
    initFormDataRecursive(configItems, configValues, targetData) {
      return initFormDataRecursive(configItems, configValues, targetData)
    },

    // 获取类型标签
    getTypeLabel(type) {
      const typeItem = this.configItemTypes.find(item => item.value === type)
      return typeItem ? typeItem.label : type
    },

    // 保存配置值
    async saveConfigValues() {
      try {
        // 保存前校验：必填 + 图片宽高限制，错误收集到 fieldErrors 供 el-form-item 内联展示
        if (!this.validateAllValues()) {
          if (this._firstErrTabKey) {
            this.activeTab = this._firstErrTabKey
          }
          // 仍展示完整路径提示，便于深层定位
          const firstKey = Object.keys(this.fieldErrors)[0]
          const first = this.fieldErrors[firstKey]
          if (first && first.path) {
            this.$message.warning(`${first.path} ${first.message}`)
          } else {
            this.$message.warning('请检查标红字段后重试')
          }
          return
        }

        this.saving = true

        // 处理配置值，特别是 link 类型的配置项
        const processedValues = { ...this.formData.values }

        // 构造保存数据 - 保持tab分组结构
        console.log('%c ===>', 'font-size:20px;color:#5c5c;', processedValues)
        const saveData = {
          key: this.configKey,
          configValuesJson: JSON.stringify(processedValues)
        }

        await saveValue(saveData)
        this.fieldErrors = {}
        this.$message.success('保存成功')
      } catch (error) {
        console.error('保存失败:', error)
        this.$message.error('保存失败: ' + (error.message || '未知错误'))
      } finally {
        this.saving = false
      }
    },

    // 校验所有 tab 的配置值，错误写入 this.fieldErrors，返回是否有错
    validateAllValues() {
      const errors = {}
      this._firstErrTabKey = null
      const tabs = this.configData.configTabs || []
      for (const tab of tabs) {
        this.collectErrors(tab.configItems || [], this.formData.values, tab.key, '', `Tab「${tab.name}」`, errors)
      }
      this.fieldErrors = errors
      return Object.keys(errors).length === 0
    },

    // 递归收集单层配置项的错误
    // errKeyPrefix：当前层 errKey 前缀（顶层 ''，list 子项为 `${listKey}.${rowId}.`）
    // pathPrefix：用于 toast 的可读路径
    collectErrors(items, values, tabKey, errKeyPrefix, pathPrefix, errors) {
      if (!items || !items.length) return
      for (const item of items) {
        if (!item || !item.key) continue
        // 隐藏项不渲染、不参与校验（用户看不到也无从填写）
        if (item.hidden) continue
        const v = values[item.key]
        const errKey = errKeyPrefix + item.key
        const path = `${pathPrefix} -> ${item.name || item.key}`
        let msg = ''

        // 必填
        if (item.required) {
          if (item.type === 'list') {
            if (!Array.isArray(v) || v.length === 0) msg = '为必填，至少需要一项'
          } else if (item.type === 'group') {
            // group 必填：检查 children 各字段是否有值（由子项自身 required 控制，此处不额外限制）
          } else if (Array.isArray(v)) {
            // 多选类型（如多选分类）存为数组，空数组视为未填
            if (v.length === 0) msg = '为必填项'
          } else if (v === '' || v == null) {
            msg = '为必填项'
          }
        }

        // 图片宽高限制
        if (!msg && item.type === 'image' && item.imageCheck && v) {
          const dims = this.parseImgDims(v)
          const cw = Number(item.imageCheck.width) || 0
          const ch = Number(item.imageCheck.height) || 0
          if (cw && dims.width && dims.width !== cw) {
            msg = `图片宽度须为 ${cw}px`
          } else if (ch && dims.height && dims.height !== ch) {
            msg = `图片高度须为 ${ch}px`
          }
        }

        if (msg) {
          errors[errKey] = { message: msg, path }
          if (!this._firstErrTabKey) {
            this._firstErrTabKey = tabKey
          }
        }

        // list 类型递归校验每一行
        if (item.type === 'list' && item.children && item.children.length) {
          const arr = Array.isArray(v) ? v : []
          for (let i = 0; i < arr.length; i++) {
            const rowPath = `${path}[第${i + 1}行]`
            const rowPrefix = `${errKey}.${arr[i] && arr[i].id}.`
            this.collectErrors(item.children, arr[i], tabKey, rowPrefix, rowPath, errors)
          }
        }

        // group 类型递归校验子项（数据为单个对象）
        if (item.type === 'group' && item.children && item.children.length) {
          const obj = (v && typeof v === 'object' && !Array.isArray(v)) ? v : {}
          const groupPrefix = `${errKey}.`
          this.collectErrors(item.children, obj, tabKey, groupPrefix, path, errors)
        }
      }
    },

    // 从图片值解析宽高（格式 path?width=200&height=100）
    parseImgDims(val) {
      if (!val || typeof val !== 'string') return {}
      const qIdx = val.indexOf('?')
      if (qIdx === -1) return {}
      const params = {}
      val.slice(qIdx + 1).split('&').forEach(p => {
        const [k, v] = p.split('=')
        if (k) params[k] = v
      })
      return {
        width: Number(params.width) || 0,
        height: Number(params.height) || 0
      }
    },

    // 重置表单
    resetForm() {
      this.$confirm('确定要重置所有配置项吗？', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(() => {
        this.initFormData()
        this.$message.success('重置成功')
      })
    },

    // 返回
    goBack() {
      this.$router.go(-1)
    }
  }
}
</script>

<style scoped>
.mg-tit-bar {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

.mg-tit-bar h1 {
  font-size: 20px;
  font-weight: 600;
  color: var(--cl-text, #303133);
  margin: 0;
  letter-spacing: 0.5px;
}

.config-form-section {
  background: var(--cl-bg, #fff);
  border-radius: var(--cl-radius-md, 6px);
  padding: 24px 28px;
  margin-bottom: 20px;
  box-shadow: var(--cl-shadow-sm, 0 1px 3px rgba(0,0,0,0.06));
}

.empty-config {
  text-align: center;
  padding: 60px 0;
  color: var(--cl-text-secondary, #909399);
}

.empty-config i {
  font-size: 48px;
  margin-bottom: 16px;
  display: block;
}

.form-actions {
  text-align: center;
  padding: 24px 0 8px;
  margin-top: 8px;
  border-top: 1px solid var(--cl-border-soft, #ebeef5);
}

.form-actions .el-button {
  margin: 0 8px;
  min-width: 96px;
}

.tab-content {
  padding: 8px 0;
}

/* Tab 样式 */
:deep(.el-tabs__header) {
  margin-bottom: 0;
}

:deep(.el-tabs__content) {
  padding: 20px;
  border: 1px solid var(--cl-border-soft, #ebeef5);
  border-top: none;
  border-radius: 0 0 var(--cl-radius-md, 6px) var(--cl-radius-md, 6px);
}

:deep(.el-tabs--card > .el-tabs__header .el-tabs__item) {
  font-weight: 500;
}

/* 表单宽度：阅读友好的列宽，列表/卡片可撑满 */
.el-form-item {
  max-width: 1000px;
  margin-bottom: 0;
}
</style>