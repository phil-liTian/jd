<template>
  <el-card style="margin: 12px" v-loading="loading">
    <h3>用户信息</h3>
    <el-divider />

    <div v-if="!loading && userInfo">
      <!-- 基础信息 -->
      <div class="info-section">
        <h4 class="section-title">基础信息</h4>
        <el-row :gutter="20" class="info-row">
          <el-col :span="12">
            <div class="info-item">
              <span class="label">用户ID：</span>
              <span class="value">{{ userInfo.userId || '-' }}</span>
            </div>
          </el-col>
          <el-col :span="12">
            <div class="info-item">
              <span class="label">用户昵称：</span>
              <span class="value">{{ userInfo.nickName || '-' }}</span>
            </div>
          </el-col>
        </el-row>

        <el-row :gutter="20" class="info-row">
          <el-col :span="12">
            <div class="info-item">
              <span class="label">手机号：</span>
              <span class="value">{{ userInfo.mobile || '-' }}</span>
            </div>
          </el-col>
          <el-col :span="12">
            <div class="info-item">
              <span class="label">来源系统：</span>
              <span class="value">{{ dataSourceText }}</span>
            </div>
          </el-col>
        </el-row>

        <el-row :gutter="20" class="info-row">
          <el-col :span="12">
            <div class="info-item">
              <span class="label">注册项目：</span>
              <span class="value">{{ userInfo.sourceMallID || '-' }}</span>
            </div>
          </el-col>
          <el-col :span="12">
            <div class="info-item">
              <span class="label">注册日期：</span>
              <span class="value">{{ userInfo.createTime || '-' }}</span>
            </div>
          </el-col>
        </el-row>

        <el-row :gutter="20" class="info-row">
          <el-col :span="12">
            <div class="info-item">
              <span class="label">黑名单：</span>
              <span class="value">{{ userInfo.userBlackStatus === 1 ? '生效' : '-' }}</span>
            </div>
          </el-col>
        </el-row>

      </div>
    </div>

    <!-- 加载状态 -->
    <div v-else-if="loading" class="loading-container">
      <el-skeleton :rows="8" animated />
    </div>

    <!-- 错误状态 -->
    <div v-else-if="error" class="error-container">
      <el-result icon="error" title="加载失败" :sub-title="error"> </el-result>
    </div>

    <!-- 无数据状态 -->
    <div v-else class="no-data-container">
      <el-result icon="info" title="暂无数据" sub-title="未找到用户信息"> </el-result>
    </div>
  </el-card>
</template>

<script lang="ts" setup>
import { ref, onMounted, watch, computed } from 'vue'
import { ElMessage } from 'element-plus'
import { chatworkWorkbenchGetUserInfoAPI } from '@/api/chatwork'

const route = useRoute()

// 定义 props
interface Props {
  mpUserId?: string
}

const props = withDefaults(defineProps<Props>(), {
  mpUserId: '',
})

// 定义API返回的用户信息接口（扁平化结构，小驼峰命名）
interface ApiUserInfo {
  userId: number
  nickName: string
  mobile: string
  createTime: string | null
  sourceMallID: number
  dataSource: string
  mallName?: string
  userBlackStatus?: number
}

// API响应接口
interface ApiResponse {
  m: number
  d: {
    bizCode: number
    data: ApiUserInfo
    msg: string
  }
}

// 响应式数据
const userInfo = ref<ApiUserInfo | null>(null)
const loading = ref(false)
const error = ref('')

// 来源系统映射表
const sourceMap: Record<string, string> = {
  '1': '安卓',
  '2': '苹果',
  '3': '网站',
  '4': '商家设备',
  '5': '微信接口',
  '6': 'Portal',
  '7': '支付宝App',
  '8': '车场成万定制',
  '9': '平安付',
  '10': '新美大',
  '11': '微信小程序',
  '12': '微信会员卡',
  '13': '美味',
  '14': '及刻快应用',
  '15': '淘宝',
  '16': '招商银行',
  '17': '管理后台',
  '18': 'Pos',
  '19': '智慧大屏',
  '20': '智慧大屏至移动端',
  '21': '支付宝小程序',
  '22': '云闪付',
  '23': '抖店',
  '24': '抖音小程序',
  '25': '美团',
  '26': '点评',
  '27': '支付宝NFC',
}

