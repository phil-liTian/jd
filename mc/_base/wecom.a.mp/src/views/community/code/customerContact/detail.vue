<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>

      <div class="mg-operation-box">
        <el-steps class="step-bars" :active="active" align-center>
          <el-step title="规则配置" />
          <el-step title="样式配置" />
        </el-steps>

        <div class="step-page" v-show="active === 0">
          <el-form ref="formDataRef" :model="formData" :rules="formDataRules" label-width="170px" size="large">
            <h3>基础配置：</h3>

            <el-form-item label="二维码名称：" prop="name">
              <el-input class="wd-515" maxlength="15" show-word-limit v-model.trim="formData.name" clearable placeholder="不对外展示，仅用于内部区分二维码" />
            </el-form-item>

            <el-form-item class="el-form-item--custom" label="添加方式：" prop="qrCodeType">
              <div v-for="(item, index) in qrCodeTypeData" :key="index">
                <el-radio :label="item.id" v-model="formData.qrCodeType" :disabled="qrCodeTypeRadioDisabled">{{ item.name }}</el-radio>
                <div class="el-form-item--help">{{ item.desc }}</div>
              </div>
            </el-form-item>

            <template v-if="formData.qrCodeType === 3">
              <el-form-item class="el-form-item--custom" label="选择标签及添加人：" prop="tagDrainageQrCodes">
                <div>
                  <el-button type="primary" plain @click="addTagItem" :icon="Plus">新增二维码</el-button>
                </div>
                <el-table
                  class="validate-table"
                  :data="formData.tagDrainageQrCodes"
                  stripe
                  style="width: 80%; margin-top: 20px"
                  :row-style="{ height: '80px' }"
                >
                  <el-table-column label="序号" width="80" prop="" type="index"> </el-table-column>
                  <el-table-column label="二维码名称">
                    <template v-slot="scope">
                      <el-form-item
                        label-width="0"
                        :prop="'formData.tagDrainageQrCodes.' + scope.$index + '.name'"
                        :rules="[
                          {
                            required: formData.qrCodeType === 3 && scope.row.name === '',
                            message: '请输入二维码名称',
                            trigger: 'blur',
                          },
                        ]"
                      >
                        <el-input
                          style="max-width: 100%"
                          v-model.trim="scope.row.name"
                          class="wd-320"
                          placeholder="请输入二维码名称"
                          clearable
                          maxlength="15"
                          show-word-limit
                        />
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="客户标签" prop="">
                    <template v-slot="scope">
                      <el-form-item
                        label-width="0"
                        :prop="'formData.tagDrainageQrCodes.' + scope.$index + '.customerTagIds'"
                        :rules="[
                          {
                            type: 'array',
                            required: formData.qrCodeType === 3 && !scope.row.customerTagIds?.length,
                            message: '请选择客户标签',
                            trigger: ['change', 'blur'],
                          },
                        ]"
                      >
                        <el-cascader
                          style="max-width: 100%"
                          v-model="scope.row.customerTagsValue"
                          class="wd-320"
                          :options="optionsCustomerTags"
                          :props="props"
                          placeholder="请选择客户标签"
                          filterable
                          clearable
                          :show-all-levels="false"
                          @change="handleTableAutoTagChange($event, scope.$index)"
                        />
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="添加客户联系人" prop="">
                    <template v-slot="scope">
                      <el-form-item
                        label-width="0"
                        :prop="'formData.tagDrainageQrCodes.' + scope.$index + '.corpUserIdList'"
                        :rules="[
                          {
                            type: 'array',
                            required: formData.qrCodeType === 3 && !scope.row.corpUserIdList?.length,
                            message: '请选择客户联系人',
                            trigger: 'change',
                          },
                        ]"
                      >
                        <el-select
                          style="max-width: 100%"
                          class="wd-320"
                          v-model="scope.row.corpUserIdList"
                          clearable
                          multiple
                          :multiple-limit="1"
                          filterable
                          default-first-option
                          :reserve-keyword="false"
                          placeholder="请选择客户联系人"
                        >
                          <el-option v-for="item in optionsUser" :key="item.id" :label="item.name" :value="item.id" />
                        </el-select>
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="操作" width="100px">
                    <template v-slot="scope">
                      <el-button type="primary" text size="small" @click="deleteTagItem(scope.$index)">删除</el-button>
                    </template>
                  </el-table-column>
                </el-table>

                <div class="el-form-item--help">创建对应客户标签对应的企微二维码名称，用户可自行选择对应的客户联系人进行添加</div>
              </el-form-item>
            </template>

            <template v-else>
              <el-form-item label="客户联系人：" prop="corpUserIdList">
                <el-select
                  class="wd-515"
                  v-model="formData.corpUserIdList"
                  clearable
                  multiple
                  :multiple-limit="formData.qrCodeType === 1 ? 1 : 0"
                  filterable
                  default-first-option
                  :reserve-keyword="false"
                  placeholder="请选择"
                  @change="handleUserChange"
                >
                  <el-option v-for="item in optionsUser" :key="item.id" :label="item.name" :value="item.id" />
                </el-select>
              </el-form-item>

              <el-form-item label="企微联系人标签：" prop="contactTagIds">
                <el-cascader
                  v-model="contactTagsValue"
                  class="wd-515"
                  :options="optionsContactTags"
                  :props="props"
                  filterable
                  clearable
                  :show-all-levels="false"
                />
              </el-form-item>

              <el-form-item class="el-form-item--custom" label="客户自动添加标签：" prop="customerTagIds">
                <el-cascader
                  v-model="customerTagsValue"
                  class="wd-515"
                  :options="optionsCustomerTags"
                  :props="props"
                  filterable
                  clearable
                  :show-all-levels="false"
                />
                <div class="el-form-item--help">注：用户添加后将自动打上标签</div>
              </el-form-item>
            </template>

            <el-form-item class="el-form-item--custom" label="欢迎语选择：" prop="welComeId">
              <div>
                <el-button type="primary" plain @click="selectWelComeId" :icon="Plus">配置欢迎语</el-button>
              </div>
              <el-table v-if="tableData.data?.length" :data="tableData.data" ref="multipleTable" stripe style="width: 80%; margin-top: 20px">
                <el-table-column label="欢迎语ID" width="100" prop="id"></el-table-column>
                <el-table-column label="欢迎语名称" min-width="180" prop="name"></el-table-column>
                <el-table-column label="附件类型" min-width="180" prop="msgTypeText"></el-table-column>
                <el-table-column label="欢迎语分类" width="180">
                  <template v-slot="scope">
                    <span v-if="scope.row.welcomeClassifyName">
                      {{ scope.row.welcomeClassifyName }}
                    </span>
                    <span v-else>
                      {{ getWelcomeClassifyName(scope.row.welcomeClassifyId) }}
                    </span>
                  </template>
                </el-table-column>
                <el-table-column fixed="right" label="操作" width="120">
                  <template v-slot="scope">
                    <el-button link type="primary" size="small" @click="deleteData(scope.row.id)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
              <div class="el-form-item--help">注：用户添加后将自动发送欢迎语</div>
            </el-form-item>

            <h3>添加规则：</h3>
            <el-form-item class="el-form-item--custom" label="添加上限：" prop="customerLimit">
              <div>
                <el-switch v-model="formData.customerLimit"></el-switch>
                <template v-if="formData.customerLimit">
                  <el-input style="display: inline-block; width: 100px; margin-left: 20px" v-model="formData.maxCustomerNum" clearable placeholder="上限人数" />
                  人
                </template>
              </div>
              <div class="el-form-item--help">注：配置后添加满多少人后停止添加用户</div>
            </el-form-item>
            <el-form-item class="el-form-item--custom" label="好友验证：" prop="needVerify">
              <div>
                <el-switch v-model="formData.needVerify"></el-switch>
              </div>
              <div class="el-form-item--help">注：开启后用户添加联系人需提交验证信息，未开启状态添加好友自动通过</div>
            </el-form-item>
            <el-form-item class="el-form-item--custom" label="会员限制：" prop="memberLimit">
              <div>
                <el-switch v-model="formData.memberLimit"></el-switch>
              </div>
              <div v-if="formData.memberLimit">
                <el-radio-group v-model="formData.memberLimitType">
                  <el-radio :label="1">会员即可添加</el-radio>
                  <el-radio :label="2">仅限会员卡级添加</el-radio>
                </el-radio-group>
                <div v-if="formData.memberLimitType === 2">
                  <el-select
                    class="wd-515"
                    v-model="formData.memberCardTypeIds"
                    clearable
                    multiple
                    filterable
                    default-first-option
                    :reserve-keyword="false"
                    placeholder="请选择会员卡等级"
                    @change="handleCardTypeChange"
                  >
                    <el-option v-for="item in optionsCardType" :key="item.id" :label="item.name" :value="item.id" />
                  </el-select>
                </div>
              </div>
            </el-form-item>
            <el-form-item class="el-form-item--custom" label="地理限制：" prop="locationLimit">
              <div>
                <el-switch v-model="formData.locationLimit"></el-switch>
              </div>
              <div v-if="!formData.locationLimit" class="el-form-item--help">注：开启后用户添加联系人需提交验证信息，未开启状态添加好友自动通过</div>
              <div v-if="formData.locationLimit">
                <el-radio-group v-model="formData.locationLimitType">
                  <el-radio :label="1">按城市限制</el-radio>
                  <el-radio :label="2">按项目位置限制</el-radio>
                </el-radio-group>
                <div v-if="formData.locationLimitType === 1">
                  <el-cascader v-model="locationValue" class="wd-515" :props="props1" @change="handleChangeLocation" />
                </div>
                <div v-if="formData.locationLimitType === 2">
                  距离项目范围&nbsp;<el-input
                    style="display: inline-block; width: 150px"
                    v-model="formData.kilometre"
                    clearable
                    placeholder="多少公里"
                  />&nbsp;有效,项目定位设置<el-link style="line-height: 1" type="primary" :href="mallConfigUrl" target="blank">前往配置</el-link>
                </div>
              </div>
            </el-form-item>
            <el-form-item label="添加渠道：" prop="joinChannels">
              <el-checkbox-group v-model="formData.joinChannels">
                <el-checkbox :label="item.id" v-for="(item, index) in optionsChannels" :key="index">{{ item.name }}</el-checkbox>
              </el-checkbox-group>
            </el-form-item>
          </el-form>
        </div>

        <div class="step-page" v-show="active === 1">
          <code-setting-page ref="codeSettingRef" v-model="formData" :type="1"></code-setting-page>
        </div>

        <el-form-item style="margin-left: 170px; margin-top: 20px">
          <template v-if="active === 0">
            <el-button size="default" type="primary" style="margin-right: 15px" :disabled="isSubmit" @click="next">下一步</el-button>
            <el-button size="default" type="default" @click="goBack">取消</el-button>
          </template>
          <template v-if="active === 1">
            <el-button size="default" type="primary" style="margin-right: 15px" :disabled="isSubmit" @click="submitForm(formDataRef)">完成</el-button>
            <el-button size="default" type="default" :disabled="isSubmit" @click="prev">上一步</el-button>
          </template>
        </el-form-item>
      </div>
    </div>

    <el-dialog v-model="showModel" title="欢迎语选择" width="1200px">
      <welcome-select ref="welcomeSelectRef"></welcome-select>
      <template #footer>
        <span class="dialog-footer">
          <el-button size="default" type="default" @click="showModel = false">取消</el-button>
          <el-button type="primary" @click="saveWelcomeIdData">确定</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted, watch, nextTick, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'
