<template>
  <div class="page-search">
    <div class="ps_box" :class="{'show': isShowMoreBtn}">
      <el-form :inline="true" :class="{'show': showFull}" :model="formData" class="demo-form-inline" label-width="130px">
        <div ref="formref">
        <template v-if="searchType === 'proj'">
          <el-form-item label="项目">
            <el-select v-model="formData.mallId" placeholder="输入请选择" clearable style="width: 100%" filterable>
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in mallOptions" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="项目使用环境">
            <el-select v-model="formData.mallEntType" placeholder="输入请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in MallEntTypeEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="产品">
            <el-select
              v-model="formData.prodCode"
              placeholder="输入请选择"
              clearable
              style="width: 100%"
              filterable
              remote
              reserve-keyword
              remote-show-suffix
              :remote-method="getProductOptions"
              :loading="remoteLoading"
            >
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in productOptions" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="产品销控状态">
            <el-select v-model="formData.prodStatus" placeholder="输入请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in ProdStatusEnum" :key="index" />
            </el-select>
          </el-form-item>
        </template>
        <template v-if="searchType === 'identification'">
          <el-form-item label="消费票据识别单号">
            <el-input v-model="formData.orderNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="单据创建时间">
            <el-date-picker
              v-model="formData.createTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="提交渠道">
            <el-select v-model="formData.sourceChannel" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in SourceChannelEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="用户提交时间">
            <el-date-picker
              v-model="formData.submitTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="主流程识别状态">
            <el-select v-model="formData.mainProcessStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in MainProcessStatusEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="最终识别商户">
            <el-select
              v-model="formData.shopId"
              placeholder="输入请选择"
              clearable
              style="width: 100%"
              filterable
              remote
              reserve-keyword
              remote-show-suffix
              :remote-method="getShopsOptions"
              :loading="remoteLoading"
            >
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in shopsOptions" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="最终识别消费时间">
            <el-date-picker
              v-model="formData.tradeTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="最终识别完成时间">
            <el-date-picker
              v-model="formData.completeTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="AI识别状态">
            <el-select v-model="formData.aiIdentifyStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in AiIdentifyStatusEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="是否最终流程">
            <el-select v-model="formData.batchStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in BatchStatusEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="是否进人工识别">
            <el-select v-model="formData.manualIdentify" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in BooleanEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="人工识别角色">
            <el-select v-model="formData.manualIdentifyOwner" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in ArIdentifyOwnerEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="用户ID">
            <el-input v-model="formData.userId" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="用户手机号">
            <el-input v-model="formData.mobile" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="消费积分状态">
            <el-select v-model="formData.consumeStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option label="积分审核中" :value="1" />
              <el-option label="积分成功" :value="2" />
              <el-option label="积分失败" :value="3" />
            </el-select>
          </el-form-item>
          <el-form-item label="关联消费积分单号">
            <el-input v-model="formData.consumeTradeID" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="流程单号">
            <el-input v-model="formData.batchNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="关联AI识别单号">
            <el-input v-model="formData.aiFormNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="关联人工识别单号">
            <el-input v-model="formData.manualFormNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="风险筛查状态" v-if="!mallId || (mallId && isShowRiskStatusLabel)">
            <el-select v-model="formData.riskSiftStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in RiskSiftStatusEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="关联风险筛查单号" v-if="!mallId || (mallId && isShowRiskStatusLabel)">
            <el-input v-model="formData.riskFormNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="集团" v-if="!mallId">
            <el-select v-model="formData.groupId" placeholder="输入请选择" clearable style="width: 100%" filterable>
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in groupOptions" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="项目" v-if="!mallId">
            <el-select v-model="formData.mallId" placeholder="输入请选择" clearable style="width: 100%" filterable @change="handleMallidChange">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in mallOptions" :key="index" />
            </el-select>
          </el-form-item>
        </template>
        <template v-if="searchType === 'consum'">
          <el-form-item label="小票消费单号">
            <el-input v-model="formData.orderDetailNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="单据创建时间">
            <el-date-picker
              v-model="formData.createTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="提交渠道">
            <el-select v-model="formData.sourceChannel" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in SourceChannelEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="用户提交时间">
            <el-date-picker
              v-model="formData.submitTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="主流程识别状态">
            <el-select v-model="formData.mainProcessStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in MainProcessStatusEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="AI识别状态">
            <el-select v-model="formData.aiIdentifyStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in AiIdentifyStatusEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="识别商户">
            <el-select
              v-model="formData.shopId"
              placeholder="输入请选择"
              clearable
              style="width: 100%"
              filterable
              remote
              reserve-keyword
              remote-show-suffix
              :remote-method="getShopsOptions"
              :loading="remoteLoading"
            >
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in shopsOptions" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="识别消费时间">
            <el-date-picker
              v-model="formData.tradeTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="最终识别完成时间">
            <el-date-picker
              v-model="formData.completeTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="是否进人工识别">
            <el-select v-model="formData.manualIdentify" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in BooleanEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="人工识别角色">
            <el-select v-model="formData.manualIdentifyOwner" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in ArIdentifyOwnerEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="用户ID">
            <el-input v-model="formData.userId" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="用户手机号">
            <el-input v-model="formData.mobile" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="关联消费票据识别单号">
            <el-input v-model="formData.orderNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="流程单号">
            <el-input v-model="formData.batchNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="是否最终流程">
            <el-select v-model="formData.batchStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in BatchStatusEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="集团" v-if="!mallId">
            <el-select v-model="formData.groupId" placeholder="输入请选择" clearable style="width: 100%" filterable>
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in groupOptions" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="项目" v-if="!mallId">
            <el-select v-model="formData.mallId" placeholder="输入请选择" clearable style="width: 100%" filterable @change="handleMallidChange">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in mallOptions" :key="index" />
            </el-select>
          </el-form-item>
        </template>
        <template v-if="searchType === 'aiIdentify'">
          <el-form-item label="AI识别单号">
            <el-input v-model="formData.formNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="单据创建时间">
            <el-date-picker
              v-model="formData.createTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="提交渠道">
            <el-select v-model="formData.sourceChannel" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in SourceChannelEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="用户提交时间">
            <el-date-picker
              v-model="formData.submitTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="AI识别状态">
            <el-select v-model="formData.identifyStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in AiIdentifyStatusEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="消费积分状态">
            <el-select v-model="formData.consumeStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option label="积分审核中" :value="1" />
              <el-option label="积分成功" :value="2" />
              <el-option label="积分失败" :value="3" />
            </el-select>
          </el-form-item>
          <el-form-item label="主流程识别状态">
            <el-select v-model="formData.mainProcessStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in MainProcessStatusEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="识别消费时间">
            <el-date-picker
              v-model="formData.tradeTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="AI识别完成时间">
            <el-date-picker
              v-model="formData.completeTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="是否进人工识别">
            <el-select v-model="formData.manualIdentify" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in BooleanEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="人工识别角色">
            <el-select v-model="formData.manualIdentifyOwner" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in ArIdentifyOwnerEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="用户ID">
            <el-input v-model="formData.userId" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="用户手机号">
            <el-input v-model="formData.mobile" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="关联消费票据识别单号">
            <el-input v-model="formData.orderNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="关联小票消费单号">
            <el-input v-model="formData.orderDetailNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="流程单号">
            <el-input v-model="formData.batchNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="是否最终流程">
            <el-select v-model="formData.batchStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in BatchStatusEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="风险筛查状态">
            <el-select v-model="formData.riskSiftStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in RiskSiftStatusEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="关联风险筛查单号">
            <el-input v-model="formData.riskFormNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="集团" v-if="!mallId">
            <el-select v-model="formData.groupId" placeholder="输入请选择" clearable style="width: 100%" filterable>
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in groupOptions" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="项目" v-if="!mallId">
            <el-select v-model="formData.mallId" placeholder="输入请选择" clearable style="width: 100%" filterable @change="handleMallidChange">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in mallOptions" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="AI识别商户">
            <el-select
              v-model="formData.shopId"
              placeholder="输入请选择"
              clearable
              style="width: 100%"
              filterable
              remote
              reserve-keyword
              remote-show-suffix
              :remote-method="getShopsOptions"
              :loading="remoteLoading"
            >
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in shopsOptions" :key="index" />
            </el-select>
          </el-form-item>
        </template>
        <template v-if="searchType === 'arIdentify'">
          <el-form-item label="人工识别单号">
            <el-input v-model="formData.formNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="识别完成时间">
            <el-date-picker
              v-model="formData.completeTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="用户提交时间">
            <el-date-picker
              v-model="formData.submitTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="提交渠道">
            <el-select v-model="formData.sourceChannel" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in SourceChannelEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="识别状态">
            <el-select v-model="formData.identifyStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in ArIdentifyStatusEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="识别角色">
            <el-select v-model="formData.identifyOwner" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in ArIdentifyOwnerEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="用户ID">
            <el-input v-model="formData.userId" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="用户手机号">
            <el-input v-model="formData.mobile" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="消费积分状态">
            <el-select v-model="formData.consumeStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option label="积分审核中" :value="1" />
              <el-option label="积分成功" :value="2" />
              <el-option label="积分失败" :value="3" />
            </el-select>
          </el-form-item>
          <el-form-item label="主流程识别状态">
            <el-select v-model="formData.mainProcessStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in MainProcessStatusEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="消费票据识别单号">
            <el-input v-model="formData.orderNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="小票消费单号">
            <el-input v-model="formData.orderDetailNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="AI识别单号">
            <el-input v-model="formData.aiFormNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="最终识别人">
            <el-select filterable v-model="formData.finalIdentifyUserId" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.showName" :value="item.id" v-for="(item, index) in cmsUserList" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="识别消费时间">
            <el-date-picker
              v-model="formData.tradeTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="流程单号">
            <el-input v-model="formData.batchNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="是否最终流程">
            <el-select v-model="formData.batchStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in BatchStatusEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="集团" v-if="!mallId">
            <el-select v-model="formData.groupId" placeholder="输入请选择" clearable style="width: 100%" filterable>
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in groupOptions" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="项目" v-if="!mallId">
            <el-select v-model="formData.mallId" placeholder="输入请选择" clearable style="width: 100%" filterable @change="handleMallidChange">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in mallOptions" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="单据类型" v-if="!mallId">
            <el-select v-model="formData.reIdentify" placeholder="请选择" clearable style="width: 100%">
              <el-option label="复审" :value="true" />
              <el-option label="初审" :value="false" />
            </el-select>
          </el-form-item>
          <el-form-item label="复审来源" v-if="!mallId">
            <el-select v-model="formData.reIdentifyReason" placeholder="输入请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in ReIdentifyReasonEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="识别商户">
            <el-select
              v-model="formData.shopId"
              placeholder="输入请选择"
              clearable
              style="width: 100%"
              filterable
              remote
              reserve-keyword
              remote-show-suffix
              :remote-method="getShopsOptions"
              :loading="remoteLoading"
            >
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in shopsOptions" :key="index" />
            </el-select>
          </el-form-item>
        </template>
        <template v-if="searchType === 'worklist'">
          <el-form-item label="工单号">
            <el-input v-model="formData.manualFormItemNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="工单完成时间">
            <el-date-picker
              v-model="formData.completeTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="用户提交时间">
            <el-date-picker
              v-model="formData.submitTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="工单状态">
            <el-select v-model="formData.identifyStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in WorkIdentifyStatusEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="工单类型">
            <el-select v-model="formData.identifyWorkType" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in IdentifyWorkTypeEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="识别消费时间">
            <el-date-picker
              v-model="formData.tradeTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="消费票据识别单号">
            <el-input v-model="formData.orderNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="小票消费单号">
            <el-input v-model="formData.orderDetailNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="AI识别单号">
            <el-input v-model="formData.aiFormNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="人工识别单号">
            <el-input v-model="formData.manualFormNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="复审来源">
            <el-select v-model="formData.reIdentifyReason" placeholder="输入请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in ReIdentifyReasonEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="集团" v-if="!mallId">
            <el-select v-model="formData.groupId" placeholder="输入请选择" clearable style="width: 100%" filterable>
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in groupOptions" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="项目" v-if="!mallId">
            <el-select v-model="formData.mallId" placeholder="输入请选择" clearable style="width: 100%" filterable @change="handleMallidChange">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in mallOptions" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="识别商户">
            <el-select
              v-model="formData.shopId"
              placeholder="输入请选择"
              clearable
              style="width: 100%"
              filterable
              remote
              reserve-keyword
              remote-show-suffix
              :remote-method="getShopsOptions"
              :loading="remoteLoading"
            >
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in shopsOptions" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="认领人">
            <el-input v-model="formData.creator" placeholder="请输入" clearable></el-input>
          </el-form-item>
        </template>
        <template v-if="searchType === 'shop'">
          <el-form-item label="商户" label-width="156px">
            <el-select
              v-model="formData.shopId"
              placeholder="输入请选择"
              clearable
              style="width: 100%"
              filterable
              remote
              reserve-keyword
              remote-show-suffix
              :remote-method="getShopsOptions"
              :loading="remoteLoading"
            >
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in shopsOptions" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="是否启用AI识别积分" label-width="156px">
            <el-select v-model="formData.openAIIdentify" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in BooleanEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="票据检查状态" label-width="156px">
            <el-select v-model="formData.billCheckStatus" placeholder="输入请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in BillCheckStatusEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="是否校验真伪" label-width="156px">
            <el-select v-model="formData.billTruthCheck" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in BooleanCheckEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="是否校验票类" label-width="156px">
            <el-select v-model="formData.billTypeCheck" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in BooleanCheckEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="是否校验属于本商场" label-width="156px">
            <el-select v-model="formData.currentMallCheck" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in BooleanCheckEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="是否直接进入人工识别" label-width="156px">
            <el-select v-model="formData.directManualIdentify" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in BooleanEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="是否屏蔽AI识别" label-width="156px" v-if="isShowHasBlockFilter">
            <el-select v-model="formData.hasBlock" placeholder="请选择" style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in BooleanEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="商户标注模型" label-width="156px">
            <el-select v-model="formData.shopReceiptMode" placeholder="请选择" style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in ReceiptModeEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="商场标注模型" label-width="156px">
            <el-select v-model="formData.mallReceiptMode" placeholder="请选择" style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in ReceiptModeEnum" :key="index" />
            </el-select>
          </el-form-item>
        </template>
        <template v-if="searchType === 'riskscreen'">
          <el-form-item label="风险筛查单号">
            <el-input v-model="formData.riskFormNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="消费票据识别单号">
            <el-input v-model="formData.orderNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="风险筛查状态">
            <el-select v-model="formData.riskSiftStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in RiskSiftStatusEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="用户提交时间">
            <el-date-picker
              v-model="formData.submitTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="识别完成时间">
            <el-date-picker
              v-model="formData.completeTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="风险筛查时间">
            <el-date-picker
              v-model="formData.riskReviewTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="风险筛查人">
            <el-input v-model="formData.riskReviewerName" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="是否退积分">
            <el-select v-model="formData.returnBonusFlag" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in BooleanEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="退积分结果">
            <el-select v-model="formData.returnBonusStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in ReturnBonusStatusEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="是否冻结用户">
            <el-select v-model="formData.freezeUserFlag" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in BooleanEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="用户ID">
            <el-input v-model="formData.userId" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="用户手机号">
            <el-input v-model="formData.mobile" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="最终识别消费时间">
            <el-date-picker
              v-model="formData.consumeTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="最终识别商户">
            <el-select
              v-model="formData.shopId"
              placeholder="输入请选择"
              clearable
              style="width: 100%"
              filterable
              remote
              reserve-keyword
              remote-show-suffix
              :remote-method="getShopsOptions"
              :loading="remoteLoading"
            >
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in shopsOptions" :key="index" />
            </el-select>
          </el-form-item>
        </template>
        <template v-if="searchType === 'mission'">
          <el-form-item label="任务名称">
            <el-select v-model="formData.missionId" placeholder="输入请选择" clearable style="width: 100%" filterable @change="handleMallidChange">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in missionOptions" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="任务状态">
            <el-select v-model="formData.missionStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in MissionStatusEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="任务创建时间">
            <el-date-picker
              v-model="formData.createTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="任务完成时间">
            <el-date-picker
              v-model="formData.completeTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="任务创建人">
            <el-input v-model="formData.creator" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="审计操作方">
            <el-select filterable v-model="formData.auditOperateOwner" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in auditOperateOwnerEnum" :key="index" />
            </el-select>
          </el-form-item>
        </template>
        <template v-if="searchType === 'missionDetail'">
          <el-form-item label="审计单号">
            <el-input v-model="formData.auditFormNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="消费票据识别单号">
            <el-input v-model="formData.orderNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="任务名称">
            <el-select v-model="formData.missionId" placeholder="输入请选择" clearable style="width: 100%" filterable @change="handleMallidChange">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in missionOptions" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="审计状态">
            <el-select v-model="formData.auditStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in AuditStatusEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="最终识别状态">
            <el-select v-model="formData.identifyStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option label="识别通过" :value="1" />
              <el-option label="识别驳回" :value="3" />
            </el-select>
          </el-form-item>
          <el-form-item label="消费积分状态">
            <el-select v-model="formData.consumeStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option label="积分审核中" :value="1" />
              <el-option label="积分成功" :value="2" />
              <el-option label="积分失败" :value="3" />
            </el-select>
          </el-form-item>
          <el-form-item label="最终识别商户">
            <el-select
              v-model="formData.consumeShopId"
              placeholder="输入请选择"
              clearable
              style="width: 100%"
              filterable
              remote
              reserve-keyword
              remote-show-suffix
              :remote-method="getShopsOptions"
              :loading="remoteLoading"
            >
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in shopsOptions" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="最终识别消费时间">
            <el-date-picker
              v-model="formData.tradeTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="最终识别完成时间">
            <el-date-picker
              v-model="formData.completeTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="用户手机号">
            <el-input v-model="formData.mobile" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="用户ID">
            <el-input v-model="formData.userId" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="审计明细创建时间">
            <el-date-picker
              v-model="formData.createTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="审计人账号">
            <el-input v-model="formData.auditorName" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="审计完成时间">
            <el-date-picker
              v-model="formData.auditCompleteTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
        </template>
        <template v-if="searchType === 'rulesList'">
          <el-form-item label="规则名称">
            <el-input v-model="formData.ruleName" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="适用商场">
            <el-select
              v-model="formData.mallIdList"
              placeholder="输入请选择"
              clearable
              style="width: 100%"
              filterable
              multiple
              remote
              reserve-keyword
              remote-show-suffix
              :remote-method="getMallOptions"
              :loading="remoteLoading"
            >
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in mallOptions" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="生效时间">
            <el-select v-model="formData.effectiveTimeType" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in EffectiveTimeTypeEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="触发条件">
            <el-select
              v-model="formData.triggerTypeList"
              placeholder="输入请选择"
              clearable
              style="width: 100%"
              filterable
              multiple
            >
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in TriggerTypeListEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="触发逻辑">
            <el-select v-model="formData.triggerMethod" placeholder="输入请选择" clearable style="width: 100%" filterable>
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in TriggerMethodEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="用户端呈现">
            <el-select v-model="formData.clientShowType" placeholder="输入请选择" clearable style="width: 100%" filterable>
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in ClientShowTypeEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="消费数据及后处理">
            <el-select v-model="formData.serverInterceptType" placeholder="输入请选择" clearable style="width: 100%" filterable>
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in ServerInterceptTypeEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="处理方">
            <el-select v-model="formData.serverActionType" placeholder="输入请选择" clearable style="width: 100%" filterable>
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in ServerActionTypeEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="触发次数">
            <div style="display: flex;width: 100%;">
              <el-input-number v-model="formData.triggerTimesMin" :step="1" step-strictly :min="0" :controls="false" />~
              <el-input-number v-model="formData.triggerTimesMax" :step="1" step-strictly :min="0" :controls="false" />
            </div>
          </el-form-item>
          <el-form-item label="状态">
            <el-select v-model="formData.status" placeholder="输入请选择" clearable style="width: 100%" filterable>
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in RuleStatusEnum" :key="index" />
            </el-select>
          </el-form-item>
        </template>
        <template v-if="searchType === 'replenishList'">
          <el-form-item label="补拍审核单号">
            <el-input v-model="formData.auditNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="单据创建时间">
            <el-date-picker
              v-model="formData.createTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="用户提交时间">
            <el-date-picker
              v-model="formData.submitTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="补拍审核状态">
            <el-select v-model="formData.auditStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in ReplenishAuditStatusEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="用户ID">
            <el-input v-model="formData.userId" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="用户手机号">
            <el-input v-model="formData.mobile" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="识别商户">
            <el-select
              v-model="formData.shopId"
              placeholder="输入请选择"
              clearable
              style="width: 100%"
              filterable
              remote
              reserve-keyword
              remote-show-suffix
              :remote-method="getShopsOptions"
              :loading="remoteLoading"
            >
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in shopsOptions" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="关联AI识别单号">
            <el-input v-model="formData.aiFormNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="审核人">
            <el-input v-model="formData.finalIdentifyUserId" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="识别消费时间">
            <el-date-picker
              v-model="formData.tradeTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="审核完成时间">
            <el-date-picker
              v-model="formData.auditFinishTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="消费积分状态">
            <el-select v-model="formData.consumeStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option label="积分审核中" :value="1" />
              <el-option label="积分成功" :value="2" />
              <el-option label="积分失败" :value="3" />
            </el-select>
          </el-form-item>
        </template>
        <template v-if="searchType === 'revise'">
          <el-form-item label="修订单号">
            <el-input v-model="formData.reviseNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="消费票据识别单号">
            <el-input v-model="formData.orderNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="修订时间">
            <el-date-picker
              v-model="formData.reviseTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="修订发生节点">
            <el-select v-model="formData.reviseCreateType" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in ReviseCreateTypeEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="修订关联节点单号">
            <el-input v-model="formData.associatedOrderNo" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="主单识别完成时间">
            <el-date-picker
              v-model="formData.completeTime"
              type="daterange"
              range-separator="~"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
          <el-form-item label="用户ID">
            <el-input v-model="formData.userId" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="用户手机号">
            <el-input v-model="formData.mobile" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="退货退积分结果">
            <el-select v-model="formData.refundAndPointsStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in RefundAndPointsStatusEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="作废结果">
            <el-select v-model="formData.invalidStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in InvalidStatusEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="新增消费积分状态">
            <el-select v-model="formData.consumeStatus" placeholder="请选择" clearable style="width: 100%">
              <el-option label="积分审核中" :value="1" />
              <el-option label="积分成功" :value="2" />
              <el-option label="积分失败" :value="3" />
            </el-select>
          </el-form-item>
          <el-form-item label="修订字段">
            <el-select v-model="formData.reviseItemInfoTypes" placeholder="请选择" multiple clearable style="width: 100%">
              <el-option label="商户" :value="1" />
              <el-option label="时间" :value="2" />
              <el-option label="金额" :value="3" />
              <el-option label="订单号" :value="4" />
            </el-select>
          </el-form-item>
          <el-form-item label="修订人">
            <el-input v-model="formData.reviseUserName" placeholder="请输入" clearable></el-input>
          </el-form-item>
          <el-form-item label="修订类型">
            <el-select v-model="formData.reviseType" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in ReviseTypeEnum" :key="index" />
            </el-select>
          </el-form-item>
          <el-form-item label="消费积分处理方式">
            <el-select v-model="formData.consumeDealType" placeholder="请选择" clearable style="width: 100%">
              <el-option :label="item.label" :value="item.value" v-for="(item, index) in ConsumeDealTypeEnum" :key="index" />
            </el-select>
          </el-form-item>
        </template>
        </div>
      </el-form>
      <div class="ps_box_ell" v-if="isShowMoreBtn" @click="handleMore" :class="{'show': showFull}"><el-icon><ArrowDown /></el-icon>更多高级查询条件</div>
    </div>
  </div>
