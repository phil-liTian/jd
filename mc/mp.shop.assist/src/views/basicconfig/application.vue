<!--应用配置-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>

      <div class="mgsearchtit">
        <el-form-item label="剩余额度：" prop="name" :rules="[{ required: true }]">
          <div>{{ searchForm.remainCreditCount }}<span class="num">抵扣点数</span></div>
          <!-- <el-link type="primary">前往充值</el-link> -->
        </el-form-item>
      </div>

      <div class="mg-search-box">
        <el-form ref="searchFormRef" :model="searchForm" label-width="140px" size="large">
          <el-tabs v-model="activeName" @tab-click="handleClick">
            <el-tab-pane label="消费助手" :name="1"></el-tab-pane>
            <el-tab-pane label="客服助理" :name="2"></el-tab-pane>
          </el-tabs>

          <div class="mg-result-box">
            <el-alert :title="actitle" type="warning" show-icon> </el-alert>
            <div class="formcontent">
              <el-form-item label="对话页顶部标题：" prop="title">
                <div class="disflex" v-if="modify3">
                  <el-text class="mx-1">{{ searchForm.title }}</el-text>
                  <el-icon type="primary" size="20" color="#409EFC" class="marl10">
                    <Edit @click="modify3 = false" />
                  </el-icon>
                </div>
                <div class="disflex" v-else>
                  <el-input v-model="searchForm.title" class="wd-515" maxlength="5" placeholder="请输入对话页顶部标题"></el-input>
                  <div class="disflex btnbox">
                    <el-button type="primary" round @click="savename(4)">保存</el-button>
                    <el-button round @click="modify3 = true">取消</el-button>
                  </div>
                </div>
              </el-form-item>
              <el-form-item label="对话昵称：" prop="displayName">
                <div class="disflex" v-if="modify1">
                  <el-text class="mx-1">{{ searchForm.displayName }}</el-text>
                  <el-icon type="primary" size="20" color="#409EFC" class="marl10">
                    <Edit @click="modify1 = false" />
                  </el-icon>
                </div>
                <div class="disflex" v-else>
                  <el-input v-model="searchForm.displayName" class="wd-515" placeholder="请输入消费助手名称，此名称将在aigc回复中被应用"></el-input>
                  <div class="disflex btnbox">
                    <el-button type="primary" round @click="savename(1)">保存</el-button>
                    <el-button round @click="modify1 = true">取消</el-button>
                  </div>
                </div>
              </el-form-item>
              <el-form-item label="对话风格：" prop="dialogueStyle">
                <el-radio-group v-model="searchForm.dialogueStyle" @change="styleChange">
                  <el-radio :label="1">互动有趣</el-radio>
                  <el-radio :label="2">温暖治愈</el-radio>
                  <el-radio :label="3">专业简洁</el-radio>
                  <el-radio :label="4">热血二次元</el-radio>
                </el-radio-group>
              </el-form-item>
              <el-form-item label="客服logo性别: " prop="dialogueStyle">
                <el-radio-group v-model="searchForm.logoSex" @change="sexChange">
                  <el-radio :label="1">男</el-radio>
                  <el-radio :label="2">女</el-radio>
                </el-radio-group>
              </el-form-item>
              <el-form-item class="el-form-item--custom" label="客服logo: " prop="logo">
                <Upload
                  :setting="{
                    fileList: fileList,
                    size: 10,
                    accept: '.jpg,.png,.jpeg,.JPG,.JPEG,.gif',
                    fileType: 1,
                    listType: 'picture-card',
                    tip: '请上传比例1:1，大小在10M以内的图片，仅支持上传png/jpg/jpeg/gif格式',
                    autoUpload: true,
                    limit: 1,
                  }"
                  @change="handleUploadImg1($event, 'fileList')"
                  v-model="searchForm.logo"
                ></Upload>
                <el-button type="primary" style="margin-top: 15px" @click="resetLogo" plain size="small" class="mr-10">恢复默认</el-button>
              </el-form-item>
              <el-form-item label="页面风格：" prop="pageStyle">
                <span style="color: #666; margin-right: 10px">{{ searchForm.pageStyle ? `模板${{ 1: '一', 2: '二', 3: '三' }[searchForm.pageStyle]}` : '' }}</span>
                <el-button type="primary" @click="showPageStyle = true">去配置</el-button>
                <el-dialog title="界面预览" v-model="showPageStyle" width="600px">
                  <el-tabs v-model="activeCardName" type="card" class="demo-tabs">
                    <el-tab-pane label="模板一" :name="1">
                      <img src="https://i1.mallcoo.cn/sp_mall/7dye8d36-e1c6-459c-b0fb-1dce93419286.jpg" style="width: 360px" />
                    </el-tab-pane>
                    <el-tab-pane label="模板二" :name="2">
                      <img src="https://i1.mallcoo.cn/sp_mall/71yf89d7-aa23-435f-9a54-7d4ccdd8a488.jpg" style="width: 360px" />
                    </el-tab-pane>
                    <el-tab-pane label="模板三" :name="3">
                      <img src="https://i1.mallcoo.cn/sp_mall/72yb88ae-7877-4cb0-ae9f-add222640a4d.jpg" style="width: 360px" />
                    </el-tab-pane>
                  </el-tabs>
                  <template #footer>
                    <span>
                      <el-button @click="showPageStyle = false">关 闭</el-button>
                      <el-button type="primary" @click="savePageStyleHandle">保 存</el-button>
                    </span>
                  </template>
                </el-dialog>
              </el-form-item>
              <el-form-item label="欢迎语：">
                <div class="disflex">
                  <!-- <el-text class="mx-1" v-if="searchForm.welcome?.length">{{ searchForm.welcome[0] }}</el-text> -->
                  <el-icon type="primary" size="20" color="#409EFC" class="marl10">
                    <Edit @click="showWelcomePop" />
                  </el-icon>
                </div>
              </el-form-item>
              <el-form-item label="常见问题：">
                <el-switch v-model="searchForm.openFaq" size="large" @change="commonChange" active-text="" inactive-text="" />
                <el-button v-if="searchForm.openFaq" type="text" @click="gotoQuestionConfig">前往设置</el-button>
              </el-form-item>
              <el-form-item class="el-form-item--custom" label="兜底回复：">
                <el-radio-group v-model="searchForm.errorReplyMode" prop="errorReplyMode" @change="changereply">
                  <el-radio v-for="item in replyoptions" :key="item.id" :label="item.id"
                    >{{ item.name }}<el-icon type="primary" size="20" color="#409EFC" class="textmid" @click="modifyclick" v-if="searchForm.errorReplyMode == 1 && item.id == 1"> <Edit /> </el-icon
                  ></el-radio>
                </el-radio-group>
                <div class="el-form-item--help" v-if="searchForm.errorReplyMode == 0">如消费助手系统异常、无法响应等情况，则使用兜底回复。注意此配置需启用“人工客服”对话技能及配置客服坐席，以免客服无人接待而造成客诉。</div>
                <div class="weladdbox" v-else>
                  <div class="disflex">
                    <el-input
                      class="wd-515"
                      type="textarea"
                      :autosize="{ minRows: 2, maxRows: 3 }"
                      v-model="searchForm.errorReplyText"
                      placeholder="抱歉，暂时无法为您提供服务，您可以咨询客服台客服进行处理"
                      :disabled="searchForm.replyabled"
                    ></el-input>
                    <div class="disflex btnbox" v-if="!searchForm.replyabled">
                      <el-button type="primary" round @click="savename(3)">保存</el-button>
                      <el-button round @click="cancelsave">取消</el-button>
                    </div>
                  </div>
                  <div class="el-form-item--help">如消费助手系统异常、无法响应等情况，则使用兜底回复。</div>
                </div>
              </el-form-item>
              <el-form-item class="el-form-item--custom" label="访问地址：">
                <div class="linkurls disflex">
                  <el-text class="mx-1">{{ searchForm.url }}</el-text>
                  <el-link type="primary" @click="handleCopy(searchForm.url)">复制链接</el-link>
                  <el-link type="primary" @click="showcode">生成二维码</el-link>
                </div>
                <div class="el-form-item--help">链接地址仅在微信环境中生效</div>
              </el-form-item>
              <el-form-item class="el-form-item--custom" label="常用功能：">
                <div class="addbtn"><el-button plain type="primary" @click="addRule('commonFunctionDtoList')">新增</el-button></div>
                <el-table :data="tableData.data" ref="multipleTable" stripe style="width: 1600px; max-width: 100%">
                  <el-table-column label="页面名称" width="180" prop="pageName">
                    <template v-slot="scope">
                      {{ scope.row.pageName }}
                    </template>
                  </el-table-column>
                  <el-table-column label="logo" min-width="100" prop="logo">
                    <template v-slot="scope">
                      <img :src="scope.row.logo" v-if="scope.row.logo" width="50" />
                    </template>
                  </el-table-column>
                  <el-table-column label="交互方式" width="180" prop="interactionName">
                    <template v-slot="scope">
                      {{ scope.row.interactionName }}
                    </template>
                  </el-table-column>
                  <el-table-column label="配置内容" width="300" prop="interactionRefer">
                    <template v-slot="scope">
                      {{ scope.row.sysFunctionResName }}
                    </template>
                  </el-table-column>
                  <el-table-column label="备注" width="300" prop="memo">
                    <template v-slot="scope">
                      {{ scope.row.memo }}
                    </template>
                  </el-table-column>
                  <el-table-column fixed="right" label="操作" min-width="150">
                    <template v-slot="scope">
                      <el-button link type="primary" size="small" @click="editData(scope.$index)">编辑</el-button>
                      <el-button link type="primary" size="small" @click="deleteData(scope.row.id)">删除</el-button>
                    </template>
                  </el-table-column>
                </el-table>
              </el-form-item>
            </div>
          </div>
        </el-form>
      </div>
    </div>

    <!--常用功能弹框-->
    <el-dialog v-model="showModel" title="常用功能" width="800px">
      <el-form ref="formDataRef" :model="formData" :rules="formDataRules" label-width="100px">
        <el-form-item label="标题：" prop="pageName" v-if="curModelAdd === 'commonFunctionDtoList'">
          <el-input v-model="formData.pageName" clearable placeholder="请输入菜单名称，标题不超过64个汉字" :rows="10" style="width: 600px; max-width: 100%" />
        </el-form-item>
        <el-form-item label="icon名称：" prop="name" v-if="curModelAdd === 'welcomeAds'">
          <el-input v-model="formData.name" clearable placeholder="请输入名称，不超过64个汉字" :rows="10" style="width: 600px; max-width: 100%" />
        </el-form-item>
        <el-form-item label="logo：" prop="logo" v-if="curModelAdd === 'commonFunctionDtoList'">
          <Upload
            :setting="{
              fileList: fileListrule,
              size: 2,
              fileType: 1,
              listType: 'picture-card',
              accept: '.jpg,.png,.jpeg,.JPG,.JPEG',
              tip: '请上传比例1:1，大小在2M以内的图片，仅支持上传png/jpg/jpeg格式',
              autoUpload: true,
              limit: 1,
            }"
            @change="handleUploadImg2($event, 'fileList')"
            v-model="formData.logo"
          ></Upload>
        </el-form-item>
        <el-form-item label="logo：" prop="logo" v-if="curModelAdd === 'welcomeAds'">
          <Upload
            :setting="{
              fileList: fileListrule,
              size: 2,
              fileType: 1,
              listType: 'picture-card',
              accept: '.jpg,.png,.jpeg,.JPG,.JPEG',
              tip: '请上传比例1:1，大小在2M以内的图片，仅支持上传png/jpg/jpeg格式',
              autoUpload: true,
              limit: 1,
            }"
            @change="handleUploadImg2($event, 'fileList')"
            v-model="formData.logo"
          ></Upload>
        </el-form-item>
        <template v-if="curModelAdd === 'commonFunctionDtoList'">
          <el-form-item label="交互类型：" prop="interactionType">
            <el-radio-group v-model="formData.interactionType">
              <el-radio v-for="item in optionsTypes" :key="item.id" :label="item.id" @change="handleMsgTypeChange($event)">{{ item.name }}</el-radio>
            </el-radio-group>
          </el-form-item>
          <el-form-item label="打开内容：" prop="" v-if="formData.interactionType == 1">
            <System
              ref="editSysAd"
              :isPianYi="true"
              :sysOption="sysOption"
              :isSelect="false"
              :sysFuncId="formData.sysFunctionResId || ''"
              :sysRes="sysRes"
              :mallID="mallID"
              v-if="showModel"
              @typeHandle="typeHandle"
              tip="请选择跳转地址"
            ></System>
          </el-form-item>
          <el-form-item label="信息添加：" prop="interactionAdd" v-else>
            <el-input v-model="formData.interactionAdd" clearable placeholder="请输入选择后需要展示的信息" :rows="10" style="width: 600px; max-width: 100%" />
          </el-form-item>
        </template>
        <template v-if="curModelAdd === 'welcomeAds'">
          <el-form-item label="打开内容：" prop="">
            <System
              ref="editSysAd"
              :isPianYi="true"
              :sysOption="sysOption"
              :isSelect="false"
              :sysFuncId="formData.sysFunctionResId || ''"
              :sysRes="sysRes"
              :mallID="mallID"
              v-if="showModel"
              @typeHandle="typeHandle"
              tip="请选择跳转地址"
            ></System>
          </el-form-item>
        </template>

        <el-form-item label="备注说明：" prop="memo" v-if="curModelAdd === 'commonFunctionDtoList'">
          <el-input type="textarea" v-model="formData.memo" clearable placeholder="" :rows="4" style="width: 600px; max-width: 100%" />
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button type="primary" plain @click="showModel = !showModel">取消</el-button>
          <el-button type="primary" :disabled="isSubmit" @click="submitForm(formDataRef)">确认</el-button>
        </span>
      </template>
    </el-dialog>

    <!--删除坐席-->
    <el-dialog v-model="deleteModel" title="提示" width="600px">
      <div>是否确认删除?</div>
      <template #footer>
        <div class="dialog-footer">
          <el-button type="primary" plain @click="deleteModel = !deleteModel">取消</el-button>
          <el-button type="primary" @click="handleConfirmDelete">确定</el-button>
        </div>
      </template>
    </el-dialog>

    <!--二维码下载-->
    <el-dialog title="二维码下载" v-model="showcodeModel" width="556px">
      <div class="erCode-box-img">
        <img :src="searchForm.urlcode" v-if="searchForm.urlcode" />
      </div>
      <template #footer>
        <div class="dialog-footer">
          <el-button v-if="loading1" type="primary" loading>下载中</el-button>
          <el-button v-else type="primary" @click="confirmDownload">下载</el-button>
        </div>
      </template>
    </el-dialog>
    <!--欢迎语配置-->
    <el-dialog title="欢迎语配置" v-model="welcomeConfigStatus" width="856px">
      <el-form :model="welcomeForm" ref="welcomeFormRef" label-position="top">
        <el-form-item label="欢迎语" label-position="top">
          <Editor v-model="welcomeForm.content" :propcontent="welcomeForm.content" />
        </el-form-item>
        <el-form-item label="欢迎语广告位" label-position="top">
          <div class="addbtn"><el-button plain type="primary" @click="addRule('welcomeAds')" :disabled="welcomeAds.length >= 4">新增</el-button></div>
          <el-table :data="welcomeAds" stripe style="width: 100%">
            <el-table-column label="icon名称" prop="name"></el-table-column>
            <el-table-column label="logo" prop="logo">
              <template v-slot="scope">
                <img :src="formatImgUrl(scope.row.logo, 200, 200)" v-if="scope.row.logo" width="50" />
              </template>
            </el-table-column>
            <el-table-column label="打开内容" prop="type">
              <template v-slot="scope">
                {{ { 1: '系统功能', 2: '自定义链接', 3: '小程序跳转' }[scope.row.type] }}
              </template>
            </el-table-column>
            <el-table-column label="配置内容" prop="url">
              <template v-slot="scope">
                {{ scope.row.sysFunctionResName }}
              </template>
            </el-table-column>
            <el-table-column label="位置顺序" prop="index">
              <template v-slot="scope">
                {{ scope.row.index }}
              </template>
            </el-table-column>
            <el-table-column fixed="right" label="操作">
              <template v-slot="scope">
                <el-button link type="primary" size="small" @click="editAdsData(scope.$index)">编辑</el-button>
                <el-button link type="primary" size="small" @click="deleteAdsData(scope.$index)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </el-form-item>
      </el-form>
      <template #footer>
        <div class="dialog-footer">
          <el-button @click="welcomeConfigStatus = false">取消</el-button>
          <el-button type="primary" @click="saveWelcomeAds()">保存</el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>
