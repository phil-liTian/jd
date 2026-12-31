<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ isEdit ? '编辑礼品分类' : '新增礼品分类' }}</div>
      <div class="mg-edit-box">
        <el-form
          ref="formDataRef"
          :model="dataForm"
          label-width="200px"
          size="large"
          v-if="!isSubmitting"
        >
          <el-form-item
            label="分类名称："
            prop="Name"
            style="width: 700px; margin-bottom: 0"
            :rules="[{ required: true, message: '请填写分类名称', trigger: 'blur' }]"
          >
            <el-input v-model="dataForm.Name" />
          </el-form-item>
          <el-form-item prop="NoShowInList">
            <el-checkbox v-model="dataForm.NoShowInList">不在礼品分类列表中展示</el-checkbox>
          </el-form-item>
          <el-form-item label="排序权重：" prop="Sort" style="width: 700px">
            <el-input-number v-model="dataForm.Sort" :min="0" />
          </el-form-item>
          <el-form-item label="分类描述：" prop="Desc" style="width: 700px">
            <el-input v-model="dataForm.Desc" :rows="6" type="textarea" />
          </el-form-item>
          <el-form-item label="关联商户：" prop="Shops">
            <ShopPicker v-model="dataForm.Shops" :mall-id="mallId" />
            <div v-if="dataForm.Shops.length" style="margin-top: 8px; color: #909399; font-size: 13px">
              {{ dataForm.Shops.map((s: any) => s.Name || s.ShopName).join('、') }}
            </div>
          </el-form-item>
          <el-form-item style="margin-top: 20px">
            <el-button type="primary" @click="handleSave(formDataRef)">保存</el-button>
            <el-button @click="router.back()">返回</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
definePage({
  meta: {
    title: '礼品分类编辑',
    permission: 'gift:category:edit',
    requiresAuth: true,
    hidden: true,
  },
})

import { ref, computed, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import type { FormInstance } from 'element-plus'
import { getCategoryApi, updateCategoryApi } from '@/api/gift'
import ShopPicker from '@/components/ShopPicker/index.vue'

const router = useRouter()
const route = useRoute()

const mallId = Number(route.query.mallId) || 0

const categoryId = route.query.categoryID as string | undefined
const isEdit = computed(() => !!categoryId)

const formDataRef = ref<FormInstance>()
const isSubmitting = ref(false)

const dataForm = ref({
  ID: 0,
  Name: '',
  NoShowInList: false,
  Photo: '',
  Sort: undefined as number | undefined,
  Desc: '',
  Shops: [] as any[],
})

async function handleSave(formEl: FormInstance | undefined) {
  if (!formEl) return
  await formEl.validate(async (valid) => {
    if (!valid) return
    isSubmitting.value = true
    const res = await updateCategoryApi(dataForm.value).finally(() => {
      isSubmitting.value = false
    })
    if (res.m === 1) {
      ElMessage.success('保存成功')
      router.back()
    } else {
      ElMessage.error(res.e || '网络异常，请稍后重试')
    }
  })
}

onMounted(async () => {
  if (categoryId) {
    const res = await getCategoryApi({ ID: categoryId })
    if (res.m === 1) dataForm.value = res.d
  }
})
</script>
