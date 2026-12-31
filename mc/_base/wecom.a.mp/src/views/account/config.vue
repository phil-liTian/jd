<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" :rules="searchFormRules" label-width="180px" size="large">
          <h3 style="margin-left: 50px">基础配置</h3>
          <el-form-item label="企业微信版本：" prop="type">
            <el-radio-group v-model="searchForm.type" :disabled="selectedDisable" @change="handleChangeType">
              <el-radio v-for="(item, index) in typeData" :key="index" :label="item.id">{{ item.name }}</el-radio>
            </el-radio-group>
          </el-form-item>

          <template v-if="searchForm.type === 1">
            <el-form-item label="关联集团：" prop="groupId" :rules="[{ required: searchForm.type === 1, message: '请选择集团名称', trigger: 'change' }]">
              <el-select class="wd-320" v-model="searchForm.groupId" filterable placeholder="请选择" :disabled="selectedDisable" @change="handleChangeGroup">
                <el-option v-for="(item, index) in optionsGroup" :key="item.id" :value="item.id" :label="item.name"></el-option>
              </el-select>
            </el-form-item>

            <template v-if="searchForm.groupId">
              <el-form-item label="企微运营主体类型：" prop="operatingType">
                <div>
                  <el-radio-group v-model="searchForm.operatingType" :disabled="selectedDisable">
                    <el-radio :label="1">集团运营企微账号</el-radio>
                    <el-radio :label="2">各项目独立运营企微</el-radio>
                  </el-radio-group>
                  <div v-if="searchForm.operatingType == 2" style="margin-top: 10px">
                    <el-table :data="projectConfigs" stripe style="width: 1000px">
                      <el-table-column label="编号" type="index" width="80"></el-table-column>
                      <el-table-column label="项目id" prop="mallId" width="100"></el-table-column>
                      <el-table-column label="项目名称" prop="mallName" width="250"></el-table-column>
                      <el-table-column label="corpid" prop="corpId" width="200"></el-table-column>
                      <el-table-column label="Secret" prop="secretId" width="200"></el-table-column>
                      <el-table-column label="AgentId" prop="agentId" width="200"></el-table-column>
                      <el-table-column label="小程序名称" prop="miniProgramName" width="200"> </el-table-column>
                      <el-table-column label="扫码打开环境" prop="qrCodeEnv" width="200">
                        <template v-slot="scope">
                          <span v-if="scope.row.qrCodeEnv == 1">使用H5环境</span>
                          <span v-if="scope.row.qrCodeEnv == 2">使用小程序环境</span>
                        </template>
                      </el-table-column>
                      <el-table-column fixed="right" label="操作" width="150">
                        <template v-slot="scope">
                          <el-button link type="primary" size="small" @click="handleEdit(scope)" :disabled="selectedDisable">编辑</el-button>
                          <el-button link type="primary" size="small" @click="handleDelete(scope)" :disabled="selectedDisable">删除</el-button>
                        </template>
                      </el-table-column>
                    </el-table>
                    <el-button v-if="!selectedDisable" style="margin-top: 15px" type="primary" plain @click="handleAdd()" :icon="Plus">新增</el-button>
                  </div>
                </div>
              </el-form-item>
              <template v-if="searchForm.operatingType == 1">
                <el-form-item label="企微运营项目范围：" prop="projectScope">
                  <div>
                    <el-radio-group v-model="searchForm.projectScope" @change="handleChangeProjectScope" :disabled="selectedDisable">
                      <el-radio :label="1">全部项目运营</el-radio>
                      <el-radio :label="2">指定项目参与企微运营</el-radio>
                    </el-radio-group>
                    <div style="margin-top: 10px">
                      <el-select
                        v-if="searchForm.projectScope == 2"
                        class="wd-515"
                        v-model="searchForm.stagingData.mallIds"
                        filterable
                        clearable
                        placeholder="请选择所属项目"
                        multiple
                        :disabled="selectedDisable"
                        @change="handleChangeMall"
                      >
                        <el-option v-for="(item, index) in optionsGroupMall" :key="item.id" :value="item.id" :label="item.title"></el-option>
                      </el-select>
                    </div>
                  </div>
                </el-form-item>

                <el-form-item
                  label="企微corpid："
                  prop="stagingData.corpId"
                  :rules="searchForm.operatingType == 1 ? [{ required: true, message: '请输入企微corpid', trigger: 'blur' }] : []"
                >
                  <el-input
                    class="wd-320"
                    v-model.trim="searchForm.stagingData.corpId"
                    clearable
                    placeholder="请输入企微企业授权ID"
                    :disabled="selectedDisable"
                  />
                </el-form-item>

                <el-form-item
                  label="企微Secret："
                  prop="stagingData.secretId"
                  :rules="searchForm.operatingType == 1 ? [{ required: true, message: '请输入企微Secret', trigger: 'blur' }] : []"
                >
                  <el-input
                    class="wd-320"
                    v-model.trim="searchForm.stagingData.secretId"
                    clearable
                    placeholder="请输入企微企业Secret"
                    :disabled="selectedDisable"
                  />
                </el-form-item>

                <el-form-item
                  label="企微AgentId："
                  prop="stagingData.agentId"
                  :rules="searchForm.operatingType == 1 ? [{ required: true, message: '请输入企微AgentId', trigger: 'blur' }] : []"
                >
                  <el-input
                    class="wd-320"
                    v-model.trim="searchForm.stagingData.agentId"
                    clearable
                    placeholder="请输入企微企业AgentId"
                    :disabled="selectedDisable"
                  />
                </el-form-item>

                <el-form-item
                  prop="stagingData.qrCodeEnv"
                  class="el-form-item--custom"
                  label="二维码打开环境配置："
                  v-if="searchForm.stagingData.mallIds.length || searchForm.groupId"
                >
                  <template v-if="checkPermission(qyPermisstion.AccountConfigSave)">
                    <div v-if="searchForm.stagingData.qrCodeEnv">
                      <span v-if="searchForm.stagingData.qrCodeEnv == 1">使用H5环境</span>
                      <span v-if="searchForm.stagingData.qrCodeEnv == 2">使用小程序环境</span>
                      <el-button style="display: inline-block; margin-left: 15px" type="primary" plain @click="handleSetting(1)">重新配置</el-button>
                    </div>
                    <el-button v-else type="primary" plain :icon="Plus" @click="handleSetting(1)">配置</el-button>
                    <div class="el-form-item--help">注：二维码扫码打开欢迎配置，需要与微信开放平台绑定的企微主体一致，才可获取用户unionid</div>
                  </template>
                </el-form-item>
              </template>
            </template>
          </template>

          <template v-if="searchForm.type === 2">
            <el-form-item
              prop="stagingData.mallIds"
              label="项目名称："
              :rules="searchForm.type == 2 ? [{ type: 'array', required: true, message: '请选择项目名称', trigger: 'change' }] : []"
            >
              <el-select
                class="wd-320"
                v-model="searchForm.stagingData.mallIds"
                filterable
                clearable
                placeholder="请选择"
                :multiple-limit="1"
                multiple
                default-first-option
                :reserve-keyword="false"
                :disabled="selectedDisable"
                @change="handleChangeMall"
              >
                <el-option v-for="(item, index) in optionsMall" :key="item.id" :value="item.id" :label="item.title"></el-option>
              </el-select>
            </el-form-item>

            <el-form-item
              prop="stagingData.corpId"
              label="项目企微corpid："
              :rules="searchForm.type == 2 ? [{ required: true, message: '请输入企微corpid', trigger: 'blur' }] : []"
            >
              <el-input class="wd-320" v-model.trim="searchForm.stagingData.corpId" clearable placeholder="请输入企微企业授权ID" :disabled="selectedDisable" />
            </el-form-item>

            <el-form-item
              label="项目企微Secret："
              prop="stagingData.secretId"
              :rules="searchForm.type == 2 ? [{ required: true, message: '请输入企微Secret', trigger: 'blur' }] : []"
            >
              <el-input
                class="wd-320"
                v-model.trim="searchForm.stagingData.secretId"
                clearable
                placeholder="请输入企微企业Secret"
                :disabled="selectedDisable"
              />
            </el-form-item>

            <el-form-item
              label="项目企微AgentId："
              prop="stagingData.agentId"
              :rules="searchForm.type == 2 ? [{ required: true, message: '请输入企微AgentId', trigger: 'blur' }] : []"
            >
              <el-input
                class="wd-320"
                v-model.trim="searchForm.stagingData.agentId"
                clearable
                placeholder="请输入企微企业AgentId"
                :disabled="selectedDisable"
              />
            </el-form-item>

            <el-form-item
              prop="stagingData.qrCodeEnv"
              class="el-form-item--custom"
              label="二维码打开环境配置："
              v-if="searchForm.stagingData.mallIds.length || searchForm.groupId"
            >
              <template v-if="checkPermission(qyPermisstion.AccountConfigSave)">
                <div v-if="searchForm.stagingData.qrCodeEnv">
                  <span v-if="searchForm.stagingData.qrCodeEnv == 1">使用H5环境</span>
                  <span v-if="searchForm.stagingData.qrCodeEnv == 2">使用小程序环境</span>
                  <el-button style="display: inline-block; margin-left: 15px" type="primary" plain @click="handleSetting(1)">重新配置</el-button>
                </div>
                <el-button v-else type="primary" plain :icon="Plus" @click="handleSetting(1)">配置</el-button>
                <div class="el-form-item--help">注：二维码扫码打开欢迎配置，需要与微信开放平台绑定的企微主体一致，才可获取用户unionid</div>
              </template>
            </el-form-item>
          </template>

          <template v-if="searchForm.type === 3">
            <el-form-item
              prop="stagingData.mallIds"
              label="品牌名称："
              :rules="searchForm.type == 3 ? [{ type: 'array', required: true, message: '请选择品牌名称', trigger: 'change' }] : []"
            >
              <el-select
                class="wd-320"
                v-model="searchForm.stagingData.mallIds"
                filterable
                clearable
                placeholder="请选择"
                :multiple-limit="1"
                multiple
                default-first-option
                :reserve-keyword="false"
                :disabled="selectedDisable"
                @change="handleChangeBrand"
              >
                <el-option v-for="(item, index) in optionsBrand" :key="item.id" :value="item.id" :label="item.title"></el-option>
              </el-select>
            </el-form-item>

            <el-form-item
              prop="stagingData.corpId"
              label="品牌企微corpid："
              :rules="searchForm.type == 3 ? [{ required: true, message: '请输入品牌企微corpid', trigger: 'blur' }] : []"
            >
              <el-input class="wd-320" v-model.trim="searchForm.stagingData.corpId" clearable placeholder="请输入企微企业授权ID" :disabled="selectedDisable" />
            </el-form-item>

            <!-- <el-form-item
              prop="stagingData.qrCodeEnv"
              class="el-form-item--custom"
              label="二维码打开环境配置："
              v-if="searchForm.stagingData.mallIds.length || searchForm.groupId"
            >
              <template v-if="checkPermission(qyPermisstion.AccountConfigSave)">
                <div v-if="searchForm.stagingData.qrCodeEnv">
                  <span v-if="searchForm.stagingData.qrCodeEnv == 1">使用H5环境</span>
                  <span v-if="searchForm.stagingData.qrCodeEnv == 2">使用小程序环境</span>
                  <el-button style="display: inline-block; margin-left: 15px" type="primary" plain @click="handleSetting(1)">重新配置</el-button>
                </div>
                <el-button v-else type="primary" plain :icon="Plus" @click="handleSetting(1)">配置</el-button>
                <div class="el-form-item--help">注：二维码扫码打开欢迎配置，需要与微信开放平台绑定的企微主体一致，才可获取用户unionid</div>
              </template>
            </el-form-item> -->
          </template>

          <h3 style="margin-left: 50px">高级配置</h3>
          <el-form-item label="获客助手：" prop="customerAcquisition">
            <el-radio-group v-model="searchForm.customerAcquisition">
              <el-radio :label="1">开启</el-radio>
              <el-radio :label="0">关闭</el-radio>
            </el-radio-group>
          </el-form-item>

          <el-form-item v-if="checkPermission(qyPermisstion.AccountConfigSave)">
            <el-button size="default" type="primary" :disabled="isSubmit" @click="submitSearchForm(searchFormRef)">提交</el-button>
            <el-button size="default" type="default" @click="goBack">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>

    <el-dialog :title="editType == 0 ? '新增' : '编辑'" v-model="showModel">
      <el-form ref="formDataRef" :model="formData" :rules="formDataRules" label-width="180px">
        <el-form-item label="项目：" prop="mallId">
          <template v-if="editType == 0">
            <el-select class="wd-320" v-model="formData.mallId" filterable clearable placeholder="请选择项目" @change="handleModalChangeMall">
              <el-option v-for="(item, index) in optionsGroupMallNoExist" :key="item.id" :value="item.id" :label="item.title"></el-option>
            </el-select>
          </template>
          <template v-else>
            <el-select class="wd-320" v-model="formData.mallId" filterable clearable placeholder="请选择项目" @change="handleModalChangeMall" disabled>
              <el-option v-for="(item, index) in optionsGroupMall" :key="item.id" :value="item.id" :label="item.title"></el-option>
            </el-select>
          </template>
        </el-form-item>
        <el-form-item label="企微corpid：" prop="corpId">
          <el-input class="wd-320" v-model.trim="formData.corpId" clearable placeholder="请输入corpid" />
        </el-form-item>
        <el-form-item label="企微Secret：" prop="secretId">
          <el-input class="wd-320" v-model.trim="formData.secretId" clearable placeholder="请输入Secret" />
        </el-form-item>
        <el-form-item label="企微AgentId：" prop="agentId">
          <el-input class="wd-320" v-model.trim="formData.agentId" clearable placeholder="请输入AgentId" />
        </el-form-item>
        <el-form-item class="el-form-item--custom" label="二维码打开环境配置：" prop="qrCodeEnv">
          <div v-if="formData.qrCodeEnv">
            <span v-if="formData.qrCodeEnv == 1">使用H5环境</span>
            <span v-if="formData.qrCodeEnv == 2">使用小程序环境</span>
            <el-button style="display: inline-block; margin-left: 15px" type="primary" plain @click="handleSetting(2)">重新配置</el-button>
          </div>
          <el-button v-else type="primary" plain :icon="Plus" @click="handleSetting(2)">配置</el-button>
          <div class="el-form-item--help">注：二维码扫码打开欢迎配置，需要与微信开放平台绑定的企微主体一致，才可获取用户unionid</div>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="showModel = false">取消</el-button>
          <el-button type="primary" :disabled="isSubmit" @click="submitFormData(formDataRef)">确定</el-button>
        </span>
      </template>
    </el-dialog>
  </div>

  <!-- 页面跳转配置组件 -->
  <mini-select-modal ref="miniSelectModalRef" @confirm="getMiniConfig"></mini-select-modal>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'