// 计算属性：映射来源系统
const dataSourceText = computed(() => {
  const source = userInfo.value?.dataSource
  return source ? sourceMap[source] || '-' : '-'
})

// 根据 mpUserId 加载用户信息
const loadUserInfo = async (userId?: string) => {
  if (!userId) {
    error.value = '用户ID不能为空'
    return
  }

  loading.value = true
  error.value = ''

  const data = {
    mpUserId: userId,
    mallId: route.query.mallID,
  }

  try {
    const res = (await chatworkWorkbenchGetUserInfoAPI(data)) as ApiResponse
    if (res.m == 1 && res?.d?.bizCode === 1) {
      userInfo.value = res.d.data
      console.log('用户信息加载成功:', res.d.data)
    } else {
      error.value = res.d.msg || '获取用户信息失败'
      ElMessage.error(error.value)
    }
  } catch (err) {
    console.error('获取用户信息失败:', err)
    error.value = '网络请求失败，请稍后重试'
    ElMessage.error(error.value)
  } finally {
    loading.value = false
  }
}

// 辅助方法：获取身份类型文本
const getIdentityTypeText = (type: number): string => {
  const typeMap: Record<number, string> = {
    0: '未知',
    1: '内部用户',
    2: '单商场用户',
    3: '单商家用户',
    4: '多商场用户',
    5: '连锁商户用户',
    6: '运营用户',
    7: '供应商用户',
    8: '集团商场用户',
    9: '未知',
  }
  return typeMap[type] || '未知'
}

// 辅助方法：获取付费类型文本
const getPayTypeText = (type: number): string => {
  const typeMap: Record<number, string> = {
    0: '未支付',
    1: '已支付',
    2: '免费',
  }
  return typeMap[type] || '未知'
}

// 辅助方法：获取状态文本
const getStatusText = (status: number): string => {
  const statusMap: Record<number, string> = {
    0: '禁用',
    1: '正常',
    2: '冻结',
  }
  return statusMap[status] || '未知'
}

// 辅助方法：获取站点类型文本
const getSiteTypeText = (type: number): string => {
  const typeMap: Record<number, string> = {
    0: '未知',
    1: '商场',
    2: '店铺',
    3: '品牌',
  }
  return typeMap[type] || '未知'
}

// 监听 mpUserId 变化
watch(
  () => props.mpUserId,
  (newUserId) => {
    if (newUserId) {
      loadUserInfo(newUserId)
    }
  },
  { immediate: true }
)

onMounted(() => {
  if (props.mpUserId) {
    loadUserInfo(props.mpUserId)
  }
})
</script>

<style scoped>
.info-section {
  margin-bottom: 32px;
}

.section-title {
  font-size: 16px;
  font-weight: 600;
  color: #303133;
  margin-bottom: 16px;
  /* padding-left: -8px; */
  /* border-left: 4px solid #409eff; */
}

.info-row {
  margin-bottom: 16px;
}

.info-item {
  display: flex;
  align-items: center;
  padding: 8px 0;
}

.label {
  font-weight: 500;
  color: #606266;
  max-width: 120px;
  flex-shrink: 0;
  margin-left: 10px;
}

.value {
  color: #303133;
  flex: 1;
}

.no-data {
  color: #909399;
  text-align: center;
  padding: 20px;
  font-style: italic;
}

.loading-container,
.error-container,
.no-data-container {
  padding: 40px 20px;
  text-align: center;
}

.mall-list {
  background-color: #f8f9fa;
  padding: 16px;
  border-radius: 8px;
  border: 1px solid #e9ecef;
}

/* 响应式设计 */
@media (max-width: 768px) {
  .info-row .el-col {
    margin-bottom: 8px;
  }

  .label {
    min-width: 100px;
  }
}
</style>