<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { Edit } from '@element-plus/icons-vue'
import Upload from '@/components/Upload/index.vue'
import useClipboard from 'vue-clipboard3'
import { formatImgUrl } from '@/utils/index'
import Editor from './editor.vue'
let logoImageList = ref<{ url: string; logoSex: number; dialogueStyle: number }[]>([
  { url: 'https://i1.mallcoo.cn/sp_mall/70z3b7c3-0f57-4f8c-87d5-a3fb567fcd47.gif', logoSex: 1, dialogueStyle: 1 }, // 互动有趣 男
  { url: 'https://i1.mallcoo.cn/sp_mall/7bz0b349-09fb-4dbb-b3d9-84429bbecc68.gif', logoSex: 2, dialogueStyle: 1 }, // 互动有趣 女
  { url: 'https://i1.mallcoo.cn/sp_mall/74z6b8f5-05aa-4b13-bd9c-f60074a60dbb.gif', logoSex: 1, dialogueStyle: 4 }, // 热血二次元 男
  { url: 'https://i1.mallcoo.cn/sp_mall/71zab3a2-dad6-446f-a86c-0c7d35d61569.gif', logoSex: 2, dialogueStyle: 4 }, // 热血二次元 女
  { url: 'https://i1.mallcoo.cn/sp_mall/70z1b1f9-b7cf-4e23-807c-f0f8e8472076.gif', logoSex: 1, dialogueStyle: 2 }, // 温暖治愈 男
  { url: 'https://i1.mallcoo.cn/sp_mall/71z2b12c-4184-4365-b890-0f5ef4e0d1e2.gif', logoSex: 2, dialogueStyle: 2 }, // 温暖治愈 女
  { url: 'https://i1.mallcoo.cn/sp_mall/79zdbda4-48fb-4e86-bc3d-78edbd44a697.gif', logoSex: 1, dialogueStyle: 3 }, // 专业简洁 男
  { url: 'https://i1.mallcoo.cn/sp_mall/7ez4b78c-422f-4fb5-b9ed-5c05e523e16b.gif', logoSex: 2, dialogueStyle: 3 }, // 专业简洁 女
])
const activeName = ref(1)
const searchFormRef = ref<FormInstance>()
const formDataRef = ref<FormInstance>()
let fileList = ref<UploadUserFile[]>([])
let fileListrule = ref<UploadUserFile[]>([])
const { toClipboard } = useClipboard()
const route = useRoute()
const use_Router = useRouter()
const mallID = ref(route.query.mallID || '0')
const intertype = 1
const searchForm: any = ref({
  displayName: '',
  logo: 'https://i1.mallcoo.cn/sp_mall/70z3b7c3-0f57-4f8c-87d5-a3fb567fcd47.gif',
  welcome: [],
  welcomeAds: [],
  interactionType: 1,
  type: 1,
  urlcode: '',
  errorReplyMode: 0,
  replyabled: true,
  errorReplyText: '',
  title: '',
  dialogueStyle: 1,
  pageStyle: 1,
  logoSex: 1,
})
const sysOption: any = reactive([
  { value: 1, text: '系统功能', show: true },
  { value: 2, text: '自定义链接', show: true },
  { value: 3, text: '小程序跳转', show: true },
])
const sysRes = ref(null)
const editSysAd = ref('')
const typeHandle = (CmsType: any) => {
  formData.value.type = CmsType
}
const getSysData = async (sysFunctionResId: any) => {
  if (!sysFunctionResId) return
  const res1: any = await getSysfunctionResListApi({ resIDList: [sysFunctionResId] })
  if (res1?.length) {
    sysRes.value = res1[0]
  }
}
const saveWelcomeAds = async () => {
  searchForm.value.welcome = [welcomeForm.value.content]
  searchForm.value.welcomeAds = [...welcomeAds.value]
  welcomeConfigStatus.value = false
  saveHandle()
}
const formData = ref({
  pageName: '',
  logo: '',
  logo1: '',
  interactionRefer: '',
  interactionlink: '',
  interactionName: '',
  interactionAdd: '',
  interactionType: 1,
  mallId: '',
  memo: '',
  name: '',
  appId: '',
  index: 0,
  sysFunctionResId: '',
  type: '',
  url: '',
  sysFunctionResName: '',
})
const formDataRules = reactive<FormRules>({
  pageName: [{ required: true, message: '请输入名称', trigger: 'blur' }],
  logo: [{ required: true, message: '请上传logo', trigger: ['change', 'blur'] }],
  interactionRefer: [{ required: true, message: '请输入链接', trigger: 'blur' }],
  interactionType: [{ required: true, message: '请选择交互类型', trigger: 'change' }],
  interactionAdd: [{ required: true, message: '请输入信息添加', trigger: 'blur' }],
  memo: [{ required: true, message: '请输入备注说明', trigger: 'blur' }],
})
const actitle = ref('消费助手为智能AI助手，可为用户提供咨询场内地图导航、信息咨询、优惠推荐等服务')
let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
})
const optionsTypes = [
  { name: '页面跳转', id: 1 },
  { name: '信息录入', id: 2 },
]
const replyoptions = [
  { name: '转人工客服回复', id: 0 },
  { name: '自定义回复', id: 1 },
]
const modify1 = ref(true)
const modify2 = ref(true)
const modify3 = ref(true)
const showModel = ref(false)
const deleteModel = ref(false)
const showcodeModel = ref(false)
const loading1 = ref(false)
const isSubmit = ref(false)
const rowId: any = ref('')
const showPageStyle = ref(false)
const activeCardName = ref(1)

