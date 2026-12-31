<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="center-box">
          <el-steps :active="active" align-center finish-status="success">
            <el-step title="录入签约信息" />
            <el-step title="勾选产品" />
          </el-steps>
        </div>
        <template v-if="active === 0">
          <div class="title-line">录入签约信息</div>
          <div class="el-alert el-alert--error is-light err-tip" v-if="formData.rejectReason">
            <el-icon :size="16">
              <CircleCloseFilled />
            </el-icon>
            <div class="el-alert__content">驳回原因：{{ formData.rejectReason }}</div>
          </div>
          <el-form :model="formData" ref="ruleFormRef" :rules="rules" label-width="156px" :inline="false" size="large" class="order-form">
            <el-form-item label="选择签约方式" prop="signType" class="tip-con_" v-if="isPay || isAdditional">
              <el-select v-model="formData.signType" placeholder="请选择签约方式" :disabled="isAdditional" @change="changeSignType">
                <el-option :value="1" label="双签"></el-option>
                <el-option :value="2" label="无合同"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item :label="isTrial ? '选择试用原因分类' : '选择赠送原因分类'" prop="otherReasonId" class="tip-con_" v-if="isTrial || isGive">
              <el-select v-model="formData.otherReasonId" :placeholder="isTrial ? '请选择试用原因分类' : '请选择赠送原因分类'" @change="changeOtherReason">
                <el-option v-for="(item, index) in otherReasonList" :label="item.name" :value="item.code" :key="item.code" />
              </el-select>
            </el-form-item>
            <el-form-item :label="isRepair ? '补缴备注' : '备注'" prop="remark" v-if="!isAdditional && formData.signType != 2">
              <el-input v-model="formData.remark" placeholder="请输入备注" clearable maxlength="50" show-word-limit></el-input>
            </el-form-item>
            <el-form-item label="补录备注" prop="remark" v-if="isAdditional">
              <el-input v-model="formData.remark" placeholder="请输入备注" clearable maxlength="50" show-word-limit></el-input>
            </el-form-item>
            <el-form-item label="填写无合同开通说明" prop="noContractDesc" v-if="isPay && formData.signType == 2">
              <div class="inner_content">
                <el-input
                  v-model="formData.noContractDesc"
                  type="textarea"
                  :rows="4"
                  placeholder="请输入无合同开通说明"
                  clearable
                  maxlength="150"
                  show-word-limit
                ></el-input>
                <!-- <div class="row_list">
                    <div class="row_list_tip red_tip">无合同开通审批通过后，项目经理开通确认后客户即可使用产品，有效期为三个月，三个月内若未完成上线确认签约，则功能停用。</div>
                  </div> -->
              </div>
            </el-form-item>
            <el-form-item label="预计签约时间" prop="preSignTime" v-if="isPay && formData.signType == 2">
              <el-date-picker v-model="formData.preSignTime" type="datetime" placeholder="请选择时间" value-format="YYYY-MM-DD HH:mm:ss" />
            </el-form-item>
            <el-form-item label="录入京东集团确收信息" v-if="(isPay && formData.signType == 1) || isAdditional || isRepair">
              <div class="c_box jd">
                <div class="c_bg jd">
                  <div class="c_item">
                    <el-form-item
                      label="pa项目编码"
                      prop="jdConfirmList[0].paCode"
                      class="c_item_mar"
                      label-width="117px"
                      :rules="{ required: true, trigger: 'blur', message: '请输入pa项目编码' }"
                    >
                      <el-input v-model="formData.jdConfirmList[0].paCode" placeholder="请输入pa项目编码" clearable maxlength="100" show-word-limit></el-input>
                    </el-form-item>
                    <el-form-item
                      label="子项目编码"
                      prop="jdConfirmList[0].itemCode"
                      class="c_item_mar"
                      label-width="117px"
                      :rules="{ required: true, trigger: 'blur', message: '请输入子项目编码' }"
                    >
                      <el-input
                        v-model="formData.jdConfirmList[0].itemCode"
                        placeholder="请输入子项目编码"
                        clearable
                        maxlength="100"
                        show-word-limit
                      ></el-input>
                    </el-form-item>
                    <el-form-item
                      label="COA项目段"
                      prop="jdConfirmList[0].coaStage"
                      class="c_item_mar"
                      label-width="117px"
                      :rules="{ required: true, trigger: 'blur', message: '请输入COA项目段' }"
                    >
                      <el-input v-model="formData.jdConfirmList[0].coaStage" placeholder="请输入COA项目段" clearable maxlength="100" show-word-limit></el-input>
                    </el-form-item>
                    <el-form-item
                      label="履约客商"
                      prop="jdConfirmList[0].agreementCustom"
                      class="c_item_mar"
                      label-width="117px"
                      :rules="{ required: true, trigger: 'blur', message: '请输入履约客商' }"
                    >
                      <el-input
                        v-model="formData.jdConfirmList[0].agreementCustom"
                        placeholder="请输入履约客商"
                        clearable
                        maxlength="100"
                        show-word-limit
                      ></el-input>
                    </el-form-item>
                    <el-form-item
                      label="星汇项目编码"
                      prop="jdConfirmList[0].xinghuiCode"
                      class="c_item_mar"
                      label-width="117px"
                      :rules="{ required: true, trigger: 'blur', message: '请输入星汇项目编码' }"
                    >
                      <el-input
                        v-model="formData.jdConfirmList[0].xinghuiCode"
                        placeholder="请输入星汇项目编码"
                        clearable
                        maxlength="100"
                        show-word-limit
                      ></el-input>
                    </el-form-item>
                    <el-form-item label="收款编号" label-width="117px">
                      <el-input v-model="formData.jdConfirmList[0].payCode" placeholder="请输入收款编号" clearable maxlength="100" show-word-limit></el-input>
                    </el-form-item>
                  </div>
                </div>
              </div>
            </el-form-item>
            <el-form-item label="合同" prop="contractList" v-if="(isPay && formData.signType == 1) || isAdditional || isRepair">
              <el-button type="primary" plain @click="handleAddContract">添加合同</el-button>
            </el-form-item>
            <div class="c_box" v-if="formData.contractList.length && ((isPay && formData.signType == 1) || isAdditional || isRepair)">
              <div class="c_bg">
                <div class="c_item" v-for="(contract, index) in formData.contractList" :key="index">
                  <el-form-item
                    label="合同编号"
                    :prop="`contractList.${index}.contractNo`"
                    label-width="117px"
                    :rules="{ required: true, trigger: 'blur', message: '请输入合同编号' }"
                  >
                    <el-select-v2
                      v-model="contract.contractNo"
                      clearable
                      filterable
                      allow-create
                      :reserve-keyword="false"
                      placeholder="请输入合同编号"
                      :options="contractNoList"
                      @change="changeContractNo($event, index)"
                      style="width: 100%"
                    />
                    <!-- <el-select-v2 v-model="contract.contractNo" placeholder="请输入合同编号" clearable filterable remote allow-create :reserve-keyword="false" :remote-method="remoteContractNo" :options="contractNoList" @change="changeContractNo($event, index)"></el-select-v2> -->
                  </el-form-item>
                  <el-form-item label="合同已关联产品子订单充值总额(元)" label-width="250px">
                    <el-text>{{ contract.relateAmount }}</el-text>
                  </el-form-item>
                  <el-form-item
                    label="合同名称"
                    :prop="`contractList.${index}.contractName`"
                    label-width="117px"
                    :rules="{ required: true, trigger: 'blur', message: '请输入合同名称' }"
                  >
                    <el-input
                      v-model="contract.contractName"
                      placeholder="请输入合同名称"
                      clearable
                      maxlength="250"
                      show-word-limit
                      :disabled="contract.cdisabled"
                    ></el-input>
                  </el-form-item>
                  <el-form-item
                    label="合同金额"
                    :prop="`contractList.${index}.contractDecimal`"
                    label-width="117px"
                    :rules="{ required: true, trigger: 'blur', message: '请输入合同金额' }"
                  >
                    <el-input-number
                      v-model="contract.contractDecimal"
                      :precision="2"
                      placeholder="请输入合同金额"
                      :controls="false"
                      :max="99999999.99"
                      :disabled="contract.cdisabled"
                    />
                  </el-form-item>
                  <el-form-item
                    label="合同周期"
                    :prop="`contractList.${index}.week`"
                    label-width="117px"
                    :rules="{ required: true, trigger: 'change', message: '请选择合同周期' }"
                  >
                    <el-date-picker
                      v-model="contract.week"
                      @change="changeContractWeek($event, index)"
                      type="daterange"
                      range-separator="-"
                      start-placeholder="开始时间"
                      end-placeholder="结束时间"
                      value-format="YYYY-MM-DD HH:mm:ss"
                      :default-time="defaultTimeRange"
                      :disabled="contract.cdisabled"
                    />
                  </el-form-item>
                  <el-form-item
                    label="实际签约时间"
                    :prop="`contractList.${index}.signTime`"
                    label-width="117px"
                    :rules="{ required: true, trigger: 'change', message: '请选择实际签约时间' }"
                  >
                    <el-date-picker
                      v-model="contract.signTime"
                      type="datetime"
                      placeholder="请选择时间"
                      value-format="YYYY-MM-DD HH:mm:ss"
                      :disabled="contract.cdisabled"
                    />
                  </el-form-item>
                  <el-form-item
                    label="甲方合同主体"
                    :prop="`contractList.${index}.partyFirstList`"
                    label-width="117px"
                    :rules="{ required: true, trigger: 'change', message: '请选择甲方合同主体' }"
                  >
                    <el-select
                      v-model="contract.partyFirstList"
                      value-key="id"
                      placeholder="请选择"
                      multiple
                      filterable
                      allow-create
                      :disabled="contract.cdisabled"
                    >
                      <el-option v-for="item in partyFirstOptions" :key="item.id" :label="item.name" :value="item" />
                    </el-select>
                  </el-form-item>
                  <el-form-item
                    label="乙方合同主体"
                    :prop="`contractList.${index}.partySecondId`"
                    label-width="117px"
                    :rules="{ required: true, trigger: 'change', message: '请选择乙方合同主体' }"
                  >
                    <el-select
                      v-model="contract.partySecondId"
                      placeholder="请选择"
                      @change="changeSecondIdHandle($event, index)"
                      :disabled="contract.cdisabled"
                    >
                      <el-option v-for="item in partySecondOptions" :key="item.code" :label="item.name" :value="item.code" />
                    </el-select>
                  </el-form-item>
                  <el-form-item
                    label="上传合同"
                    :prop="`contractList.${index}.fileList`"
                    label-width="117px"
                    :rules="{ required: true, trigger: 'blur', message: '请上传合同' }"
                  >
                    <div class="inner_content">
                      <el-upload
                        class="upload-demo"
                        action="#"
                        multiple
                        :before-upload="hanldeBeforeContractFiles"
                        :http-request="($event) => handleSuccessContractFiles($event, index)"
                        :show-file-list="false"
                      >
                        <el-button :icon="Upload" size="default">上传文件</el-button>
                        <template #tip>
                          <div class="row_list">
                            <div class="row_list_tip">仅支持上传{{ uploadContractFileLimit.types }}文件，且不可超过{{ uploadContractFileLimit.size }}MB</div>
                          </div>
                          <ul class="el-upload-list el-upload-list--text">
                            <li class="el-upload-list__item is-success" v-for="(item, i) in contract.fileList" :key="i" :tabindex="i">
                              <a class="el-upload-list__item-name"
                                ><el-icon> <Document /> </el-icon>{{ item.name }}</a
                              >
                              <label class="el-upload-list__item-status-label"
                                ><el-icon class="el-icon--upload-success el-icon--circle-check" style="margin-top: 3px"> <CircleCheck /> </el-icon
                              ></label>
                              <el-icon class="el-icon--close" @click="handleRemoveContractFiles(index, i)" v-if="!item.cdisabled">
                                <Close />
                              </el-icon>
                            </li>
                          </ul>
                        </template>
                      </el-upload>
                    </div>
                  </el-form-item>
                  <el-form-item label="" label-width="117px">
                    <el-button @click="handleDeleteContract(index)">删除合同</el-button>
                  </el-form-item>
                </div>
              </div>
            </div>
            <el-form-item label="">
              <el-button @click="staging" :loading="stagingLoading">暂存</el-button>
              <el-button type="primary" @click="next(ruleFormRef)" v-if="!isAdditional">下一步</el-button>
              <el-button type="primary" v-if="isAdditional" @click="submit(ruleFormRef)" :loading="submitLoading">提交</el-button>
            </el-form-item>
          </el-form>
        </template>
        <template v-else>
          <el-form :model="formData" ref="ruleFormRef" :rules="rules" label-width="156px" :inline="false" size="large" class="order-form">
            <el-form-item label="选择项目" prop="mallId">
              <el-select-v2 v-model="mallData" placeholder="选择项目" filterable clearable :options="mallList" @change="mallChange"> </el-select-v2>
            </el-form-item>
            <el-form-item label="选择产品" prop="orderItemRequestList">
              <el-button type="primary" plain @click="handleAddProduct">添加产品</el-button>
            </el-form-item>
            <template v-if="table.firstData.length">
              <el-form-item label="首签产品清单"></el-form-item>
              <div class="table_lay">
                <el-table :data="table.firstData">
                  <el-table-column type="index" width="80" label="序号" />
                  <el-table-column prop="prodName" width="200" label="产品" />
                  <el-table-column width="250" label="产品子订单期望周期">
                    <template v-slot="scope">
                      <el-text>{{ scope.row.startTime }} 至 {{ scope.row.endTime }}</el-text>
                    </template>
                  </el-table-column>
                  <el-table-column prop="chargeAmount" width="200" label="本次充值金额（元）" />
                  <el-table-column prop="unitPrice" width="250" label="本单期望单次调用结算价（元）" />
                  <el-table-column prop="chargeCount" width="200" label="预计充值抵扣点数（点）" />
                  <el-table-column prop="applyCreditCount" width="250" label="申请信用额度抵扣点数（点）" />
                  <el-table-column label="操作" width="120" fixed="right">
                    <template #default="scope">
                      <el-button type="text" size="small" @click="productEdit('firstData', scope.$index)">编辑</el-button>
                      <el-button type="text" size="small" @click="productDel('firstData', scope.$index)">删除</el-button>
                    </template>
                  </el-table-column>
                </el-table>
              </div>
            </template>
            <template v-if="table.renewData.length">
              <el-form-item label="续费产品清单" style="width: 100%">
                <el-text class="mx-1 red-text"
                  >将在订单确认收款时重新实时判断本产品是否存在欠费，若客户使用本产品存在信用额度欠费，则在订单确认收款时扣减实时欠费金额后再计算本次充值可抵扣点数，以订单确认收款时实际充值点数为准。</el-text
                >
              </el-form-item>
              <div class="table_lay">
                <el-table :data="table.renewData">
                  <el-table-column type="index" width="80" label="序号" />
                  <el-table-column prop="prodName" width="200" label="产品" />
                  <el-table-column width="250" label="产品子订单期望周期">
                    <template v-slot="scope">
                      <el-text>{{ scope.row.startTime }} 至 {{ scope.row.endTime }}</el-text>
                    </template>
                  </el-table-column>
                  <el-table-column prop="chargeAmount" width="200" label="本次充值金额（元）" />
                  <el-table-column prop="unitPrice" width="250" label="本单期望单次调用结算价（元）" />
                  <el-table-column prop="chargeCount" width="200" label="预计充值抵扣点数（点）" />
                  <el-table-column width="250" label="此刻是否欠费">
                    <template v-slot="scope">
                      <span v-if="scope.row.isNeedReBack">是</span>
                      <span v-else>否</span>
                    </template>
                  </el-table-column>
                  <el-table-column label="操作" width="120" fixed="right">
                    <template #default="scope">
                      <el-button type="text" size="small" @click="productEdit('renewData', scope.$index)">编辑</el-button>
                      <el-button type="text" size="small" @click="productDel('renewData', scope.$index)">删除</el-button>
                    </template>
                  </el-table-column>
                </el-table>
              </div>
            </template>
            <template v-if="table.trialData.length">
              <el-form-item label="试用产品清单"></el-form-item>
              <div class="table_lay">
                <el-table :data="table.trialData">
                  <el-table-column type="index" width="80" label="序号" />
                  <el-table-column prop="prodName" width="200" label="产品" />
                  <el-table-column width="250" label="产品子订单期望周期">
                    <template v-slot="scope">
                      <el-text>{{ scope.row.startTime }} 至 {{ scope.row.endTime }}</el-text>
                    </template>
                  </el-table-column>
                  <el-table-column width="250" label="是否首次试用">
                    <template v-slot="scope">
                      <span v-if="scope.row.isFirst == 1">是</span>
                      <span v-else-if="scope.row.isFirst == 0">否</span>
                    </template>
                  </el-table-column>
                  <el-table-column prop="chargeAmount" width="200" label="本次充值金额（元）" />
                  <el-table-column prop="unitPrice" width="250" label="本单期望单次调用结算价（元）" />
                  <el-table-column prop="chargeCount" width="250" label="预计充值抵扣点数（点数）" />
                  <el-table-column label="操作" width="120" fixed="right">
                    <template #default="scope">
                      <el-button type="text" size="small" @click="productEdit('trialData', scope.$index)">编辑</el-button>
                      <el-button type="text" size="small" @click="productDel('trialData', scope.$index)">删除</el-button>
                    </template>
                  </el-table-column>
                </el-table>
              </div>
            </template>
            <template v-if="table.giveData.length">
              <el-form-item label="赠送充值产品清单"></el-form-item>
              <div class="table_lay">
                <el-table :data="table.giveData">
                  <el-table-column type="index" width="80" label="序号" />
                  <el-table-column prop="prodName" width="200" label="产品" />
                  <el-table-column width="250" label="产品子订单期望周期">
                    <template v-slot="scope">
                      <el-text>{{ scope.row.startTime }} 至 {{ scope.row.endTime }}</el-text>
                    </template>
                  </el-table-column>
                  <el-table-column prop="chargeAmount" width="250" label="本次充值金额（元）" />
                  <el-table-column prop="unitPrice" width="300" label="本单期望单次调用结算价（元）" />
                  <el-table-column prop="chargeCount" width="300" label="预计充值抵扣点数（点）" />
                  <el-table-column label="操作" width="120" fixed="right">
                    <template #default="scope">
                      <el-button type="text" size="small" @click="productEdit('giveData', scope.$index)">编辑</el-button>
                      <el-button type="text" size="small" @click="productDel('giveData', scope.$index)">删除</el-button>
                    </template>
                  </el-table-column>
                </el-table>
              </div>
            </template>
            <template v-if="table.repairData.length">
              <el-form-item label="补缴充值产品清单" style="width: 100%">
                <el-text class="mx-1 red-text">若补缴后仍因实时调用而存在欠费则需要继续补缴</el-text>
              </el-form-item>
              <div class="table_lay">
                <el-table :data="table.repairData">
                  <el-table-column type="index" width="80" label="序号" />
                  <el-table-column prop="prodName" width="300" label="产品" />
                  <el-table-column prop="needReBackAmount" width="580" :label="nowStr + '欠费金额（元）'" />
                  <el-table-column prop="chargeAmount" width="500" label="本次补缴（元）" />
                  <el-table-column label="操作" width="120" fixed="right">
                    <template #default="scope">
                      <el-button type="text" size="small" @click="productEdit('repairData', scope.$index)">编辑</el-button>
                      <el-button type="text" size="small" @click="productDel('repairData', scope.$index)">删除</el-button>
                    </template>
                  </el-table-column>
                </el-table>
              </div>
            </template>

            <el-form-item label="">
              <el-button @click="staging" :loading="stagingLoading">暂存</el-button>
              <el-button @click="last">上一步</el-button>
              <el-button type="primary" @click="submit(ruleFormRef)" :loading="submitLoading">提交</el-button>
            </el-form-item>
          </el-form>
        </template>
      </div>
    </div>
    <el-dialog v-model="addDialogVisible" :title="`${isProductEdit ? '编辑' : '添加'}产品`" width="40%" @close="productCancel">
      <el-form :model="productForm" ref="productFormRef" :rules="productRules" class="order-form">
        <el-form-item label="选择产品" prop="productData" label-width="230px">
          <el-select v-model="productForm.productData" @change="changeProduct" value-key="id" placeholder="请选择" filterable style="width: 100%">
            <el-option v-for="item in productBirList" :key="item.id" :label="item.name" :value="item" />
          </el-select>
        </el-form-item>
        <template v-if="!isRepair">
          <el-form-item label="产品子订单期望有效期" prop="productTime" label-width="230px">
            <el-date-picker
              v-model="productForm.productTime"
              @change="changeProductTime"
              type="daterange"
              range-separator="-"
              start-placeholder="开始时间"
              end-placeholder="结束时间"
              value-format="YYYY-MM-DD HH:mm:ss"
              :default-time="defaultTimeRange"
              style="width: 100%"
            />
          </el-form-item>
          <el-form-item label="" label-width="230px" style="margin: -10px 0 0">
            <el-text class="mx-1 red-text s">注：子订单过期后本订单剩余未使用抵扣点数将失效</el-text>
          </el-form-item>
          <el-form-item label="是否首签" label-width="230px" v-if="isPay">
            <el-text>{{ productForm.isFirst == 1 ? '是' : '否' }}</el-text>
          </el-form-item>
          <el-form-item label="是否首次试用" label-width="230px" v-if="isTrial">
            <el-text>{{ productForm.isFirst == 1 ? '是' : '否' }}</el-text>
          </el-form-item>
          <el-form-item :label="`本次充值${isTrial || isGive ? '免费' : ''}金额(元)`" prop="chargeAmount" label-width="230px">
            <el-input-number
              v-model="productForm.chargeAmount"
              :precision="2"
              placeholder="请输入充值金额"
              :controls="false"
              :min="0.01"
              :max="200000"
              style="width: 100%"
            />
          </el-form-item>
          <el-form-item label="本单期望抵扣点数结算价单价(元)" prop="unitPrice" label-width="230px">
            <el-input-number
              v-model="productForm.unitPrice"
              :precision="4"
              placeholder="请输入单价"
              :controls="false"
              :min="0.0001"
              :max="10000"
              style="width: 100%"
            />
          </el-form-item>
          <el-form-item :label="`预计充值${isTrial || isGive ? '免费' : ''}抵扣点数(点)`" label-width="230px">
            <el-text v-if="productForm.chargeAmount && productForm.unitPrice">{{ Math.ceil(productForm.chargeAmount / productForm.unitPrice) }}</el-text>
          </el-form-item>
          <el-form-item label="申请信用额度抵扣点数(点)" prop="applyCreditCount" label-width="230px" v-if="isPay && productForm.isFirst == 1">
            <el-input-number
              v-model="productForm.applyCreditCount"
              placeholder="请输入抵扣点数"
              :controls="false"
              :min="0"
              :max="99999999"
              style="width: 100%"
            />
          </el-form-item>
          <el-form-item label="此刻是否欠费" label-width="230px" v-if="isPay && productForm.isFirst == 0">
            <el-text>{{ productForm.isNeedReBack ? '是' : '否' }}</el-text>
          </el-form-item>
          <el-form-item label="" label-width="230px" style="margin-top: -10px" v-if="isPay">
            <el-text class="mx-1 red-text s"
              >注：将在订单确认收款时重新实时判断本产品是否存在欠费，若客户使用本产品存在信用额度欠费，则在订单确认收款时扣减实时欠费金额后再计算本次充值可抵扣点数，以订单确认收款时实际充值点数为准。</el-text
            >
          </el-form-item>
        </template>
        <template v-else>
          <el-form-item label="欠费金额(元)" prop="contractName" label-width="230px">
            <el-text>{{ productForm.needReBackAmount }}</el-text>
          </el-form-item>
          <el-form-item label="" prop="contractName" label-width="230px" style="margin-top: -20px">
            <el-text class="mx-1 red-text">{{ nowStr }}</el-text>
          </el-form-item>
          <el-form-item label="本次补缴金额(元)" prop="chargeAmount" label-width="230px">
            <el-input-number
              v-model="productForm.chargeAmount"
              :precision="4"
              placeholder="请输入补缴金额"
              :controls="false"
              :min="0.0001"
              :max="productForm.needReBackAmount"
              style="width: 100%"
            />
          </el-form-item>
          <el-form-item label="" prop="contractName" label-width="230px" style="margin-top: -20px">
            <el-text class="mx-1 red-text s">注：需小于等于欠费金额</el-text>
          </el-form-item>
        </template>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="productCancel">取消</el-button>
          <el-button type="primary" :disabled="btDisable" @click="productAdd(productFormRef)">确定</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import { useRoute, useRouter } from 'vue-router'
