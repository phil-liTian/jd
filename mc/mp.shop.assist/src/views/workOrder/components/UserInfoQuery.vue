<template>
  <div class="user-info-query">
    <div class="userhd">
      会员客服台
      <el-button type="primary" :icon="Plus" class="marl10" @click="handleAddMember">新增会员</el-button>
    </div>
    
    <el-form label-width="200px" label-position="left" class="search-form">
      <div class="search-content">
        <div class="search-left">
          <!-- 用户会员查询 -->
          <el-form-item label="用户会员查询：">
            <div class="search-group">
              <el-select v-model="searchForm.memberSearchType" class="w-150" placeholder="请选择">
                <el-option label="手机号" :value="1"></el-option>
                <el-option label="会员卡号" :value="2"></el-option>
                <el-option label="用户ID" :value="3"></el-option>
                <el-option label="外部编号" :value="4"></el-option>
                <el-option label="动态会员卡号" :value="5"></el-option>
              </el-select>
              <el-input
                v-model="searchForm.memberSearchKey"
                class="w-320 ml-10"
                :placeholder="getPlaceholder(searchForm.memberSearchType)"
                clearable
                @keyup.enter="handleSearch('member')"
              />
              <el-button
                :loading="searching"
                style="margin-left: 10px"
                type="primary"
                :icon="Search"
                @click="handleSearch('member')"
                plain
              >查询</el-button>
            </div>
          </el-form-item>

          <!-- 平台ID查询会员 -->
          <el-form-item label="平台ID查询会员：">
            <div class="search-group">
              <el-select v-model="searchForm.platformSearchType" class="w-150" placeholder="请选择">
                <el-option label="公众openId" :value="1"></el-option>
                <el-option label="小程序openId" :value="2"></el-option>
                <el-option label="支付宝UID" :value="3"></el-option>
                <el-option label="抖音openId" :value="4"></el-option>
              </el-select>
              <el-input
                v-model="searchForm.platformSearchKey"
                class="w-320 ml-10"
                :placeholder="getPlaceholder(searchForm.platformSearchType + 10)"
                clearable
                @keyup.enter="handleSearch('platform')"
              />
              <el-button
                :loading="searching"
                style="margin-left: 10px"
                type="primary"
                :icon="Search"
                @click="handleSearch('platform')"
                plain
              >查询</el-button>
            </div>
          </el-form-item>

          <!-- 注销日志查询 -->
          <el-form-item label="注销日志查询：">
            <div class="search-group">
              <el-select v-model="searchForm.logoutSearchType" class="w-150" placeholder="请选择">
                <el-option label="用户" :value="1"></el-option>
                <el-option label="会员" :value="2"></el-option>
              </el-select>
              <el-input
                v-model="searchForm.logoutSearchKey"
                class="w-320 ml-10"
                :placeholder="getPlaceholder(searchForm.logoutSearchType + 20)"
                clearable
                @keyup.enter="handleSearch('logout')"
              />
              <el-button
                :loading="searching"
                style="margin-left: 10px"
                type="primary"
                :icon="Search"
                @click="handleSearch('logout')"
                plain
              >查询</el-button>
            </div>
          </el-form-item>
        </div>

        <div class="clear-button">
          <el-button
            type="default"
            @click="clearSearch"
            plain
            size="large"
          >清除</el-button>
        </div>
      </div>
    </el-form>

    <!-- 查询结果展示 -->
    <template v-if="searched && userInfoData">
      <!--用户基本信息-->
      <div class="user-info">
        <div class="formtit">用户基本信息</div>
        <div class="formresult">
          <div class="formresult-item item1">
            <template v-if="userInfoData.User">
              <div class="fbar">
                <!-- 使用计算属性处理头像 URL -->
                <img :src="userAvatarUrl" class="avatar" />
                <el-button type="info" size="small" v-if="userInfoData?.User?.Status==0">冻结</el-button> 
                <el-button type="success" size="small" v-if="userInfoData?.User?.Status==1">正常</el-button> 
              </div>
              <div class="fbar">
                <div class="flabel">用户ID:</div>
                <div class="fvalue">{{ userInfoData?.User?.ID || '-' }}</div>
              </div>
              <div class="fbar">
                <div class="flabel">用户昵称:</div>
                <div class="fvalue">{{ userInfoData?.User?.NickName || '-' }}</div>
              </div>
              <div class="fbar">
                <div class="flabel">手机号:</div>
                <div class="fvalue">{{ userInfoData?.User?.Mobile || '-' }}</div>
              </div>
              <div class="fbar">
                <div class="flabel">来源系统:</div>
                <div class="fvalue">{{ dataSourceText }}</div>
              </div>
              <div class="fbar">
                <div class="flabel">注册项目:</div>
                <div class="fvalue">{{ userInfoData?.User?.MallID || '-' }}</div>
              </div>
              <div class="fbar">
                <div class="flabel">注册日期:</div>
                <div class="fvalue">{{ userInfoData?.User?.CreateTime || '-' }}</div>
              </div>
            </template>
            <template v-else>暂无数据</template>
          </div>
          <div class="formresult-item item2">
            <div class="ftit">会员标签</div>
            <template v-if="userInfoData?.ViewableTagList && userInfoData?.ViewableTagList.length > 0">
              <el-button type="primary" size="small" plain v-for="(item,index) in userInfoData.ViewableTagList" :key="index">{{item}}</el-button>
            </template>
            <template v-else>暂无标签</template>
          </div>
          <div class="formresult-item item3">
            <div class="ftit">
              用户资料
              <el-button
                v-if="userInfoData?.MSDUserInfoViewModelList?.length > 6"
                type="primary"
                link
                @click="isUserInfoExpanded = !isUserInfoExpanded"
              >
                {{ isUserInfoExpanded ? '收起' : '展开' }}
              </el-button>
            </div>
            <div v-if="userInfoData?.MSDUserInfoViewModelList && userInfoData.MSDUserInfoViewModelList.length > 0">
              <div
                class="fbar"
                v-for="(item, index) in displayedUserInfo"
                :key="index"
              >
                <div class="formresult-label">{{ item.Key }}:</div>
                <div class="formresult-value">{{ item.Value || '-' }}</div>
              </div>
            </div>
            <div v-else>暂无用户资料</div>
          </div>
        </div>
      </div>

      <!--操作台-->
      <div class="operatebox">
        <div class="formtit">操作台</div>
        <div class="operateresult">
          <div class="oitem">
            <el-button
              v-for="(text, key) in operateMap"
              :key="key"
              :type="userInfoData?.OperateList?.includes(Number(key)) ? 'primary' : 'info'"
              :plain="!userInfoData?.OperateList?.includes(Number(key))"
              size="small"
              :disabled="!userInfoData?.OperateList?.includes(Number(key)) ||
                        (['5','6','7','8','9'].includes(key) && !userInfoData?.MallCard)"
              @click="handleOperateClick(Number(key))"
            >
              {{ text }}
            </el-button>
          </div>
          <div class="oitem">
            <!-- 标准跳转按钮 -->
            <el-button
              v-for="(text, key) in jumpMap"
              :key="key"
              :type="userInfoData?.JumpList?.includes(Number(key)) ? 'primary' : 'info'"
              :plain="!userInfoData?.JumpList?.includes(Number(key))"
              :disabled="!userInfoData?.JumpList?.includes(Number(key))"
              size="small"
              @click="handleStandardJump(Number(key))"
            >
              {{ text }}
            </el-button>
            <!-- 自定义跳转按钮 -->
            <el-button
              v-for="item in userInfoData?.CustomJumpList"
              :key="item.Name"
              type="primary"
              size="small"
              @click="handleCustomJump(item)"
            >
              {{ item.Name }}
            </el-button>
          </div>
        </div>
      </div>

      <!--会员行为记录-->
      <div class="useractbox">
        <div class="formtit">会员行为记录</div>
        <div class="actbox">
          <el-tabs v-model="activeBehaviorTab">
            <el-tab-pane label="基础信息" name="basic">
              <div class="behavior-content">
                <div class="bcontent" v-if="userInfoData?.MallCard">
                  <div class="bitem">
                    <div class="blabel">会员等级：</div>
                    <div class="bvalue">{{ userInfoData?.MallCard?.CardTitle || '-'}}</div>
                  </div>
                  <div class="bitem">
                    <div class="blabel">开卡时间：</div>
                    <div class="bvalue">{{ userInfoData?.MallCard?.ApplyTime || '-'}}</div>
                  </div>
                  <div class="bitem">
                    <div class="blabel">当前积分：</div>
                    <div class="bvalue">{{ userInfoData?.MallCard?.Bonus || '0'}}</div>
                  </div>
                  <div class="bitem">
                    <div class="blabel">绑定时间：</div>
                    <div class="bvalue">{{ userInfoData?.MallCard?.ApplyTime || '-'}}</div>
                  </div>
                  <div class="bitem">
                    <div class="blabel">会员卡号：</div>
                    <div class="bvalue">{{ userInfoData?.MallCard?.CardNo || '-'}}</div>
                  </div>
                  <div class="bitem">
                    <div class="blabel">激活时间：</div>
                    <div class="bvalue">{{ userInfoData?.MallCard?.BISyncTime || '-'}}</div>
                  </div>
                  <div class="bitem">
                    <div class="blabel">外部编号：</div>
                    <div class="bvalue">{{ userInfoData?.MallCard?.RefID || '-'}}</div>
                  </div>
                  <div class="bitem">
                    <div class="blabel">最后修改：</div>
                    <div class="bvalue">{{ userInfoData?.MallCard?.UpdateTime || '-'}}</div>
                  </div>
                  <div class="bitem">
                    <div class="blabel">开卡项目：</div>
                    <div class="bvalue">{{ userInfoData?.User?.MallName || '-'}}</div>
                  </div>
                  <div class="bitem">
                    <div class="blabel">会员状态：</div>
                    <div class="bvalue">
                      <el-button type="info" size="small" v-if="userInfoData?.MallCard?.Status==0">冻结</el-button> 
                      <el-button type="success" size="small" v-if="userInfoData?.MallCard?.Status==1">正常</el-button> 
                    </div>
                  </div>
                </div>
                <template v-else>
                  <div class="marb20">会员信息：<el-text type="danger" size="large">未开卡</el-text></div>
                </template>
                <el-tabs
                  v-model="activeName"
                  type="card"
                  class="demo-tabs"
                  @tab-click="handleTabClick"
                >
                  <el-tab-pane label="手机号变更记录" name="first">
                    <el-table :data="phoneChangeRecords" stripe style="width: 80%">
                      <el-table-column prop="NewMobile" label="变更后手机号" align="center"/>
                      <el-table-column prop="OldMobile" label="变更前手机号" align="center"/>
                      <el-table-column prop="CreateTime" label="变更时间" align="center"/>
                      <el-table-column prop="Updator" label="操作人" align="center"/>
                    </el-table>
                  </el-tab-pane>
                  <el-tab-pane label="用户冻结解冻记录" name="second">
                    <el-table :data="userFreezeRecords" stripe style="width: 80%">
                      <el-table-column prop="UpdateStatus" label="冻结/解冻" align="center">
                        <template v-slot="scope">{{scope.row.UpdateStatus==1?'解冻':'冻结'}}</template>
                      </el-table-column>
                      <el-table-column prop="CreateTime" label="操作时间" align="center"/>
                      <el-table-column prop="Remark" label="操作备注" align="center"/>
                      <el-table-column prop="Updator" label="操作人" align="center"/>
                    </el-table>
                  </el-tab-pane>
                  <el-tab-pane label="会员冻结解冻记录" name="third">
                    <el-table :data="memberFreezeRecords" stripe style="width: 80%">
                      <el-table-column prop="UpdateStatus" label="冻结/解冻" align="center">
                        <template v-slot="scope">{{scope.row.UpdateStatus==1?'解冻':'冻结'}}</template>
                      </el-table-column>
                      <el-table-column prop="CreateTime" label="操作时间" align="center"/>
                      <el-table-column prop="Remark" label="操作备注" align="center"/>
                      <el-table-column prop="Updator" label="操作人" align="center"/>
                    </el-table>
                  </el-tab-pane>
                  <el-tab-pane label="平台账号绑定信息" name="fourth">
                    <template v-if="accountsRecords.UserSNSInfo">
                      <h3>微信公众号</h3>
                      <div>
                        <div class="bar">openid：{{accountsRecords.UserSNSInfo.OauthID}}</div>
                        <div class="bar">绑定时间：{{accountsRecords.UserSNSInfo.CreateTime}}</div>
                      </div>
                    </template>
                    <template v-if="accountsRecords.WXOpenidAndMimiList">
                      <h3>微信小程序</h3>
                      <div v-for="(item, index) in accountsRecords.WXOpenidAndMimiList" :key="index">
                        <div class="bar">miniopenid：{{item.MiniOpenID}}</div>
                        <div class="bar">绑定时间：{{item.CreateTime}}</div>
                      </div>
                    </template>
                  </el-tab-pane>
                  <el-tab-pane label="用户资料修改记录" name="fifth">
                    <el-table :data="userInfoChangeRecords" stripe style="width: 80%">
                      <el-table-column prop="CreateTime" label="变更时间" align="center"/>
                      <el-table-column prop="ModifySourceDesc" label="变更来源" align="center"/>
                      <el-table-column prop="Creater" label="操作人" align="center"/>
                      <el-table-column prop="operation" label="操作" align="center">
                        <template #default="{ row }">
                          <el-link type="primary" @click="handleShowChangeDetail(row)">变更明细</el-link>
                        </template>
                      </el-table-column>
                    </el-table>
                  </el-tab-pane>
                </el-tabs>
              </div>
            </el-tab-pane>
            <el-tab-pane label="会员卡信息" name="card">
              <div class="behavior-content">
                <div class="marb20">
                  <div v-if="cardupdata.MallCardUpConditionTitle">升级进度：<span ref="highlightedText" v-html="cardupdata.MallCardUpConditionTitle"></span></div>
                  <div v-if="cardupdata.MallCardDeConditionTitle">保/降级进度：<span ref="highlightedText" v-html="cardupdata.MallCardDeConditionTitle"></span></div>
                </div>
                <h4>等级变更记录</h4>
                <el-table 
                  :data="searched ? cardInfoRecords : []" 
                  stripe 
                  style="width: 90%"
                >
                  <el-table-column prop="CardNo" label="会员卡号" align="center"/>
                  <el-table-column label="等级变更类型" align="center">
                    <template #default="{ row }">
                      <el-tag :type="row.GradeChangeType === 1 ? 'info' : 'warning'" effect="plain">
                        {{ mapGradeChangeType(row.GradeChangeType) }}
                      </el-tag>
                    </template>
                  </el-table-column>
                  <el-table-column prop="TitleBefore" label="变更前等级" align="center">
                    <template #default="{ row }">
                      {{row.BeforeLevel}}-{{row.TitleBefore}}({{row.CardTypeBeforeID}})
                    </template>
                  </el-table-column>
                  <el-table-column prop="TitleAfter" label="变更后等级" align="center">
                    <template #default="{ row }">
                      {{row.AfterLevel}}-{{row.TitleAfter}}({{row.CardTypeAfterID}})
                    </template>
                  </el-table-column>
                  <el-table-column prop="CreateTime" label="升降时间" align="center"/>
                  <el-table-column label="升降类型" align="center">
                    <template #default="{ row }">
                      <el-tag :type="row.GradeType === 0 ? 'success' : row.GradeType === 1 ? 'danger' : 'info'">
                        {{ mapGradeType(row.GradeType) }}
                      </el-tag>
                    </template>
                  </el-table-column>
                  <el-table-column prop="Remark" label="备注" align="center" show-overflow-tooltip/>
                </el-table>
              </div>
            </el-tab-pane>
            <el-tab-pane label="积分信息" name="points">
              <div class="behavior-content">
                <el-tabs
                  v-model="pointsTabName"
                  type="card"
                  class="demo-tabs"
                  @tab-click="handlePointsTabClick"
                >
                  <el-tab-pane label="积分变更记录" name="change">
                    <div>
                      <el-table v-if="searched" :data="pointsChangeRecords" stripe style="width: 80%">
                        <el-table-column prop="MallName" label="商场名称" align="center"/>
                        <el-table-column prop="BonusTime" label="积分变更时间" align="center"/>
                        <el-table-column prop="BonusType" label="积分类型" align="center"/>
                        <el-table-column prop="Desc" label="备注" align="center"/>
                        <el-table-column prop="Bonus" label="变动值" align="center"/>
                      </el-table>
                      <div v-if="pointsHasMore" class="taC mart10">
                        <el-button type="primary" link @click="handleLoadMorePoints">点击加载更多</el-button>
                      </div>
                    </div>
                  </el-tab-pane>
                  <el-tab-pane label="预清零积分" name="exchange">
                    <el-table v-if="searched && pointsExpireRecords" :data="pointsExpireRecords" stripe style="width: 80%">
                      <el-table-column prop="Bonus" label="积分值" align="center"/>
                      <el-table-column prop="ClearTime" label="计划清零时间" align="center"/>
                    </el-table>
                  </el-tab-pane>
                  <el-tab-pane label="消费积分记录" name="consume">
                    <el-table v-if="searched" :data="pointsConsumeRecords.List" stripe style="width: 80%">			
                      <el-table-column label="会员等级" align="center">
                        <template #default="{ row }">
                          {{ getMemberLevelTitle(row.CardTypeID, pointsConsumeRecords.MCCList) }}
                        </template>
                      </el-table-column>
                      <el-table-column prop="TradeSerialNo" label="交易流水号" align="center"/>
                      <el-table-column prop="CommercialTypeName" label="业态" align="center"/>
                      <el-table-column prop="ShopName" label="商户" align="center"/>
                      <el-table-column prop="DeviceID" label="Pos机号" align="center"/>
                      <el-table-column prop="TradeTime" label="消费时间" align="center"/>
                      <el-table-column label="积分渠道" align="center">
                        <template #default="{ row }">
                          {{ getConsBonusOriginText(row.ConsBonusOrigin) }}
                        </template>
                      </el-table-column>
                      <el-table-column prop="Amount" label="消费金额" align="center"/>
                      <el-table-column prop="consumeList" label="订单总金额" align="center"/>
                      <el-table-column prop="Bonus" label="获得积分" align="center"/>
                      <el-table-column prop="ReturnAmount" label="剩余可退金额" align="center"/>
                      <el-table-column prop="ReturnBonus" label="剩余可退积分" align="center"/>
                      <el-table-column prop="Desc" label="备注" align="center"/>
                      <el-table-column label="积分状态" align="center">
                        <template #default="{ row }">
                          <el-tag :type="getAuditStatusType(row.AuditStatus)">
                            {{ getAuditStatusText(row.AuditStatus) }}
                          </el-tag>
                        </template>
                      </el-table-column>
                    </el-table>
                  </el-tab-pane>
                </el-tabs>
              </div>
            </el-tab-pane>
          </el-tabs>
        </div>
      </div>
    </template>
    <template v-else>
      <el-empty 
        :image-size="120"
        description="未查询到相关用户信息"
      >
      </el-empty>
    </template>
  </div>

  <OperateDialog
    v-model:visible="dialogVisible"
    :title="dialogTitle"
    :warning-text="dialogWarningText"
    @confirm="handleDialogConfirm"
  />

  <PhoneChangeDialog
    v-model:visible="phoneChangeVisible"
    :user-info-data="userInfoData"
    :mall-i-d="mallID"
    @success="handlePhoneChangeSuccess"
  />

  <MemberLevelDialog
    v-model:visible="memberLevelVisible"
    :mall-i-d="mallID"
    :member-info="{
      userid: userInfoData?.MallCard?.ID,
      CardNo: userInfoData?.MallCard?.CardNo,
      Mobile: userInfoData?.User?.Mobile,
      Bonus: userInfoData?.MallCard?.Bonus,
      ApplyTime: userInfoData?.MallCard?.ApplyTime,
      CardTypeID:userInfoData?.MallCard?.CardTypeID,
    }"
    @success="handleSearch('member')"
  />

  <PointsAdjustDialog
    v-model:visible="pointsAdjustVisible"
    :member-info="{
      CardNo: userInfoData?.MallCard?.CardNo,
      Bonus: userInfoData?.MallCard?.Bonus,
      Updator: userInfoData?.MallCard?.Updator,
      userid: userInfoData?.User?.ID,
    }"
    @success="handleSearch('member')"
  />

  <UserInfoChangeDetailDialog
    v-model:visible="changeDetailVisible"
    :member-info="{
      userid: userInfoData?.User?.ID,
      historyId:currentHistoryId
    }"
  />
