<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-operation-box">
        <el-form :disabled="!!id" ref="formDataRef" :model="formData" :rules="formDataRules" label-width="170px" size="large">
          <h4>基础信息：</h4>

          <el-form-item label="任务名称：" prop="name">
            <el-input class="wd-515" maxlength="15" show-word-limit v-model.trim="formData.name" clearable placeholder="不对外展示，仅用于内部区分打标签任务" />
          </el-form-item>

          <el-form-item label="需要打的客户标签：" prop="tagIds">
            <el-cascader
              style="max-width: 100%"
              v-model="customerTagsValue"
              class="wd-515"
              :options="optionsCustomerTags"
              :props="props"
              placeholder="请选择客户标签"
              filterable
              clearable
              :show-all-levels="false"
            />
          </el-form-item>

          <h4>添加条件：</h4>

          <el-form-item class="el-form-item--custom" label="客户添加条件：" prop="addCondition">
            <el-select
              class="wd-515"
              v-model="addConditions"
              clearable
              multiple
              filterable
              default-first-option
              :reserve-keyword="false"
              placeholder="请选择添加条件"
              @change="handleRuleChange"
            >
              <el-option v-for="item in optionsRule" :key="item.id" :label="item.name" :value="item.id" />
            </el-select>
          </el-form-item>

          <template v-for="(item, index) in addConditionsSort" :key="index">
            <el-form-item v-if="item === 1" label="客户添加时间：">
              <div class="wd-515">
                <el-date-picker
                  style="width: 100%"
                  v-model="addTimeValue"
                  format="YYYY-MM-DD HH:mm:ss"
                  value-format="YYYY-MM-DD HH:mm:ss"
                  type="datetimerange"
                  range-separator="-"
                  start-placeholder="开始时间"
                  end-placeholder="结束时间"
                />
              </div>
            </el-form-item>

            <el-form-item v-if="item === 2" label="客户添加来源：" prop="addWay">
              <el-select
                class="wd-515"
                v-model="formData.addWay"
                clearable
                multiple
                filterable
                default-first-option
                :reserve-keyword="false"
                placeholder="请选择客户添加来源"
              >
                <el-option v-for="item in optionsAddWay" :key="item.id" :label="item.name" :value="item.id" />
              </el-select>
            </el-form-item>

            <el-form-item v-if="item === 3" label="客户添加的二维码：" prop="qrCodeIds">
              <el-select
                class="wd-515"
                v-model="formData.qrCodeIds"
                clearable
                multiple
                filterable
                default-first-option
                :reserve-keyword="false"
                placeholder="请选择客户添加的二维码"
              >
                <el-option v-for="item in optionsCode" :key="item.id" :label="item.name" :value="item.id" />
              </el-select>
            </el-form-item>

            <el-form-item v-if="item === 4" label="客户添加的客户联系人：" prop="corpUserIds">
              <el-select
                class="wd-515"
                v-model="formData.corpUserIds"
                clearable
                multiple
                filterable
                default-first-option
                :reserve-keyword="false"
                placeholder="请选择"
              >
                <el-option v-for="item in optionsUser" :key="item.qywxUserId" :label="item.name" :value="item.qywxUserId" />
              </el-select>
            </el-form-item>

            <el-form-item v-if="item === 5" label="客户所处客户群：" prop="chatIds">
              <el-select
                class="wd-515"
                v-model="formData.chatIds"
                clearable
                multiple
                filterable
                default-first-option
                :reserve-keyword="false"
                placeholder="请选择客户所处客户群"
              >
                <el-option v-for="item in optionsGroup" :key="item.chatId" :label="item.name" :value="item.chatId" />
              </el-select>
            </el-form-item>

            <el-form-item v-if="item === 6" label="客户备注：" prop="remark">
              <el-input class="wd-515" maxlength="15" show-word-limit v-model.trim="formData.remark" clearable placeholder="请输入客户备注" />
            </el-form-item>

            <el-form-item v-if="item === 7" label="是否为付费会员：" prop="isMcMemberPlus">
              <el-select class="wd-515" v-model="formData.isMcMemberPlus" clearable placeholder="请选择是否为付费会员">
                <el-option v-for="item in optionsTakeEffect" :key="item.id" :label="item.name" :value="item.id" />
              </el-select>
            </el-form-item>

            <el-form-item v-if="item === 8" label="客户企微标签：" prop="customerTags">
              <el-cascader
                style="max-width: 100%"
                v-model="customerTagsValue2"
                class="wd-515"
                :options="optionsCustomerTags"
                :props="props"
                placeholder="请选择客户标签"
                filterable
                clearable
                :show-all-levels="false"
              />
            </el-form-item>

             <!-- <el-form-item v-if="item === 9" label="会员标签：" prop="customerTags">
              <el-cascader
                style="max-width: 100%"
                v-model="customerTagsValue2"
                class="wd-515"
                :options="optionsCustomerTags"
                :props="props"
                placeholder="请选择客户标签"
                filterable
                clearable
                :show-all-levels="false"
              />
            </el-form-item> -->
          </template>

          <el-form-item v-if="!id">
            <el-button size="default" type="primary" :disabled="isSubmit" @click="submitForm(formDataRef)">提交</el-button>
            <el-button size="default" type="default" @click="goBack">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import {
  getCorpTagListApi,
  getConcatDownListApi,
  getCorpGroupDownListApi,
  saveMarkTagJobConfigApi,
  getMarkTagJobConfigApi,
  getContactQrcodeSimListApi,
  getMarkTagJobAddWayListApi,
} from '@/api/wecom/community'