</template>
<script setup lang="ts">
import { ref, reactive, onMounted, computed, watch, nextTick } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ArrowDown } from '@element-plus/icons-vue'
import {
  SearchParams,
  MallEntTypeEnum,
  AiIdentifyStatusEnum,
  ProdStatusEnum,
  SourceChannelEnum,
  EffectiveTimeTypeEnum,
  BooleanEnum,
  ArIdentifyOwnerEnum,
  WorkIdentifyStatusEnum,
  BillCheckStatusEnum,
  BooleanCheckEnum,
  IdentifyWorkTypeEnum,
  ReIdentifyReasonEnum,
  ArIdentifyStatusEnum,
  RiskSiftStatusEnum,
  ReturnBonusStatusEnum,
  auditOperateOwnerEnum,
  MissionStatusEnum,
  AuditStatusEnum,
  MainProcessStatusEnum,
  BatchStatusEnum,
  ReceiptModeEnum,
  TriggerTypeListEnum,
  TriggerMethodEnum,
  ClientShowTypeEnum,
  ServerInterceptTypeEnum,
  ServerActionTypeEnum,
  RuleStatusEnum,
  ReplenishAuditStatusEnum,
  ReviseCreateTypeEnum,
  InvalidStatusEnum,
  RefundAndPointsStatusEnum,
  ReviseTypeEnum,
  ConsumeDealTypeEnum,
} from '@/scripts/options'
import { getShopSimpleList, getGroupSimpleList, getMallSimpleList, getPmsProducts, getCmsUserListAPI, getMissionSimpleList } from '@/api/projects'
import { ElMessage } from 'element-plus'
import { parseTime } from '@/utils/times'