</template>

<script setup lang="ts">
import { ref, reactive, computed, watch } from 'vue'

// 积分记录相关的类型定义
interface PointsRecord {
  MallName: string;
  BonusTime: string;
  BonusType: string;
  Desc: string;
  Bonus: number;
}

interface TableSearchOptions {
  showLoading?: boolean;
  pageIndex?: number;
  pageSize?: number;
}
import { ElMessage } from 'element-plus'
import { DoLoginOffMallCardApi } from '@/api/assist'
import OperateDialog from './OperateDialog.vue'
import PhoneChangeDialog from './PhoneChangeDialog.vue'
import MemberLevelDialog from './MemberLevelDialog.vue'
import PointsAdjustDialog from './PointsAdjustDialog.vue'
import UserInfoChangeDetailDialog from './UserInfoChangeDetailDialog.vue'

// 显示变更明细弹框
const handleShowChangeDetail = (row: any) => {
  currentHistoryId.value = row.ID
  changeDetailVisible.value = true
}

// 会员等级调整弹框
const memberLevelVisible = ref(false)
// 积分调整弹框
const pointsAdjustVisible = ref(false)
const changeDetailVisible = ref(false)
const currentHistoryId = ref('')

// 手机号修改弹框
const phoneChangeVisible = ref(false)