import { reactive, ref, onMounted, nextTick } from 'vue'
import { Upload } from '@element-plus/icons-vue'
import { uploadFile } from '@/utils/index'
import { dateFormat } from '@/utils/common'
import { ElMessage } from 'element-plus'
import { getMallList } from '@/api/service/index'
import { orderGet, orderSave, orderReplenish, chargeCheck } from '@/api/charge'
import { getProductBirList } from '@/api/order/product'
import { GetDownList, GetContractDetail, GetBriList, GetBasicData } from '@/api/applys'

const route = useRoute()
const router = useRouter()
const isPay = route.query.d === 'pay' // 付费充值下单
const isAdditional = route.query.d === 'additional' // 付费充值下单-无合同补录
const isTrial = route.query.d === 'trial' // 试用订单下单
const isGive = route.query.d === 'give' // 赠送订单下单
const isRepair = route.query.d === 'repair' // 补缴订单下单

const contractNoList = ref([])
const partyFirstOptions = reactive([])
const partySecondOptions = reactive([])
const active = ref(0)
const addDialogVisible = ref(false)
const isProductEdit = ref(false)
const productEditIndex = ref(0)
const nowStr = ref('')
const btDisable = ref(false)
const submitLoading = ref(false)
const stagingLoading = ref(false)