const route = useRoute()
const router = useRouter()

const mallId = computed(() => route.query.mallID)

const props = defineProps({
  searchType: String,
  isShowRiskStatusLabel: Boolean,
  isShowHasBlockFilter: Boolean,
})

const _n = new Date()
const end_t = parseTime(_n, '{y}-{m}-{d}')
const _t =
  props.searchType === 'arIdentify' ? new Date(_n.setTime(_n.getTime() - 3600 * 1000 * 24 * 180)) : new Date(_n.setTime(_n.getTime() - 3600 * 1000 * 24 * 30))
const start_t = parseTime(_t, '{y}-{m}-{d}')
const createTime = [start_t, end_t]
const reviseTime = [start_t, end_t]
const cmsUserList = ref<any>([])
const options = ref([])
const formData: any = reactive({
  prop: '',
  mallId: '',
  prodCode: '',
  prodStatus: '',
  mallEntType: '',
  environment: '',

  orderNo: '',
  submit: '',
  aiIdentifyCompleteTime: '',
  requestTime: '',
  submitTime: '',
  completeTime: '',
  identifyStatus: '',
  groupId: '',
  userId: '',
  mobile: '',
  shopId: '',
  tradeTime: '',
  mainProcessStatus: '',
  batchStatus: '',
  consumeTradeID: '',

  orderDetailNo: '',
  manualIdentify: '',
  manualIdentifyOwner: '',

  formNo: '',

  aiFormNo: '',
  identifyOwner: '',

  directManualIdentify: '',
  billCheckStatus: '',
  billTruthCheck: '',
  billTypeCheck: '',
  currentMallCheck: '',
  openAIIdentify: '',

  manualFormItemNo: '',
  identifyWorkType: '',
  manualFormNo: '',
  reIdentifyReason: '',

  reIdentify: '',
  creator: '',
  createTime,
  updator: '',
  finalIdentifyUserId: '',
  shopReceiptMode: '',
  mallReceiptMode: '',

  riskFormNo: '',
  riskSiftStatus: '',
  riskReviewerId: '',
  riskReviewerName: '',
  riskReviewTime: '',
  returnBonusFlag: '',
  returnBonusStatus: '',
  freezeUserFlag: '',
  consumeTime: '',

  batchNo: '',

  missionName: '',
  missionId: '',
  missionStatus: '',
  creatorId: '',
  auditOperateOwner: '',

  auditFormNo: '',
  auditVerdictType: '',
  auditStatus: '',
  auditCompleteTime: '',
  auditorName: '',
  id: '',
  hasBlock: false,
  consumeShopId: '',

  ruleName: '',
  mallIdList: [],
  effectiveTimeType: '',
  triggerMethod: '',
  triggerTypeList: [],
  clientShowType: '',
  serverInterceptType: '',
  serverActionType: '',
  triggerTimesMax: '',
  triggerTimesMin: '',
  status: '',

  auditNo: '',
  auditFinishTime: '',

  reviseNo: '',
  reviseCreateType: '',
  associatedOrderNo: '',
  refundAndPointsStatus: '',
  invalidStatus: '',
  reviseItemInfoStr: '',
  reviseUserName: '',
  reviseType: '',
  consumeDealType: '',
  reviseItemInfoTypes: '',
  reviseTime,
  sourceChannel: ''
})
const oriData = JSON.parse(JSON.stringify(formData))