defineOptions({
  name: 'UserInfoQuery'
})

interface MCCItem {
  ID: string;
  Title: string;
  CardLevel?: string;
}

interface PointsConsumeRecord {
  MemberLevel: string;
  TransactionNo: string;
  BusinessType: string;
  MerchantName: string;
  PosNo: string;
  ConsumeTime: string;
  PointsChannel: string;
  ConsumeAmount: number;
  OrderAmount: number;
  Points: number;
  RefundableAmount: number;
  RefundablePoints: number;
  Remark: string;
  Status: number;
  CardTypeID: string;
}

interface ConsumeRecordsData {
  List: PointsConsumeRecord[];
  MCCList: MCCItem[];
  ExpiredBounsDetails?: any[];
}

// 弹框控制
const dialogVisible = ref(false)
const dialogTitle = ref('')
const dialogWarningText = ref('')
const currentOperateType = ref(0)
import type { PropType } from 'vue'

interface UserDetail {
  ID: string;
  NickName?: string;
  Mobile?: string;
  DataSource?: string;
  MallID?: string;
  CreateTime?: string;
  Status?: number;
  Avatar?: string;
}

interface UserInfo {
  User?: UserDetail;
  ViewableTagList?: string[];
  MSDUserInfoViewModelList?: Array<{
    Key: string;
    Value: string;
  }>;
  OperateList?: number[];
  JumpList?: number[];
  CustomJumpList?: Array<{
    Name: string;
    Url: string;
    FieldList?: string[];
  }>;
}

