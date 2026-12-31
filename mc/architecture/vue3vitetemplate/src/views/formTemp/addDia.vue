<template>
  <el-dialog v-model="showProxy" center title="规则内容" width="1100px">
    <el-divider />
    <el-form label-width="120" ref="ruleFormRef" :model="formData" :rules="rules">
      <el-form-item label="规则名称：" prop="Name">
        <el-input :maxlength="15" style="width: 400px" placeholder="请输入规则名称,不超过 15个字" v-model="formData.Name" clearable></el-input>
      </el-form-item>
      <el-form-item label="满赠要求：" prop="Name" requied>
        <template v-if="!isGroupModel">
          <el-space :size="10" v-if="!diaObj.showMore">
            消费金额大于等于<el-input-number
              :precision="0"
              :min="1"
              :max="10000000"
              style="width: 100px"
              controls-position="right"
              v-model="formData.ConsumeMoney"
              placeholder="请输入"
            />元 且 消费笔数大于等于<el-input-number
              :precision="0"
              :min="1"
              :max="10000000"
              style="width: 100px"
              controls-position="right"
              v-model="formData.ConsumeNumber"
              placeholder="请输入"
            />笔
            <el-button @click="diaObj.showMore = true" type="primary" link>更多设置</el-button>
          </el-space>
          <el-space v-else :size="20">
            <el-row>
              <el-col>
                消费金额大于等于<el-input-number
                  :precision="0"
                  :min="1"
                  :max="10000000"
                  style="width: 100px"
                  controls-position="right"
                  v-model="formData.ConsumeMoney"
                  placeholder="请输入"
                />
                &小于等于<el-input-number
                  :precision="0"
                  :min="0"
                  :max="10000000"
                  style="width: 100px"
                  controls-position="right"
                  v-model="formData.ConsumeMoneyMax"
                  placeholder="请输入"
                />元
              </el-col>
              <el-col style="margin-top: 10px">
                消费笔数大于等于<el-input-number
                  :precision="0"
                  :min="1"
                  :max="10000000"
                  style="width: 100px"
                  controls-position="right"
                  v-model="formData.ConsumeNumber"
                  placeholder="请输入"
                />
                &小于等于<el-input-number
                  :precision="0"
                  :min="0"
                  :max="10000"
                  style="width: 100px"
                  controls-position="right"
                  v-model="formData.ConsumeNumberMax"
                  placeholder="请输入"
                />笔
              </el-col>
            </el-row>
          </el-space>
        </template>
        <template v-else>
          <el-space :size="10" v-if="!diaObj.showMore">
            消费金额大于等于<el-input-number
              :precision="0"
              :min="1"
              :max="10000000"
              style="width: 100px"
              controls-position="right"
              v-model="formData.ConsumeMoney"
              placeholder="请输入"
            />元 <el-button @click="diaObj.showMore = true" type="primary" link>更多设置</el-button>
          </el-space>
          <el-space :size="10" v-else>
            消费金额大于等于<el-input-number
              :precision="0"
              :min="1"
              :max="10000000"
              style="width: 100px"
              controls-position="right"
              v-model="formData.ConsumeMoney"
              placeholder="请输入"
            />
            &小于等于<el-input-number
              :precision="0"
              :min="0"
              :max="10000000"
              style="width: 100px"
              controls-position="right"
              v-model="formData.ConsumeMoneyMax"
              placeholder="请输入"
            />元
          </el-space>
        </template>
      </el-form-item>
      <el-form-item label-width="120px">
        <el-text type="info">“大于等于”输入框必填，"小于等于"输入框填0或不填表示不限制 </el-text>
      </el-form-item>
      <el-form-item label="参与名额：">
        <el-space :size="30">
          <el-input-number :precision="0" :min="0" style="width: 200px" controls-position="right" v-model="formData.JoinCount" placeholder="请输入" />
          <div><el-switch v-model="formData.HideJoinCount" /> 隐藏参与名额</div>
        </el-space>
        <el-text type="info">请输入满赠活动的参与名额，如1000，便于控制预算成本；若预算不限，可将此值设为一个较大的数，如100000 </el-text>
      </el-form-item>
      <!-- 集团的不需要 -->
      <el-form-item label="会员限制：" v-if="!isGroupModel">
        <el-checkbox-group v-model="formData.weekListID">
          <el-checkbox v-for="item in weekList" :key="item.value" :value="item.value">
            {{ item.label }}
          </el-checkbox>
        </el-checkbox-group>
      </el-form-item>
      <el-form-item label="扣减积分：">
        <el-switch v-model="formData.IsExtraChance" />
        <el-text type="info" v-if="isGroupModel">开启后，会员在哪个商场参与活动，就在哪个商场进行积分扣减</el-text>
      </el-form-item>
      <el-form-item label-width="150px" v-if="formData.IsExtraChance">
        参与此满赠活动需扣减积分值：
        <el-input-number
          :precision="0"
          :min="0"
          :max="10000000"
          style="width: 200px"
          controls-position="right"
          v-model="formData.SubtractScore"
          placeholder="请输入"
        />
      </el-form-item>
      <el-form-item label="参与活动小票：">
        <el-radio-group v-model="formData.JoinActivityTicket">
          <el-radio :value="1">活动期间小票 </el-radio>
          <el-radio :value="2">当日小票 </el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item label="参与次数限制：">
        <el-select style="width: 400px" v-model="formData.JoinCountLimit">
          <el-option v-for="item in joincountlistObj" :key="item.value" :label="item.label" :value="item.value" />
        </el-select>
        <el-col>
          <el-text v-if="isGroupModel" type="info">参与次数在整个集团满赠活动下通用</el-text>
        </el-col>
        <el-col v-if="formData.JoinCountLimit == 2">
          活动期间，每人每天至多参与
          <el-input-number
            :precision="0"
            :min="1"
            :max="10000000"
            style="width: 200px"
            controls-position="right"
            v-model="formData.JoinLimitCount"
            placeholder="请输入"
          />次
        </el-col>
        <el-col v-if="formData.JoinCountLimit == 3">
          活动期间，每人总共至多参与
          <el-input-number
            :precision="0"
            :min="1"
            :max="10000000"
            style="width: 200px"
            controls-position="right"
            v-model="formData.JoinLimitCount"
            placeholder="请输入"
          />次
        </el-col>
      </el-form-item>

      <el-form-item label="每次领取数量：">
        <el-select style="width: 400px" v-model="formData.ReceiveLimit">
          <el-option v-for="item in receiveObj" :key="item.value" :label="item.label" :value="item.value" />
        </el-select>
        <!-- </el-form-item> -->
        <el-col v-if="formData.ReceiveLimit === 3" style="margin-top: 10px">
          每人每次最多领取<el-input-number
            :precision="0"
            :min="1"
            :max="10000000"
            style="width: 200px"
            controls-position="right"
            v-model="formData.ReceiveLimitCount"
            placeholder="请输入"
          />份
        </el-col>

        <el-col>
          <el-text type="info"
            >当用户选择的消费金额/积分为本规则满赠要求的倍数时，是否支持可以领取多个赠品；无领取数量限制时，用户选中的消费单据每到一个满赠要求的倍数，则消耗一个参与名额
          </el-text>
        </el-col>
      </el-form-item>
      <el-form-item label="权重：">
        <el-input-number :precision="0" :min="0" :max="10000000" style="width: 200px" controls-position="right" v-model="formData.Rank" placeholder="请输入" />
      </el-form-item>
      <el-form-item label="赠送内容：">
        <el-checkbox-group v-model="formData.rewardTypes">
          <div>
            <el-checkbox :value="1"> 积分</el-checkbox>
            <div v-if="formData.rewardTypes.includes(1)">
              积分：
              <el-input-number
                style="width: 200px"
                :min="1"
                :max="10000000"
                v-model="formData.SendScore"
                placeholder="请输入大于0的整数"
                clearable
                controls-position="right"
              />
            </div>
          </div>
          <div v-if="!isGroupModel">
            <el-checkbox :value="2"> 抽奖机会</el-checkbox>
            <template v-if="formData.rewardTypes.includes(2)">
              <div>
                <el-button type="primary" @click="gameIframeRef.showData()">选择抽奖</el-button>
              </div>
              <el-table :data="rewardListObj.games" style="width: 800px; margin-top: 20px">
                <el-table-column label="抽奖类型" prop="lotteryTypeName" width="100"></el-table-column>
                <el-table-column label="抽奖ID" prop="lotteryId" width="80"></el-table-column>
                <el-table-column label="抽奖名称" prop="name" width="150"></el-table-column>
                <el-table-column label="有效期" prop="lotteryStartTime" width="300">
                  <template v-slot="scope">
                    <span>{{ scope.row.eStartTime }}-{{ scope.row.eEndTime }}</span>
                  </template>
                </el-table-column>

                <el-table-column label="抽奖机会" min-width="100">
                  <template v-slot="scope">
                    <el-input-number
                      :min="1"
                      v-model.trim="scope.row.sendCount"
                      clearable
                      style="width: 100px"
                      controls-position="right"
                      placeholder="请输入投放数"
                    />
                  </template>
                </el-table-column>
                <el-table-column label="状态" prop=" state" width="150"></el-table-column>

                <el-table-column label="操作" fixed="right" width="150">
                  <template v-slot="scope">
                    <el-button link type="primary" @click="rewardListObj.games.splice(scope.$index, 1)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </template>
          </div>
          <div>
            <el-checkbox :value="3"> 券</el-checkbox>
            <template v-if="formData.rewardTypes.includes(3)">
              <div>
                <el-button type="primary" @click="couponIframeRef.showData()">选择券</el-button>
              </div>
              <el-table :data="rewardListObj.coupons" style="width: 800px; margin-top: 20px">
                <el-table-column label="券编号" prop="ruleNo" width="120"></el-table-column>
                <el-table-column label="券名称" prop="name" width="100"></el-table-column>
                <el-table-column label="库存" prop="storeCount" width="100"></el-table-column>
                <el-table-column label="可用" prop="storeOverCount" width="100"></el-table-column>
                <el-table-column label="投放数" width="100" prop="pimCount">
                  <template v-slot="scope">
                    <span>{{ scope.row.pimCount }}</span>
                    <el-popover placement="bottom" width="200" trigger="hover">
                      <el-input-number
                        type="number"
                        :min="1"
                        v-model="scope.row.pimCountFix"
                        clearable
                        style="width: 150px"
                        controls-position="right"
                        placeholder="请输入投放数"
                      />
                      <!-- <el-input v-model="scope.row.stockCountFix" size="small" placeholder="请输入"></el-input> -->
                      <div style="text-align: center; margin-top: 10px">
                        <el-radio-group v-model="scope.row.changeUnit">
                          <el-radio :value="1">增加</el-radio>
                          <el-radio :value="2">减少</el-radio>
                        </el-radio-group>
                        <el-button type="primary" size="small" @click="updatecouponItemProps(scope.row, items)">保存</el-button>
                      </div>
                      <template #reference>
                        <el-icon style="margin-left: 6px">
                          <EditPen />
                        </el-icon>
                      </template>
                    </el-popover>
                  </template>
                </el-table-column>
                <el-table-column label="剩余量" prop="putStoreOverCount" width="80"></el-table-column>
                <el-table-column label="发放方" prop="verificationDesc" width="120"></el-table-column>
                <el-table-column label="单次发放数量" min-width="100" prop="sendCount">
                  <template v-slot="scope">
                    <el-input-number
                      :min="0"
                      v-model="scope.row.sendCount"
                      :max="scope.row.pimCount"
                      clearable
                      style="width: 100px"
                      controls-position="right"
                      placeholder="请输入单次发放数"
                    />
                  </template>
                </el-table-column>
                <el-table-column label="操作" fixed="right" width="100">
                  <template v-slot="scope">
                    <el-button link type="primary" @click="rewardListObj.coupons.splice(scope.$index, 1)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </template>
          </div>
        </el-checkbox-group>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button type="primary" @click="sureHandler('sure')">确定</el-button>
      <el-button @click="sureHandler('cancel')">取消</el-button>
    </template>
  </el-dialog>
  <game-iframe ref="gameIframeRef" @confirm="handleSelectGame"></game-iframe>
  <coupon-iframe ref="couponIframeRef" @confirm="handleSelectCoupon"></coupon-iframe>
