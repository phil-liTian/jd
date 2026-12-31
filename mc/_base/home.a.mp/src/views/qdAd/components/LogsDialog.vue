<template>
  <el-dialog title="项目操作日志" :visible.sync="dialogVisible" width="800px" :close-on-click-modal="false"
    @close="handleClose">
    <div class="logs-container" v-loading="loading">

      <!-- 日志列表 -->
      <el-table :data="logsData" border style="width: 100%">
        <el-table-column prop="createTime" label="操作时间" width="160" />
        <el-table-column prop="creator" label="操作人" width="120" />
        <el-table-column prop="advertiseProjectManagementId" label="项目ID" width="100" />
        <el-table-column label="操作类型" width="100">
          <template slot-scope="scope">
            <el-tag :type="getOperationTypeTag(getOperationType(scope.row))">
              {{ getOperationTypeText(getOperationType(scope.row)) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作内容" min-width="400">
          <template slot-scope="scope">
            <div v-html="formatOperationContent(scope.row)"></div>
          </template>
        </el-table-column>
      </el-table>

    </div>
  </el-dialog>
</template>

<script>
import { getAdvertiseModifyLog } from '@/api/qdAd'

export default {
  name: 'LogsDialog',
  props: {
    visible: {
      type: Boolean,
      default: false
    },
    projectId: {
      type: [String, Number],
      default: null
    },
    projectName: {
      type: String,
      default: ''
    }
  },
  data() {
    return {
      loading: false,
      logsData: [],
      dialogVisible: false
    }
  },
  watch: {
    visible(val) {
      this.dialogVisible = val
      if (val && this.projectId) {
        this.fetchLogs()
      }
    }
  },
  methods: {
    // 获取日志数据
    async fetchLogs() {
      if (!this.projectId) return

      this.loading = true
      try {
        const params = {
          id: this.projectId
        }

        const response = await getAdvertiseModifyLog(params)
        // 适配新旧返回格式
        const bizCode = response.d?.bizCode;
        const responseData = response.d?.data;
        const msg = response.d?.msg;

        if (bizCode === 1) {
          // 直接使用原始数据
          this.logsData = responseData || []
        } else {
          this.$message.error(msg || '获取日志失败')
          this.logsData = []
        }
      } catch (error) {
        this.$message.error('获取日志失败')
      } finally {
        this.loading = false
      }
    },


    // 关闭弹窗
    handleClose() {
      this.$emit('update:visible', false)
      this.resetData()
    },

    // 重置数据
    resetData() {
      this.logsData = []
    },

    // 获取操作类型标签
    getOperationTypeTag(type) {
      const tagMap = {
        create: 'success',
        update: 'warning',
        enable: 'success',
        disable: 'danger'
      }
      return tagMap[type] || 'info'
    },

    // 获取操作类型文本
    getOperationTypeText(type) {
      const textMap = {
        create: '新增',
        update: '编辑',
        enable: '启用',
        disable: '禁用'
      }
      return textMap[type] || type
    },

    // 格式化操作内容
    formatOperationContent(log) {
      if (!log.before) {
        return '创建项目'
      }

      if (log.before && log.after) {
        try {
          const beforeObj = typeof log.before === 'string' ? JSON.parse(log.before) : log.before
          const afterObj = typeof log.after === 'string' ? JSON.parse(log.after) : log.after

          // 字段名中文映射
          const fieldNameMap = {
            'projectSharingRatio': '项目分成比例',
            'openScreenAdvertiseCode': '开屏广告',
            'enableStatus': '启用状态',
            'mallName': '项目名称',
            'mallId': '项目编码',
            'startTime': '开始时间',
            'endTime': '结束时间',
            'status': '状态',
            'advertiseType': '广告类型',
            'advertiseContent': '广告内容',
            'advertiseLink': '广告链接',
            'advertiseImage': '广告图片',
            'sortOrder': '排序',
            'description': '描述',
            'createTime': '创建时间',
            'updateTime': '更新时间',
            'creator': '创建人',
            'updater': '更新人'
          }

          // 只找出有差异的字段
          const changes = []
          const allKeys = new Set([...Object.keys(beforeObj), ...Object.keys(afterObj)])

          allKeys.forEach(key => {
            const beforeVal = beforeObj[key]
            const afterVal = afterObj[key]

            if (beforeVal !== afterVal) {
              changes.push({
                field: key,
                before: beforeVal,
                after: afterVal
              })
            }
          })

          if (changes.length === 0) {
            return '无字段变更'
          }

          // 只显示差异字段，不包含JSON格式
          return changes.map(change => {
            const chineseFieldName = fieldNameMap[change.field] || change.field
            return `<div class="field-change">
              <span class="field-name">${chineseFieldName}:</span>
              <span class="before-value">${this.formatValue(change.before, change.field)}</span>
              <span class="change-arrow">→</span>
              <span class="after-value">${this.formatValue(change.after, change.field)}</span>
            </div>`
          }).join('')
        } catch (error) {
          console.error('格式化日志数据失败:', error)
          return `变更前: ${log.before} → 变更后: ${log.after}`
        }
      }

      return '字段变更'
    },

    // 格式化显示值
    formatValue(value, field) {
      if (value === null || value === undefined) {
        return '空'
      }
      if (field === 'enableStatus') {
        return value ? '开启' : '关闭'
      }
      if (typeof value === 'boolean') {
        return value ? '是' : '否'
      }
      if (typeof value === 'object') {
        return JSON.stringify(value)
      }
      return String(value)
    },

    // 判断操作类型
    getOperationType(log) {
      if (!log.before && !log.after) {
        return 'create'
      }
      return log.before && log.after ? 'update' : 'create'
    }
  }
}
</script>

<style lang="scss" scoped>
.logs-container {
  padding: 20px;
}

// 字段变更显示样式
.field-change {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 4px 0;
  font-size: 13px;
  line-height: 1.4;

  &:not(:last-child) {
    border-bottom: 1px solid #f0f0f0;
  }
}

.field-name {
  font-weight: 500;
  color: #495057;
  min-width: 80px;
  flex-shrink: 0;
}

.before-value {
  background-color: #ffeef0;
  color: #d73a49;
  padding: 2px 6px;
  border-radius: 3px;
  font-family: 'Consolas', 'Monaco', 'Courier New', monospace;
  font-size: 12px;
  border: 1px solid #f5c6cb;
  max-width: 200px;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.change-arrow {
  color: #6c757d;
  font-weight: bold;
  font-size: 14px;
}

.after-value {
  background-color: #f0fff4;
  color: #28a745;
  padding: 2px 6px;
  border-radius: 3px;
  font-family: 'Consolas', 'Monaco', 'Courier New', monospace;
  font-size: 12px;
  border: 1px solid #c3e6cb;
  max-width: 200px;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

// 响应式设计
@media (max-width: 768px) {
  .field-change {
    flex-direction: column;
    align-items: flex-start;
    gap: 4px;
  }

  .field-name {
    min-width: auto;
  }
}
</style>