//切换一级tab
const handleClick = (tab: TabsPaneContext, event: Event) => {
  activeName.value = tab.props.name
  actitle.value = activeName.value == 1 ? '消费助手为智能AI助手，可为用户提供咨询场内地图导航、信息咨询、优惠推荐等服务' : '客服助理为商场客服智能AI助手， 可提供咨询场内地图导航、信息咨询、优惠推荐等服务'
  getAssistant()
}

// 获取消费助手或客服助理配置
const getAssistant = async () => {
  const res: any = await getAssistantApi({
    type: activeName.value,
    mallId: mallID.value,
  })
  if (res.bizCode === 1) {
    const result = res?.data ? res.data : {}
    if (result.welcome.length > 0) {
      searchForm.value.welcome = result.welcome
    }
    if (result?.commonFunctionDtoList && result?.commonFunctionDtoList.length > 0) {
      result.commonFunctionDtoListnew = JSON.parse(JSON.stringify(result?.commonFunctionDtoList))
      result?.commonFunctionDtoListnew.forEach((item: any) => {
        item.logo = formatImgUrl(item.logo, 200, 200)
        if (item.interactionType == 1) {
          item.interactionName = '页面跳转'
          item.interactionlink = item.interactionRefer
        } else {
          item.interactionName = '信息录入'
          item.interactionAdd = item.interactionRefer
        }
      })
      Object.assign(tableData, {
        data: result?.commonFunctionDtoListnew,
        totalCount: res.data?.totalCount ? res.data.totalCount : 0,
      })
    }
    searchForm.value = result
    searchForm.value.errorReplyTextold = result.errorReplyText
    // searchForm.value.welcome = result.welcome[0]
    searchForm.value.errorReplyMode = result?.errorReplyMode ? result.errorReplyMode : 0
    searchForm.value.replyabled = true
    if (activeName.value == 1) {
      exchangecode(result.url)
    } else {
      searchForm.value.urlcode = 'https://i1.mallcoo.cn/sp_mall/77p5obb7-f70e-41dd-a746-4f395ae1d2f0.jpg'
    }

    fileList.value = [
      {
        name: '图片',
        url: result.logo.includes('i1.mallcoo.cn') ? result.logo : formatImgUrl(result.logo, 200, 200),
      },
    ]
    delete result.richWelcome
    Object.assign(searchForm.value, result)
  }
}