const route = useRoute()
const use_Router = useRouter()
const mallID = ref(route.query.mallID || 0)
const id = ref(route.query.id || 0)
const formDataRef = ref<FormInstance>()
const isSubmit = ref(false)
const optionsRule = reactive([
  {
    id: 1,
    name: '客户添加时间',
  },
  {
    id: 2,
    name: '客户添加来源',
  },
  {
    id: 3,
    name: '客户添加的二维码',
  },
  {
    id: 4,
    name: '客户添加的客户联系人',
  },
  {
    id: 5,
    name: '客户所处客户群',
  },
  {
    id: 6,
    name: '客户备注',
  },
  {
    id: 7,
    name: '是否为付费会员',
  },
  {
    id: 8,
    name: '客户企微标签',
  },
  // {
  //   id: 9,
  //   name: '会员标签',
  // },
])

// 付费会员
const optionsTakeEffect = reactive([
  {
    id: 1,
    name: '是',
  },
  {
    id: 0,
    name: '否',
  },
])

const props: any = {
  expandTrigger: 'hover',
  multiple: true,
}

const optionsCustomerTags = reactive([])
const optionsAddWay: any = reactive([])
const optionsUser = reactive([])
const optionsGroup = reactive([])
const optionsCode = reactive([])

const formData = reactive({
  name: '', // 任务名称
  tagIds: [], // 需要打的客户标签
  addCondition: '', // 客户添加条件
  startTime: '', // 客户添加时间 - 开始时间
  endTime: '', // 客户添加时间 - 结束时间
  addWay: [], // 客户添加来源
  qrCodeIds: [], // 客户添加的二维码
  corpUserIds: [], // 客户添加的客户联系人
  chatIds: [], // 客户所处客户群
  remark: '', // 客户备注
  isMcMemberPlus: '', // 是否为付费会员
  customerTags: [], // 企微标签客户
  // memberCards: [], // 会员标签
})

const addTimeValue: any = computed({
  get() {
    if (formData.startTime && formData.endTime) {
      return [formData.startTime, formData.endTime]
    } else {
      return []
    }
  },
  set(value: any) {
    if (value?.length) {
      formData.startTime = value[0]
      formData.endTime = value[1]
    } else {
      formData.startTime = ''
      formData.endTime = ''
    }
  },
})

const customerTagsValue = computed({
  get() {
    let value: any = []
    if (formData.tagIds) {
      formData.tagIds.forEach((item: any) => {
        optionsCustomerTags.forEach((item2: any) => {
          if (item2.children.some((item3: any) => item3.value === item)) {
            value.push([item2.value, item])
          }
        })
      })
    }
    return value
  },
  set(value: any) {
    if (value?.length) {
      formData.tagIds = value.map((item: any) => item[1])
    } else {
      formData.tagIds = []
    }
  },
})

const customerTagsValue2 = computed({
  get() {
    let value: any = []
    if(formData.customerTags) {
      formData.customerTags.forEach((item: any) => {
        optionsCustomerTags.forEach((item2: any) => {
          if (item2.children.some((item3: any) => item3.value === item)) {
            value.push([item2.value, item])
          }
        })
      })
    }
    return value
  },
  set(value: any) {
    if (value?.length) {
      formData.customerTags = value.map((item: any) => item[1])
    } else {
      formData.customerTags = []
    }
  },
})

const addConditions = computed({
  get() {
    return formData.addCondition ? formData.addCondition.split('&').map((item: any) => +item) : []
  },
  set(value: any) {
    formData.addCondition = value.join('&')
  },
})

const addConditionsSort = computed(() => addConditions.value.sort((a: any, b: any) => a - b))