import { getMallListApi, getBrandListApi } from '@/api/wecom/base'
import { getGroupBriListApi } from '@/api/wecom/account'
import { configCreate, configGetById, getExistMallBriListApi } from '@/api/wecom/account'
import miniSelectModal from '@/components/MiniSelectModal/index.vue'

const route = useRoute()
const searchFormRef = ref<FormInstance>()
const formDataRef = ref<FormInstance>()
const use_Router = useRouter()
const id = ref(route.query.id || 0)
const isSaveCode = ref(false)
const showModel = ref(false)
const settingType = ref(1) // 打开环境配置方式
const curIndex = ref(-1)
const editType = ref(0) // 新增：0、编辑：1

const formData = ref({
  id: '',
  corpId: '',
  secretId: '',
  agentId: '',
  mallId: '',
  mallName: '',
  miniProgramName: '',
  qrCodeEnv: 0,
})

const projectConfigs: any = ref([])

const searchForm: any = reactive({
  type: 2,
  groupId: '',
  groupName: '',
  projectScope: '',
  operatingType: '',
  customerAcquisition: 0,
  projectConfigs: [],
  // 暂存数据，不参与提交
  stagingData: {
    mallIds: [],
    mallGroups: [],
    corpId: '',
    secretId: '',
    agentId: '',
    qrCodeEnv: 0,
  },
})