// 上传图片
const handleUploadImg1 = (e: any, type: string) => {
  if (e.length) {
    fileList.value = e
    searchForm.value.logo = e[0].url
    searchForm.value.logobase = e[0].filePath
    savename()
  } else {
    fileList.value = []
  }
}

const deleteAdsData = (index: number) => {
  welcomeAds.value.splice(index, 1)
}
const cureditAdsDataIndex = ref(-1)
const editAdsData = (index: number) => {
  cureditAdsDataIndex.value = index
  curModelAdd.value = 'welcomeAds'
  showModel.value = true
  Object.assign(formData.value, welcomeAds.value[index])
  if (welcomeAds.value[index].sysFunctionResId) getSysData(welcomeAds.value[index].sysFunctionResId)

  fileListrule.value = [
    {
      name: '图片',
      url: formatImgUrl(formData.value.logo, 200, 200),
    },
  ]
}

const handleUploadImg2 = (e: any, type: string) => {
  if (curModelAdd.value == 'welcomeAds') {
    fileListrule.value = e
    formData.value.logo = e?.length ? e[0].filePath : ''
    return
  }
  if (e.length) {
    fileListrule.value = e
    formData.value.logo = e[0].filePath
    formData.value.logo1 = e[0].filePath
    formDataRules.logo = e[0].filePath
  } else {
    fileListrule.value = []
    formData.value.logo = ''
    formDataRef.value?.validateField('logo')
  }
}

