<template>
  <div>
    <el-form ref="rform" label-width="170px" size="large" :model="formData" :rules="rules">
      <el-alert title="用户协议管理" type="info" :closable="false" class="mg-b-20" />
      <el-form-item label="用户协议内容" prop="isOpenUserAgreement">
        <el-switch v-model="formData.isOpenUserAgreement" size="large" /><br />
        <div class="gray-txt">开启后，在用户注册时展示并让用户确认，也支持在协议变更后让用户确认。</div>
      </el-form-item>
      <el-form-item label="使用集团用户协议" prop="isUseGroupUserAgreement" v-if="type !== 'group'">
        <el-switch v-model="formData.isUseGroupUserAgreement" size="large" /><br />
        <div class="gray-txt">开启后，使用集团设置的用户协议。</div>
      </el-form-item>
      <el-form-item label="">
        <div><span>*</span>用户协议历史版本仅展示商场的用户协议版本</div>
      </el-form-item>
      <el-form-item label="">
        <div>*当前生效中的协议：未设置 <span @click="handleAdd">去设置</span></div>
      </el-form-item>
      <el-form-item label="">
        <el-button type="primary" @click="addActivityHandle">保存</el-button>
      </el-form-item>
    </el-form>
  </div>
  <el-alert title="用户协议历史版本" type="info" :closable="false" class="mg-b-20" />
  <div class="mg-con-box">
    <div class="mg-operation-box dis_flex">
      <el-button plain type="primary" :icon="Download" @click="handleAdd">新增</el-button>
      <el-button plain type="primary" :icon="Plus" @click="handleGotoList">授权记录</el-button>
    </div>
    <div class="mg-result-box">
      <el-table :data="tableData.list" ref="multipleTable" stripe v-loading="tableData.listLoading">
        <el-table-column prop="id" label="编号" width="150"></el-table-column>
        <el-table-column prop="agreementVersionName" label="协议版本名称" width="280"></el-table-column>
        <el-table-column prop="updateTime" label="最后修改" width="360"></el-table-column>
        <el-table-column prop="status" label="状态" width="200"></el-table-column>
        <el-table-column prop="" label="操作" width="120"> <span>查看</span><span>复制</span> </el-table-column>
      </el-table>
    </div>
  </div>
</template>
<script lang="ts">
import { defineComponent, reactive, onMounted, ref, provide, onBeforeMount, onUpdated, toRefs } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useStore } from 'vuex'
import _ from 'lodash'
import { getConfig, getVersionList } from '@/api/project'

export default defineComponent({
  components: {},
  props: ['type'],
  setup(props: any) {
    const store = useStore()
    const route = useRoute()
    const router = useRouter()
    const type = toRefs(props).type

    let formData = reactive({
      isOpenUserAgreement: true,
      isUseGroupUserAgreement: true,
    })
    let tableData = reactive({
      list: [],
      pageIndex: 1,
      pageSize: 10,
      totalCount: 0,
      totalPage: 0,
      listLoading: false,
    })

    let getConfigData = async () => {
      let projectId = 1
      let res: any = await getConfig({ projectId })
      if (res.m == 1) {
        formData = res.d.data
      }
    }
    let getVersionListData = async () => {
      let postData = {
        lastId: 0,
        pageIndex: 1,
        pageSize: 1,
        prePageIndex: 0,
        projectId: 0,
      }
      let res: any = await getVersionList({ ...postData })
      if (res.m == 1) {
        tableData = res.d.data
      }
    }

    let rules = reactive({
      'activityInfoReq.activityName': [{ required: true, message: '请输入营销活动名称', trigger: 'blur' }],
      'activityInfoReq.activityLabel': [{ required: true, message: '请输入标签名称', trigger: 'blur' }],
      'activityInfoReq.activityRuleId': [{ required: true, message: '请选择营销活动规则', trigger: 'blur' }],
      activitytime: [{ required: true, message: '请选择活动有效期', trigger: 'blur' }],
    })

    let handleAdd = () => {
      router.push({
        name: 'userAgreementEdit',
        // query: { mallID: store.getters.mallId },
      })
    }
    let handleGotoList = () => {
      router.push({
        name: 'agreementConfirmList',
        // query: { mallID: store.getters.mallId },
      })
    }
    // getConfigData()
    getVersionListData()

    onBeforeMount(async () => {})

    onUpdated(() => {
      console.log('onUpdated-页面')
    })
    onMounted(async () => {
      console.log('onMounted-页面')
    })

    return {
      handleAdd,
      handleGotoList,
      formData,
      tableData,
      rules,
      type,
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
