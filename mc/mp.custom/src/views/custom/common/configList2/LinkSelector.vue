<template>
  <div class="link-selector">
    <!-- 未选中时显示按钮 -->
    <el-button
      v-if="!hasLink"
      :size="size"
      type="primary"
      plain
      @click="showLinkDialog"
    >
      {{ placeholder }}
    </el-button>
    
    
    <!-- 选中后显示链接 -->
    <div v-else class="link-display-wrapper">
   
      <el-link
        :href="linkValue"
        :target="target"
        :type="linkType"
        :underline="underline"
        class="link-display"
        @click.prevent="showLinkDialog"
      >
        {{ linkDisplayText }}
      </el-link>
      <el-button
        type="text"
        size="small"
        icon="el-icon-edit"
        @click="showLinkDialog"
        class="edit-btn"
      />
    </div>
    
    <!-- 链接选择弹窗 -->
    <el-dialog
      :title="'选择链接'"
      :visible.sync="dialogVisible"
      width="60%"
      :close-on-click-modal="false"
    >
      <custom-system
        v-if="isInit && dialogVisible"
        :ref="refName"
        :sysId="selectedSysId"
      />
      <div slot="footer" class="dialog-footer">
        <el-button @click="cancelSelection">取消</el-button>
        <el-button type="primary" @click="confirmSelection">确定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import customSystem from '@/components/custom-system'

export default {
  name: 'LinkSelector',
  components: {
    customSystem
  },
  props: {
    value: {
      type: [String, Object],
      default: ''
    },
    size: {
      type: String,
      default: 'small'
    },
    placeholder: {
      type: String,
      default: '请选择链接'
    },
    isInit: {
      type: Boolean,
      default: false
    },
    linkType: {
      type: String,
      default: 'primary'
    },
    underline: {
      type: Boolean,
      default: false
    },
    target: {
      type: String,
      default: '_blank'
    }
  },
  data() {
    return {
      dialogVisible: false
    }
  },
  computed: {
    refName() {
      return `linkSelector_${this._uid}`
    },
    
    // 判断是否已有链接（仅 Url 或 ResDesc 视为有效链接，SysId 单独存在不算，避免选"无"时显示 id）
    hasLink() {
      if (typeof this.value === 'string') {
        return !!this.value
      }
      if (typeof this.value === 'object') {
        return !!(this.value && (this.value.Url || this.value.ResDesc))
      }
      return false
    },

    // 获取链接地址
    linkValue() {
      if (typeof this.value === 'string') {
        return this.value
      }
      if (typeof this.value === 'object' && this.value) {
        return this.value.Url || ''
      }
      return ''
    },

    // 获取系统ID
    selectedSysId() {
      if (typeof this.value === 'object' && this.value) {
        return this.value.SysId
      }
      return null
    },

    // 获取链接显示文本（不回退 SysId，避免把 id 当文本展示）
    linkDisplayText() {
      if (typeof this.value === 'string') {
        return this.value
      }
      if (typeof this.value === 'object' && this.value) {
        return this.value.Url || '已选择链接'
      }
      return '已选择链接'
    }
  },
  methods: {
    // 显示链接选择弹窗
    showLinkDialog() {
      this.dialogVisible = true
    },
    
    // 取消选择
    cancelSelection() {
      this.dialogVisible = false
    },
    
    // 确认选择
    async confirmSelection() {
      try {
        const customSystemRef = this.$refs[this.refName]
        
        if (customSystemRef && customSystemRef.getSysfunctionData) {
          const urlRes = await customSystemRef.getSysfunctionData()
          this.$emit('input', urlRes)
          this.$emit('change', urlRes)
        }
        
        this.dialogVisible = false
      } catch (error) {
        console.error('获取链接数据失败:', error)
        this.$message.error('获取链接数据失败')
      }
    }
  }
}
</script>

<style scoped>
.link-selector {
  display: flex;
  align-items: center;
}

.link-display-wrapper {
  display: flex;
  align-items: center;
  gap: 8px;
}

.link-display {
  flex: 1;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
  max-width: 500px;
  text-align: left;
}

.edit-btn {
  flex-shrink: 0;
  color: #409eff;
  padding: 5px;
}

.edit-btn:hover {
  color: #66b1ff;
}
</style>