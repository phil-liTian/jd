<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <el-form ref="rform" label-width="170px" size="large" :model="formData" :rules="rules">
          <el-form-item label="协议版本名称" prop="agreementVersionName">
            <el-input style="width: 80%" v-model.trim="formData.activityName" placeholder="请输入业态名称" clearable></el-input>
          </el-form-item>
          <el-form-item label="需要强制确认" prop="isForcedConfirmation">
            <el-switch v-model="formData.isForcedConfirmation" size="large" /><br />
            <div class="gray-txt">开启后，在用户注册时展示并让用户确认，也支持在协议变更后让用户确认。</div>
          </el-form-item>
          <!-- <el-form-item label="协议显示模式" prop="versionId">
            <div>自定义2.0</div>
          </el-form-item> -->
          <el-form-item label="">
            <div><el-button type="primary" @click="showSettingDialog" :disabled="isDisabled">添加协议</el-button></div>
          </el-form-item>
          <el-form-item label="">
            <el-table :data="formData.agreementList" ref="multipleTable" stripe>
              <el-table-column prop="id" label="ID" width="100"></el-table-column>
              <el-table-column prop="tipsCopyWriting" label="提示文案" width="150"></el-table-column>
              <el-table-column prop="agreementName" label="协议名称" width="150"></el-table-column>
              <el-table-column prop="isLoginAuth" label="授权后才可登录" width="150"></el-table-column>
              <el-table-column prop="creater" label="操作人" width="150"> </el-table-column>
              <el-table-column prop="createTime" label="操作时间" width="150"> </el-table-column>
              <el-table-column prop="" label="操作" width="130"> 查看 </el-table-column>
            </el-table>
          </el-form-item>
          <el-form-item label="">
            <el-button type="primary" @click="saveConfigData">保存</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
  <el-dialog title="用户协议设置" v-model="isShowDialog" width="60%" :before-close="closeHandle">
    <el-form ref="rform" label-width="170px" size="large" :model="dialogFormData" :rules="rules">
      <el-form-item label="提示文案">
        <div>我已阅读并同意</div>
      </el-form-item>
      <el-form-item label="提示文案修改" prop="tipsCopyWriting">
        <el-input style="width: 80%" v-model.trim="dialogFormData.tipsCopyWriting" clearable></el-input>
      </el-form-item>
      <el-form-item label="是否含有协议内容" prop="isAgreementContent">
        <el-switch v-model="dialogFormData.isAgreementContent" size="large" />
      </el-form-item>
      <el-form-item label="协议名称" prop="agreementName">
        <el-input style="width: 80%" v-model.trim="dialogFormData.agreementName" clearable></el-input>
        <div class="gray-txt">本字段用于用户端显示，例：商场用户协议</div>
      </el-form-item>
      <el-form-item label="协议内容" prop="agreementContent">
        <div>请在下面填入协议的内容。模板内容仅供参考，不宜直接使用，使用前务必根据实际情况修改</div>
        <div class="live-snippet2" style="width: 100%">
          <ckeditor
            :editor="editor"
            v-model="dialogFormData.agreementContent"
            :config="editorConfig"
            @focus="onEditorFocus"
            @input="onEditorInput"
            @ready="onEditorReady"
          ></ckeditor>
        </div>
      </el-form-item>
      <el-form-item label="授权后才可登录" prop="isLoginAuth">
        <el-switch v-model="dialogFormData.isLoginAuth" size="large" />
        <div class="gray-txt">用户需要授权此协议才可以进入应用，未授权用户自动退出登录</div>
      </el-form-item>
      <el-form-item label="是否默认勾选" prop="isDefaultChecked">
        <el-switch v-model="dialogFormData.isDefaultChecked" size="large" /><br />
        <div class="gray-txt">控制登录注册页面，用户协议勾选框是否默认为已勾选状态</div>
      </el-form-item>
    </el-form>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="isShowDialog = false">取 消</el-button>
        <el-button type="primary" @click="handleConfirm" :disabled="isDisabled">确 定</el-button>
      </span>
    </template>
  </el-dialog>
</template>
<script lang="ts">
import { defineComponent, reactive, onMounted, ref, provide, onBeforeMount, onUpdated } from 'vue'
import { useRoute } from 'vue-router'
import { useStore } from 'vuex'
import _ from 'lodash'
import { getVersion, saveConfig } from '@/api/project'
import CKEditor from '@ckeditor/ckeditor5-vue'
import ClassicEditor from '@/components/InEditor/core/ckeditor'
import { formatImgUrl, editorconfig } from '@/utils/index'