import WelcomeSelect from '@/components/WelcomeSelect/index.vue'
import CodeSettingPage from '../components/CodeSettingPage/index.vue'
import type { FormInstance, FormRules, CascaderProps } from 'element-plus'
import config from '@/utils/config'
import { getBasicDataApi, getUserCardTypeListApi } from '@/api/wecom/service'
import {
  getContactQrcodeDetailApi,
  addContactQrcodeApi,
  updateContactQrcodeApi,
  getConcatDownListApi,
  getCorpTagListApi,
  getRegionByLevelApi,
  getRegionByParentIdApi,
} from '@/api/wecom/community'
import { getWelcomeConfigApi, getDownLoadWelcomeClassifyListApi } from '@/api/wecom/welcome'

const route = useRoute()
const use_Router = useRouter()
const cbId = ref(route.query.cbId || 0) // 品牌Id
const mallID = ref(route.query.mallID || route.query.cbId || 0)
const id = ref(route.query.id || 0)
const qrCodeTypeRadioDisabled = ref(route.query.id ? true : false)
const formDataRef = ref<FormInstance>()
const isSubmit = ref(false)
const codeSettingRef = ref(null)

let active = ref(0)
let provinceData: any = []
let cityData: any = []
let districtData: any = []
let locationValue: any = ref([])
let welcomeSelectRef = ref<InstanceType<typeof WelcomeSelect> | null>(null)
let showModel = ref(false)
let mallConfigUrl = ref(`${config.mpBase}/Mall/BasicSetting?mallID=${cbId.value ? process.env.VUE_APP_BRAND_MALL : mallID.value}`)
let tableData = reactive({
  data: [],
})
let optionsWelcomeClassify: any = reactive([])
let msgTypeList = [
  {
    id: 1,
    name: '图片',
  },
  {
    id: 2,
    name: '视频',
  },
  {
    id: 3,
    name: '文件',
  },
  {
    id: 4,
    name: '图文消息',
  },
  {
    id: 5,
    name: '小程序消息',
  },
]