const defaultTimeRange = ref([new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 2, 1, 23, 59, 59)])

const contract: any = {
  contractNo: '',
  contractName: '',
  contractDecimal: '',
  partyFirstId: '',
  partyFirstName: '',
  partyFirstList: [],
  partySecondId: '',
  partySecondName: '',
  week: [],
  startTime: '',
  endTime: '',
  signTime: '',
  fileList: [],
  relateAmount: '',
  cdisabled: false,
  id: '',
}

const ruleFormRef = ref()
const formData: any = reactive({
  mallId: '',
  mallName: '',
  rejectReason: '',
  signType: '', // 1-双签 2-无合同
  remark: '',
  noContractDesc: '',
  contractList: [],
  orderItemRequestList: [],
  otherReason: '',
  otherReasonId: '',
  jdConfirmList: [{}],
  tempStorage: 1, //1:提交 2:保存草稿/暂存
  orderType: 1,
  id: '',
})
const checkData: any = ref()
const productBirList = ref([])
const mallList = ref([])
const mallData = ref('')
const otherReasonList = reactive([])
const table = reactive({
  firstData: [],
  renewData: [],
  trialData: [],
  giveData: [],
  repairData: [],
  deleteData: [],
})
const editTableType = ref('')
const productFormRef = ref()
const productForm = reactive({
  id: '',
  isFirst: 0,
  isNeedReBack: '',
  mallId: '',
  mallName: '',
  pmsOrderId: '',
  prodCode: '',
  prodId: '',
  prodName: '',
  startTime: '',
  unitPrice: 0,
  applyCreditCount: 0,
  approveEdit: false,
  chargeAmount: 0,
  chargeCount: 0,
  endTime: '',
  needReBackAmount: '',
  productTime: [],
  productData: '',
})
const productList = ref([])
const rules = reactive({
  signType: [{ required: true, trigger: 'change', message: '请选择签约方式' }],
  otherReasonId: [{ required: true, trigger: 'change', message: '请选择原因分类' }],
  week: [{ required: true, trigger: 'change', message: '请选择订单周期' }],
  noContractDesc: [{ required: true, trigger: 'blur', message: '请填写无合同开通说明' }],
  preSignTime: [{ required: true, trigger: 'change', message: '请选择预计签约时间' }],
  remark: [{ required: true, trigger: 'blur', message: '请输入备注' }],
  contractList: [{ required: true, trigger: 'change', message: '请添加合同' }],
  mallId: [{ required: true, trigger: 'change', message: '请选择项目' }],
  orderItemRequestList: [{ required: true, trigger: 'blur', message: '请添加产品' }],
})
const productRules = reactive({
  productData: [{ required: true, trigger: 'blur', message: '请选择产品' }],
  productTime: [{ required: true, trigger: 'change', message: '请选择产品子订单期望有效期' }],
  chargeAmount: [{ required: true, trigger: 'blur', message: isRepair ? '请填写补缴金额' : '请填写充值金额' }],
  unitPrice: [{ required: true, trigger: 'blur', message: '请填写结算价单价' }],
  applyCreditCount: [{ required: true, trigger: 'blur', message: '请填写抵扣点数' }],
})

