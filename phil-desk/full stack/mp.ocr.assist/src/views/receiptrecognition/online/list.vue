<template>
  <div class="page-main">
    <div class="page-content">
      <pageTitle />
      <div class="pageManage">
        <!-- 搜索区域 -->
        <div class="page-search">
          <el-form :inline="true" :model="formData" ref="formRef" class="demo-form-inline" @submit.prevent>
            <el-form-item label="图片地址" prop="imageUrl" :rules="[
              {
                required: true,
                message: '请输入图片地址',
                trigger: 'blur',
              },
              {
                type: 'url',
                message: '请输入正确的图片地址',
                trigger: ['blur', 'change'],
              },
            ]">
              <el-input v-model="formData.imageUrl" placeholder="请输入图片地址" type="text" clearable class="search-input"
                @keyup.enter="handleSearch()">
                <template #prefix>
                  <el-icon>
                    <Picture />
                  </el-icon>
                </template>
              </el-input>
            </el-form-item>
            <el-form-item>
              <el-button type="primary" round :icon="Search" @click="handleSearch()" :loading="loading">查询</el-button>
              <el-button round :icon="Refresh" @click="reset()" :disabled="loading">重置</el-button>
              <el-button round :icon="View" @click="handlePreview()">预览</el-button>
            </el-form-item>
          </el-form>
        </div>

        <el-dialog v-model="previewVisible" title="图片预览" width="1200px" align-center append-to-body destroy-on-close>
          <div style="height: 800px; width: 100%;">
            <ImageViewer :imageUrl="formData.imageUrl" />
          </div>
        </el-dialog>

        <!-- 初始欢迎/引导区域 -->
        <div class="welcome-section" v-if="!hasResult">
          <div class="welcome-content">

            <div class="feature-cards">
              <div class="feature-card">
                <div class="icon-wrapper bg-blue">
                  <el-icon>
                    <Document />
                  </el-icon>
                </div>
                <h3>全票面OCR</h3>
                <p>支持多格式票据全字段文字识别，精准提取元数据信息</p>
              </div>

              <div class="feature-card">
                <div class="icon-wrapper bg-green">
                  <el-icon>
                    <Cpu />
                  </el-icon>
                </div>
                <h3>AI 结构化分析</h3>
                <p>自动解析商户名称、金额、交易时间等关键字段，输出结构化数据</p>
              </div>

              <div class="feature-card">
                <div class="icon-wrapper bg-red">
                  <el-icon>
                    <WarnTriangleFilled />
                  </el-icon>
                </div>
                <h3>篡改检测</h3>
                <p>深度检测图片篡改痕迹，提供篡改置信度评分及可视化热力图</p>
              </div>
            </div>

          </div>
        </div>

        <!-- 内容区域 -->
        <div class="result-section" v-if="hasResult">
          <!-- 1. AI识别内容 -->
          <div class="content-card mb-24">
            <div class="section-header">
              <div class="header-left">
                <span class="title">AI识别内容</span>
              </div>
            </div>
            <div class="card-body">
              <el-table :data="aiTableData" style="width: 100%" :border="false" :key="forceUpdateKey"
                class="custom-table" v-if="tableData.aiIdentifyContentModel">
                <el-table-column prop="fieldLabel" label="字段名称" width="120">
                  <template #default="scope">
                    <span class="field-label">{{ scope.row.fieldLabel }}</span>
                  </template>
                </el-table-column>
                <el-table-column v-for="attr in detailAttributes" :key="attr.key" :label="attr.label" min-width="100">
                  <template #default="scope">
                    <div class="cell-content">
                      {{ scope.row[attr.key] || '-' }}
                    </div>
                  </template>
                </el-table-column>
              </el-table>
              <el-empty v-else description="暂无AI识别内容" :image-size="100" />
            </div>
          </div>

          <!-- 2. 票面识别内容 -->
          <div class="content-card mb-24">
            <div class="section-header">
              <div class="header-left">
                <span class="title">票面识别内容</span>
              </div>
            </div>
            <div class="card-body">
              <template v-if="tableData.scannerIdentifyContentModel">
                <div class="info-grid">
                  <div class="info-item full-width">
                    <span class="label">内容:</span>
                    <span class="value highlight">{{ tableData.scannerIdentifyContentModel.text || '-' }}</span>
                  </div>
                  <div class="info-item">
                    <span class="label">版本号:</span>
                    <span class="value">{{ tableData.scannerIdentifyContentModel.version || '-' }}</span>
                  </div>
                  <div class="info-item">
                    <span class="label">模型ID:</span>
                    <span class="value">{{ tableData.scannerIdentifyContentModel.id || '-' }}</span>
                  </div>
                  <div class="info-item full-width">
                    <span class="label">提示词:</span>
                    <span class="value code-font">{{ tableData.scannerIdentifyContentModel.prompt || '-' }}</span>
                  </div>
                </div>
              </template>
              <el-empty v-else description="无票面识别内容" :image-size="60" />
            </div>
          </div>

          <!-- 3. 图片旋转角度 -->
          <div class="content-card mb-24">
            <div class="section-header">
              <div class="header-left">
                <span class="title">图片旋转角度</span>
              </div>
            </div>
            <div class="card-body">
              <template v-if="tableData.photoRotateAngleModel">
                <div class="info-grid three-cols">
                  <div class="stat-box">
                    <div class="stat-label">旋转角度</div>
                    <div class="stat-value">{{ tableData.photoRotateAngleModel.rotation || 0 }}°</div>
                  </div>
                  <div class="stat-box">
                    <div class="stat-label">Exif旋转</div>
                    <div class="stat-value">{{ tableData.photoRotateAngleModel.rotationWithExif || 0 }}°</div>
                  </div>
                  <div class="stat-box">
                    <div class="stat-label">置信度分数</div>
                    <div class="stat-value">{{ tableData.photoRotateAngleModel.score || 0 }}</div>
                  </div>
                </div>
              </template>
              <el-empty v-else description="无旋转角度信息" :image-size="60" />
            </div>
          </div>

          <!-- 4. 图片篡改检测 -->
          <div class="content-card">
            <div class="section-header">
              <span class="title">篡改检测结果</span>
              <div v-if="tableData.detectPredictResultModel">
                <span :class="tableData.detectPredictResultModel.isTampered ? 'text-danger' : 'text-success'"
                  class="mr-2">
                  {{ tableData.detectPredictResultModel.isTampered ? '已篡改' : '未篡改' }}
                </span>
              </div>
            </div>
            <div class="card-body">
              <template v-if="tableData.detectPredictResultModel">
                <div class="tamper-overview">
                  <div class="overview-item">
                    <span class="label">疑似状态:</span>
                    <span :class="tableData.detectPredictResultModel.isSuspected ? 'text-danger' : 'text-success'">
                      {{ tableData.detectPredictResultModel.isSuspected ? '疑似篡改' : '无嫌疑' }}
                    </span>
                  </div>
                  <div class="overview-item">
                    <span class="label">总体分数:</span>
                    <span class="score">{{ tableData.detectPredictResultModel.score }}</span>
                  </div>
                  <div class="overview-item">
                    <el-link type="primary" :href="getFullTamperUrl(tableData.detectPredictResultModel.tamperUrl)"
                      target="_blank" :underline="false">
                      查看篡改详情图 <el-icon>
                        <ArrowRight />
                      </el-icon>
                    </el-link>
                  </div>
                </div>

                <el-table :data="filteredDetectInfo" style="width: 100%; margin-top: 16px;">
                  <el-table-column prop="text" label="检测项" />
                  <el-table-column prop="id" label="ID" show-overflow-tooltip />
                  <el-table-column prop="isTampered" label="是否篡改" align="center">
                    <template #default="scope">
                      <span :class="scope.row.isTampered ? 'text-danger' : 'text-success'">
                        {{ scope.row.isTampered ? '已篡改' : '未篡改' }}
                      </span>
                    </template>
                  </el-table-column>
                  <el-table-column prop="isSuspected" label="疑似篡改" align="center">
                    <template #default="scope">
                      <span :class="scope.row.isSuspected ? 'text-danger' : 'text-success'">
                        {{ scope.row.isSuspected ? '疑似' : '无嫌疑' }}
                      </span>
                    </template>
                  </el-table-column>
                  <el-table-column prop="score" label="分数" align="center" />
                  <el-table-column prop="version" label="版本" align="center" show-overflow-tooltip />
                  <el-table-column label="篡改图" align="center">
                    <template #default="scope">
                      <el-link v-if="scope.row.tamperUrl" type="primary" :href="getFullTamperUrl(scope.row.tamperUrl)"
                        target="_blank" :underline="false">
                        <el-icon>
                          <View />
                        </el-icon> 查看
                      </el-link>
                      <span v-else>-</span>
                    </template>
                  </el-table-column>
                </el-table>
              </template>
            </div>
          </div>
        </div>
        <!-- 底部演示数据按钮 -->
        <div class="demo-button-section" v-if="!hasResult">
          <div class="quick-start">
            <p>没有图片链接？试试演示数据：</p>
            <el-button type="primary" plain round @click="fillExample">
              <el-icon class="mr-1">
                <MagicStick />
              </el-icon>
              一键填入测试图片
            </el-button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { onMounted, ref, reactive, computed } from 'vue'
