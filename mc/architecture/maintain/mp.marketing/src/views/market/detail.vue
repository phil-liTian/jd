<template>
  <div class="app-container">
    <div class="mg-box">
      <PageHead :name="pageTitle" />
      <div class="mg-con-box">
        <el-form ref="rform" label-width="170px" size="large" :model="form" :rules="rules">
          <div class="market-title">基本信息</div>
          <el-form-item label="营销活动名称" prop="activityInfoReq.activityName">
            <el-input
              v-model="form.activityInfoReq.activityName"
              placeholder="请输入营销活动名称"
              :disabled="isEdit"
              clearable
              class="wd-400"
              maxlength="20"
            ></el-input>
            <span class="mg-l-15 tip-text">限20个字</span>
          </el-form-item>
          <el-form-item label="标签名称" prop="activityInfoReq.activityLabel">
            <el-input
              v-model="form.activityInfoReq.activityLabel"
              placeholder="请输入营销活动名称"
              :disabled="isEdit"
              clearable
              class="wd-400"
              maxlength="5"
            ></el-input>
            <span class="mg-l-15 tip-text">限5个字</span>
          </el-form-item>
          <el-form-item class="block_item" label="活动有效期" :prop="form.activityInfoReq.activityPeriodType == 1 ? 'activitytime1' : 'activitytime'">
            <div style="display: flex;">
              <el-date-picker
                v-model="form.activitytime"
                :disabled="isEdit"
                type="datetimerange"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                range-separator="至"
                @change="timeHandle"
                class="wd-400"
                value-format="YYYY-MM-DD HH:mm:ss"
              ></el-date-picker>
              <el-checkbox
                v-model="form.activityInfoReq.activityPeriodType"
                label="长期有效"
                @change="periodHandle"
                :disabled="isEdit"
                class="mg-l-15"
                :true-label="1"
                :false-label="2"
              ></el-checkbox>
            </div>
            <div class="tips">友情提示：请注意团购生效和失效时间在活动有效期内</div>
          </el-form-item>
          <el-form-item label="营销活动规则" prop="activityInfoReq.activityRuleId">
            <el-select
              v-model="form.activityInfoReq.activityRuleId"
              :disabled="isEdit || pageTitle == '编辑活动'"
              clearable
              placeholder="请选择营销活动规则"
              class="wd-400"
              @change="ruleChangeHandle"
              @clear="ruleClearHandle"
            >
              <el-option v-for="item in activityoptions" :value="item.activityRuleId" :label="item.activityRuleName" :key="item.activityRuleId"></el-option>
            </el-select>
          </el-form-item>
          <div class="market-title">活动规则配置</div>
        </el-form>
        <!-- <keep-alive>
          <component :is="form.activityInfoReq.activityRuleId == 3 ? 'EquityCenter' : 'PerGroup'"></component>
        </keep-alive> -->

        <template v-if="form.activityInfoReq.activityRuleId && form.activityInfoReq.activityRuleId === mSysfunction.activityRuleId">
          <EquityCenter :activityGoodsReq="emform.activityGoodsReq" :baseConfigInfoId="emform.baseConfigInfoId" :activityRuleDesc="emform.activityRuleDesc" />
        </template>

        <template v-if="form.activityInfoReq.activityRuleId && form.activityInfoReq.activityRuleId === mSysfunction.gLimitedRuleId">
          <GLimit :quotaGoodReqs="gliform.quotaGoodReqs" :quotaInfoDetailReq="gliform.quotaInfoDetailReq" />
        </template>

        <template v-if="form.activityInfoReq.activityRuleId && form.activityInfoReq.activityRuleId === mSysfunction.pGroupActivityRuleId">
          <PerGroup
            :cycleGoodReqs="perform.cycleGoodReqs"
            :cycleInfoDetailReq="perform.cycleInfoDetailReq"
            :cycleDayTimeReq="perform.cycleDayTimeReq"
            v-if="form.activityInfoReq.activityRuleId === mSysfunction.pGroupActivityRuleId"
          />
        </template>
      </div>
    </div>
  </div>