//复制链接
const handleCopy = async (url: string) => {
  try {
    await toClipboard(url)
    ElMessage.success(`复制成功！`)
  } catch (e: any) {
    ElMessage.warning('您的浏览器不支持复制：', e)
  }
}

// 显示二维码
const showcode = () => {
  showcodeModel.value = true
}

//下载二维码
const confirmDownload = () => {
  searchForm.value.typename = searchForm.value.type == 1 ? '消费助手' : '客服助理'
  getDownload(searchForm.value.urlcode, `${mallID.value}-${searchForm.value.displayName}-${searchForm.value.typename}`)
}

// 下载二维码
const getDownload = (url: string, fileName: string) => {
  const xhr = new XMLHttpRequest()
  xhr.open('GET', url, true)
  xhr.responseType = 'blob'
  xhr.onload = function () {
    if (this.status === 200) {
      var blob = this.response
      if (navigator.msSaveBlob == null) {
        var a = document.createElement('a')
        a.download = fileName
        a.href = URL.createObjectURL(blob)
        document.body.appendChild(a)
        a.click()
        URL.revokeObjectURL(a.href)
        document.body.removeChild(a)
      } else {
        navigator.msSaveBlob(blob, fileName)
      }
    }
    setTimeout(() => {
      loading1.value = false
    }, 500)
  }
  xhr.onerror = function () {
    loading1.value = false
    ElMessage.error('下载失败')
  }
  xhr.send()
}

