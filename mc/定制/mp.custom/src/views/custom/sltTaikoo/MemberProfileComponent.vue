<template>
  <div class="member-profile-container">
    <!-- 会员画像弹窗 -->
    <el-dialog
      title="会员画像"
      :visible.sync="localVisible"
      width="600px"
      @close="handleClose"
      append-to-body
    >
      <div class="member-profile" v-loading="loading">
        <div v-if="loading" class="loading-container">
        </div>
        <div v-else-if="!hasProfile" class="no-data">
          <el-empty description="暂无会员画像信息"></el-empty>
        </div>
        <div v-else class="profile-content">
          <div class="info-section">
           
            <div class="info-row" v-for="(value, key) in displayProfile" :key="key">
              <span class="label">{{ formatLabel(key) }}：</span>
              <span class="value">{{ value || '--' }}</span>
            </div>
          </div>
        </div>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { getMemberProfile } from '@/api/sltTaikoo/vicReservation'

export default {
  name: 'MemberProfileComponent',
  
  props: {
    cardNo: {
      type: String,
      default: ''
    },
    mobile: {
      type: String,
      default: ''
    },
    visible: {
      type: Boolean,
      default: false
    }
  },
  
  data() {
    return {
      loading: false,
      localVisible: false,
      memberProfile: {},
      labelMap: {
        // 根据实际返回的字段添加对应的中文标签
        key: '会员标识',
        name: '会员姓名',
        gender: '性别',
        age: '年龄',
        level: '会员等级',
        points: '积分',
        visitCount: '到访次数',
        lastVisitDate: '最近到访日期',
        consumeAmount: '消费金额',
        consumeCount: '消费次数',
        preferCategory: '偏好品类',
        preferBrand: '偏好品牌'
      }
    }
  },
  
  computed: {
    hasProfile() {
      return Object.keys(this.memberProfile).length > 0
    },
    
    displayProfile() {
      // 过滤和格式化要显示的会员画像信息
      const profile = {}
      
      // 遍历会员画像数据，只显示有值的字段
      Object.keys(this.memberProfile).forEach(key => {
         profile[key] = this.memberProfile[key]
      })
      
      return profile
    }
  },
  
  watch: {
    cardNo: {
      handler(newVal) {
        if (newVal) {
          this.loadMemberProfile()
        }
      },
      immediate: true
    },
    visible: {
      handler(newVal) {
        this.localVisible = newVal
      },
      immediate: true
    },
    localVisible(val) {
      if (!val) {
        this.$emit('update:visible', false)
      }
    }
  },
  
  methods: {
    // 加载会员画像信息
    async loadMemberProfile() {
      if (!this.cardNo && !this.mobile) {
        console.warn('无法获取会员画像：缺少会员卡号或手机号')
        return
      }

      this.loading = true
      this.memberProfile = {}

      try {
        // 获取商场ID
        const mallId = this.$store.getters.mallId || 1
        
        // 调用会员画像接口
        const params = {
          cardNo: this.cardNo || ''
        }
        const response = await getMemberProfile(params)

        if (response.d && response.d.bizCode === 1) {
          this.memberProfile = response.d.data || {}
          this.$emit('profile-loaded', this.memberProfile)
        } else {
          console.error('获取会员画像失败:', response.d?.msg || '未知错误')
          this.$emit('profile-error', response.d?.msg || '未知错误')
        }
      } catch (error) {
        console.error('获取会员画像失败:', error)
        this.$emit('profile-error', error.message || '未知错误')
      } finally {
        setTimeout(() => {
          this.loading = false
        }, 300)
      }
    },
    
    // 格式化标签名称
    formatLabel(key) {
      return this.labelMap[key] || key
    },
    
    // 处理弹窗关闭
    handleClose() {
      this.$emit('update:visible', false)
      this.$emit('close')
    }
  }
}
</script>

<style scoped lang="scss">
.el-dialog {
  text-align: left;
}

.loading-container {
  width: 400px;
  height: 345px;
}

.no-data {
  padding: 20px 0;
  text-align: center;
}

.info-section {
  margin-bottom: 20px;
  border-bottom: 1px solid #f0f0f0;
  padding-bottom: 15px;

  &:last-child {
    border-bottom: none;
    margin-bottom: 0;
  }
}

.section-title {
  font-size: 14px;
  font-weight: 600;
  color: #303133;
  margin: 0 0 12px 0;
  padding-left: 8px;
  border-left: 3px solid #409eff;
}

.info-row {
  display: flex;
  margin-bottom: 8px;
  font-size: 14px;
  line-height: 20px;
}

.label {
  color: #606266;
  flex-shrink: 0;
  padding-left: 20px;
  margin-bottom: 5px;
}

.value {
  color: #303133;
  flex: 1;
  word-break: break-all;
}
</style>