const uploadContractFileLimit = {
  types: 'docx/pdf/jpg/png/bmp/jpeg/zip/rar',
  size: 100,
}

const handleRemoveContractFiles = (index, _index) => {
  const uploadFile = formData.contractList[index].fileList[_index]
  const i = formData.contractList[index].fileList.findIndex((item) => item.uid === uploadFile.uid)
  if (i > -1) {
    formData.contractList[index].fileList.splice(i, 1)
  }
}
const hanldeBeforeContractFiles = (uploadFile) => {
  const { size, name } = uploadFile
  if (size > uploadContractFileLimit.size * 1024 * 1024) {
    ElMessage.error(`上传文件的大小不能超过${uploadContractFileLimit.size}MB!`)
    return false
  }
  const names = name.split('.')
  const type = names[names.length - 1]
  if (!uploadContractFileLimit.types.split('/').includes(type)) {
    ElMessage.error(`请上传${uploadContractFileLimit.types}格式!`)
    return false
  }
}
const handleSuccessContractFiles = async (options, index) => {
  const {
    file: { uid },
  } = options
  const res = await uploadFile(options)
  if (res.code === 1) {
    const { fileName, fileType, fullPath } = res
    formData.contractList[index].fileList.push({
      name: `${fileName}.${fileType}`,
      url: fullPath,
      uid,
    })
  }
}
const handleAddContract = () => {
  formData.contractList.push({ ...JSON.parse(JSON.stringify(contract)), signTime: formData.signTime })
}
const handleDeleteContract = (index) => {
  formData.contractList.splice(index, 1)
}