const typeData = reactive([
  {
    id: 1,
    name: '集团版',
  },
  {
    id: 2,
    name: '项目版',
  },
  // {
  //   id: 3,
  //   name: '品牌版',
  // },
])

const optionsMall: any = reactive([])
const optionsBrand: any = reactive([])
const optionsGroup: any = reactive([])
const existMall: any = ref([])
const isSubmit = ref(false)
const selectedDisable = ref(false)
const miniSelectModalRef = ref<InstanceType<typeof miniSelectModal> | null>(null)

// 当前项目底下未绑定过的项目
const optionsGroupMall = computed(() => {
  return optionsMall.filter((item: any) => item.groupId === searchForm.groupId)
})
const optionsGroupMallNoExist = computed(() => {
  // 过滤已配置过的和已经在projectConfigs配置列表中的
  return optionsMall
    .filter((item: any) => item.groupId === searchForm.groupId)
    .filter((item: any) => !existMall.value.includes(item.id) && !projectConfigs.value.filter((item: any) => item.mallId).includes(item.id))
})

const validatorOperatingType = (rule: any, value: any, callback: any) => {
  if (searchForm.type === 1 && value === '') {
    callback(new Error('请选择企微运营主体类型'))
  } else {
    if (value == 2 && !projectConfigs.value.length) {
      callback(new Error('请添加项目'))
    } else {
      callback()
    }
  }
}

