<route lang="json">
{
  "name": "accountChangeList",
  "meta": {
    "auth": true,
    "title": "值账户变更明细"
  }
}
</route>

<template>
  <div class="page-main">
    <!-- 页面头部 -->
    <div class="page-header">
      <h2>值账户变更明细</h2>
      <accountTree @change-account="changeAccount" />
    </div>

    <!-- 筛选条件 -->
    <div class="filter-bar">
      <el-form :model="searchForm" label-width="110px">
        <el-row :gutter="16">
          <el-col :span="8">
            <el-form-item label="账户ID">
              <el-input v-model="searchForm.accountTid" placeholder="请输入账户ID" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="账户OwnerID">
              <el-input v-model="searchForm.accountOwnerId" placeholder="请输入账户OwnerID" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="账户OwnerTid">
              <el-input v-model="searchForm.accountOwnerTid" placeholder="请输入账户OwnerTid" clearable />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="项目">
              <el-select
                v-model="searchForm.project"
                placeholder="请选择项目"
                clearable
                style="width: 100%"
                :loading="projectListLoading"
              >
                <el-option
                  v-for="item in projectList"
                  :key="item.value"
                  :label="item.label"
                  :value="item.value"
                />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="变更发生时间">
              <el-date-picker
                v-model="searchForm.changeTimeRange"
                type="datetimerange"
                range-separator="~"
                start-placeholder="开始时间"
                end-placeholder="结束时间"
                value-format="YYYY-MM-DD HH:mm:ss"
                style="width: 100%"
              />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="业务动作">
              <el-select v-model="searchForm.bizAction" placeholder="请选择业务动作" clearable style="width: 100%">
                <el-option label="发放" value="ISSUE" />
                <el-option label="扣减" value="DEDUCT" />
                <el-option label="生效" value="EFFECTIVE" />
                <el-option label="撤销发放" value="REVOKE_ISSUE" />
                <el-option label="撤销扣减" value="REVOKE_DEDUCT" />
                <el-option label="冻结" value="FREEZE" />
                <el-option label="解冻" value="UNFREEZE" />
                <el-option label="重算更新" value="RECALC" />
                <el-option label="过期" value="EXPIRE" />
                <el-option label="延期" value="POSTPONE" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="状态">
              <el-select v-model="searchForm.transStatus" placeholder="请选择状态" clearable style="width: 100%">
                <el-option label="成功" value="SUCCESS" />
                <el-option label="处理中" value="PROCESSING" />
                <el-option label="失败" value="FAILED" />
                <el-option label="已取消" value="CANCELLED" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="变动方式">
              <el-select v-model="searchForm.changeMethod" placeholder="请选择变动方式" clearable style="width: 100%">
                <el-option label="接口" value="API" />
                <el-option label="规则" value="RULE" />
                <el-option label="手动调整" value="MANUAL" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="24" style="text-align: right">
            <el-form-item>
              <el-button v-if="checkPermission('API_va_account_txn_history_page')" type="primary" @click="handleSearch" icon="Search">查询</el-button>
              <el-button v-if="checkPermission('API_va_account_txn_history_page')" @click="handleReset" icon="Refresh">重置</el-button>
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
    </div>

    <!-- 明细列表 -->
    <div class="table-container">
      <div class="table-header">
        <span class="table-title">变更明细列表</span>
        <div class="table-actions">
          <el-button v-if="checkPermission('API_va_account_txn_history_page')" :loading="exportLoading" @click="handleExport">导出</el-button>
        </div>
      </div>
      <el-table :data="tableData.data" border stripe>
        <el-table-column label="明细id" prop="id" min-width="180" />
        <el-table-column label="账户ID" prop="accountTid" min-width="180" show-overflow-tooltip />
        <el-table-column label="账户OwnerID" prop="accountOwnerId" min-width="120" />
        <el-table-column label="账户OwnerTid" prop="accountOwnerTid" min-width="180" show-overflow-tooltip/>
        <el-table-column label="项目" prop="projectName" min-width="120" />
        <el-table-column label="变动值" prop="allowedAmount" min-width="100">
          <template #default="{ row }">
            <span :class="changeValueClass(row.transType, row.transTypeName)">
              {{ formatChangeValue(row.transType, row.transTypeName, row.allowedAmount) }}
            </span>
          </template>
        </el-table-column>
        <el-table-column label="变更发生时间" prop="changeTime" min-width="180" />
        <el-table-column label="过期时间" prop="expireTimeAfter" min-width="180" />
        <el-table-column label="业务动作" prop="transType" min-width="110">
          <template #default="{ row }">
            <el-tag :type="bizActionTagType(row.transType, row.transTypeName)" size="small">
              {{ row.transTypeName || bizActionLabel(row.transType) }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="状态" prop="transStatus" min-width="100">
          <template #default="{ row }">
            <el-tag :type="txnStatusTagType(row.transStatus)" size="small">
              {{ row.txnStatusName }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="变更业务类型" prop="bizTypeName" min-width="130" />
        <el-table-column label="关联业务ID" prop="bizId" min-width="140" />
        <el-table-column label="业务描述" prop="businessDesc" min-width="150" show-overflow-tooltip />
        <el-table-column label="备注" prop="remark" min-width="150" show-overflow-tooltip />
        <el-table-column label="操作人" prop="operatorName" min-width="130" />
        <el-table-column label="变动后总账户值" prop="balanceAfter" min-width="170" />
        <el-table-column label="变动后总可用账户值" prop="afterAvailableValue" min-width="170" />
        <el-table-column label="变动后总冻结账户值" prop="afterFrozenValue" min-width="170" />
        <el-table-column label="变动后总待生效账户值" prop="afterPendingValue" min-width="180" />
        <el-table-column label="操作" fixed="right" width="150">
          <template #default="{ row }">
            <el-button v-if="checkPermission('API_value_bonus_tracing')" type="primary" link @click="handleViewDetail(row)">查看变更详情</el-button>
          </template>
        </el-table-column>
      </el-table>

      <!-- 分页 -->
      <div class="pagination-wrap">
        <el-pagination
          v-model:current-page="tableData.pageIndex"
          v-model:page-size="tableData.pageSize"
          :total="tableData.total"
          :page-sizes="[10, 20, 50, 100]"
          layout="total, sizes, prev, pager, next, jumper"
          @size-change="fetchList"
          @current-change="fetchList"
        />
      </div>
    </div>

    <!-- 变更明细详情弹框 -->
    <el-dialog v-model="detailDialogVisible" title="变更明细详情" width="900px" :close-on-click-modal="false">
      <el-tabs v-model="detailActiveTab" class="detail-tabs">
        <el-tab-pane label="变更详情" name="detail">
      <div v-if="currentDetail" class="detail-content">
        <!-- 发放动作且具备更正权限时显示更正链接 -->
        <div v-if="isIssueAction && checkPermission('API_va_recalculate_update')" class="detail-action-bar">
          <span class="change-link" @click="handleOpenChangeIssue">更正</span>
        </div>
        <!-- 第一块：基本信息 -->
        <div class="detail-section">
          <div class="detail-section-title">基本信息</div>
          <el-row :gutter="16">
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">明细ID</span>
                <span class="detail-value">{{ currentDetail.id ?? '-' }}</span>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">流水号</span>
                <span class="detail-value">{{ currentDetail.transNo ?? '-' }}</span>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">账户ID</span>
                <span class="detail-value">{{ currentDetail.accountTid ?? '-' }}</span>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">账户OwnerID</span>
                <span class="detail-value">{{ currentDetail.accountOwnerId ?? '-' }}</span>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">状态</span>
                <el-tag :type="txnStatusTagType(currentDetail.transStatus)" size="small">
                  {{ currentDetail.txnStatusName || currentDetail.transStatus || '-' }}
                </el-tag>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">变动方式</span>
                <span class="detail-value">{{ currentDetail.changeMethodName || changeMethodLabel(currentDetail.changeMethod) }}</span>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">变更发生时间</span>
                <span class="detail-value">{{ currentDetail.changeTime ?? '-' }}</span>
             </div>
            </el-col>
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">创建时间</span>
                <span class="detail-value">{{ currentDetail.createTime ?? '-' }}</span>
              </div>
            </el-col>
          </el-row>
        </div>

        <!-- 第二块：账户变动 -->
        <div class="detail-section">
          <div class="detail-section-title">账户变动</div>
          <el-row :gutter="16">
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">业务动作</span>
                <el-tag :type="bizActionTagType(currentDetail.transType, currentDetail.transTypeName)" size="small">
                  {{ currentDetail.transTypeName || bizActionLabel(currentDetail.transType) }}
                </el-tag>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">变动值（请求值）</span>
                <span :class="changeValueClass(currentDetail.transType, currentDetail.transTypeName)">
                  {{ formatChangeValue(currentDetail.transType, currentDetail.transTypeName, currentDetail.transAmount) }}
                </span>
              </div>
            </el-col>
            <el-col v-if="isRecalcAction" :span="12">
              <div class="detail-item">
                <span class="detail-label">更正前发放值</span>
                <span class="detail-value">{{ currentDetail.transAmountBefore ?? '-' }}</span>
              </div>
            </el-col>
            <!-- 占位：保持后续行「左前右后」的成对排版（变动前生效时间|变动后生效时间 同行） -->
            <el-col v-if="isRecalcAction" :span="12" />
            <el-col v-if="isRecalcAction" :span="12">
              <div class="detail-item">
                <span class="detail-label">变动前生效时间</span>
                <span class="detail-value">{{ currentDetail.effectiveTimeBefore ?? '-' }}</span>
              </div>
            </el-col>
            <el-col v-if="isRecalcAction" :span="12">
              <div class="detail-item">
                <span class="detail-label">变动后生效时间</span>
                <span class="detail-value">{{ currentDetail.effectiveTimeAfter ?? '-' }}</span>
              </div>
            </el-col>
            <el-col v-if="isRecalcAction" :span="12">
              <div class="detail-item">
                <span class="detail-label">变动前失效时间</span>
                <span class="detail-value">{{ currentDetail.expireTimeBefore ?? '-' }}</span>
              </div>
            </el-col>
            <el-col v-if="isRecalcAction" :span="12">
              <div class="detail-item">
                <span class="detail-label">变动后失效时间</span>
                <span class="detail-value">{{ currentDetail.expireTimeAfter ?? currentDetail.expireTimeBefore ?? '-' }}</span>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">变动前余额</span>
                <span class="detail-value">{{ currentDetail.balanceBefore ?? '-' }}</span>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">变动后余额</span>
                <span class="detail-value">{{ currentDetail.balanceAfter ?? '-' }}</span>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">变动前可用</span>
                <span class="detail-value">{{ currentDetail.beforeAvailableValue ?? '-' }}</span>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">变动后可用</span>
                <span class="detail-value">{{ currentDetail.afterAvailableValue ?? '-' }}</span>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">变动前冻结</span>
                <span class="detail-value">{{ currentDetail.beforeFrozenValue ?? '-' }}</span>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">变动后冻结</span>
                <span class="detail-value">{{ currentDetail.afterFrozenValue ?? '-' }}</span>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">变动前待生效</span>
                <span class="detail-value">{{ currentDetail.beforePendingValue ?? '-' }}</span>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">变动后待生效</span>
                <span class="detail-value">{{ currentDetail.afterPendingValue ?? '-' }}</span>
              </div>
            </el-col>
          </el-row>
        </div>

        <!-- 第三块：业务与规则 -->
        <div class="detail-section">
          <div class="detail-section-title">业务与规则</div>
          <el-row :gutter="16">
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">项目</span>
                <span class="detail-value">{{ currentDetail.projectName || currentDetail.projectId || '-' }}</span>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">业务类型</span>
                <span class="detail-value">{{ currentDetail.bizTypeName ?? '-' }}</span>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">业务ID</span>
                <span class="detail-value">{{ currentDetail.bizId ?? '-' }}</span>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">业务描述</span>
                <span class="detail-value">{{ currentDetail.businessDesc ?? '-' }}</span>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">变动分类</span>
                <span class="detail-value">{{ currentDetail.pointsChangeType ?? '-' }}</span>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">关联订单号</span>
                <span class="detail-value">{{ currentDetail.relatedOrderNo ?? '-' }}</span>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">触发时机</span>
                <span class="detail-value">{{ currentDetail.triggerEvent ?? '-' }}</span>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">触发规则ID</span>
                <span class="detail-value">{{ currentDetail.ruleId ?? '-' }}</span>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">操作人</span>
                <span class="detail-value">
                  {{ currentDetail.operatorName || '-' }}
                  <template v-if="currentDetail.operatorId">（ID：{{ currentDetail.operatorId }}）</template>
                </span>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="detail-item">
                <span class="detail-label">备注</span>
                <span class="detail-value">{{ currentDetail.remark || '-' }}</span>
              </div>
            </el-col>
          </el-row>
        </div>
      </div>
        </el-tab-pane>

        <el-tab-pane label="追溯信息" name="trace">
          <div class="trace-content">
            <!-- 表格1：明细变更记录 -->
            <div class="trace-section">
              <div class="trace-section-title">明细变更记录</div>
              <el-table :data="traceChangeRecords" border stripe size="small">
                <el-table-column label="变更记录ID" prop="transId" min-width="160" />
                <el-table-column label="动作类型" prop="transType" min-width="110">
                  <template #default="{ row }">
                    <el-tag :type="bizActionTagType(row.transType, row.transTypeName)" size="small">
                      {{ row.transTypeName || bizActionLabel(row.transType) }}
                    </el-tag>
                  </template>
                </el-table-column>
                <el-table-column label="变动值" prop="transAmount" min-width="100">
                  <template #default="{ row }">
                    <span :class="changeValueClass(row.transType, row.transTypeName)">
                      {{ formatChangeValue(row.transType, row.transTypeName, row.transAmount) }}
                    </span>
                  </template>
                </el-table-column>
                <el-table-column label="业务类型" prop="businessTypeName" min-width="130" />
                <el-table-column label="过期时间" prop="expireTimeAfter" min-width="130" />
                <el-table-column label="变动发生时间" prop="changeTime" min-width="170" />
                <el-table-column label="操作人" prop="operator" min-width="120" />
              </el-table>
            </div>

            <!-- 表格2：积分溯源 -->
            <div v-if="showPointTrace" class="trace-section">
              <div class="trace-section-header">
                <span class="trace-section-title">
                  {{ isIssueLikeAction ? '去向追踪' : '来源溯源' }}
                </span>
                <div v-if="isIssueLikeAction" class="trace-remain">
                  <span class="trace-remain-item">可用余额：<span class="trace-remain-value">{{ pointTraceRemainAvailable ?? '-' }}</span></span>
                  <span class="trace-remain-item">冻结余额：<span class="trace-remain-value">{{ pointTraceFrozenBalance ?? '-' }}</span></span>
                  <span class="trace-remain-item">待生效余额：<span class="trace-remain-value">{{ pointTracePendingBalance ?? '-' }}</span></span>
                </div>
              </div>
              <el-table :data="pointTraceRecords" border stripe size="small">
                <el-table-column label="溯源类型" prop="traceTypeName" min-width="120">
                  <template #default="{ row }">
                    {{ row.traceTypeName || traceTypeLabel(row.traceType) }}
                  </template>
                </el-table-column>
                <el-table-column label="实际对应扣减数额" prop="settlementAmount" min-width="150">
                  <template #default="{ row }">
                    <span :class="traceAmountClass(row.traceType)">
                      {{ formatTraceAmount(row.traceType, row.settlementAmount) }}
                    </span>
                  </template>
                </el-table-column>
                <el-table-column label="关联变更记录ID" prop="relatedTransId" min-width="160" />
                <el-table-column label="关联记录业务类型" prop="businessTypeName" min-width="150" />
                <el-table-column label="变动发生时间" prop="changeTime" min-width="170" />
                <el-table-column label="操作人" prop="operator" min-width="120" />
              </el-table>
            </div>

            <!-- 表格3：冻结积分的构成与去向（仅冻结/解冻类动作展示，粗口径） -->
            <div v-if="isFreezeLikeAction" class="trace-section">
              <div class="trace-section-header">
                <span class="trace-section-title">冻结积分的构成与去向</span>
                <div class="trace-remain">
                  <span class="trace-remain-item">本笔冻结总额：<span class="trace-remain-value">{{ frozenTotal ?? '-' }}</span></span>
                  <span class="trace-remain-item">已解冻：<span class="trace-remain-value">{{ frozenUnfrozenTotal ?? '-' }}</span></span>
                  <span class="trace-remain-item">仍冻结：<span class="trace-remain-value">{{ frozenRemainTotal ?? '-' }}</span></span>
                  <span class="trace-remain-item">关联批次被借扣：<span class="trace-remain-value">{{ frozenOffsetTotal ?? '-' }}</span></span>
                </div>
              </div>
              <el-table :data="frozenComposition" border stripe size="small">
                <el-table-column label="来源发放变更记录ID" prop="sourceTransId" min-width="160" />
                <el-table-column label="来源发放业务类型" prop="sourceBusinessTypeName" min-width="130" />
                <el-table-column label="来源发放时间" prop="sourceChangeTime" min-width="170" />
                <el-table-column label="冻结数额" prop="frozenAmount" min-width="110" />
                <el-table-column label="已解冻数额" prop="unfrozenAmount" min-width="110" />
              </el-table>
            </div>
          </div>
        </el-tab-pane>
      </el-tabs>
      <template #footer>
        <el-button @click="detailDialogVisible = false">关闭</el-button>
      </template>
    </el-dialog>
    <!-- 更正发放明细弹框 -->
    <el-dialog v-model="changeIssueDialogVisible" title="更正发放明细" width="620px" :close-on-click-modal="false" append-to-body>
      <el-form ref="changeIssueFormRef" :model="changeIssueForm" :rules="changeIssueRules" label-width="0">
        <div class="change-field-item">
          <el-checkbox v-model="changeIssueForm.transAmountChecked" class="change-checkbox" />
          <div class="change-field-body">
            <div class="change-field-label">变更发放值<span class="change-field-origin">（原值：{{ formatChangeValue(currentDetail?.transType, currentDetail?.transTypeName, currentDetail?.allowedAmount ?? currentDetail?.transAmount) }}）</span></div>
            <el-input-number
              v-model="changeIssueForm.transAmount"
              :disabled="!changeIssueForm.transAmountChecked"
              :min="0"
              :controls="false"
              placeholder="请输入变更发放值"
              style="width: 300px"
            />
          </div>
        </div>
        <div class="change-field-item">
          <el-checkbox
            v-model="changeIssueForm.effectiveTimeChecked"
            class="change-checkbox"
            :disabled="effectiveTimeLocked"
          />
          <div class="change-field-body">
            <div class="change-field-label">
              变更生效时间<span class="change-field-origin">（原值：{{ currentDetail?.effectiveTime ?? '-' }}）</span>
              <span v-if="effectiveTimeLocked" class="change-field-origin change-field-locked">生效时间已过，不可修改</span>
            </div>
            <el-tooltip
              content="当前生效时间已早于当前时间（已生效/已到点），不允许再修改生效时间"
              :disabled="!effectiveTimeLocked"
              placement="top"
            >
              <el-date-picker
                v-model="changeIssueForm.effectiveTime"
                type="datetime"
                placeholder="请选择生效时间"
                value-format="YYYY-MM-DD HH:mm:ss"
                :disabled="!changeIssueForm.effectiveTimeChecked || effectiveTimeLocked"
                style="width: 300px"
              />
            </el-tooltip>
          </div>
        </div>
        <div class="change-field-item">
          <el-checkbox v-model="changeIssueForm.expireTimeChecked" class="change-checkbox" />
          <div class="change-field-body">
            <div class="change-field-label">变更失效时间<span class="change-field-origin">（原值：{{ currentDetail?.expireTime ?? '-' }}）</span></div>
            <el-date-picker
              v-model="changeIssueForm.expireTime"
              type="datetime"
              placeholder="请选择失效时间"
              value-format="YYYY-MM-DD HH:mm:ss"
              :default-time="new Date(2000, 1, 1, 23, 59, 59)"
              :disabled="!changeIssueForm.expireTimeChecked"
              style="width: 300px"
              @change="validateExpireTime"
            />
          </div>
        </div>
        <el-divider style="margin: 12px 0 18px" />
        <div class="change-field-item change-field-item--full">
          <div class="change-field-body">
            <div class="change-field-label change-field-label--required">更正备注</div>
            <el-form-item prop="correctionRemark" style="margin-bottom: 0">
              <el-input
                v-model="changeIssueForm.correctionRemark"
                type="textarea"
                :rows="3"
                placeholder="请填写更正原因"
              />
            </el-form-item>
          </div>
        </div>
      </el-form>
      <template #footer>
        <el-button @click="changeIssueDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="changeIssueLoading" @click="handleSubmitChangeIssue">确认更正</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted, watch } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import accountTree from '../components/accountTree.vue'
import { postValueAccountTnHistoryPage, postValueBonusTracing, postBusinessScopeProjectList, postValueAccountRecalculateUpdate } from '@/api/operation/account'
import checkPermission from '@/utils/permission'
import storGlobal from '@/stores'
const route = useRoute()
const loading = ref(false)

const globalStore = storGlobal()

// 项目下拉列表
const projectList = ref<{ label: string; value: number }[]>([])
const projectListLoading = ref(false)

const fetchProjectList = async () => {
  projectListLoading.value = true
  try {
    const res = await postBusinessScopeProjectList({
      mode: 'VALUE_ACCOUNT',
      configId: checkAccount.vaSettingId
    })
    const list = res?.data?.projectList ?? []
    projectList.value = list.map((item: any) => ({
      label: item.projectName ?? String(item.projectId),
      value: item.projectId
    }))
  } catch (e) {
    console.error('获取项目列表失败', e)
  } finally {
    projectListLoading.value = false
  }
}

// 从列表页跳转时携带的账户主键 ID：仅作为进入页面时的初始过滤上下文，
// 用户改动「账户ID」筛选框、切换体系或点重置后即解除，避免隐藏条件一直限定原账户，
// 导致清空筛选后按其他条件（OwnerID/其他账户TID 等）查询永远搜不到结果
const initialVaAccountDbId = route.query.vaAccountDbId ? Number(route.query.vaAccountDbId) : null
// URL 进入时回填到「账户ID」筛选框的账户TID，用于判定用户是否改动过该筛选
const initialAccountTid = route.query.accountTid ? String(route.query.accountTid) : null
// 当前是否仍锁定 URL 进入时指定的账户（锁定期间查询携带 accountId）
const lockedAccountId = ref<number | null>(initialVaAccountDbId)
// 标记是否已从 query 初始化过筛选参数（仅首次生效）
const queryInitialized = ref(false)

// accountTree 选中账户上下文（progId / vaSettingId）
const checkAccount = reactive({
  progId: null as number | null,
  vaSettingId: null as number | null
})

// 筛选表单（与接口入参对齐）
const searchForm = reactive({
  accountTid: null as string | null,
  accountOwnerId: null as number | null,
  accountOwnerTid: null as string | null,
  project: null as number | null,
  bizAction: null as string | null,
  transStatus: null as string | null,
  changeMethod: null as string | null,
  changeTimeRange: null as [string, string] | null
})

// 账户ID筛选框一旦偏离 URL 进入时的值（用户清空或改查其他账户），解除初始账户锁定
watch(
  () => searchForm.accountTid,
  (val) => {
    if (val !== initialAccountTid) {
      lockedAccountId.value = null
    }
  }
)

// 列表数据
const tableData = reactive<{
  pageIndex: number
  pageSize: number
  total: number
  data: any[]
}>({
  pageIndex: 1,
  pageSize: 20,
  total: 0,
  data: []
})

// 详情弹框
const detailDialogVisible = ref(false)
const currentDetail = ref<any>(null)
const detailActiveTab = ref<'detail' | 'trace'>('detail')

// 追溯信息数据
const traceLoading = ref(false)
// 表1：明细变更记录
const traceChangeRecords = ref<any[]>([])
// 表2：积分溯源
const pointTraceRecords = ref<any[]>([])
// 本笔发放剩余可用（仅"发放类"动作展示）
const pointTraceRemainAvailable = ref<number | string | null>(null)
const pointTraceFrozenBalance = ref<number | string | null>(null)
const pointTracePendingBalance = ref<number | string | null>(null)
// 表3：冻结积分的构成与去向（仅冻结/解冻类动作有值，粗口径）
const frozenComposition = ref<any[]>([])
const frozenTotal = ref<number | null>(null)
const frozenUnfrozenTotal = ref<number | null>(null)
const frozenRemainTotal = ref<number | null>(null)
const frozenOffsetTotal = ref<number | null>(null)

// 发放类动作（发放、生效、撤销发放、重算更新）
const ISSUE_LIKE_ACTIONS = ['ISSUE', 'EFFECTIVE', 'REVOKE_ISSUE', 'RECALC']
const ISSUE_LIKE_NAMES = ['发放', '生效', '撤销发放', '重算更新']
// 扣减类动作（扣减、撤销扣减）
const DEDUCT_LIKE_ACTIONS = ['DEDUCT', 'REVOKE_DEDUCT']
const DEDUCT_LIKE_NAMES = ['扣减', '撤销扣减']
// 冻结类动作（冻结、解冻）
const FREEZE_LIKE_ACTIONS = ['FREEZE', 'UNFREEZE']
const FREEZE_LIKE_NAMES = ['冻结', '解冻']

const isIssueLikeAction = computed(() => {
  const a = currentDetail.value?.transType || ''
  const n = currentDetail.value?.transTypeName || ''
  return ISSUE_LIKE_ACTIONS.includes(a) || ISSUE_LIKE_NAMES.includes(n)
})

const isDeductLikeAction = computed(() => {
  const a = currentDetail.value?.transType || ''
  const n = currentDetail.value?.transTypeName || ''
  return DEDUCT_LIKE_ACTIONS.includes(a) || DEDUCT_LIKE_NAMES.includes(n)
})

const isFreezeLikeAction = computed(() => {
  const a = currentDetail.value?.transType || ''
  const n = currentDetail.value?.transTypeName || ''
  return FREEZE_LIKE_ACTIONS.includes(a) || FREEZE_LIKE_NAMES.includes(n)
})

// 是否展示积分溯源表格（仅发放类/扣减类，冻结类走独立的「冻结积分的构成与去向」分支）
const showPointTrace = computed(() => isIssueLikeAction.value || isDeductLikeAction.value)



// 溯源类型显示文本（兜底）
const traceTypeLabel = (type: string) => {
  const map: Record<string, string> = {
    ISSUE_OFFSET: '发放冲抵',
    DEDUCT: '扣减',
    REVOKE_ISSUE_RETURN: '撤销发放退回',
    REVOKE_ISSUE_DEDUCT: '撤销发放代扣',
    REVOKE_DEDUCT_RETURN: '撤销扣减退回',
    REVOKE_DEDUCT_OFFSET: '撤销扣减冲抵',
    RE_CALCULATE_RETURN: '重算退回',
    RE_CALCULATE_DEDUCT: '重算代扣',
    UNFREEZE_OFFSET: '解冻冲抵',
    EXPIRE: '过期',
    FREEZE_OFFSET: '生效冲抵',
    FREEZE: '冻结',
    ADJUST: '调整'
  }
  return map[type] || type || '-'
}

// 溯源类型-消耗类（从来源批次划走，显示 -N 红色，与变动值列「扣减红」一致）
const TRACE_CONSUME_TYPES = ['DEDUCT', 'REVOKE_ISSUE_DEDUCT', 'RE_CALCULATE_DEDUCT', 'REVOKE_DEDUCT_OFFSET', 'ISSUE_OFFSET', 'UNFREEZE_OFFSET', 'FREEZE_OFFSET', 'FREEZE', 'EXPIRE']
// 溯源类型-返还类（返还/冲回，显示 +N 绿色，与变动值列「发放绿」一致）
const TRACE_RETURN_TYPES = ['REVOKE_ISSUE_RETURN', 'REVOKE_DEDUCT_RETURN', 'RE_CALCULATE_RETURN']

// 溯源数额样式：消耗类红、返还类绿；ADJUST（调整）及未识别类型不着色
const traceAmountClass = (traceType: string) => {
  const t = traceType || ''
  if (TRACE_CONSUME_TYPES.includes(t)) return 'value-minus'
  if (TRACE_RETURN_TYPES.includes(t)) return 'value-add'
  return ''
}

// 溯源数额文案：后端 settlementAmount 为绝对值，符号按 traceType 决定；
// 消耗类前缀 -、返还类前缀 +，未识别类型原样显示（避免新类型上线后显示误导）
// 数值格式与变动值列 formatChangeValue 一致（绝对值 + 符号前缀）
const formatTraceAmount = (traceType: string, val: number | string | null | undefined) => {
  if (val === null || val === undefined || val === '') return '-'
  const num = Number(val)
  const absStr = Number.isNaN(num) ? String(val) : String(Math.abs(num))
  const t = traceType || ''
  if (TRACE_CONSUME_TYPES.includes(t)) return `-${absStr}`
  if (TRACE_RETURN_TYPES.includes(t)) return `+${absStr}`
  return String(val)
}

// 业务动作标签类型
const bizActionTagType = (action: string, name?: string): 'success' | 'danger' | 'warning' | 'info' | '' => {
  const map: Record<string, 'success' | 'danger' | 'warning' | 'info' | ''> = {
    ISSUE: 'success',
    DEDUCT: 'danger',
    EFFECTIVE: 'success',
    REVOKE_ISSUE: 'warning',
    REVOKE_DEDUCT: 'warning',
    FREEZE: 'info',
    UNFREEZE: 'info',
    RECALC: '',
    EXPIRE: 'warning',
    TRANSFER: 'info',
    POSTPONE: 'info'
  }
  if (action && map[action] !== undefined) return map[action]
  // 中文名兜底（后端可能仅返回 transTypeName）
  const nameMap: Record<string, 'success' | 'danger' | 'warning' | 'info' | ''> = {
    发放: 'success',
    扣减: 'danger',
    生效: 'success',
    撤销发放: 'warning',
    撤销扣减: 'warning',
    冻结: 'info',
    解冻: 'info',
    重算更新: '',
    过期: 'warning',
    转移: 'info'
  }
  return (name && nameMap[name]) || ''
}

// 业务动作显示文本（兜底）
const bizActionLabel = (action: string) => {
  const map: Record<string, string> = {
    ISSUE: '发放',
    DEDUCT: '扣减',
    EFFECTIVE: '生效',
    REVOKE_ISSUE: '撤销发放',
    REVOKE_DEDUCT: '撤销扣减',
    FREEZE: '冻结',
    UNFREEZE: '解冻',
    RECALC: '重算更新',
    EXPIRE: '过期',
    TRANSFER: '转移'
  }
  return map[action] || action
}

// 交易状态标签类型
const txnStatusTagType = (status: string): 'success' | 'danger' | 'warning' | 'info' | '' => {
  const map: Record<string, 'success' | 'danger' | 'warning' | 'info' | ''> = {
    SUCCESS: 'success',
    PROCESSING: 'warning',
    FAILED: 'danger',
    CANCELLED: 'info'
  }
  return map[status] ?? ''
}

// 变动方式显示文本（兜底）
const changeMethodLabel = (method: string) => {
  const map: Record<string, string> = {
    API: '接口',
    RULE: '规则',
    MANUAL: '手动调整'
  }
  return map[method] || method || '-'
}

// 变动值样式：发放/生效/撤销扣减=绿色(+)，扣减/撤销发放=红色(-)，冻结/解冻=黑色
const changeValueClass = (action: string, name?: string) => {
  const a = action || ''
  const n = name || ''
  if (a === 'ISSUE' || n === '发放') return 'value-add'
  if (a === 'EFFECTIVE' || n === '生效') return 'value-add'
  if (a === 'REVOKE_DEDUCT' || n === '撤销扣减') return 'value-add'
  if (a === 'DEDUCT' || n === '扣减') return 'value-minus'
  if (a === 'REVOKE_ISSUE' || n === '撤销发放') return 'value-minus'
  if (a === 'FREEZE' || n === '冻结') return 'value-freeze'
  if (a === 'UNFREEZE' || n === '解冻') return 'value-freeze'
  return ''
}

// 变动值文案：发放/生效/撤销扣减前缀 +，扣减/撤销发放前缀 -，冻结/解冻直接显示数值
const formatChangeValue = (action: string, name: string | undefined, value: number | string | null | undefined) => {
  if (value === null || value === undefined || value === '') return '-'
  const a = action || ''
  const n = name || ''
  // 取绝对数值的字符串表示，避免重复正负号
  const num = Number(value)
  const absStr = Number.isNaN(num) ? String(value) : String(Math.abs(num))
  if (a === 'ISSUE' || n === '发放') return `+${absStr}`
  if (a === 'EFFECTIVE' || n === '生效') return `+${absStr}`
  if (a === 'REVOKE_DEDUCT' || n === '撤销扣减') return `+${absStr}`
  if (a === 'DEDUCT' || n === '扣减') return `-${absStr}`
  if (a === 'REVOKE_ISSUE' || n === '撤销发放') return `-${absStr}`
  if (a === 'FREEZE' || n === '冻结') return absStr
  if (a === 'UNFREEZE' || n === '解冻') return absStr
  return String(value)
}

// 统一构建导出查询参数（字段名与列表接口 fetchList 入参保持一致）
const buildExportParams = () => ({
  loyaltyProgId: checkAccount.progId,
  accountSettingId: checkAccount.vaSettingId,
  accountId: lockedAccountId.value,
  accountTid: searchForm.accountTid || null,
  accountOwnerId: searchForm.accountOwnerId || null,
  accountOwnerTid: searchForm.accountOwnerTid || null,
  projectId: searchForm.project || null,
  bizAction: searchForm.bizAction || null,
  transStatus: searchForm.transStatus || null,
  changeMethod: searchForm.changeMethod || null,
  changeTimeStart: searchForm.changeTimeRange?.[0] || null,
  changeTimeEnd: searchForm.changeTimeRange?.[1] || null
})

const fetchList = async () => {
  // 生效数值账户体系为空（集团无可用体系或未匹配选择）时不发查询，避免无前置参数请求被后端校验拒绝
  if (!checkAccount.progId || !checkAccount.vaSettingId) {
    tableData.data = []
    tableData.total = 0
    return
  }
  loading.value = true
  try {
    const res = await postValueAccountTnHistoryPage({
      loyaltyProgId: checkAccount.progId,
      accountSettingId: checkAccount.vaSettingId,
      accountId: lockedAccountId.value,
      accountTid: searchForm.accountTid || null,
      accountOwnerId: searchForm.accountOwnerId || null,
      accountOwnerTid: searchForm.accountOwnerTid || null,
      projectId: searchForm.project || null,
      bizAction: searchForm.bizAction || null,
      transStatus: searchForm.transStatus || null,
      changeMethod: searchForm.changeMethod || null,
      changeTimeStart: searchForm.changeTimeRange?.[0] || null,
      changeTimeEnd: searchForm.changeTimeRange?.[1] || null,
      pageNum: tableData.pageIndex,
      pageSize: tableData.pageSize
    })
    const bizData = res?.d
    if (bizData?.bizCode === 1) {
      tableData.data = bizData.data?.records ?? []
      tableData.total = bizData.data?.total ?? 0
      tableData.pageIndex = bizData.data?.pageIndex ?? tableData.pageIndex
    } else {
      tableData.data = []
      tableData.total = 0
    }
  } finally {
    loading.value = false
  }
}

const changeAccount = (item: any) => {
  const vaSettingId = item?.id ?? null
  const tree = globalStore.loyaltyProgramValueAccountTree as any[]
  const parent = tree?.find((x) => x.children?.some((c: any) => c.id == vaSettingId))
  checkAccount.progId = parent?.id ?? null
  checkAccount.vaSettingId = vaSettingId
  tableData.pageIndex = 1

  // 首次初始化时，将 query 参数回填到筛选表单并自动查询
  if (!queryInitialized.value) {
    queryInitialized.value = true
    const q = route.query
    if (q.accountTid) searchForm.accountTid = String(q.accountTid)
  }

  // 切换到非进入时的体系后解除账户锁定：账户主键是体系分表内自增 ID，跨体系撞号会错误过滤
  const initialVaSettingId = route.query.accountSettingId ?? route.query.accountId
  if (initialVaSettingId != null && checkAccount.vaSettingId != null && String(checkAccount.vaSettingId) !== String(initialVaSettingId)) {
    lockedAccountId.value = null
  }

  fetchList()
  fetchProjectList()
}

const handleSearch = () => {
  tableData.pageIndex = 1
  fetchList()
}

const handleReset = () => {
  searchForm.accountTid = null
  searchForm.accountOwnerId = null
  searchForm.accountOwnerTid = null
  searchForm.project = null
  searchForm.bizAction = null
  searchForm.transStatus = null
  searchForm.changeMethod = null
  searchForm.changeTimeRange = null
  lockedAccountId.value = null
  tableData.pageIndex = 1
  fetchList()
}

// 查看详情
const handleViewDetail = (row: any) => {
  currentDetail.value = row
  detailActiveTab.value = 'detail'
  // 重置追溯数据
  traceChangeRecords.value = []
  pointTraceRecords.value = []
  pointTraceRemainAvailable.value = null
  pointTraceFrozenBalance.value = null
  pointTracePendingBalance.value = null
  frozenComposition.value = []
  frozenTotal.value = null
  frozenUnfrozenTotal.value = null
  frozenRemainTotal.value = null
  frozenOffsetTotal.value = null
  detailDialogVisible.value = true
  // 加载追溯信息
  fetchTraceInfo(row)
}

// 加载追溯信息
const fetchTraceInfo = async (row: any) => {
  if (!row) return
  traceLoading.value = true
  try {
    const res = await postValueBonusTracing({
      progId: checkAccount.progId,
      accountSettingId: checkAccount.vaSettingId,
      transId: row.id
    })
    const data = res?.data ?? {}
    traceChangeRecords.value = data.changeRecords ?? []
    pointTraceRecords.value = data.settlementRecords ?? []
    pointTraceRemainAvailable.value = data.remainAvailable ?? null
    pointTraceFrozenBalance.value = data.frozenBalance ?? null
    pointTracePendingBalance.value = data.pendingBalance ?? null
    frozenComposition.value = data.frozenComposition ?? []
    frozenTotal.value = data.frozenTotal ?? null
    frozenUnfrozenTotal.value = data.frozenUnfrozenTotal ?? null
    frozenRemainTotal.value = data.frozenRemainTotal ?? null
    frozenOffsetTotal.value = data.frozenOffsetTotal ?? null
  } catch (e) {
    console.error('获取追溯信息失败', e)
  } finally {
    traceLoading.value = false
  }
}

// 是否为「发放」动作（用于显示变更按钮）
const isIssueAction = computed(() => {
  const a = currentDetail.value?.transType || ''
  const n = currentDetail.value?.transTypeName || ''
  return a === 'ISSUE' || n === '发放'
})

// 是否为「更正」动作（用于在账户变动区展示更正前后值与前后生效/失效时间）
const isRecalcAction = computed(() => {
  const a = currentDetail.value?.transType || ''
  const n = currentDetail.value?.transTypeName || ''
  return a === 'RECALC' || n === '更正'
})

// 变更发放明细弹框
const changeIssueDialogVisible = ref(false)
const changeIssueLoading = ref(false)
const changeIssueFormRef = ref<any>(null)

const changeIssueForm = reactive({
  transAmountChecked: false,
  transAmount: null as number | null,
  effectiveTimeChecked: false,
  effectiveTime: null as string | null,
  expireTimeChecked: false,
  expireTime: null as string | null,
  correctionRemark: ''
})

const changeIssueRules = {
  correctionRemark: [{ required: true, message: '请填写更正原因', trigger: 'blur' }]
}

const handleOpenChangeIssue = () => {
  // 重置表单
  changeIssueForm.transAmountChecked = false
  changeIssueForm.transAmount = null
  changeIssueForm.effectiveTimeChecked = false
  changeIssueForm.effectiveTime = currentDetail.value?.effectiveTime ?? null
  changeIssueForm.expireTimeChecked = false
  changeIssueForm.expireTime = currentDetail.value?.expireTime ?? null
  changeIssueForm.correctionRemark = ''
  changeIssueDialogVisible.value = true
}

const validateExpireTime = (val: string | null) => {
  if (!val) return
  const effectiveTime = changeIssueForm.effectiveTime
  if (effectiveTime && val <= effectiveTime) {
    ElMessage.warning('变更失效时间必须在变更生效时间之后')
    changeIssueForm.expireTime = null
  }
}

// 生效时间锁：原明细当前生效时间已早于当前时间（已生效/已到点）时，不允许再修改生效时间（与后端 240807 同口径）
const effectiveTimeLocked = computed(() => {
  const origin = currentDetail.value?.effectiveTime
  if (!origin) return false
  // replace 兼容 Safari 的日期解析
  return new Date(String(origin).replace(/-/g, '/')).getTime() < Date.now()
})

const handleSubmitChangeIssue = async () => {
  try {
    await changeIssueFormRef.value?.validate()
  } catch {
    return
  }
  if (!changeIssueForm.transAmountChecked && !changeIssueForm.effectiveTimeChecked && !changeIssueForm.expireTimeChecked) {
    ElMessage.warning('请至少勾选一项需要变更的字段')
    return
  }
  if (changeIssueForm.transAmountChecked && changeIssueForm.transAmount == null) {
    ElMessage.warning('请填写变更后的发放值')
    return
  }
  if (changeIssueForm.effectiveTimeChecked && !changeIssueForm.effectiveTime) {
    ElMessage.warning('请填写变更后的生效时间')
    return
  }
  if (changeIssueForm.expireTimeChecked && !changeIssueForm.expireTime) {
    ElMessage.warning('请填写变更后的失效时间')
    return
  }
  // 校验失效时间必须在生效时间之后
  if (changeIssueForm.effectiveTimeChecked && changeIssueForm.expireTimeChecked && changeIssueForm.effectiveTime && changeIssueForm.expireTime) {
    if (changeIssueForm.expireTime <= changeIssueForm.effectiveTime) {
      ElMessage.warning('变更失效时间必须在变更生效时间之后')
      return
    }
  }
  // 防御拦截：原生效时间已过点时不允许提交生效时间变更（复选框已禁用，防状态竞争）
  if (changeIssueForm.effectiveTimeChecked && effectiveTimeLocked.value) {
    ElMessage.warning('当前生效时间已过，不允许修改生效时间')
    return
  }
  changeIssueLoading.value = true
  try {
    const params: any = {
      accountSettingId: checkAccount.vaSettingId,
      accountTid: currentDetail.value?.accountTid,
      originalTransId: currentDetail.value?.id,
      businessDesc: changeIssueForm.correctionRemark
    }
    if (changeIssueForm.transAmountChecked && changeIssueForm.transAmount != null) {
      params.transAmount = changeIssueForm.transAmount
    }
    if (changeIssueForm.effectiveTimeChecked && changeIssueForm.effectiveTime) {
      params.effectiveTime = changeIssueForm.effectiveTime
    }
    if (changeIssueForm.expireTimeChecked && changeIssueForm.expireTime) {
      params.expireTime = changeIssueForm.expireTime
    }
    const res = await postValueAccountRecalculateUpdate(params)
    if (res?.data) {
      ElMessage.success('更正发放明细提交成功')
      changeIssueDialogVisible.value = false
      fetchList()
    }
  } catch (e) {
    console.error('更正发放明细失败', e)
  } finally {
    changeIssueLoading.value = false
  }
}

const exportLoading = ref(false)

const handleExport = () => {
  if (!checkAccount.progId || !checkAccount.vaSettingId) {
    ElMessage.warning('请先选择值账户')
    return
  }
  // 导出复用列表接口，追加 ?output=excel 返回文件流，用 window.open 直接下载
  const query = Object.entries(buildExportParams())
    .filter(([, v]) => v !== null && v !== '' && v !== undefined)
    .map(([k, v]) => `${encodeURIComponent(k)}=${encodeURIComponent(v as string | number)}`)
    .join('&')
  exportLoading.value = true
  window.open(`/api/clyops/mp/flow/trigger/API_va_account_txn_history_page?output=excel${query ? `&${query}` : ''}`, '_blank')
  // window.open 为非阻塞行为，无下载完成回调，短延时分摊 loading 态
  setTimeout(() => {
    exportLoading.value = false
  }, 1500)
}
</script>

<style scoped>
.page-header {
  display: flex;
  align-items: center;
  margin-bottom: 16px;
}

.page-main {
  min-height: 100%;
  padding-bottom: 24px;
}

.filter-bar {
  background: #fff;
  padding: 16px 20px 0;
  border-radius: 10px;
  margin-bottom: 16px;
  box-shadow: 0 4px 16px rgba(31, 35, 41, 0.06);
}

.table-container {
  background: #fff;
  border-radius: 10px;
  padding: 16px 20px;
  box-shadow: 0 4px 16px rgba(31, 35, 41, 0.06);
}

.table-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 16px;
}

.table-title {
  font-size: 15px;
  font-weight: 600;
  color: #303133;
}

.table-actions {
  display: flex;
  gap: 8px;
}

.pagination-wrap {
  display: flex;
  justify-content: flex-end;
  margin-top: 16px;
}

.value-add {
  color: #67c23a;
  font-weight: 600;
}

.value-minus {
  color: #f56c6c;
  font-weight: 600;
}

.value-freeze {
  color: #303133;
  font-weight: 600;
}

.detail-content {
  max-height: 60vh;
  overflow-x: hidden;
  overflow-y: auto;
  padding-right: 4px;
}

.detail-section {
  margin-bottom: 20px;
}

.detail-section:last-child {
  margin-bottom: 0;
}

.detail-section-title {
  font-size: 14px;
  font-weight: 600;
  color: #303133;
  margin-bottom: 14px;
  padding-left: 10px;
  border-left: 3px solid #409eff;
}

.detail-item {
  display: flex;
  flex-direction: column;
  align-items: flex-start;
  gap: 4px;
  margin-bottom: 14px;
}

.detail-label {
  font-size: 12px;
  color: #909399;
}

.detail-value {
  font-size: 14px;
  color: #303133;
}

.detail-tabs {
  margin-top: -8px;
}

.trace-content {
  max-height: 60vh;
  overflow-y: auto;
  padding-right: 4px;
}

.trace-section {
  margin-bottom: 20px;
}

.trace-section:last-child {
  margin-bottom: 0;
}

.trace-section-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 10px;
}