const props = defineProps<{
  userInfoData: any;  // 修改为 any 类型以匹配父组件传递的数据
  activeTabName: string;
}>();

// 搜索状态
const searching = ref(false)
const searched = ref(false)

// 使用计算属性来访问 props.userInfoData
const userInfoData = computed(() => props.userInfoData);

const emit = defineEmits(['update:userInfoData']);

const mallID = ref(useRoute().query.mallID as string);
const config = (window as any).config;

// 搜索表单数据
interface SearchFormState {
  memberSearchType: number;
  memberSearchKey: string;
  platformSearchType: number;
  platformSearchKey: string;
  logoutSearchType: number;
  logoutSearchKey: string;
}

const searchForm = reactive<SearchFormState>({
  memberSearchType: 1,
  memberSearchKey: '',
  platformSearchType: 1,
  platformSearchKey: '',
  logoutSearchType: 1,
  logoutSearchKey: ''
});

import { Search, Plus } from '@element-plus/icons-vue'
import { formatImgUrl } from '@/utils/img'
import { MemberSearchApi } from '@/api/assist'
import { useRoute, useRouter } from 'vue-router'
const route = useRoute()
const router = useRouter()
interface UserInfo {
  User?: UserDetail;
  ViewableTagList?: string[];
  MSDUserInfoViewModelList?: Array<{
    Key: string;
    Value: string;
  }>;
  OperateList?: number[];
  JumpList?: number[];
  CustomJumpList?: Array<{
    Name: string;
    Url: string;
    FieldList?: string[];
  }>;
}

// 初始化空的用户信息
const emptyUserInfo: UserInfo = {
  User: {
    ID: '',
    NickName: '',
    Mobile: '',
    DataSource: '',
    MallID: '',
    CreateTime: '',
    Status: 0,
    Avatar: ''
  },
  ViewableTagList: [],
  MSDUserInfoViewModelList: [],
  OperateList: [],
  JumpList: [],
  CustomJumpList: []
}

// 用户资料展开状态
const isUserInfoExpanded = ref(false)
const cardupdata = ref({})

// 计算用户头像URL
const userAvatarUrl = computed(() => {
  if (props.userInfoData?.User?.Avatar) {
    return formatImgUrl(props.userInfoData.User.Avatar, 100, 100)
  }
  return ''
})

// 计算属性：显示的用户资料列表
const displayedUserInfo = computed(() => {
  if (!userInfoData.value?.MSDUserInfoViewModelList) {
    return []
  }
  return isUserInfoExpanded.value
    ? userInfoData.value.MSDUserInfoViewModelList
    : userInfoData.value.MSDUserInfoViewModelList.slice(0, 6)
})

