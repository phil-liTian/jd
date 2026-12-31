<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ configData.configName || '配置详情' }}</h1>
      </div>
      <div class="mg-con-box">
        <!-- 配置项表单 -->
        <div class="config-form-section">
          <el-form ref="configForm" :model="formData" label-width="150px" size="medium">
            <template v-if="configData.configItems && configData.configItems.length > 0">
              <template v-for="(item, index) in configData.configItems">
                <!-- 文本输入 -->
                <el-form-item
                  v-if="item.type === 'input'"
                  :key="`input-${item.key || index}`"
                  :label="item.name"
                  :prop="`values.${item.key}`"
                >
                  <el-input
                    v-model="formData.values[item.key]"
                    :placeholder="`请输入${item.name}`"
                    clearable
                  />
                  <div class="item-description" v-if="item.description">
                    {{ item.description }}
                  </div>
                </el-form-item>

                <!-- 图片上传 -->
                <el-form-item
                  v-else-if="item.type === 'image'"
                  :key="`image-${item.key || index}`"
                  :label="item.name"
                  :prop="`values.${item.key}`"
                >
                  <custom-upload
                    :Iconfontsize="60"
                    :check="false"

                    :ShowSty="{ width: 150, height: 150 }"
                    :fKey="item.key"
                    v-model="formData.values"
                  ></custom-upload>
                  <div class="item-description" v-if="item.description">
                    {{ item.description }}
                  </div>
                </el-form-item>

                <!-- 富文本编辑 -->
                <el-form-item
                  v-else-if="item.type === 'richtext'"
                  :key="`richtext-${item.key || index}`"
                  :label="item.name"
                  :prop="`values.${item.key}`"
                >
                  <quill-editor
                    :id="`richtext_${item.key}`"
                    :ref="`richtext_${item.key}`"
                    v-model="formData.values[item.key]"
                    class="myQuillEditor wd-600"
                    :height="220"
                  ></quill-editor>
                  <div class="item-description" v-if="item.description">
                    {{ item.description }}
                  </div>
                </el-form-item>

                <!-- 时间选择 -->
                <el-form-item
                  v-else-if="item.type === 'datetime'"
                  :key="`datetime-${item.key || index}`"
                  :label="item.name"
                  :prop="`values.${item.key}`"
                >
                  <el-date-picker
                    v-model="formData.values[item.key]"
                    type="datetime"
                    :placeholder="`请选择${item.name}`"
                    format="yyyy-MM-dd HH:mm:ss"
                    value-format="yyyy-MM-dd HH:mm:ss"
                    style="width: 100%"
                  />
                  <div class="item-description" v-if="item.description">
                    {{ item.description }}
                  </div>
                </el-form-item>

                <!-- 颜色选择 -->
                <el-form-item
                  v-else-if="item.type === 'color'"
                  :key="`color-${item.key || index}`"
                  :label="item.name"
                  :prop="`values.${item.key}`"
                >
                  <div class="color-picker-wrapper">
                    <el-color-picker
                      v-model="formData.values[item.key]"
                      :predefine="predefineColors"
                    />
                    <el-input
                      v-model="formData.values[item.key]"
                      :placeholder="`请选择${item.name}`"
                      style="margin-left: 10px; flex: 1"
                    />
                  </div>
                  <div class="item-description" v-if="item.description">
                    {{ item.description }}
                  </div>
                </el-form-item>

                <!-- 链接选择 -->
                <el-form-item
                  v-else-if="item.type === 'link'"
                  :key="`link-${item.key || index}`"
                  :label="item.name"
                  :prop="`values.${item.key}`"
                >
                  <custom-system
                    v-if="isInit"
                    :ref="`editSys_${item.key}`"
                    :sysId="formData.values[item.key] && formData.values[item.key].SysId"
                    v-model="formData.values[item.key].SysId"
                  ></custom-system>
                  <div class="item-description" v-if="item.description">
                    {{ item.description }}
                  </div>
                </el-form-item>
              </template>
            </template>
            
            <div v-else class="empty-config">
              <i class="el-icon-info"></i>
              <p>该配置暂无配置项</p>
            </div>
          </el-form>
        </div>
        <!-- 操作按钮 -->
        <div class="form-actions">
          <el-button type="primary" @click="saveConfigValues" :loading="saving">
            {{ saving ? '保存中...' : '保存' }}
          </el-button>
          <el-button @click="resetForm">重置</el-button>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { getMallExtentionConfig, addMallExtentionConfig } from '@/api/common'