const exchangecode = async (url) => {
  const res: any = await changecode({
    url: url,
    mallId: mallID.value,
  })
  if (res.bizCode === 1) {
    let aurl = res.data.url
    searchForm.value.urlcode = `https://${window.config.mdomain}/a/home/service/CreateQrCode?code=${encodeURIComponent(aurl)}&w=300&h=300`
    console.log('searchForm.urlcode', searchForm.value.urlcode)
  }
}

const handleMsgTypeChange = (e: any) => {
  formData.value.interactionType = e
}

//修改名称
const savename = async (name: number) => {
  let postData = {}
  if (name == 1) {
    //名称
    searchForm.value.displayName = searchForm.value.displayName == '' ? '消费助手' : searchForm.value.displayName
  } else if (name == 2) {
    //欢迎语
    searchForm.value.welcome = searchForm.value.welcome == '' ? '欢迎光临，我是您的专属消费助手，很高兴为您服务！' : searchForm.value.welcome
  } else if (name == 4) {
    //标题
    searchForm.value.title = searchForm.value.title == '' ? '消费助手' : searchForm.value.title
  } else {
    //兜底回复
    searchForm.value.errorReplyText = searchForm.value.errorReplyText == '' ? '抱歉，暂时无法为您提供服务，您可以咨询客服台客服进行处理' : searchForm.value.errorReplyText
  }

  if (searchForm.value.logobase) {
    postData = Object.assign({}, searchForm.value, { logo: searchForm.value.logobase })
  } else {
    postData = searchForm.value
  }

  const res: any = await AssistantaddOrUpdateApi(postData)
  if (res.bizCode === 1) {
    ElMessage({
      message: '操作成功',
      type: 'success',
    })
    welcomeConfigStatus.value = false
    getAssistant()
  } else {
    ElMessage({
      message: res?.msg,
      type: 'error',
    })
  }

  modify1.value = true
  modify2.value = true
  modify3.value = true
  searchForm.value.replyabled = false
}
let commonChange = (val: any) => {
  searchForm.value.openFaq = val
  savename()
}