const changeSecondIdHandle = (val, index) => {
  formData.contractList[index].partySecondName = partySecondOptions.find((f) => f.code === val)?.name
}

const changeSignType = () => {
  if (formData.signType === 1) {
    formData.noContractDesc = ''
    formData.preSignTime = ''
  } else if (formData.signType === 2) {
    formData.contractList = []
    formData.jdConfirmList = [{}]
  }
}

const isRuleForm = ref(true)
const next = async (ruleFormRef: any) => {
  if (active.value === 0) {
    active.value++
  }

  if (!ruleFormRef) return
  ruleFormRef.validate((valid) => {
    isRuleForm.value = valid
  })
}

const checkPayTableData = () => {
  table.firstData.forEach((ele, index) => {
    if (ele.isFirst != 1) {
      table.renewData.push(JSON.parse(JSON.stringify(ele)))
      table.firstData.splice(index, 1)
      return
    }
  })
  table.renewData.forEach((ele, index) => {
    if (ele.isFirst == 1) {
      table.firstData.push(JSON.parse(JSON.stringify(ele)))
      table.renewData.splice(index, 1)
      return
    }
  })
}

const productAdd = async (productFormRef: any) => {
  await productFormRef.validate((valid: boolean, fields: any) => {
    if (valid) {
      
      // 所有模式都计算 chargeCount（包括补缴模式）
      if (productForm.chargeAmount && productForm.unitPrice) {
        productForm.chargeCount = Math.ceil(productForm.chargeAmount / productForm.unitPrice)
      } else {
        productForm.chargeCount = 0
      }
      
      let data = ''
      if (isPay) {
        data = !isProductEdit.value ? (productForm.isFirst == 1 ? 'firstData' : 'renewData') : editTableType.value
      }
      if (isTrial) {
        data = 'trialData'
      }
      if (isGive) {
        data = 'giveData'
      }
      if (isRepair) {
        data = 'repairData'
      }
      let isSame = false
      table[data].forEach((ele) => {
        if (productForm.prodId == ele.prodId) {
          isSame = isProductEdit.value ? (productForm.id != ele.id ? true : false) : true
        }
      })

      if (isSame) {
        ElMessage.error('不能选则重复产品，请重新选择')
        productForm.prodCode = ''
        productForm.prodId = ''
        productForm.prodName = ''
        productForm.productData = ''
        return
      }
      productForm.approveEdit = isProductEdit.value
      isProductEdit.value ? Object.assign(table[data][productEditIndex.value], productForm) : table[data].push(JSON.parse(JSON.stringify(productForm)))
      if (isPay) {
        checkPayTableData()
      }
      addDialogVisible.value = false
      console.log(table)
    } else {
      console.log('error submit!', fields)
    }
  })
}
const productCancel = () => {
  Object.assign(productForm, {
    id: '',
    isFirst: 0,
    isNeedReBack: '',
    mallId: formData.mallId,
    mallName: formData.mallName,
    pmsOrderId: '',
    prodCode: '',
    prodId: '',
    prodName: '',
    startTime: '',
    unitPrice: 0,
    applyCreditCount: 0,
    approveEdit: false,
    chargeAmount: 0,
    chargeCount: 0,
    endTime: '',
    productData: '',
    productTime: [],
  })
  addDialogVisible.value = false
}