let formData = reactive({
  city: '',
  cityId: 0,
  district: '',
  districtId: 0,
  contactTagIds: [],
  corpUserIdList: [],
  corpUserName: '',
  customerLimit: false,
  customerTagIds: [],
  joinChannels: [],
  kilometre: 0,
  locationLimit: false,
  locationLimitType: 0,
  mallId: mallID.value,
  maxCustomerNum: 0,
  memberCardTypeIds: [],
  memberCardTypeName: '',
  memberLimit: false,
  memberLimitType: 0,
  name: '',
  needVerify: false,
  province: '',
  provinceId: 0,
  qrCodeType: 1,
  welComeId: '',
  tagDrainageQrCodes: [],
  scene: '',
  qrCodeTitle: '',
  guidingScript: '',
  backgroundImageUrl: '',
})

// 客户联系人
let optionsUser: any = reactive([])

// 企微联系人标签2
let optionsContactTags: any = reactive([])

// 客户自动添加标签1
let optionsCustomerTags: any = reactive([])

// 卡等级
let optionsCardType: any = reactive([])

let optionsChannels: any = reactive([])

const customerTagsValue: any = computed({
  get() {
    let value: any = []
    if (formData.customerTagIds) {
      formData.customerTagIds.forEach((item: any) => {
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
      formData.customerTagIds = value.map((item: any) => item[1])
    } else {
      formData.customerTagIds = []
    }
  },
})

const contactTagsValue: any = computed({
  get() {
    let value: any = []
    if (formData.contactTagIds) {
      formData.contactTagIds.forEach((item: any) => {
        optionsContactTags.forEach((item2: any) => {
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
      formData.contactTagIds = value.map((item: any) => item[1])
    } else {
      formData.contactTagIds = []
    }
  },
})

const qrCodeTypeData = reactive([
  {
    id: 1,
    name: '普通二维码',
    desc: '一人一码，扫码添加固定客户联系人',
  },
  {
    id: 2,
    name: '企微活码',
    desc: '一码多人，用户扫码将自动分配客户联系人',
  },
  {
    id: 3,
    name: '标签引流码',
    desc: '客户可自行选择标签并添加对应的客户联系人',
  },
])

// 普通二维码只能关联1条客户联系人数据，如超过1条，清空重选
watch(
  () => formData.qrCodeType,
  (newVal: any) => {
    if (newVal === 1 && formData.corpUserIdList?.length > 1) {
      formData.corpUserIdList = []
    }
  }
)

watch(
  () => [optionsUser, formData],
  (value) => {
    if (value[0]?.length) {
      if (formData.tagDrainageQrCodes?.length) {
        formData.tagDrainageQrCodes.forEach((item: any) => {
          if (item.corpUserIdList?.length && !value[0].find((item2: any) => item.corpUserIdList.includes(item2.id))) {
            item.corpUserIdList = []
          }
        })
      }
    }
  },
  { deep: true, immediate: true }
)

const validatorLocationLimit = (rule: any, value: any, callback: any) => {
  if (value && !formData.locationLimitType) {
    callback(new Error('请选择地理限制类型'))
  } else if (value && formData.locationLimitType === 1 && !locationValue.value.length) {
    callback(new Error('请选择省市区'))
  } else {
    callback()
  }
}

const validatorMemberLimit = (rule: any, value: any, callback: any) => {
  if (value && !formData.memberLimitType) {
    callback(new Error('请选择会员限制类型'))
  } else if (value && formData.memberLimitType === 2 && !formData.memberCardTypeIds.length) {
    callback(new Error('请选择会员卡等级'))
  } else {
    callback()
  }
}

const validatorTagDrainageQrCodeList = (rule: any, value: any, callback: any) => {
  if (formData.qrCodeType === 3 && !value?.length) {
    callback(new Error(rule.message))
  } else {
    callback()
  }
}

const formDataRules = reactive<FormRules>({
  name: [{ required: true, message: '请输入二维码名称', trigger: 'blur' }],
  qrCodeType: [{ required: true, message: '请选择二维码类型', trigger: 'change' }],
  corpUserIdList: [{ required: true, message: '请添加客户联系人', trigger: 'schange' }],
  joinChannels: [{ type: 'array', required: true, message: '请选择添加渠道', trigger: 'change' }],
  locationLimit: [{ validator: validatorLocationLimit, trigger: 'blur' }],
  memberLimit: [{ validator: validatorMemberLimit, trigger: 'blur' }],
  tagDrainageQrCodes: [{ type: 'array', required: true, message: '请添加二维码', validator: validatorTagDrainageQrCodeList, trigger: ['blur', 'change'] }],
})

const props: any = {
  expandTrigger: 'hover',
  multiple: true,
}

const props1: CascaderProps = {
  lazy: true,
  lazyLoad: async (node, resolve) => {
    const { level, value } = node
    if (level === 0) {
      const res: any = await getRegionByLevelApi({
        level: 1,
      })
      if (res.bizCode === 1) {
        const result = res.data || []
        const nodes = result.map((item: any) => {
          return {
            value: item.id,
            label: item.name,
            leaf: level >= 2,
          }
        })
        provinceData = nodes
        resolve(nodes)
      }
    } else if (level === 1 || level === 2) {
      const res: any = await getRegionByParentIdApi({
        parentId: value,
      })
      if (res.bizCode === 1) {
        const result = res.data || []
        const nodes = result.map((item: any) => {
          return {
            value: item.id,
            label: item.name,
            leaf: level >= 2,
          }
        })
        if (level === 1) {
          cityData = nodes
        } else if (level === 2) {
          districtData = nodes
        }
        resolve(nodes)
      }
    }
  },
}

const handleChangeLocation = (val: any) => {
  const [provinceId, cityId, districtId] = val
  const provinceItem = provinceData.find((item: any) => item.value == provinceId)
  const cityItem = cityData.find((item: any) => item.value == cityId)
  const districtItem = districtData.find((item: any) => item.value == districtId)
  formData.provinceId = provinceId
  formData.province = provinceItem.label
  formData.cityId = cityId
  formData.city = cityItem.label
  formData.districtId = districtId
  formData.district = districtItem.label
  locationValue.value = val
}

const submitForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate(async (valid, fields) => {
    if (valid) {
      const res: any = await codeSettingRef.value?.validateFormData()
      if (res) {
        submitFormData()
      }
    } else {
      console.log('error submit!', fields)
    }
  })
}

const getData = async () => {
  const res: any = await getContactQrcodeDetailApi({
    id: id.value,
  })

  if (res.bizCode === 1) {
    // el-cascader 赋值
    const { provinceId, cityId, districtId } = res.data || {}
    if (provinceId && cityId && districtId) {
      locationValue.value = [provinceId, cityId, districtId]
    }

    if (res.data.welComeId) {
      getWelcomeTableData(res.data.welComeId)
    }

    Object.assign(formData, res.data)

    getCorpTagListData(1)
    getCorpTagListData(2)
  }
}

const goBack = () => {
  use_Router.go(-1)
}

const submitFormData = async () => {
  if (isSubmit.value) return
  isSubmit.value = true

  let res: any = null
  if (id.value) {
    res = await updateContactQrcodeApi({
      ...formData,
    })
  } else {
    res = await addContactQrcodeApi({
      ...formData,
    })
  }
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
      }
    })
    Object.assign(optionsUser, result)
  }
}

// 获取标签下拉列表
const getCorpTagListData = async (type: number) => {
  const res: any = await getCorpTagListApi({
    mallId: mallID.value,
    type,
    corpTagType: [1, 2, 3],
  })
  if (res.bizCode === 1) {
    const tagList = res.data || []
    if (type === 1) {
      // 客户自动添加标签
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

      // 标记引流码用户标签
      if (formData.tagDrainageQrCodes?.length && result.length) {
        formData.tagDrainageQrCodes.forEach((item: any) => {
          let val: any = []
          item.customerTagIds.forEach((item1: any) => {
            result.forEach((item2: any) => {
              if (item2.children.some((item3: any) => item3.value === item1)) {
                val.push([item2.value, item1])
              }
            })
          })
          item.customerTagsValue = val
        })
      }

      Object.assign(optionsCustomerTags, result)
    } else if (type === 2) {
      // 联系人标签
      const result = tagList
        .filter((item: any) => item.tagList?.length)
        .map((item: any) => {
          return {
            value: item.id,
            label: item.name,
            children: item.tagList.map((item: any) => {
              return {
                value: item.id,
                label: item.name,
              }
            }),
          }
        })

      Object.assign(optionsContactTags, result)
    }
  }
}

// 获取卡等级下拉列表
const getUserCardTypeData = async () => {
  const res: any = await getUserCardTypeListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data.map((item: any) => {
      return {
        id: item.ID,
        name: item.Title,
      }
    })
    Object.assign(optionsCardType, result)
  }
}