//切换radio
const changereply = async () => {
  if (searchForm.value.errorReplyMode == 1) {
    // searchForm.value
    if (searchForm.value.errorReplyText == '') {
      return
    }
  }
  const res: any = await AssistantaddOrUpdateApi(searchForm.value)
  if (res.bizCode === 1) {
    ElMessage({
      message: '操作成功',
      type: 'success',
    })
    getAssistant()
  } else {
    ElMessage({
      message: res?.msg,
      type: 'error',
    })
  }
}
let sexChange = (val: any) => {
  console.log('val', val, searchForm.value.dialogueStyle)
  logoImageList.value.forEach((item: any) => {
    if (item.logoSex == val && item.dialogueStyle == searchForm.value.dialogueStyle) {
      searchForm.value.logo = item.url
      fileList.value = [
        {
          name: '图片',
          url: item.url,
        },
      ]
      console.log(`<img src="${item.url}" />`)
    }
  })
  saveHandle()
}
let styleChange = (val: any) => {
  console.log('val', val, searchForm.value.logoSex)
  logoImageList.value.forEach((item: any) => {
    if (item.dialogueStyle == val && item.logoSex == searchForm.value.logoSex) {
      searchForm.value.logo = item.url
      fileList.value = [
        {
          name: '图片',
          url: item.url,
        },
      ]
      console.log(`<img src="${item.url}" />`)
    }
  })
  saveHandle()
}
const resetLogo = () => {
  logoImageList.value.forEach((item: any) => {
    if (item.dialogueStyle == searchForm.value.dialogueStyle && item.logoSex == searchForm.value.logoSex) {
      searchForm.value.logo = item.url
      fileList.value = [
        {
          name: '图片',
          url: item.url,
        },
      ]
      console.log(`<img src="${item.url}" />`)
    }
  })
  saveHandle()
}
const saveHandle = async (needRefresh: boolean = false) => {
  const res: any = await AssistantaddOrUpdateApi(searchForm.value)
  if (res.bizCode === 1) {
    ElMessage({
      message: '操作成功',
      type: 'success',
    })
    needRefresh && getAssistant()
  } else {
    ElMessage({
      message: res?.msg,
      type: 'error',
    })
  }
}

const savePageStyleHandle = async () => {
  searchForm.value.pageStyle = activeCardName.value
  showPageStyle.value = false
  saveHandle()
}

// 新增常规
const curModelAdd = ref('')
const addRule = (t: any) => {
  formData.value = {
    pageName: '',
    logo: '',
    logo1: '',
    interactionRefer: '',
    interactionlink: '',
    interactionName: '',
    interactionAdd: '',
    interactionType: 1,
    mallId: '',
    memo: '',
    name: '',
    appId: '',
    index: 0,
    sysFunctionResId: '',
    type: '',
    url: '',
    sysFunctionResName: '',
  }
  fileListrule.value = []
  sysRes.value = ''
  curModelAdd.value = t
  showModel.value = true
}

const editSysValidate = async (type: any) => {
  const formEL: any = type
  return new Promise((resolve) => {
    formEL?.getRefForm().validate((valid, fields) => {
      if (valid) {
        let data = formEL.getData()
        return resolve(data)
      } else {
        return resolve('')
      }
    })
  })
}
// 确定
const submitForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate(async (valid, fields) => {
    if (valid) {
      if (!formData.value.logo) return
      if (formData.value.interactionType == 1) {
        const d: any = await editSysValidate(editSysAd.value)
        if (curModelAdd.value === 'commonFunctionDtoList' && formData.value.interactionType == 1 && !d) {
          return
        }
        if (curModelAdd.value === 'welcomeAds' && !d) {
          return
        }
        if (d) {
          switch (d.CmsType) {
            case 1:
              formData.value.sysFunctionResName = d.ResDesc
              break
            case 2:
              formData.value.sysFunctionResName = d.Url
              break
            case 3:
              formData.value.sysFunctionResName = `小程序AppID[${d.Miniprogram.AppID}]`
              break

            default:
              break
          }
          const sys_res: any = await updateSysfunctionResApi({
            updateList: [
              {
                MallID: mallID.value,
                ...d,
              },
            ],
          })
          if (sys_res) {
            let [sysFuncId] = sys_res
            formData.value.sysFunctionResId = sysFuncId
          }
        }
      } else {
        formData.value.sysFunctionResName = formData.value.interactionAdd || ''
      }

      if (curModelAdd.value === 'commonFunctionDtoList') {
        submitFormData()
      }
      if (curModelAdd.value === 'welcomeAds') {
        submitWelcomeAds()
      }
    } else {
      console.log('error submit!', fields)
    }
  })
}
const submitWelcomeAds = () => {
  const { logo, name, sysFunctionResId, type, sysFunctionResName } = formData.value
  if (cureditAdsDataIndex.value > -1) {
    welcomeAds.value[cureditAdsDataIndex.value] = {
      logo,
      name,
      sysFunctionResId,
      type,
      sysFunctionResName,
    }
  } else {
    welcomeAds.value.push({
      logo,
      name,
      sysFunctionResId,
      type,
      sysFunctionResName,
    })
  }

  showModel.value = false
  cureditAdsDataIndex.value = -1
}
// 提交新增常用功能
const submitFormData = async () => {
  if (isSubmit.value) return
  isSubmit.value = true
  try {
    let posterData = {
      ...formData.value,
      mallId: mallID.value,
      assistantId: searchForm.value.id,
      logo: formData.value.logo1,
      interactionRefer: formData.value.interactionType == 1 ? formData.value.interactionlink : formData.value.interactionAdd,
    }
    const res: any = await saveCommonFunctionApi(posterData)
    if (res.bizCode === 1) {
      showModel.value = false
      ElMessage({
        message: '保存成功',
        type: 'success',
      })
      getAssistant()
    } else {
      ElMessage({
        message: res?.msg,
        type: 'error',
      })
    }
  } catch (e) {}

  isSubmit.value = false
}

