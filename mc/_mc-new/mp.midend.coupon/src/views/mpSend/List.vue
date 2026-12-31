<template>
  <div class="mp-send-list">
    <el-card shadow="never">
      <h3>后台发券</h3>
      <el-divider />

      <el-form class="search-bar" :model="query" label-width="110px" inline>
        <el-form-item label="券名称">
          <el-input
            v-model="query.couponName"
            maxlength="200"
            placeholder="请输入券名称（选填）"
            clearable
          />
        </el-form-item>
        <el-form-item label="券模板编号">
          <el-input
            v-model="query.couponRuleNo"
            maxlength="200"
            placeholder="请输入券模板编号（选填）"
            clearable
          />
        </el-form-item>
        <el-form-item label="任务标题">
          <el-input
            v-model="query.title"
            maxlength="200"
            placeholder="请输入任务标题（选填）"
            clearable
          />
        </el-form-item>
        <el-form-item label="投放状态">
          <el-select v-model="query.putInState" placeholder="全部" clearable class="filter-control">
            <el-option
              v-for="option in MP_SEND_STATE_OPTIONS"
              :key="option.value"
              v-bind="option"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="投放结束时间">
          <el-date-picker
            v-model="endTimeRange"
            type="datetimerange"
            value-format="YYYY-MM-DD HH:mm:ss"
            start-placeholder="开始时间"
            end-placeholder="结束时间"
          />
        </el-form-item>
        <div class="search-actions">
          <el-button type="primary" :loading="loading" @click="handleSearch">查询</el-button>
          <el-button @click="handleReset">重置</el-button>
        </div>
      </el-form>

      <!-- 操作按钮区-->
      <el-divider />
      <div class="action-bar">
        <el-button
          v-if="checkPermission('mpv_CV_MPPutInCouponEdit')"
          type="primary"
          @click="openEditor()"
        >
          <el-icon class="el-icon--left"><Plus /></el-icon>新增后台发券
        </el-button>
      </div>

      <el-table v-loading="loading" :data="tableData" border stripe>
        <el-table-column prop="id" label="任务编号" width="110" />
        <el-table-column prop="title" label="标题" min-width="150" show-overflow-tooltip />
        <el-table-column prop="sendNodeName" label="发券方" min-width="130" show-overflow-tooltip />
        <el-table-column label="发券方类型" width="110" align="center">
          <template #default="{ row }">{{ ORG_TYPE_MAP[row.sendNodeType] ?? '-' }}</template>
        </el-table-column>
        <el-table-column label="投放状态" width="105" align="center">
          <template #default="{ row }">
            <el-tag :type="MP_SEND_STATE_MAP[row.putInState]?.type ?? 'info'">
              {{ MP_SEND_STATE_MAP[row.putInState]?.label ?? '-' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="targetCount" label="投放对象数" width="110" align="right" />
        <el-table-column prop="couponCount" label="发券券数" width="100" align="right" />
        <el-table-column prop="putInTimeBegin" label="投放开始时间" width="170" />
        <el-table-column prop="successCount" label="发券成功量" width="110" align="right" />
        <el-table-column prop="failCount" label="发券失败量" width="110" align="right" />
        <el-table-column prop="remark" label="备注" min-width="140" show-overflow-tooltip />
        <el-table-column label="最后修改" width="170">
          <template #default="{ row }">
            {{ row.updateTime || '-' }}<br />{{ row.updateName || '' }}
          </template>
        </el-table-column>
        <el-table-column label="操作" fixed="right" width="200" align="center">
          <template #default="{ row }">
            <el-button
              v-if="checkPermission('mpv_CV_MPPutInCouponView')"
              link
              type="primary"
              @click="openViewer(row as MpSendTask)"
              >查看</el-button
            >
            <el-button
              v-if="
                canShowMpSendDetail(row.putInState) &&
                checkPermission('mpv_CV_MPPutInCouponInfoView')
              "
              link
              type="primary"
              @click="goDetail(row as MpSendTask)"
              >发券详情</el-button
            >
            <el-button
              v-if="
                (row.putInState === MP_SEND_STATE.Ready || row.putInState === MP_SEND_STATE.Lock) &&
                checkPermission('mpv_CV_MPPutInCouponEdit')
              "
              link
              type="primary"
              @click="openEditor(row as MpSendTask)"
              >编辑</el-button
            >
            <el-button
              v-if="row.putInState === MP_SEND_STATE.Ready"
              link
              type="primary"
              @click="handleQueue(row as MpSendTask)"
              >发券</el-button
            >
          </template>
        </el-table-column>
      </el-table>
      <div class="table-pagination">
        <el-pagination
          v-model:current-page="query.pageIndex"
          v-model:page-size="query.pageSize"
          prev-text="上一页"
          next-text="下一页"
          :total="total"
          :page-sizes="[20, 50, 100]"
          layout="prev, pager, next, sizes"
          :background="true"
          @size-change="handleSizeChange"
          @current-change="fetchList"
        />
      </div>
    </el-card>

    <el-dialog
      v-model="editorVisible"
      :title="editorDialogTitle"
      width="90%"
      top="5vh"
      destroy-on-close
      :close-on-click-modal="false"
    >
      <el-alert
        v-if="!isViewMode"
        class="editor-notice"
        title="温馨提示：大批量发券可能存在延迟，请在任务详情中查看投放结果。"
        type="warning"
        :closable="false"
        show-icon
      />
      <el-form
        ref="formRef"
        v-loading="editorLoading"
        class="editor-form"
        :model="form"
        :rules="rules"
        label-width="110px"
      >
        <section class="editor-section basic-info-section">
          <div class="section-title">基础信息</div>
          <el-row :gutter="20">
            <el-col :span="12"
              ><el-form-item label="标题" prop="Title">
                <div v-if="isViewMode" class="readonly-field">{{ form.Title || '-' }}</div>
                <el-input
                  v-else
                  v-model="form.Title"
                  maxlength="30"
                  show-word-limit
                  placeholder="请输入标题"
                /> </el-form-item
            ></el-col>
            <el-col :span="12"
              ><el-form-item label="备注">
                <div v-if="isViewMode" class="readonly-field readonly-textarea">
                  {{ form.Desc || '-' }}
                </div>
                <el-input
                  v-else
                  v-model="form.Desc"
                  type="textarea"
                  maxlength="20"
                  show-word-limit
                  placeholder="不对客户展示，仅用于内部统计使用，不超过20个汉字"
                />
              </el-form-item>
            </el-col>
            <el-col :span="12"
              ><el-form-item label="发券方" prop="SendNodeId">
                <div v-if="isViewMode" class="readonly-field">{{ form.SendNodeName || '-' }}</div>
                <jd-project-selector
                  v-else
                  ref="senderSelectorRef"
                  valueField="id"
                  v-model="form.SendNodeId"
                  v-model:visible="senderSelectorVisible"
                  selector-type="project"
                  select-mode="single"
                  show-trigger
                  trigger-width="100%"
                  placeholder="请选择发券方"
                  @confirm="handleSenderConfirm"
                  @cancel="senderSelectorVisible = false"
                /> </el-form-item
            ></el-col>
            <el-col :span="12">
              <el-form-item label="发券方类型">
                <div class="readonly-field sender-type-field">{{ senderTypeLabel }}</div>
              </el-form-item>
            </el-col>
          </el-row>
        </section>
        <section class="editor-section recipient-section">
          <div class="section-header">
            <div class="section-title">投放对象</div>
            <div class="recipient-actions" v-if="!isViewMode">
              <el-button @click="addRecipient">添加一行</el-button>
              <el-button @click="downloadTemplate">下载模板</el-button>
              <el-upload
                :auto-upload="false"
                :show-file-list="false"
                accept=".xlsx,.xls,.csv"
                :disabled="importingRecipients || batchUploadDisabled"
                :on-change="handleImportRecipients"
              >
                <el-button
                  type="primary"
                  :loading="importingRecipients"
                  :disabled="batchUploadDisabled"
                  ><el-icon class="el-icon--left"><Upload /></el-icon>批量上传</el-button
                >
              </el-upload>
              <el-button @click="clearRecipients">清空列表</el-button>
            </div>
          </div>
          <p v-if="!isViewMode" class="helper">
            支持手工录入用户 ID、手机号或会员卡号，三者至少填一项；也可下载模板后批量上传。
          </p>
          <template v-if="showPagedRecipients">
            <el-table v-loading="editorRecipientsLoading" :data="editorRecipients" border>
              <el-table-column label="用户ID" width="140">
                <template #default="{ row }">{{ row.userID || '-' }}</template>
              </el-table-column>
              <el-table-column label="手机号码" min-width="140">
                <template #default="{ row }">{{ row.phoneNumber || '-' }}</template>
              </el-table-column>
              <el-table-column label="会员卡号" min-width="160">
                <template #default="{ row }">{{ row.cardNumber || '-' }}</template>
              </el-table-column>
              <el-table-column
                v-if="isEditMode"
                label="操作"
                fixed="right"
                width="120"
                align="center"
              >
                <template #default="{ row }">
                  <el-button
                    link
                    type="danger"
                    @click="handleRemoveEditorRecipient(row as MpSendDetail)"
                    >删除</el-button
                  >
                </template>
              </el-table-column>
            </el-table>
            <div class="table-pagination">
              <el-pagination
                v-model:current-page="editorRecipientQuery.pageIndex"
                :page-size="editorRecipientQuery.pageSize"
                prev-text="上一页"
                next-text="下一页"
                :total="editorRecipientTotal"
                layout="prev, pager, next, total"
                :background="true"
                @current-change="fetchEditorRecipients"
              />
            </div>
            <el-table
              v-if="isEditMode && pendingRecipients.length"
              :data="pendingRecipients"
              border
              class="pending-recipients"
            >
              <el-table-column label="用户ID">
                <template #default="{ row }">
                  <el-input
                    v-model="row.UserIDText"
                    maxlength="20"
                    placeholder="请输入用户ID（选填）"
                  />
                </template>
              </el-table-column>
              <el-table-column label="手机号码">
                <template #default="{ row }">
                  <el-input
                    v-model="row.PhoneNumber"
                    maxlength="20"
                    placeholder="请输入手机号码（选填）"
                  />
                </template>
              </el-table-column>
              <el-table-column label="会员卡号">
                <template #default="{ row }">
                  <el-input
                    v-model="row.MenberCard"
                    maxlength="50"
                    placeholder="请输入会员卡号（选填）"
                  />
                </template>
              </el-table-column>
              <el-table-column label="操作" fixed="right" width="120" align="center">
                <template #default="{ $index }">
                  <el-button link type="danger" @click="pendingRecipients.splice($index, 1)">
                    删除
                  </el-button>
                </template>
              </el-table-column>
            </el-table>
          </template>
          <el-table v-else-if="isCreateMode" :data="form.InfoList" border>
            <el-table-column label="用户ID">
              <template #default="{ row }">
                <el-input
                  v-model="row.UserIDText"
                  maxlength="20"
                  placeholder="请输入用户ID（选填）"
                />
              </template>
            </el-table-column>
            <el-table-column label="手机号码">
              <template #default="{ row }">
                <el-input
                  v-model="row.PhoneNumber"
                  maxlength="20"
                  placeholder="请输入手机号码（选填）"
                />
              </template>
            </el-table-column>
            <el-table-column label="会员卡号">
              <template #default="{ row }">
                <el-input
                  v-model="row.MenberCard"
                  maxlength="50"
                  placeholder="请输入会员卡号（选填）"
                />
              </template>
            </el-table-column>
            <el-table-column label="操作" fixed="right" width="120" align="center">
              <template #default="{ $index }">
                <el-button link type="danger" @click="form.InfoList.splice($index, 1)">
                  删除
                </el-button>
              </template>
            </el-table-column>
          </el-table>
        </section>
        <section class="coupon-section">
          <div class="section-header coupon-section-header">
            <div>
              <div class="section-title">添加券</div>
              <p v-if="!isViewMode" class="helper">请先录入用户信息后，再选择要投放的券模板。</p>
            </div>
            <el-button v-if="!isViewMode" type="primary" @click="couponSelectVisible = true">
              <el-icon class="el-icon--left"><Plus /></el-icon>选择券
            </el-button>
          </div>
          <el-table :data="form.PutInInfoList" border :empty-text="couponEmptyText">
            <el-table-column label="券类型" width="100" align="center">
              <template #default="{ row }">{{ VOUCHER_TYPE_MAP[row.CouponType] ?? '-' }}</template>
            </el-table-column>
            <el-table-column prop="CVRRuleNo" label="券模板编号" width="180" />
            <el-table-column prop="CVRName" label="券名称" min-width="160" show-overflow-tooltip />
            <el-table-column label="总库存" width="100" align="right">
              <template #default="{ row }">{{ row.TotalStoreCount ?? '-' }}</template>
            </el-table-column>
            <el-table-column label="可用库存" width="100" align="right">
              <template #default="{ row }">{{ row.StoreOverCount ?? '-' }}</template>
            </el-table-column>
            <el-table-column label="本次投放量" width="120" align="right">
              <template #default="{ row }">
                {{ displayLocalStoreCount(row.EPMaxGet) }}
              </template>
            </el-table-column>
            <el-table-column label="每人领取量" width="180">
              <template #default="{ row }">
                <span v-if="isViewMode">{{ row.EPMaxGet ?? '-' }}</span>
                <el-input-number v-else v-model="row.EPMaxGet" :min="1" />
              </template>
            </el-table-column>
            <el-table-column label="券可核销方" width="120" align="center">
              <template #default="{ row }">
                <el-button
                  v-if="row.OrgVerifyList.length"
                  link
                  type="primary"
                  @click="showCouponVerifyOrgs(row as EditorCoupon)"
                  >查看</el-button
                >
                <span v-else>-</span>
              </template>
            </el-table-column>
            <el-table-column v-if="!isViewMode" label="操作" width="120" align="center">
              <template #default="{ $index }">
                <el-button link type="danger" @click="form.PutInInfoList.splice($index, 1)">
                  删除
                </el-button>
              </template>
            </el-table-column>
          </el-table>
        </section>
      </el-form>
      <template #footer>
        <el-button @click="editorVisible = false">{{ isViewMode ? '关闭' : '取消' }}</el-button>
        <el-button
          v-if="!isViewMode && checkPermission('mpv_CV_MPPutInCouponEdit')"
          type="primary"
          :loading="saving"
          @click="handleSave"
          >提交任务</el-button
        >
      </template>
    </el-dialog>
    <CouponSelect
      v-model:visible="couponSelectVisible"
      :selected-ids="form.PutInInfoList.map(item => item.CVRID)"
      :apply-channels="[2]"
      @confirm="handleCouponConfirm"
    />
    <el-dialog
      v-model="couponVerifyOrgVisible"
      :title="couponVerifyOrgTitle"
      width="520px"
      append-to-body
      class="org-detail-dialog"
    >
      <div class="org-detail-body">
        <div v-if="!couponVerifyOrgList.length" class="org-detail-empty">暂无组织架构节点</div>
        <div v-else class="org-detail-list">
          <div v-for="org in couponVerifyOrgList" :key="org.nodeId" class="org-detail-card">
            <div class="org-detail-card-head">
              <el-icon class="org-detail-icon"><OfficeBuilding /></el-icon>
              <span class="org-detail-name">{{ org.nodeName }}</span>
              <span class="org-detail-type">{{ ORG_TYPE_MAP[org.nodeType] ?? '-' }}</span>
            </div>
            <div class="org-detail-path">{{ resolveOrgPath(org) }}</div>
          </div>
        </div>
      </div>
      <template #footer>
        <el-button type="primary" @click="couponVerifyOrgVisible = false">我知道了</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
  import { OfficeBuilding, Plus, Upload } from '@element-plus/icons-vue';
  import { type FormInstance, type FormRules, type UploadFile } from 'element-plus';
  import CouponSelect from '@/components/business/CouponSelect/index.vue';
  import JdProjectSelector from 'remoteApp/JDProjectSelector';
  import type {
    MpSendDetail,
    MpSendRecipient,
    MpSendRule,
    MpSendTask,
    SaveMpSendParams,
  } from '@/types/mpSend';
  import type { CouponSelectItem } from '@/types/couponSelect';
  import type { CardVoucherRuleOrgDTO, OrgNodeType } from '@/types/couponTemplate';
  import {
    VOUCHER_TYPE_MAP,
    VOUCHER_TYPE_OPTIONS,
  } from '@/components/business/CouponSelect/constants';
  import { pickTenantQuery } from '@/utils/routeQuery';
  import { checkPermission } from '@/utils/permission';
  import {
    MP_SEND_STATE,
    MP_SEND_STATE_MAP,
    MP_SEND_STATE_OPTIONS,
    canShowMpSendDetail,
    EDITOR_RECIPIENT_PAGE_SIZE,
    ORG_TYPE_MAP,
    calcLocalStoreCount,
  } from './constants';

  defineOptions({ name: 'MpSendList' });
  definePage({
    name: 'MpSendList',
    path: '/mpSend/List',
    meta: { title: '后台发券', permission: ['mpv_CV_MPPutInCouponList'] },
  });
  const route = useRoute();
  const router = useRouter();
  const loading = ref(false);
  const saving = ref(false);
  const total = ref(0);
  const tableData = ref<MpSendTask[]>([]);
  const endTimeRange = ref<[string, string] | null>(null);
  const query = reactive({
    pageIndex: 1,
    pageSize: 20,
    couponName: '',
    couponRuleNo: '',
    title: '',
    putInState: undefined as number | undefined,
  });
  type EditorRecipient = MpSendRecipient & { UserIDText: string };
  type EditorCoupon = SaveMpSendParams['PutInInfoList'][number] & {
    CouponType: number;
    OrgVerifyList: CardVoucherRuleOrgDTO[];
    StoreOverCount: number;
    TotalStoreCount: number;
  };
  type EditorForm = Omit<SaveMpSendParams, 'InfoList' | 'PutInInfoList'> & {
    InfoList: EditorRecipient[];
    PutInInfoList: EditorCoupon[];
  };
  const emptyForm = (): EditorForm => ({
    MPPICRID: undefined,
    Title: '',
    Desc: '',
    SendNodeType: 3,
    SendNodeId: 0,
    SendNodeName: '',
    InfoList: [],
    PutInInfoList: [],
  });
  const form = reactive(emptyForm());
  const senderTypeLabel = computed(() =>
    form.SendNodeId ? (ORG_TYPE_MAP[form.SendNodeType] ?? '-') : '-'
  );
  const formRef = ref<FormInstance>();
  const editorLoading = ref(false);
  const editorRecipientsLoading = ref(false);
  const editorRecipients = ref<MpSendDetail[]>([]);
  const editorRecipientTotal = ref(0);
  const editorRecipientQuery = reactive({
    pageIndex: 1,
    pageSize: EDITOR_RECIPIENT_PAGE_SIZE,
  });
  const pendingRecipients = ref<EditorRecipient[]>([]);
  const editorMode = ref<'create' | 'edit' | 'view'>('create');
  const isCreateMode = computed(() => editorMode.value === 'create');
  const isEditMode = computed(() => editorMode.value === 'edit');
  const isViewMode = computed(() => editorMode.value === 'view');
  const showPagedRecipients = computed(() => isEditMode.value || isViewMode.value);
  const editorDialogTitle = computed(() => {
    if (isViewMode.value) return '查看后台发券';
    if (isEditMode.value) return '编辑后台发券';
    return '新增后台发券';
  });
  const couponEmptyText = computed(() =>
    isViewMode.value ? '暂无投放券' : '请先选择要投放的券模板'
  );
  /** 投放对象数量：新增看本地列表，编辑/查看看服务端总数 + 待提交新增行 */
  function isFilledRecipient(item: EditorRecipient) {
    return Boolean(item.UserIDText || item.PhoneNumber || item.MenberCard);
  }
  function mapEditorRecipientToApi(item: EditorRecipient): MpSendRecipient {
    return {
      UserID: item.UserIDText ? Number(item.UserIDText) : undefined,
      PhoneNumber: item.PhoneNumber,
      MenberCard: item.MenberCard,
    };
  }
  function mapDetailToApi(detail: MpSendDetail): MpSendRecipient {
    return {
      UserID: detail.userID || undefined,
      PhoneNumber: detail.phoneNumber,
      MenberCard: detail.cardNumber,
    };
  }
  /** 编辑保存需回传已有投放对象 + 待提交新增行，避免 InfoList 为空 */
  async function resolveSaveInfoList(): Promise<MpSendRecipient[]> {
    const pending = pendingRecipients.value.filter(isFilledRecipient).map(mapEditorRecipientToApi);
    if (!isEditMode.value) {
      return form.InfoList.filter(isFilledRecipient).map(mapEditorRecipientToApi);
    }
    if (!form.MPPICRID || editorRecipientTotal.value === 0) {
      return pending;
    }
    const res = await listMpSendDetails({
      pageIndex: 1,
      pageSize: editorRecipientTotal.value,
      MPPICRID: form.MPPICRID,
    });
    return [...res.list.map(mapDetailToApi), ...pending];
  }
  const editorRecipientCount = computed(() => {
    if (isCreateMode.value) {
      return form.InfoList.filter(isFilledRecipient).length;
    }
    return editorRecipientTotal.value + pendingRecipients.value.filter(isFilledRecipient).length;
  });
  /** 本次投放量 = 每人领取量 × 投放对象数量（仅展示，动态计算） */
  function displayLocalStoreCount(epMaxGet: number | undefined) {
    return calcLocalStoreCount(epMaxGet, editorRecipientCount.value);
  }
  const editorVisible = ref(false);
  const couponSelectVisible = ref(false);
  const importingRecipients = ref(false);
  const batchUploadDisabled = computed(() => isCreateMode.value && form.InfoList.length > 0);
  const couponVerifyOrgVisible = ref(false);
  const couponVerifyOrgTitle = ref('券可核销方');
  const couponVerifyOrgList = ref<CardVoucherRuleOrgDTO[]>([]);
  const rules: FormRules = {
    Title: [{ required: true, message: '请输入标题', trigger: 'blur' }],
    SendNodeId: [{ required: true, message: '请选择发券方', trigger: 'change' }],
  };
  function buildParams() {
    return {
      pageIndex: query.pageIndex,
      pageSize: query.pageSize,
      CouponName: query.couponName || undefined,
      CouponRuleNo: query.couponRuleNo || undefined,
      Title: query.title || undefined,
      PutInState: query.putInState,
      PutInTimeEnd_Begin: endTimeRange.value?.[0],
      PutInTimeEnd_End: endTimeRange.value?.[1],
    };
  }
  async function fetchList() {
    loading.value = true;
    try {
      const res = await listMpSends(buildParams());
      tableData.value = res.list;
      total.value = res.total;
    } catch (error: unknown) {
      ElMessage.error(error instanceof Error ? error.message : '查询后台发券任务失败');
    } finally {
      loading.value = false;
    }
  }
  function handleSearch() {
    query.pageIndex = 1;
    fetchList();
  }
  function handleSizeChange() {
    query.pageIndex = 1;
    fetchList();
  }
  function handleReset() {
    Object.assign(query, {
      pageIndex: 1,
      pageSize: 20,
      couponName: '',
      couponRuleNo: '',
      title: '',
      putInState: undefined,
    });
    endTimeRange.value = null;
    fetchList();
  }
  function couponTypeFromName(typeName: string): number {
    return VOUCHER_TYPE_OPTIONS.find(option => option.label === typeName)?.value ?? 0;
  }
  function mapRuleCoupons(coupons: MpSendRule['coupons']): EditorCoupon[] {
    return coupons.map(item => ({
      PICMID: item.PICMID,
      CVRID: item.CVRID,
      CVRName: item.CVRName,
      CVRRuleNo: item.CVRRuleNo,
      StoreCount: item.putInStoreCount || item.StoreCount,
      EPMaxGet: item.EPMaxGet,
      CouponType: couponTypeFromName(item.typeName),
      OrgVerifyList: item.orgVerifyList ?? [],
      StoreOverCount: item.storeOverCount,
      TotalStoreCount: item.StoreCount,
    }));
  }
  function resetEditorRecipients() {
    editorRecipientQuery.pageIndex = 1;
    editorRecipients.value = [];
    editorRecipientTotal.value = 0;
    pendingRecipients.value = [];
  }
  async function fetchEditorRecipients(page = editorRecipientQuery.pageIndex) {
    if (!form.MPPICRID) return;
    editorRecipientQuery.pageIndex = page;
    editorRecipientsLoading.value = true;
    try {
      const res = await listMpSendDetails({
        pageIndex: editorRecipientQuery.pageIndex,
        pageSize: editorRecipientQuery.pageSize,
        MPPICRID: form.MPPICRID,
      });
      editorRecipients.value = res.list;
      editorRecipientTotal.value = res.total;
    } catch (error: unknown) {
      ElMessage.error(error instanceof Error ? error.message : '查询投放对象失败');
    } finally {
      editorRecipientsLoading.value = false;
    }
  }
  async function loadTaskDetail(row: MpSendTask) {
    const rule = await getMpSendRule(row.id);
    form.Title = rule.title;
    form.Desc = rule.desc;
    form.PutInInfoList = mapRuleCoupons(rule.coupons);
    await fetchEditorRecipients(1);
  }
  function initTaskForm(row: MpSendTask) {
    Object.assign(form, emptyForm(), {
      MPPICRID: row.id,
      Title: row.title,
      Desc: row.remark,
      SendNodeId: row.sendNodeId,
      SendNodeName: row.sendNodeName,
      SendNodeType: row.sendNodeType as OrgNodeType,
    });
  }
  function goDetail(row: MpSendTask) {
    router.push({
      path: '/mpSend/Detail',
      query: { ...pickTenantQuery(route.query), id: String(row.id) },
    });
  }
  async function openEditor(row?: MpSendTask) {
    editorMode.value = row ? 'edit' : 'create';
    Object.assign(form, emptyForm());
    if (row) initTaskForm(row);
    resetEditorRecipients();
    editorVisible.value = true;
    if (!row) return;

    editorLoading.value = true;
    try {
      await loadTaskDetail(row);
    } catch (error: unknown) {
      ElMessage.error(error instanceof Error ? error.message : '加载任务详情失败');
      editorVisible.value = false;
    } finally {
      editorLoading.value = false;
    }
  }
  async function openViewer(row: MpSendTask) {
    editorMode.value = 'view';
    initTaskForm(row);
    resetEditorRecipients();
    editorVisible.value = true;
    editorLoading.value = true;
    try {
      await loadTaskDetail(row);
    } catch (error: unknown) {
      ElMessage.error(error instanceof Error ? error.message : '加载任务详情失败');
      editorVisible.value = false;
    } finally {
      editorLoading.value = false;
    }
  }
  const senderSelectorRef = ref();
  const senderSelectorVisible = ref(false);

  type SenderSelectorItem = {
    code?: number;
    id?: number;
    name?: string;
    type?: number;
    nodeType?: number;
    NodeType?: number;
  };

  function unwrapSelectorItems(source: unknown): SenderSelectorItem[] {
    let raw = source;
    if (raw && typeof raw === 'object' && '__v_isRef' in raw) {
      raw = (raw as unknown as { value: unknown }).value;
    }
    if (Array.isArray(raw)) {
      return raw.filter(item => item != null && typeof item === 'object') as SenderSelectorItem[];
    }
    if (raw && typeof raw === 'object') return [raw as SenderSelectorItem];
    return [];
  }

  function handleSenderConfirm(selectedList?: SenderSelectorItem[]) {
    const items = unwrapSelectorItems(selectedList ?? senderSelectorRef.value?.confirmedItems);
    const item = items[0];
    if (item) {
      // valueField="id"：优先取 id，兼容 confirm 仍回传 code 的情况
      form.SendNodeId = Number(item.id ?? item.code) || 0;
      form.SendNodeName = item.name ?? '';
      const nodeType = Number(item.type ?? item.nodeType ?? item.NodeType) || 0;
      if (nodeType) form.SendNodeType = nodeType as OrgNodeType;
    }
    senderSelectorVisible.value = false;
  }
  function addRecipient() {
    if (isEditMode.value) {
      pendingRecipients.value.push({ UserIDText: '', PhoneNumber: '', MenberCard: '' });
      return;
    }
    form.InfoList.push({ UserIDText: '', PhoneNumber: '', MenberCard: '' });
  }
  function downloadTemplate() {
    const link = document.createElement('a');
    link.href = `${envconfig.local}MPPutInCouponTemplate.xlsx`;
    link.download = 'MPPutInCouponTemplate.xlsx';
    link.click();
  }
  async function clearRecipients() {
    if (isEditMode.value) {
      if (!form.MPPICRID) return;
      try {
        await ElMessageBox.confirm('确定清空该任务下全部投放对象吗？此操作不可恢复。', '清空确认', {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning',
        });
      } catch {
        return;
      }
      try {
        await removeAllMpSendRecipients(form.MPPICRID, form.Title);
        pendingRecipients.value = [];
        await fetchEditorRecipients(1);
        ElMessage.success('投放对象已清空');
      } catch (error: unknown) {
        ElMessage.error(error instanceof Error ? error.message : '清空投放对象失败');
      }
      return;
    }
    form.InfoList = [];
  }
  async function handleRemoveEditorRecipient(row: MpSendDetail) {
    if (!form.MPPICRID) return;
    try {
      await ElMessageBox.confirm('确定删除该投放对象吗？', '删除确认', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      });
    } catch {
      return;
    }
    try {
      await removeMpSendRecipient(
        form.MPPICRID,
        row.userID || undefined,
        row.phoneNumber || undefined,
        row.cardNumber || undefined
      );
      ElMessage.success('投放对象已删除');
      if (editorRecipients.value.length === 1 && editorRecipientQuery.pageIndex > 1) {
        await fetchEditorRecipients(editorRecipientQuery.pageIndex - 1);
        return;
      }
      await fetchEditorRecipients();
    } catch (error: unknown) {
      ElMessage.error(error instanceof Error ? error.message : '删除投放对象失败');
    }
  }
  async function handleImportRecipients(uploadFile: UploadFile) {
    if (!uploadFile.raw) return;
    if (batchUploadDisabled.value) {
      ElMessage.warning('已使用添加一行手工录入，不可再批量上传');
      return;
    }
    if (!form.SendNodeId) {
      ElMessage.warning('请先选择发券方');
      return;
    }
    if (!form.Title.trim()) {
      ElMessage.warning('请先填写标题，再上传投放对象');
      return;
    }
    importingRecipients.value = true;
    try {
      const imported = await importMpSendRecipients({
        title: form.Title,
        nodeid: form.SendNodeId,
        mppicrID: form.MPPICRID,
        desc: form.Desc,
        file: uploadFile.raw,
      });
      if (isEditMode.value) {
        if (!imported.length) {
          ElMessage.warning('未导入可用的投放对象');
          return;
        }
        await fetchEditorRecipients(1);
        ElMessage.success(`成功导入 ${imported.length} 个投放对象`);
        return;
      }
      const recipientKeys = new Set(
        form.InfoList.filter(item => item.UserIDText || item.PhoneNumber || item.MenberCard).map(
          item => `${item.UserIDText}|${item.PhoneNumber}|${item.MenberCard}`
        )
      );
      const merged = imported
        .map(item => ({
          UserIDText: item.userID ? String(item.userID) : '',
          PhoneNumber: item.phoneNumber,
          MenberCard: item.cardNumber,
        }))
        .filter(item => {
          const key = `${item.UserIDText}|${item.PhoneNumber}|${item.MenberCard}`;
          if ((!item.UserIDText && !item.PhoneNumber && !item.MenberCard) || recipientKeys.has(key))
            return false;
          recipientKeys.add(key);
          return true;
        });
      if (!merged.length) {
        ElMessage.warning('未导入可用的投放对象');
        return;
      }
      form.InfoList = [
        ...form.InfoList.filter(item => item.UserIDText || item.PhoneNumber || item.MenberCard),
        ...merged,
      ];
      ElMessage.success(`成功导入 ${merged.length} 个投放对象`);
    } catch (error: unknown) {
      ElMessage.error(error instanceof Error ? error.message : '导入投放对象失败');
    } finally {
      importingRecipients.value = false;
    }
  }
  function handleCouponConfirm(rows: CouponSelectItem[]) {
    const current = new Map(form.PutInInfoList.map(item => [item.CVRID, item]));
    const recipientCount = editorRecipientCount.value;
    form.PutInInfoList = rows.map(row => {
      const existing = current.get(row.id);
      const epMaxGet = existing?.EPMaxGet ?? 1;
      return {
        CVRID: row.id,
        CVRName: row.name,
        CVRRuleNo: row.ruleNo,
        StoreCount: calcLocalStoreCount(epMaxGet, recipientCount),
        EPMaxGet: epMaxGet,
        CouponType: row.type,
        OrgVerifyList: row.orgVerifyList ?? [],
        StoreOverCount: row.storeOverCount,
        TotalStoreCount: row.storeCount,
      };
    });
  }
  function showCouponVerifyOrgs(row: EditorCoupon) {
    couponVerifyOrgTitle.value = `券可核销方- ${row.CVRName}`;
    couponVerifyOrgList.value = row.OrgVerifyList;
    couponVerifyOrgVisible.value = true;
  }
  /** 按 parentId 回溯组织路径（仅基于当前弹窗已有节点） */
  function resolveOrgPath(org: CardVoucherRuleOrgDTO): string {
    const byId = new Map<number, CardVoucherRuleOrgDTO>();
    for (const node of couponVerifyOrgList.value) byId.set(node.nodeId, node);

    const names: string[] = [];
    const seen = new Set<number>();
    let current: CardVoucherRuleOrgDTO | undefined = org;
    while (current && !seen.has(current.nodeId)) {
      seen.add(current.nodeId);
      names.unshift(current.nodeName);
      if (!current.parentId) break;
      current = byId.get(current.parentId);
    }
    return names.join(' / ') || org.nodeName;
  }
  async function handleSave() {
    const valid = await formRef.value?.validate().catch(() => false);
    if (!valid || !form.PutInInfoList.length) {
      ElMessage.warning('请完整填写投放对象并选择至少一张券');
      return;
    }
    saving.value = true;
    let recipients: MpSendRecipient[] = [];
    try {
      recipients = await resolveSaveInfoList();
      if (!recipients.length) {
        ElMessage.warning('请完整填写投放对象并选择至少一张券');
        return;
      }
      const putInInfoList = form.PutInInfoList.map(item => ({
        ...item,
        StoreCount: calcLocalStoreCount(item.EPMaxGet, recipients.length),
      }));
      await saveMpSend({
        MPPICRID: form.MPPICRID,
        Title: form.Title,
        Desc: form.Desc,
        SendNodeType: form.SendNodeType,
        SendNodeId: form.SendNodeId,
        SendNodeName: form.SendNodeName,
        InfoList: recipients,
        PutInInfoList: putInInfoList,
      });
      ElMessage.success('任务已保存');
      editorVisible.value = false;
      fetchList();
    } catch (error: unknown) {
      ElMessage.error(error instanceof Error ? error.message : '保存失败');
    } finally {
      saving.value = false;
    }
  }
  async function handleQueue(row: MpSendTask) {
    try {
      await joinMpSendQueue(row.id);
      ElMessage.success('任务已加入投放队列');
      fetchList();
    } catch (error: unknown) {
      ElMessage.error(error instanceof Error ? error.message : '发券失败');
    }
  }
  onMounted(fetchList);
</script>

<style scoped lang="less">
  .action-bar {
    margin-bottom: 16px;
  }
  .mp-send-list {
    padding: 16px;
    .page-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 16px;
      font-size: 18px;
      font-weight: 600;
    }
    .search-bar .filter-control {
      width: 180px;
    }
    .search-actions {
      display: flex;
      gap: 8px;
      margin-top: 8px;
    }
    .table-card {
      margin-top: 12px;
    }
    .table-pagination {
      display: flex;
      justify-content: flex-end;
      margin-top: 16px;
    }
    .editor-form {
      margin-top: 18px;
    }
    .editor-section {
      margin-top: 24px;
      padding: 24px;
      border: 1px solid var(--el-border-color);
      border-radius: 24px;
    }
    .basic-info-section {
      margin-top: 0;
    }
    .basic-info-section .section-title {
      margin-bottom: 16px;
    }
    .section-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      gap: 16px;
      margin: 24px 0 8px;
    }
    .section-title {
      font-size: 15px;
      font-weight: 600;
    }
    .readonly-field {
      display: flex;
      align-items: center;
      min-height: 32px;
      padding: 0 11px;
      color: var(--el-text-color-regular);
      background: var(--el-fill-color-light);
      border: 1px solid var(--el-border-color);
      border-radius: var(--el-border-radius-base);
    }
    .readonly-textarea {
      align-items: flex-start;
      min-height: 64px;
      padding: 8px 11px;
      white-space: pre-wrap;
      word-break: break-word;
    }
    .recipient-section .section-header {
      margin: 0 0 16px;
    }
    .pending-recipients {
      margin-top: 16px;
    }
    .recipient-actions {
      display: flex;
      flex-wrap: wrap;
      align-items: center;
      gap: 8px;
    }
    .helper {
      margin: 0 0 8px;
      color: var(--el-text-color-secondary);
      font-size: 13px;
    }
    .coupon-section {
      margin-top: 24px;
      padding: 24px;
      border: 1px solid var(--el-border-color);
      border-radius: 24px;
    }
    .coupon-section-header {
      margin: 0 0 16px;
    }
    .coupon-section-header .helper {
      margin: 4px 0 0;
    }
  }

  /* append-to-body 弹窗不在 .mp-send-list 内，样式需顶层声明（对齐 couponDetail/List） */
  .org-detail-body {
    max-height: 420px;
    overflow-y: auto;
  }

  .org-detail-list {
    display: flex;
    flex-direction: column;
    gap: 12px;
  }

  .org-detail-card {
    border: 1px solid #e2e8f0;
    border-radius: 12px;
    background: #f8fafc;
    padding: 12px 16px;
  }

  .org-detail-card-head {
    display: flex;
    align-items: center;
    gap: 8px;
    margin-bottom: 4px;
  }

  .org-detail-icon {
    flex-shrink: 0;
    font-size: 16px;
    color: #0ea5e9;
  }

  .org-detail-name {
    font-weight: 500;
    color: #1e293b;
  }

  .org-detail-type {
    flex-shrink: 0;
    border-radius: 4px;
    background: #e2e8f0;
    padding: 2px 6px;
    font-size: 10px;
    line-height: 1.4;
    color: #475569;
  }

  .org-detail-path {
    font-size: 12px;
    line-height: 20px;
    color: #64748b;
  }

  .org-detail-empty {
    border: 1px dashed #e2e8f0;
    border-radius: 12px;
    background: #f8fafc;
    padding: 32px 16px;
    text-align: center;
    font-size: 14px;
    color: #64748b;
  }
</style>