const isChecked = computed(() => {
  if (
    (!formData.startTime || !formData.endTime) &&
    !formData.addWay.length &&
    !formData.qrCodeIds.length &&
    !formData.corpUserIds.length &&
    !formData.chatIds.length &&
    !formData.remark &&
    formData.isMcMemberPlus === '' &&
    !formData.customerTags.length
  ) {
    return false
  } else {
    return true
  }
})

const validatorTagIds = (rule: any, value: any, callback: any) => {
  if (!value?.length) {
    callback(new Error(rule.message))
  } else {
    callback()
  }
}

const formDataRules = reactive<FormRules>({
  name: [{ required: true, message: '请输入任务名称', trigger: 'blur' }],
  tagIds: [{ type: 'array', required: true, message: '请选择需要打的客户标签', trigger: 'change', validator: validatorTagIds }],
  addCondition: [{ required: true, message: '请选择客户添加条件', trigger: 'change' }],
})

const submitFormData = async () => {
  if (isSubmit.value) return
  isSubmit.value = true
  let res: any = await saveMarkTagJobConfigApi({
    type: 1,
    mallId: mallID.value,
    ...formData,
  })
  if (res.bizCode === 1) {
    ElMessage({
      message: '提交成功',
      type: 'success',
    })
    // 返回列表
    use_Router.go(-1)
  }
  isSubmit.value = false
}

// 获取用户标签下拉列表
const getCorpTagListData = async (type: number) => {
  const res: any = await getCorpTagListApi({
    mallId: mallID.value,
    type,
    corpTagType: [1, 2, 3],
  })
  if (res.bizCode === 1) {
    const tagList = res.data || []
    const result = tagList
      .filter((item: any) => item.tagList?.length)
      .map((item: any) => {
        return {
          value: item.weiXinGroupId,
          label: item.name,
          children: item.tagList.map((item: any) => {
            return {
              value: item.weiXinId,
              label: item.name,
            }
          }),
        }
      })

    Object.assign(optionsCustomerTags, result)
  }
}

// 获取客户联系人下拉列表
const getConcatDownListData = async () => {
  const res: any = await getConcatDownListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data.map((item: any) => {
      return {
        id: item.id,
        name: item.name,
        qywxUserId: item.qywxUserId || '',
      }
    })
    Object.assign(optionsUser, result)
  }
}

// 获取客户群下拉列表
const getCorpGroupDownListData = async () => {
  const res: any = await getCorpGroupDownListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data.map((item: any) => {
      return {
        id: item.id,
        name: item.name,
        chatId: item.chatId || '',
      }
    })
    Object.assign(optionsGroup, result)
  }
}

const submitForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      if (isChecked.value) {
        submitFormData()
      } else {
        ElMessage({
          message: '客户添加条件请至少填写一项',
          type: 'error',
        })
      }
    } else {
      console.log('error submit!', fields)
    }
  })
}

const goBack = () => {
  use_Router.go(-1)
}

const handleRuleChange = (value: any) => {
  if (!value.includes(1)) {
    formData.startTime = ''
    formData.endTime = ''
  }

  if (!value.includes(2)) {
    formData.addWay = []
  }

  if (!value.includes(3)) {
    formData.qrCodeIds = []
  }

  if (!value.includes(4)) {
    formData.corpUserIds = []
  }

  if (!value.includes(5)) {
    formData.chatIds = []
  }

  if (!value.includes(6)) {
    formData.remark = ''
  }

  if (!value.includes(7)) {
    formData.isMcMemberPlus = ''
  }

  if (!value.includes(8)) {
    formData.customerTags = []
  }

  // if (!value.includes(9)) {
  //   formData.memberCards = []
  // }
}

const getMarkTagJobConfig = async () => {
  const res: any = await getMarkTagJobConfigApi({
    id: id.value,
  })
  if (res.bizCode === 1) {
    const result = res.data || {}
    Object.assign(formData, result)
  }
}

// 客户联系人二维码下拉列表
const getContactQrcodeSimListData = async () => {
  const res: any = await getContactQrcodeSimListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data.map((item: any) => {
      return {
        id: item.id,
        name: item.name,
      }
    })
    Object.assign(optionsCode, result)
  }
}

// 客户添加来源下拉列表
const getMarkTagJobAddWayListData = async () => {
  const res: any = await getMarkTagJobAddWayListApi({})
  if (res.bizCode === 1 && res.data) {
    const result = res.data.map((item: any) => {
      return {
        id: item.code,
        name: item.desc,
      }
    })
    Object.assign(optionsAddWay, result)
  }
}

onMounted(() => {
  getCorpTagListData(1)
  getConcatDownListData()
  getCorpGroupDownListData()
  getContactQrcodeSimListData()
  getMarkTagJobAddWayListData()
  if (id.value) {
    getMarkTagJobConfig()
  }
})
</script>

<style lang="scss" scoped></style>