</template>
<script lang="ts" setup>
import GameIframe from '@/components/GameIframe/index.vue'
import CouponIframe from '@/components/CouponIframe/index.vue'

const gameIframeRef = ref<InstanceType<typeof GameIframe> | null>(null)
const couponIframeRef = ref<InstanceType<typeof GameIframe> | null>(null)
const route = useRoute()
const emit = defineEmits(['update:show', 'update:formdata'])
const props = defineProps({
  show: Boolean,
  formData: Object,
})
const showProxy = useVModel(props, 'show', emit)
const formDataProxy = useVModel(props, 'formdata', emit)
const ruleFormRef = ref<FormInstance>()
const isGroupModel = ref(true)
const diaObj = ref<any>({
  showMore: false,
})
const rewardListObj = ref<any>({
  games: [],
  coupons: [],
})
const formData = ref<any>({
  Name: '',
  ConsumeMoney: 1, //消费金额大于等于
  ConsumeMoneyMax: 0, //消费金额小于等于
  ConsumeNumber: 0, //消费笔数大于等于
  ConsumeNumberMax: 0, //消费笔数小于等于
  JoinCount: 0, //参与名额
  HideJoinCount: false, //隐藏参与名额
  IsSubtractScore: false, //扣减积分
  SubtractScore: 0, //扣减积分值
  JoinActivityTicket: 1, //参与活动小票
  JoinCountLimit: '', //参与次数限制
  JoinLimitCount: 1, //参与次数限制
  ReceiveLimit: '', //每次领取数量：
  ReceiveLimitCount: '', //每次领取数量：
  Rank: 0, //权重
  rewardTypes: [], //赠送内容
  SendScore: 1, //赠送的积分数
})
const weekList = ref([
  { value: 1, label: '周一' },
  { value: 2, label: '周二' },
  { value: 3, label: '周三' },
  { value: 4, label: '周四' },
  { value: 5, label: '周五' },
  { value: 6, label: '周六' },
  { value: 7, label: '周日' },
])

