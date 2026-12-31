<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-search-box">
        <el-form ref="sform" label-width="170px" size="large" :model="form">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="商场">
                <el-select v-model="form.mallId" style="width: 100%" clearable filterable placeholder="请选择商场">
                  <el-option v-for="item in shop.ShopOptions" :value="item.mallId" :label="`[${item.mallId}] ${item.mallName}`" :key="item.mallId"></el-option>
                </el-select>
              </el-form-item>
            </el-col>

            <el-col :span="8">
              <el-form-item label="账号名称">
                <el-input v-model.trim="form.mailAccount" placeholder="请输入账号名称" clearable> </el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="开通状态">
                <el-select v-model="form.mailAccountStatus" style="width: 100%" clearable placeholder="请选择开通状态">
                  <el-option v-for="item in OpenStatusOptions" :value="item.value" :label="item.name" :key="item.value"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>

          <el-form-item>
            <el-button size="default" :icon="Search" @click="searchHandle" round class="search-btn wd-80">搜索</el-button>
          </el-form-item>
        </el-form>
      </div>

      <div class="mg-operation-box" v-if="checkPermission('EmailAccountManager')">
        <el-button plain size="default" type="primary" @click="addAccountHandle">新增账号</el-button>
      </div>
      <div class="mg-result-box">
        <el-table :data="table.pageData" ref="multipleTable" stripe v-loading="table.listLoading">
          <el-table-column prop="mallId" label="mallID" width="120"> </el-table-column>
          <el-table-column prop="mallName" label="商场名称" width=""></el-table-column>
          <el-table-column prop="mailAccount" label="账号名称" width=""> </el-table-column>
          <el-table-column prop="sendDomain" label="发送域名配置" width=""></el-table-column>
          <el-table-column prop="needCheck" label="是否校验账号" width="180">
            <template v-slot="{ row }">
              <span v-if="row.needCheck">校验</span>
              <span v-else>不校验</span>
            </template>
          </el-table-column>
          <el-table-column prop="qtyAvailable" label="剩余发送条数"></el-table-column>
          <el-table-column prop="mailAccountStatus" label="状态" width="180">
            <template v-slot="{ row }">
              <span v-if="row.umailAccountStatus == 2">禁用</span>
              <span v-else-if="row.mailAccountStatus == 2">冻结</span>
              <span v-else-if="row.mailAccountStatus == 1 && row.umailAccountStatus == 1">正常</span>
            </template>
          </el-table-column>
          <el-table-column prop="mailAccountStatusErrorNote" label="备注" width="180"></el-table-column>

          <el-table-column label="操作" width="220">
            <template v-slot="scope">
              <el-button type="text" size="small" @click="editAccountHandle(scope.row)">编辑</el-button>
              <el-button type="text" size="small" v-if="scope.row.mailAccountStatus == 2" @click="statusHandle(scope.row, 1)">恢复</el-button>
              <el-button type="text" size="small" v-if="scope.row.mailAccountStatus == 1" @click="statusHandle(scope.row, 2)">冻结</el-button>
              <el-button type="text" size="small" @click="accountManageHandle(scope.row)">邮箱账号管理</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <el-pagination
          v-show="table.total > 0"
          :total="table.total"
          v-model:page="table.pageIndex"
          v-model:limit="table.pageSize"
          layout="total, prev, pager, next, jumper"
          @current-change="paginationFunc"
        />
      </div>
    </div>
  </div>
  <el-dialog title="邮箱账号管理" v-model="isShowDialog" width="70%">
    <!-- <el-button plain size="small" type="primary" @click="addEmailAccountHandle" class="mg-b-20">添加账号</el-button> -->
    <div class="email-containter">
      <el-table :data="detail.pageData" ref="multipleTable" stripe>
        <el-table-column prop="id" label="账号id"></el-table-column>
        <el-table-column prop="sendMailbox" label="账号名称">
          <template v-slot="{ row }">
            <span v-if="row.isadd"
              ><el-input v-model="row.sendMailboxE" placeholder="请输入账号名称" maxlength="50" clearable autocomplete="new-password">
                <template v-slot:append>{{ mailBoxCom }}</template>
              </el-input></span
            >
            <span v-else>{{ row.sendMailbox }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="sendMailboxPassword" label="密码">
          <template v-slot="{ row }">
            <span v-if="row.isedit"
              ><el-input v-model="row.sendMailboxPasswordE" placeholder="请输入密码" clearable show-password maxlength="16" autocomplete="new-password">
              </el-input
            ></span>
            <span v-else>{{ row.sendMailboxPassword && row.sendMailboxPassword.replace(/./g, '*') }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="note" label="备注">
          <template v-slot="{ row }">
            <span v-if="row.isedit"><el-input v-model="row.noteE" placeholder="请输入备注" maxlength="200" clearable> </el-input></span>
            <span v-else>{{ row.note }}</span>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="180">
          <template v-slot="scope">
            <span v-if="scope.row.isedit">
              <el-button type="text" size="small" @click="saveAccountHandle(scope)">保存</el-button>
              <el-button type="text" size="small" @click="cancelAccountHandle(scope)">取消</el-button>
            </span>
            <span v-else>
              <el-button type="text" size="small" @click="editEmailAccountHandle(scope.row)">编辑</el-button>
              <el-button type="text" size="small" @click="deleteAccountHandle(scope)">删除</el-button>
            </span>
          </template>
        </el-table-column>
      </el-table>
    </div>
    <div class="mg-add-btn mg-t-10" @click="addEmailAccountHandle">
      <span class="btn-container">
        <el-icon :size="13"><Plus /></el-icon>
        <span class="mg-l-5">添加</span>
      </span>
    </div>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="isShowDialog = false">关闭</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" >
import { defineComponent, onMounted, reactive, ref } from 'vue'
import { useStore, mapGetters } from 'vuex'
import { useRouter, onBeforeRouteLeave } from 'vue-router'
import { Search, Plus } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import { getMallMailAccountList, getMailboxList, mallMailboxBind, mallMailboxDelete, getMailList, updateMallMailAccountStatus } from '@/api/cdp/email'
import { OpenStatusOptions } from '@/utils/common'
export default defineComponent({
  name: 'CdpEmailList',
  components: {
    Plus,
  },
  computed: {
    ...mapGetters(['roles']),
  },
  setup() {
    const store = useStore()
    const router = useRouter()

    let routes = store.getters.routes
    let routes_map = store.getters.routes_map
    let menus = store.getters.menus

    let form = reactive({
      mailAccount: '',
      mallId: '',
      mailAccountStatus: '',
    })

    let table = reactive({
      pageIndex: 1,
      pageSize: 10,
      total: 0,
      pageData: [],
      listLoading: true,
    })

    let mailAccountIdS = ref(0)

    let mailBoxCom = ref('')

    let detail = reactive({
      pageData: [],
    })

    let isShowDialog = ref(false)

    //邮箱账号管理
    let accountManageHandle = async (row: any) => {
      let { id: mailAccountId, sendDomain } = row
      mailAccountIdS.value = mailAccountId
      mailBoxCom.value = `@${sendDomain}`
      let res: any = await getMailboxList({ mailAccountId })
      detail.pageData = res?.d || []
      isShowDialog.value = true
    }

    //编辑
    let editEmailAccountHandle = (row: any) => {
      row.sendMailboxE = row.sendMailbox
      row.sendMailboxPasswordE = row.sendMailboxPassword
      row.noteE = row.note
      row.isedit = true
    }

    //取消
    let cancelAccountHandle = (scope: any) => {
      let { row, $index } = scope

      if (row.isadd) {
        detail.pageData.splice($index, 1)
      } else {
        row.isedit = false
      }
      // if (row.id) {
      //   row.isedit = false
      // } else {
      //   detail.pageData.splice($index, 1)
      // }
    }

    //添加邮箱账号
    let addEmailAccountHandle = () => {
      ;(detail.pageData as any).unshift({
        id: '',
        isadd: true,
        isedit: true,
        mailAccountId: '',
        mailboxIsNew: true,
        note: '',
        sendMailbox: '',
        sendMailboxPassword: '',
        noteE: '',
        sendMailboxE: '',
        sendMailboxPasswordE: '',
      })
    }

    //删除邮箱账号
    let deleteAccountHandle = async (scope: any) => {
      let index = scope.$index
      let { sendMailboxE, sendMailboxPasswordE, noteE, isedit, ...data } = scope.row
      let submitdata = { ...data, mailAccountId: mailAccountIdS.value }
      let res: any = await mallMailboxDelete(submitdata)

      if (res.m && res.d) {
        detail.pageData.splice(index, 1)
        ElMessage.success({
          message: '删除成功',
          offset: 250,
          duration: 1200,
        })
      }
    }

    //保存邮箱账户
    let saveAccountHandle = async (scope: any) => {
      let { row, $index } = scope
      let { sendMailboxE: sendMailbox, sendMailboxPasswordE: sendMailboxPassword, noteE: note, isadd, isedit, ...data } = row

      if (isadd) {
        if (!sendMailbox && !sendMailboxPassword && !note) {
          ElMessage.error({
            message: '请输入账户名称、密码和备注',
            offset: 250,
            duration: 1200,
          })
          return
        }

        if (!sendMailbox) {
          ElMessage.error({
            message: '请输入账号名称',
            offset: 250,
            duration: 1200,
          })
          return
        }
      }

      sendMailbox = isadd ? `${sendMailbox}${mailBoxCom.value}` : sendMailbox

      if (sendMailbox.length < 6) {
        ElMessage.error({
          message: '账号长度最低要大于6个字符',
          offset: 250,
          duration: 1200,
        })
        return
      }

      if (sendMailbox.length > 45) {
        ElMessage.error({
          message: '账号长度不能超过45个字符',
          offset: 250,
          duration: 1200,
        })
        return
      }

      if (!sendMailboxPassword && !note) {
        ElMessage.error({
          message: '请输入密码和备注',
          offset: 250,
          duration: 1200,
        })
        return
      }

      if (!sendMailboxPassword) {
        ElMessage.error({
          message: '请输入密码',
          offset: 250,
          duration: 1200,
        })
        return
      }

      if (sendMailboxPassword.length < 8) {
        ElMessage.error({
          message: '密码长度最低8个字符',
          offset: 250,
          duration: 1200,
        })
        return
      }

      if (!note) {
        ElMessage.error({
          message: '请输入备注',
          offset: 250,
          duration: 1200,
        })
        return
      }

      let submitdata = { ...data, sendMailbox, sendMailboxPassword, note }

      submitdata = isadd ? { ...submitdata, mailAccountId: mailAccountIdS.value } : submitdata

      let res: any = await mallMailboxBind(submitdata)
      if (res.m == 1 && res.d) {
        ElMessage.success({
          message: '保存成功',
          offset: 250,
          duration: 1200,
          onClose: () => {
            row.sendMailboxPassword = sendMailboxPassword
            row.note = note
            row.isedit = false

            if (isadd) {
              row.sendMailbox = sendMailbox
              row.isadd = false
            }
          },
        })
      }
    }

    let shop = reactive({
      ShopOptions: [],
    })

    //添加账号
    let addAccountHandle = () => {
      router.push({
        name: 'CdpAddEmail',
      })
    }

    //编辑账号
    let editAccountHandle = ({ id }: any) => {
      router.push({
        name: 'CdpAddEmail',
        query: { id },
      })
    }

    let getMailListData = async () => {
      let res: any = await getMailList()
      shop.ShopOptions = res?.d || []
    }

    let getList = async () => {
      table.listLoading = true
      let data = { ...form, pageIndex: table.pageIndex, pageSize: table.pageSize }
      let res: any = await getMallMailAccountList(data)
      table.listLoading = false
      table.pageData = res?.d?.list
      table.total = res?.d?.totalCount
    }

    let searchHandle = () => {
      getList()
    }

    let paginationFunc = (cur: number) => {
      table.pageIndex = cur
      getList()
    }

    //1正常，2冻结
    let statusHandle = async (row: any, status: any) => {
      let data = { ...row, mailAccountStatus: status }
      let res: any = await updateMallMailAccountStatus(data)
      if (res.m == 1 && res.d) {
        ElMessage.success({
          message: '操作成功',
          offset: 250,
          duration: 1000,
          onClose: () => {
            getList()
          },
        })
      }
    }

    onMounted(() => {
      getMailListData()
      getList()
    })

    onBeforeRouteLeave((to, from, next) => {
      if (to.name == 'CdpAddEmail' && to.query.id) {
        store.dispatch('app/cacheComponent', [from.name])
      } else {
        store.dispatch('app/cacheComponent', [])
      }
      next()
    })

    return {
      Search,
      mailBoxCom,
      mailAccountIdS,
      form,
      OpenStatusOptions,
      routes,
      routes_map,
      menus,
      table,
      detail,
      isShowDialog,
      shop,
      statusHandle,
      searchHandle,
      accountManageHandle,
      addAccountHandle,
      editAccountHandle,
      cancelAccountHandle,
      saveAccountHandle,
      deleteAccountHandle,
      addEmailAccountHandle,
      editEmailAccountHandle,
      paginationFunc,
    }
  },
})
</script>
<style lang="scss">
.email-containter {
  max-height: 600px;
  overflow-y: auto;
}
</style>
