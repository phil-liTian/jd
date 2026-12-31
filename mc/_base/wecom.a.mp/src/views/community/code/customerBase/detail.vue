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
            <h3>二维码信息：</h3>

            <el-form-item label="二维码名称：" prop="name">
              <el-input
                class="wd-515"
                maxlength="15"
                show-word-limit
                v-model.trim="formData.name"
                clearable
                placeholder="参数不对外展示，仅用于内部区分二维码"
              />
            </el-form-item>

            <el-form-item class="el-form-item--custom" label="添加方式：" prop="qrCodeType">
              <div v-for="(item, index) in qrCodeTypeData" :key="index">
                <el-radio :label="item.id" v-model="formData.qrCodeType" :disabled="qrCodeTypeRadioDisabled">{{ item.name }}</el-radio>
                <div class="el-form-item--help">{{ item.desc }}</div>
              </div>
            </el-form-item>

            <h3>群添加规则：</h3>
            <template v-if="formData.qrCodeType === 4">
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
                            required: formData.qrCodeType === 4 && scope.row.name === '',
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
                            required: formData.qrCodeType === 4 && !scope.row.customerTagIds?.length,
                            message: '请选择客户标签',
                            trigger: 'change',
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
                  <el-table-column label="添加企微群" prop="">
                    <template v-slot="scope">
                      <el-form-item
                        label-width="0"
                        :prop="'formData.tagDrainageQrCodes.' + scope.$index + '.weiXinChatId'"
                        :rules="[
                          {
                            required: formData.qrCodeType === 4 && !scope.row.weiXinChatId?.length,
                            message: '请选择企微群',
                            trigger: 'change',
                          },
                        ]"
                      >
                        <el-select
                          style="max-width: 100%"
                          class="wd-320"
                          v-model="scope.row.weiXinChatId"
                          clearable
                          multiple
                          :multiple-limit="1"
                          filterable
                          default-first-option
                          :reserve-keyword="false"
                          placeholder="请选择企微群"
                        >
                          <el-option v-for="item in optionsGroup" :key="item.weiXinChatId" :label="item.name" :value="item.weiXinChatId" />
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

                <div class="el-form-item--help">创建对应客户标签对应的企微二维码名称，用户可自行选择对应的群进行添加</div>
              </el-form-item>
            </template>

            <template v-if="formData.qrCodeType === 2">
              <el-form-item
                class="el-form-item--custom"
                label="客户联系人："
                prop="corpUserIdList"
                :rules="[
                  {
                    type: 'array',
                    required: formData.qrCodeType === 2,
                    message: '请选择客户联系人',
                    trigger: 'change',
                  },
                ]"
              >
                <el-select
                  class="wd-515"
                  v-model="formData.corpUserIdList"
                  clearable
                  :multiple-limit="1"
                  multiple
                  filterable
                  default-first-option
                  :reserve-keyword="false"
                  placeholder="请选择"
                >
                  <el-option v-for="item in optionsUser" :key="item.id" :label="item.name" :value="item.id" />
                </el-select>
                <div class="el-form-item--help">该客户联系人负责邀请用户添加企微群</div>
              </el-form-item>
            </template>

            <template v-if="formData.qrCodeType === 1 || formData.qrCodeType === 2 || formData.qrCodeType === 3">
              <el-form-item label="关联企微群：" prop="corpGroupIdList">
                <el-select
                  class="wd-515"
                  v-model="formData.corpGroupIdList"
                  clearable
                  multiple
                  :multiple-limit="formData.qrCodeType === 1 ? 1 : 0"
                  filterable
                  default-first-option
                  :reserve-keyword="false"
                  placeholder="请选择"
                  @change="handleGroupChange"
                >
                  <el-option v-for="item in optionsGroup" :key="item.id" :label="item.name" :value="item.id" />
                </el-select>
              </el-form-item>
            </template>

            <template v-if="formData.qrCodeType === 2">
              <el-form-item
                label="客户加群引导语："
                prop="welcomeWords"
                :rules="[
                  {
                    type: 'string',
                    required: formData.qrCodeType === 2,
                    message: '请输入客户加群引导语',
                    trigger: 'change',
                  },
                ]"
              >
                <el-input type="textarea" v-model="formData.welcomeWords" placeholder="" :rows="5" style="width: 600px; max-width: 100%" />
              </el-form-item>
              <el-form-item class="el-form-item--custom" label="用户入群标签：" prop="customerTagIds">
                <el-cascader
                  v-model="customerTagsValue"
                  class="wd-515"
                  :options="optionsCustomerTags"
                  :props="props"
                  filterable
                  clearable
                  :show-all-levels="false"
                />
                <div class="el-form-item--help">注：进群用户将自动打上标签</div>
              </el-form-item>
            </template>

            <el-form-item class="el-form-item--custom" label="群人数限制：" prop="customerLimit">
              <div>
                <el-switch v-model="formData.customerLimit"></el-switch>
                <template v-if="formData.customerLimit">
                  <el-input style="display: inline-block; width: 100px; margin-left: 20px" v-model="formData.maxCustomerNum" clearable placeholder="上限人数" />
                  人
                </template>
              </div>
              <div class="el-form-item--help" v-if="formData.qrCodeType === 1">注：单个群通过二维码添加不超过200人，满人后续管理员邀请添加上限500人</div>
              <div class="el-form-item--help" v-if="formData.qrCodeType === 2">注：自动加群上限为200人，后续需邀请入群</div>
              <div class="el-form-item--help" v-if="formData.qrCodeType === 3">注：群活码自动加群线上为200人，后续需邀请入群</div>
            </el-form-item>

            <template v-if="formData.qrCodeType === 2 || formData.qrCodeType === 3">
              <el-form-item class="el-form-item--custom" label="群满员自动开新群：" prop="autoCreate">
                <div>
                  <el-switch v-model="formData.autoCreate"></el-switch>
                </div>
                <el-form-item
                  v-if="formData.autoCreate"
                  class="wd-515"
                  label="新群名称："
                  prop="autoCreateName"
                  label-width="100px"
                  :rules="[
                    {
                      type: 'string',
                      required: formData.autoCreate,
                      message: '请输入新群名称',
                      trigger: 'change',
                    },
                  ]"
                >
                  <el-input style="display: inline-block; width: 300px" v-model="formData.autoCreateName" clearable />
                </el-form-item>
              </el-form-item>
            </template>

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
                  <el-cascader class="wd-515" v-model="locationValue" :props="props1" @change="handleChangeLocation" />
                </div>
                <div v-if="formData.locationLimitType === 2">
                  距离项目范围&nbsp;<el-input
                    style="display: inline-block; width: 150px"
                    v-model="formData.kilometre"
                    clearable
                    placeholder="多少公里"
                  />&nbsp;有效,项目定位设置<el-button style="line-height: 1" link type="primary" size="small">前往配置</el-button>
                </div>
              </div>
            </el-form-item>

            <el-form-item label="添加渠道：" prop="joinGroupChannels">
              <el-checkbox-group v-model="formData.joinGroupChannels">
                <el-checkbox :label="item.id" v-for="(item, index) in optionsChannels" :key="index">{{ item.name }}</el-checkbox>
              </el-checkbox-group>
            </el-form-item>
          </el-form>
        </div>

        <div class="step-page" v-show="active === 1">
          <code-setting-page ref="codeSettingRef" v-model="formData" :type="2"></code-setting-page>
        </div>

        <el-form-item style="margin-left: 170px; margin-top: 20px">
          <template v-if="active === 0">
            <el-button size="default" type="primary" style="margin-right: 15px" :disabled="isSubmit" @click="next">下一步</el-button>
            <el-button size="default" type="default" @click="goBack">取消</el-button>
          </template>
          <template v-if="active === 1">
            <el-button size="default" type="primary" style="margin-right: 15px" :loading="isSubmit" @click="submitForm(formDataRef)">完成</el-button>
            <el-button size="default" type="default" :disabled="isSubmit" @click="prev">上一步</el-button>
          </template>
        </el-form-item>
      </div>
    </div>

    <!-- 二维码下载 -->
    <div style="position: absolute; z-index: -1; opacity: 0">
      <ercode-template ref="ercodeRef" :codeData="codeData"></ercode-template>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { formatImgUrl } from '@/utils/index'