import { Search, Picture, Refresh, View, ArrowRight, Document, Cpu, WarnTriangleFilled, MagicStick } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import pageTitle from '@/components/pageTitle.vue'
import ImageViewer from '@/components/imageViewer.vue'
import { getReceiptRecognitionList } from '@/api/receiptrecognition'
import type { FormInstance } from 'element-plus'

const formRef = ref<FormInstance>()

const initialFormData = {
  imageUrl: "",
}

const formData = reactive({ ...initialFormData })
const baseUrl = ref('https://i1.mallcoo.cn/')
const searchRef = ref()
const tableData: any = ref(null) // 初始化为 null
const loading = ref(false)
const forceUpdateKey = ref(0)
const hasResult = computed(() => !!tableData.value)
const previewVisible = ref(false)

// 定义AI识别字段
const aiFields = ref([
  { label: '商户名称', key: 'shop' },
  { label: '商场名称', key: 'shopBranch' },
  { label: '交易单号', key: 'orderNbr' },
  { label: '支付方式', key: 'payment' },
  { label: '应付金额', key: 'dueAmount' },
  { label: '实付金额', key: 'tradeAmount' },
  { label: '交易日期', key: 'tradeDateOnly' },
  { label: '交易时间', key: 'tradeTimeOnly' },
  { label: '票据类型', key: 'receiptCategory' }
])

