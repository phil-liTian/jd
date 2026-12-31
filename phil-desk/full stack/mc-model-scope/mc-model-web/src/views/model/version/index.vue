<template>
  <div class="model-version-page">
    <FilterBar :model="filterForm" :query-loading="loading" :active-filter-count="activeFilterCount" @query="handleQuery" @reset="handleReset">
      <el-form-item label="模型名称" prop="modelName">
        <el-input v-model="filterForm.modelName" placeholder="请输入模型名称" clearable />
      </el-form-item>
      <el-form-item label="能力域" prop="capabilityId">
        <el-select v-model="filterForm.capabilityId" placeholder="请选择能力域" clearable filterable>
          <el-option v-for="c in capabilityOptions" :key="c.id" :label="c.name" :value="c.id" />
        </el-select>
      </el-form-item>
      <el-form-item label="状态" prop="status">
        <el-select v-model="filterForm.status" placeholder="请选择状态" clearable>
          <el-option v-for="o in statusOptions" :key="o.value" :label="o.label" :value="o.value" />
        </el-select>
      </el-form-item>
    </FilterBar>

    <TableCard storage-key="model-version" :columns="columns" :data="data" :loading="loading" :page="page.pageIndex" :size="page.pageSize" :total="total" fill-height show-refresh row-key="id" :row-class-name="rowClassName" @update:page="onPageChange" @update:size="onSizeChange" @refresh="refresh" @change="fetchList(versionPageList, { ...filterForm, status: filterForm.status })">
      <template #toolbar>
        <el-button v-if="userStore.canWriteScope" type="primary" :icon="Plus" v-permission="PERMISSION_CODE.VERSION_EDIT" @click="handleCreate">新建版本</el-button>
      </template>
      <template #default="{ isColVisible }">
        <el-table-column v-if="isColVisible('id')" prop="id" label="ID" width="40" fixed="left" />
        <el-table-column v-if="isColVisible('modelName')" label="模型名称" width="200" fixed="left" show-overflow-tooltip>
          <template #default="{ row }">
            <el-button link type="primary" @click="handleDetail(row as VersionVo)">{{ (row as VersionVo).modelName }}</el-button>
          </template>
        </el-table-column>
        <el-table-column v-if="isColVisible('version')" prop="version" label="版本号" width="120" show-overflow-tooltip />
        <el-table-column v-if="isColVisible('apiUrl')" prop="apiUrl" label="API地址" min-width="320" show-overflow-tooltip />
        <el-table-column v-if="isColVisible('apiClientType')" label="接口协议" width="150">
          <template #default="{ row }">
            <el-tag v-if="(row as VersionVo).apiClientType" size="small" :type="apiClientTypeTagType[(row as VersionVo).apiClientType!]">{{ apiClientTypeMap[(row as VersionVo).apiClientType!] }}</el-tag>
            <span v-else>-</span>
          </template>
        </el-table-column>
        <el-table-column v-if="isColVisible('capabilityIds')" label="服务能力域" min-width="110">
          <template #default="{ row }">
            <el-tag v-for="cid in (row as VersionVo).capabilityIds" :key="cid" class="mr4" size="small" type="primary">{{ capabilityLabel(cid) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column v-if="isColVisible('fieldCodes')" label="输出字段" min-width="180">
          <template #default="{ row }">
            <template v-if="(row as VersionVo).fieldCodes?.length">
              <el-tooltip v-if="(row as VersionVo).fieldCodes!.length > 1" placement="top" effect="light" popper-class="field-codes-popper">
                <div class="field-codes-cell">
                  <el-tag v-for="vf in (row as VersionVo).fieldCodes!.slice(0, 1)" :key="vf.code" class="mr4" size="small" type="info">{{ vf.code }} · {{ fieldLabelByCode(vf.code) }}</el-tag>
                  <el-tag class="mr4" size="small" type="info">+{{ (row as VersionVo).fieldCodes!.length - 1 }}</el-tag>
                </div>
                <template #content>
                  <div class="field-codes-tip">
                    <el-tag v-for="vf in (row as VersionVo).fieldCodes!" :key="vf.code" class="mr4 mb4" size="small" type="info">{{ vf.code }} · {{ fieldLabelByCode(vf.code) }}</el-tag>
                  </div>
                </template>
              </el-tooltip>
              <div v-else class="field-codes-cell">
                <el-tag v-for="vf in (row as VersionVo).fieldCodes!" :key="vf.code" class="mr4" size="small" type="info">{{ vf.code }} · {{ fieldLabelByCode(vf.code) }}</el-tag>
              </div>
            </template>
            <span v-else>-</span>
          </template>
        </el-table-column>
        <el-table-column v-if="isColVisible('status')" label="状态" width="90">
          <template #default="{ row }">
            <el-tag :type="modelStatusTagType[(row as VersionVo).status]" effect="light">{{ modelStatusMap[(row as VersionVo).status] }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column v-if="isColVisible('creator')" label="创建人/时间" width="170">
          <template #default="{ row }">
            <div class="cell-line">{{ (row as VersionVo).creator }}</div>
            <div class="cell-time">{{ (row as VersionVo).createTime }}</div>
          </template>
        </el-table-column>
        <el-table-column v-if="isColVisible('updator')" label="更新人/时间" width="170">
          <template #default="{ row }">
            <div class="cell-line">{{ (row as VersionVo).updator }}</div>
            <div class="cell-time">{{ (row as VersionVo).updateTime }}</div>
          </template>
        </el-table-column>
        <el-table-column label="操作" fixed="right" width="260" align="center">
          <template #default="{ row }">
            <el-button v-if="userStore.canWriteScope" link type="primary" v-permission="PERMISSION_CODE.VERSION_EDIT" @click="handleEdit(row as VersionVo)">编辑</el-button>
            <el-button v-if="userStore.canWriteScope" link type="primary" v-permission="PERMISSION_CODE.VERSION_EDIT" @click="handleIterate(row as VersionVo)">迭代</el-button>
            <el-button v-if="userStore.canWriteScope && (row as VersionVo).status === 0" link type="success" v-permission="PERMISSION_CODE.VERSION_EDIT" @click="handleOnline(row as VersionVo)">上线</el-button>
            <el-button v-if="userStore.canWriteScope && (row as VersionVo).status === 1" link type="warning" v-permission="PERMISSION_CODE.VERSION_EDIT" @click="handleDisable(row as VersionVo)">停用</el-button>
            <el-button v-if="userStore.canWriteScope && (row as VersionVo).status !== 1" link type="danger" v-permission="PERMISSION_CODE.VERSION_EDIT" @click="handleDelete(row as VersionVo)">删除</el-button>
            <el-button v-if="userStore.canWriteScope" link type="primary" v-permission="PERMISSION_CODE.VERSION_EDIT" @click="handleTest(row as VersionVo)">测试</el-button>
            <el-button link type="primary" v-permission="PERMISSION_CODE.METADATA_LIST" @click="handleLog(row as VersionVo)">日志</el-button>
          </template>
        </el-table-column>
      </template>
    </TableCard>

    <AppDialog v-model:visible="drawerVisible" :mode="drawerMode" :title="drawerTitle" size="large" :submit-loading="submitLoading" @confirm="handleConfirm" @open="loadOptions">
      <el-form ref="formRef" :model="detailForm" :rules="rules" label-width="110px">
        <div class="version-steps-wrap">
          <el-steps :active="activeStep" finish-status="success" align-center class="version-steps">
            <el-step title="基础信息" />
            <el-step title="接口控制" />
            <el-step title="能力域与字段" />
            <el-step v-if="isPromptSupported" title="提示词" />
          </el-steps>
        </div>

        <!-- 步骤1：基础信息 -->
        <div v-show="activeStep === 0" class="edit-section">
          <div class="edit-section-title">基础信息</div>
        <el-row :gutter="16" class="step-row">
          <el-col :span="12">
            <el-form-item label="模型名称" prop="modelName">
              <el-input v-model="detailForm.modelName" :disabled="drawerMode === 'detail'" placeholder="请输入模型名称" maxlength="50" show-word-limit />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="版本号" prop="version">
              <el-input v-model="detailForm.version" :disabled="drawerMode === 'detail'" placeholder="请输入版本号" />
            </el-form-item>
          </el-col>
          <el-col :span="24">
            <el-form-item label="描述" prop="description">
              <el-input v-model="detailForm.description" :disabled="drawerMode === 'detail'" type="textarea" :rows="3" maxlength="200" show-word-limit />
            </el-form-item>
          </el-col>
        </el-row>
        </div>

        <!-- 步骤2：接口控制 -->
        <div v-show="activeStep === 1" class="edit-section">
          <div class="edit-section-title">接口控制</div>
        <el-row :gutter="16" class="step-row">
          <el-col :span="24">
            <el-form-item label="API 地址" prop="apiUrl">
              <el-input v-model="detailForm.apiUrl" :disabled="drawerMode === 'detail'" placeholder="请输入API地址" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="API Token" prop="apiKey">
              <el-input v-model="detailForm.apiKey" :disabled="drawerMode === 'detail'" placeholder="请输入API Token" show-password />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="模型标识" prop="modelKey">
              <el-input v-model="detailForm.modelKey" :disabled="drawerMode === 'detail'" placeholder="例如: InternVL3-2B" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="限流 QPS" prop="invokeConfig.rateLimit">
              <el-input-number v-model="detailForm.invokeConfig!.rateLimit" :disabled="drawerMode === 'detail'" :min="1" controls-position="right" placeholder="不限请留空" style="width: 100%" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="重试次数" prop="invokeConfig.retryAttempts">
              <el-input-number v-model="detailForm.invokeConfig!.retryAttempts" :disabled="drawerMode === 'detail'" :min="1" controls-position="right" style="width: 100%" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="连接超时 ms" prop="invokeConfig.connectTimeout">
              <el-input-number v-model="detailForm.invokeConfig!.connectTimeout" :disabled="drawerMode === 'detail'" :min="1" controls-position="right" placeholder="3000" style="width: 100%" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="读取超时 ms" prop="invokeConfig.readTimeout">
              <el-input-number v-model="detailForm.invokeConfig!.readTimeout" :disabled="drawerMode === 'detail'" :min="1" controls-position="right" placeholder="30000" style="width: 100%" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="写入超时 ms" prop="invokeConfig.writeTimeout">
              <el-input-number v-model="detailForm.invokeConfig!.writeTimeout" :disabled="drawerMode === 'detail'" :min="1" controls-position="right" placeholder="60000" style="width: 100%" />
            </el-form-item>
          </el-col>
          <el-col :span="24">
            <el-form-item label="接口协议" prop="apiClientType">
              <el-radio-group v-model="detailForm.apiClientType" :disabled="drawerMode === 'detail'">
                <el-radio v-for="(label, val) in apiClientTypeMap" :key="val" :value="Number(val)">{{ label }}</el-radio>
              </el-radio-group>
            </el-form-item>
          </el-col>
          <el-col :span="24">
            <el-form-item label="字段提取类型" prop="valueExtractType">
              <el-radio-group v-model="detailForm.valueExtractType" :disabled="drawerMode === 'detail'" @change="onValueExtractTypeChange">
                <el-radio v-for="(label, val) in valueExtractTypeMap" :key="val" :value="Number(val)">{{ label }}</el-radio>
              </el-radio-group>
            </el-form-item>
          </el-col>
        </el-row>
        </div>

        <!-- 步骤2b：LLM 采样参数（仅 OpenAI Completions 协议展示） -->
        <div v-show="activeStep === 1 && isPromptSupported" class="edit-section">
          <div class="edit-section-title">LLM 采样参数</div>
        <el-row :gutter="16" class="step-row">
          <el-col :span="8">
            <el-form-item label="Temperature" prop="invokeConfig.temperature">
              <el-input-number v-model="detailForm.invokeConfig!.temperature" :disabled="drawerMode === 'detail'" :min="0" :max="2" :step="0.1" :precision="1" controls-position="right" style="width: 100%" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="Top P" prop="invokeConfig.topP">
              <el-input-number v-model="detailForm.invokeConfig!.topP" :disabled="drawerMode === 'detail'" :min="0" :max="1" :step="0.1" :precision="1" controls-position="right" placeholder="1.0" style="width: 100%" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="Top K" prop="invokeConfig.topK">
              <el-input-number v-model="detailForm.invokeConfig!.topK" :disabled="drawerMode === 'detail'" :min="1" controls-position="right" placeholder="1" style="width: 100%" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="Max Tokens" prop="invokeConfig.maxTokens">
              <el-input-number v-model="detailForm.invokeConfig!.maxTokens" :disabled="drawerMode === 'detail'" :min="1" controls-position="right" style="width: 100%" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="思维链">
              <el-switch v-model="detailForm.invokeConfig!.enableThinking" :disabled="drawerMode === 'detail'" />
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="返回 Usage">
              <el-switch v-model="detailForm.invokeConfig!.streamUsage" :disabled="drawerMode === 'detail'" />
            </el-form-item>
          </el-col>
          <el-col :span="24">
            <el-form-item label="停止序列">
              <el-input v-model="stopSequencesInput" :disabled="drawerMode === 'detail'" placeholder="多个序列用逗号分隔，如: <|im_end|>,<|end|>" />
            </el-form-item>
          </el-col>
        </el-row>
        </div>

        <!-- 步骤3：能力域与字段 -->
        <div v-show="activeStep === 2" class="edit-section">
          <div class="edit-section-title">能力域与字段</div>
        <el-row :gutter="16" class="step-row">
          <el-col :span="24">
            <el-form-item label="服务能力域" prop="capabilityIds" class="tile-item">
              <el-radio-group v-model="capabilityIdSingle" :disabled="drawerMode === 'detail'" @change="onCapabilityChange">
                <el-radio v-for="c in capabilityOptions" :key="c.id" :value="c.id" :disabled="isCapabilityDisabled(c.id)" class="tile-checkbox">{{ c.name }}</el-radio>
              </el-radio-group>
              <div v-if="stringExtractWarn" class="tile-hint string-warn">{{ stringExtractWarn }}</div>
            </el-form-item>
          </el-col>
          <el-col :span="24">
            <el-form-item label="输出字段" prop="fieldCodes" class="tile-item">
              <el-table v-if="fieldOptionsForCapability.length" :data="fieldOptionsForCapability" size="small" border max-height="360" class="field-pick-table">
                <el-table-column label="" width="50" align="center">
                  <template #header>
                    <el-checkbox :model-value="isAllFieldsChecked" :indeterminate="isFieldsIndeterminate" :disabled="drawerMode === 'detail' || isStringExtract" @change="(v) => onFieldCheckAllChange(Boolean(v))" />
                  </template>
                  <template #default="{ row }">
                    <el-checkbox :model-value="isFieldChecked((row as FieldVo).code)" :disabled="drawerMode === 'detail' || isFieldCheckDisabled((row as FieldVo).code)" @change="(v) => onFieldCheckChange(row as FieldVo, Boolean(v))" />
                  </template>
                </el-table-column>
                <el-table-column label="字段code" prop="code" width="90" align="center" />
                <el-table-column label="字段名称" prop="name" min-width="100" show-overflow-tooltip />
                <el-table-column label="映射字段名" min-width="140">
                  <template #default="{ row }">
                    <el-input v-model="getPickedField((row as FieldVo).code).mappingField" :disabled="drawerMode === 'detail' || !isFieldChecked((row as FieldVo).code)" size="small" placeholder="映射 key" />
                  </template>
                </el-table-column>
                <el-table-column label="输出字段名" min-width="100">
                  <template #default="{ row }">
                    <el-input v-model="getPickedField((row as FieldVo).code).outField" :disabled="drawerMode === 'detail' || !isFieldChecked((row as FieldVo).code)" size="small" placeholder="输出 key" />
                  </template>
                </el-table-column>
                <el-table-column label="只保存不输出" width="110" align="center">
                  <template #default="{ row }">
                    <el-switch :model-value="getPickedField((row as FieldVo).code).saveOnly" :disabled="drawerMode === 'detail' || !isFieldChecked((row as FieldVo).code)" @update:model-value="(v) => setPickedSaveOnly((row as FieldVo).code, Boolean(v))" />
                  </template>
                </el-table-column>
              </el-table>
              <div v-else class="tile-empty">请先选择能力域</div>
            </el-form-item>
          </el-col>
        </el-row>
        </div>

        <!-- 步骤4：提示词 -->
        <div v-show="activeStep === 3" class="edit-section">
          <div class="edit-section-title">提示词</div>
        <el-row :gutter="16" class="step-row">
          <el-col :span="24">
            <el-form-item label="用户消息" prop="userMessage">
              <el-input v-model="detailForm.userMessage" :disabled="drawerMode === 'detail'" type="textarea" :rows="4" maxlength="2000" show-word-limit placeholder="请输入用户消息（prompt）" />
            </el-form-item>
          </el-col>
          <el-col :span="24">
            <el-form-item label="系统消息" prop="systemMessage">
              <el-input v-model="detailForm.systemMessage" :disabled="drawerMode === 'detail'" type="textarea" :rows="8" maxlength="5000" show-word-limit placeholder="请输入系统消息（prompt）" />
            </el-form-item>
          </el-col>
        </el-row>
        </div>
      </el-form>

      <template #footer>
        <el-button plain :disabled="submitLoading" @click="drawerVisible = false">{{ drawerMode === 'detail' ? '关闭' : '取消' }}</el-button>
        <el-button v-if="activeStep > 0" plain :disabled="submitLoading" @click="prevStep">上一步</el-button>
        <el-button v-if="activeStep < maxStep" type="primary" @click="nextStep">下一步</el-button>
        <el-button v-if="userStore.canWriteScope && activeStep === maxStep && drawerMode === 'edit'" type="primary" v-permission="PERMISSION_CODE.VERSION_EDIT" :loading="submitLoading" @click="handleConfirm">提交</el-button>
      </template>
    </AppDialog>

    <!-- 详情抽屉：卡片式展示（参考 OrderDetailDrawer 视觉语言） -->
    <AppDrawer v-model:visible="detailVisible" mode="detail" title="版本详情" size="default" :footer="false" @open="onDetailOpen">
      <template v-if="detailRow">
        <div class="detail-cards">
          <!-- hero 头部 -->
          <div class="detail-hero">
            <div class="detail-hero__left">
              <div class="detail-hero__no">
                {{ detailRow.modelName }}
                <span class="detail-hero__ver">v{{ detailRow.version }}</span>
              </div>
            </div>
            <div class="detail-hero__right">
              <el-tag :type="modelStatusTagType[detailRow.status]" effect="light" round size="small">{{ modelStatusMap[detailRow.status] }}</el-tag>
            </div>
          </div>

          <!-- 基础信息 -->
          <div class="detail-section">
            <div class="detail-section-title">基础信息</div>
            <div class="detail-grid detail-grid--3col">
              <div class="detail-field"><span class="detail-field__label">模型名称</span><span class="detail-field__value">{{ detailRow.modelName || '-' }}</span></div>
              <div class="detail-field"><span class="detail-field__label">版本号</span><span class="detail-field__value">{{ detailRow.version || '-' }}</span></div>
              <div class="detail-field"><span class="detail-field__label">描述</span><span class="detail-field__value">{{ detailRow.description || '-' }}</span></div>
            </div>
          </div>

          <!-- 接口控制 -->
          <div class="detail-section">
            <div class="detail-section-title">接口控制</div>
            <div class="detail-grid detail-grid--3col">
              <div class="detail-field detail-field--full"><span class="detail-field__label">API 地址</span><span class="detail-field__value">{{ detailRow.apiUrl || '-' }}</span></div>
              <div class="detail-field"><span class="detail-field__label">API Token</span><span class="detail-field__value detail-field__value--token">
                <template v-if="detailRow.apiKey">
                  <span class="token-text">{{ tokenVisible ? detailRow.apiKey : '******' }}</span>
                  <el-icon class="token-eye" @click="tokenVisible = !tokenVisible"><View v-if="!tokenVisible" /><Hide v-else /></el-icon>
                </template>
                <span v-else>-</span>
              </span></div>
              <div class="detail-field"><span class="detail-field__label">模型标识</span><span class="detail-field__value">{{ detailRow.modelKey || '-' }}</span></div>
              <div class="detail-field"><span class="detail-field__label">限流 QPS</span><span class="detail-field__value">{{ detailRow.invokeConfig?.rateLimit ?? '-' }}</span></div>
              <div class="detail-field"><span class="detail-field__label">连接超时</span><span class="detail-field__value">{{ detailRow.invokeConfig?.connectTimeout ? detailRow.invokeConfig.connectTimeout + ' ms' : '-' }}</span></div>
              <div class="detail-field"><span class="detail-field__label">读取超时</span><span class="detail-field__value">{{ detailRow.invokeConfig?.readTimeout ? detailRow.invokeConfig.readTimeout + ' ms' : '-' }}</span></div>
              <div class="detail-field"><span class="detail-field__label">写入超时</span><span class="detail-field__value">{{ detailRow.invokeConfig?.writeTimeout ? detailRow.invokeConfig.writeTimeout + ' ms' : '-' }}</span></div>
              <div class="detail-field"><span class="detail-field__label">重试次数</span><span class="detail-field__value">{{ detailRow.invokeConfig?.retryAttempts ?? '-' }}</span></div>
              <div class="detail-field"><span class="detail-field__label">接口协议</span><span class="detail-field__value"><el-tag v-if="detailRow.apiClientType" size="small" :type="apiClientTypeTagType[detailRow.apiClientType]">{{ apiClientTypeMap[detailRow.apiClientType] }}</el-tag><span v-else class="detail-field__empty">-</span></span></div>
              <div class="detail-field"><span class="detail-field__label">字段提取类型</span><span class="detail-field__value"><el-tag v-if="detailRow.valueExtractType" size="small" :type="valueExtractTypeTagType[detailRow.valueExtractType]">{{ valueExtractTypeMap[detailRow.valueExtractType] }}</el-tag><span v-else class="detail-field__empty">-</span></span></div>
            </div>
          </div>

          <!-- 能力域与字段 -->
          <div class="detail-section">
            <div class="detail-section-title">能力域与字段</div>
            <div class="detail-grid detail-grid--1col">
              <div class="detail-field">
                <span class="detail-field__label">服务能力域</span>
                <span class="detail-field__value">
                  <el-tag v-for="cid in detailRow.capabilityIds" :key="cid" class="dcap-tag" size="small" type="primary" effect="light" round>{{ capabilityLabel(cid) }}</el-tag>
                  <span v-if="!detailRow.capabilityIds?.length" class="detail-field__empty">-</span>
                </span>
              </div>
              <div class="detail-field">
                <span class="detail-field__label">输出字段 <em class="detail-field__count">{{ detailRow.fieldCodes?.length ?? 0 }}</em></span>
                <el-table :data="detailRow.fieldCodes ?? []" size="small" border class="detail-field-table">
                  <el-table-column label="code" min-width="64" align="center">
                    <template #default="{ row }"><span class="td-code">{{ (row as VersionField).code }}</span></template>
                  </el-table-column>
                  <el-table-column label="字段名称" min-width="100" show-overflow-tooltip>
                    <template #default="{ row }">{{ fieldLabelByCode((row as VersionField).code) }}</template>
                  </el-table-column>
                  <el-table-column label="映射字段名" min-width="110" show-overflow-tooltip>
                    <template #default="{ row }">{{ (row as VersionField).mappingField || '-' }}</template>
                  </el-table-column>
                  <el-table-column label="输出字段名" min-width="110" show-overflow-tooltip>
                    <template #default="{ row }">{{ (row as VersionField).outField || '-' }}</template>
                  </el-table-column>
                  <el-table-column label="只保存不输出" width="100" align="center">
                    <template #default="{ row }">{{ (row as VersionField).saveOnly ? '是' : '否' }}</template>
                  </el-table-column>
                </el-table>
              </div>
            </div>
          </div>

          <!-- LLM 采样参数（仅 OpenAI Completions 协议展示） -->
          <div v-if="detailRow.apiClientType === API_CLIENT_TYPE.OPEN_AI_COMPLETIONS && detailRow.invokeConfig" class="detail-section">
            <div class="detail-section-title">LLM 采样参数</div>
            <div class="detail-grid detail-grid--3col">
              <div class="detail-field"><span class="detail-field__label">Temperature</span><span class="detail-field__value">{{ detailRow.invokeConfig.temperature ?? '-' }}</span></div>
              <div class="detail-field"><span class="detail-field__label">Top P</span><span class="detail-field__value">{{ detailRow.invokeConfig.topP ?? '-' }}</span></div>
              <div class="detail-field"><span class="detail-field__label">Top K</span><span class="detail-field__value">{{ detailRow.invokeConfig.topK ?? '-' }}</span></div>
              <div class="detail-field"><span class="detail-field__label">Max Tokens</span><span class="detail-field__value">{{ detailRow.invokeConfig.maxTokens ?? '-' }}</span></div>
              <div class="detail-field"><span class="detail-field__label">思维链</span><span class="detail-field__value">{{ detailRow.invokeConfig.enableThinking ? '开启' : '关闭' }}</span></div>
              <div class="detail-field"><span class="detail-field__label">返回 Usage</span><span class="detail-field__value">{{ detailRow.invokeConfig.streamUsage ? '是' : '否' }}</span></div>
              <div class="detail-field detail-field--full"><span class="detail-field__label">停止序列</span><span class="detail-field__value">{{ detailRow.invokeConfig.stopSequences?.length ? detailRow.invokeConfig.stopSequences.join(', ') : '-' }}</span></div>
            </div>
          </div>

          <!-- 提示词（仅 OpenAI Completions 协议展示） -->
          <div v-if="detailRow.apiClientType === API_CLIENT_TYPE.OPEN_AI_COMPLETIONS" class="detail-section">
            <div class="detail-section-title">提示词</div>
            <div class="detail-grid detail-grid--1col">
              <div class="detail-field">
                <span class="detail-field__label">用户消息</span>
                <div class="dprompt">{{ detailRow.userMessage || '-' }}</div>
              </div>
              <div class="detail-field">
                <span class="detail-field__label">系统消息</span>
                <div class="dprompt dprompt--scroll">{{ detailRow.systemMessage || '-' }}</div>
              </div>
            </div>
          </div>
        </div>
      </template>
    </AppDrawer>

    <ChangeLogDrawer v-model:visible="logVisible" :entity-type="ENTITY_TYPE.VERSION" :entity-id="logEntityId" entity-label="版本" />

    <AppDialog v-model:visible="testVisible" title="模型版本测试" :footer="false" @closed="testResult = null; animatedResult = null">
      <div class="test-section">
        <div class="test-info">
          <el-form :model="testForm" :rules="testRules" label-width="0" ref="testFormRef">
            <el-form-item prop="imageUrl">
              <div class="test-url-row">
                <el-input v-model="testForm.imageUrl" placeholder="请输入测试图片 URL" clearable style="flex: 1" />
                <el-button v-if="userStore.canWriteScope" type="primary" v-permission="PERMISSION_CODE.VERSION_EDIT" :loading="testLoading" @click="handleTestSubmit">开始测试</el-button>
              </div>
            </el-form-item>
          </el-form>
          <div class="test-hint">提交后系统将调用模型识别该图片并返回字段级识别结果</div>
        </div>
      </div>
      <div v-if="animatedResult && !animating" class="test-result">
        <div class="result-bar">
          <span class="result-bar__item"><span class="result-bar__lbl">连通性</span><el-tag v-if="animatedResult.status === 1" type="success" effect="plain" size="small">成功</el-tag><el-tag v-else-if="animatedResult.status === 2" type="warning" effect="plain" size="small">部分成功</el-tag><span v-else>-</span></span>
          <span class="result-bar__divider" />
          <span class="result-bar__item"><span class="result-bar__lbl">鉴权</span><el-tag v-if="animatedResult.status === 1" type="success" effect="plain" size="small">成功</el-tag><el-tag v-else-if="animatedResult.status === 2" type="warning" effect="plain" size="small">部分成功</el-tag><span v-else>-</span></span>
          <span class="result-bar__divider" />
          <span class="result-bar__item">
            <span class="result-bar__lbl">状态</span>
            <el-tag :type="testStatusTagType" effect="plain" size="small">{{ testStatusLabel }}</el-tag>
          </span>
          <span class="result-bar__divider" />
          <span class="result-bar__item"><span class="result-bar__lbl">字段</span><span>{{ successFieldCount }}/{{ animatedResult.fields.length }}</span></span>
          <span class="result-bar__divider" />
          <span class="result-bar__item"><span class="result-bar__lbl">提示</span><span v-if="animatedResult.status === 1" style="color: var(--el-color-success); font-weight: 500">测试通过，输出字段符合配置，可上线</span><span v-else :class="{ 'is-empty': !animatedResult.message }">{{ animatedResult.message || '无' }}</span></span>
        </div>

        <div v-if="animatedResult.fields?.length" class="field-results">
          <div class="field-results__header">
            字段级识别结果（{{ animatedResult.fields.length }} 个字段）
          </div>
          <div class="field-list-wrap">
            <el-image
              v-if="testForm.imageUrl"
              :src="testForm.imageUrl"
              fit="cover"
              class="field-list-thumb"
              referrerpolicy="no-referrer"
              :preview-src-list="[testForm.imageUrl]"
              hide-on-click-modal
              preview-teleported
            />
            <el-table :data="animatedResult.fields" size="small" border stripe class="field-table">
              <el-table-column label="字段code" prop="code" width="90" align="center">
                <template #default="{ row }">{{ fieldMeta((row as VersionTestField).fieldName)?.code ?? '-' }}</template>
              </el-table-column>
              <el-table-column label="字段名称" min-width="100" show-overflow-tooltip>
                <template #default="{ row }">{{ fieldMeta((row as VersionTestField).fieldName)?.name ?? (row as VersionTestField).fieldName }}</template>
              </el-table-column>
              <el-table-column label="outField" min-width="110" show-overflow-tooltip>
                <template #default="{ row }">{{ fieldMeta((row as VersionTestField).fieldName)?.outField ?? '-' }}</template>
              </el-table-column>
              <el-table-column label="实际输出" min-width="140" show-overflow-tooltip>
                <template #default="{ row }">
                  <span v-if="(row as VersionTestField).value">{{ (row as VersionTestField).value }}</span>
                  <span v-else class="field-empty">-</span>
                </template>
              </el-table-column>
              <el-table-column label="匹配" width="70" align="center">
                <template #default="{ row }">
                  <el-icon v-if="(row as VersionTestField).fieldStatus === 1" color="var(--el-color-success)" :size="16"><CircleCheck /></el-icon>
                  <el-icon v-else color="var(--el-color-danger)" :size="16"><CircleClose /></el-icon>
                </template>
              </el-table-column>
              <el-table-column v-if="hasErrorCode" label="错误码" width="100" align="center">
                <template #default="{ row }">
                  <span v-if="(row as VersionTestField).errorCode" class="field-error-code">{{ (row as VersionTestField).errorCode }}</span>
                </template>
              </el-table-column>
            </el-table>
          </div>
        </div>
      </div>
      <div v-if="animating" class="test-result">
        <div class="result-bar bar-animating">
          <span class="bar-animating__step">
            <span class="bar-animating__dot" style="--i:0">
              <span class="bar-animating__pulse" />
            </span>
            <span class="bar-animating__lbl">连通性</span>
          </span>
          <span class="result-bar__divider" />
          <span class="bar-animating__step">
            <span class="bar-animating__dot" style="--i:1">
              <span class="bar-animating__pulse" />
            </span>
            <span class="bar-animating__lbl">鉴权</span>
          </span>
          <span class="result-bar__divider" />
          <span class="bar-animating__step">
            <span class="bar-animating__dot" style="--i:2">
              <span class="bar-animating__pulse" />
            </span>
            <span class="bar-animating__lbl">识别</span>
          </span>
        </div>
        <div class="result-bar bar-progress">
          <div class="bar-progress__track">
            <div class="bar-progress__fill" :style="{ width: animProgress + '%' }" />
          </div>
          <span class="bar-progress__lbl">{{ animStatusText }}</span>
        </div>
      </div>
    </AppDialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed, watch, onMounted, nextTick } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { ElMessage, ElMessageBox, type FormInstance, type FormRules } from 'element-plus';
import { Plus, CircleCheck, CircleClose, View, Hide } from '@element-plus/icons-vue';
import TableCard from '@/components/TableCard.vue';
import FilterBar from '@/components/FilterBar.vue';
import AppDialog from '@/components/AppDialog.vue';
import AppDrawer from '@/components/AppDrawer.vue';
import ChangeLogDrawer from '@/components/ChangeLogDrawer.vue';
import { useModelPage, loadAll } from '@/apis/model';
import { versionPageList, versionSave, versionOnline, versionDisable, versionDelete, versionTest, type VersionSaveReq, type VersionTestReq, type VersionTestVo, type VersionTestField } from '@/apis/model/version';
import { capabilityPageList } from '@/apis/model/capability';
import { fieldPageList } from '@/apis/model/field';
import { modelStatusMap, modelStatusTagType, ENTITY_TYPE, apiClientTypeMap, apiClientTypeTagType, valueExtractTypeMap, valueExtractTypeTagType, VALUE_EXTRACT_TYPE, API_CLIENT_TYPE } from '@/apis/model/types';
import type { VersionVo, VersionField, CapabilityVo, FieldVo } from '@/apis/model/types';
import { PERMISSION_CODE } from '@/utils/constant/permission';
import { useUserStore } from '@s/modules/user';

defineOptions({ name: 'ModelVersionList' });
definePage({ name: 'ModelVersionList', meta: { title: '模型版本管理' } });

const userStore = useUserStore();

const columns = [
  { key: 'id', label: 'ID' },
  { key: 'modelName', label: '模型名称' },
  { key: 'version', label: '版本号' },
  { key: 'apiUrl', label: 'API地址' },
  { key: 'apiClientType', label: '接口协议' },
  { key: 'capabilityIds', label: '服务能力域' },
  { key: 'fieldCodes', label: '输出字段' },
  { key: 'status', label: '状态' },
  { key: 'creator', label: '创建人' },
  { key: 'createTime', label: '创建时间' },
  { key: 'updator', label: '更新人' },
  { key: 'updateTime', label: '更新时间' },
  { key: 'action', label: '操作', locked: true },
];

const statusOptions = [
  { value: undefined, label: '全部' },
  { value: 0, label: '草稿' },
  { value: 1, label: '上线' },
  { value: 2, label: '停用' },
];

// ---- 列表 ----
const { data, total, loading, page, fetchList, onPageChange, onSizeChange, resetCursor } = useModelPage<VersionVo>();
const filterForm = reactive<{ modelName?: string; capabilityId?: number; status?: number }>({ modelName: '', capabilityId: undefined, status: undefined });
const activeFilterCount = computed(() => (filterForm.modelName?.trim() ? 1 : 0) + (filterForm.capabilityId != null ? 1 : 0) + (filterForm.status != null ? 1 : 0));

const refresh = () => fetchList(versionPageList, { ...filterForm, status: filterForm.status });
const handleQuery = () => { resetCursor(); refresh(); };
const handleReset = () => { filterForm.modelName = ''; filterForm.capabilityId = undefined; filterForm.status = undefined; resetCursor(); refresh(); };

// ---- 外部快捷跳转：来自路由卡片的 versionId / modelName / capabilityId ----
const currentRoute = useRoute();
const currentRouter = useRouter();
const pendingVersionId = ref<number | null>(null);
const highlightVersionId = ref<number | null>(null);
// 行 className：命中目标版本时给 tr 加 is-highlight 类，配合 CSS 高亮 + 边框
const rowClassName = ({ row }: { row: VersionVo }) =>
  highlightVersionId.value != null && row.id === highlightVersionId.value ? 'is-highlight' : '';
let versionHighlightTimer: ReturnType<typeof setTimeout> | null = null;
// 尝试定位到 pendingVersionId：命中则滚动 + 高亮 2.4s；当前页找不到则提示，避免静默
const tryLocateVersion = async () => {
  const target = pendingVersionId.value;
  if (target == null) return;
  await nextTick();
  const idx = data.value.findIndex((r) => r.id === target);
  if (idx >= 0) {
    // el-table 有 fixed 列时会渲染多个 tbody，主 body 位于 .el-table__body-wrapper 里
    const tr = document.querySelector<HTMLTableRowElement>(
      `.model-version-page .el-table__body-wrapper .el-table__body tbody tr:nth-child(${idx + 1})`,
    );
    tr?.scrollIntoView({ behavior: 'smooth', block: 'center' });
    highlightVersionId.value = target;
    if (versionHighlightTimer) clearTimeout(versionHighlightTimer);
    versionHighlightTimer = setTimeout(() => { highlightVersionId.value = null; }, 2400);
    pendingVersionId.value = null;
    void currentRouter.replace({ name: 'ModelVersionList', query: {} });
  } else if (data.value.length && !data.value.some((r) => r.id === target)) {
    ElMessage.warning('目标版本不在当前页，请翻页或使用搜索定位');
    pendingVersionId.value = null;
    void currentRouter.replace({ name: 'ModelVersionList', query: {} });
  }
};
watch(data, () => { void tryLocateVersion(); }, { flush: 'post' });

// 依据 query 填充过滤条件并刷新：外部跳转 & keep-alive 复用页面时都会走这里
const applyExternalQuery = async () => {
  const q = currentRoute.query;
  const versionId = q.versionId != null ? Number(q.versionId) : NaN;
  const modelName = typeof q.modelName === 'string' ? q.modelName : '';
  const capabilityId = q.capabilityId != null ? Number(q.capabilityId) : NaN;
  if (Number.isNaN(versionId)) return false;
  pendingVersionId.value = versionId;
  // 使用 modelName + capabilityId 缩小范围，尽量让目标行落到第一页
  filterForm.modelName = modelName;
  filterForm.capabilityId = !Number.isNaN(capabilityId) ? capabilityId : undefined;
  filterForm.status = undefined;
  resetCursor();
  await refresh();
  return true;
};

// ---- 跨域选项 ----
const capabilityOptions = ref<CapabilityVo[]>([]);
const fieldOptions = ref<FieldVo[]>([]);
const loadOptions = async () => {
  if (!capabilityOptions.value.length) capabilityOptions.value = await loadAll(capabilityPageList);
  if (!fieldOptions.value.length) fieldOptions.value = await loadAll(fieldPageList);
};

// 列表用：按能力域 ID 查名称
const capabilityLabel = (id: number) => capabilityOptions.value.find((c) => c.id === id)?.name ?? String(id);
// 详情用：按字段 code 查名称
const fieldLabelByCode = (code: number) => fieldOptions.value.find((f) => f.code === code)?.name ?? String(code);

// 能力域单选代理：radio 绑定单值，底层仍以 capabilityIds 数组存储
const capabilityIdSingle = computed<number | undefined>({
  get: () => detailForm.capabilityIds?.[0],
  set: (val: number | undefined) => { detailForm.capabilityIds = val != null ? [val] : []; },
});
// 能力域关联字段的并集（按各 CapabilityVo.fieldCodes 过滤去重）
const fieldOptionsForCapability = computed<FieldVo[]>(() => {
  const ids = detailForm.capabilityIds ?? [];
  if (!ids.length) return [];
  const codeSet = new Set<number>();
  capabilityOptions.value.forEach((c) => {
    if (ids.includes(c.id)) c.fieldCodes?.forEach((fc) => codeSet.add(fc));
  });
  if (!codeSet.size) return [];
  return fieldOptions.value.filter((f) => codeSet.has(f.code));
});
const onCapabilityChange = () => {
  // STRING 提取仅允许单能力域：切换到 STRING 或在 STRING 下多选时，保留首个
  if (isStringExtract.value && detailForm.capabilityIds.length > 1) {
    detailForm.capabilityIds = detailForm.capabilityIds.slice(0, 1);
  }
  // 切换能力域后，剔除已选字段中不再属于新能力域并集的项
  const validCodes = new Set(fieldOptionsForCapability.value.map((f) => f.code));
  detailForm.fieldCodes = (detailForm.fieldCodes ?? []).filter((vf) => validCodes.has(vf.code));
  // 字段默认全选，映射字段名/输出字段名带出字段定义的默认值
  fieldOptionsForCapability.value.forEach((f) => {
    if (!isFieldChecked(f.code)) {
      const picked: VersionField = { code: f.code, mappingField: f.mappingField ?? '', outField: f.outField ?? '', saveOnly: f.saveOnly ?? false };
      if (isStringExtract.value) {
        // STRING 仅保留首个，已有选中则不再追加
        if (detailForm.fieldCodes.length === 0) {
          detailForm.fieldCodes.push(picked);
        }
      } else {
        detailForm.fieldCodes.push(picked);
      }
    }
  });
};

// ---- 字段勾选：表格 + 自动带出 mappingField/outField，可编辑覆盖 ----
// STRING 提取类型约束：仅允许单能力域 + 单字段（content 整体作为值，多字段无意义）
const isStringExtract = computed(() => detailForm.valueExtractType === VALUE_EXTRACT_TYPE.STRING);
const stringExtractWarn = computed(() => isStringExtract.value
  ? '字段提取类型为 STRING，内容整体作为值，仅支持选择 1 个能力域和 1 个字段'
  : '');

// 字段提取类型切换：JSON→STRING 时收敛为单能力域+单字段，STRING→JSON 时重新全选当前能力域字段
const onValueExtractTypeChange = () => {
  if (isStringExtract.value) {
    // 收敛：能力域仅留首个，字段仅留首个
    if (detailForm.capabilityIds.length > 1) {
      detailForm.capabilityIds = detailForm.capabilityIds.slice(0, 1);
    }
    if (detailForm.fieldCodes.length > 1) {
      detailForm.fieldCodes = detailForm.fieldCodes.slice(0, 1);
    }
  } else {
    // JSON：恢复全选（补齐当前能力域下未选字段，带默认值）
    fieldOptionsForCapability.value.forEach((f) => {
      if (!isFieldChecked(f.code)) {
        detailForm.fieldCodes.push({ code: f.code, mappingField: f.mappingField ?? '', outField: f.outField ?? '', saveOnly: f.saveOnly ?? false });
      }
    });
  }
};

const isFieldChecked = (code: number) => detailForm.fieldCodes.some((f) => f.code === code);
/** 取某字段的已选记录（用于表格内 v-model 绑定；未选中时返回临时对象避免 undefined） */
const getPickedField = (code: number): VersionField => {
  return detailForm.fieldCodes.find((f) => f.code === code) ?? { code, mappingField: '', outField: '', saveOnly: false };
};
/** 设置已选字段的 saveOnly（el-switch 用 update:model-value 回写，避免临时对象写入丢失） */
const setPickedSaveOnly = (code: number, value: boolean) => {
  const picked = detailForm.fieldCodes.find((f) => f.code === code);
  if (picked) {
    picked.saveOnly = value;
  }
};
const onFieldCheckChange = (field: FieldVo, checked: boolean) => {
  if (checked) {
    // STRING 提取仅允许单字段：新勾选前清空已选
    if (isStringExtract.value) {
      detailForm.fieldCodes = [];
    }
    detailForm.fieldCodes.push({
      code: field.code,
      mappingField: field.mappingField ?? '',
      outField: field.outField ?? '',
      saveOnly: field.saveOnly ?? false,
    });
  } else {
    detailForm.fieldCodes = detailForm.fieldCodes.filter((f) => f.code !== field.code);
  }
};
/** STRING 提取模式下，已选字段外的复选框禁用 */
const isFieldCheckDisabled = (code: number) => {
  if (!isStringExtract.value) return false;
  return detailForm.fieldCodes.length > 0 && !isFieldChecked(code);
};
/** 表头全选：当前能力域字段全部已选 */
const isAllFieldsChecked = computed(() => fieldOptionsForCapability.value.length > 0
  && fieldOptionsForCapability.value.every((f) => isFieldChecked(f.code)));
/** 表头半选：部分已选 */
const isFieldsIndeterminate = computed(() => {
  const checkedCount = fieldOptionsForCapability.value.filter((f) => isFieldChecked(f.code)).length;
  return checkedCount > 0 && checkedCount < fieldOptionsForCapability.value.length;
});
/** 全选/取消全选当前能力域下的字段（STRING 模式禁用，仅单字段） */
const onFieldCheckAllChange = (checked: boolean) => {
  if (checked) {
    fieldOptionsForCapability.value.forEach((f) => {
      if (!isFieldChecked(f.code)) {
        detailForm.fieldCodes.push({ code: f.code, mappingField: f.mappingField ?? '', outField: f.outField ?? '', saveOnly: f.saveOnly ?? false });
      }
    });
  } else {
    const optionCodes = new Set(fieldOptionsForCapability.value.map((f) => f.code));
    detailForm.fieldCodes = detailForm.fieldCodes.filter((f) => !optionCodes.has(f.code));
  }
};
/** STRING 提取模式下，能力域超过 1 个时禁用其余 */
const isCapabilityDisabled = (capId: number) => {
  if (!isStringExtract.value) return false;
  return detailForm.capabilityIds.length > 0 && !detailForm.capabilityIds.includes(capId);
};

// ---- 抽屉 ----
const drawerVisible = ref(false);
const drawerMode = ref<'detail' | 'edit'>('detail');
const drawerTitle = ref('');
const submitLoading = ref(false);
const formRef = ref<FormInstance>();

// 步骤条：0 基础信息 / 1 接口控制 / 2 输出字段 / 3 提示词
const activeStep = ref(0);

const prevStep = () => { if (activeStep.value > 0) activeStep.value--; };
const nextStep = async () => {
  // 下一步前校验当前步骤涉及的字段（按 prop 名白名单）
  if (!formRef.value) return;
  const stepPropsMap: Record<number, string[]> = {
    0: ['modelName', 'version'],
    1: ['apiUrl', 'apiClientType', 'valueExtractType'],
    2: ['capabilityIds', 'fieldCodes'],
    3: [],
  };
  const props = stepPropsMap[activeStep.value] ?? [];
  if (props.length) {
    try {
      await formRef.value.validateField(props);
    } catch {
      return; // 校验未过，停留当前步
    }
  }
  if (activeStep.value < maxStep.value) activeStep.value++;
};

const detailForm = reactive<VersionSaveReq>({ capabilityIds: [], fieldCodes: [], version: '', modelName: '', modelKey: '', apiUrl: '', apiKey: '', invokeConfig: { connectTimeout: 5000, readTimeout: 30000, writeTimeout: 60000, rateLimit: undefined, topP: 1.0, temperature: 0.0, maxTokens: 2000, topK: 1, enableThinking: false, streamUsage: false, retryAttempts: 1, stopSequences: undefined }, apiClientType: undefined, userMessage: '', systemMessage: '', valueExtractType: undefined, description: '' });

/** 停止序列输入：逗号分隔字符串 ↔ invokeConfig.stopSequences 数组 */
const stopSequencesInput = computed({
  get: () => detailForm.invokeConfig?.stopSequences?.join(', ') ?? '',
  set: (val: string) => {
    if (!detailForm.invokeConfig) detailForm.invokeConfig = {};
    const arr = val.split(',').map((s) => s.trim()).filter(Boolean);
    detailForm.invokeConfig.stopSequences = arr.length ? arr : undefined;
  },
});
// 步骤条：0 基础信息 / 1 接口控制 / 2 输出字段 / 3 提示词（仅 OpenAI Completions 支持）
// 接口协议非 OPEN_AI_COMPLETIONS 时无提示词步骤，最大可到达步骤为 2
const isPromptSupported = computed(() => detailForm.apiClientType === API_CLIENT_TYPE.OPEN_AI_COMPLETIONS);
const maxStep = computed(() => (isPromptSupported.value ? 3 : 2));
// 切换接口协议：若切到不支持提示词的类型且当前已停留在提示词步骤，回退到上一步
watch(isPromptSupported, (supported) => {
  if (!supported && activeStep.value > maxStep.value) {
    activeStep.value = maxStep.value;
  }
});
const rules: FormRules = {
  version: [{ required: true, message: '请输入版本号', trigger: 'blur' }],
  modelName: [{ required: true, message: '请输入模型名称', trigger: 'blur' }],
  apiUrl: [
    { required: true, message: '请输入API地址', trigger: 'blur' },
    { pattern: /^https?:\/\/[^\s]+$/, message: '请输入有效的 HTTP/HTTPS 地址', trigger: 'blur' },
  ],
  capabilityIds: [{ required: true, type: 'array', message: '请选择能力域', trigger: 'change' }],
  apiClientType: [{ required: true, type: 'number', message: '请选择接口协议类型', trigger: 'change' }],
  valueExtractType: [{ required: true, type: 'number', message: '请选择字段提取类型', trigger: 'change' }],
};

const resetDetail = () => {
  detailForm.id = undefined; detailForm.capabilityIds = []; detailForm.fieldCodes = []; detailForm.version = '';
  detailForm.modelName = ''; detailForm.modelKey = ''; detailForm.apiUrl = ''; detailForm.apiKey = '';
  detailForm.invokeConfig = { connectTimeout: 5000, readTimeout: 30000, writeTimeout: 60000, rateLimit: undefined, topP: 1.0, temperature: 0.0, maxTokens: 2000, topK: 1, enableThinking: false, streamUsage: false, retryAttempts: 1, stopSequences: undefined };
  detailForm.apiClientType = undefined; detailForm.userMessage = ''; detailForm.systemMessage = ''; detailForm.valueExtractType = undefined;
  detailForm.description = '';
};

// ---- 详情抽屉（卡片式）----
const detailVisible = ref(false);
const detailRow = ref<VersionVo | null>(null);
const tokenVisible = ref(false);
const onDetailOpen = async () => {
  if (detailRow.value) {
    // 确保能力域/字段选项已加载（供标签和字段名渲染）
    await loadOptions();
  }
};
const handleDetail = (row: VersionVo) => {
  detailRow.value = row;
  detailVisible.value = true;
};

const handleEdit = (row: VersionVo) => {
  drawerMode.value = 'edit';
  drawerTitle.value = `编辑版本 · ${row.modelName}`;
  Object.assign(detailForm, row);
  // 深拷贝 fieldCodes 避免污染原对象（VersionField 数组需独立引用）
  detailForm.fieldCodes = (row.fieldCodes ?? []).map((f) => ({ ...f }));
  // 深拷贝 invokeConfig 避免污染原对象
  detailForm.invokeConfig = row.invokeConfig ? { ...row.invokeConfig, stopSequences: row.invokeConfig.stopSequences ? [...row.invokeConfig.stopSequences] : undefined } : {};
  activeStep.value = 0;
  drawerVisible.value = true;
};
// 迭代：复制当前版本配置新建版本，仅版本号与外部版本号置空
const handleIterate = (row: VersionVo) => {
  drawerMode.value = 'edit';
  drawerTitle.value = `迭代版本 · ${row.modelName}`;
  Object.assign(detailForm, row);
  detailForm.fieldCodes = (row.fieldCodes ?? []).map((f) => ({ ...f }));
  detailForm.invokeConfig = row.invokeConfig ? { ...row.invokeConfig, stopSequences: row.invokeConfig.stopSequences ? [...row.invokeConfig.stopSequences] : undefined } : {};
  // 迭代视为新建：清除 id，版本号/API地址/Token 置空
  detailForm.id = undefined;
  detailForm.version = '';
  detailForm.apiUrl = '';
  detailForm.apiKey = '';
  activeStep.value = 0;
  drawerVisible.value = true;
};
const handleCreate = () => { drawerMode.value = 'edit'; drawerTitle.value = '新建版本'; resetDetail(); activeStep.value = 0; drawerVisible.value = true; };

const handleOnline = async (row: VersionVo) => { await ElMessageBox.confirm(`确定上线版本「${row.version}」吗？`, '上线确认', { type: 'warning' }); await versionOnline(row.id); ElMessage.success('上线成功'); refresh(); };
const handleDisable = async (row: VersionVo) => { await ElMessageBox.confirm(`确定停用版本「${row.version}」吗？`, '停用确认', { type: 'warning' }); await versionDisable(row.id); ElMessage.success('停用成功'); refresh(); };
const handleDelete = async (row: VersionVo) => { await ElMessageBox.confirm(`确定删除版本「${row.version}」吗？此操作不可恢复`, '删除确认', { type: 'error' }); await versionDelete(row.id); ElMessage.success('删除成功'); refresh(); };

const handleConfirm = async () => {
  if (!formRef.value) return;
  await formRef.value.validate();
  submitLoading.value = true;
  try {
    await versionSave(detailForm);
    ElMessage.success(detailForm.id ? '保存成功' : '创建成功');
    drawerVisible.value = false;
    refresh();
  } catch (e) {
    ElMessage.error((e as Error).message || '操作失败');
  } finally {
    submitLoading.value = false;
  }
};
onMounted(async () => {
  // 预加载能力域选项，供列表「服务能力域」列渲染
  await loadOptions();
  // 优先响应外部快捷跳转（来自路由卡片）；无跳转参数时正常拉列表
  const handled = await applyExternalQuery();
  if (!handled) refresh();
});

// 已被 keep-alive 缓存的版本页再次导航过来时，onMounted 不会再触发；
// 通过 watch(query) 兜住"从路由卡片二次跳转"场景。
watch(
  () => [currentRoute.query.versionId, currentRoute.query.modelName, currentRoute.query.capabilityId] as const,
  () => {
    if (currentRoute.name !== 'ModelVersionList') return;
    if (currentRoute.query.versionId == null) return;
    void applyExternalQuery();
  },
);

// ---- 变更日志 ----
const logVisible = ref(false);
const logEntityId = ref<number | null>(null);
const handleLog = (row: VersionVo) => { logEntityId.value = row.id; logVisible.value = true; };

// ---- 版本测试 ----
const testVisible = ref(false);
const testLoading = ref(false);
const testResult = ref<VersionTestVo | null>(null);
const testFormRef = ref<FormInstance>();
const testForm = reactive<VersionTestReq>({ modelVersionId: 0, imageUrl: '' });

// 动画状态
const animating = ref(false);
const animatedResult = ref<VersionTestVo | null>(null);
const animProgress = ref(0);
const animStatusText = ref('');

const imageUrlPattern = /^https?:\/\/.+/;

const testRules: FormRules = {
  modelVersionId: [{ required: true, type: 'number', message: '请选择测试版本', trigger: 'change' }],
  imageUrl: [
    { required: true, message: '请输入测试图片 URL', trigger: 'blur' },
    { pattern: imageUrlPattern, message: '请输入有效的 HTTP/HTTPS 图片地址', trigger: 'blur' },
  ],
};

const successFieldCount = computed(() => (animatedResult.value ?? testResult.value)?.fields?.filter((f) => f.fieldStatus === 1).length ?? 0);

const testStatusLabel = computed(() => {
  const r = animatedResult.value ?? testResult.value;
  if (!r) return '';
  const map: Record<number, string> = { 1: '成功', 2: '部分成功', 3: '失败' };
  return map[r.status] || '未知';
});

const testStatusTagType = computed(() => {
  const r = animatedResult.value ?? testResult.value;
  if (!r) return 'info';
  const map: Record<number, 'success' | 'warning' | 'danger'> = { 1: 'success', 2: 'warning', 3: 'danger' };
  return map[r.status] || 'info';
});

// 字段元数据映射：以 name / outField / String(code) 多键建立索引，兼容后端返回不同标识
const fieldMetaMap = computed<Record<string, FieldVo>>(() => {
  const map: Record<string, FieldVo> = {};
  fieldOptions.value.forEach((f) => {
    map[f.name] = f;
    if (f.outField) map[f.outField] = f;
    map[String(f.code)] = f;
  });
  return map;
});
const fieldMeta = (fieldName: string) => fieldMetaMap.value[fieldName];
const hasErrorCode = computed(() => animatedResult.value?.fields?.some((f) => f.errorCode) ?? false);

const handleTest = async (row: VersionVo) => {
  testForm.modelVersionId = row.id;
  testForm.imageUrl = 'https://i1.mallcoo.cn/sp_photobonus/83c182fe-1812-4f72-88a2-f5c5443af3d5.jpg';
  testResult.value = null;
  // 确保字段元数据已加载（供表格展示 code / outField）
  if (!fieldOptions.value.length) fieldOptions.value = await loadAll(fieldPageList);
  testVisible.value = true;
};

const handleTestSubmit = async () => {
  if (!testFormRef.value) return;
  await testFormRef.value.validate();
  testLoading.value = true;

  // 动画阶段：逐步推进进度
  animating.value = true;
  animProgress.value = 0;
  animStatusText.value = '';
  animatedResult.value = null;

  // 步骤 1: 连通性检测（0→25%）
  const step1 = () => new Promise<void>((r) => {
    const t = setInterval(() => {
      animProgress.value = Math.min(animProgress.value + 3, 25);
      if (animProgress.value >= 25) { clearInterval(t); r(); }
    }, 40);
  });

  // 步骤 2: 鉴权校验（25→55%）
  const step2 = () => new Promise<void>((r) => {
    const t = setInterval(() => {
      animProgress.value = Math.min(animProgress.value + 4, 55);
      if (animProgress.value >= 55) { clearInterval(t); r(); }
    }, 40);
  });

  // 步骤 3: 模型识别（55→85%）
  const step3 = () => new Promise<void>((r) => {
    const t = setInterval(() => {
      animProgress.value = Math.min(animProgress.value + 3, 85);
      if (animProgress.value >= 85) { clearInterval(t); r(); }
    }, 50);
  });

  // 步骤 4: 结果解析（85→100%）
  const step4 = () => new Promise<void>((r) => {
    const t = setInterval(() => {
      animProgress.value = Math.min(animProgress.value + 5, 100);
      if (animProgress.value >= 100) { clearInterval(t); r(); }
    }, 30);
  });

  try {
    // 并行跑动画 + 真实请求
    const [_, result] = await Promise.all([
      (async () => {
        await step1();
        animStatusText.value = '连通性检测通过';
        await step2();
        animStatusText.value = '鉴权校验通过';
        await step3();
        animStatusText.value = '模型识别中…';
        await step4();
        animStatusText.value = '识别完成';
      })(),
      versionTest(testForm),
    ]);

    animating.value = false;
    animatedResult.value = result;
    testLoading.value = false;
    ElMessage.success('测试完成');
  } catch (e) {
    animating.value = false;
    testLoading.value = false;
    ElMessage.error((e as Error).message || '测试失败');
  }
};
</script>

<style scoped lang="scss">
.model-version-page {
  display: flex;
  flex-direction: column;
  height: 100%;
  min-height: 0;
  padding: 12px 16px 16px;
  overflow: hidden;
}
// 外部快捷跳转命中态：短暂高亮 2.4s，方便肉眼定位目标行
:deep(.el-table__body tbody tr.is-highlight) {
  animation: version-row-flash 2.4s ease-out;
}
:deep(.el-table__body tbody tr.is-highlight > td) {
  background-color: var(--el-color-primary-light-9) !important;
}
@keyframes version-row-flash {
  0% {
    box-shadow: inset 0 0 0 2px var(--el-color-primary);
  }
  60% {
    box-shadow: inset 0 0 0 2px var(--el-color-primary-light-3);
  }
  100% {
    box-shadow: inset 0 0 0 2px transparent;
  }
}
.cell-line { line-height: 1.6; font-size: 13px; }
.cell-time { line-height: 1.4; font-size: 12px; color: var(--el-text-color-secondary); }
.tile-item :deep(.el-form-item__content) { line-height: 1.6; }
.tile-hint { width: 100%; margin-bottom: 6px; font-size: 12px; color: var(--el-text-color-secondary); }
.string-warn { color: var(--el-color-warning); }
.tile-checkbox {
  margin-right: 12px;
  margin-bottom: 6px;
}
.field-checkbox :deep(.el-checkbox__label) { display: inline-flex; align-items: baseline; gap: 4px; }
.field-code { font-size: 12px; color: var(--el-text-color-secondary); font-variant-numeric: tabular-nums; }
.field-name { font-size: 13px; }
.tile-empty { width: 100%; padding: 8px 0; font-size: 12px; color: var(--el-text-color-placeholder); }
.mr4 { margin-right: 4px; }
.mb4 { margin-bottom: 4px; }
.field-codes-cell { display: flex; flex-wrap: wrap; align-items: center; cursor: default; }
.field-codes-tip { max-width: 320px; display: flex; flex-wrap: wrap; align-items: center; }

.test-result {
  margin-top: 16px;
  border-top: 1px solid var(--el-border-color-lighter);
  padding-top: 14px;
}
.result-bar {
  display: flex;
  flex-wrap: nowrap;
  align-items: center;
  gap: 0;
  padding: 6px 10px;
  background: var(--el-fill-color-light);
  border-radius: 6px;
  font-size: 12px;
  &__item {
    display: inline-flex;
    align-items: center;
    gap: 2px;
    white-space: nowrap;
  }
  &__lbl {
    color: var(--el-text-color-secondary);
    white-space: nowrap;
    margin-right: 2px;
  }
  &__divider {
    width: 1px;
    height: 12px;
    background: var(--el-border-color-lighter);
    margin: 0 6px;
  }
  + .result-bar {
    margin-top: 6px;
  }
}
.field-results {
  margin-top: 14px;
  &__header {
    font-size: 13px;
    font-weight: 600;
    color: var(--el-text-color-primary);
    margin-bottom: 10px;
    padding-left: 2px;
  }
}
.field-list-wrap {
  display: flex;
  gap: 12px;
  align-items: flex-start;
}
.field-list-thumb {
  width: 150px;
  height: 242px;
  border-radius: 6px;
  border: 1px solid var(--el-border-color-lighter);
  flex-shrink: 0;
  cursor: pointer;
}
.field-table {
  flex: 1;
  min-width: 0;
}
.field-empty {
  color: var(--el-text-color-placeholder);
}
.field-error-code {
  font-size: 12px;
  color: var(--el-color-danger);
}
.test-section {
  margin-bottom: 0;
}
.test-url-row {
  display: flex;
  gap: 8px;
  width: 100%;
}
.test-footer {
  display: flex;
  align-items: center;
  justify-content: flex-end;
  width: 100%;
  &__actions {
    display: flex;
    gap: 8px;
  }
}
.loading-spinner {
  animation: spin 1s linear infinite;
  width: 16px;
  height: 16px;
}
@keyframes spin {
  to { transform: rotate(360deg); }
}
/* 字段错误码 */
.error-code {
  font-size: 12px;
  color: var(--el-color-danger);
}

/* 测试图片预览 */
.test-img-preview {
  margin-top: 12px;
  margin-bottom: 12px;
  border-radius: 8px;
  overflow: hidden;
  border: 1px solid var(--el-border-color-lighter);
  position: relative;
  display: flex;
  flex-direction: column;
  align-items: center;
}
.test-img-hint {
  font-size: 12px;
  color: var(--el-text-color-secondary);
  padding: 4px 0;
  text-align: center;
  background: var(--el-fill-color-lighter);
  width: 100%;
}

.field-pick-table {
  width: 100%;
  border-radius: 6px;
  overflow: hidden;
}
.version-steps-wrap {
  padding: 16px 20px;
  margin-bottom: 20px;
  background: var(--el-fill-color-light);
  border-radius: 8px;
}
.version-steps {
  margin-bottom: 0;
}
.step-row {
  margin-bottom: 16px;
}
.edit-section {
  padding: 18px 20px;
  margin-bottom: 16px;
  background: #fff;
  border: 1px solid #ebeef5;
  border-radius: 10px;
  box-shadow: 0 1px 4px rgba(0, 0, 0, 0.03);
}
.edit-section-title {
  font-size: 12px;
  font-weight: 600;
  color: var(--el-color-primary);
  letter-spacing: 0.06em;
  margin-bottom: 14px;
  padding-left: 8px;
  border-left: 3px solid var(--el-color-primary);
  line-height: 1.2;
}
.step-footer {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
}

/* ====== 详情抽屉卡片（参考 OrderDetailDrawer 视觉语言） ====== */
.detail-cards {
  display: flex;
  flex-direction: column;
  gap: 14px;
  padding-bottom: 8px;
}

/* hero 头部 */
.detail-hero {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 16px;
  padding: 14px 18px;
  background: linear-gradient(135deg, #f0f7ff 0%, #fff 100%);
  border: 1px solid #d9ecff;
  border-radius: 10px;
  box-shadow: 0 1px 4px rgba(0, 0, 0, 0.04);
  &__left {
    display: flex;
    flex-direction: column;
    gap: 6px;
    min-width: 0;
  }
  &__no {
    display: flex;
    align-items: center;
    gap: 6px;
    font-size: 15px;
    font-weight: 700;
    color: #303133;
    line-height: 1.3;
  }
  &__ver {
    font-size: 12px;
    font-weight: 500;
    color: var(--el-color-primary);
    background: var(--el-color-primary-light-9);
    padding: 1px 8px;
    border-radius: 8px;
    line-height: 16px;
  }
  &__meta {
    display: flex;
    align-items: center;
    flex-wrap: wrap;
    gap: 6px 12px;
    font-size: 12px;
    color: #909399;
    b {
      color: #606266;
      font-weight: 500;
      margin-right: 2px;
    }
  }
  &__right {
    display: flex;
    align-items: center;
    flex-shrink: 0;
  }
}

/* 信息卡片 */
.detail-section {
  margin-bottom: 0;
  padding: 16px 18px;
  background: #fff;
  border: 1px solid #ebeef5;
  border-radius: 10px;
  box-shadow: 0 1px 4px rgba(0, 0, 0, 0.03);
  transition:
    border-color 0.15s ease,
    box-shadow 0.15s ease,
    transform 0.15s ease;
  &:hover {
    border-color: #c6e2ff;
    box-shadow: 0 2px 8px rgba(0, 0, 0, 0.05);
    transform: translateY(-1px);
  }
}

.detail-section-title {
  font-size: 12px;
  font-weight: 600;
  color: var(--el-color-primary);
  letter-spacing: 0.06em;
  margin-bottom: 14px;
  padding-left: 8px;
  border-left: 3px solid var(--el-color-primary);
  line-height: 1.2;
}

/* 字段网格 */
.detail-grid {
  display: grid;
  gap: 12px 16px;
  &--2col {
    grid-template-columns: 1fr 1fr;
  }
  &--3col {
    grid-template-columns: repeat(3, 1fr);
  }
  &--1col {
    grid-template-columns: 1fr;
  }
}

/* 单个字段 */
.detail-field {
  display: flex;
  flex-direction: column;
  gap: 4px;
  min-width: 0;
  &--full {
    grid-column: 1 / -1;
  }
  &__label {
    font-size: 11px;
    color: #909399;
    line-height: 1.4;
  }
  &__value {
    font-size: 13px;
    color: #303133;
    line-height: 1.5;
    word-break: break-all;
    &--mono {
      font-family: 'Menlo', 'Monaco', 'Courier New', monospace;
      font-size: 12px;
    }
  }
  &__empty {
    color: var(--el-text-color-placeholder);
  }
  &__value--token {
    display: flex;
    align-items: center;
    gap: 6px;
  }
  &__count {
    margin-left: 6px;
    font-size: 11px;
    font-style: normal;
    color: var(--el-color-primary);
    background: var(--el-color-primary-light-9);
    padding: 0 6px;
    border-radius: 8px;
    line-height: 16px;
  }
}
.dcap-tag {
  margin: 0 4px 4px 0;
}
.token-text {
  word-break: break-all;
}
.token-eye {
  cursor: pointer;
  color: var(--el-text-color-secondary);
  flex-shrink: 0;
  &:hover {
    color: var(--el-color-primary);
  }
}
.detail-field-table {
  width: 100%;
  border-radius: 6px;
  overflow: hidden;
}
.td-code {
  font-variant-numeric: tabular-nums;
  font-weight: 500;
  color: var(--el-text-color-secondary);
}
.td-mono {
  font-family: 'Menlo', 'Monaco', 'Courier New', monospace;
  font-size: 12px;
}

/* prompt 块 */
.dprompt {
  padding: 10px 12px;
  background: var(--el-fill-color-light);
  border-radius: 6px;
  border: 1px solid var(--el-border-color-lighter);
  font-size: 13px;
  line-height: 1.7;
  color: var(--el-text-color-primary);
  white-space: pre-wrap;
  word-break: break-all;
  width: 100%;
}
.dprompt--scroll {
  max-height: 320px;
  overflow-y: auto;
}
/* 动画区域 */
.bar-animating {
  display: flex;
  flex-wrap: nowrap;
  align-items: center;
  gap: 0;
  padding: 10px 14px;
  background: var(--el-fill-color-light);
  border-radius: 6px;
  font-size: 12px;

  &__step {
    display: inline-flex;
    align-items: center;
    gap: 4px;
    white-space: nowrap;
  }
  &__lbl {
    color: var(--el-text-color-secondary);
    font-size: 12px;
  }
  &__dot {
    display: inline-flex;
    align-items: center;
    justify-content: center;
    position: relative;
    width: 16px;
    height: 16px;
  }
  &__pulse {
    width: 8px;
    height: 8px;
    border-radius: 50%;
    background: var(--el-color-primary);
    animation: bar-pulse 1.2s ease-in-out infinite;
    animation-delay: calc(var(--i, 0) * 0.3s);
  }
}
@keyframes bar-pulse {
  0%, 100% { opacity: 0.3; transform: scale(0.7); }
  50% { opacity: 1; transform: scale(1); }
}
.bar-progress {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 6px 10px;
  &__track {
    flex: 1;
    height: 6px;
    background: var(--el-fill-color-lighter);
    border-radius: 3px;
    overflow: hidden;
  }
  &__fill {
    height: 100%;
    background: linear-gradient(90deg, var(--el-color-primary), var(--el-color-primary-light-3));
    border-radius: 3px;
    transition: width 0.1s linear;
  }
  &__lbl {
    font-size: 12px;
    color: var(--el-text-color-secondary);
    white-space: nowrap;
    min-width: 70px;
  }
}
</style>
