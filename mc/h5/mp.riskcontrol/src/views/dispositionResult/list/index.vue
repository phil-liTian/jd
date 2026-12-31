<template>
  <div class="page-container">
    <div class="page-header">
      <div class="page-title">{{ $route.meta.title }}</div>
    </div>
    <div class="page-body">
      <div class="page-search-container">
        <el-form ref="formRef" :model="searchForm" label-width="auto">
          <!-- 基础信息区 -->
          <el-row :gutter="24">
            <!-- 仅在运营/集团层显示 -->
            <template v-if="appId == 4">
              <el-col :span="6">
                <el-form-item label="集团名称" prop="groupName">
                  <el-input
                    class="wd-320"
                    v-model="searchForm.groupName"
                    placeholder="集团名称"
                    clearable
                  />
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="集团ID" prop="groupId">
                  <el-input
                    class="wd-320"
                    v-model="searchForm.groupId"
                    placeholder="集团ID"
                    clearable
                  />
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="项目名称" prop="projectName">
                  <el-input
                    class="wd-320"
                    v-model="searchForm.projectName"
                    placeholder="项目名称"
                    clearable
                  />
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="项目ID" prop="projectId">
                  <el-input
                    class="wd-320"
                    v-model="searchForm.projectId"
                    placeholder="项目ID"
                    clearable
                  />
                </el-form-item>
              </el-col>
            </template>

            <el-col :span="6">
              <el-form-item label="用户ID" prop="userId">
                <el-input
                  class="wd-320"
                  v-model="searchForm.userId"
                  placeholder="请输入用户ID"
                  clearable
                />
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="手机号国别" prop="phoneCountry">
                <el-input
                  class="wd-320"
                  v-model="searchForm.phoneCountry"
                  placeholder="请输入手机号国别"
                  clearable
                />
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="用户手机号" prop="phone">
                <el-input
                  class="wd-320"
                  v-model="searchForm.phone"
                  placeholder="请输入用户手机号"
                  clearable
                />
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="业务事件ID" prop="businessId">
                <el-input
                  class="wd-320"
                  v-model="searchForm.businessId"
                  placeholder="请输入业务事件ID"
                  clearable
                />
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="业务类型" prop="businessType">
                <el-select
                  class="wd-320"
                  v-model="searchForm.businessType"
                  placeholder="请选择业务类型"
                  clearable
                >
                  <el-option
                    v-for="(label, value) in businessTypeMap"
                    :key="value"
                    :label="label"
                    :value="value"
                  />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="业务场景" prop="businessScene">
                <el-select
                  class="wd-320"
                  v-model="searchForm.scene"
                  placeholder="请选择业务场景"
                  clearable
                >
                  <el-option
                    v-for="(label, value) in businessSceneMap"
                    :key="value"
                    :label="label"
                    :value="value"
                  />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="业务安全等级" prop="securityLevel">
                <el-select
                  class="wd-320"
                  v-model="searchForm.securityLevel"
                  placeholder="请选择业务安全等级"
                  clearable
                >
                  <el-option
                    v-for="item in securityLevelOptions"
                    :key="item.value"
                    :label="item.label"
                    :value="item.value"
                  />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="事件发生时间" prop="eventTimeRange">
                <div class="wd-320">
                  <el-date-picker
                    v-model="searchForm.eventTimeRange"
                    type="datetimerange"
                    range-separator="至"
                    start-placeholder="开始时间"
                    end-placeholder="结束时间"
                    format="YYYY-MM-DD HH:mm:ss"
                    value-format="YYYY-MM-DD HH:mm:ss"
                    :default-time="defaultTime"
                    clearable
                    style="width: 100%"
                  />
                </div>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="查询用户风险等级ID" prop="eventId">
                <el-input
                  class="wd-320"
                  v-model="searchForm.eventId"
                  placeholder="请输入风险等级ID"
                  clearable
                />
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="风险分数叠加敏感度" prop="riskScoreWithSensitivity">
                <el-select
                  class="wd-320"
                  v-model="searchForm.riskScoreWithSensitivity"
                  placeholder="请选择风险分数叠加敏感度"
                  clearable
                >
                  <el-option
                    v-for="item in riskScoreWithSensitivityOptions"
                    :key="item.value"
                    :label="item.label"
                    :value="item.value"
                  />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item v-if="appId == 4" label="平台风险等级" prop="platformRiskLevel">
                <el-select
                  class="wd-320"
                  v-model="searchForm.platformRiskLevel"
                  placeholder="请选择"
                  clearable
                >
                  <el-option
                    v-for="item in riskLevelOptions"
                    :key="item.value"
                    :label="item.label"
                    :value="item.value"
                  />
                </el-select>
              </el-form-item>
              <el-form-item v-if="appId == 5" label="平台风险等级" prop="platformRiskLevelExt">
                <el-select
                  class="wd-320"
                  v-model="searchForm.platformRiskLevelExt"
                  placeholder="请选择"
                  clearable
                >
                  <el-option
                    v-for="item in riskLevelOptions"
                    :key="item.value"
                    :label="item.label"
                    :value="item.value"
                  />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="项目风险等级" prop="projectRiskLevel">
                <el-select
                  class="wd-320"
                  v-model="searchForm.projectRiskLevel"
                  placeholder="请选择"
                  clearable
                >
                  <el-option
                    v-for="item in riskLevelOptions"
                    :key="item.value"
                    :label="item.label"
                    :value="item.value"
                  />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6" v-if="appId == 4">
              <el-form-item label="外部系统风险等级" prop="externalRiskLevel">
                <el-select
                  class="wd-320"
                  v-model="searchForm.externalRiskLevel"
                  placeholder="请选择"
                  clearable
                >
                  <el-option
                    v-for="item in riskLevelOptions"
                    :key="item.value"
                    :label="item.label"
                    :value="item.value"
                  />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="用户风险等级" prop="userRiskLevel">
                <el-select
                  class="wd-320"
                  v-model="searchForm.userRiskLevel"
                  placeholder="请选择"
                  clearable
                >
                  <el-option
                    v-for="item in riskLevelOptions"
                    :key="item.value"
                    :label="item.label"
                    :value="item.value"
                  />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="处置类别" prop="dispositionCategory">
                <el-select
                  class="wd-320"
                  v-model="searchForm.dispositionCategory"
                  placeholder="请选择处置类别"
                  clearable
                >
                  <el-option
                    v-for="(label, value) in dispositionCategoryMap"
                    :key="value"
                    :label="label"
                    :value="value"
                  />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="处置方式" prop="dispositionMethod">
                <el-input
                  class="wd-320"
                  v-model="searchForm.dispositionMethod"
                  placeholder="请输入处置方式"
                  clearable
                />
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="核验结果" prop="verificationResult">
                <el-select
                  class="wd-320"
                  v-model="searchForm.verificationResult"
                  placeholder="请选择核验结果"
                  clearable
                >
                  <el-option
                    v-for="(label, value) in verificationResultMapSearch"
                    :key="value"
                    :label="label"
                    :value="value"
                  />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="拦截资损金额" prop="lossAmountMin">
                <div class="wd-320" style="display: flex; align-items: center">
                  <el-input
                    v-model="searchForm.lossAmountMin"
                    placeholder="最低金额"
                    clearable
                    v-input.float="2"
                    style="flex: 1"
                  />
                  <span style="margin: 0 8px">至</span>
                  <el-input
                    v-model="searchForm.lossAmountMax"
                    placeholder="最高金额"
                    clearable
                    v-input.float="2"
                    style="flex: 1"
                  />
                </div>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="处置时间" prop="dispositionTimeRange">
                <div class="wd-320">
                  <el-date-picker
                    v-model="searchForm.dispositionTimeRange"
                    type="daterange"
                    range-separator="至"
                    start-placeholder="开始时间"
                    end-placeholder="结束时间"
                    format="YYYY-MM-DD"
                    value-format="YYYY-MM-DD HH:mm:ss"
                    :default-time="defaultTime"
                    clearable
                    style="width: 100%"
                  />
                </div>
              </el-form-item>
            </el-col>
          </el-row>
          <!-- 操作按钮 -->
          <el-form-item label=" ">
            <el-button type="primary" @click="handleSearch" :icon="Search" round plain
              >查询</el-button
            >
            <el-button @click="handleReset" round>重置</el-button>
          </el-form-item>
        </el-form>
      </div>
      <div class="page-operator-container">
        <div class="calc-total-tip">
          <span>累计拦截资损金额(元)：{{ calcConfig.totalLossAmount }}</span>
          <span>累计拦截次数：{{ calcConfig.totalInterceptCount }}</span>
          <span>累计核验未通过次数：{{ calcConfig.totalVerificationFailCount }}</span>
        </div>
      </div>
      <div class="page-table-container">
        <el-table
          :data="tableData"
          stripe
          style="width: 100%"
          v-loading="loading"
          element-loading-text="数据加载中..."
        >
          <el-table-column label="业务基础信息" header-align="center" class-name="el-table-column1">
            <template v-if="appId == 4">
              <!-- 仅在运营/集团层显示 -->
              <el-table-column
                prop="groupName"
                label="集团名称"
                width="150"
                header-align="center"
                class-name="el-table-column1-sub"
              />
              <!-- 仅在运营/集团层显示 -->
              <el-table-column
                prop="groupId"
                label="集团ID"
                width="150"
                header-align="center"
                class-name="el-table-column1-sub"
              />
              <!-- 仅在运营/集团层显示 -->
              <el-table-column
                prop="projectName"
                label="项目名称"
                width="150"
                header-align="center"
                class-name="el-table-column1-sub"
              />
              <!-- 仅在运营/集团层显示 -->
              <el-table-column
                prop="projectId"
                label="项目ID"
                width="150"
                header-align="center"
                class-name="el-table-column1-sub"
              />
            </template>

            <el-table-column
              label="用户ID"
              width="150"
              header-align="center"
              class-name="el-table-column1-sub"
            >
              <template #default="scope">
                <div v-if="scope.row.userId && scope.row.userId != 'null'">
                  <el-link type="primary" :href="getUserUrl(scope.row)" target="_blank">{{
                    scope.row.userId
                  }}</el-link>
                </div>
              </template>
            </el-table-column>
            <el-table-column
              prop="phoneCountry"
              label="手机号国别"
              width="150"
              header-align="center"
              class-name="el-table-column1-sub"
            />
            <el-table-column
              prop="phone"
              label="用户手机号"
              width="150"
              header-align="center"
              class-name="el-table-column1-sub"
            />
          </el-table-column>

          <el-table-column label="业务详情" header-align="center" class-name="el-table-column2">
            <el-table-column
              prop="businessId"
              label="业务事件ID"
              min-width="180"
              header-align="center"
              class-name="el-table-column2-sub"
            />
            <el-table-column
              prop="businessType"
              label="业务类型"
              width="180"
              header-align="center"
              class-name="el-table-column2-sub"
            >
              <template #default="scope">
                {{ businessTypeMap[scope.row.businessType] || '-' }}
              </template>
            </el-table-column>
            <el-table-column
              prop="businessScene"
              label="业务场景"
              width="180"
              header-align="center"
              class-name="el-table-column2-sub"
            >
              <template #default="scope">
                {{ businessSceneMap[scope.row.businessScene] || '-' }}
              </template>
            </el-table-column>
            <el-table-column
              prop="securityLevel"
              label="业务安全等级"
              width="150"
              header-align="center"
              class-name="el-table-column2-sub"
            >
              <template #default="scope">
                {{ securityLevelMap[scope.row.securityLevel] || '-' }}
              </template>
            </el-table-column>
            <el-table-column
              prop="eventTime"
              label="事件发生时间"
              width="180"
              header-align="center"
              class-name="el-table-column2-sub"
            >
              <template #default="scope">
                {{ scope.row.eventTime || '-' }}
              </template>
            </el-table-column>
          </el-table-column>

          <el-table-column label="" header-align="center" class-name="el-table-column3">
            <template #header>
              <div class="dis_flex_center">
                用户风险等级详情
                <el-popover placement="top" trigger="hover" popper-class="risk-popover">
                  <!-- 悬浮内容：表格 -->
                  <div class="risk-table-container">
                    <risk-detail-pop></risk-detail-pop>
                  </div>

                  <!-- 触发器：可自定义为文字/标签/按钮 -->
                  <template #reference>
                    <el-icon><Warning /></el-icon>
                  </template>
                </el-popover>
              </div>
            </template>
            <template #default>
              <el-table-column
                prop="eventId"
                label="查询用户风险等级ID"
                width="200"
                header-align="center"
                class-name="el-table-column3-sub"
              />
              <el-table-column
                prop="riskScoreWithSensitivity"
                width="200"
                header-align="center"
                class-name="el-table-column3-sub"
              >
                <template #header>
                  <div class="dis_flex_center">
                    风险分数叠加敏感度
                    <el-popover
                      v-if="appId == 5"
                      placement="top"
                      :width="400"
                      trigger="hover"
                      popper-class="risk-sensitivity-popover"
                    >
                      <div class="popover-content">
                        <div class="title-section">
                          <p class="subtitle" style="margin: 10px 0">
                            风险分数叠加敏感度控制当前系统对风险等级叠加是否敏感
                          </p>
                        </div>

                        <el-link
                          type="primary"
                          :underline="false"
                          @click="gotoBasicConfig"
                          style="margin-bottom: 10px"
                        >
                          点击查看风险分数叠加敏感度配置
                        </el-link>
                      </div>

                      <template #reference>
                        <el-icon><Warning /></el-icon>
                      </template>
                    </el-popover>
                  </div>
                </template>
                <template #default="scope">
                  {{ riskScoreWithSensitivityMap[scope.row.riskScoreWithSensitivity] || '-' }}
                </template>
              </el-table-column>

              <el-table-column
                prop="projectRiskLevel"
                width="200"
                header-align="center"
                class-name="el-table-column3-sub"
              >
                <template #header>
                  <div class="dis_flex_center">
                    项目风险等级
                    <el-popover
                      placement="top"
                      width="auto"
                      trigger="hover"
                      content="根据项目自定义策略，计算出的风险等级"
                    >
                      <template #reference>
                        <el-icon><Warning /></el-icon>
                      </template>
                    </el-popover>
                  </div>
                </template>
                <template #default="scope">
                  <el-button
                    v-if="
                      checkPermission([
                        {
                          appId: '5',
                          permissions: [qyPermisstion.PrjProjectRiskScoreDetailView],
                        },
                        {
                          appId: '4',
                          permissions: [qyPermisstion.OpProjectRiskScoreDetailView],
                        },
                      ])
                    "
                    type="primary"
                    link
                    @click="handlePreviewProjectStrategyRiskScore(scope.row)"
                  >
                    {{ riskLevelMap[scope.row.projectRiskLevel] || '-' }}
                  </el-button>
                  <span v-else>{{ riskLevelMap[scope.row.projectRiskLevel] || '-' }}</span>
                </template>
              </el-table-column>

              <el-table-column
                v-if="appId == 4"
                prop="externalRiskLevel"
                width="200"
                header-align="center"
                class-name="el-table-column3-sub"
              >
                <template #header>
                  <div class="dis_flex_center">
                    外部系统风险等级
                    <el-popover
                      placement="top"
                      width="auto"
                      trigger="hover"
                      content="根据外部系统策略，计算出的风险等级"
                    >
                      <template #reference>
                        <el-icon><Warning /></el-icon>
                      </template>
                    </el-popover>
                  </div>
                </template>
                <template #default="scope">
                  <span>{{ riskLevelMap[scope.row.externalRiskLevel] || '-' }}</span>
                </template>
              </el-table-column>

              <el-table-column
                v-if="appId == 4"
                prop="platformRiskLevel"
                width="200"
                header-align="center"
                class-name="el-table-column3-sub"
              >
                <template #header>
                  <div class="dis_flex_center">
                    平台风险等级
                    <el-popover
                      placement="top"
                      width="auto"
                      trigger="hover"
                      content="根据平台策略，计算出的风险等级"
                    >
                      <template #reference>
                        <el-icon><Warning /></el-icon>
                      </template>
                    </el-popover>
                  </div>
                </template>
                <template #default="scope">
                  <el-button
                    v-if="
                      checkPermission([
                        {
                          appId: '4',
                          permissions: [qyPermisstion.OpPlatformRiskScoreDetailView],
                        },
                      ])
                    "
                    type="primary"
                    link
                    @click="handlePreviewPlatformStrategyRiskScore(scope.row)"
                  >
                    {{ riskLevelMap[scope.row.platformRiskLevel] || '-' }}
                  </el-button>
                  <span v-else>{{ riskLevelMap[scope.row.platformRiskLevel] || '-' }}</span>
                </template>
              </el-table-column>

              <el-table-column
                v-if="appId == 5"
                prop="platformRiskLevelExt"
                width="200"
                header-align="center"
                class-name="el-table-column3-sub"
              >
                <template #header>
                  <div class="dis_flex_center">
                    平台风险等级
                    <el-popover
                      placement="top"
                      width="auto"
                      trigger="hover"
                      content="根据平台策略，计算出的风险等级"
                    >
                      <template #reference>
                        <el-icon><Warning /></el-icon>
                      </template>
                    </el-popover>
                  </div>
                </template>
                <template #default="scope">
                  <span>{{ riskLevelMap[scope.row.platformRiskLevelExt] || '-' }}</span>
                </template>
              </el-table-column>

              <el-table-column
                prop="userRiskLevel"
                width="200"
                header-align="center"
                class-name="el-table-column3-sub"
              >
                <template #header>
                  <div class="dis_flex_center">
                    用户风险等级
                    <el-popover
                      placement="top"
                      width="auto"
                      trigger="hover"
                      content="根据项目自定义策略、平台策略、外部策略共同计算出的风险等级"
                    >
                      <template #reference>
                        <el-icon><Warning /></el-icon>
                      </template>
                    </el-popover>
                  </div>
                </template>
                <template #default="scope">
                  <span>{{ riskLevelMap[scope.row.userRiskLevel] || '-' }}</span>
                </template>
              </el-table-column>
            </template>
          </el-table-column>

          <el-table-column label="业务处置结果" header-align="center" class-name="el-table-column4">
            <el-table-column
              prop="dispositionCategory"
              label="处置类别"
              width="180"
              header-align="center"
              class-name="el-table-column4-sub"
            >
              <template #default="scope">
                {{ dispositionCategoryMap[scope.row.dispositionCategory] || '-' }}
              </template>
            </el-table-column>
            <el-table-column
              prop="dispositionMethod"
              label="处置方式"
              min-width="180"
              header-align="center"
              class-name="el-table-column4-sub"
            />
            <el-table-column
              prop="verificationResult"
              label="核验结果"
              min-width="180"
              header-align="center"
              class-name="el-table-column4-sub"
            >
              <template #default="scope">
                {{
                  verificationResultMap[scope.row.verificationResult] ||
                  scope.row.verificationResult
                }}
              </template>
            </el-table-column>
            <el-table-column
              prop="lossAmount"
              label="拦截资损金额(元)"
              min-width="180"
              header-align="center"
              class-name="el-table-column4-sub"
            >
              <template #default="scope">
                <span>{{ scope.row.lossAmount }}</span>
              </template>
            </el-table-column>
            <el-table-column
              prop="dispositionTime"
              label="处置时间"
              min-width="180"
              header-align="center"
              class-name="el-table-column4-sub"
            />
          </el-table-column>

          <el-table-column label="" fixed="right">
            <el-table-column label="操作" :width="appId == 5 ? 400 : 150" header-align="center">
              <template #default="scope">
                <!-- 项目层 -->
                <template v-if="appId == 5">
                  <el-button
                    v-if="
                      checkPermission([
                        {
                          appId: '5',
                          permissions: [qyPermisstion.PrjBlacklistAdd],
                        },
                      ])
                    "
                    type="primary"
                    link
                    @click="handleAddWhite(scope.row)"
                    >加入黑名单</el-button
                  >
                  <el-button
                    v-if="
                      checkPermission([
                        {
                          appId: '5',
                          permissions: [qyPermisstion.PrjWhitelistAdd],
                        },
                      ])
                    "
                    type="primary"
                    link
                    @click="handleAddBlack(scope.row)"
                    >加入白名单</el-button
                  >
                  <el-button
                    v-if="
                      checkPermission([
                        {
                          appId: '5',
                          permissions: [qyPermisstion.PrjDisposeMethodEdit],
                        },
                      ])
                    "
                    type="primary"
                    link
                    @click="gotoDisposalMethodManage(scope.row)"
                    >修改处置方式</el-button
                  >
                </template>
                <!-- 集团层/运营/项目层 -->
                <template v-if="appId == 4 || appId == 5">
                  <el-button
                    v-if="
                      checkPermission([
                        {
                          appId: '5',
                          permissions: [qyPermisstion.PrjRiskStrategyEdit],
                        },
                        {
                          appId: '4',
                          permissions: null,
                          validate: hasPermission,
                        },
                      ])
                    "
                    type="primary"
                    link
                    @click="gotoStrategy(scope.row)"
                    >修改风险策略</el-button
                  >
                </template>
              </template>
            </el-table-column>
          </el-table-column>
        </el-table>

        <!-- 分页组件 -->
        <pagination
          v-model:page="pagination.pageIndex"
          v-model:limit="pagination.pageSize"
          :total="pagination.totalCount"
          @pagination="doPagination"
        />

        <!-- 策略风险得分明细弹窗 -->
        <StrategyRiskScoreDetail
          v-model="showStrategyRiskScoreDetail"
          :type="strategyRiskScoreType"
          :event-id="strategyRiskScoreEventId"
          :title="strategyRiskScoreTitle"
        />

        <!-- 加黑弹窗 -->
        <AddMobileDialog
          v-model="showAddBlackDialog"
          type="black"
          :mall-id="mallID"
          :initial-mobile="currentRow?.phone"
          :initial-reason="'风控-处置事件添加'"
          @success="handleAddBlackSuccess"
        />

        <!-- 加白弹窗 -->
        <AddMobileDialog
          v-model="showAddWhiteDialog"
          type="white"
          :mall-id="mallID"
          :initial-mobile="currentRow?.phone"
          :initial-reason="'风控-处置事件添加'"
          @success="handleAddWhiteSuccess"
        />

        <!-- 风险得分明细弹窗 -->
        <RiskScoreDetailDialog
          v-model="showRiskScoreDetailDialog"
          :type="riskScoreType"
          :title="riskScoreTitle"
          :is-project-level="isProjectLevelRisk"
          :risk-level="riskLevel"
          @add-to-white="handleAddToWhite"
          @remove="handleRemoveFromRiskList"
        />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
  import { ref, reactive, onMounted, computed } from 'vue';
  import { useRouter, useRoute } from 'vue-router';
  import { type FormInstance } from 'element-plus';
  import { Warning, Search } from '@element-plus/icons-vue';
  import { ElMessage } from 'element-plus';
  import { useUserStoreWithOut } from '@/store/modules/user';
  import Pagination from '@/components/Pagination/index.vue';
  import RiskDetailPop from '@/components/RiskDetailPop/index.vue';
  import StrategyRiskScoreDetail from './components/StrategyRiskScoreDetail.vue';
  import AddMobileDialog from './components/AddMobileDialog.vue';
  import RiskScoreDetailDialog from './components/RiskScoreDetailDialog.vue';
  import { addwhiteList, blackremoverecord, removewhiteList } from '@/apis/userriskcontrol';
  import { checkUserBlackWhiteList, getDispositionResultListApi } from '@/apis/risk/index';
  import config from '@/utils/config';

  const router = useRouter();
  const route = useRoute();

  const { appId: _appId, validateOpUserName } = useUserStoreWithOut();
  const appId = ref(_appId);

  // 通过账号来控制是否可编辑
  const hasPermission = computed(() => {
    return validateOpUserName();
  });

  // 获取 mallID
  const mallID = computed(() => (route.query.mallID as string) || '');
  const mgrounID = computed(() => (route.query.mgrounID as string) || '');
  const defaultTime = ref([new Date(0, 0, 0, 0, 0, 0), new Date(0, 0, 0, 23, 59, 59)]);

  // 加黑/加白弹窗
  const showAddWhiteDialog = ref(false);
  const showAddBlackDialog = ref(false);
  const currentRow = ref<TableRow | null>(null);

  // 风险得分明细弹窗（黑白名单）
  const showRiskScoreDetailDialog = ref(false);
  const riskScoreType = ref<'black' | 'white'>('black');
  const riskScoreTitle = ref<string>('风险得分明细');
  const isProjectLevelRisk = ref(true); // 是否是项目层风险
  const riskLevel = ref(0);

  // 策略风险得分明细弹窗
  const showStrategyRiskScoreDetail = ref(false);
  const strategyRiskScoreType = ref<'PLATFORM' | 'PROJECT'>('PROJECT');
  const strategyRiskScoreEventId = ref('');
  const strategyRiskScoreTitle = ref('风险得分明细');

  // 搜索表单类型定义
  interface SearchForm {
    phoneCountry?: string;
    phone?: string;
    userId?: string;
    businessId?: string;
    userName?: string;
    businessType?: string;
    groupId?: string;
    groupName?: string;
    projectId?: string;
    projectName?: string;
    eventId?: string;
    scene?: string;
    securityLevel?: string;
    startTime?: string;
    endTime?: string;
    eventTimeStart?: string;
    eventTimeEnd?: string;
    riskScoreWithSensitivity?: number | string;
    platformRiskLevel?: number | string;
    platformRiskLevelExt?: number | string;
    projectRiskLevel?: number | string;
    externalRiskLevel?: number | string;
    userRiskLevel?: number | string;
    dispositionCategory?: string;
    dispositionMethod?: string;
    verificationResult?: string;
    lossAmountMin?: string | number;
    lossAmountMax?: string | number;
    dispositionTimeRange?: string[];
    eventTimeRange?: string[];
  }

  // 表格数据类型定义
  interface TableRow {
    id: number;
    phoneCountry: string;
    phone: string;
    requestId: string;
    groupId: string;
    groupName: string;
    projectId: string;
    projectName: string;
    userId: string;
    businessId: string;
    businessType: string;
    eventTime: string;
    scene: string;
    securityLevel: string;
    eventId: string;
    riskScoreWithSensitivity: number;
    platformRiskLevel?: number;
    riskLevelSource?: string;
    platformRiskLevelExt?: number;
    projectRiskLevel: number;
    externalRiskLevel: number;
    userRiskLevel: number;
    dispositionCategory: string;
    dispositionMethod: string;
    lossAmount: string;
    dispositionTime: string;
    operator: string;
  }

  // 分页参数类型
  interface PaginationParams {
    pageIndex: number;
    pageSize: number;
    totalCount: number;
  }

  // 枚举定义
  enum BusinessType {
    PARK = 'PARK',
    MEMBER = 'MEMBER',
    AI_TICKET = 'AI_TICKET',
  }

  enum BusinessScene {
    LOGIN_SMS_CODE = 'LOGIN_SMS_CODE',
    LOGIN_ONE_CLICK = 'LOGIN_ONE_CLICK',
    LOGIN_SILENT = 'LOGIN_SILENT',
    REGISTER = 'REGISTER',
    TICKET_SUBMITTED = 'TICKET_SUBMITTED',
    CONFIRM_PAY_WITH_BENEFIT = 'CONFIRM_PAY_WITH_BENEFIT',
  }

  enum SecurityLevel {
    LOW = 'LOW',
    MEDIUM = 'MEDIUM',
    HIGH = 'HIGH',
  }

  enum RiskScoreWithSensitivity {
    LOW = 0,
    MEDIUM = 1,
    HIGH = 2,
  }

  enum DispositionCategory {
    ALLOWED = 'ALLOWED',
    BLOCKED = 'BLOCKED',
    VERIFY = 'VERIFY',
  }

  enum RiskLevel {
    SAFE = 1,
    LOW = 2,
    MEDIUM = 3,
    HIGH = 4,
    CRITICAL = 5,
  }

  // 检查结果枚举
  enum VerificationResultStatus {
    PASS = 'PASS', // 通过
    FAIL = 'FAIL', // 未通过
    NOT_FOUND = 'NOT_FOUND', // 无结果
  }

  // 枚举映射
  const businessTypeMap: Record<string, string> = {
    [BusinessType.MEMBER]: '会员',
    [BusinessType.PARK]: '停车场',
    [BusinessType.AI_TICKET]: 'AI小票',
  };

  const businessSceneMap: Record<string, string> = {
    [BusinessScene.LOGIN_SMS_CODE]: '登录（验证码）',
    [BusinessScene.LOGIN_ONE_CLICK]: '登录（一键授权/联名卡）',
    [BusinessScene.LOGIN_SILENT]: '登录（静默自动登录）',
    [BusinessScene.REGISTER]: '注册',
    [BusinessScene.TICKET_SUBMITTED]: '票据提交',
    [BusinessScene.CONFIRM_PAY_WITH_BENEFIT]: '确认付款（使用权益）',
  };

  const securityLevelMap: Record<string, string> = {
    [SecurityLevel.LOW]: '低',
    [SecurityLevel.MEDIUM]: '中',
    [SecurityLevel.HIGH]: '高',
  };

  // 业务安全等级下拉选项（按 高、中、低 顺序展示）
  const securityLevelOptions = reactive([
    { value: SecurityLevel.HIGH, label: securityLevelMap[SecurityLevel.HIGH] },
    { value: SecurityLevel.MEDIUM, label: securityLevelMap[SecurityLevel.MEDIUM] },
    { value: SecurityLevel.LOW, label: securityLevelMap[SecurityLevel.LOW] },
  ]);

  const riskScoreWithSensitivityMap: Record<string, string> = {
    [RiskScoreWithSensitivity.LOW]: '低',
    [RiskScoreWithSensitivity.MEDIUM]: '中',
    [RiskScoreWithSensitivity.HIGH]: '高',
  };

  // 风险分数叠加敏感度下拉选项（按 高、中、低 顺序展示）
  const riskScoreWithSensitivityOptions = reactive([
    {
      value: RiskScoreWithSensitivity.HIGH,
      label: riskScoreWithSensitivityMap[RiskScoreWithSensitivity.HIGH],
    },
    {
      value: RiskScoreWithSensitivity.MEDIUM,
      label: riskScoreWithSensitivityMap[RiskScoreWithSensitivity.MEDIUM],
    },
    {
      value: RiskScoreWithSensitivity.LOW,
      label: riskScoreWithSensitivityMap[RiskScoreWithSensitivity.LOW],
    },
  ]);

  const dispositionCategoryMap: Record<string, string> = {
    [DispositionCategory.ALLOWED]: '通过',
    [DispositionCategory.BLOCKED]: '拦截',
    [DispositionCategory.VERIFY]: '核验',
  };

  const riskLevelMap: Record<number, number> = {
    [RiskLevel.SAFE]: 1,
    [RiskLevel.LOW]: 2,
    [RiskLevel.MEDIUM]: 3,
    [RiskLevel.HIGH]: 4,
    [RiskLevel.CRITICAL]: 5,
  };

  // 风险等级下拉选项（按 5、4、3、2、1 倒序展示）
  const riskLevelOptions = computed(() =>
    Object.entries(riskLevelMap)
      .map(([value, label]) => ({ value: Number(value), label }))
      .sort((a, b) => b.label - a.label)
  );

  const verificationResultMapSearch: Record<number, string> = {
    [VerificationResultStatus.PASS]: '通过',
    [VerificationResultStatus.FAIL]: '未通过',
    [VerificationResultStatus.NOT_FOUND]: '无结果',
  };

  const verificationResultMap: Record<any, string> = {
    [VerificationResultStatus.PASS]: '通过',
    [VerificationResultStatus.FAIL]: '未通过',
    '': '无结果',
  };

  // 表单数据
  const searchForm = ref<SearchForm>({
    phoneCountry: '',
    phone: '',
    userId: '',
    businessId: '',
    userName: '',
    businessType: '',
    groupId: '',
    projectId: '',
    eventId: '',
    scene: '',
    securityLevel: '',
    startTime: '',
    endTime: '',
    eventTimeStart: '',
    eventTimeEnd: '',
    riskScoreWithSensitivity: '',
    platformRiskLevel: '',
    platformRiskLevelExt: '',
    projectRiskLevel: '',
    externalRiskLevel: '',
    userRiskLevel: '',
    dispositionCategory: '',
    dispositionMethod: '',
    verificationResult: '',
    lossAmountMin: '',
    lossAmountMax: '',
    dispositionTimeRange: (() => {
      const end = new Date();
      const start = new Date();
      start.setMonth(start.getMonth() - 1);
      const format = (d: Date, isEnd: boolean) => {
        const pad = (n: number) => String(n).padStart(2, '0');
        const time = isEnd ? '23:59:59' : '00:00:00';
        return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())} ${time}`;
      };
      return [format(start, false), format(end, true)];
    })(),
    eventTimeRange: [],
  });

  const calcConfig = ref({
    totalLossAmount: 0,
    totalInterceptCount: 0,
    totalVerificationFailCount: 0,
  });

  // 表单引用
  const formRef = ref<FormInstance>();

  // 加载状态
  const loading = ref(false);

  // 表格数据
  const tableData = ref<TableRow[]>([]);

  // 分页参数
  const pagination = reactive<PaginationParams>({
    pageIndex: 1,
    pageSize: 10,
    totalCount: 0,
  });

  const getList = async () => {
    try {
      loading.value = true;

      // 重置页码

      // 构造查询参数
      const params: any = {
        pageIndex: pagination.pageIndex,
        pageSize: pagination.pageSize,
      };

      const { dispositionTimeRange, eventTimeRange, ...queryData } = searchForm.value;

      // 处理时间范围
      if (dispositionTimeRange?.length === 2) {
        params.startTime = dispositionTimeRange[0];
        params.endTime = dispositionTimeRange[1];
      }
      if (eventTimeRange?.length === 2) {
        params.eventTimeStart = eventTimeRange[0];
        params.eventTimeEnd = eventTimeRange[1];
      }

      // 调用接口获取数据
      const res: any = await getDispositionResultListApi({
        ...queryData,
        ...params,
      });
      if (res?.bizCode === 1 && res?.data) {
        tableData.value = res.data.page?.data || [];
        pagination.totalCount = res.data.page?.totalCount || 0;
        calcConfig.value = {
          totalLossAmount: res.data.totalLossAmount || 0,
          totalInterceptCount: res.data.totalInterceptCount || 0,
          totalVerificationFailCount: res.data.totalVerificationFailCount || 0,
        };
      } else {
        tableData.value = [];
        pagination.totalCount = 0;
        calcConfig.value = {
          totalLossAmount: 0,
          totalInterceptCount: 0,
          totalVerificationFailCount: 0,
        };
      }
    } catch (error) {
      console.error('搜索失败:', error);
    } finally {
      loading.value = false;
    }
  };

  // 搜索处理
  const handleSearch = () => {
    pagination.pageIndex = 1;
    getList();
  };

  // 重置处理
  const handleReset = () => {
    formRef.value?.resetFields();
    handleSearch();
  };

  // 分页大小改变
  const doPagination = (e: any) => {
    pagination.pageIndex = e.page;
    pagination.pageSize = e.limit;
    getList();
  };
  // 修改风险策略
  const gotoStrategy = (row: TableRow) => {
    let queryParams: any = {};
    if (route.query.mgroupID) {
      // 集团层
      queryParams = {
        mgroupID: route.query.mgroupID,
      };
    } else if (route.query.mallID) {
      // 项目层
      queryParams = {
        mallID: route.query.mallID,
      };
    }

    router.push({
      path: '/strategy/list',
      query: {
        ...queryParams,
      },
    });
  };

  // 打开黑白名单风险得分明细弹窗
  const openMessageBox = (
    type: 'black' | 'white',
    title: string,
    isProject: boolean,
    level: number
  ) => {
    riskScoreType.value = type;
    riskScoreTitle.value = title;
    isProjectLevelRisk.value = isProject;
    showRiskScoreDetailDialog.value = true;
    riskLevel.value = level;
  };

  // 加入白名单
  const handleAddToWhite = async () => {
    if (!currentRow.value) {
      ElMessage.warning('请先选择用户');
      return;
    }

    try {
      const res: any = await addwhiteList({
        mallId: mallID.value,
        loginStatus: 1,
        mobileList: [
          {
            mobile: currentRow.value.phone || '',
            reason: '从风险详情加入白名单',
          },
        ],
      });

      if (res?.m === 1) {
        const { bizCode, msg, data } = res.d;
        if (bizCode === 1) {
          ElMessage.success('加入白名单成功');
          handleSearch();
        } else {
          if (bizCode == 3) {
            // 请选择登录态
            ElMessage({
              message: msg || '加入白名单失败',
              type: 'error',
            });
          } else {
            let result = data;
            if (result?.length > 0) {
              if (result[0].failMsg) {
                ElMessage({
                  message: result[0].failMsg || '加入白名单失败',
                  type: 'error',
                });
                return;
              }
            }
            ElMessage({
              message: msg || '加入白名单失败',
              type: 'error',
            });
          }
        }
      } else {
        ElMessage({
          message: res?.e || '加入白名单失败',
          type: 'error',
        });
      }
    } catch (error) {
      console.error('加入白名单失败:', error);
      ElMessage.error('加入白名单失败');
    }
  };

  // 移除黑/白名单
  const handleRemoveFromRiskList = async () => {
    if (!currentRow.value) {
      ElMessage.warning('请先选择用户');
      return;
    }

    try {
      const mobile = currentRow.value.phone;
      const type = riskScoreType.value;

      // 根据类型调用不同的移除接口
      const api = type === 'black' ? blackremoverecord : removewhiteList;
      const res: any = await api({
        mallId: mallID.value,
        mobileList: [mobile],
      });

      if (res.bizCode === 1) {
        ElMessage.success(type === 'black' ? '已成功移除黑名单' : '已成功移除白名单');
        handleSearch();
      } else {
        ElMessage.error(res?.msg || '移除失败');
      }
    } catch (error) {
      console.error('移除失败:', error);
      ElMessage.error('移除失败');
    }
  };

  // 打开策略风险得分明细弹窗
  const openStrategyRiskScoreDetail = (
    type: 'PLATFORM' | 'PROJECT',
    eventId: string,
    title: string
  ) => {
    strategyRiskScoreType.value = type;
    strategyRiskScoreEventId.value = eventId;
    strategyRiskScoreTitle.value = title;
    showStrategyRiskScoreDetail.value = true;
  };

  // 项目风险等级等分明细
  const handlePreviewProjectStrategyRiskScore = async (row: TableRow) => {
    currentRow.value = row;
    if (['CRM_BLACKLIST', 'CRM_WHITELIST'].includes(row.riskLevelSource)) {
      // 处置来源是，黑白名单用户，展示黑白名单弹窗
      const type = row.riskLevelSource === 'CRM_BLACKLIST' ? 'black' : 'white';
      openMessageBox(type, '项目策略风险得分明细', true, row.projectRiskLevel);
    } else {
      // 否则展示项目策略明细弹窗
      openStrategyRiskScoreDetail('PROJECT', row.eventId, '项目策略风险得分明细');
    }
  };

  // 平台风险等级等分明细
  const handlePreviewPlatformStrategyRiskScore = async (row: TableRow) => {
    currentRow.value = row;
    if (['CRM_BLACKLIST', 'CRM_WHITELIST'].includes(row.riskLevelSource)) {
      // 处置来源是，黑白名单用户，展示黑白名单弹窗
      const type = row.riskLevelSource === 'CRM_BLACKLIST' ? 'black' : 'white';
      openMessageBox(type, '平台策略风险得分明细', false, row.platformRiskLevel);
    } else {
      // 否则展示平台策略明细弹窗
      openStrategyRiskScoreDetail('PLATFORM', row.eventId, '平台策略风险得分明细');
    }
  };

  onMounted(() => {
    if (appId.value == 5) {
      searchForm.value.projectId = mallID.value;
    }
    handleSearch();
  });

  // 加黑 - 打开加黑弹窗
  const handleAddWhite = (row: TableRow) => {
    currentRow.value = row;
    showAddBlackDialog.value = true;
  };

  // 加白 - 打开加白弹窗
  const handleAddBlack = (row: TableRow) => {
    currentRow.value = row;
    showAddWhiteDialog.value = true;
  };

  // 加黑成功回调
  const handleAddBlackSuccess = () => {
    handleSearch();
  };

  // 加白成功回调
  const handleAddWhiteSuccess = () => {
    handleSearch();
  };

  // 跳转到风控中心-基础配置
  const gotoBasicConfig = () => {
    let queryParams: any = {};
    if (route.query.mallID) {
      queryParams = {
        mallID: route.query.mallID,
      };
    }
    router.push({
      path: '/basicConfig',
      query: {
        ...queryParams,
      },
    });
  };

  const gotoDisposalMethodManage = (row: any) => {
    let queryParams: any = {};
    if (route.query.mgroupID) {
      // 集团层
      queryParams = {
        mgroupID: route.query.mgroupID,
        businessType: row.businessType,
      };
    } else if (route.query.mallID) {
      // 项目层
      queryParams = {
        mallID: route.query.mallID,
        businessType: row.businessType,
      };
    }
    router.push({
      path: '/disposalMethodManage/list',
      query: {
        ...queryParams,
      },
    });
  };

  const getUserUrl = row =>
    `${config.USER}/Member/UserList?mallID=${row.projectId}&groupID=5&uid=${row.userId}`;
</script>

<style lang="scss" scoped>
  .risk-trigger {
    color: #409eff;
    cursor: pointer;
    text-decoration: underline;
  }

  .dis_flex_center {
    display: flex;
    align-items: center;
    justify-content: center;
  }

  .calc-total-tip {
    display: flex;
    gap: 10px;
    font-size: 16px;
    font-weight: bolder;
    color: #000;
  }

  .el-table {
    :deep(th) {
      color: #000 !important; // 所有表头统一黑色
    }

    :deep(th.el-table-column1) {
      background: rgb(140, 205, 251) !important;
    }
    :deep(th.el-table-column1-sub) {
      background: rgb(182, 225, 253) !important;
    }

    :deep(th.el-table-column2) {
      background: rgb(92, 217, 208) !important;
    }
    :deep(th.el-table-column2-sub) {
      background: rgb(186, 240, 235) !important;
    }

    :deep(th.el-table-column3) {
      background: rgb(207, 180, 235) !important;
    }
    :deep(th.el-table-column3-sub) {
      background: rgb(217, 195, 239) !important;
    }

    :deep(th.el-table-column4) {
      background: rgb(254, 191, 104) !important;
    }
    :deep(th.el-table-column4-sub) {
      background: rgb(255, 215, 159) !important;
    }
  }
</style>