.trace-section-title {
  font-size: 14px;
  font-weight: 600;
  color: #303133;
  padding-left: 10px;
  border-left: 3px solid #409eff;
  margin-bottom: 10px;
}

.trace-section-header .trace-section-title {
  margin-bottom: 0;
}

.trace-remain {
  display: flex;
  gap: 16px;
  font-size: 13px;
  color: #606266;
}

/* 表头提示图标（粗口径说明） */
.header-tip-icon {
  margin-left: 4px;
  vertical-align: middle;
  color: #909399;
  cursor: help;
}

.trace-remain-item {
  white-space: nowrap;
}

.trace-remain-value {
  color: #409eff;
  font-weight: 600;
  margin-left: 4px;
}

.detail-action-bar {
  display: flex;
  justify-content: flex-end;
  margin-bottom: 12px;
}

.change-link {
  color: #409eff;
  text-decoration: underline;
  cursor: pointer;
  font-size: 14px;
  margin-right: 10px;
}

.change-link:hover {
  color: #66b1ff;
}

.change-field-item {
  display: flex;
  align-items: flex-start;
  gap: 12px;
  margin-bottom: 18px;
}

.change-field-item--full {
  padding-left: 32px;
}

.change-checkbox {
  flex-shrink: 0;
  margin-top: -5px;
  line-height: 20px;
}

.change-field-body {
  flex: 1;
  min-width: 0;
}

.change-field-label {
  font-size: 14px;
  color: #303133;
  margin-bottom: 6px;
  font-weight: 500;
}

.change-field-label--required::before {
  content: '*';
  color: #f56c6c;
  margin-right: 4px;
}

.change-field-origin {
  font-size: 12px;
  color: #909399;
  font-weight: 400;
  margin-left: 4px;
}

.change-field-locked {
  color: #e6a23c;
}

.change-field-input {
  width: 100%;
}

.change-field-input.is-disabled {
  opacity: 0.6;
  pointer-events: none;
}
</style>