const joincountlistObj = ref<any>([
  { label: '无参与次数限制', value: 1 },
  { label: '每日参与次数限制', value: 2 },
  { label: '活动期间参与次数限制', value: 3 },
])
const receiveObj = ref<any>([
  { label: '无领取数量限制', value: 1 },
  { label: '每人每次只可领一份', value: 2 },
  { label: '每人每次领取数量限制', value: 3 },
])
const rules = reactive<FormRules>({})
const handleSelectGame = (e: any) => {
  let items = rewardListObj.value.games
  const { lotteryID, lotteryName, lotteryType, lotteryTypeName, starTime, endTime, gameUrl } = e
  items = items ? items : []
  if (items?.find((f: any) => f.lotteryId == lotteryID)) {
    return false
  }
  items.push({
    lotteryId: lotteryID,
    name: lotteryName,
    lotteryType: lotteryType,
    lotteryTypeName: lotteryTypeName,
    eStartTime: starTime,
    eEndTime: endTime,
    sendCount: '1',
    gameUrl,
  })
}

const handleSelectCoupon = (couponarry: any) => {
  //多选
  let items = rewardListObj.value.coupons
  couponarry?.returnItem?.forEach((val: any) => {
    //原数组中没包含
    if (!items?.find((f: any) => f.ruleId == val.ID)) {
      const _data = {
        verificationDesc: val.JoinMallList && val.JoinMallList.length ? val.JoinMallList[0].Name : '',
        storeCount: val.StoreCount,
        storeOverCount: val.StoreOverCount,
        ruleId: val.ID,
        name: val.Name,
        ruleNo: val.RuleNo,
        pimCount: '1',
        pimCountFix: '1',
        putStoreOverCount: '1',
        sendCount: '1',
        type: val.Type,
        yxq: val.YXQ,
        changeUnit: 1,
        picmId: val.picmId, //投放ID
        isfirst: true,
      }
      items = items ? items : []
      items.push(_data)
    }
  })
}
const sureHandler = (type: string) => {
  showProxy.value = false

  if (type === 'sure') {
  }
}
</script>
<style lang="scss" scoped></style>