const validatorProjectScope = (rule: any, value: any, callback: any) => {
  if ((searchForm.type === 1 && value === '') || (searchForm.projectScope == 2 && !searchForm.stagingData.mallIds.length)) {
    callback(new Error(rule.message))
  } else {
    callback()
  }
}

const searchFormRules = reactive<FormRules>({
  type: [{ required: true, message: '企业微信版本', trigger: 'change' }],
  operatingType: [{ required: true, trigger: 'change', validator: validatorOperatingType }],
  projectScope: [{ required: true, message: '请选择企微运营项目范围', trigger: 'change', validator: validatorProjectScope }],
})

const formDataRules = reactive<FormRules>({
  mallId: [{ required: true, message: '请选择项目', trigger: 'change' }],
  corpId: [{ required: true, message: '请输入企业corpid', trigger: 'blur' }],
  secretId: [{ required: true, message: '请输入企业Secret', trigger: 'blur' }],
  agentId: [{ required: true, message: '请输入企业AgentId', trigger: 'blur' }],
})

const submitSearchForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      console.log('submit!')
      saveSearchFormData()
    } else {
      console.log('error submit!', fields)
    }
  })
}

const submitFormData = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      console.log('submit!')
      saveFormData()
    } else {
      console.log('error submit!', fields)
    }
  })
}

