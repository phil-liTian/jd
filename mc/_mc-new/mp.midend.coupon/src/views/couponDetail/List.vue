<template>
  <div class="coupon-detail-list">
    <el-card shadow="never">
      <h3>券明细</h3>
      <el-divider />
      <div class="search-panel">
        <div class="search-panel-header">
          <span class="search-panel-title">
            <el-icon><Filter /></el-icon>筛选条件
          </span>
          <div class="search-panel-header-actions">
            <el-button link type="primary" @click="advanced = !advanced">
              {{ advanced ? '收起高级筛选' : '展开高级筛选' }}
              <el-icon class="el-icon--right">
                <ArrowDown v-if="!advanced" /><ArrowUp v-else />
              </el-icon>
            </el-button>
          </div>
        </div>

        <el-form class="search-bar" :model="query" label-width="110px" inline>
          <!-- 常驻筛选-->
          <template v-if="!advanced">
            <el-form-item label="券模板编号">
              <el-input v-model="query.ruleNo" placeholder="请输入券模板编号" clearable />
            </el-form-item>
            <el-form-item label="券名称">
              <el-input v-model="query.name" placeholder="请输入券名称" clearable />
            </el-form-item>
            <el-form-item label="券码">
              <el-input v-model="query.vcode" placeholder="请输入券码" clearable />
            </el-form-item>
            <el-form-item label="手机号">
              <el-input v-model="query.mobile" placeholder="请输入手机号" clearable />
            </el-form-item>
            <el-form-item label="UID">
              <el-input v-model="query.userIDInput" placeholder="请输入UID" clearable />
            </el-form-item>
            <el-form-item label="券类型">
              <el-select v-model="query.type" placeholder="全部" clearable class="filter-select">
                <el-option
                  v-for="opt in VOUCHER_TYPE_OPTIONS"
                  :key="opt.value"
                  :label="opt.label"
                  :value="opt.value"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="券状态">
              <el-select v-model="query.state" placeholder="全部" clearable class="filter-select">
                <el-option
                  v-for="opt in COUPON_STATE_OPTIONS"
                  :key="opt.value"
                  :label="opt.label"
                  :value="opt.value"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="券使用状态">
              <el-select
                v-model="query.useState"
                placeholder="全部"
                clearable
                class="filter-select"
              >
                <el-option
                  v-for="opt in USE_STATE_OPTIONS"
                  :key="opt.value"
                  :label="opt.label"
                  :value="opt.value"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="券码来源">
              <el-select
                v-model="query.isThirdVCode"
                placeholder="全部"
                clearable
                class="filter-select"
              >
                <el-option
                  v-for="opt in CODE_SOURCE_OPTIONS"
                  :key="String(opt.value)"
                  :label="opt.label"
                  :value="opt.value"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="券创建方">
              <jd-project-selector
                v-model="query.createNodeId"
                v-model:visible="createNodeSelectorVisible"
                selector-type="project"
                select-mode="single"
                show-trigger
                :trigger-width="180"
                placeholder="请选择券创建方"
                @cancel="createNodeSelectorVisible = false"
              />
            </el-form-item>
            <el-form-item label="券模板可发放方">
              <jd-project-selector
                v-model="query.orgSendNodeId"
                v-model:visible="orgSendNodeSelectorVisible"
                selector-type="project"
                select-mode="single"
                show-trigger
                :trigger-width="180"
                placeholder="请选择可发放方"
                @cancel="orgSendNodeSelectorVisible = false"
              />
            </el-form-item>
            <el-form-item label="券模板可核销方">
              <jd-project-selector
                v-model="query.orgVerifyNodeId"
                v-model:visible="orgVerifyNodeSelectorVisible"
                selector-type="project"
                select-mode="single"
                show-trigger
                :trigger-width="180"
                placeholder="请选择可核销方"
                @cancel="orgVerifyNodeSelectorVisible = false"
              />
            </el-form-item>
            <el-form-item label="券发放方">
              <jd-project-selector
                v-model="query.sendNodeId"
                v-model:visible="sendNodeSelectorVisible"
                selector-type="project"
                select-mode="single"
                show-trigger
                :trigger-width="180"
                placeholder="请选择发放方"
                @cancel="sendNodeSelectorVisible = false"
              />
            </el-form-item>
            <el-form-item label="券核销方">
              <jd-project-selector
                v-model="query.useNodeId"
                v-model:visible="useNodeSelectorVisible"
                selector-type="project"
                select-mode="single"
                show-trigger
                :trigger-width="180"
                placeholder="请选择核销方"
                @cancel="useNodeSelectorVisible = false"
              />
            </el-form-item>
            <el-form-item label="三方名">
              <el-input v-model="query.thirdPartyName" placeholder="请输入三方名" clearable />
            </el-form-item>
          </template>

          <!-- 高级筛选（按UE 分组，含常驻字段） -->
          <template v-else>
            <div class="filter-section">
              <div class="filter-section-title">券基础信息</div>
              <el-form-item label="券模板编号">
                <el-input v-model="query.ruleNo" placeholder="请输入券模板编号" clearable />
              </el-form-item>
              <el-form-item label="券码来源">
                <el-select
                  v-model="query.isThirdVCode"
                  placeholder="全部"
                  clearable
                  class="filter-select"
                >
                  <el-option
                    v-for="opt in CODE_SOURCE_OPTIONS"
                    :key="String(opt.value)"
                    :label="opt.label"
                    :value="opt.value"
                  />
                </el-select>
              </el-form-item>
              <el-form-item label="券创建方类型">
                <el-select
                  v-model="query.createNodeType"
                  placeholder="全部"
                  clearable
                  class="filter-select"
                >
                  <el-option
                    v-for="opt in CREATE_NODE_TYPE_OPTIONS"
                    :key="opt.value"
                    :label="opt.label"
                    :value="opt.value"
                  />
                </el-select>
              </el-form-item>
              <el-form-item label="券创建方">
                <jd-project-selector
                  v-model="query.createNodeId"
                  v-model:visible="createNodeSelectorVisible"
                  selector-type="project"
                  select-mode="single"
                  show-trigger
                  :trigger-width="180"
                  placeholder="请选择创建方"
                  @cancel="createNodeSelectorVisible = false"
                />
              </el-form-item>
              <el-form-item label="三方名">
                <el-input v-model="query.thirdPartyName" placeholder="请输入三方名" clearable />
              </el-form-item>
              <el-form-item label="券类型">
                <el-select v-model="query.type" placeholder="全部" clearable class="filter-select">
                  <el-option
                    v-for="opt in VOUCHER_TYPE_OPTIONS"
                    :key="opt.value"
                    :label="opt.label"
                    :value="opt.value"
                  />
                </el-select>
              </el-form-item>
              <el-form-item label="券名称">
                <el-input v-model="query.name" placeholder="请输入券名称" clearable />
              </el-form-item>
              <el-form-item label="券码">
                <el-input v-model="query.vcode" placeholder="请输入券码" clearable />
              </el-form-item>
              <el-form-item label="券状态">
                <el-select v-model="query.state" placeholder="全部" clearable class="filter-select">
                  <el-option
                    v-for="opt in COUPON_STATE_OPTIONS"
                    :key="opt.value"
                    :label="opt.label"
                    :value="opt.value"
                  />
                </el-select>
              </el-form-item>
              <el-form-item label="转赠功能状态">
                <el-select
                  v-model="query.isDonation"
                  placeholder="全部"
                  clearable
                  class="filter-select"
                >
                  <el-option
                    v-for="opt in DONATION_STATUS_OPTIONS"
                    :key="String(opt.value)"
                    :label="opt.label"
                    :value="opt.value"
                  />
                </el-select>
              </el-form-item>
              <el-form-item label="券码生效时间" class="date-range-item">
                <el-date-picker
                  v-model="enableTimeRange"
                  type="daterange"
                  range-separator="至"
                  start-placeholder="开始时间"
                  end-placeholder="结束时间"
                  value-format="YYYY-MM-DD HH:mm:ss"
                  class="date-range"
                />
              </el-form-item>
              <el-form-item label="券码失效时间" class="date-range-item">
                <el-date-picker
                  v-model="overdueTimeRange"
                  type="daterange"
                  range-separator="至"
                  start-placeholder="开始时间"
                  end-placeholder="结束时间"
                  value-format="YYYY-MM-DD HH:mm:ss"
                  class="date-range"
                />
              </el-form-item>
            </div>

            <div class="filter-section">
              <div class="filter-section-title">归属用户信息</div>
              <el-form-item label="手机号">
                <el-input v-model="query.mobile" placeholder="请输入手机号" clearable />
              </el-form-item>
              <el-form-item label="UID">
                <el-input v-model="query.userIDInput" placeholder="请输入UID" clearable />
              </el-form-item>
            </div>

            <div class="filter-section">
              <div class="filter-section-title">券使用条件</div>
              <el-form-item label="券使用须知">
                <el-input v-model="query.useInfo" placeholder="请输入券使用须知" clearable />
              </el-form-item>
              <el-form-item label="券可核销业务">
                <el-input
                  v-model="query.verificationSourceInput"
                  placeholder="请输入券可核销业务"
                  clearable
                />
              </el-form-item>
              <el-form-item label="券模板可核销方">
                <jd-project-selector
                  v-model="query.orgVerifyNodeId"
                  v-model:visible="orgVerifyNodeSelectorVisible"
                  selector-type="project"
                  select-mode="single"
                  show-trigger
                  :trigger-width="180"
                  placeholder="请选择模板核销方"
                  @cancel="orgVerifyNodeSelectorVisible = false"
                />
              </el-form-item>
              <el-form-item label="券可发放业务">
                <el-input
                  v-model="query.putInChannelIdInput"
                  placeholder="请输入券可发放业务"
                  clearable
                />
              </el-form-item>
              <el-form-item label="券模板可发放方">
                <jd-project-selector
                  v-model="query.orgSendNodeId"
                  v-model:visible="orgSendNodeSelectorVisible"
                  selector-type="project"
                  select-mode="single"
                  show-trigger
                  :trigger-width="180"
                  placeholder="请选择模板发放方"
                  @cancel="orgSendNodeSelectorVisible = false"
                />
              </el-form-item>
            </div>

            <div class="filter-section">
              <div class="filter-section-title">发券信息</div>
              <el-form-item label="发放时间" class="date-range-item">
                <el-date-picker
                  v-model="createTimeRange"
                  type="daterange"
                  range-separator="至"
                  start-placeholder="开始时间"
                  end-placeholder="结束时间"
                  value-format="YYYY-MM-DD HH:mm:ss"
                  class="date-range"
                />
              </el-form-item>
              <el-form-item label="券发放方类型">
                <el-select
                  v-model="query.sendNodeType"
                  placeholder="全部"
                  clearable
                  class="filter-select"
                >
                  <el-option
                    v-for="opt in CREATE_NODE_TYPE_OPTIONS"
                    :key="opt.value"
                    :label="opt.label"
                    :value="opt.value"
                  />
                </el-select>
              </el-form-item>
              <el-form-item label="券发放方">
                <jd-project-selector
                  v-model="query.sendNodeId"
                  v-model:visible="sendNodeSelectorVisible"
                  selector-type="project"
                  select-mode="single"
                  show-trigger
                  :trigger-width="180"
                  placeholder="请选择发放方主体"
                  @cancel="sendNodeSelectorVisible = false"
                />
              </el-form-item>
              <el-form-item label="发放业务">
                <el-input v-model="query.thirdPartyID" placeholder="请输入发放业务" clearable />
              </el-form-item>
              <el-form-item label="一级渠道ID">
                <el-input
                  v-model="query.thirdPartyChannelID1"
                  placeholder="请输入发放业务一级渠道ID"
                  clearable
                />
              </el-form-item>
              <el-form-item label="二级渠道ID">
                <el-input
                  v-model="query.thirdPartyChannelID2"
                  placeholder="请输入发放业务二级渠道ID"
                  clearable
                />
              </el-form-item>
              <el-form-item label="三级渠道ID">
                <el-input
                  v-model="query.thirdPartyChannelID3"
                  placeholder="请输入发放业务三级渠道ID"
                  clearable
                />
              </el-form-item>
              <el-form-item label="四级渠道ID">
                <el-input
                  v-model="query.thirdPartyChannelID4"
                  placeholder="请输入发放业务四级渠道ID"
                  clearable
                />
              </el-form-item>
            </div>

            <div class="filter-section">
              <div class="filter-section-title">核销信息</div>
              <el-form-item label="券使用状态">
                <el-select
                  v-model="query.useState"
                  placeholder="全部"
                  clearable
                  class="filter-select"
                >
                  <el-option
                    v-for="opt in USE_STATE_OPTIONS"
                    :key="opt.value"
                    :label="opt.label"
                    :value="opt.value"
                  />
                </el-select>
              </el-form-item>
              <el-form-item label="券核销方类型">
                <el-select
                  v-model="query.useNodeType"
                  placeholder="全部"
                  clearable
                  class="filter-select"
                >
                  <el-option
                    v-for="opt in CREATE_NODE_TYPE_OPTIONS"
                    :key="opt.value"
                    :label="opt.label"
                    :value="opt.value"
                  />
                </el-select>
              </el-form-item>
              <el-form-item label="券核销方">
                <jd-project-selector
                  v-model="query.useNodeId"
                  v-model:visible="useNodeSelectorVisible"
                  selector-type="project"
                  select-mode="single"
                  show-trigger
                  :trigger-width="180"
                  placeholder="请选择核销主体"
                  @cancel="useNodeSelectorVisible = false"
                />
              </el-form-item>
              <el-form-item label="核销业务">
                <el-input v-model="query.useChannelID1" placeholder="请输入核销业务" clearable />
              </el-form-item>
              <el-form-item label="核销时间" class="date-range-item">
                <el-date-picker
                  v-model="operatorTimeRange"
                  type="daterange"
                  range-separator="至"
                  start-placeholder="开始时间"
                  end-placeholder="结束时间"
                  value-format="YYYY-MM-DD HH:mm:ss"
                  class="date-range"
                />
              </el-form-item>
              <el-form-item label="核销人账号">
                <el-input v-model="query.operatorName" placeholder="请输入核销人账号" clearable />
              </el-form-item>
              <el-form-item label="一级渠道ID">
                <el-input
                  v-model="query.useChannelID1Filter"
                  placeholder="请输入核销业务一级渠道ID"
                  clearable
                />
              </el-form-item>
              <el-form-item label="二级渠道ID">
                <el-input
                  v-model="query.useChannelID2"
                  placeholder="请输入核销业务二级渠道ID"
                  clearable
                />
              </el-form-item>
              <el-form-item label="三级渠道ID">
                <el-input
                  v-model="query.useChannelID3"
                  placeholder="请输入核销业务三级渠道ID"
                  clearable
                />
              </el-form-item>
              <el-form-item label="四级渠道ID">
                <el-input
                  v-model="query.useChannelID4"
                  placeholder="请输入核销业务四级渠道ID"
                  clearable
                />
              </el-form-item>
            </div>
          </template>

          <div class="search-actions">
            <el-button type="primary" :loading="loading" @click="handleSearch">查询</el-button>
            <el-button @click="handleReset">重置</el-button>
          </div>
        </el-form>
      </div>

      <!-- <div class="table-summary">
        共 <span class="table-summary-total">{{ total }}</span> 条券明细
      </div> -->
      <!-- 操作按钮区-->
      <el-divider />
      <div class="action-bar">
        <el-button
          v-if="checkPermission('mpv_CV_VoucherDetailsExport')"
          type="primary"
          @click="handleExport"
        >
          <el-icon class="el-icon--left"><Download /></el-icon>
          导出当前结果</el-button
        >
      </div>

      <el-table
        v-loading="loading"
        :data="tableData"
        border
        stripe
        :header-cell-style="getHeaderCellStyle"
      >
        <!-- 券基础信息 -->
        <el-table-column label="券基础信息" align="center">
          <el-table-column prop="ruleNo" label="券模板编号" width="200" fixed="left" />
          <el-table-column label="券码来源" width="90" align="center">
            <template #default="{ row }">
              {{ row.isThirdVCode ? '三方券' : '内部券' }}
            </template>
          </el-table-column>
          <el-table-column label="券创建方类型" width="120" align="center">
            <template #default="{ row }">
              {{ CREATE_NODE_TYPE_MAP[row.createNodeType] ?? '-' }}
            </template>
          </el-table-column>
          <el-table-column label="券创建方" width="140" show-overflow-tooltip>
            <template #default="{ row }">
              {{ row.createNodeName || '-' }}
            </template>
          </el-table-column>
          <el-table-column prop="thirdPartyName" label="三方名" width="120" show-overflow-tooltip>
            <template #default="{ row }">
              {{ row.thirdPartyName || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="券类型" width="90" align="center">
            <template #default="{ row }">
              {{ VOUCHER_TYPE_MAP[row.type] ?? '-' }}
            </template>
          </el-table-column>
          <el-table-column prop="name" label="券名称" min-width="140" show-overflow-tooltip />
          <el-table-column label="券码" width="180" show-overflow-tooltip>
            <template #default="{ row }">
              <el-button link type="primary" @click="openLifecycle(row as CouponDetailListItem)">
                {{ row.vcode || '-' }}
              </el-button>
            </template>
          </el-table-column>
          <el-table-column label="券状态" width="90" align="center">
            <template #default="{ row }">
              <el-tag :type="COUPON_STATE_MAP[row.state]?.type || undefined">
                {{ COUPON_STATE_MAP[row.state]?.label ?? '-' }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column label="券码有效期" min-width="200" align="center">
            <template #default="{ row }">
              <span v-if="row.enableTime || row.overdueTime">
                {{ row.enableTime || '-' }} 至 {{ row.overdueTime || '-' }}
              </span>
              <span v-else>-</span>
            </template>
          </el-table-column>
          <el-table-column prop="availableTime" label="可用时段" width="140" show-overflow-tooltip>
            <template #default="{ row }">
              {{ row.availableTime || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="单张成本（元）" width="130" align="right">
            <template #default="{ row }">
              {{ formatAmount(row.singleCosts) }}
            </template>
          </el-table-column>
          <el-table-column label="单张补贴（元）" width="130" align="right">
            <template #default="{ row }">
              {{ formatAmount(row.subsidy) }}
            </template>
          </el-table-column>
        </el-table-column>

        <!-- 归属用户信息 -->
        <el-table-column label="归属用户信息" align="center">
          <el-table-column prop="mobile" label="手机号" width="130" show-overflow-tooltip>
            <template #default="{ row }">
              {{ row.mobile || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="UID" width="110" align="right">
            <template #default="{ row }">
              {{ row.userID || '-' }}
            </template>
          </el-table-column>
        </el-table-column>

        <!-- 券使用条件-->
        <el-table-column label="券使用条件" align="center">
          <el-table-column label="券使用须知" width="110" align="center">
            <template #default="{ row }">
              <el-button
                v-if="row.useInfo"
                link
                type="primary"
                @click="openContent('券使用须知详情', row.useInfo, row.name)"
              >
                查看
              </el-button>
              <span v-else>-</span>
            </template>
          </el-table-column>
          <el-table-column label="券可核销业务" width="130" show-overflow-tooltip>
            <template #default="{ row }">
              {{ formatChannels(row.useChannels, row.verificationSource) }}
            </template>
          </el-table-column>
          <el-table-column label="券可核销方" width="120" align="center">
            <template #default="{ row }">
              <el-button
                v-if="row.verifyOrgs?.length"
                link
                type="primary"
                @click="showOrgDetail(`券可核销方- ${row.name}`, row.verifyOrgs)"
              >
                查看（{{ row.verifyOrgs.length }}个
              </el-button>
              <span v-else>-</span>
            </template>
          </el-table-column>
          <el-table-column label="券可发放业务" width="130" show-overflow-tooltip>
            <template #default="{ row }">
              {{ formatChannels(row.sendChannels) }}
            </template>
          </el-table-column>
          <el-table-column label="券可发放方" width="120" align="center">
            <template #default="{ row }">
              <el-button
                v-if="row.sendOrgs?.length"
                link
                type="primary"
                @click="showOrgDetail(`券可发放方- ${row.name}`, row.sendOrgs)"
              >
                查看（{{ row.sendOrgs.length }}个
              </el-button>
              <span v-else>-</span>
            </template>
          </el-table-column>
        </el-table-column>

        <!-- 发券信息 -->
        <el-table-column label="发券信息" align="center">
          <el-table-column prop="createTime" label="发放时间" width="160" align="center">
            <template #default="{ row }">
              {{ row.createTime || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="券发放方类型" width="120" align="center">
            <template #default="{ row }">
              {{ CREATE_NODE_TYPE_MAP[row.sendNodeType] ?? '-' }}
            </template>
          </el-table-column>
          <el-table-column label="券发放方" width="120" show-overflow-tooltip>
            <template #default="{ row }">
              {{ row.sendNodeName || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="发放业务" width="120" show-overflow-tooltip>
            <template #default="{ row }">
              {{ row.sendSource ? String(row.sendSource) : '-' }}
            </template>
          </el-table-column>
          <el-table-column label="发放业务一级渠道ID" width="180" show-overflow-tooltip>
            <template #default="{ row }">
              {{ row.thirdPartyChannelID1 || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="发放业务二级渠道ID" width="180" show-overflow-tooltip>
            <template #default="{ row }">
              {{ row.thirdPartyChannelID2 || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="发放业务三级渠道ID" width="180" show-overflow-tooltip>
            <template #default="{ row }">
              {{ row.thirdPartyChannelID3 || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="发放业务四级渠道ID" width="180" show-overflow-tooltip>
            <template #default="{ row }">
              {{ row.thirdPartyChannelID4 || '-' }}
            </template>
          </el-table-column>
        </el-table-column>

        <!-- 转赠信息 -->
        <el-table-column label="转赠信息" align="center">
          <el-table-column label="转赠功能状态" width="120" align="center">
            <template #default="{ row }">
              {{ row.isDonation ? '允许转赠' : '不可转赠' }}
            </template>
          </el-table-column>
          <el-table-column label="转赠上限" width="90" align="right">
            <template #default="{ row }">
              {{ row.isDonation ? (row.donationCount ?? '-') : '--' }}
            </template>
          </el-table-column>
        </el-table-column>

        <!-- 核销信息 -->
        <el-table-column label="核销信息" align="center">
          <el-table-column label="券使用状态" width="120" align="center">
            <template #default="{ row }">
              <el-tag :type="USE_STATE_MAP[row.useState]?.type || undefined">
                {{ USE_STATE_MAP[row.useState]?.label ?? '-' }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column label="券核销方类型" width="120" align="center">
            <template #default="{ row }">
              {{ CREATE_NODE_TYPE_MAP[row.useNodeType] ?? '-' }}
            </template>
          </el-table-column>
          <el-table-column label="券核销主体" width="120" show-overflow-tooltip>
            <template #default="{ row }">
              {{ row.useNodeName || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="核销业务" width="120" show-overflow-tooltip>
            <template #default="{ row }">
              {{ row.useSource ? String(row.useSource) : '-' }}
            </template>
          </el-table-column>
          <el-table-column prop="operatorTime" label="核销时间" width="160" align="center">
            <template #default="{ row }">
              {{ formatOperatorTime(row.operatorTime) }}
            </template>
          </el-table-column>
          <el-table-column prop="operatorName" label="核销人账号" width="120" show-overflow-tooltip>
            <template #default="{ row }">
              {{ row.operatorName || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="核销业务一级渠道ID" width="180" show-overflow-tooltip>
            <template #default="{ row }">
              {{ row.useChannelID1 || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="核销业务二级渠道ID" width="180" show-overflow-tooltip>
            <template #default="{ row }">
              {{ row.useChannelID2 || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="核销业务三级渠道ID" width="180" show-overflow-tooltip>
            <template #default="{ row }">
              {{ row.useChannelID3 || '-' }}
            </template>
          </el-table-column>
          <el-table-column label="核销业务四级渠道ID" width="180" show-overflow-tooltip>
            <template #default="{ row }">
              {{ row.useChannelID4 || '-' }}
            </template>
          </el-table-column>
        </el-table-column>

        <!-- 操作 -->
        <el-table-column label="操作" fixed="right" width="120" align="center">
          <template #default="{ row }">
            <el-button link type="primary" @click="openLifecycle(row as CouponDetailListItem)"
              >券生命周期</el-button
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

    <!-- 组织详情弹窗（对齐UE OrgViewModal） -->
    <el-dialog
      v-model="orgDialogVisible"
      :title="orgDialogTitle"
      width="520px"
      class="org-detail-dialog"
    >
      <div class="org-detail-body">
        <div v-if="!orgDialogList.length" class="org-detail-empty">暂无组织架构节点</div>
        <div v-else class="org-detail-list">
          <div v-for="org in orgDialogList" :key="org.nodeId" class="org-detail-card">
            <div class="org-detail-card-head">
              <el-icon class="org-detail-icon"><OfficeBuilding /></el-icon>
              <span class="org-detail-name">{{ org.nodeName }}</span>
              <span class="org-detail-type">{{ CREATE_NODE_TYPE_MAP[org.nodeType] ?? '-' }}</span>
            </div>
            <div class="org-detail-path">{{ resolveOrgPath(org) }}</div>
          </div>
        </div>
      </div>
      <template #footer>
        <el-button type="primary" @click="orgDialogVisible = false">我知道了</el-button>
      </template>
    </el-dialog>

    <!-- 文本内容弹窗 -->
    <el-dialog v-model="contentDialogVisible" :title="contentDialogTitle" width="640px">
      <div class="content-coupon-name">券名称：{{ contentDialogCouponName }}</div>
      <div class="content-body">{{ contentDialogText || '-' }}</div>
    </el-dialog>

    <!-- 券生命周期弹窗-->
    <el-dialog
      v-model="lifecycleVisible"
      title="券生命周期"
      width="960px"
      destroy-on-close
      @closed="resetLifecycle"
    >
      <div v-loading="lifecycleLoading" class="lifecycle-panel">
        <div class="lifecycle-meta">
          <div class="lifecycle-meta-item">
            <span class="label">券渠道：</span>
            <span>{{ lifecycleData?.thirdPartyID || '-' }}</span>
          </div>
          <div class="lifecycle-meta-item">
            <span class="label">券名称：</span>
            <span>{{ lifecycleData?.name || '-' }}</span>
          </div>
          <div class="lifecycle-meta-item">
            <span class="label">券模板编号：</span>
            <span>{{ lifecycleData?.ruleNo || '-' }}</span>
          </div>
          <div class="lifecycle-meta-item">
            <span class="label">券码：</span>
            <span>{{ lifecycleData?.vcode || '-' }}</span>
          </div>
          <div class="lifecycle-meta-item">
            <span class="label">券类型：</span>
            <span>{{ lifecycleData ? (VOUCHER_TYPE_MAP[lifecycleData.type] ?? '-') : '-' }}</span>
          </div>
          <div class="lifecycle-meta-item">
            <span class="label">券使用状态：</span>
            <el-tag
              v-if="lifecycleData"
              :type="USE_STATE_MAP[lifecycleData.useState]?.type || undefined"
            >
              {{ USE_STATE_MAP[lifecycleData.useState]?.label ?? '-' }}
            </el-tag>
            <span v-else>-</span>
          </div>
        </div>

        <el-table
          :data="lifecycleData?.lifeCycleList ?? []"
          border
          stripe
          empty-text="暂无生命周期记录"
        >
          <el-table-column prop="operateNodeName" label="节点" min-width="100" />
          <el-table-column prop="changeTime" label="发生时间" width="170" />
          <el-table-column label="操作业务" width="160">
            <template #default="{ row }">
              {{ LIFE_CYCLE_CHANGE_CHANNEL_MAP[row.changeChannel] ?? row.changeChannel ?? '-' }}
            </template>
          </el-table-column>
          <el-table-column prop="changePeople" label="操作主体" min-width="120" />
          <el-table-column label="操作人账号类型" width="130">
            <template #default="{ row }">
              {{ LIFE_CYCLE_OPERATION_TYPE_MAP[row.operationType] ?? row.operationType ?? '-' }}
            </template>
          </el-table-column>
          <el-table-column label="变更类型" width="140">
            <template #default="{ row }">
              {{ LIFE_CYCLE_CHANGE_TYPE_MAP[row.changeType] ?? row.changeType ?? '-' }}
            </template>
          </el-table-column>
        </el-table>
      </div>
      <template #footer>
        <el-button @click="lifecycleVisible = false">关闭</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
  import { ArrowDown, ArrowUp, Download, Filter, OfficeBuilding } from '@element-plus/icons-vue';
  import type {
    CouponDetailListItem,
    CouponDetailListParams,
    CouponLifeCycleResult,
    CardVoucherRuleOrgDTO,
  } from './types';
  import JdProjectSelector from 'remoteApp/JDProjectSelector';
  import { checkPermission } from '@/utils/permission';
  import {
    VOUCHER_TYPE_MAP,
    VOUCHER_TYPE_OPTIONS,
    COUPON_STATE_MAP,
    COUPON_STATE_OPTIONS,
    USE_STATE_MAP,
    USE_STATE_OPTIONS,
    CODE_SOURCE_OPTIONS,
    CREATE_NODE_TYPE_MAP,
    CREATE_NODE_TYPE_OPTIONS,
    DONATION_STATUS_OPTIONS,
    GROUP_HEADER_COLORS,
    SUB_HEADER_STYLE,
    LIFE_CYCLE_CHANGE_TYPE_MAP,
    LIFE_CYCLE_CHANGE_CHANNEL_MAP,
    LIFE_CYCLE_OPERATION_TYPE_MAP,
  } from './constants';

  defineOptions({ name: 'CouponDetailList' });

  definePage({
    name: 'CouponDetailList',
    meta: { title: '券明细列表', permission: ['mpv_CV_VoucherDetailsList'] },
  });

  const loading = ref(false);
  const total = ref(0);
  const tableData = ref<CouponDetailListItem[]>([]);
  const advanced = ref(false);

  const enableTimeRange = ref<[string, string] | null>(null);
  const overdueTimeRange = ref<[string, string] | null>(null);
  const createTimeRange = ref<[string, string] | null>(null);
  const operatorTimeRange = ref<[string, string] | null>(null);

  const query = reactive({
    pageIndex: 1,
    pageSize: 20,
    ruleNo: '',
    name: '',
    vcode: '',
    mobile: '',
    userIDInput: '',
    type: undefined as number | undefined,
    state: undefined as number | undefined,
    useState: undefined as number | undefined,
    isThirdVCode: undefined as boolean | undefined,
    createNodeId: 0 as number,
    orgSendNodeId: 0 as number,
    orgVerifyNodeId: 0 as number,
    sendNodeId: 0 as number,
    useNodeId: 0 as number,
    thirdPartyName: '',
    createNodeType: undefined as number | undefined,
    isDonation: undefined as boolean | undefined,
    useInfo: '',
    verificationSourceInput: '',
    putInChannelIdInput: '',
    sendNodeType: undefined as number | undefined,
    thirdPartyID: '',
    thirdPartyChannelID1: '',
    thirdPartyChannelID2: '',
    thirdPartyChannelID3: '',
    thirdPartyChannelID4: '',
    useNodeType: undefined as number | undefined,
    useChannelID1: '',
    operatorName: '',
    useChannelID1Filter: '',
    useChannelID2: '',
    useChannelID3: '',
    useChannelID4: '',
  });
  const createNodeSelectorVisible = ref(false);
  const orgSendNodeSelectorVisible = ref(false);
  const orgVerifyNodeSelectorVisible = ref(false);
  const sendNodeSelectorVisible = ref(false);
  const useNodeSelectorVisible = ref(false);

  const orgDialogVisible = ref(false);
  const orgDialogTitle = ref('');
  const orgDialogList = ref<CardVoucherRuleOrgDTO[]>([]);

  /** 按 parentId 回溯组织路径（仅基于弹窗已有节点） */
  function resolveOrgPath(org: CardVoucherRuleOrgDTO): string {
    const byId = new Map<number, CardVoucherRuleOrgDTO>();
    for (const node of orgDialogList.value) byId.set(node.nodeId, node);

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

  function formatAmount(value: number | null | undefined): string {
    if (value == null) return '-';
    return Number(value).toFixed(2);
  }

  /** 后端未核销时常返回 DateTime 默认值，展示为 -- */
  function formatOperatorTime(value?: string): string {
    if (!value) return '-';
    if (value.startsWith('0001-01-01')) return '--';
    return value;
  }

  function formatChannels(channels?: string[], fallbackId?: number): string {
    if (channels?.length) return channels.join('、');
    if (fallbackId) return String(fallbackId);
    return '-';
  }

  /** 分组表头着色，二级表头保持浅灰（对齐 UE）；表头文字不换行 */
  function getHeaderCellStyle({ column }: { column: { label?: string } }) {
    const groupStyle = column.label ? GROUP_HEADER_COLORS[column.label] : undefined;
    if (groupStyle) {
      return {
        background: groupStyle.background,
        color: groupStyle.color,
        textAlign: 'center' as const,
        fontWeight: 600,
        whiteSpace: 'nowrap' as const,
      };
    }
    return {
      background: SUB_HEADER_STYLE.background,
      color: SUB_HEADER_STYLE.color,
      whiteSpace: 'nowrap' as const,
    };
  }

  function buildParams(): CouponDetailListParams {
    return {
      pageIndex: query.pageIndex,
      pageSize: query.pageSize,
      ruleNo: query.ruleNo || undefined,
      name: query.name || undefined,
      vcode: query.vcode || undefined,
      mobile: query.mobile || undefined,
      userID: query.userIDInput ? Number(query.userIDInput) : undefined,
      type: query.type,
      state: query.state,
      useState: query.useState,
      isThirdVCode: query.isThirdVCode,
      createNodeId: query.createNodeId || undefined,
      orgSendNodeId: query.orgSendNodeId || undefined,
      orgVerifyNodeId: query.orgVerifyNodeId || undefined,
      sendNodeId: query.sendNodeId || undefined,
      useNodeId: query.useNodeId || undefined,
      thirdPartyName: query.thirdPartyName || undefined,
      createNodeType: query.createNodeType,
      isDonation: query.isDonation,
      enableTimeBegin: enableTimeRange.value?.[0],
      enableTimeEnd: enableTimeRange.value?.[1],
      overdueTimeBegin: overdueTimeRange.value?.[0],
      overdueTimeEnd: overdueTimeRange.value?.[1],
      useInfo: query.useInfo || undefined,
      verificationSource: query.verificationSourceInput
        ? Number(query.verificationSourceInput)
        : undefined,
      putInChannelId: query.putInChannelIdInput ? Number(query.putInChannelIdInput) : undefined,
      createTimeBegin: createTimeRange.value?.[0],
      createTimeEnd: createTimeRange.value?.[1],
      sendNodeType: query.sendNodeType,
      thirdPartyID: query.thirdPartyID || undefined,
      thirdPartyChannelID1: query.thirdPartyChannelID1 || undefined,
      thirdPartyChannelID2: query.thirdPartyChannelID2 || undefined,
      thirdPartyChannelID3: query.thirdPartyChannelID3 || undefined,
      thirdPartyChannelID4: query.thirdPartyChannelID4 || undefined,
      useNodeType: query.useNodeType,
      useChannelID1: query.useChannelID1 || undefined,
      operatorTimeBegin: operatorTimeRange.value?.[0],
      operatorTimeEnd: operatorTimeRange.value?.[1],
      operatorName: query.operatorName || undefined,
      useChannelID1Filter: query.useChannelID1Filter || undefined,
      useChannelID2: query.useChannelID2 || undefined,
      useChannelID3: query.useChannelID3 || undefined,
      useChannelID4: query.useChannelID4 || undefined,
    };
  }

  async function fetchList() {
    loading.value = true;
    try {
      const res = await listCouponDetails(buildParams());
      tableData.value = res.list;
      total.value = res.total;
    } catch (e: unknown) {
      ElMessage.error(e instanceof Error ? e.message : '查询券明细列表失败');
    } finally {
      loading.value = false;
    }
  }

  function handleSearch() {
    query.pageIndex = 1;
    fetchList();
  }

  function handleReset() {
    Object.assign(query, {
      pageIndex: 1,
      pageSize: 20,
      ruleNo: '',
      name: '',
      vcode: '',
      mobile: '',
      userIDInput: '',
      type: undefined,
      state: undefined,
      useState: undefined,
      isThirdVCode: undefined,
      createNodeId: 0,
      orgSendNodeId: 0,
      orgVerifyNodeId: 0,
      sendNodeId: 0,
      useNodeId: 0,
      thirdPartyName: '',
      createNodeType: undefined,
      isDonation: undefined,
      useInfo: '',
      verificationSourceInput: '',
      putInChannelIdInput: '',
      sendNodeType: undefined,
      thirdPartyID: '',
      thirdPartyChannelID1: '',
      thirdPartyChannelID2: '',
      thirdPartyChannelID3: '',
      thirdPartyChannelID4: '',
      useNodeType: undefined,
      useChannelID1: '',
      operatorName: '',
      useChannelID1Filter: '',
      useChannelID2: '',
      useChannelID3: '',
      useChannelID4: '',
    });
    enableTimeRange.value = null;
    overdueTimeRange.value = null;
    createTimeRange.value = null;
    operatorTimeRange.value = null;
    fetchList();
  }

  function handleSizeChange() {
    query.pageIndex = 1;
    fetchList();
  }

  async function handleExport() {
    try {
      await exportCouponDetails(buildParams());
      ElMessage.success('导出任务已提交');
    } catch (e: unknown) {
      ElMessage.error(e instanceof Error ? e.message : '导出失败');
    }
  }

  // ── 组织详情弹窗 ──────────────────────────────
  function showOrgDetail(title: string, orgs: CardVoucherRuleOrgDTO[]) {
    orgDialogTitle.value = title;
    orgDialogList.value = orgs;
    orgDialogVisible.value = true;
  }

  // ── 文本内容弹窗 ──────────────────────────────
  const contentDialogVisible = ref(false);
  const contentDialogTitle = ref('');
  const contentDialogCouponName = ref('');
  const contentDialogText = ref('');

  function openContent(title: string, content: string, couponName: string) {
    contentDialogTitle.value = title;
    contentDialogText.value = content;
    contentDialogCouponName.value = couponName;
    contentDialogVisible.value = true;
  }

  // ── 生命周期弹窗 ──────────────────────────────
  const lifecycleVisible = ref(false);
  const lifecycleLoading = ref(false);
  const lifecycleData = ref<CouponLifeCycleResult | null>(null);

  async function openLifecycle(row: CouponDetailListItem) {
    if (!row.id) {
      ElMessage.warning('缺少券明细ID，无法查询生命周期');
      return;
    }
    lifecycleVisible.value = true;
    lifecycleLoading.value = true;
    lifecycleData.value = null;
    try {
      lifecycleData.value = await getCouponLifecycle({ couponID: row.id });
    } catch (e: unknown) {
      ElMessage.error(e instanceof Error ? e.message : '查询券生命周期失败');
      lifecycleVisible.value = false;
    } finally {
      lifecycleLoading.value = false;
    }
  }

  function resetLifecycle() {
    lifecycleData.value = null;
  }

  onMounted(fetchList);
</script>

<style scoped lang="less">
  .action-bar {
    margin-bottom: 16px;
  }

  .coupon-detail-list {
    padding: 16px;

    .search-panel {
      .search-panel-header {
        display: flex;
        align-items: center;
        justify-content: space-between;
        margin-bottom: 16px;

        .search-panel-title {
          display: inline-flex;
          align-items: center;
          gap: 6px;
          font-size: 14px;
          font-weight: 500;
          color: var(--el-text-color-primary);
        }

        .search-panel-header-actions {
          display: inline-flex;
          align-items: center;
          gap: 8px;
        }
      }

      .filter-section {
        width: 100%;
        margin-bottom: 12px;
        padding: 12px 12px 4px;
        border: 1px solid var(--el-border-color-lighter);
        border-radius: 8px;
        background: var(--el-fill-color-blank);

        .filter-section-title {
          width: 100%;
          margin-bottom: 12px;
          font-size: 13px;
          font-weight: 600;
          color: var(--el-text-color-primary);
        }
      }

      .search-bar {
        // 单格控件宽180；表单项间距沿用 el-form inline 默认 32px
        // 单格总宽 = 110(label) + 180(ctrl) = 290
        --filter-label-width: 110px;
        --filter-ctrl-width: 180px;
        --filter-item-gap: 32px;
        --filter-item-width: calc(var(--filter-label-width) + var(--filter-ctrl-width));

        :deep(.el-form-item) {
          margin-right: var(--filter-item-gap);
          vertical-align: top;
        }

        :deep(.el-input),
        .filter-select,
        .filter-org-picker {
          width: var(--filter-ctrl-width);
        }

        // 时间范围占两格，与相邻筛选项对齐
        .date-range-item {
          width: calc(var(--filter-item-width) * 2 + var(--filter-item-gap));

          :deep(.el-form-item__content) {
            width: calc(
              var(--filter-ctrl-width) + var(--filter-item-gap) + var(--filter-item-width)
            );
          }

          .date-range {
            width: 100%;
          }
        }

        .search-actions {
          width: 100%;
          padding-left: var(--filter-label-width);
          margin-top: 4px;
          display: flex;
          align-items: center;
          gap: 8px;
        }
      }
    }

    .table-card {
      margin-top: 12px;

      :deep(.el-table) {
        .el-table__header th.el-table__cell {
          .cell {
            white-space: nowrap;
            word-break: keep-all;
            line-height: 1.4;
          }
        }
      }
    }

    .table-summary {
      margin-bottom: 12px;
      font-size: 13px;
      color: var(--el-text-color-secondary);

      .table-summary-total {
        margin: 0 4px;
        font-weight: 600;
        color: var(--el-text-color-primary);
      }
    }

    .table-pagination {
      display: flex;
      justify-content: flex-end;
      margin-top: 16px;
    }
  }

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

  .content-coupon-name {
    margin-bottom: 12px;
    font-size: 13px;
    color: var(--el-text-color-secondary);
  }

  .content-body {
    min-height: 80px;
    white-space: pre-wrap;
    line-height: 1.7;
    color: var(--el-text-color-primary);
  }

  .lifecycle-panel {
    min-height: 160px;

    .lifecycle-meta {
      display: grid;
      grid-template-columns: repeat(2, minmax(0, 1fr));
      gap: 12px 24px;
      margin-bottom: 16px;

      .lifecycle-meta-item {
        display: flex;
        align-items: center;
        gap: 8px;
        font-size: 13px;

        .label {
          min-width: 88px;
          color: var(--el-text-color-secondary);
        }
      }
    }
  }
</style>
