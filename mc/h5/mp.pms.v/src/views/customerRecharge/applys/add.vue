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
            <el-form-item label="选择免费原因分类" prop="otherReasonId" class="tip-con_" v-if="isFree">
              <el-select v-model="formData.otherReasonId" placeholder="选择免费原因分类" @change="changeOtherReason">
                <el-option v-for="(item, index) in otherReasonList" :label="item.name" :value="item.code" :key="item.code" />
              </el-select>
            </el-form-item>
            <el-form-item label="备注" prop="remark" v-if="!isAdditional && formData.signType != 2">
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
            <el-form-item label="是否需补录合同" prop="needAdd" class="tip-con_" v-if="isPay && formData.signType == 2">
              <el-radio-group v-model="formData.needAdd" @change="bookDataClear">
                <el-radio :label="1" size="large">是</el-radio>
                <el-radio :label="2" size="large">否</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="预计签约时间" prop="preSignTime" v-if="isPay && formData.signType == 2 && formData.needAdd == 1">
              <el-date-picker v-model="formData.preSignTime" type="datetime" placeholder="请选择时间" value-format="YYYY-MM-DD HH:mm:ss" />
            </el-form-item>
            <el-form-item label="" v-if="isPay && formData.signType == 2 && formData.needAdd == 1">
              <span>注：预计签约时间到达时需本系统本订单合同已完成补录且审批通过，否则产品将停用</span>
            </el-form-item>
            <el-form-item label="上传附件" prop="fileList" v-if="isPay && formData.signType == 2 && formData.needAdd == 2">
              <div class="inner_content">
                <el-upload
                  v-model:file-list="formData.fileList"
                  class="upload-demo"
                  action="#"
                  multiple
                  :before-upload="hanldeBeforeContractFiles"
                  :http-request="($event) => handleSuccessFiles($event)"
                  :show-file-list="false"
                >
                  <el-button :icon="Upload" size="default">上传文件</el-button>
                  <template #tip>
                    <div class="row_list">
                      <div class="row_list_tip">仅支持上传{{ uploadContractFileLimit.types }}文件，且不可超过{{ uploadContractFileLimit.size }}MB</div>
                    </div>
                    <ul class="el-upload-list el-upload-list--text">
                      <li class="el-upload-list__item is-success" v-for="(item, i) in formData.fileList" :key="i" :tabindex="i">
                        <a class="el-upload-list__item-name"
                          ><el-icon> <Document /> </el-icon>{{ item.fileName }}</a
                        >
                        <label class="el-upload-list__item-status-label"
                          ><el-icon class="el-icon--upload-success el-icon--circle-check" style="margin-top: 3px"> <CircleCheck /> </el-icon
                        ></label>
                        <el-icon class="el-icon--close" @click="handleRemoveFiles(i)" v-if="!item.cdisabled">
                          <Close />
                        </el-icon>
                      </li>
                    </ul>
                  </template>
                </el-upload>
              </div>
            </el-form-item>
            <el-form-item label="录入京东集团确收信息" v-if="(isPay && formData.signType == 1) || isAdditional">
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
            <el-form-item label="合同" prop="contractList" v-if="(isPay && formData.signType == 1) || isAdditional">
              <el-button type="primary" plain @click="handleAddContract">添加合同</el-button>
            </el-form-item>
            <template v-if="formData.contractList.length && ((isPay && formData.signType == 1) || isAdditional)">
              <div class="contractadd c_box">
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
                      <el-select-v2
                        v-model="contract.partyFirstList"
                        value-key="id"
                        placeholder="请选择"
                        multiple
                        filterable
                        allow-create
                        :disabled="contract.cdisabled"
                        style="width: 100%"
                        :options="partyFirstOptions.map(item => ({
                          value: item,
                          label: item.companyName
                        }))"
                      />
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
                                  ><el-icon> <Document /> </el-icon>{{ item.fileName }}</a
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
            </template>
             
             <template v-if="table.payBookData.length">
               <el-form-item label="记账抵扣"></el-form-item>
              <div class="table_lay">
                <el-table :data="table.payBookData" border>
                  <el-table-column type="index" width="80" label="序号" />
                  <el-table-column prop="prodName" width="200" label="产品" />
                  <el-table-column width="200" label="产品子项">
                    <template v-slot="scope">
                      <div v-for="(item, index) in scope.row.itemProductItemModels">
                        <el-text>{{ item.prodItemName }}</el-text>
                        <div class="table_line" v-if="index != scope.row.itemProductItemModels.length - 1"></div>
                      </div>
                    </template>
                  </el-table-column>
                  <el-table-column prop="" width="200" label="服务有效期">
                    <template v-slot="scope">
                      <div>{{ scope.row.startTime }}</div>
                      <div>{{ scope.row.endTime }}</div>
                    </template>
                  </el-table-column>
                  <el-table-column prop="rechargeAmount" min-width="180" v-if="formData.needAdd != 2" label="首轮充值金额（元）" />
                  <el-table-column min-width="120" label="抵扣模式">
                    <template v-slot="scope">
                      <el-text>记账抵扣</el-text>
                    </template>
                  </el-table-column>
                  <el-table-column min-width="120" label="计量单位">
                    <template v-slot="scope">
                      <el-text>{{ deductionUnitData[scope.row.deductionUnit] }}</el-text>
                    </template>
                  </el-table-column>
                  <el-table-column min-width="200" label="记账模式">
                    <template v-slot="scope">
                      <div v-for="(item, index) in scope.row.itemProductItemModels">
                        <el-text>{{ bookKeepingData[item.bookKeepingType] }}</el-text>
                        <div class="table_line" v-if="index != scope.row.itemProductItemModels.length - 1"></div>
                      </div>
                    </template>
                  </el-table-column>
                  <el-table-column min-width="220" label="产品子项抵扣单价（元）">
                    <template v-slot="scope">
                      <div v-for="(item, index) in scope.row.itemProductItemModels">
                        <el-text v-if="item.bookKeepingType == 1">{{ item.bookKeepingTypeStr }}</el-text>
                        <el-text v-if="item.bookKeepingType == 2">{{ item.unitPrice }}</el-text>
                        <div class="table_line" v-if="index != scope.row.itemProductItemModels.length - 1"></div>
                      </div>
                    </template>
                  </el-table-column>
                </el-table>
              </div>
            </template>
            <template v-if="table.freeBookData.length">
              <el-form-item label="记账抵扣"></el-form-item>
              <div class="table_lay">
                <el-table :data="table.freeBookData" border>
                  <el-table-column type="index" width="80" label="序号" />
                  <el-table-column prop="prodName" width="240" label="产品" />
                  <el-table-column width="240" label="产品子项">
                    <template v-slot="scope">
                      <div v-for="(item, index) in scope.row.itemProductItemModels">
                        <el-text>{{ item.prodItemName }}</el-text>
                        <div class="table_line" v-if="index != scope.row.itemProductItemModels.length - 1"></div>
                      </div>
                    </template>
                  </el-table-column>
                  <el-table-column prop="" min-width="280" label="服务有效期">
                    <template v-slot="scope">
                      <div>{{ scope.row.startTime }}</div>
                      <div>{{ scope.row.endTime }}</div>
                    </template>
                  </el-table-column>
                  <el-table-column min-width="240" label="抵扣模式">
                    <template v-slot="scope">
                      <el-text>记账抵扣</el-text>
                    </template>
                  </el-table-column>
                  <el-table-column prop="rechargeAmount" min-width="220" label="免费充值抵扣量" />
                  <el-table-column min-width="240" label="计量单位">
                    <template v-slot="scope">
                      <el-text>{{ deductionUnitData[scope.row.deductionUnit] }}</el-text>
                    </template>
                  </el-table-column>
                </el-table>
              </div>
            </template>
            <el-form-item label="">
              <el-button @click="staging" :loading="stagingLoading">暂存</el-button>
              <el-button type="primary" @click="next(ruleFormRef)" v-if="!isAdditional">下一步</el-button>
              <el-button type="primary" v-if="isAdditional" @click="submit(ruleFormRef)" :loading="submitLoading">提交</el-button>
            </el-form-item>
          </el-form>
        </template>
        <template v-else>
          <el-form :model="formData" ref="ruleFormRef" :rules="rules" label-width="156px" :inline="false" size="large" class="order-form">
            <el-form-item label="选择客户" prop="customerId">
              <el-select-v2 v-model="cmData" placeholder="选择客户" filterable clearable :options="cmList" @change="customerChange"> </el-select-v2>
            </el-form-item>
            <el-form-item label="选择产品" prop="orderItemRequestList">
              <el-button type="primary" plain @click="handleAddProduct">添加产品</el-button>
            </el-form-item>
            <template v-if="table.payBookData.length">
              <el-form-item label="记账抵扣"></el-form-item>
              <el-form-item label="付费产品清单"></el-form-item>
              <div class="table_lay">
                <el-table :data="table.payBookData" border>
                  <el-table-column type="index" width="80" label="序号" />
                  <el-table-column prop="prodName" width="200" label="产品" />
                  <el-table-column width="200" label="产品子项">
                    <template v-slot="scope">
                      <div v-for="(item, index) in scope.row.itemProductItemModels">
                        <el-text>{{ item.prodItemName }}</el-text>
                        <div class="table_line" v-if="index != scope.row.itemProductItemModels.length - 1"></div>
                      </div>
                    </template>
                  </el-table-column>
                  <el-table-column prop="" min-width="200" label="服务有效期">
                    <template v-slot="scope">
                      <div>{{ scope.row.startTime }}</div>
                      <div>{{ scope.row.endTime }}</div>
                    </template>
                  </el-table-column>
                  <el-table-column prop="rechargeAmount" min-width="180" v-if="formData.needAdd != 2" label="首轮充值金额（元）" />
                  <el-table-column min-width="120" label="抵扣模式">
                    <template v-slot="scope">
                      <el-text>记账抵扣</el-text>
                    </template>
                  </el-table-column>
                  <el-table-column min-width="120" label="计量单位">
                    <template v-slot="scope">
                      <el-text>{{ deductionUnitData[scope.row.deductionUnit] }}</el-text>
                    </template>
                  </el-table-column>
                  <el-table-column min-width="200" label="记账模式">
                    <template v-slot="scope">
                      <div v-for="(item, index) in scope.row.itemProductItemModels">
                        <el-text>{{ bookKeepingData[item.bookKeepingType] }}</el-text>
                        <div class="table_line" v-if="index != scope.row.itemProductItemModels.length - 1"></div>
                      </div>
                    </template>
                  </el-table-column>
                  <el-table-column min-width="220" label="产品子项抵扣不含税单价（元）">
                    <template v-slot="scope">
                      <div v-for="(item, index) in scope.row.itemProductItemModels">
                        <el-text v-if="item.bookKeepingType == 1">{{ item.bookKeepingTypeStr }}</el-text>
                        <el-text v-if="item.bookKeepingType == 2">{{ item.unitPrice }}</el-text>
                        <div class="table_line" v-if="index != scope.row.itemProductItemModels.length - 1"></div>
                      </div>
                    </template>
                  </el-table-column>
                  <el-table-column label="操作" width="120" fixed="right">
                    <template #default="scope">
                      <el-button type="text" size="small" @click="productEdit('payBookData', scope.$index)">编辑</el-button>
                      <el-button type="text" size="small" @click="productDel('payBookData', scope.$index)">删除</el-button>
                    </template>
                  </el-table-column>
                </el-table>
              </div>
            </template>
            <template v-if="table.freeBookData.length">
              <el-form-item label="免费产品清单"></el-form-item>
              <el-form-item label="记账抵扣" v-if="table.freeBookData.length"> </el-form-item>
              <div class="table_lay" v-if="table.freeBookData.length">
                <el-table :data="table.freeBookData" border>
                  <el-table-column type="index" width="80" label="序号" />
                  <el-table-column prop="prodName" width="250" label="产品" />
                  <el-table-column width="220" label="产品子项">
                    <template v-slot="scope">
                      <div v-for="(item, index) in scope.row.itemProductItemModels">
                        <el-text>{{ item.prodItemName }}</el-text>
                        <div class="table_line" v-if="index != scope.row.itemProductItemModels.length - 1"></div>
                      </div>
                    </template>
                  </el-table-column>
                  <el-table-column prop="" min-width="250" label="服务有效期">
                    <template v-slot="scope">
                      <div>{{ scope.row.startTime }}</div>
                      <div>{{ scope.row.endTime }}</div>
                    </template>
                  </el-table-column>
                  <el-table-column min-width="220" label="抵扣模式">
                    <template v-slot="scope">
                      <el-text>记账抵扣</el-text>
                    </template>
                  </el-table-column>
                  <el-table-column prop="rechargeAmount" min-width="250" label="免费充值抵扣量" />
                  <el-table-column min-width="150" label="计量单位">
                    <template v-slot="scope">
                      <el-text>{{ deductionUnitData[scope.row.deductionUnit] }}</el-text>
                    </template>
                  </el-table-column>
                  <el-table-column label="操作" width="120" fixed="right">
                    <template #default="scope">
                      <el-button type="text" size="small" @click="productEdit('freeBookData', scope.$index)">编辑</el-button>
                      <el-button type="text" size="small" @click="productDel('freeBookData', scope.$index)">删除</el-button>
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
    <el-dialog v-model="addDialogVisible" :title="`${isProductEdit ? '编辑' : '添加'}产品`" width="750px" @close="productCancel">
      <el-form :model="productForm" ref="productFormRef" :rules="productRules" class="order-form">
        <el-form-item prop="deductionAttribute" label="选择抵扣模式" label-width="230px">
          <el-select v-model="productForm.deductionAttribute" style="width: 100%" @change="changeDeduction" placeholder="请选择">
            <el-option :value="3" label="记账抵扣"></el-option>
            <!-- <el-option :value="1" label="资源包抵扣"></el-option>
            <el-option :value="2" label="资金抵扣"></el-option> -->
          </el-select>
        </el-form-item>
        <el-form-item label="选择产品" prop="productData" label-width="230px">
          <el-select-v2
            v-model="productForm.productData"
            @change="changeProduct"
            value-key="id"
            placeholder="请选择"
            :disabled="!productForm.deductionAttribute || productForm.id != ''"
            filterable
            style="width: 100%"
            :options="productBirList.map(item => ({
              value: item,
              label: item.name
            }))"
          />
        </el-form-item>
        <el-form-item prop="startTime" :label="formData.needAdd == 2 || isFree ? '服务开始时间' : '服务激活时间'" label-width="230px">
          <el-date-picker v-model="productForm.startTime" type="date" value-format="YYYY-MM-DD" @change="checkStartTime" :default-time="checkData.startTime" />
        </el-form-item>
        <el-form-item prop="endTime" label="服务到期时间" label-width="230px">
          <el-date-picker v-model="productForm.endTime" type="date" value-format="YYYY-MM-DD" @change="checkEndTime" :default-time="checkData.endTime" />
        </el-form-item>
        <el-form-item label="免费充值抵扣量" prop="rechargeAmount" label-width="230px" v-if="isFree">
          <el-input-number
            v-model="productForm.rechargeAmount"
            placeholder="请输入免费充值抵扣量"
            :controls="false"
            :min="0"
            :max="99999999"
            style="width: 100%"
          />
        </el-form-item>
        <el-form-item label="计量单位" prop="" label-width="230px" v-if="isFree">
          <el-text>{{ productForm.itemProductItemModels[0]?.unit }}</el-text>
        </el-form-item>
        <el-form-item label="首轮预充值金额(含税)" prop="rechargeAmount" label-width="230px" v-if="isPay && formData.needAdd != 2">
          <el-input-number
            v-model="productForm.rechargeAmount"
            :precision="4"
            placeholder="请输入充值金额"
            :controls="false"
            :min="0"
            :max="99999999.99"
            style="width: 100%"
          />
        </el-form-item>
        <el-form-item label="当前产品信用欠费（元）" label-width="230px" v-if="isPay && checkData.isNeedReBack">
          <el-text>{{ checkData.needReBackAmount }}</el-text>
        </el-form-item>
        <el-form-item label="" label-width="230px" style="margin: -10px 0 0" v-if="isPay && formData.needAdd != 2">
          <el-text class="mx-1 red-text s">注：① 填写的预充值金额为含税价格</el-text>
          <el-text class="mx-1 red-text s" style="margin-left: 25px">
            ② 当您充值并确认收款后，系统会首先扣除该客户当前的信用时长欠费，然后将剩余的金额充值到客户的资金池中</el-text
          >
        </el-form-item>
        <el-form-item label="" label-width="230px" v-if="isPay">
          <template #label><el-text style="font-weight: bold; text-decoration: underline">产品功能</el-text></template></el-form-item
        >
        <template v-for="item in productForm.itemProductItemModels" v-if="isPay && productForm.itemProductItemModels.length">
          <el-form-item prop="keepingItemId" :label="`【${item.prodItemName}】抵扣税前单价（元）`" label-width="230px" v-if="item.bookKeepingType == 1">
            <el-select v-model="item.keepingItemId" value-key="id" placeholder="请选择起始梯价" filterable style="width: 100%" v-if="formData.needAdd != 2">
              <template v-for="items in item.items" :key="items.itemId">
                <el-option :label="`${items.unitPrice}[0-${items.quantity}]`" :value="items.itemId" v-if="items.quantity <= item.grade" />
              </template>
            </el-select>
            <el-text v-if="formData.needAdd == 2">{{ item.items[0].unitPrice }}[0-{{ item.items[0].quantity }}]</el-text>
          </el-form-item>
          <el-form-item label="梯度重置节点" prop="" label-width="230px" v-if="item.bookKeepingType == 1">
            <el-table :data="table.nodeData" border>
              <el-table-column type="index" width="80" label="序号" />
              <el-table-column prop="times" width="240" label="梯度重置日期" />
            </el-table>
          </el-form-item>
          <el-form-item :label="`【${item.prodItemName}】抵扣税前单价（元）`" prop="unitPrice" label-width="230px" v-if="item.bookKeepingType == 2">
            <el-input-number
              v-model="item.unitPrice"
              :precision="4"
              placeholder="请输入充值金额"
              :controls="false"
              :min="0.0001"
              :max="99999999.99"
              style="width: 100%"
              v-if="formData.needAdd != 2"
            />
            <el-text v-if="formData.needAdd == 2">{{ item.unitPrice }}</el-text>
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
import { OrderGet, OrderSave, GetCustomerBirList, GetCustomerBriList, Replenish, ChargeCheck, GetDownList, GetContractDetail } from '@/api/customer'
import { getProductBirList } from '@/api/order/product'
import { GetBasicData } from '@/api/applys'

