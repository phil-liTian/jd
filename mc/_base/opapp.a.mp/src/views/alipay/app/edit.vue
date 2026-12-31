<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar"><h1>编辑第三方授权</h1></div>
      <div class="mg-con-box">
        <el-form :model="form" label-width="200px" style="width: 80%">
          <el-form-item label="服务商账号">
            {{ form.isvAccount }}
          </el-form-item>
          <el-form-item label="服务商APPID">
            {{ form.isvAppId }}
          </el-form-item>
          <el-form-item label="项目支付宝账号">
            {{ form.authPid }}
          </el-form-item>
          <el-form-item label="项目AppID">
            {{ form.authAppId }}
          </el-form-item>

          <el-form-item label="单一支付宝业务">
            <template #label>
              <el-tooltip placement="top-start">
                <template #content>同一项目下，每种单一业务类型只能有一个应用。</template>
                <span
                  >单一支付宝业务 <el-icon style="margin-left: 5px"><QuestionFilled /></el-icon
                ></span>
              </el-tooltip>
            </template>
            <el-checkbox-group v-model="form.appTypes">
              <el-checkbox v-for="item in context.singleAppTypes" :label="item.appType" name="appTypes" :disabled="disabledAppType(item)">{{
                item.appTypeName
              }}</el-checkbox>
            </el-checkbox-group>
          </el-form-item>
          <el-form-item label="多应用支付宝业务">
            <template #label>
              <el-tooltip placement="top-start">
                <template #content>同一项目下，每种多应用业务类型可以有多个应用。</template>
                <span
                  >多应用支付宝业务 <el-icon style="margin-left: 5px"><QuestionFilled /></el-icon
                ></span>
              </el-tooltip>
            </template>
            <el-checkbox-group v-model="form.appTypes">
              <el-checkbox v-for="item in context.multiAppTypes" :label="item.appType" name="appTypes" :disabled="disabledAppType(item)">{{
                item.appTypeName
              }}</el-checkbox>
            </el-checkbox-group>
          </el-form-item>
          <el-form-item label="MallID" v-show="!isMoreMallMode" class="mode-sigle-mall">
            <el-select v-model="form.mallId" placeholder="请选择" filterable clearable>
              <el-option v-for="mall in malls" clearable :key="mall.id" :label="`[${mall.id}]${mall.name}`" :value="mall.id" />
            </el-select>
          </el-form-item>
          <el-form-item label="支付宝MallID" v-show="!isMoreMallMode" class="mode-sigle-mall">
            <el-col :span="6">
              <el-input v-model="form.alipayMallId" />
            </el-col>
          </el-form-item>
          <el-form-item label="支付宝MallName" v-show="!isMoreMallMode" class="mode-sigle-mall">
            <el-col :span="6">
              <el-input v-model="form.alipayMallName" />
            </el-col>
          </el-form-item>

          <el-form-item label="" v-show="isMoreMallMode" class="mode-multi-mall" style="width: 1100px">
            <el-table :data="form.mallInfos" stripe style="width: 100%">
              <el-table-column prop="mallId" label="MallID" width="250">
                <template #default="scope">
                  <el-select v-model="scope.row.mallId" placeholder="请选择" filterable clearable v-if="!scope.row.mallId">
                    <el-option v-for="mall in malls" clearable :key="mall.id" :label="`[${mall.id}]${mall.name}`" :value="mall.id" />
                  </el-select>
                  <el-text v-else>{{ getMallNameExt(scope.row.mallId) }}</el-text>
                </template>
              </el-table-column>
              <el-table-column prop="alipayMallId" label="支付宝MallID" width="180">
                <template #default="scope">
                  <el-input v-model="scope.row.alipayMallId"></el-input>
                </template>
              </el-table-column>
              <el-table-column prop="alipayMallName" label="支付宝MallName" width="150">
                <template #default="scope">
                  <el-input v-model="scope.row.alipayMallName"></el-input>
                </template>
              </el-table-column>
              <el-table-column prop="alipayPid" label="项目支付宝PID" v-if="isNeedAlipayPid">
                <template #default="scope">
                  <el-input v-model="scope.row.alipayPid"></el-input>
                </template>
              </el-table-column>
              <el-table-column label="操作" header-align="center" width="100">
                <template #default="scope">
                  <el-button size="small" :icon="Delete" type="danger" plain @click="onRemoveMallInfoItem(scope.$index)">删除</el-button>
                </template>
              </el-table-column>
            </el-table>
            <el-button class="mt-4" :icon="Plus" style="width: 100%" type="primary" plain @click="onAddMallInfoItem">添加</el-button>
          </el-form-item>

          <el-form-item label="口碑商圈MallID">
            <el-col :span="6">
              <el-input v-model="form.aliMallId" />
            </el-col>
          </el-form-item>
          <el-form-item label="口碑商圈MallName">
            {{ form.aliMallName }}
          </el-form-item>
          <el-form-item label="商圈应用的支付宝公钥">
            <el-input type="textarea" v-model="form.alipayPublickKey" rows="6" maxlength="1000" placeholder="商圈应用的支付宝公钥"></el-input>
          </el-form-item>
          <el-form-item label="项目应用的接口内容密钥">
            <el-input type="textarea" v-model="form.authAppEncryptKey" rows="3" maxlength="1000" placeholder="项目应用的接口内容密钥"></el-input>
          </el-form-item>
          <el-form-item label="备注">
            <el-input v-model="form.remark"></el-input>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" plain round :icon="Edit" @click="onSave()">保存</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { ref, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox, ElLoading } from 'element-plus'