const goBack = () => {
  use_Router.go(-1)
}

const handleChangeMall = (value: any) => {
  const mallGroups = optionsMall
    .filter((item: any) => value.includes(item.id))
    .map((item: any) => {
      return {
        mallId: item.id,
        mallName: item.name,
      }
    })
  searchForm.stagingData.mallGroups = mallGroups
  searchForm.stagingData.qrCodeEnv = 0 // 切换项目，重置选中的环境
}

const handleChangeBrand = (value: any) => {
  const mallGroups = optionsBrand
    .filter((item: any) => value.includes(item.id))
    .map((item: any) => {
      return {
        mallId: item.id,
        mallName: item.name,
      }
    })
  searchForm.stagingData.mallGroups = mallGroups
  searchForm.stagingData.qrCodeEnv = 0 // 切换项目，重置选中的环境
}

const resetData = () => {
  // 重置暂存数据
  searchForm.stagingData = {
    mallIds: [],
    mallGroups: [],
    corpId: '',
    secretId: '',
    agentId: '',
    qrCodeEnv: 0,
  }
  projectConfigs.value = []
}

const handleSetting = (sType: number) => {
  settingType.value = sType
  if (sType == 1) {
    miniSelectModalRef.value?.showData({ type: searchForm.type, mallId: searchForm.stagingData.mallIds[0], groupId: searchForm.groupId })
  } else if (sType == 2) {
    miniSelectModalRef.value?.showData({ type: 2, mallId: formData.value.mallId, groupId: '' })
  }
}