const handleUserChange = (val: any) => {
  formData.corpUserName = optionsUser
    .filter((item: any) => val.includes(item.id))
    .map((item: any) => item.name)
    .join(';')
}

const handleCardTypeChange = (val: any) => {
  formData.memberCardTypeName = optionsCardType
    .filter((item: any) => val.includes(item.id))
    .map((item: any) => item.name)
    .join(';')
}

const handleTableAutoTagChange = async (val: any, index: number) => {
  if (!val) return
  formData.tagDrainageQrCodes[index].customerTagsValue = val
  formData.tagDrainageQrCodes[index].customerTagIds = val.map((item: any) => item[1])

  // 开启强制校验，清除选择一项后校验报错问题
  await nextTick()
  formDataRef.value?.validateField([`formData.tagDrainageQrCodes.${index}.customerTagIds`])
}

const selectWelComeId = async () => {
  showModel.value = true
  await nextTick()
  welcomeSelectRef.value?.setData(formData.welComeId)
}

const saveWelcomeIdData = () => {
  const welComeId = welcomeSelectRef.value?.getData()
  if (welComeId) {
    formData.welComeId = welComeId
    showModel.value = false
    getWelcomeTableData(welComeId)
  } else {
    ElMessage({
      message: '请选择欢迎语',
      type: 'error',
    })
  }
}