// 定义详细信息属性
const detailAttributes = ref([
  { label: '文本值', key: 'text' },
  { label: '版本号', key: 'version' },
  { label: '模型ID', key: 'id' },
  { label: '预测值', key: 'predict' },
  { label: '千问识别', key: 'qwen' },
  { label: '提示词', key: 'prompt' }
])

onMounted(() => {
})

const handlePreview = () => {
  if (!formData.imageUrl) {
    ElMessage.warning('请输入图片地址')
    return
  }
  previewVisible.value = true
}

const reset = () => {
  Object.assign(formData, initialFormData)
  tableData.value = null
  if (formRef.value) {
    formRef.value.resetFields()
  }
}

const fillExample = () => {
  formData.imageUrl = 'https://i1.mallcoo.cn/sp_photobonus/8157n547-c022-4b46-a0d3-fca6ecee5d90.jpg'
  handleSearch()
}

const handleSearch = async () => {
  try {
    const valid = await formRef.value?.validate()
    if (!valid) return
    await getList()
  } catch (error) {
    console.error('表单验证失败:', error)
  }
}

const getList = async () => {
  try {
    loading.value = true
    const res: any = await getReceiptRecognitionList(formData)
    if (res.data) {
      tableData.value = res.data
      forceUpdateKey.value++
    } else {
      console.error('API响应结构不符合预期:', res.data)
      tableData.value = null
    }
  } catch (err) {
    console.error(err)
    tableData.value = null
  } finally {
    loading.value = false
  }
}

const getFieldValue = (fieldKey: any, attrKey: any) => {
  const data = tableData.value;
  if (!data) return null;

  // 特殊处理票据类型字段
  if (fieldKey === 'receiptCategory') {
    if (!data.identifyReceiptCategoryModel) return null;
    switch (attrKey) {
      case 'predict': return data.identifyReceiptCategoryModel.name;
      case 'version': return data.identifyReceiptCategoryModel.version;
      case 'id': return data.identifyReceiptCategoryModel.id;
      case 'text': return data.identifyReceiptCategoryModel.type;
      case 'qwen': return '';
      case 'prompt': return data.identifyReceiptCategoryModel.prompt;
      default: return null;
    }
  }

  // 处理其他AI识别字段
  if (!data.aiIdentifyContentModel) return null;
  const field = data.aiIdentifyContentModel[fieldKey];
  return field?.[attrKey] ?? null;
}

const getFullTamperUrl = (tamperUrl: string) => {
  if (!tamperUrl) return ''
  if (tamperUrl.startsWith('http://') || tamperUrl.startsWith('https://')) {
    return tamperUrl
  }
  return baseUrl.value + tamperUrl
}

const aiTableData = computed(() => {
  if (!tableData.value) return []
  return aiFields.value.map(field => {
    const row: Record<string, any> = {
      fieldLabel: field.label,
      fieldKey: field.key
    };
    detailAttributes.value.forEach(attr => {
      row[attr.key] = getFieldValue(field.key, attr.key);
    });
    return row;
  });
});

const filteredDetectInfo = computed(() => {
  if (!tableData.value?.detectPredictResultModel?.detectInfo) return []
  return tableData.value.detectPredictResultModel.detectInfo.filter(
    (item: any) => item.text !== 'crop'
  )
});
</script>

<style lang="scss" scoped>
.page-content {
  min-height: 100vh;
}

.pageManage {
  padding-top: 20px;
}

.page-search {
  padding: 24px;
  margin-top: 20px;
  background: #fff;
  border-radius: 8px;

  .search-input {
    width: 450px;
  }
}