const productEdit = (type: string, index: number) => {
  if (isPay) {
    editTableType.value = type
  }
  productEditIndex.value = index
  Object.assign(productForm, table[type][index])
  isProductEdit.value = true
  addDialogVisible.value = true
  btDisable.value = false
}

const productDel = (type: string, index: number) => {
  if (table[type][index].id) {
    table[type][index].isDelete = 1
    table[type][index].approveEdit = true
    table.deleteData.push(JSON.parse(JSON.stringify(table[type][index])))
  }
  table[type].splice(index, 1)
  console.log(table)
}

const submit = async (ruleFormRef: any) => {
  if (!isRuleForm.value) {
    ElMessage.error('请补全必填信息！')
    return
  }
  submitLoading.value = true
  
  // 清空之前的 orderItemRequestList 数据
  formData.orderItemRequestList = []
  
  if (isPay) {
    initOrderItemRequestList('firstData')
    initOrderItemRequestList('renewData')
  }
  if (isTrial) {
    initOrderItemRequestList('trialData')
  }
  if (isGive) {
    initOrderItemRequestList('giveData')
  }
  if (isRepair) {
    initOrderItemRequestList('repairData')
  }
  
  await ruleFormRef.validate((valid: boolean, fields: any) => {
    if (valid) {
      if (table.deleteData.length > 0) {
        initOrderItemRequestList('deleteData')
      }
      chargeOrderSave(1)
    } else {
      submitLoading.value = false
      console.log('error submit!', fields)
    }
  })
}

const staging = () => {
  stagingLoading.value = true
  if (isPay) {
    initOrderItemRequestList('firstData')
    initOrderItemRequestList('renewData')
  }
  if (isTrial) {
    initOrderItemRequestList('trialData')
  }
  if (isGive) {
    initOrderItemRequestList('giveData')
  }
  if (isRepair) {
    initOrderItemRequestList('repairData')
  }
  if (table.deleteData.length > 0) {
    initOrderItemRequestList('deleteData')
  }
  chargeOrderSave(2)
}

const initOrderItemRequestList = (type: string) => {
  table[type].forEach((ele, index) => {
    let data = JSON.parse(JSON.stringify(ele))
    delete data.productTime
    delete data.productData
    formData.orderItemRequestList.push(data)
  })
}

const last = () => {
  if (active.value === 1) {
    active.value--
  }
}

const changeOtherReason = (val) => {
  formData.otherReason = otherReasonList.find((f) => f.code === formData.otherReasonId)?.name || ''
  console.log(formData)
}

const changeContractWeek = (val, index) => {
  if (val?.length) {
    formData.contractList[index].startTime = val[0]
    formData.contractList[index].endTime = val[1]
  } else {
    formData.contractList[index].startTime = ''
    formData.contractList[index].endTime = ''
  }
}
const changeProductTime = (val) => {
  if (val?.length) {
    productForm.startTime = val[0]
    productForm.endTime = val[1]
  } else {
    productForm.startTime = ''
    productForm.endTime = ''
  }
}
const mallChange = (val) => {
  if (val.split('|')[0] != formData.mallId) {
    table.firstData = []
    table.giveData = []
    table.renewData = []
    table.repairData = []
    table.trialData = []
  }
  formData.mallId = val.split('|')[0]
  formData.mallName = val.split('|')[1]
  productForm.mallId = val.split('|')[0]
  productForm.mallName = val.split('|')[1]
}

const handleAddProduct = () => {
  if (!formData.mallId) {
    ElMessage.error('请先选择项目')
    return
  }
  isProductEdit.value = false
  addDialogVisible.value = true
  btDisable.value = false
}

const changeProduct = (v: any) => {
  if (v) {
    productForm.prodId = v.id
    productForm.prodName = v.prodName
    productForm.prodCode = v.prodCode
    check(productForm.prodId)
  }
}