import { ref, reactive, onMounted, nextTick, watch, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import CodeSettingPage from '../components/CodeSettingPage/index.vue'
import ercodeTemplate from '@/components/QrcodeTemplate/index.vue'
import { Plus } from '@element-plus/icons-vue'
import type { FormInstance, FormRules, CascaderProps } from 'element-plus'
import { getUserCardTypeListApi, getBasicDataApi } from '@/api/wecom/service'
import {
  getCorpGroupQrcodeDetailApi,
  addCorpGroupQrcodeApi,
  updateCorpGroupQrcodeApi,
  getCorpGroupDownListApi,
  getCorpTagListApi,
  getConcatDownListApi,
  getRegionByLevelApi,
  getRegionByParentIdApi,
  addGroupImageApi,
} from '@/api/wecom/community'

const route = useRoute()
const use_Router = useRouter()
const cbId = ref(route.query.cbId || 0)
const mallID = ref(route.query.mallID || route.query.cbId || 0)
const id = ref(route.query.id || 0)
const qrCodeTypeRadioDisabled = ref(route.query.id ? true : false)
const formDataRef = ref<FormInstance>()
const isSubmit = ref(false)
const codeSettingRef = ref(null)
const ercodeRef = ref<InstanceType<typeof ercodeTemplate> | null>(null)

// 客户群下拉列表
let optionsGroup: any = reactive([])

// 客户联系人
let optionsUser: any = reactive([])

// 用户入群标签
let optionsCustomerTags: any = reactive([])

// 卡等级
let optionsCardType: any = reactive([])

// 加群渠道
let optionsChannels: any = reactive([])

const qrCodeTypeData = reactive([
  {
    id: 1,
    name: '普通群二维码',
    desc: '一群一码，扫描二维码添加对应微信群',
  },
  {
    id: 2,
    name: '自动拉群码',
    desc: '添加企微联系人，再添加企微群',
  },
  {
    id: 3,
    name: '群活码',
    desc: '一码多群，自动添加用户；群满200个群友自动开通新群；支持自动开通5个新群',
  },
  {
    id: 4,
    name: '标签引流码',
    desc: '客户可自行选择标签，添加对应的企微群',
  },
])

let active = ref(0)
let provinceData: any = []
let cityData: any = []
let districtData: any = []
let locationValue: any = ref([])
let codeData: any = ref({})

let formData = reactive({
  autoCreate: false,
  city: '',
  cityId: 0,
  district: '',
  districtId: 0,
  corpGroupIdList: [],
  corpGroupName: '',
  weiXinChatId: [],
  customerLimit: false,
  corpUserIdList: [],
  autoCreateName: '',
  welcomeWords: '',
  customerTagIds: [],
  joinGroupChannels: [],
  kilometre: 0,
  locationLimit: false,
  locationLimitType: 0,
  mallId: mallID.value,
  maxCustomerNum: 0,
  name: '',
  province: '',
  provinceId: 0,
  qrCodeType: 1,
  memberLimit: false,
  memberLimitType: 0,
  memberCardTypeIds: [],
  memberCardTypeName: '',
  tagDrainageQrCodes: [],
  scene: '',
  qrCodeTitle: '',
  guidingScript: '',
  backgroundImageUrl: '',
  groupUrl: '',
})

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

// 普通二维码只能关联1条群数据，如超过1条，清空重选
watch(
  () => formData.qrCodeType,
  (newVal: any) => {
    if (newVal === 1 && formData.corpGroupIdList?.length > 1) {
      formData.corpGroupIdList = []
    }
  }
)

watch(
  () => [optionsGroup, formData],
  (value) => {
    if (value[0]?.length) {
      if (formData.tagDrainageQrCodes?.length) {
        formData.tagDrainageQrCodes.forEach((item: any) => {
          if (item.weiXinChatId?.length && !value[0].find((item2: any) => item.weiXinChatId.includes(item2.weiXinChatId))) {
            item.weiXinChatId = []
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
  if (formData.qrCodeType === 4 && !value?.length) {
    callback(new Error(rule.message))
  } else {
    callback()
  }
}

const formDataRules = reactive<FormRules>({
  name: [{ required: true, message: '请输入二维码名称', trigger: 'blur' }],
  qrCodeType: [{ required: true, message: '请选择二维码类型', trigger: 'change' }],
  corpGroupIdList: [{ required: true, message: '请选择企微群', trigger: 'change' }],
  joinGroupChannels: [{ type: 'array', required: true, message: '请选择添加渠道', trigger: 'change' }],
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

const getData = async () => {
  const res: any = await getCorpGroupQrcodeDetailApi({
    id: id.value,
  })

  if (res.bizCode === 1) {
    const { provinceId, cityId, districtId } = res.data || {}
    if (provinceId && cityId && districtId) {
      locationValue.value = [provinceId, cityId, districtId]
    }
    Object.assign(formData, res.data)

    getCorpTagListData(1)
  }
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

const goBack = () => {
  use_Router.go(-1)
}

const submitFormData = async () => {
  if (isSubmit.value) return
  isSubmit.value = true
  let res: any = null
  if (id.value) {
    res = await updateCorpGroupQrcodeApi({
      ...formData,
    })
  } else {
    res = await addCorpGroupQrcodeApi({
      ...formData,
    })
  }
  if (res.bizCode === 1) {
    // 上传自动拉群码 (此处先预留，防止企业微信侧接口变更)
    // if (formData.qrCodeType === 2) {
    //   const id = res.data?.id || formData.id
    //   const qrCodeUrl = res.data?.welcomeQrCode || formData.welcomeQrCode
    //   const backgroundImage = formatImgUrl(res.data?.backgroundImageUrl || formData.backgroundImageUrl, 'undefined', 'undefined', 1, 100, '_raw')
    //   const qrCodeTitle = res.data?.qrCodeTitle || formData.qrCodeTitle
    //   const guidingScript = res.data?.guidingScript || formData.guidingScript
    //   // 上传图片
    //   if (qrCodeUrl) {
    //     await updateCodeData({ id, qrCodeUrl, backgroundImage, qrCodeTitle, guidingScript })
    //   }
    // }
    ElMessage({
      message: '提交成功',
      type: 'success',
    })
    // 返回列表
    use_Router.go(-1)
  }
  setTimeout(() => {
    isSubmit.value = false
  }, 250)
}

const updateCodeData = ({ id, qrCodeUrl, backgroundImage, qrCodeTitle, guidingScript }) => {
  return new Promise(async (resolve) => {
    codeData.value = {
      qrCodeUrl,
      backgroundImage,
      qrCodeTitle,
      guidingScript,
    }

    await nextTick()

    const blob: any = await ercodeRef.value?.getDownLoadData()

    // var reader = new FileReader()
    // reader.readAsDataURL(blob)
    // reader.onload = function () {
    //   console.log(reader.result) //获取到base64格式图片
    // }

    if (blob) {
      const param = new FormData()
      param.append('mallId', mallID.value + '')
      param.append('file', blob)
      param.append('codeId', id)
      try {
        const res: any = await addGroupImageApi(param)
        if (res.bizCode === 1 && res.data) {
          console.log('更新图片成功')
        }
      } catch (e) {}
    }

    resolve()
  })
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
        weiXinChatId: item.chatId || '',
      }
    })
    Object.assign(optionsGroup, result)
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

const handleGroupChange = (val: any) => {
  formData.corpGroupName = optionsGroup
    .filter((item: any) => val.includes(item.id))
    .map((item: any) => item.name)
    .join(';')
  formData.weiXinChatId = optionsGroup.filter((item: any) => val.includes(item.id)).map((item: any) => item.weiXinChatId)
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
  getCorpGroupDownListData()
  getConcatDownListData()
  getUserCardTypeData()
  getChannelsData()
  if (id.value) {
    getData()
  } else {
    getCorpTagListData(1)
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
