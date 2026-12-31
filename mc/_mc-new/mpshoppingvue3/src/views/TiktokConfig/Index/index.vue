<template>
  <el-card >
    <div class="mb-4">
      <strong style="font-size: 20px">抖音拓展点配置</strong>
    </div>
  <el-divider></el-divider>
    <div class="mb-4">
      <h4>配置说明</h4>
      <el-text type="danger">
        注：
        <br />1、必须要填写mallid会根据mallid查找抖音小程序配置
        <br />2、解决方案ID 实现配置界面进入解决方案详情页获取
        <br />3、所有步骤一次完成，如有错误，再次提交即可，最后一步发布成功后生效
        <br />4、构建记录ID是由上一步生成的，无需手动输入
        <br />5、抖音侧相关文档（https://bytedance.larkoffice.com/docx/KOAkdm2u1o6uE1xBwOHcKEjrnzc、https://developer.open-douyin.com/docs/resource/zh-CN/mini-app/open-capacity/Industry/industry_mode/guide）
        <br />6、解决方案ID统一为到综行业通用解决方案(7225137608559509559),可以到"抖音开放平台->控制台->小程序->开发->解决方案配置".
        如果没有侧边栏"解决方案配置"，参照<a
          href="https://developer.open-douyin.com/docs/resource/zh-CN/mini-app/introduction/solution-overview/"
          target="_blank"
          >解决方案概述</a
        >进行开通。
        <br />7、需先去商场层配置抖音小程序，若涉及到集团版抖音小程序，随便使用该集团下的mallId来创建一次即可
        <br />8、请谨慎处理，如有疑问请联系研发（京me：nixiaodong3）
      </el-text>
    </div>

    <el-steps :active="active" finish-status="success" align-center class="mb-6" style="margin-top: 12px;">
      <el-step title="配置开放能力" />
      <el-step title="构建开放能力" />
      <el-step title="部署开放能力" />
    </el-steps>

    <el-col :span="12" :offset="6" style="margin-top: 40px">
      <el-form ref="formRef" :model="form" label-width="150px">
        <el-form-item label="商场ID" required v-if="active === 0">
          <el-input v-model="form.mallId" placeholder="请输入商场ID" clearable style="width: 400px" />
        </el-form-item>
        <el-form-item label="解决方案ID" required v-if="active === 0">
          <el-input
            v-model="form.solutionId"
            placeholder="实现配置界面进入解决方案详情页获取"
            :disabled="true"
            style="width: 400px"
          />
        </el-form-item>
        <el-form-item label="构建记录ID" v-if="active === 2">
          <el-input v-model="form.publishId" :disabled="true" style="width: 400px" />
        </el-form-item>
        <el-form-item label="操作人" required>
          <el-input v-model="form.operator" placeholder="当次请求操作人" clearable style="width: 400px" />
        </el-form-item>
        <el-form-item label="发布原因" required>
          <el-input
            v-model="form.releaseReason"
            maxlength="140"
            show-word-limit
            clearable
            style="width: 400px"
          />
        </el-form-item>
        <el-form-item>
          <el-button v-if="active > 0" @click="handlePrev">上一步</el-button>
          <el-button v-if="active !== 2" type="primary" :loading="loading" @click="handleNext">
            下一步
          </el-button>
          <el-button v-if="active === 2" type="primary" :loading="loading" @click="handlePublish">
            发布
          </el-button>
        </el-form-item>
      </el-form>
    </el-col>
  </el-card>
</template>

<script lang="ts" setup>
import { ref, reactive } from 'vue'
import { ElMessage } from 'element-plus'
import  checkPermission  from '@/utils/permission'
import { setTemplate, buildTemplate, deployTemplate } from './api'
import type { TiktokSetTemplateRequest, TiktokBuildTemplateRequest, TiktokDeployTemplateRequest } from './etypes'

const loading = ref(false)
const active = ref(0)
const formRef = ref()
const form = reactive<TiktokSetTemplateRequest & TiktokBuildTemplateRequest & TiktokDeployTemplateRequest>({
  mallId: '',
  solutionId: '7225137608559509559',
  operator: '',
  releaseReason: '配置行业扩展点',
  publishId: '',
  open_ability_impl_list: []
})

const handlePrev = () => {
  if (active.value > 0) {
    active.value--
  }
}

const handleNext = async () => {
  if (active.value === 0) {
    await handleSetTemplate()
  } else if (active.value === 1) {
    await handleBuildTemplate()
  }
}

const handleSetTemplate = async () => {
  if (!form.mallId || !form.operator || !form.releaseReason) {
    ElMessage.warning('请填写完整信息')
    return
  }

  loading.value = true
  try {
    const result = await setTemplate(form as TiktokSetTemplateRequest)
    if (result?.Code === 1) {
      active.value++
    } else {
      ElMessage.error(result?.Message || '配置开放能力失败')
    }
  } catch (error) {
    ElMessage.error('配置开放能力失败')
  } finally {
    loading.value = false
  }
}

const handleBuildTemplate = async () => {
  if (!form.mallId || !form.operator || !form.releaseReason) {
    ElMessage.warning('请填写完整信息')
    return
  }

  loading.value = true
  try {
    const result = await buildTemplate(form as TiktokBuildTemplateRequest)
    if (result?.Code === 1) {
      form.publishId = result.Data || ''
      active.value++
    } else {
      ElMessage.error(result?.Message || '构建开放能力失败')
    }
  } catch (error) {
    ElMessage.error('构建开放能力失败')
  } finally {
    loading.value = false
  }
}

const handlePublish = async () => {
  if (!form.mallId || !form.operator || !form.releaseReason) {
    ElMessage.warning('请填写完整信息')
    return
  }

  loading.value = true
  try {
    const result = await deployTemplate(form as TiktokDeployTemplateRequest)
    if (result?.Code === 1) {
      ElMessage.success('操作成功')
    } else {
      ElMessage.error(result?.Message || '部署开放能力失败')
    }
  } catch (error) {
    ElMessage.error('部署开放能力失败')
  } finally {
    loading.value = false
  }
}

// 权限检查
if (!checkPermission('DevelopOperate')) {
  ElMessage.error('您没有权限访问此页面')
}
</script>

<style scoped lang="scss"></style>