export default defineComponent({
  components: {
    ckeditor: CKEditor.component,
  },
  setup() {
    const editor = ClassicEditor
    let editorConfig = reactive(editorconfig)
    let isShowDialog = ref(false)

    const store = useStore()
    const route = useRoute()
    let versionId = route.query.id || ''
    let edit = route.query.isedit || 2
    let isEdit: boolean = edit == 1 ? true : false
    console.log('setup-页面')
    let arr: any[] = []
    let formData = reactive({
      agreementList: arr,
      agreementVersionName: '',
      isForcedConfirmation: true,
      versionId: 2,
    })
    let dialogFormData = reactive({
      agreementContent:
        '用户协议<br/>' +
        '商场所提供的各项服务的所有权和运作权均归上海艾逛信息技术有限公司（以下简称“艾逛”）所有。商场用户使用协议（以下简称“本协议”）系由商场用户与艾逛就商场的各项服务所订立的相关权利义务规范。用户通过访问或使用本应用，即表示接受并同意本协议的所有条件和条款。艾逛作为商场的运营者依据本协议为用户提供服务。不愿接受本协议条款的，不得访问或使用本应用。' +
        '艾逛有权对本协议条款进行修改，修改后的协议一旦公布即有效代替原来的协议。用户可随时查阅最新协议。' +
        '一、服务内容' +
        '1、商场运用自己的系统，通过互联网络等方式为用户提供商户信息、地图信息、消费信息、优惠信息、团购等网络服务。' +
        ' 2、用户必须自行准备如下设备和承担如下开支：' +
        '（1）上网设备，包括并不限于手机或者其他上网终端、调制解调器及其他上网装置；' +
        '（2）上网开支，包括并不限于网络接入费、上网设备租用费、手机流量费等。' +
        '3、用户提供的注册资料，用户同意：' +
        '（1）提供合法、真实、准确、详尽的个人资料；' +
        '（2）如有变动，及时更新用户资料。如果用户提供的注册资料不合法、不真实、不准确、不详尽的，用户需承担因此引起的相应责任及后果，并且艾逛保留终止用户使用商场各项服务的权利。' +
        '二、服务的提供、修改及终止' +
        '1、用户在接受商场各项服务的同时，同意接受商场提供的各类信息服务。用户在此授权艾逛可以向其电子邮件、手机、通信地址等发送商业信息。' +
        '用户有权选择不接受商场提供的各类信息服务，并进入商场相关页面进行更改。' +
        '2、商场保留随时修改或中断服务而不需通知用户的权利。商场有权行使修改或中断服务的权利，不需对用户或任何无直接关系的第三方负责。' +
        '3、用户对本协议的修改有异议，或对商场的服务不满，可以行使如下权利：' +
        '（1）停止使用商场的服务；' +
        '（2）通过客服等渠道告知商场停止对其服务。结束服务后，用户使用商场络服务的权利立即终止。在此情况下，商场没有义务传送任何未处理的信息或未完成的服务给用户或任何无直接关系的第三方。' +
        '三、用户信息的保密' +
        '1、本协议所称之商场用户信息是指符合法律、法规及相关规定，并符合下述范围的信息：' +
        '（1）用户注册商场或申请商场会员卡时，向商场提供的个人信息；' +
        '（2）用户在使用商场服务、参加活动时，商场自动接收并记录的手机客户端数据，包括但不限于IP地址、MAC地址及用户要求取用的网页记录；' +
        '（3）商场从商业伙伴处合法获取的用户个人信息；' +
        '（4）其它商场通过合法途径获取的用户个人信息。' +
        '2、商场承诺：' +
        '非经法定原因或用户事先许可，商场不会向任何第三方透露用户的密码、姓名、手机号码等非公开信息' +
        '3、在下述法定情况下，用户的个人信息将会被部分或全部披露：' +
        '（1）经用户同意向用户本人或其他第三方披露；' +
        '（2）根据法律、法规等相关规定，或行政机构要求，向行政、司法机构或其他法律规定的第三方披露；' +
        '（3）其它商场根据法律、法规等相关规定进行的披露。' +
        '四、用户权利' +
        '1、用户的用户名、密码和安全性',

      agreementName: '',
      createTime: '',
      creater: '',
      id: 0,
      isAgreementContent: true,
      isDefaultChecked: true,
      isLoginAuth: true,
      tipsCopyWriting: '我已阅读并同意',
    })
    let activityImg = ref('')

    let rules = reactive({
      'activityInfoReq.activityName': [{ required: true, message: '请输入营销活动名称', trigger: 'blur' }],
      'activityInfoReq.activityLabel': [{ required: true, message: '请输入标签名称', trigger: 'blur' }],
      'activityInfoReq.activityRuleId': [{ required: true, message: '请选择营销活动规则', trigger: 'blur' }],
      activitytime: [{ required: true, message: '请选择活动有效期', trigger: 'blur' }],
    })
    let getVersionData = async () => {
      let versionId = 1
      let res: any = await getVersion({ versionId })
      if (res.m == 1) {
        formData = res.d.data
      }
    }
    let handleConfirm = () => {
      formData.agreementList.push(dialogFormData)
      isShowDialog.value = false
    }
    let saveConfigData = async () => {
      let res: any = await saveConfig({ ...formData })
      if (res.m == 1) {
        console.log('存储成功')
      }
    }

    onBeforeMount(async () => {})

    onUpdated(() => {
      console.log('onUpdated-页面')
    })
    onMounted(async () => {
      if (versionId) {
        getVersionData()
      }
      console.log('onMounted-页面')
    })
    let showSettingDialog = () => {
      isShowDialog.value = true
    }
    return {
      getVersionData,
      dialogFormData,
      editor,
      editorConfig,
      isShowDialog,
      showSettingDialog,
      versionId,
      isEdit,
      formData,
      rules,
      activityImg,
      handleConfirm,
      saveConfigData,
    }
  },
})
</script>
<style lang="scss" scoped>
.mg-header-text {
  display: flex;
  justify-content: space-between;
  height: 57px;
  line-height: 57px;
  padding: 0px 20px;
  background-color: #eee;
}
.mg-operation-box {
  border: 0;
}
</style>