// 操作类型映射表
const operateMap = computed(() => {
  const userStatus = userInfoData.value?.User?.Status;
  const memberStatus = userInfoData.value?.MallCard?.Status;
  
  return {
    '1': '注销用户',
    '2': userStatus === 1 ? '冻结用户' : '解冻用户',
    '3': '修改用户手机号',
    '4': '编辑用户资料',
    '5': '新增会员',
    '6': '注销会员',
    '7': memberStatus === 1 ? '冻结会员' : '解冻会员',
    '8': '会员等级调整',
    '9': '调整积分'
  } as Record<string, string>
})

// 跳转类型映射表
const jumpMap: Record<string, string> = {
  '1': '录入消费积分',
  '2': '券核销',
  '3': '兑换礼品',
  '4': '活动报名',
}


const activeBehaviorTab = ref('basic')
// 监听 activeBehaviorTab 变化
watch(activeBehaviorTab, async (newValue) => {
  if (!userInfoData.value?.User?.ID) return
  
  if (newValue === 'basic') {
    // 默认加载第一个tab的数据
    activeName.value = 'first'
    await handleTableSearch(11)
  } else if (newValue === 'card') {
    await GetMallCardUpDeCondition()
    await handleTableSearch(21)
  } else if (newValue === 'points') {
    pointsTabName.value = 'change'
    await handleTableSearch(31)
  }
})

interface TabPaneProps {
  props: {
    name: 'change' | 'exchange' | 'consume';
  };
}

// 处理积分信息tab切换
interface TabPaneProps {
  props: {
    name: 'change' | 'exchange' | 'consume';
  };
}

// 加载更多积分记录
const handleLoadMorePoints = async () => {
  if (!userInfoData.value?.User?.ID) return
  pointsCurrentPage.value++
  await handleTableSearch(31, { 
    pageIndex: pointsCurrentPage.value, 
    pageSize: 10 
  })
}

const handlePointsTabClick = async (tab: TabPaneProps) => {
  if (!props.userInfoData?.User?.ID) return

  const typeMap = {
    change: 31,  // 积分变更记录
    exchange: 32, // 预清零积分记录
    consume: 33   // 消费积分记录
  } as const

  const type = typeMap[tab.props.name]
  if (type) {
    pointsCurrentPage.value = 1
    pointsChangeRecords.value = []
    await handleTableSearch(type, { 
      pageIndex: pointsCurrentPage.value, 
      pageSize: 10,
      showLoading: true 
    })
  }
}
const phoneChangeRecords = ref([])
const cardInfoRecords = ref([]) // 添加会员卡信息记录

// 等级变更类型映射
const mapGradeChangeType = (type: number): string => {
  const map: { [key: number]: string } = {
    1: '自动升降级',
    2: '手工调整'
  }
  return map[type] || '-'
}

// 升降级类型映射
const mapGradeType = (type: number): string => {
  const map: { [key: number]: string } = {
    0: '升级',
    1: '降级',
    2: '保级'
  }
  return map[type] || '-'
}
const userFreezeRecords = ref([])
const memberFreezeRecords = ref([])
const accountsRecords = ref({})
const userInfoChangeRecords = ref([])

// 处理tab切换
const handleTabClick = async (tab: any) => {
  if (!userInfoData.value?.User?.ID) return

  const typeMap = {
    first: 11,
    second: 12,
    third: 13,
    fourth: 14,
    fifth: 15
  }

  const type = typeMap[tab.props.name]
  if (type) {
    try {
      const resData = await TableSearchApi({
        mallID: mallID.value,
        userId: userInfoData.value.User.ID,
        type: type
      })
      
      if (resData) {
        const result = resData?.List || []
        switch (tab.props.name) {
          case 'first':
            phoneChangeRecords.value = result
            break
          case 'second':
            userFreezeRecords.value = result
            break
          case 'third':
            memberFreezeRecords.value = result
            break
          case 'fourth':
            accountsRecords.value = resData || {}
            break
          case 'fifth':
            userInfoChangeRecords.value = result
            break
        }
      }
    } catch (error) {
      console.error('获取记录失败:', error)
    }
  }
}

// 计算属性：映射操作类型
const operateText = computed(() => {
  const operate = userInfoData.value?.OperateList
  return operate ? operateMap.value[operate] || '-' : '-'
})

const jumpText = computed(() => {
  const jump = userInfoData.value?.jumpList
  return jump ? jumpMap[jump] || '-' : '-'
})

// 来源系统映射表
const sourceMap: Record<string, string> = {
  '1': '安卓',
  '2': '苹果',
  '3': '网站',
  '4': '商家设备',
  '5': '微信接口',
  '6': 'Portal',
  '7': '支付宝App',
  '8': '车场成万定制',
  '9': '平安付',
  '10': '新美大',
  '11': '微信小程序',
  '12': '微信会员卡',
  '13': '美味',
  '14': '及刻快应用',
  '15': '淘宝',
  '16': '招商银行',
  '17': '管理后台',
  '18': 'Pos',
  '19': '智慧大屏',
  '20': '智慧大屏至移动端',
  '21': '支付宝小程序',
  '22': '云闪付',
  '23': '抖店',
  '24': '抖音小程序',
  '25': '美团',
  '26': '点评',
  '27': '支付宝NFC'
}

// 计算属性：映射来源系统
const dataSourceText = computed(() => {
  const source = userInfoData.value?.User?.DataSource
  return source ? sourceMap[source] || '-' : '-'
})

// 搜索相关的响应式变量
const memberSearchType = ref<number>(1)
const memberSearchKey = ref<string>('')
const platformSearchType = ref<number>(1)
const platformSearchKey = ref<string>('')
const logoutSearchType = ref<number>(1)
const logoutSearchKey = ref<string>('')

// 自定义跳转项接口
interface CustomJumpItem {
  Name: string;
  Url: string;
  FieldList?: string[];
}

interface SettingType {
  fileList: any[];
  size: number;
  accept: string;
  tip: string;
  fileType: number;
  listType: string;
  autoUpload: boolean;
  limit: number;
  isSquare: boolean;
  showMain: boolean;
  drag: boolean;
  width?: number;
  height?: number;
  maxWidth?: number;
  maxHeight?: number;
  minWidth?: number;
  minHeight?: number;
  showResetBtn?: boolean;
  folder?: string;
}


interface UserInfoData {
  [key: string]: string | number | null;
}

