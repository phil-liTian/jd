<template>
  <div class="app-container">
    <div class="mg-box">
      <PageHead :name="pageTitle" />
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="rform" label-width="170px" size="large" :model="form" :rules="rules" :status-icon="false">
            <el-form-item label="所属商场" prop="data.mallId" v-if="!id">
              <el-select v-model="form.data.mallId" placeholder="请选择所属商场" @change="selectMallHandle" class="wd-400" filterable>
                <el-option v-for="item in shop.ShopOptions" :value="item.mallId" :label="`[${item.mallId}] ${item.mallName}`" :key="item.mallId"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="所属商场" prop="data.mallId" v-else>
              <el-input v-model="form.data.mallName" placeholder="请输入账号" clearable class="wd-400" :disabled="isEdit"></el-input>
            </el-form-item>
            <el-form-item label="账号" prop="data.mailAccount">
              <el-input v-model="form.data.mailAccount" placeholder="请输入账号" clearable class="wd-400" autocomplete="new-password" maxlength="20" style="display: inline-block; margin-right: 10px;"></el-input>
              <el-checkbox v-model="form.data.accountAsSendUser" style="display: inline-block;color:#ccc; vertical-align: middle;">作为发送用户</el-checkbox>
            </el-form-item>
            <el-form-item label="密码" prop="data.mailAccountPassword">
              <el-input
                v-model="form.data.mailAccountPassword"
                placeholder="请输入密码"
                clearable
                class="wd-400"
                autocomplete="new-password"
                show-password
                maxlength="30"
              ></el-input>
            </el-form-item>
            <el-form-item label="发送域名配置" prop="data.sendDomain">
              <el-input v-model="form.data.sendDomain" placeholder="请输入发送域名配置" clearable class="wd-400"></el-input>
            </el-form-item>
            <el-form-item label="是否校验账号">
              <el-switch v-model="form.data.needCheck" />
            </el-form-item>
            <el-form-item v-if="!form.data.needCheck" label="邮箱发送Host">
              <el-input v-model="form.data.mailHost" placeholder="请输入邮箱发送Host" clearable class="wd-400"></el-input>
            </el-form-item>
            <el-form-item v-if="!form.data.needCheck" label="邮箱发送端口">
              <el-input v-model="form.data.mailPort" placeholder="请输入邮箱发送端口" clearable class="wd-400"></el-input>
            </el-form-item>
            <el-form-item v-if="!form.data.needCheck" label="使用ssl加密">
              <el-switch v-model="form.data.useSsl" />
            </el-form-item>
             <el-form-item v-if="!form.data.needCheck" label="使用tls加密">
              <el-switch v-model="form.data.useTls" />
            </el-form-item>
            <el-form-item class="mg-t-30">
              <el-button type="primary" @click="saveHandle">保存</el-button>
              <el-button plain @click="router.go(-1)">取消</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>
<script lang="ts">
import { defineComponent, onMounted, reactive, ref } from 'vue'
import { useStore } from 'vuex'
import { useRoute, useRouter, LocationQueryValue } from 'vue-router'
import { ElMessage } from 'element-plus'
import { mallMailAccountDomainBind, getMailAccountDetail, getNoBindMailList } from '@/api/cdp/email'
import PageHead from '@/components/PageHead/index.vue'

export default defineComponent({
  name: 'CdpAddEmail',
  components: {
    PageHead,
  },
  setup() {
    const store = useStore()
    const route = useRoute()
    const router = useRouter()

    let id: LocationQueryValue | LocationQueryValue[] = route.query.id
    let pageTitle = id ? '编辑账号' : '新增账号'
    let isEdit: boolean = id ? true : false

    let form = reactive({
      data: {
        id: '',
        mallId: '',
        mallName: '',
        mailAccount: '',
        mailAccountPassword: '',
        sendDomain: '',
        needCheck:true,
        mailHost:"",
        mailPort:"",
        useSsl:false,
        useTls:false,
        accountAsSendUser:false
      },
    })

    let shop = reactive({
      ShopOptions: [],
    })

    let rules = reactive({
      'data.mallId': [{ required: true, message: '请选择所属商场', trigger: 'change' }],
      'data.mailAccount': [{ required: true, message: '请输入账号', trigger: 'blur' }],
      'data.mailAccountPassword': [{ required: true, message: '请输入账号密码', trigger: 'blur' }],
      'data.sendDomain': [{ required: true, message: '请输入发送域名配置', trigger: 'blur' }],
    })

    let rform = ref(null)

    let selectMallHandle = () => {
      let { mallId } = form.data
      let mall: any = shop.ShopOptions.find((item: any) => item.mallId == mallId)
      form.data.mallName = mall.mallName
    }

    let getMailList = async () => {
      let res: any = await getNoBindMailList()
      shop.ShopOptions = res?.d || []
    }

    let getDetail = async () => {
      if (!id) {
        return
      }
      let data = { id }
      let res: any = await getMailAccountDetail(data)

      if (res.m == 1 && res.d) {
        form.data = res.d
      }
    }
    onMounted(() => {
      getMailList()
      getDetail()
    })

    let saveHandle = () => {
      ;(rform as any).value.validate(async (valid: boolean) => {
        if (!valid) {
          return
        }
        let res: any = await mallMailAccountDomainBind(form.data)
        if (res.m == 1 && res.d) {
          ElMessage.success({
            message: '保存成功',
            offset: 250,
            duration: 1200,
            onClose: () => {
              router.push({
                name: 'CdpEmailList',
              })
            },
          })
        }
      })
    }

    return {
      router,
      rform,
      id,
      isEdit,
      pageTitle,
      form,
      rules,
      shop,
      selectMallHandle,
      saveHandle,
    }
  },
})
</script>
<style lang="scss" scoped>
</style>