const route = useRoute()
const router = useRouter()
const isPay = route.query.d === 'pay' // 付费充值下单
const isAdditional = route.query.d === 'additional' // 付费充值下单-无合同补录
const isFree = route.query.d === 'free' //免费订单下单

const contractNoList = ref([])
const partyFirstOptions = reactive([])
const partySecondOptions = reactive([])
const active = ref(0)
const addDialogVisible = ref(false)
const isProductEdit = ref(false)
const productEditIndex = ref(0)
const btDisable = ref(false)
const submitLoading = ref(false)
const stagingLoading = ref(false)

const defaultTimeRange = ref([new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 2, 1, 23, 59, 59)])
const defaultEndTime = ref(new Date())
const defaultStartTime = ref(new Date())
const deductionUnitData = {
  1: '条',
  2: '点',
  3: 'token',
  4: '单',
}
const bookKeepingData = {
  1: '梯度记账',
  2: '跟随订单定价',
}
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
  customerId: '',
  customerName: '',
  rejectReason: '',
  signType: '', // 1-双签 2-无合同
  needAdd: '',
  remark: '',
  noContractDesc: '',
  contractList: [],
  orderItemRequestList: [],
  otherReason: '',
  otherReasonId: '',
  jdConfirmList: [{}],
  tempStorage: 1, //1:提交 2:保存草稿/暂存
  orderType: isFree ? 2 : 1,
  id: '',
  fileList: [],
  signTypeChange: false,
})
const checkData: any = reactive({})
const productBirList = ref([])
const cmList = ref([])
const cmData = ref('')
const otherReasonList = reactive([])
const table = reactive({
  payBookData: [], //付费产品--记账抵扣
  freeBookData: [], //免费产品--记账抵扣
  deleteData: [],
  nodeData: [],
})

