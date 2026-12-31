<template>
  <el-container>
    <el-main>
      <el-form :model="formData" ref="formRef" label-width="auto">
        <el-form-item label="用户属性：">
          <div style="width: 100%">
            <el-table :data="formData.userProps" border style="width: 100%; max-width: 1920px">
              <el-table-column label="Code">
                <template #default="scope">
                  <el-form-item
                    style="padding: 20px 0"
                    :prop="`userProps.${scope.$index}.code`"
                    :rules="{ required: true, message: '请输入Code', trigger: 'blur' }"
                  >
                    <el-input v-model="scope.row.code" maxlength="100" clearable></el-input>
                  </el-form-item>
                </template>
              </el-table-column>
              <el-table-column label="IMS属性code">
                <template #default="scope">
                  <el-form-item
                    style="padding: 20px 0"
                    :prop="`userProps.${scope.$index}.innerCode`"
                    :rules="{ required: true, message: '请输入IMS属性code', trigger: 'blur' }"
                  >
                    <el-input v-model="scope.row.innerCode" maxlength="100" clearable></el-input>
                  </el-form-item>
                </template>
              </el-table-column>
              <el-table-column label="属性中文名称">
                <template #default="scope">
                  <el-form-item
                    style="padding: 20px 0"
                    :prop="`userProps.${scope.$index}.name`"
                    :rules="{ required: true, message: '请输入属性中文名称', trigger: 'blur' }"
                  >
                    <el-input v-model="scope.row.name" maxlength="100" clearable></el-input>
                  </el-form-item>
                </template>
              </el-table-column>
              <el-table-column label="数据类型">
                <template #default="scope">
                  <el-form-item
                    style="padding: 20px 0"
                    :prop="`userProps.${scope.$index}.valType`"
                    :rules="{ required: true, message: '请选择数据类型', trigger: 'change' }"
                  >
                    <el-select v-model="scope.row.valType" clearable>
                      <el-option v-for="(item, index) in valTypeOptions" :key="index" :label="item.label" :value="item.value"></el-option>
                    </el-select>
                  </el-form-item>
                </template>
              </el-table-column>
              <el-table-column label="显示范围">
                <template #default="scope">
                  <el-form-item style="padding: 20px 0">
                    <el-checkbox-group v-model="scope.row.showInType">
                      <el-checkbox v-for="(item, index) in showInTypeOptions" :key="index" :value="item.value">{{ item.label }}</el-checkbox>
                    </el-checkbox-group>
                  </el-form-item>
                </template>
              </el-table-column>
              <el-table-column label="数据来源">
                <template #default="scope">
                  <el-form-item style="padding: 20px 0">
                    <el-radio-group v-model="scope.row.optionsSource">
                      <el-radio :value="1">BI</el-radio>
                      <el-radio :value="2">enum</el-radio>
                    </el-radio-group>
                  </el-form-item>
                </template>
              </el-table-column>
              <el-table-column label="属性提示文案配置" min-width="150">
                <template #default="scope">
                  <el-form-item style="padding: 20px 0">
                    <el-input type="textarea" v-model="scope.row.hint" maxlength="1000" clearable style="margin: 5px"></el-input>
                  </el-form-item>
                </template>
              </el-table-column>
              <el-table-column label="是否可搜索" width="100">
                <template #default="scope">
                  <el-form-item style="padding: 20px 0">
                    <el-switch v-model="scope.row.filterable"></el-switch>
                  </el-form-item>
                </template>
              </el-table-column>
              <el-table-column label="操作" width="100">
                <template #default="scope">
                  <el-button type="primary" link @click="handleDelete(scope.$index)">删除</el-button>
                </template>
              </el-table-column>
            </el-table>
            <el-button type="primary" link @click="handleAdd" style="margin-top: 10px">+添加用户属性</el-button>
          </div>
        </el-form-item>
        <el-form-item label=" ">
          <el-button round @click="handleCancel">返回</el-button>
          <el-button type="primary" round @click="handleSave">保存</el-button>
        </el-form-item>
      </el-form>
    </el-main>
  </el-container>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { getUserPropConfig, saveUserPropDict } from '@/api/marketing'
import type { FormInstance } from 'element-plus'

const route = useRoute()
const router = useRouter()

const id = ref(route.query.id || 0)
const formRef = ref<FormInstance | null>(null)

interface UserProp {
  code: string
  innerCode: string
  name: string
  valType: string
  showInType: number[]
  optionsSource: number
  hint: string
  filterable: boolean
}

interface FormDataType {
  id: number
  supportType: number
  supportProjectIds: number[]
  userProps: UserProp[]
}

const formData = ref<FormDataType>({
  id: 0,
  supportType: 0,
  supportProjectIds: [],
  userProps: [],
})

const valTypeOptions = reactive([
  {
    label: 'string',
    value: 'string',
  },
  {
    label: 'int',
    value: 'int',
  },
  {
    label: 'date',
    value: 'date',
  },
  {
    label: 'datetime',
    value: 'datetime',
  },
  {
    label: 'long',
    value: 'long',
  },
  {
    label: 'double',
    value: 'double',
  },
  {
    label: 'bool',
    value: 'bool',
  },
])

const showInTypeOptions = reactive([
  {
    label: '单项目显示',
    value: 1,
  },
  {
    label: '集团显示',
    value: 2,
  },
  {
    label: '主动营销显示',
    value: 3,
  },
  {
    label: '消息自定义参数',
    value: 4,
  },
])

const getData = async () => {
  const res: any = await getUserPropConfig({
    id: id.value,
  })
  if (res.bizCode === 1 && res.data) {
    formData.value = res.data
  }
}

const handleCancel = () => {
  router.go(-1)
}

const handleSave = async () => {
  if (!formData.value.userProps?.length) {
    ElMessage.error('请至少添加一条用户属性')
    return
  }

  // 表单验证
  if (!formRef.value) return

  try {
    await formRef.value.validate()
    const res: any = await saveUserPropDict({
      ...formData.value,
    })
    if (res.bizCode === 1) {
      ElMessage.success('保存成功')
      setTimeout(() => {
        router.go(-1)
      }, 1500)
    }
  } catch (error) {
    console.error('表单验证失败', error)
    return false
  }
}

const handleAdd = () => {
  formData.value.userProps.push({
    code: '',
    innerCode: '',
    name: '',
    valType: '',
    showInType: [],
    optionsSource: 0,
    hint: '',
    filterable: false,
  })
}

const handleDelete = (index: number) => {
  formData.value.userProps.splice(index, 1)
}

onMounted(() => {
  if (id.value) {
    getData()
  }
})
</script>

<style lang="scss" scoped></style>