const handleChangeGroup = (value: any) => {
  searchForm.groupName = optionsGroup.find((item: any) => item.id == value)?.name || ''
  getExistMallBriList()
  resetData()
}

const handleChangeType = () => {
  searchForm.groupId = ''
  searchForm.groupName = ''
  searchForm.projectScope = ''
  searchForm.operatingType = ''
  searchForm.customerAcquisition = 0
  searchForm.projectConfigs = []
  resetData()
}

const handleChangeProjectScope = (value: number) => {
  searchForm.stagingData.mallIds = []
  searchForm.stagingData.mallGroups = []
}

const handleModalChangeMall = (value: any) => {
  formData.value.mallName = optionsMall.find((item: any) => item.id == value)?.name || ''
}

const saveSearchFormData = () => {
  if (isSubmit.value) return
  isSubmit.value = true

  if (isSaveCode.value) {
    miniSelectModalRef.value?.saveSelectData((res: any) => {
      if (res.success) {
        saveData()
      } else {
        ElMessage.error('二维码打开环境保存失败，请重试')
        isSubmit.value = false
      }
    })
  } else {
    saveData()
  }
}

const saveFormData = () => {
  if (formData.value.qrCodeEnv) {
    miniSelectModalRef.value?.saveSelectData((res: any) => {
      if (res.success) {
        saveCurrentFormData()
        showModel.value = false
      } else {
        ElMessage.error('二维码打开环境保存失败，请重试')
      }
    })
  } else {
    saveCurrentFormData()
    showModel.value = false
  }
}

const saveCurrentFormData = () => {
  const d = _.cloneDeep(formData.value)
  if (editType.value == 0) {
    projectConfigs.value.push(d)
  } else if (editType.value == 1) {
    projectConfigs.value[curIndex.value] = d
  }
}

const saveData = async () => {
  let list = []

  if (searchForm.operatingType == 2) {
    list = projectConfigs.value
  } else {
    if (searchForm.projectScope == 1) {
      searchForm.stagingData.mallIds = optionsGroupMall.value.map((item: any) => item.id)
      searchForm.stagingData.mallGroups = optionsGroupMall.value.map((item: any) => {
        return {
          mallId: item.id,
          mallName: item.name,
        }
      })
    }

    // 备注：品牌层写死打开环境为小程序
    if (searchForm.type === 3) {
      searchForm.stagingData.qrCodeEnv = 2
    }

    list = searchForm.stagingData.mallGroups.map((item: any) => {
      return {
        corpId: searchForm.stagingData.corpId,
        secretId: searchForm.stagingData.secretId,
        agentId: searchForm.stagingData.agentId,
        qrCodeEnv: searchForm.stagingData.qrCodeEnv,
        mallId: item.mallId,
        mallName: item.mallName,
      }
    })
  }

  const params = {
    id: id.value,
    type: searchForm.type,
    groupId: searchForm.groupId,
    groupName: searchForm.groupName,
    projectScope: searchForm.projectScope,
    operatingType: searchForm.operatingType,
    customerAcquisition: searchForm.customerAcquisition,
    projectConfigs: list,
  }

  const res: any = await configCreate(params)

  if (res.bizCode === 1 && res.data) {
    use_Router.replace({
      path: '/a/wecom/account/index',
    })
  }

  isSubmit.value = false
}

// 获取项目数据
const getMallData = async () => {
  const res: any = await getMallListApi({})
  if (res.bizCode === 1) {
    const result = res.data || []
    const data = result.map((item: any) => {
      return {
        id: item.id,
        name: item.name,
        groupId: item.groupID,
        title: `[${item.id}]${item.name}`,
      }
    })
    Object.assign(optionsMall, data)
  }
}