const resetForm = (formEl: any) => {
  if (!formEl) return
  formEl.resetFields()
}

//编辑
const editData = (idx: any) => {
  curModelAdd.value = 'commonFunctionDtoList'
  showModel.value = true
  let list = searchForm.value.commonFunctionDtoListnew
  formData.value = list[idx]
  Object.assign(formData.value, list[idx])
  if (list[idx].sysFunctionResId) getSysData(list[idx].sysFunctionResId)
  fileListrule.value = [
    {
      name: '图片',
      url: formData.value.logo,
    },
  ]
}

//点击删除
const deleteData = async (id: any) => {
  rowId.value = id
  deleteModel.value = true
}

//确认删除
const handleConfirmDelete = async () => {
  const res: any = await deleteCommonFunctionApi({
    id: rowId.value,
  })
  if (res.bizCode === 1) {
    ElMessage.success('删除成功！')
    deleteModel.value = false
    getAssistant()
  }
}

//返回上一页
const goBack = () => {
  use_Router.go(-1)
}

//编辑自定义回复
const modifyclick = () => {
  searchForm.value.replyabled = false
}

//取消编辑
const cancelsave = () => {
  searchForm.value.replyabled = true
  searchForm.value.errorReplyText = searchForm.value.errorReplyTextold
}
// 欢迎语配置弹窗
let numArray = ref(['一', '二', '三', '四', '五'])
let welcomeConfigStatus = ref(false)
let welcomeForm = ref({
  list: [
    {
      type: 1,
      text: '欢迎光临，我是您的专属消费助手，很高兴为您服务！!',
      fileUrl: '',
    },
  ],
  content: '',
})
const welcomeAds: any = ref([])
let welcomeFormRef = ref<FormInstance>()
let deleteWelcomeIndex = (index: number) => {
  welcomeForm.value.list.splice(index, 1)
}
let addWelcome = () => {
  welcomeForm.value.list.push({
    type: 1,
    text: '欢迎光临，我是您的专属消费助手，很高兴为您服务！!',
    fileUrl: '',
  })
}
// 打开编辑弹窗
let showWelcomePop = () => {
  welcomeForm.value.content = searchForm.value.welcome?.length ? searchForm.value.welcome[0] : ''
  welcomeAds.value = searchForm.value.welcomeAds
  welcomeConfigStatus.value = true
}
let handleUploadWelcomeImg = ($event: Array<any>, index: number) => {
  if ($event.length > 0) {
    welcomeForm.value.list[index].fileUrl = $event[0].url
  } else {
    welcomeForm.value.list[index].fileUrl = ''
  }
  console.log($event, index)
}
// 常见问题
let questionData = ref(false)
let gotoQuestionConfig = () => {
  use_Router.push({
    name: 'commonProblems',
    query: {
      mallID: mallID.value,
    },
  })
}
onMounted(() => {
  getAssistant()
})
</script>
<style lang="scss" scoped>
.mart10 {
  margin-top: 10px;
}
.mr-10 {
  margin-right: 10px;
}
.delete_btn {
  margin-left: 50px;
}

.upload_main {
  width: 100%;
  margin-bottom: 10px;
}

.mgsearchtit {
  display: flex;
  align-items: center;
  margin: 40px 0 0 40px;

  .num {
    font-weight: bold;
    margin: 0 10px;
  }
}

.formcontent {
  margin-top: 20px;
}

.btnbox {
  margin-left: 10px;
}

.disflex {
  display: flex;
  align-items: center;
}

.linkurls .el-link {
  margin-left: 20px;
}

.linktips {
  color: #666;
  margin: -20px 0 0 90px;
  font-size: 14px;
}

.addbtn {
  margin-bottom: 20px;
}

.addboxbtn {
  color: #409eff;
  font-size: 30px;
  margin: 0 20px;
  cursor: pointer;
  width: 20px;
  height: 20px;
  text-align: center;
  line-height: 20px;
}

.marl10 {
  margin-left: 10px;
}

.erCode-box-img {
  text-align: center;

  img {
    width: 400px;
    height: 400px;
  }
}

.weladdbox {
  display: flex;
  justify-content: center;
  flex-direction: column;
}

.welcombox {
  .weitem {
    display: flex;
    align-items: center;
    margin-top: 20px;
  }
}

.textmid {
  margin-left: 10px;
  vertical-align: middle;
}
</style>