// 处理标准跳转
const handleStandardJump = (key: number) => {
  const jumpUrls: Record<number, string> = {
    1: `${userUrl.value}/POS/CsTicketBonusEdit?userid=${userInfoData.value.User.ID}&mallID=${mallID.value}&groupID=5&cardno=${userInfoData.value.MallCard.CardNo}`,
    2: `${couponUrl.value}/CardVoucher/CardVoucherVerification?mallID=${mallID.value}&groupID=1`,
    3: `${giftUrl.value}/Gift/GiftExchange/List?mallID=${mallID.value}&groupID=6`,
    4: `${baseUrl.value}/Promotion/ActivityList?mallID=${mallID.value}&groupID=1`
  }
  
  if (jumpUrls[key]) {
    window.open(`${jumpUrls[key]}`, '_blank')
  }
}

// 处理自定义跳转
const handleCustomJump = (item: CustomJumpItem) => {
  window.open(item.Url, '_blank')
}

// 获取会员等级标题
const getMemberLevelTitle = (cardTypeId: string, mccList?: Array<{ ID: string; Title: string }>) => {
  if (!mccList || !cardTypeId) return '-'
  const matchedCard = mccList.find(mcc => mcc.ID === cardTypeId)
  return matchedCard ? matchedCard.Title : '-'
}

// 获取积分渠道文本
const getConsBonusOriginText = (origin: number): string => {
  const originMap: Record<number, string> = {
    1: 'posbox',
    2: '扫码积分',
    3: '客服台积分',
    4: '拍照积分',
    5: 'pos机',
    6: '线下CRM',
    7: '口碑',
    8: '平安付',
    9: '点评',
    10: '天猫云Mall',
    11: '微信商圈',
    12: '积分商城',
    13: '买单',
    14: '云闪付商圈',
    15: 'AI识别拍照积分'
  }
  return originMap[origin] || '-'
}

// 获取审核状态文本
const getAuditStatusText = (status: number): string => {
  const statusMap: Record<number, string> = {
    0: '正常积分',
    '-1': '已关闭',
    1: '已通过',
    2: '待审核'
  }
  return statusMap[status] || '-'
}

// 获取审核状态标签类型
const getAuditStatusType = (status: number): string => {
  const typeMap: Record<number, string> = {
    0: 'success',
    '-1': 'info',
    1: 'success',
    2: 'warning'
  }
  return typeMap[status] || 'info'
}


// 监听标签页切换
watch(() => props.activeTabName, (newValue) => {
  if (newValue === 'userInfo') {
    // 清除搜索条件和结果
    clearSearch()
    
    // 清空记录数据
    phoneChangeRecords.value = []
    cardInfoRecords.value = []
    pointsChangeRecords.value = []
    pointsExpireRecords.value = []
    pointsConsumeRecords.value = []
    
    // 重置行为记录相关状态
    activeBehaviorTab.value = 'basic'
    pointsTabName.value = 'change'
  }
})

// 定义响应式变量

const loading = ref(false)
const activeName = ref('first')  // 添加 activeName
const pointsTabName = ref('change')
interface PointsRecord {
  MallName: string;
  BonusTime: string;
  BonusType: string;
  Desc: string;
  Bonus: number;
}

const pointsChangeRecords = ref<PointsRecord[]>([])
const pointsCurrentPage = ref(1)
const pointsHasMore = ref(false)
const pointsExpireRecords = ref<any[]>([])
interface ConsumeRecordsData {
  List: any[];
  MCCList: Array<{
    ID: string;
    Title: string;
  }>;
}

const pointsConsumeRecords = ref<ConsumeRecordsData>({
  List: [],
  MCCList: []
})

const userUrl = ref(`${import.meta.env.VITE_USER_URL}`)
const couponUrl = ref(`${import.meta.env.VITE_COUPON_URL}`)
const giftUrl = ref(`${import.meta.env.VITE_GIFT_URL}`)
const baseUrl = ref(`${import.meta.env.VITE_BASE_URL}`)

// 新增会员跳转方法
const handleAddMember = () => {
  const url = `${userUrl.value}/Member/MallMemberEdit?mallID=${mallID.value}&groupID=5`
  window.open(url, '_blank')
}

// 定义API响应类型
// API响应类型
interface TableSearchResponse {
  List?: any[];
  MCCList?: Array<{
    ID: string;
    CardLevel: string;
    Title: string;
  }>;
  ExpiredBounsDetails?: any[];
  bizCode: number;
  msg: string;
}

interface TableSearchParams {
  mallID: string;
  userId: string;
  type: number;
  pageIndex?: number;
  pageSize?: number;
}

// 积分记录类型
interface PointsRecord {
  CreateTime: string;
  Points: number;
  MallName?: string;
  PointsType?: string;
  Remark?: string;
}

// 预清零积分记录类型
interface PointsExpireRecord {
  Points: number;
  ExpireTime: string;
}

// 消费积分记录类型
interface PointsConsumeRecord {
  MemberLevel: string;
  TransactionNo: string;
  BusinessType: string;
  MerchantName: string;
  PosNo: string;
  ConsumeTime: string;
  PointsChannel: string;
  ConsumeAmount: number;
  OrderAmount: number;
  Points: number;
  RefundableAmount: number;
  RefundablePoints: number;
  Remark: string;
  Status: number;
  CardTypeID: string;
}

interface ConsumeRecordsData {
  List: PointsConsumeRecord[];
  MCCList: Array<{
    ID: string;
    Title: string;
  }>;
}

// 会员卡信息记录类型
interface CardInfoRecord {
  CardTypeBeforeID: string;
  CardTypeAfterID: string;
  TitleBefore: string;
  TitleAfter: string;
  BeforeLevel?: string;
  AfterLevel?: string;
}

// 用户信息类型
interface UserInfo {
  User?: {
    ID: string;
    NickName?: string;
    Mobile?: string;
    DataSource?: string;
    MallID?: string;
    CreateTime?: string;
    Status?: number;
    Avatar?: string;
  };
  CustomJumpList?: Array<{
    Name: string;
    Url: string;
    FieldList?: string[];
  }>;
}