const init = async () => {
  if (mallId.value) {
    formData.mallId = mallId.value
  }
  if (route.query.orderNo) {
    formData.orderNo = route.query.orderNo
  }
  if (route.query.orderDetailNo) {
    formData.orderDetailNo = route.query.orderDetailNo
  }
  if (route.query.formNo) {
    formData.formNo = route.query.formNo
  }
  if (route.query.aiFormNo) {
    formData.aiFormNo = route.query.aiFormNo
  }
  if (route.query.manualFormNo) {
    formData.manualFormNo = route.query.manualFormNo
  }
  if (route.query.identifyStatus) {
    formData.identifyStatus = Number(route.query.identifyStatus)
  } else {
    formData.identifyStatus = ''
  }
  if (route.query.identifyOwner) {
    formData.identifyOwner = Number(route.query.identifyOwner)
  }
  if (route.query.riskSiftStatus) {
    formData.riskSiftStatus = Number(route.query.riskSiftStatus)
  }
}

const emits = defineEmits(['identifyStatusChange'])
watch(
  () => route.query,
  (val) => {
    init()
  }
)

const setSearch = (params: any) => {
  Object.assign(formData, oriData, params)
  emits('identifyStatusChange')
}

const missionOptions = ref([])
const missionLoading = ref(false)
const getMissionOptions = async (value) => {
  missionLoading.value = true
  const res_shops = await getMissionSimpleList({ searchKey: value, mallId: formData.mallId })
  missionLoading.value = false
  missionOptions.value = res_shops?.length
    ? res_shops.map((m) => {
        return {
          value: m.id,
          label: m.missionName,
        }
      })
    : []
}
const shopsOptions = ref([])
const remoteLoading = ref(false)
const getShopsOptions = async (value) => {
  if (!value) return
  if (!formData.mallId) {
    ElMessage.error('请选择项目！')
    return
  }
  remoteLoading.value = true
  const res_shops = await getShopSimpleList({ searchKey: value, mallId: formData.mallId })
  remoteLoading.value = false
  shopsOptions.value = res_shops?.length
    ? res_shops.map((m) => {
        return {
          value: m.shopId,
          label: m.shopName,
        }
      })
    : []
}
const mallOptions = ref([])
const getMallOptions = async (value) => {
  remoteLoading.value = true
  const res_shops = await getMallSimpleList({ searchKey: value, groupId: formData.groupId })
  remoteLoading.value = false
  mallOptions.value = res_shops?.length
    ? res_shops.map((m) => {
        return {
          value: m.mallId,
          label: `[${m.mallId}]${m.mallName}`,
        }
      })
    : []
}
const groupOptions = ref([])
const getGroupOptions = async (value) => {
  remoteLoading.value = true
  const res_shops = await getGroupSimpleList({ searchKey: value })
  remoteLoading.value = false
  groupOptions.value = res_shops?.length
    ? res_shops.map((m) => {
        return {
          value: m.groupId,
          label: `[${m.groupId}]${m.groupName}`,
        }
      })
    : []
}
const productOptions = ref([])
const getProductOptions = async (value) => {
  if (!value) {
    productOptions.value = []
    return
  }
  remoteLoading.value = true
  const res_shops = await getPmsProducts({ prodName: value })
  remoteLoading.value = false
  productOptions.value = res_shops?.length
    ? res_shops.map((m) => {
        return {
          value: m.prodCode,
          label: m.prodName,
        }
      })
    : []
}