</template>
<script lang="ts">
import { defineComponent, reactive, onMounted, ref, provide, onBeforeMount, onUpdated } from 'vue'
import { useRoute } from 'vue-router'
import { useStore } from 'vuex'
import _ from 'lodash'
import { getActivityRules, getActivityInfoDetailDto, getCycleActivityInfoDetailDto, getQuotaActivityInfoDetailDto } from '@/api/market'
import { mSysfunction } from '@/utils/tuan'
import { formatImgUrl } from '@/utils/index'
import PageHead from '@/components/PageHead/index.vue'
import EquityCenter from './components/equitycenter.vue'
import PerGroup from './components/pergroup.vue'
import GLimit from './components/glimit.vue'
interface tarray {
  [index: number]: number
}
export default defineComponent({
  components: {
    PageHead,
    EquityCenter,
    PerGroup,
    GLimit,
  },
  setup() {
    const store = useStore()
    const route = useRoute()
    let activityid = route.query.id || ''
    let edit = route.query.isedit || 2
    let pageTitle = activityid ? '编辑活动' : '新增活动'
    let isEdit: boolean = edit == 1 ? true : false

    let form = reactive({
      activityInfoReq: {
        activityName: '',
        activityLabel: '',
        activityRuleId: activityid ? '' : 1,
        activityRuleName: activityid ? '' : '全局限量购',
        // activityRuleId: activityid ? '' : 2,
        // activityRuleName: activityid ? '' : '周期性团购',
        activityStartTime: '',
        activityEndTime: '',
        activityPeriodType: 2,
        activityImg: '',
        businessType: 1,
        mallId: store.getters.mallId,
      },
      activitytime: [],
    })

    let activityImg = ref('')

    let emform = reactive({ activityGoodsReq: '', baseConfigInfoId: '', activityRuleDesc: '' })
    let perform = reactive({
      cycleGoodReqs: '',
      cycleInfoDetailReq: '',
      cycleDayTimeReq: '',
    })

    let gliform = reactive({
      quotaGoodReqs: '',
      quotaInfoDetailReq: {},
    })

    let rules = reactive({
      'activityInfoReq.activityName': [{ required: true, message: '请输入营销活动名称', trigger: 'blur' }],
      'activityInfoReq.activityLabel': [{ required: true, message: '请输入标签名称', trigger: 'blur' }],
      'activityInfoReq.activityRuleId': [{ required: true, message: '请选择营销活动规则', trigger: 'blur' }],
      activitytime: [{ required: true, message: '请选择活动有效期', trigger: 'blur' }],
    })

    let activityoptions = ref([])

    let getActivity = async () => {
      let res: any = await getActivityRules()
      if (res.m == 1) {
        activityoptions.value = res.d
      }
    }

    let timeHandle = (val: tarray) => {
      if (val) {
        let [activityStartTime, activityEndTime] = form.activitytime
        form.activityInfoReq.activityStartTime = activityStartTime
        form.activityInfoReq.activityEndTime = activityEndTime
      } else {
        form.activityInfoReq.activityStartTime = ''
        form.activityInfoReq.activityEndTime = ''
      }
    }

    let ruleChangeHandle = (val: number) => {
      let o: any = activityoptions.value.find((item: any) => item.activityRuleId == val)
      let name = o.activityRuleName
      form.activityInfoReq.activityRuleName = name
    }

    let ruleClearHandle = () => {
      form.activityInfoReq.activityRuleName = ''
    }

    let rowStyleHandle = (scope: any) => {
      let { isDelete } = scope.row
      if (isDelete == 1) {
        return 'isDelete-row'
      }
      return ''
    }

    let periodHandle = () => {
      form.activitytime = []
      form.activityInfoReq.activityStartTime = ''
      form.activityInfoReq.activityEndTime = ''
      ;(rform as any).value.clearValidate('activitytime1')
    }

    let rform = ref(null)

    provide('rform', rform)
    provide('form', form)

    let initBaseInfo = (activityInfoRes: any) => {
      let activityStartTime: string = activityInfoRes.activityStartTime
      let activityEndTime: string = activityInfoRes.activityEndTime
      let activitytime: string[] = [activityStartTime, activityEndTime]

      form.activityInfoReq = activityInfoRes
      ;(form as any).activitytime = activitytime
      activityImg.value = formatImgUrl(activityInfoRes.activityImg, 200, 200)
    }

    let getEquityCenterInfo = async () => {
      if (!activityid) {
        return
      }
      let mallId = store.getters.mallId
      let data = { activityId: activityid, mallId }
      let res: any = await getActivityInfoDetailDto(data)
      let d = res.d || {}

      if (res.m == 1) {
        let activityInfoRes = d.activityInfoRes

        initBaseInfo(activityInfoRes)

        let baseConfigInfoId = activityInfoRes?.discountActivityInfo?.baseConfigInfoId
        let activityGoodsRes = d.activityGoodsRes

        emform.activityGoodsReq = activityGoodsRes
      
        emform.baseConfigInfoId = baseConfigInfoId
        emform.activityRuleDesc = activityInfoRes.activityRuleDesc
      }
    }

    let getPerGroupInfo = async () => {
      if (!activityid) {
        return
      }
      let mallId = store.getters.mallId
      let data = { activityId: activityid, mallId }
      let res: any = await getCycleActivityInfoDetailDto(data)
      let d = res.d || {}

      if (res.m == 1) {
        let { activityInfoRes, ...o } = d
        initBaseInfo(activityInfoRes)

        perform.cycleDayTimeReq = o.cycleDayTimeRes
        perform.cycleInfoDetailReq = o.cycleInfoDetailRes

        perform.cycleGoodReqs = o.cycleGoodReqs
      }
    }

    let getGlimitedInfo = async () => {
      if (!activityid) {
        return
      }
      let mallId = store.getters.mallId
      let data = { activityId: activityid, mallId }
      let res: any = await getQuotaActivityInfoDetailDto(data)
      let d = res.d || {}

      if (res.m == 1) {
        let { activityInfoRes, ...o } = d
        initBaseInfo(activityInfoRes)

        gliform.quotaInfoDetailReq = o.quotaInfoDetailRes

        gliform.quotaGoodReqs = o.quotaGoodRes
      }
    }

    let getActivityDetail = () => {
      let { ruleid } = route.query
      let rid = Number(ruleid)
      switch (rid) {
        //权益中心购
        case mSysfunction.activityRuleId:
          getEquityCenterInfo()
          break
        //周期性团购
        case mSysfunction.pGroupActivityRuleId:
          getPerGroupInfo()
          break
        //全量限购
        case mSysfunction.gLimitedRuleId:
          getGlimitedInfo()
          break
      }
    }
    getActivity()
    getActivityDetail()

    return {
      activityid,
      isEdit,
      pageTitle,
      form,
      activityoptions,
      timeHandle,
      ruleChangeHandle,
      ruleClearHandle,
      rules,
      rform,
      emform,
      perform,
      gliform,
      activityImg,
      rowStyleHandle,
      periodHandle,
      mSysfunction,
    }
  },
})
</script>
<style lang="scss" scoped>
:deep(.isDelete-row) {
  display: none;
}
.tip-text {
  color: #606266;
}
.market-title {
  padding: 20px;
  font-size: 16px;
  color: #303133;
  line-height: 18px;
}

:deep(.activity-uploader) {
  line-height: normal;
  .el-upload {
    border: 1px dashed #d9d9d9;
    border-radius: 6px;
    cursor: pointer;
    position: relative;
    overflow: hidden;
    &:hover {
      border-color: #409eff;
    }
    .activity-uploader-icon {
      font-size: 28px;
      color: #8c939d;
      width: 282px;
      height: 120px;
      line-height: 120px;
      text-align: center;
    }
  }
  .avatar {
    width: 282px;
    height: 120px;
    display: block;
  }
}
.block_item {
  :deep .el-form-item__content {
    display: block;
    .tips {
      line-height: 16px;
      font-size: 12px;
      color: #f56c6c;
    }
  }
}
</style>