// 统一处理TableSearchApi调用的方法
const handleTableSearch = async (type: number, options: { showLoading?: boolean; pageIndex?: number; pageSize?: number } = {}) => {
  const { showLoading = false, pageIndex = 1, pageSize = 10 } = options
  
  if (!userInfoData.value?.User?.ID) {
    return null
  }

  if (showLoading) {
    loading.value = true
  }

  try {
    const resData = await TableSearchApi({
      mallID: mallID.value,
      userId: userInfoData.value.User.ID,
      type,
      pageIndex,
      pageSize
    })

    if (!resData) {
      throw new Error('API请求失败')
    }

    const result = resData.List || []

    // 根据不同type处理数据
    switch (type) {
      case 11: // 手机号变更记录
        phoneChangeRecords.value = result
        break
        
      case 21: // 会员卡信息
        if (resData.MCCList) {
          cardInfoRecords.value = result.map(item => ({
            ...item,
            BeforeLevel: resData.MCCList.find(mcc => mcc.ID === item.CardTypeBeforeID)
              ? `等级${resData.MCCList.find(mcc => mcc.ID === item.CardTypeBeforeID).CardLevel}`
              : item.TitleBefore,
            AfterLevel: resData.MCCList.find(mcc => mcc.ID === item.CardTypeAfterID)
              ? `等级${resData.MCCList.find(mcc => mcc.ID === item.CardTypeAfterID).CardLevel}`
              : item.TitleAfter
          }))
        }
        break
        
      case 31: // 积分变更记录
        const newRecords = result.map(item => ({
          MallName: item.MallName || '',
          BonusTime: item.BonusTime || '',
          BonusType: item.BonusType || '',
          Desc: item.Desc || '',
          Bonus: Number(item.Points) || 0
        }))
        
        if (options?.pageIndex === 1) {
          pointsChangeRecords.value = newRecords
        } else {
          pointsChangeRecords.value = [...pointsChangeRecords.value, ...newRecords]
        }
        pointsHasMore.value = result.length >= 10
        break
        
      case 32: // 预清零积分记录
        pointsExpireRecords.value = resData.ExpiredBounsDetails || []
        break
        
      case 33: // 消费积分记录
        pointsConsumeRecords.value = {
          List: result,
          MCCList: resData.MCCList || []
        }
        break
    }

    return result
  } catch (error) {
    console.error('获取数据失败:', error)
    ElMessage.error('加载数据失败，请稍后重试')
    return null
  } finally {
    if (showLoading) {
      loading.value = false
    }
  }
}

// 升降级进度
const GetMallCardUpDeCondition = async () => {
  try {
    const resData = await GetMallCardUpDeConditionApi({
      mallID: mallID.value,
      userId: userInfoData.value?.User?.ID,
    })
    if (resData) {
      cardupdata.value = resData
    } else {
      throw new Error('API请求失败')
    }
  } catch (error) {
    console.error('获取升降级失败:', error)
  }
}

// 清除搜索条件和结果
const clearSearch = () => {
  // 重置会员查询
  memberSearchType.value = 1
  memberSearchKey.value = ''
  searchForm.memberSearchType = 1
  searchForm.memberSearchKey = ''
  
  // 重置平台查询
  platformSearchType.value = 1
  platformSearchKey.value = ''
  searchForm.platformSearchType = 1
  searchForm.platformSearchKey = ''
  
  // 重置注销查询
  logoutSearchType.value = 1
  logoutSearchKey.value = ''
  searchForm.logoutSearchType = 1
  searchForm.logoutSearchKey = ''
  
  // 重置搜索结果
  userInfoData.value = {} as UserInfo
  searched.value = false
  
  // 重置其他相关状态
  searching.value = false
  activeBehaviorTab.value = 'basic'
  activeName.value = 'first'
  pointsTabName.value = 'change'
  pointsCurrentPage.value = 1
  pointsHasMore.value = false
  
  // 清空记录数据
  phoneChangeRecords.value = []
  cardInfoRecords.value = []
  pointsChangeRecords.value = []
  pointsExpireRecords.value = []
  pointsConsumeRecords.value = {
    List: [],
    MCCList: []
  }
}

// 获取输入框提示文本
const getPlaceholder = (type: number): string => {
  switch (type) {
    case 1:
      return memberSearchType.value === 1 ? '请输入手机号' :
             platformSearchType.value === 1 ? '请输入公众openId' :
             '请输入用户信息'
    case 2:
      return memberSearchType.value === 2 ? '请输入会员卡号' :
             platformSearchType.value === 2 ? '请输入小程序openId' :
             '请输入会员信息'
    case 3:
      return memberSearchType.value === 3 ? '请输入用户ID' :
             platformSearchType.value === 3 ? '请输入支付宝UID' :
             ''
    case 4:
      return memberSearchType.value === 4 ? '请输入外部编号' :
             platformSearchType.value === 4 ? '请输入抖音openId' :
             ''
    case 5:
      return memberSearchType.value === 5 ? '请输入动态会员卡号' : ''
    default:
      return '请输入查询内容'
  }
}

// 处理搜索
const handleSearch = async (type: 'member' | 'platform' | 'logout') => {
  let searchKey = ''
  let searchType = 1

  switch (type) {
    case 'member':
      searchKey = searchForm.memberSearchKey
      searchType = searchForm.memberSearchType
      break
    case 'platform':
      searchKey = searchForm.platformSearchKey
      switch (searchForm.platformSearchType) {
        case 1: searchType = 6; break  // 公众号openid
        case 2: searchType = 7; break  // 小程序openid
        case 3: searchType = 8; break  // 支付宝UID
        case 4: searchType = 10; break // 抖音小程序openid
      }
      break
    case 'logout':
      searchKey = searchForm.logoutSearchKey
      searchType = 9 // 云闪付userId
      break
  }

  if (!searchKey) {
    ElMessage.warning('请输入搜索条件')
    return
  }

  searching.value = true
  searched.value = false

  try {
    const response = await MemberSearchApi({
      mallID: route.query.mallID as string,
      type: searchType,
      key: searchKey,
    })
    
    if(response?.User){
      emit('update:userInfoData', response)
      searched.value = true
      
      // 设置默认tab并加载数据
      activeBehaviorTab.value = 'basic'
      activeName.value = 'first'
      await handleTableSearch(11)  // 加载手机号变更记录
    }else{
      emit('update:userInfoData', null)
      searched.value = false
    }
  } catch (error) {
    console.error('查询用户失败:', error)
  } finally {
    searching.value = false
  }
}

// 获取查询类型
const getSearchType = (): number => {
  if (memberSearchKey.value) {
    return memberSearchType.value
  }
  if (platformSearchKey.value) {
    switch (platformSearchType.value) {
      case 1: return 6  // 公众号openid
      case 2: return 7  // 小程序openid
      case 3: return 8  // 支付宝UID
      case 4: return 10 // 抖音小程序openid
    }
  }
  if (logoutSearchKey.value) {
    return 9 // 云闪付userId
  }
  return 1 // 默认使用手机号查询
}