const editProductProdId = ref('')
const editTableType = ref('')
const productFormRef = ref()
const productForm = reactive({
  approveEdit: false,
  customerId: '',
  customerName: '',
  deductionAttribute: '',
  endTime: '',
  id: '',
  isDelete: '',
  itemProductItemModels: [],
  pmsOrderId: '',
  prodCode: '',
  prodId: '',
  prodName: '',
  rechargeAmount: '',
  startTime: '',
  productData: '',
  deductionUnit: '',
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
  customerId: [{ required: true, trigger: 'change', message: '请选择客户' }],
  orderItemRequestList: [{ required: true, trigger: 'blur', message: '请添加产品' }],
})

const productRules = reactive({
  deductionAttribute: [{ required: true, trigger: 'blur', message: '请选择抵扣模式' }],
  productData: [{ required: true, trigger: 'blur', message: '请选择产品' }],
  startTime: [{ required: true, trigger: 'change', message: isFree || formData.needAdd == 2 ? '请选择服务开始日期' : '请选择服务激活日期' }],
  endTime: [{ required: true, trigger: 'change', message: '请选择服务到期时间' }],
  rechargeAmount: [{ required: true, trigger: 'blur', message: isPay ? '请填写充值金额' : '请填写充值抵扣量' }],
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
const handleRemoveFiles = (index) => {
  const uploadFile = formData.fileList[index]
  const i = formData.fileList.findIndex((item) => item.uid === uploadFile.uid)
  if (i > -1) {
    formData.fileList.splice(i, 1)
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
      fileName: `${fileName}.${fileType}`,
      url: fullPath,
      uid,
    })
  }
}
const handleSuccessFiles = async (options) => {
  const {
    file: { uid },
  } = options
  const res = await uploadFile(options)
  if (res.code === 1) {
    const { fileName, fileType, fullPath } = res
    formData.fileList.push({
      name: `${fileName}.${fileType}`,
      fileName: `${fileName}.${fileType}`,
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
  formData.needAdd = ''
  bookDataClear()
}

const bookDataClear = () => {
  table.payBookData = []
  table.deleteData = []
  ElMessage.warning('切换后，原先编辑数据将清空需重新录入')
  if (route.query.id) {
    formData.signTypeChange = true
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

const checkKeepingItemId = () => {
  let value = false
  if (formData.needAdd != 2 && isPay) {
    productForm.itemProductItemModels.forEach((ele) => {
      if (!ele.keepingItemId && ele.bookKeepingType == 1) {
        value = true
      }
    })
  }
  return value
}
const checkUnitPrice = () => {
  let value = false
  if (formData.needAdd != 2 && isPay) {
    productForm.itemProductItemModels.forEach((ele) => {
      if (!ele.unitPrice && ele.bookKeepingType == 2) {
        value = true
      }
    })
  }
  return value
}

const productAdd = async (productFormRef: any) => {
  await productFormRef.validate((valid: boolean, fields: any) => {
    if (valid) {
      if (checkKeepingItemId()) {
        ElMessage.error('请选择起始梯价')
        return
      }
      if (checkUnitPrice()) {
        ElMessage.error('请输入充值金额')
        return
      }
      let data = isPay ? 'payBookData' : 'freeBookData'
      let isSame = false
      // Object.keys(table).forEach((key) => {
      table[data].forEach((ele) => {
        if (productForm.prodId == ele.prodId) {
          isSame = isProductEdit.value ? (editProductProdId.value != ele.prodId ? true : false) : true
        }
      })
      // })
      if (isSame) {
        ElMessage.error('不能选则重复产品，请重新选择')
        productForm.prodCode = ''
        productForm.prodId = ''
        productForm.prodName = ''
        productForm.productData = ''
        productForm.startTime = ''
        productForm.endTime = ''
        productForm.rechargeAmount = ''
        productForm.itemProductItemModels = []
        productForm.deductionUnit = ''
        return
      }
      productForm.itemProductItemModels.forEach((element) => {
        if (element.bookKeepingType == 1 && isPay) {
          let findItem = element.items.find((f) => f.itemId == element.keepingItemId)
          element.bookKeepingTypeStr = `${findItem?.unitPrice}[0-${findItem?.quantity}]`
        }
      })
      productForm.approveEdit = isProductEdit.value
      isProductEdit.value ? Object.assign(table[data][productEditIndex.value], productForm) : table[data].push(JSON.parse(JSON.stringify(productForm)))
      addDialogVisible.value = false
    } else {
      console.log('error submit!', fields)
    }
  })
}
const productCancel = () => {
  Object.assign(productForm, {
    id: '',
    customerId: formData.customerId,
    customerName: formData.customerName,
    pmsOrderId: '',
    prodCode: '',
    prodId: '',
    prodName: '',
    startTime: '',
    approveEdit: false,
    endTime: '',
    productData: '',
    deductionAttribute: '',
    rechargeAmount: '',
    isDelete: '',
    deductionUnit: '',
    itemProductItemModels: [],
  })
  table.nodeData = []
  addDialogVisible.value = false
}

const productEdit = (type: string, index: number) => {
  productEditIndex.value = index
  Object.assign(productForm, table[type][index])
  editProductProdId.value = productForm.prodId
  editTableType.value = type
  isProductEdit.value = true
  addDialogVisible.value = true
  btDisable.value = false
  check(productForm.prodId)
  initNodeTime()
}

const productDel = (type: string, index: number) => {
  if (table[type][index].id) {
    table[type][index].isDelete = 1
    table[type][index].approveEdit = true
    table.deleteData.push(JSON.parse(JSON.stringify(table[type][index])))
  }
  table[type].splice(index, 1)
}

const submit = async (ruleFormRef: any) => {
  if (!isRuleForm.value) {
    ElMessage.error('请补全必填信息！')
    return
  }
  submitLoading.value = true
  formData.orderItemRequestList = []
  if (isPay) {
    initOrderItemRequestList('payBookData')
  }
  if (isFree) {
    initOrderItemRequestList('freeBookData')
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
  formData.orderItemRequestList = []
  if (isPay) {
    initOrderItemRequestList('payBookData')
  }
  if (isFree) {
    initOrderItemRequestList('freeBookData')
  }
  if (table.deleteData.length > 0) {
    initOrderItemRequestList('deleteData')
  }
  chargeOrderSave(2)
}

const initOrderItemRequestList = (type: string) => {
  table[type].forEach((ele) => {
    let data = JSON.parse(JSON.stringify(ele))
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

const customerChange = (val) => {
  if (val.split('|')[0] != formData.customerId) {
    table.payBookData = []
    table.freeBookData = []
    if (route.query.id) {
      formData.signTypeChange = true
    }
  }
  formData.customerId = val.split('|')[0]
  formData.customerName = val.split('|')[1]
  productForm.customerId = val.split('|')[0]
  productForm.customerName = val.split('|')[1]
}

const handleAddProduct = () => {
  if (!formData.customerId) {
    ElMessage.error('请先选择客户')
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
    productForm.itemProductItemModels = []
    v.itemList.forEach((ele) => {
      productForm.deductionUnit = ele.deductionUnit
      productForm.itemProductItemModels.push({
        keepingItemId: '',
        unit: ele.unit,
        prodId: v.id,
        deductionUnit: ele.deductionUnit,
        prodItemId: ele.id,
        prodItemName: ele.prodItemName,
        unitPrice: '',
      })
    })
    check(productForm.prodId)
  }
}

const check = async (prodId: any) => {
  const res: any = await ChargeCheck({
    customerId: formData.customerId,
    prodId: prodId,
    isNoContact: formData.needAdd == 2,
  })
  if (res.d.bizCode === 1) {
    if (formData.needAdd == 2 && !res.d.data.canUse) {
      ElMessage.error('该产品没有合同是审批通过状态的付费订单，无法使用')
      productForm.productData = ''
      return
    }
    Object.assign(checkData, res.d.data)
    checkData.items.forEach((element) => {
      productForm.itemProductItemModels.forEach((ele) => {
        if (element.prodItemId == ele.prodItemId) {
          ele.unitPrice = formData.needAdd == 2 ? element.unitPrice : ele.unitPrice
          ele.bookKeepingType = element.bookKeepingType
          ele.grade = element.grade
          ele.items = element.items
          ele.keepingItemId = element.bookKeepingType == 1 && formData.needAdd == 2 ? element.items[0].itemId : ele.keepingItemId
        }
      })
    })
    btDisable.value = false
  }
}

const checkStartTime = (val) => {
  let beginTime = new Date(checkData.beginTime)
  let time = new Date(val)
  if (time.getTime() <= beginTime.getTime() && formData.needAdd != 2 && !isFree) {
    ElMessage.error('开始时间不能早于等于' + checkData.beginTime)
    productForm.startTime = ''
    return
  }
  if (productForm.endTime) {
    let startTime = new Date(val)
    let endTime = new Date(productForm.endTime)
    if (endTime.getTime() <= startTime.getTime()) {
      ElMessage.error(`服务${formData.needAdd == 2 || isFree ? '开始' : '激活'}开始日期不能晚于等于服务到期时间`)
      productForm.endTime = ''
      return
    }
  }
  productForm.startTime += ' 00:00:00'
  initNodeTime()
}
const checkEndTime = (val) => {
  if (productForm.startTime) {
    let startTime = new Date(productForm.startTime)
    let endTime = new Date(val)
    if (endTime.getTime() <= startTime.getTime()) {
      ElMessage.error(`服务到期时间不能早于等于服务${formData.needAdd == 2 || isFree ? '开始' : '激活'}开始日期`)
      productForm.endTime = ''
      return
    }
  }
  productForm.endTime += ' 23:59:59'
  initNodeTime()
}

const initNodeTime = () => {
  if (isFree) {
    return
  }
  table.nodeData = []
  if (productForm.startTime && productForm.endTime) {
    let startTime = new Date(productForm.startTime)
    let endTime = new Date(productForm.endTime)
    while (startTime.getTime() < endTime.getTime()) {
      if (formData.needAdd != 2) {
        startTime.setFullYear(startTime.getFullYear() + 1)
        // 处理闰年的2月29号问题
        if (new Date(productForm.startTime).getMonth() === 1 && new Date(productForm.startTime).getDate() === 29) {
          // 如果今天是2月29号，检查明年是否是闰年
          let nextYearIsLeap = (startTime.getFullYear() % 4 === 0 && startTime.getFullYear() % 100 !== 0) || startTime.getFullYear() % 400 === 0
          if (!nextYearIsLeap) {
            // 如果明年不是闰年，将日期设置为2月28号
            startTime.setMonth(1) // 设置为2月
            startTime.setDate(28) // 设置为28号
          }
        }
      }
      if (formData.needAdd == 2) {
        startTime.setMonth(startTime.getMonth() + 1)
        if (startTime.getDate() !== new Date(productForm.startTime).getDate()) {
          if (startTime.getDate() == 1 || startTime.getDate() == 2 || startTime.getDate() == 3) {
            startTime.setDate(0)
          }
          if (isBigMonth(startTime)) {
            startTime.setDate(new Date(productForm.startTime).getDate())
          }
        }
      }
      if (startTime.getTime() < endTime.getTime()) {
        let time = new Date(startTime.getTime())
        time.setDate(time.getDate() - 1)
        table.nodeData.push({ times: timestampToDate(time.getTime()) })
      }
    }
    table.nodeData.push({ times: productForm.endTime })
  }
}
const isBigMonth = (date: any) => {
  let month = date.getMonth()
  // 判断是否是大月
  return month === 0 || month === 2 || month === 4 || month === 6 || month === 7 || month === 9 || month === 11
}

const timestampToDate = (timestamp) => {
  const date = new Date(timestamp)
  const year = date.getFullYear()
  const month = (date.getMonth() + 1).toString().padStart(2, '0')
  const day = date.getDate().toString().padStart(2, '0')
  return `${year}-${month}-${day} 23:59:59`
}

// 获取商场数据
const getCustomerData = async () => {
  const res: any = await GetCustomerBirList({})
  if (res.d.bizCode === 1) {
    let result = res.d.data || []
    result.forEach((item) => {
      cmList.value.push({
        value: `${item.id}|${item.customerName}`,
        label: `[${item.id}]${item.customerName}`,
      })
    })
  }
}
const getBriList = async () => {
  const res: any = await GetCustomerBriList({})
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
  let code = 45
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
  const res: any = await GetDownList({})
  if (res.m === 1 && res.d) {
    contractNoList.value = (res.d?.data || []).map((f) => ({
      ...f,
      value: `${f.contractNo}_${f.id}`,
      label: f.contractNo,
    }))
  }
}
const changeDeduction = () => {
  productForm.productData = ''
  productForm.itemProductItemModels = []
}
// 获取产品下拉列表
const getProductBirData = async () => {
  let data = {
    pricingModel: 2,
    isSearchItem: 1,
    deductionAttribute: 3,
  }
  const res: any = await getProductBirList(data)
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    productBirList.value = []
    result.forEach((element) => {
      element.itemList?.forEach((ele) => {
        switch (ele.deductionUnit) {
          case 1:
            ele.unit = '条'
            break
          case 2:
            ele.unit = '点'
            break
          case 3:
            ele.unit = 'token'
            break
          case 4:
            ele.unit = '单'
            break
        }
      })

      productBirList.value.push({
        id: element.id,
        name: `[${element.id}]${element.prodName}`,
        prodCode: element.prodCode,
        prodName: element.prodName,
        itemList: element.itemList,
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
      } else {
        constract.fileList = []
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
  const res: any = await OrderGet({ id })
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
            fileList: ele.fileList || [],
            cdisabled: true,
            id: ele.id,
          })
        })
      }
      let orderItemRequestList = []
      if (_data.orderItemList) {
        _data.orderItemList.forEach((ele) => {
          let productData = {}
          if (ele.prodId) {
            productData.id = ele.prodId
            productData.prodName = ele.prodName
            productData.prodCode = ele.prodCode
            productData.name = `[${ele.prodId}]${ele.prodName}`
          }
          // 修正数据分类逻辑：补录模式也应该归类为付费产品
          let data = (isPay || isAdditional) ? 'payBookData' : 'freeBookData'
          let unit
          let itemProductItemModels = []
          switch (ele.deductionUnit) {
            case 1:
              unit = '条'
              break
            case 2:
              unit = '点'
              break
            case 3:
              unit = 'token'
              break
            case 4:
              unit = '单'
              break
          }
          if (ele.itemProductDTOS) {
            itemProductItemModels = ele.itemProductDTOS.map((m) => ({
              keepingItemId: m.keepingItemId,
              bookKeepingType: m.bookKeepingType,
              chargeCount: m.chargeCount,
              endTime: m.endTime,
              startTime: m.startTime,
              prodItemId: m.prodItemId,
              prodItemName: m.prodItemName,
              unitPrice: m.unitPrice,
              items: m.items,
              grade: m.grade,
              rechargeAmount: ele.rechargeAmount,
              unit,
            }))
            itemProductItemModels.forEach((element) => {
              if (element.bookKeepingType == 1 &&( isPay || isAdditional) ) {
                let findItem = element.items.find((f) => f.itemId == element.keepingItemId)
                element.bookKeepingTypeStr = `${findItem?.unitPrice}[0-${findItem?.quantity}]`
              }
            })
          }
          table[data].push({
              id: ele.id,
              customerId: ele.customerId,
              customerName: ele.customerName,
              pmsOrderId: ele.pmsOrderId,
              prodCode: ele.prodCode,
              prodId: ele.prodId,
              prodName: ele.prodName,
              startTime: ele.startTime,
              unitPrice: ele.unitPrice,
              approveEdit: ele.approveEdit,
              endTime: ele.endTime,
              deductionAttribute: ele.deductionAttribute,
              deductionUnit: ele.deductionUnit,
              rechargeAmount: ele.rechargeAmount,
              itemProductItemModels,
              productData,
            })
        })
      }
      if (_data.customerId && _data.customerName) {
        cmData.value = `${_data.customerId}|${_data.customerName}`
      }
      Object.assign(formData, {
        id: _data.id,
        needAdd: _data.needAdd,
        customerId: _data.customerId,
        customerName: _data.customerName,
        rejectReason: _data.rejectReason,
        otherReasonId: _data.otherReasonId,
        otherReason: _data.otherReason,
        signType: _data.signType == 0 ? '' : _data.signType, // 1-双签 2-无合同
        remark: _data.remark,
        preSignTime: _data.preSignTime,
        noContractDesc: _data.noContractDesc,
        contractList,
        orderItemRequestList,
        jdConfirmList: _data.pmsJDConfirmList.length ? _data.pmsJDConfirmList : [{}],
        tempStorage: 1, //1:提交 2:保存草稿/暂存
        orderType: _data.orderType,
        fileList: _data.fileList || [],
      })
      productForm.customerId = _data.customerId
      productForm.customerName = _data.customerName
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
  _data.contractList.forEach((element, index) => {
    element.partyFirstList.forEach((ele, idx) => {
      if (!ele.hasOwnProperty('companyName')) {
        _data.contractList[index].partyFirstList[idx] = {
          id: '',
          companyName: ele,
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
      tempStorage,
    }
  }
  const res: any = isAdditional ? await Replenish(replenishData) : await OrderSave(_data)
  if (res.m === 1 && res.d.bizCode === 1) {
    ElMessage.success(res.d.msg)
    router.push({
      path: '/a/pms2/customer/order/manage',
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
  getCustomerData()
  chargeOrderGet()
  getReasonData()
  getProductBirData()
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
  &.nowrap {
    white-space: nowrap;
  }
  &.s {
    font-size: 12px;
  }
}
.table_lay {
  padding: 0 55px;
  margin-bottom: 30px;
}
.table_line {
  width: 150%;
  height: 1px;
  background: #ebeef5;
  margin: 10px 0 10px -20px;
}
</style>