.welcome-section {
  padding: 60px 20px;
  text-align: center;
  background: #fff;
  border-radius: 12px;
  margin-top: 20px;
  min-height: 500px;
  display: flex;
  align-items: center;
  justify-content: center;

  .welcome-content {
    max-width: 1000px;
    width: 100%;
  }

  .hero-text {
    margin-bottom: 60px;

    h2 {
      font-size: 32px;
      color: #303133;
      margin-bottom: 16px;
      font-weight: 600;
    }

    .subtitle {
      font-size: 16px;
      color: #909399;
      line-height: 1.6;
    }
  }

  .feature-cards {
    display: flex;
    justify-content: center;
    gap: 40px;
    margin-bottom: 60px;

    .feature-card {
      flex: 1;
      padding: 32px 24px;
      border-radius: 16px;
      background: #f8fafc;
      transition: all 0.3s ease;
      cursor: default;

      &:hover {
        transform: translateY(-8px);
        background: #fff;
        box-shadow: 0 12px 32px rgba(0, 0, 0, 0.08);
      }

      .icon-wrapper {
        width: 64px;
        height: 64px;
        border-radius: 20px;
        display: flex;
        align-items: center;
        justify-content: center;
        margin: 0 auto 24px;
        font-size: 28px;

        &.bg-blue {
          background: rgba(64, 158, 255, 0.1);
          color: #409EFF;
        }

        &.bg-green {
          background: rgba(103, 194, 58, 0.1);
          color: #67C23A;
        }

        &.bg-red {
          background: rgba(245, 108, 108, 0.1);
          color: #F56C6C;
        }
      }

      h3 {
        font-size: 18px;
        color: #303133;
        margin-bottom: 12px;
        font-weight: 600;
      }

      p {
        font-size: 14px;
        color: #606266;
        line-height: 1.6;
      }
    }
  }

  .quick-start {
    display: flex;
    align-items: center;
    justify-content: center;
    gap: 16px;

    p {
      color: #909399;
      font-size: 14px;
    }
  }
}

.mr-1 {
  margin-right: 4px;
}

.content-card {
  background: #fff;
  border-radius: 12px;
  padding: 20px;
  box-shadow: 0 4px 16px rgba(0, 0, 0, 0.04);
  border: 1px solid rgba(0, 0, 0, 0.02);
  transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);

  &:hover {
    transform: translateY(-4px);
    box-shadow: 0 12px 24px rgba(0, 0, 0, 0.08);
  }

  &.full-height {
    height: 100%;
  }
}

.mb-24 {
  margin-bottom: 24px;
}

.section-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
  padding-bottom: 12px;
  border-bottom: 1px solid #f0f2f5;

  .title {
    font-size: 16px;
    font-weight: 700;
    color: #303133;
    border-left: 4px solid #409EFF;
    padding-left: 12px;
  }
}

.card-body {
  position: relative;
}

/* Info Grid Styles */
.info-grid {
  display: flex;
  flex-wrap: wrap;
  gap: 16px;

  .info-item {
    width: calc(50% - 8px);
    display: flex;
    flex-direction: column;

    &.full-width {
      width: 100%;
    }

    .label {
      font-size: 13px;
      color: #909399;
      margin-bottom: 4px;
    }

    .value {
      font-size: 14px;
      color: #303133;
      font-weight: 500;
      word-break: break-all;

      &.highlight {
        color: #409EFF;
        font-weight: 600;
      }

      &.code-font {
        font-family: monospace;
        background: #f5f7fa;
        padding: 4px 8px;
        border-radius: 4px;
        font-size: 12px;
      }
    }
  }

  &.three-cols {
    .stat-box {
      flex: 1;
      background: #f8fafc;
      padding: 12px;
      border-radius: 8px;
      text-align: center;

      .stat-label {
        font-size: 12px;
        color: #909399;
        margin-bottom: 4px;
      }

      .stat-value {
        font-size: 18px;
        font-weight: bold;
        color: #303133;
        font-family: DINAlternate-Bold, sans-serif;
      }
    }
  }
}

/* Tamper Detection Styles */
.tamper-overview {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 12px;
  background: #f8f9fa;
  border-radius: 6px;

  .overview-item {
    display: flex;
    align-items: center;
    gap: 8px;

    .label {
      font-size: 13px;
      color: #606266;
    }

    .score {
      font-size: 16px;
      font-weight: bold;
      color: #409EFF;
    }
  }
}

.text-danger {
  color: #F56C6C;
}

.text-success {
  color: #67C23A;
}

.mr-2 {
  margin-right: 8px;
}

/* 底部演示数据按钮区域样式 */
.demo-button-section {
  bottom: 2px;
  left: 0;
  right: 0;
  display: flex;
  justify-content: center;
  z-index: 100;

  .quick-start {
    display: flex;
    align-items: center;
    justify-content: center;
    gap: 16px;

    p {
      color: #909399;
      font-size: 14px;
      margin: 0;
    }
  }
}
</style>