// 重置搜索状态
// 处理操作按钮点击
const handleOperateClick = async (operateType: number) => {
  currentOperateType.value = operateType
  const userStatus = userInfoData.value?.User?.Status || 0
  const memberStatus = userInfoData.value?.MallCard?.Status || 0
  
  switch (operateType) {
    case 1: // 注销用户
      dialogTitle.value = '注销用户'
      dialogWarningText.value = '提示：注销用户将同步提交会员注销申请，用户注销不可逆，确定要注销用户吗？'
      dialogVisible.value = true
      break
    case 2: // 冻结/解冻用户
      dialogTitle.value = userStatus === 1 ? '冻结用户' : '解冻用户'
      dialogWarningText.value = userStatus === 1 
        ? '提示：确定要冻结该用户吗？' 
        : '提示：确定要解冻该用户吗？'
      dialogVisible.value = true
      break
    case 3: // 修改手机号
      phoneChangeVisible.value = true
      break
    case 4: // 编辑用户资料
      const infourl = `${userUrl.value}/Member/UserInfoEdit?userid=${userInfoData.value.User.ID}&mallID=${mallID.value}&groupID=5`
      window.open(infourl, '_blank')
      break
    case 5: // 新增会员
      handleAddMember()
      break
    case 6: // 注销会员
      dialogTitle.value = '注销会员'
      dialogWarningText.value = '提示：注销会员将注销会员关系同时向CRM提交会员注销申请，CRM会员一经注销不可恢复，确定要注销此会员卡吗？'
      dialogVisible.value = true
      break
    case 7: // 冻结/解冻会员
      dialogTitle.value = memberStatus === 1 ? '冻结会员' : '解冻会员'
      dialogWarningText.value = memberStatus === 1 
        ? '提示：确定要冻结该会员吗？' 
        : '提示：确定要解冻该会员吗？'
      dialogVisible.value = true
      break
    case 8: // 会员等级调整
      if (!userInfoData.value?.MallCard) {
        ElMessage.warning('请先查询会员信息')
        return
      }
      memberLevelVisible.value = true
      break
    case 9: // 调整积分
      if (!userInfoData.value?.MallCard) {
        ElMessage.warning('请先查询会员信息')
        return
      }
      pointsAdjustVisible.value = true
      break
  }
}

// 处理弹框确认
const handleDialogConfirm = async (remark: string) => {
  try {
    const userStatus = userInfoData.value?.User?.Status || 0;
    const memberStatus = userInfoData.value?.MallCard?.Status || 0;
    const params = {
      mallID: mallID.value,
      remark: remark
    };
    
    switch (currentOperateType.value) {
      case 1: // 注销用户
        params.userID = userInfoData.value?.User?.ID
        await DoLoginOffUserApi(params);
        ElMessage.success('注销用户成功');
        break;
      case 2: // 冻结/解冻用户
        params.userID = userInfoData.value?.User?.ID
        if (userStatus === 1) {
          await ChangeDisabledApi(params);
          ElMessage.success('冻结用户成功');
        } else {
          await ChangeEnabledApi(params);
          ElMessage.success('解冻用户成功');
        }
        break;
      case 6: // 注销会员
        params.mallCardID = userInfoData.value?.MallCard?.ID
        await DoLoginOffMallCardApi(params);
        ElMessage.success('注销会员成功');
        break;
      case 7: // 冻结/解冻会员
        params.mallCardID = userInfoData.value?.MallCard?.ID
        if (memberStatus === 1) {
          await ChangeDisabledMApi(params);
          ElMessage.success('冻结会员成功');
        } else {
          await ChangeEnabledMApi(params);
          ElMessage.success('解冻会员成功');
        }
        break;
    }
    handleSearch('member')
  
  } catch (error) {
    console.error('操作失败:', error)
    ElMessage.error('操作失败，请稍后重试')
  }
}

const resetSearch = () => {
  userInfoData.value = { ...emptyUserInfo }
  searched.value = false
  searching.value = false
}

// 搜索用户
const serachUser = async (): Promise<boolean> => {
  // 重置状态
  resetSearch()
  
  // 获取搜索关键字
  const activeKey = memberSearchKey.value || platformSearchKey.value || logoutSearchKey.value
  if (!activeKey) {
    ElMessage.warning('请输入查询内容')
    return false
  }

  searching.value = true
  
  try {
    // 执行搜索
    const searchParams = {
      mallID: route.query.mallID as string,
      type: getSearchType(),
      key: activeKey
    }
    
    const result = await MemberSearchApi(searchParams)
    

    // 更新用户数据
    userInfoData.value = result
    searched.value = true
    
    // 重置相关状态
    activeBehaviorTab.value = 'basic'
    activeName.value = 'first'
    
    // 如果有用户ID，加载基础数据
    if (userInfoData.value?.User?.ID) {
      await handleTableSearch(11)
    }
    
    return true
  } catch (error) {
    console.error('查询用户失败:', error)
    return false
  } finally {
    searching.value = false
  }
}
</script>

<style lang="scss" scoped>
.marl10{margin-left:10px;}
.w-320{width:320px;}
.w-150{width:150px;}
.search-content{
  display:flex;
  align-items:center;
  .clear-button{
    margin-left:20px;
  }
}
.userhd{
  margin-bottom:20px;
  font-size:20px;
}
.user-info{
  margin-top:20px;
}
.formtit{
  font-size:18px;
  margin-bottom:10px;
  margin-top:40px;
}
.formresult{
  display:flex;
  align-content:center;
  .formresult-item{
    flex:1;
    padding:0 20px;
    &:not(:last-child){
      border-right:1px solid #ebeef5;
    }
    .ftit{
      margin-bottom:10px;
    }
    .fbar{
      display:flex;
      align-items:center;
      justify-content:space-between;
      color:#666;
      font-size:14px;
      line-height:26px;
      .avatar{
        width:50px;
        height:50px;
        border-radius:100%;
      }
    }
  }
}
.operateresult{
  display:flex;
  align-items:stretch;
  justify-content:space-between;
  .oitem{
    padding:20px 30px;
    border:1px solid #ebeef5;
    flex:1;
    min-height:90px;
    &:nth-child(1){
      margin-right:10px;
    }
    .el-button{margin-bottom:10px;}
  }
}

.bcontent{
  display:flex;
  flex-wrap:wrap;
  justify-content: space-between;
  margin-bottom:20px;
  .bitem{
    width:50%;
    font-size:14px;
    color:#666;
    display:flex;
    white-space:nowrap;
    line-height:28px;
    .blabel{
      margin-right:40px;
    }
  }
}
.marb20{
  margin-bottom:20px;
}
.mart10{
  margin-top:10px;
}
.taC{text-align:center;}
</style>