const deleteData = (id: any) => {
  const index = tableData.data.findIndex((item: any) => item.id === id)
  tableData.data.splice(index, 1)
  formData.welComeId = ''
}

const getWelcomeTableData = async (id: any) => {
  const res: any = await getWelcomeConfigApi({
    id,
  })
  if (res.bizCode === 1) {
    const result = res.data ? [res.data] : []
    result.forEach((item: any) => {
      const msgTypeTextArr: any = []
      if (item.attachments) {
        let msgTypeGroup = item.attachments.map((item: any) => item.msgType)
        msgTypeGroup.forEach((item: any) => {
          let target = msgTypeList.find((item2: any) => item2.id === item)
          if (target) {
            msgTypeTextArr.push(target.name)
          }
        })
      }
      item.msgTypeText = msgTypeTextArr.join(';')
    })
    Object.assign(tableData, {
      data: result,
    })
  }
}

const getWelcomeClassifyName = (id: any) => {
  const target = optionsWelcomeClassify.find((item: any) => item.id == id)
  return target ? target.name : ''
}

const getWelcomeClassifyData = async () => {
  const res: any = await getDownLoadWelcomeClassifyListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1) {
    const result = res.data || []
    const data = result.map((item: any) => {
      return {
        id: item.id,
        name: item.name,
      }
    })
    Object.assign(optionsWelcomeClassify, data)
  }
}

const addTagItem = () => {
  const item = {
    name: '',
    customerTagsValue: [],
    customerTagIds: [],
    corpUserIdList: [],
    weiXinChatId: [],
  }
  formData.tagDrainageQrCodes.push(item)
}

const deleteTagItem = (index: number) => {
  formData.tagDrainageQrCodes.splice(index, 1)
}

const getChannelsData = async () => {
  const res: any = await getBasicDataApi({
    code: 33,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data.map((item: any) => {
      return {
        id: +item.code,
        name: item.desc,
      }
    })
    Object.assign(optionsChannels, result)
  }
}

const next = () => {
  if (active.value > 1) return
  active.value++
}

const prev = () => {
  if (active.value < 0) return
  active.value--
}

onMounted(() => {
  getConcatDownListData()
  getUserCardTypeData()
  getWelcomeClassifyData()
  getChannelsData()
  if (id.value) {
    getData()
  } else {
    getCorpTagListData(1)
    getCorpTagListData(2)
  }
})
</script>

<style lang="scss" scoped>
:deep(.el-table) {
  &.validate-table .cell {
    overflow: inherit;
  }
}

.step-bars {
  width: 400px;
  margin: 0 auto;
}

.step-page {
  margin-top: 40px;
}
</style>