const handleMallidChange = (val: any) => {
  formData.shopId = ''
  shopsOptions.value = []
}

const exposeParams = () => {
  const paramList = SearchParams[props.searchType]
  const resobj: any = {}
  paramList.forEach((f) => {
    if (/^(.*?)Time$/.test(f)) {
      resobj[f + 'Start'] = formData[f] && formData[f][0] ? formData[f][0] + ' 00:00:00' : ''
      resobj[f + 'End'] = formData[f] && formData[f][1] ? formData[f][1] + ' 23:59:59' : ''
    } else {
      resobj[f] = formData[f]
    }
    if (/^(.*?)Max$/.test(f) || /^(.*?)Min$/.test(f)) {
      resobj[f] = formData[f] ? formData[f] : ''
    }
  })
  return resobj
}
const reset = () => {
  Object.assign(formData, oriData)
  if (mallId.value) {
    formData.mallId = mallId.value
  }
}
defineExpose({
  exposeParams,
  reset,
  setSearch,
})

const showFull = ref(false)
const isShowMoreBtn = ref(false)
const formref = ref('')
const handleMore = () => {
  showFull.value = !showFull.value
}

onMounted(() => {
  init()
  getGroupOptions('')
  getMallOptions('')
  if (props.searchType === 'arIdentify' || props.searchType === 'riskscreen') {
    getCmsUserList()
  }
  if(props.searchType === 'mission' || props.searchType === 'missionDetail') {
    getMissionOptions('')
  }
  isShowMoreBtn.value = formref.value.offsetHeight > 150
})
const getCmsUserList = async () => {
  const res: any = await getCmsUserListAPI({})
  if (res?.length) {
    res?.forEach((item: any) => {
      item.showName = `[${item.name}]${item.nickName}`
    })
    cmsUserList.value = res
  }
}
</script>

<style lang="scss" scoped>
.demo-form-inline {
  .el-form-item {
    margin-right: 10px;
    width: calc(33.33% - 10px);
  }
  max-height: 150px;
  overflow: hidden;
  transition: max-height 0.3s ease;
  &.show {
    max-height: 500px;
  }
}
.ps_box {
  position: relative;
  &.show {
    border-bottom: 1px solid var(--el-border-color);
    margin-bottom: 10px;
  }
  .ps_box_ell {
    position: absolute;
    z-index: 1;
    color: #666;
    font-size: 12px;
    border: 1px solid var(--el-border-color);
    border-top: none;
    bottom: -25px;
    cursor: pointer;
    left: 50%;
    line-height: 24px;
    background-color: #fff;
    padding: 0 8px;
    transform: translateX(-50%);
    user-select: none;
    .el-icon {
      transition: all 0.3s ease;
    }
    &.show {
      .el-icon {
        transform: rotate(180deg);
      }
    }
  }
}
</style>