const getBrandData = async () => {
  const res: any = await getBrandListApi({})
  if (res.bizCode === 1) {
    const result = res.data || []
    const data = result.map((item: any) => {
      return {
        id: item.id,
        name: item.name,
        title: `[${item.id}]${item.name}`,
      }
    })
    Object.assign(optionsBrand, data)
  }
}

// 获取集团数据
const getGroupData = async () => {
  const res: any = await getGroupBriListApi({})
  if (res.bizCode === 1) {
    const result = res.data || []
    const data = result.map((item: any) => {
      return {
        id: item.id,
        name: item.name,
      }
    })
    Object.assign(optionsGroup, data)
  }
}

// 根据id获取数据
const getConfigById = async () => {
  const res: any = await configGetById({
    id: id.value,
  })
  if (res.bizCode === 1) {
    if (res.data) {
      const { id, type, groupId, groupName, projectScope, operatingType, projectConfigs: _projectConfigs = [], customerAcquisition } = res.data

      const baseSetting = {
        id,
        type: type || 2,
        groupId,
        groupName,
        projectScope,
        operatingType,
        customerAcquisition: customerAcquisition || 0,
      }

      let stagingData = {
        mallIds: [],
        mallGroups: [],
        corpId: '',
        secretId: '',
        agentId: '',
        qrCodeEnv: '',
      }

      if (operatingType == 2) {
        if (_projectConfigs?.length) {
          projectConfigs.value = _projectConfigs
        }
      } else {
        if (_projectConfigs?.length) {
          stagingData = {
            mallIds: _projectConfigs.map((item: any) => item.mallId),
            mallGroups: _projectConfigs.map((item: any) => {
              return {
                mallId: item.mallId,
                mallName: item.mallName,
              }
            }),
            corpId: _projectConfigs[0].corpId,
            secretId: _projectConfigs[0].secretId,
            agentId: _projectConfigs[0].agentId,
            qrCodeEnv: _projectConfigs[0].qrCodeEnv,
          }
        }
      }

      Object.assign(searchForm, {
        ...baseSetting,
        stagingData,
      })

      // 集团版首次进入获取一次已经绑定过的项目
      if (searchForm.type == 1) {
        getExistMallBriList()
      }

      selectedDisable.value = true
    }
  }
}

const getMiniConfig = (e: any) => {
  if (settingType.value == 1) {
    isSaveCode.value = true
    searchForm.stagingData.qrCodeEnv = e.enviromentId
  } else if (settingType.value == 2) {
    formData.value.qrCodeEnv = e.enviromentId
    formData.value.miniProgramName = e.miniName
  }
}

// 编辑
const handleEdit = (scope: any) => {
  const { id, corpId, secretId, agentId, mallId, mallName, miniProgramName, qrCodeEnv } = _.cloneDeep(scope.row)
  editType.value = 1
  curIndex.value = scope.$index
  formData.value = {
    id,
    corpId,
    secretId,
    agentId,
    mallId,
    mallName,
    miniProgramName,
    qrCodeEnv,
  }
  showModel.value = true
}

// 删除
const handleDelete = (scope: any) => {
  projectConfigs.value.splice(scope.$index, 1)
}

const handleAdd = () => {
  editType.value = 0
  formData.value = {
    id: '',
    corpId: '',
    secretId: '',
    agentId: '',
    mallId: '',
    mallName: '',
    miniProgramName: '',
    qrCodeEnv: 0,
  }
  showModel.value = true
}

const getExistMallBriList = async () => {
  const res: any = await getExistMallBriListApi({
    groupId: searchForm.groupId,
  })
  if (res.bizCode === 1 && res.data) {
    existMall.value = res.data.map((item: any) => item.id)
  } else {
    existMall.value = []
  }
}

onMounted(() => {
  getMallData()
  // getBrandData()
  getGroupData()
  if (id.value) {
    getConfigById()
  }
})
</script>

<style lang="scss" scoped></style>