const check = async (prodId: any) => {
  const res: any = await chargeCheck({
    mallId: formData.mallId,
    prodId: prodId,
  })
  if (res.d.bizCode === 1) {
    Object.assign(checkData, res.d.data)
    if (isPay || isTrial) {
      productForm.isFirst = res.d.data ? 0 : 1
      if (isPay) {
        productForm.isNeedReBack = res.d.data?.isNeedReBack
      }
    }
    if (isTrial && res.d.data && res.d.data.orderType !== 4) {
      ElMessage.error('该产品无法添加到试用产品清单')
      btDisable.value = true
      return
    }
    if (isGive && res.d.data && res.d.data?.orderType !== 5) {
      ElMessage.error('该产品无法添加到赠送充值产品清单')
      btDisable.value = true
      return
    }
    if (isRepair) {
      if (!res.d.data || !res.d.data?.isNeedReBack) {
        ElMessage.error('该产品暂无欠费')
        btDisable.value = true
        return
      }
      productForm.needReBackAmount = res.d.data?.needReBackAmount
      if (res.d.data?.checkTime) {
        nowStr.value = `截至${dateFormat(res.d.data.checkTime, 'yyyy年MM月dd日 HH时mm分ss秒')}`
      }
    }
    btDisable.value = false
  }
}

// 获取商场数据
const getMallData = async () => {
  const res: any = await getMallList({})
  if (res.d.bizCode === 1) {
    let result = res.d.data || []
    result.forEach((item) => {
      if (isTrial) {
        mallList.value.push({
          value: `${item.id}|${item.name}`,
          label: `[${item.id}]${item.name}`,
        })
      } else {
        if (item.mallType === 1) {
          mallList.value.push({
            value: `${item.id}|${item.name}`,
            label: `[${item.id}]${item.name}`,
          })
        }
      }
    })
  }
}
const getBriList = async () => {
  const res: any = await GetBriList()
  if (res.m === 1 && res.d) {
    const list = res.d.data
    list.forEach((f: any) => {
      partyFirstOptions.push(f)
    })
  }
}
const getBasicData = async () => {
  const res: any = await GetBasicData({ code: 29 })
  if (res.m === 1 && res.d) {
    const list = res.d.data
    list.forEach((f: any) => {
      f.code = Number(f.code)
      partySecondOptions.push(f)
    })
  }
}
const getReasonData = async () => {
  let code = 0
  if (isTrial) code = 40
  if (isGive) code = 41
  const res: any = await GetBasicData({ code })
  if (res.m === 1 && res.d) {
    const list = res.d?.data || []
    list.forEach((f: any) => {
      f.code = Number(f.code)
      otherReasonList.push(f)
    })
  }
}
const getDownList = async () => {
  const res: any = await GetDownList()
  if (res.m === 1 && res.d) {
    contractNoList.value = (res.d?.data || []).map((f) => ({
      ...f,
      value: `${f.contractNo}_${f.id}`,
      label: f.contractNo,
    }))
  }
}
// 获取产品下拉列表
const getProductBirData = async () => {
  let data = {
    pricingModel: 2,
  }
  if (isGive) {
    data.isDonate = 1
  }
  if (isTrial) {
    data.isProbation = 1
  }
  const res: any = await getProductBirList(data)
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((element) => {
      productBirList.value.push({
        id: element.id,
        name: `[${element.id}]${element.prodName}`,
        prodCode: element.prodCode,
        prodName: element.prodName,
      })
    })
  }
}

const changeContractNo = async (val, index) => {
  if (val && val.split('_')[1]) {
    const id = val.split('_')[1]
    let isSame = false
    formData.contractList.forEach((ele) => {
      if (id == ele.id) {
        isSame = true
        formData.contractList[index].contractNo = ''
        ElMessage.error('存在重复的合同编号，请重新选择')
      }
    })
    if (!id || isSame) return
    const res: any = await GetContractDetail({ id })
    if (res.m === 1 && res.d) {
      const constract = res.d.data
      if (constract.startTime && constract.endTime) {
        constract.week = [constract.startTime, constract.endTime]
      }
      if (constract.fileList?.length) {
        constract.fileList.forEach((f) => (f.cdisabled = true))
      }
      constract.cdisabled = true
      //delete constract.contractNo
      Object.assign(formData.contractList[index], constract)
    }
  } else {
    const cnst = JSON.parse(JSON.stringify(contract))
    delete cnst.contractNo
    Object.assign(formData.contractList[index], cnst)
  }
}

const chargeOrderGet = async () => {
  const id = route.query.id
  if (!id) return
  const res: any = await orderGet({ id })
  if (res.d.bizCode === 1) {
    const _data: any = res.d?.data || {}
    if (_data) {
      let contractList = []
      if (_data.contractList) {
        _data.contractList.forEach((ele) => {
          let week = []
          if (ele.startTime && ele.endTime) {
            week = [ele.startTime, ele.endTime]
          }
          if (ele.fileList?.length) {
            ele.fileList.forEach((f) => (f.cdisabled = true))
          }
          contractList.push({
            contractNo: ele.contractNo,
            contractName: ele.contractName,
            contractDecimal: ele.contractDecimal,
            partyFirstId: ele.partyFirstId,
            partyFirstName: ele.partyFirstName,
            partyFirstList: ele.partyFirstList,
            partySecondId: ele.partySecondId,
            partySecondName: ele.partySecondName,
            week,
            startTime: ele.startTime,
            endTime: ele.endTime,
            signTime: ele.signTime,
            fileList: ele.fileList,
            cdisabled: true,
            id: ele.id,
          })
        })
      }
      let orderItemRequestList = []
      if (_data.orderItemList) {
        _data.orderItemList.forEach((ele, index) => {
          if (ele.checkTime) {
            nowStr.value = `截至${dateFormat(ele.checkTime, 'yyyy年MM月dd日 HH时mm分ss秒')}`
          }
          let productTime = []
          if (ele.startTime && ele.endTime) {
            productTime = [ele.startTime, ele.endTime]
          }
          let productData = {}
          if (ele.prodId) {
            productData.id = ele.prodId
            productData.prodName = ele.prodName
            productData.prodCode = ele.prodCode
            productData.name = `[${ele.prodId}]${ele.prodName}`
          }
          let data = ''
          if (isPay) {
            data = ele.isFirst == 1 ? 'firstData' : 'renewData'
          }
          if (isTrial) {
            data = 'trialData'
          }
          if (isGive) {
            data = 'giveData'
          }
          if (isRepair) {
            data = 'repairData'
          }
          if (!isAdditional) {
            table[data].push({
              id: ele.id,
              isFirst: ele.isFirst,
              isNeedReBack: ele.isNeedReBack,
              mallId: ele.mallId,
              mallName: ele.mallName,
              pmsOrderId: ele.pmsOrderId,
              prodCode: ele.prodCode,
              prodId: ele.prodId,
              prodName: ele.prodName,
              startTime: ele.startTime,
              unitPrice: ele.unitPrice,
              applyCreditCount: ele.applyCreditCount,
              approveEdit: ele.approveEdit,
              chargeAmount: ele.chargeAmount,
              chargeCount: ele.chargeCount,
              endTime: ele.endTime,
              needReBackAmount: ele.needReBackAmount,
              productTime,
              productData,
            })
          }
        })
      }
      if (_data.mallId && _data.mallName) {
        mallData.value = `${_data.mallId}|${_data.mallName}`
      }
      Object.assign(formData, {
        id: _data.id,
        mallId: _data.mallId,
        mallName: _data.mallName,
        rejectReason: _data.rejectReason,
        otherReasonId: _data.otherReasonId,
        otherReason: _data.otherReason,
        signType: _data.signType, // 1-双签 2-无合同
        remark: _data.remark,
        preSignTime: _data.preSignTime,
        noContractDesc: _data.noContractDesc,
        contractList,
        orderItemRequestList,
        jdConfirmList: _data.pmsJDConfirmList.length ? _data.pmsJDConfirmList : [{}],
        tempStorage: 1, //1:提交 2:保存草稿/暂存
        orderType: _data.orderType,
      })
      productForm.mallId = _data.mallId
      productForm.mallName = _data.mallName
    }
  }
}