import { Plus, Edit, Delete, QuestionFilled } from '@element-plus/icons-vue'
import { get, getMalls, getAllAppTypeModels, save } from '@/api/alipay/app'

const route = useRoute()
const router = useRouter()
const id: any = route.query.id
const form: any = ref({ id: 0, appTypes: [] })
const malls: any = ref([])
const context: any = ref({
  appTypes: [],
  singleAppTypes: [],
  multiAppTypes: [],
})
const isMoreMallMode = computed(() => {
  return context.value.appTypes.filter((t: any) => t.isSupportMoreMall).some((t: any) => form.value.appTypes.includes(t.appType))
})
const isNeedAlipayPid = computed(() => {
  return context.value.appTypes.filter((t: any) => t.needAlipayPid).some((t: any) => form.value.appTypes.includes(t.appType))
})

async function init() {
  initMalls()
  initAppTypes()
  if (id && id > 0) {
    const res: any = await get(id)
    form.value = res.data || { id: 0 }
    form.value.appTypes = form.value.appTypes || []
    if (form.value.mallInfos && form.value.mallInfos.length > 0) {
      form.value.mallId = form.value.mallInfos[0].mallId
      form.value.alipayMallId = form.value.mallInfos[0].alipayMallId
      form.value.alipayMallName = form.value.mallInfos[0].alipayMallName
    }
  }
}
const initMalls = async () => {
  const res: any = await getMalls()
  malls.value = res.data || []
}
const initAppTypes = async () => {
  const res: any = await getAllAppTypeModels()
  context.value.appTypes = res.data || []
  context.value.singleAppTypes = context.value.appTypes.filter((t: any) => t.isSingle)
  context.value.multiAppTypes = context.value.appTypes.filter((t: any) => !t.isSingle)
}
init()

function getMallNameExt(mallId: any) {
  let mallName = malls.value.find((t: any) => t.id == mallId)?.name || ''
  return `[${mallId}]${mallName}`
}

function disabledAppType(appTypeItem: any) {
  // 选中自己不disabled, 集团多项目模式disabled，非集团多项目模式且存在选中且自己支持集团多项目则disabled
  if (form.value.appTypes.includes(appTypeItem.appType)) {
    return false
  }
  return isMoreMallMode.value || (form.value.appTypes.length > 0 && appTypeItem.isSupportMoreMall)
}

async function onAddMallInfoItem() {
  form.value.mallInfos.push({})
}

async function onRemoveMallInfoItem(index: number) {
  form.value.mallInfos.splice(index, 1)
}

async function onSave() {
  const loading = ElLoading.service({ fullscreen: true })
  try {
    if (isMoreMallMode.value && form.value.mallInfos && form.value.mallInfos.some((t: any) => !t.mallId)) {
      ElMessage.error('保存失败，MallID不能为空')
      return
    }
    if (!isMoreMallMode.value && !form.value.mallId) {
      ElMessage.error('保存失败，MallID不能为空')
      return
    }
    if (!isMoreMallMode.value) {
      form.value.mallInfos = [
        { mallId: form.value.mallId, alipayMallId: form.value.alipayMallId, alipayMallName: form.value.alipayMallName, alipayPid: form.value.authPid },
      ]
    }

    const res: any = await save(form.value)
    if (res.bizCode != 1) {
      ElMessage.error('保存失败，详情：' + res.msg)
      return
    }

    ElMessage.success('保存成功')
    setTimeout(() => {
      router.push({
        name: 'alipayApp',
        query: {},
      })
    }, 1000)
  } catch (err) {
    ElMessage.error('保存失败，详情：' + err)
  } finally {
    loading.close()
  }
}
</script>