import customSystem from '@/components/custom-system'
import QuillEditor from '@/components/QuillEditor'
import customUpload from '@/components/customUpload'

export default {
  name: 'ConfigDetail',
  components: {
    customSystem,
    QuillEditor,
    customUpload
  },
  data() {
    return {
      configKey: '',
      configData: {
        configName: '',
        description: '',
        configItems: []
      },
      isInit: false,
      formData: {
        values: {}
      },
      saving: false,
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
        { label: '链接选择', value: 'link' }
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

        // 获取配置结构
        const response = await getMallExtentionConfig({
          ConfigKey: configKey + '_Config'
        })

        if (response.d && response.d.d) {
          const configData = JSON.parse(response.d.d.configValue)
          this.configData = {
            configName: configData.configName || '配置详情',
            description: configData.description || '',
            configItems: configData.configItems || []
          }

          // 初始化表单数据
          this.initFormData()
        } else {
          this.$message.error('配置不存在')
        }

        // 获取配置值
        await this.loadConfigValues()
      } catch (error) {
        console.error('加载配置详情失败:', error)
        this.$message.error('加载配置详情失败')
      }
    },

    // 初始化表单数据
    initFormData() {
      const values = {}
      this.configData.configItems.forEach(item => {
        if (item.type === 'image') {
          values[item.key] = ''
        } else {
          values[item.key] = ''
        }
      })
      
      this.formData.values = values
    },

    // 加载配置值
    async loadConfigValues() {
      try {
        const response = await getMallExtentionConfig({
          ConfigKey: this.configKey + '_Values'
        })

        if (response.d && response.d.d) {
          const configValues = JSON.parse(response.d.d.configValue)
          // 合并已保存的值
          Object.assign(this.formData.values, configValues)
        }
      } catch (error) {
        console.log('暂无已保存的配置值')
      }
      this.isInit = true
    },

    // 获取类型标签
    getTypeLabel(type) {
      const typeItem = this.configItemTypes.find(item => item.value === type)
      return typeItem ? typeItem.label : type
    },

    // 保存配置值
    async saveConfigValues() {
      try {
        this.saving = true

        // 处理配置值，特别是 link 类型的配置项
        const processedValues = { ...this.formData.values }
        
        // 遍历配置项，处理 link 类型
        for (const item of this.configData.configItems) {
          if (item.type === 'link') {
            const refName = `editSys_${item.key}`
            let customSystemRef = this.$refs[refName]
            
            // 处理 ref 可能是数组的情况
            if (Array.isArray(customSystemRef)) {
              customSystemRef = customSystemRef[0]
            }
            
            if (customSystemRef && customSystemRef.getSysfunctionData) {
              try {
                const urlRes = await customSystemRef.getSysfunctionData()
                processedValues[item.key] = urlRes
              
              } catch (error) {
                console.error(`获取 ${item.name} 系统功能数据失败:`, error)
              }
            }
          }
        }

        // 构造保存数据
        const saveData = {
          configkey: this.configKey + '_Values',
          description: '配置项值',
          configvalue: JSON.stringify(processedValues),
          valuetype: 0
        }

        await addMallExtentionConfig(saveData)
        this.$message.success('保存成功')
      } catch (error) {
        console.error('保存失败:', error)
        this.$message.error('保存失败: ' + (error.message || '未知错误'))
      } finally {
        this.saving = false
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
  color: #303133;
  margin: 0;
}

.config-form-section {
  background: #fff;
  border-radius: 4px;
  padding: 20px;
  margin-bottom: 20px;
}



.item-description {
  margin-top: 5px;
  font-size: 12px;
  color: #909399;
  line-height: 1.4;
}


.color-picker-wrapper {
  display: flex;
  align-items: center;
  width: 100%;
}

.empty-config {
  text-align: center;
  padding: 60px 0;
  color: #909399;
}

.empty-config i {
  font-size: 48px;
  margin-bottom: 16px;
  display: block;
}

.form-actions {
  text-align: center;
  padding: 30px 0;
  margin-top: 20px;
}

.form-actions .el-button {
  margin: 0 10px;
  min-width: 100px;
}
.el-form-item{
  width: 800px;
  margin-bottom: 40px;
}
</style>