const chargeOrderSave = async (tempStorage: number) => {
  const _data = JSON.parse(JSON.stringify(formData))
  _data.tempStorage = tempStorage
  let jdList = _data.jdConfirmList[0]
  if (!jdList.agreementCustom && !jdList.coaStage && !jdList.itemCode && !jdList.paCode && !jdList.payCode && !jdList.xinghuiCode) {
    _data.jdConfirmList = []
  }
  if (isRepair) {
    _data.orderType = 2
  }
  if (isTrial) {
    _data.orderType = 4
  }
  if (isGive) {
    _data.orderType = 5
  }
  _data.contractList.forEach((element, index) => {
    element.partyFirstList.forEach((ele, idx) => {
      if (!ele.hasOwnProperty('name')) {
        _data.contractList[index].partyFirstList[idx] = {
          id: '',
          name: ele,
        }
      }
    })
  })
  let replenishData
  if (isAdditional) {
    replenishData = {
      id: _data.id,
      contractList: _data.contractList,
      jdConfirmList: _data.jdConfirmList,
      remark: _data.remark,
      orderType: _data.orderType,
      tempStorage,
    }
  }
  console.log('_data', _data)
  const res: any = isAdditional ? await orderReplenish(replenishData) : await orderSave(_data)
  if (res.m === 1 && res.d.bizCode === 1) {
    ElMessage.success(res.d.msg)
    router.push({
      path: '/a/pms2/recharge/order/manage',
      query: {
        orderType: _data.orderType,
      },
    })
    submitLoading.value = false
    stagingLoading.value = false
  } else {
    submitLoading.value = false
    stagingLoading.value = false
    ElMessage.error(res.d.msg)
  }
}

onMounted(() => {
  getDownList()
  getBriList()
  getBasicData()
  getMallData()
  getProductBirData()
  chargeOrderGet()
  getReasonData()
})
</script>

<style lang="scss">
.center-box {
  width: 50%;
  margin: 30px auto;
}

.title-line {
  font-size: 16px;
  color: #303133;
  line-height: 50px;
  border-bottom: 1px solid #e4e7ed;
  font-weight: 600;
  margin-bottom: 20px;
}

.err-tip {
  padding: 10px 16px;
  width: 820px;
  margin-bottom: 20px;
}

.order-form {
  .el-form-item {
    width: 550px;

    &.full_el_item {
      width: 100%;
    }

    .el-form-item__content {
      width: 100%;
    }

    .el-select,
    .el-cascader,
    .el-select-v2,
    .el-input-number,
    .el-date-editor,
    .el-input {
      width: 100%;
    }

    .el-input-number .el-input__inner {
      text-align: left;
    }

    &.tip-con {
      .el-form-item__label {
        padding-right: 26px;
      }

      .tip-i {
        position: absolute;
        left: -22px;
      }
    }

    .inner_content {
      width: 100%;

      .row_list {
        display: flex;
        width: 1032px;
        flex-wrap: wrap;

        .row_list_item {
          margin-right: 20px;
          padding-top: 10px;
          width: 30%;

          p {
            margin: 0;
            padding: 0;
            line-height: 24px;
            color: #606266;
          }
        }

        .row_list_tip {
          flex: none;
          font-size: 12px;
          color: #a5a5a5;
          line-height: 18px;
        }

        .red_tip {
          color: var(--el-color-error);
        }
      }
      .cus_check_box {
        display: inline-block;
        margin-right: 12px;
        .cus_check_box_input {
          width: 300px;
          display: inline-block;
          margin-left: 8px;
        }
      }
    }
  }

  .c_box {
    padding-left: 156px;
    width: 100%;
    max-width: 1027px;
    margin-bottom: 22px;
    &.jd {
      padding-left: 0;
      width: auto;
    }

    .c_bg {
      background: #f7f7f7;
      padding: 10px 0 10px 10px;
      border-radius: 4px;
      display: flex;
      overflow-x: scroll;
      &.jd {
        background: none;
        overflow-x: hidden;
        padding: 10px 0;
      }

      .c_item {
        background: #ffffff;
        border: 1px solid rgba(0, 0, 0, 0.08);
        border-radius: 4px;
        width: 480px;
        flex: none;
        padding: 20px 0;
        margin-right: 10px;

        .el-form-item {
          width: 397px;
        }

        .el-upload-list__item {
          line-height: 20px;
        }
      }
      .c_item_mar {
        margin-bottom: 20px;
      }
    }
  }
}
.red-text {
  font-size: 12px;
  color: #f56c6c;
  width: 100%;
  &.s {
    font-size: 12px;
  }
}
.table_lay {
  padding: 0 55px;
  margin-bottom: 30px;
}
</style>
