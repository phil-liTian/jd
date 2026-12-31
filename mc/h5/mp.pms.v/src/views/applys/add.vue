<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="center-box" v-if="!isAdditional">
          <el-steps :active="active" align-center finish-status="success">
            <el-step title="录入签约信息" />
            <el-step title="勾选产品" />
          </el-steps>
        </div>
        <template v-if="active === 0">
          <div class="title-line" v-if="!isAdditional">录入签约信息</div>
          <div class="el-alert el-alert--error is-light err-tip" v-if="formData.rejectReason">
            <el-icon :size="16">
              <CircleCloseFilled />
            </el-icon>
            <div class="el-alert__content">驳回原因：{{ formData.rejectReason }}</div>
          </div>
          <el-form :model="formData" ref="ruleFormRef" :rules="rules" label-width="156px" :inline="false" size="large" class="order-form">
            <el-form-item label="选择签约方式" prop="signType" class="tip-con_" v-if="!isAdditional">
              <!-- <el-popover placement="top" :width="200" trigger="hover" effect="dark" content="签约方式分为双签和无合同两种；双签订单必须上传合同；">
                <template #reference>
                  <el-icon :size="14" color="#C0C4CC" class="tip-i">
                    <Warning />
                  </el-icon>
                </template>
              </el-popover> -->

              <el-select v-model="formData.signType" placeholder="请选择签约方式" :disabled="isRenewal || disabledSignType || isAddOnly">
                <el-option v-for="(item, index) in signTypeOptions" :label="item.label" :value="item.value" @change="changeSignType" :key="index" />
              </el-select>
            </el-form-item>
            <template v-if="formData.signType === 1 || isAdditional">
              <el-form-item :label="isRenewal ? '计划维保周期' : '订单期望周期'" prop="week" class="tip-con_">
                <!-- <el-popover placement="top" :width="200" trigger="hover" effect="dark" content="订单周期">
                  <template #reference>
                    <el-icon :size="14" color="#C0C4CC" class="tip-i">
                      <Warning />
                    </el-icon>
                  </template>
                </el-popover> -->

                <el-date-picker
                  v-model="formData.week"
                  type="daterange"
                  range-separator="-"
                  start-placeholder="开始时间"
                  end-placeholder="结束时间"
                  value-format="YYYY-MM-DD HH:mm:ss"
                  :default-time="defaultTimeRange"
                />
              </el-form-item>
              <el-form-item :label="isRenewal ? '实际签约时间' : '系统归档时间'" prop="signTime">
                <el-date-picker v-model="formData.signTime" type="datetime" placeholder="请选择时间" value-format="YYYY-MM-DD HH:mm:ss" />
              </el-form-item>
              <el-form-item label="选择合同类型" prop="" v-if="disabledSignType">
                <el-select v-model="formData.contractType" placeholder="请选择合同类型" @change="changeContractType" :disabled="disabledSignType">
                  <el-option v-for="(item, index) in contractTypeOptions" :label="item.label" :value="item.value" :key="index" />
                </el-select>
              </el-form-item>
              <el-form-item label="选择合同类型" prop="contractType" v-else>
                <el-select v-model="formData.contractType" placeholder="请选择合同类型" @change="changeContractType" :disabled="isAdditional">
                  <el-option v-for="(item, index) in contractTypeOptions" :label="item.label" :value="item.value" :key="index" />
                </el-select>
              </el-form-item>
              <template v-if="formData.contractType === 1">
                <el-form-item label="选择集团" prop="groupids">
                  <el-select-v2 v-model="formData.groupids" :disabled="isAdditional" multiple placeholder="请选择集团" filterable :options="groupidsOptions">
                  </el-select-v2>
                </el-form-item>
              </template>
              <template v-if="formData.contractType === 2">
                <el-form-item label="是否关联集团合同订单" prop="isorderRelate">
                  <el-switch v-model="formData.isorderRelate" :inactive-value="0" :active-value="1" :disabled="disabledSignType || isAdditional" />
                </el-form-item>
                <el-form-item label="选择集团合同订单号" prop="orderNo" v-if="formData.isorderRelate === 1">
                  <div class="inner_content">
                    <el-select
                      v-model="formData.orderNo"
                      placeholder="请选择集团合同订单号"
                      @change="handleChangeOrderNo"
                      filterable
                      :disabled="disabledSignType || isAdditional"
                    >
                      <el-option v-for="item in orderNoOptions" :key="item.id" :label="item.orderNo" :value="item.id" />
                    </el-select>
                    <template v-if="!reRenderGroupContract">
                      <div class="row_list" v-for="(item, index) in groupContractOrders" :key="index">
                        <div class="row_list_item">
                          <p>集团合同名称：{{ item.contractName }}</p>
                        </div>
                        <div class="row_list_item">
                          <p>甲方合同主体：{{ item.partyFirstList?.length ? item.partyFirstList.map((m) => m.name).join(';') : '暂无' }}</p>
                        </div>
                        <div class="row_list_item">
                          <p>乙方合同主体：{{ item.partySecondName }}</p>
                        </div>
                        <div class="row_list_item" style="width: 50%">
                          <p>订单期望周期：{{ item.contractStart + '-' + item.contractEnd }}</p>
                        </div>
                      </div>
                      <div class="row_list" v-show="groupContractProducts.length">
                        <div class="row_list_item">
                          <p>合同包含产品：{{ groupContractProducts.map((m) => m.prodName).join(',') }}</p>
                        </div>
                      </div>
                    </template>
                  </div>
                </el-form-item>
              </template>
              <el-form-item label="备注" prop="remark">
                <el-input v-model="formData.remark" placeholder="请输入备注" clearable maxlength="50" show-word-limit></el-input>
              </el-form-item>
              <el-form-item label="合同" prop="contractList">
                <el-button type="primary" plain @click="handleAddContract">添加合同</el-button>
              </el-form-item>
              <div class="c_box" v-if="formData.contractList.length">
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
                      label="甲方合同主体"
                      :prop="`contractList.${index}.partyFirstList`"
                      label-width="117px"
                      :rules="{ required: true, trigger: 'change', message: '请选择甲方合同主体' }"
                    >
                      <el-select v-model="contract.partyFirstList" placeholder="请选择" multiple filterable allow-create :disabled="contract.cdisabled">
                        <el-option v-for="item in partyFirstOptions" :key="item.id" :label="item.name" :value="`${item.id}_${item.name}`" />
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
            </template>
            <template v-else>
              <el-form-item label="选择开通对象" prop="" v-if="disabledSignType">
                <el-select v-model="formData.contractType" placeholder="请选择开通对象" @change="changeContractType" :disabled="disabledSignType">
                  <el-option v-for="(item, index) in contractTypeOptions" :label="item.label" :value="item.value" :key="index" />
                </el-select>
              </el-form-item>
              <el-form-item label="选择开通对象" prop="contractType" v-else :rules="{ required: true, trigger: 'change', message: '请选择开通对象' }">
                <el-select v-model="formData.contractType" placeholder="请选择开通对象" @change="changeContractType" :disabled="isAdditional || isAddOnly">
                  <el-option v-for="(item, index) in contractTypeOptions" :label="item.label" :value="item.value" :key="index" />
                </el-select>
              </el-form-item>
              <template v-if="formData.contractType === 1">
                <el-form-item label="选择集团" prop="groupids">
                  <el-select-v2 v-model="formData.groupids" multiple placeholder="请选择集团" filterable :options="groupidsOptions" :disabled="isAddOnly">
                  </el-select-v2>
                </el-form-item>
              </template>
              <template v-if="formData.contractType === 2 && isAdditional">
                <el-form-item label="是否关联集团合同订单" prop="isorderRelate">
                  <el-switch v-model="formData.isorderRelate" :inactive-value="0" :active-value="1" :disabled="disabledSignType" />
                </el-form-item>
                <el-form-item label="选择集团合同订单号" prop="orderNo" v-if="formData.isorderRelate === 1">
                  <div class="inner_content">
                    <el-select
                      v-model="formData.orderNo"
                      placeholder="请选择集团合同订单号"
                      @change="handleChangeOrderNo"
                      filterable
                      :disabled="disabledSignType"
                    >
                      <el-option v-for="item in orderNoOptions" :key="item.id" :label="item.orderNo" :value="item.id" />
                    </el-select>
                    <template v-if="!reRenderGroupContract">
                      <div class="row_list" v-for="(item, index) in groupContractOrders" :key="index">
                        <div class="row_list_item">
                          <p>集团合同名称：{{ item.contractName }}</p>
                        </div>
                        <div class="row_list_item">
                          <p>甲方合同主体：{{ item.partyFirstName }}</p>
                        </div>
                        <div class="row_list_item">
                          <p>乙方合同主体：{{ item.partySecondName }}</p>
                        </div>
                        <div class="row_list_item" style="width: 50%">
                          <p>合同有效期：{{ item.contractStart + '-' + item.contractEnd }}</p>
                        </div>
                      </div>
                      <div class="row_list" v-show="groupContractProducts.length">
                        <div class="row_list_item">
                          <p>合同包含产品：{{ groupContractProducts.map((m) => m.prodName).join(',') }}</p>
                        </div>
                      </div>
                    </template>
                  </div>
                </el-form-item>
              </template>
              <el-form-item label="填写无合同开通说明" prop="noContractDesc">
                <div class="inner_content">
                  <el-input
                    v-model="formData.noContractDesc"
                    type="textarea"
                    :rows="4"
                    placeholder="请输入无合同开通说明"
                    clearable
                    :disabled="isAddOnly"
                    maxlength="150"
                    show-word-limit
                  ></el-input>
                  <div class="row_list">
                    <div class="row_list_tip red_tip">
                      无合同开通审批通过后，项目经理开通确认后客户即可使用产品，有效期为三个月，三个月内若未完成上线确认签约，则功能停用。
                    </div>
                  </div>
                </div>
              </el-form-item>
            </template>
            <el-form-item label="" v-if="isAdditional">
              <el-button type="primary" @click="checkOrder(ruleFormRef)" :loading="loadingReplenish" v-if="checkPermission('PmsOrderReplenish')"
                >提交补录</el-button
              >
              <el-button @click="saveHandle(2, ruleFormRef)" :loading="loadingSave" v-if="checkPermission('PmsOrderReplenish')" :disabled="isLimit"
                >暂存</el-button
              >
              <el-button @click="router.go(-1)">关闭</el-button>
            </el-form-item>
            <el-form-item label="" v-else-if="isRenewal">
              <el-button type="primary" @click="next(ruleFormRef)">下一步</el-button>
              <el-button @click="saveHandle(2, ruleFormRef)" :loading="loadingSave" v-if="checkPermission('AddMaintOrderManage')" :disabled="isLimit"
                >暂存</el-button
              >
            </el-form-item>
            <el-form-item label="" v-else>
              <el-button type="primary" @click="next(ruleFormRef)">下一步</el-button>
              <el-button @click="saveHandle(2, ruleFormRef)" :loading="loadingSave" v-if="checkPermission('AddFirstOrderManage')" :disabled="isLimit"
                >暂存</el-button
              >
            </el-form-item>
          </el-form>
        </template>
        <template v-else>
          <el-form :model="formData" ref="ruleFormRef" :rules="rules" label-width="156px" :inline="false" size="large" class="order-form">
            <div class="title-line">项目层产品</div>
            <el-form-item label="选择项目" prop="mallList" v-if="formData.contractType !== 1">
              <!-- <el-cascader v-model="formData.mallList" :options="mallListOptions" :props="elcProps" clearable filterable
                placeholder="选择项目" /> -->
              <el-cascader-v2
                :options="mallListOptions"
                v-model="formData.mallList"
                clearable
                filterable
                :disabled="isAddOnly"
                :props="elcProps"
                placeholder="选择项目"
              >
              </el-cascader-v2>
            </el-form-item>
            <el-form-item label="选择产品" prop="mallProdList" class="full_el_item">
              <div class="inner_content" v-for="(product, index) in mallProductList" :key="index">
                <div class="">{{ product.catName }}</div>
                <el-checkbox-group v-model="formData.mallProdList" size="default">
                  <template #default>
                    <div class="cus_check_box" v-for="i in product.children" :key="i.id">
                      <el-checkbox :label="i.id" :disabled="i.disabled">{{ i.prodName }}</el-checkbox>
                      <el-input
                        class="cus_check_box_input"
                        :disabled="i.disabled"
                        v-if="i.customMade === 1"
                        v-model="i.remark"
                        placeholder="请输入定制说明"
                        clearable
                        maxlength="15"
                        show-word-limit
                        size="default"
                      ></el-input>
                    </div>
                  </template>
                </el-checkbox-group>
              </div>
            </el-form-item>
            <div class="title-line">BI项目组产品</div>
            <el-form-item label="选择BI项目组" prop="projectList">
              <el-select-v2 v-model="formData.projectList" multiple placeholder="选择BI项目组" filterable :options="biOptions.biListOptions"> </el-select-v2>
            </el-form-item>
            <el-form-item label="选择产品" prop="projectProdList" class="full_el_item">
              <div class="inner_content" v-for="(product, index) in biProductList" :key="index">
                <div class="">{{ product.catName }}</div>
                <el-checkbox-group v-model="formData.projectProdList" size="default">
                  <template #default>
                    <div class="cus_check_box" v-for="i in product.children" :key="i.id">
                      <el-checkbox :label="i.id" :disabled="i.disabled">{{ i.prodName }}</el-checkbox>
                      <el-input
                        class="cus_check_box_input"
                        :disabled="i.disabled"
                        v-if="i.customMade === 1"
                        v-model="i.remark"
                        placeholder="请输入定制说明"
                        clearable
                        maxlength="15"
                        show-word-limit
                        size="default"
                      ></el-input>
                    </div>
                  </template>
                </el-checkbox-group>
              </div>
            </el-form-item>
            <template v-if="formData.contractType === 1">
              <div class="title-line">集团层产品</div>
              <el-form-item label="选择产品" prop="groupProdList" class="full_el_item">
                <div class="inner_content" v-for="(product, index) in groupProductList" :key="index">
                  <div class="">{{ product.catName }}</div>
                  <el-checkbox-group v-model="formData.groupProdList" size="default">
                    <template #default>
                      <div class="cus_check_box" v-for="i in product.children" :key="i.id">
                        <el-checkbox :label="i.id" :disabled="i.disabled">{{ i.prodName }}</el-checkbox>
                        <el-input
                          class="cus_check_box_input"
                          :disabled="i.disabled"
                          v-if="i.customMade === 1"
                          v-model="i.remark"
                          placeholder="请输入定制说明"
                          clearable
                          maxlength="15"
                          show-word-limit
                          size="default"
                        ></el-input>
                      </div>
                    </template>
                  </el-checkbox-group>
                </div>
              </el-form-item>
            </template>
            <el-form-item label="" v-if="isRenewal">
              <el-button type="primary" @click="checkOrder(ruleFormRef)" :loading="loadingSubmit" v-if="checkPermission('AddMaintOrderManage')">提交</el-button>
              <el-button @click="saveHandle(2, ruleFormRef)" :loading="loadingSave" v-if="checkPermission('AddMaintOrderManage')" :disabled="isLimit"
                >暂存</el-button
              >
              <el-button @click="last">上一步</el-button>
            </el-form-item>
            <el-form-item label="" v-else>
              <el-button type="primary" @click="checkOrder(ruleFormRef)" :loading="loadingSubmit" v-if="checkPermission('AddFirstOrderManage')">提交</el-button>
              <el-button @click="saveHandle(2, ruleFormRef)" :loading="loadingSave" v-if="checkPermission('AddFirstOrderManage')" :disabled="isLimit"
                >暂存</el-button
              >
              <el-button @click="last">上一步</el-button>
            </el-form-item>
          </el-form>
        </template>
      </div>
    </div>
  </div>
  <el-dialog v-model="dialogOrderTableVisible" title="产品开通校验">
    <el-table :data="tableOrderData" max-height="600">
      <el-table-column property="prodName" label="产品" />
      <el-table-column property="mallName" label="项目">
        <template #default="{ row }">
          <span v-if="row.mallId > 0">{{ `[${row.mallId}]${row.mallName}` }}</span>
        </template>
      </el-table-column>
      <el-table-column property="groupName" label="集团" />
      <el-table-column property="projectName" label="BI项目组" />
      <el-table-column property="msg" label="提示" />
    </el-table>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="dialogOrderTableVisible = false">取消</el-button>
        <el-button type="primary" @click="dialogOrderTableVisible = false"> 重新编辑 </el-button>
        <el-button type="primary" :disabled="isFullNoCheck" @click="activate(ruleFormRef)"> 仅开通未校验拦截产品 </el-button>
        <el-button type="primary" @click="downloadInterceptList"> 下载拦截清单 </el-button>
      </span>
    </template>
  </el-dialog>
  <el-dialog v-model="dialogRelationTableVisible" title="产品依赖校验">
    <el-table :data="tableRelationData" max-height="600">
      <el-table-column property="mallName" label="项目">
        <template #default="{ row }">
          <span v-if="row.mallId > 0">{{ `[${row.mallId}]${row.mallName}` }}</span>
        </template>
      </el-table-column>
      <el-table-column property="groupName" label="集团" />
      <el-table-column property="projectName" label="BI项目组" />
      <el-table-column property="prodName" width="120" label="本次开通产品" />
      <el-table-column property="relationName" label="依赖产品" />
    </el-table>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="dialogRelationTableVisible = false">取消</el-button>
        <el-button type="primary" @click="dialogRelationTableVisible = false"> 重新编辑 </el-button>
        <el-button type="primary" :disabled="isFullNoCheck" @click="saveHandle(1, ruleFormRef, true)"> 仍然开通 </el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { useRoute, useRouter } from 'vue-router'
import { reactive, ref, onMounted, nextTick } from 'vue'
import { Upload } from '@element-plus/icons-vue'
import { uploadFile } from '@/utils/index'
import { ElMessage } from 'element-plus'
import {
  GetBriList,
  GetGroupList,
  GetBasicData,
  GetCategory,
  GetSimList,
  GetMallBriList,
  GetProjectBriList,
  GetSimpleList,
  GetByOrderId,
  GetByOrder,
  addOrder,
  GetDetail,
  Update,
  Replenish,
  GetDownList,
  GetContractDetail,
  Exportcheck,
  Apupdate,
  CheckOrder,
} from '@/api/applys'
import elCascaderV2 from '@/components/cascaderV2/index.vue'
import _InfiniteScroll from 'element-plus/es/components/infinite-scroll'

const route = useRoute()
const router = useRouter()
const isAdditional = route.query.d === 'additional' // 补录合同
const isRenewal = route.query.d === 'renewal' // 申请续保
const isLimit = route.query.f === '1'
const isAddOnly = route.query.a === '1' //只能新增不能修改

const active = ref(0)

const signTypeOptions = [
  { label: '双签', value: 1 },
  { label: '无合同', value: 2 },
]

const contractTypeOptions = [
  { label: '集团合同', value: 1 },
  { label: '项目合同', value: 2 },
]

const mallTypeOptions = {
  1: '正式',
  2: '测试',
}

const defaultTimeRange = ref([new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 2, 1, 23, 59, 59)])

let groupidsOptions = reactive([])
const getGroupList = async () => {
  const res: any = await GetGroupList()
  if (res.m === 1 && res.d) {
    res.d.data.forEach((f: any) => {
      f.value = f.id
      f.label = `[${f.id}]${f.name}`
      groupidsOptions.push(f)
    })
  }
}

let orderNoOptions = reactive([])
const getSimpleList = async () => {
  const res: any = await GetSimpleList()
  if (res.m === 1 && res.d) {
    res.d.data.forEach((f: any) => {
      orderNoOptions.push(f)
    })
  }
}

let groupContractOrders = reactive([])
let groupContractProducts = reactive([])
let reRenderGroupContract = ref(false)
const handleChangeOrderNo = async (orderId: any) => {
  if (orderId) {
    formData.orderRelate = orderId
    reRenderGroupContract.value = true
    const res: any = await GetByOrderId({ orderId })
    if (res.m === 1 && res.d) {
      const list = res.d?.data || []
      groupContractOrders.length = 0
      list.forEach((f: any) => {
        groupContractOrders.push(f)
      })
    } else {
      groupContractOrders.length = 0
    }
    const o: any = await GetByOrder({ orderId, pageSize: 999 })
    if (o.m === 1 && o.d) {
      const list = o.d?.data?.data || []
      groupContractProducts.length = 0
      list.forEach((f: any) => {
        groupContractProducts.push(f)
        formData.groupids.push(f.groupId)
      })
    } else {
      groupContractProducts.length = 0
    }
    reRenderGroupContract.value = false
  }
}

let partyFirstOptions = reactive([])
const getBriList = async () => {
  const res: any = await GetBriList()
  if (res.m === 1 && res.d) {
    const list = res.d.data
    list.forEach((f: any) => {
      partyFirstOptions.push(f)
    })
  }
}

let partySecondOptions = reactive([])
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

const elcProps = {
  multiple: true,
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
  cdisabled: false,
  id: '',
}

const ruleFormRef = ref()
const formData: any = reactive({
  rejectReason: '',
  signType: 1,
  contractStart: '',
  contractEnd: '',
  week: [],
  signTime: '',
  contractType: '',
  isorderRelate: 0,
  orderRelate: '',
  remark: '',
  groupids: [],
  orderNo: '',
  noContractDesc: '',
  contractList: [],
  mallList: [],
  mallProdList: [],
  projectList: [],
  projectProdList: [],
  groupList: [],
  groupProdList: [],
  tempStorage: 1,
  orderType: 1,
  id: '',
})
if (isRenewal) {
  formData.orderType = 2
}
const rules = reactive({
  signType: [{ required: true, trigger: 'change', message: '请选择签约方式' }],
  week: [{ required: true, trigger: 'change', message: '请选择订单周期' }],
  contractType: [{ required: true, trigger: 'change', message: '请选择合同类型' }],
  groupids: [{ required: true, trigger: 'change', message: '请选择集团' }],
  noContractDesc: [{ required: true, trigger: 'blur', message: '请填写无合同开通说明' }],
  remark: [{ required: true, trigger: 'blur', message: '请输入备注' }],
})
const dialogOrderTableVisible = ref(false)
const dialogRelationTableVisible = ref(false)
const isFullNoCheck = ref(false)
const tableOrderData = ref([])
const tableRelationData = ref([])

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

const last = () => {
  if (active.value === 1) {
    active.value--
  }
}

let mallProductList = reactive([])
let biProductList = reactive([])
let groupProductList = reactive([])
const choosedProds = ref([])

const setProdList = (category, list, type) => {
  category = JSON.parse(JSON.stringify(category))
  list = JSON.parse(JSON.stringify(list))
  return category
    .map((f: any) => {
      let children = list
        .filter((i) => i.categoryId === f.id && i.prodLabel === type)
        .map((m) => {
          const obj = JSON.parse(JSON.stringify(m))
          obj.checked = false
          obj.remark = ''
          return obj
        })
      f.children = children
      return f
    })
    .filter((f: any) => f.children.length)
}
const getCategoryList = async () => {
  const res: any = await GetCategory()
  let category = []
  if (res.m === 1 && res.d) {
    const d = res.d?.data || []
    category = d.sort((a: any, b: any) => a.ranks - b.ranks)
  }
  let prodIdList: any = []
  if (formData.contractType === 2 && formData.isorderRelate === 1) {
    prodIdList = groupContractProducts.map((m: any) => m.id)
  }
  const sim: any = await GetSimList({ prodIdList, pricingModelList: [1, 3, 4] })
  if (sim.m === 1 && sim.d) {
    const list = sim.d?.data || []
    const _mallProductList = setProdList(category, list, 1)
    const _groupProductList = setProdList(category, list, 2)
    const _biProductList = setProdList(category, list, 3)
    mallProductList.length = 0
    groupProductList.length = 0
    biProductList.length = 0
    _mallProductList.forEach((f: any) => {
      mallProductList.push(f)
    })
    _groupProductList.forEach((f: any) => {
      groupProductList.push(f)
    })
    _biProductList.forEach((f: any) => {
      biProductList.push(f)
    })
    findProdList()
  }
}

let mallListOptions: any = ref([])
let mallIdsAll: any = []
let choosedMallids: any = []
const getMallBriList = async () => {
  let groupIdList: any = []
  if (formData.contractType === 2 && formData.isorderRelate === 1) {
    groupIdList = groupContractOrders.map((m: any) => m.groupId)
  }
  const res: any = await GetMallBriList({ groupIdList })
  if (res.m === 1 && res.d) {
    const list = res.d?.data || []
    mallIdsAll = list
    const groupIds = [...new Set(list.map((m) => m.groupID))]
    mallListOptions.value = groupIds.map((f: any) => {
      let obj: any = {}
      obj.value = f
      obj.groupID = f
      obj.children = list
        .filter((l) => l.groupID === f)
        .map((m) => {
          obj.groupName = m.groupName
          obj.label = `[${m.groupID}]${m.groupName}`
          m.value = `${m.id}_${m.name}`
          m.label = `[${m.id}]${m.name}-${mallTypeOptions[m.mallType]}`
          return m
        })
      if (isRenewal) {
        obj.children = obj.children.filter((f) => f.mallType === 1)
      }
      return obj
    })
    findMallList()
  }
}

const biOptions = reactive({
  biListOptions: [],
  singleBiListOptions: [],
  groupBiListOptions: [],
})
const getProjectBriList = async () => {
  const res: any = await GetProjectBriList()
  if (res.m === 1 && res.d) {
    const list = (res.d?.data || []).map((m) => ({
      value: m.id,
      label: `[${m.id}]${m.name}`,
      id: m.id,
      name: m.name,
      singleType: m.type,
    }))
    biOptions.singleBiListOptions = list.filter((f) => f.singleType === 'Single')
    biOptions.groupBiListOptions = list.filter((f) => f.singleType === 'Group')
    if (formData.contractType === 1) {
      biOptions.biListOptions = biOptions.groupBiListOptions
    } else {
      biOptions.biListOptions = biOptions.singleBiListOptions
    }
  }
}

const changeContractType = (val: any) => {
  if (val === 1) {
    biOptions.biListOptions = biOptions.groupBiListOptions
  } else {
    biOptions.biListOptions = biOptions.singleBiListOptions
  }
  formData.isorderRelate = 0
  formData.orderRelate = ''
  formData.orderNo = ''
  groupContractOrders.length = 0
  groupContractProducts.length = 0
  formData.groupids.length = 0
  formData.mallList.length = 0
  formData.mallProdList.length = 0
  formData.projectList.length = 0
  formData.projectProdList.length = 0
  formData.groupProdList.length = 0
  getCategoryList()
}

const changeSignType = () => {
  if (!isAdditional) {
    if (formData.signType === 1) {
      formData.noContractDesc = ''
    } else if (formData.signType === 2) {
      formData.week = []
      formData.signTime = ''
      formData.contractType = ''
      changeContractType('')
      formData.remark = ''
    }
  }
}

let loadingSave = ref(false)
let loadingSubmit = ref(false)
let loadingReplenish = ref(false)
const checkOrder = async (ruleFormRef: any) => {
  if (!isRuleForm.value) {
    ElMessage.error('请补全必填信息！')
    return
  }
  formData.tempStorage = isLimit ? 3 : 1
  if (formData.week.length && formData.week[0]) {
    formData.contractStart = formData.week[0]
    formData.contractEnd = formData.week[1]
  } else {
    formData.contractStart = ''
    formData.contractEnd = ''
  }
  if (!ruleFormRef) return
  await ruleFormRef.validate(async (valid) => {
    if (valid) {
      const _data = JSON.parse(JSON.stringify(formData))

      if (_data.contractList.length) {
        _data.contractList.forEach((f) => {
          if (f.contractNo.split('_').length) {
            f.contractNo = f.contractNo.split('_')[0]
          }
          if (f.partyFirstList?.length) {
            f.partyFirstList = f.partyFirstList.map((m) => {
              if (m.split('_')[1]) {
                return {
                  id: m.split('_')[0],
                  name: m.split('_')[1],
                }
              }
              return {
                name: m.split('_')[0],
              }
            })
          }
        })
      }
      if (_data.groupids?.length && _data.contractType === 1) {
        _data.groupList = _data.groupids.map((m) => ({ id: m, name: groupidsOptions.find((f) => f.id === m).name }))
        _data.groupids = _data.groupids.join(',')
      } else {
        _data.groupids = ''
        _data.groupList = []
      }
      if (_data.mallList.length) {
        _data.mallList = _data.mallList.map((m) => ({ id: m[1].split('_')[0], name: m[1].split('_')[1] }))
      }
      if (_data.projectList.length) {
        _data.projectList = _data.projectList.map((m) => biOptions.biListOptions.find((f) => f.id === m)).map((i) => ({ id: i.id, name: i.name }))
      }
      if (_data.mallProdList.length) {
        const list = mallProductList.reduce((a, b) => b.children.concat(a), [])
        _data.mallProdList = _data.mallProdList
          .map((m) => list.find((f) => f.id === m))
          .map((i) => {
            const obj: any = { id: i.id, name: i.prodName, disabled: i.disabled }
            if (i.customMade === 1) obj.remark = i.remark
            return obj
          })
        if (isLimit) {
          _data.mallProdList = _data.mallProdList.filter((f) => !f.disabled)
        }
      }
      if (_data.projectProdList.length) {
        const list = biProductList.reduce((a, b) => b.children.concat(a), [])
        _data.projectProdList = _data.projectProdList
          .map((m) => list.find((f) => f.id === m))
          .map((i) => {
            const obj: any = { id: i.id, name: i.prodName, disabled: i.disabled }
            if (i.customMade === 1) obj.remark = i.remark
            return obj
          })
        if (isLimit) {
          _data.mallProdList = _data.mallProdList.filter((f) => !f.disabled)
        }
      }
      if (_data.groupProdList.length) {
        const list = groupProductList.reduce((a, b) => b.children.concat(a), [])
        _data.groupProdList = _data.groupProdList
          .map((m) => list.find((f) => f.id === m))
          .map((i) => {
            const obj: any = { id: i.id, name: i.prodName, disabled: i.disabled }
            if (i.customMade === 1) obj.remark = i.remark
            return obj
          })
        if (isLimit) {
          _data.mallProdList = _data.mallProdList.filter((f) => !f.disabled)
        }
      }

      let res: any = {}
      loadingSubmit.value = true
      res = await CheckOrder(_data)
      loadingSubmit.value = false
      if (res.m === 1 && res.d.bizCode === 1) {
        // ElMessage.success(res.d.msg)
        saveHandle(1, ruleFormRef)
      } else {
        if (res.d.data) {
          if (res.d.data.checkOrderItemResults) {
            tableOrderData.value = res.d.data.checkOrderItemResults
            dialogOrderTableVisible.value = true
            // 计算实际订单项总数
            let totalOrderItems = 0
            // 项目层产品：产品数 × 项目数
            totalOrderItems += _data.mallProdList.length * _data.mallList.length
            // BI项目组产品：产品数 × 项目组数
            totalOrderItems += _data.projectProdList.length * _data.projectList.length
            // 集团层产品：产品数 × 集团数
            totalOrderItems += _data.groupProdList.length * _data.groupids.length
            isFullNoCheck.value = tableOrderData.value.length === totalOrderItems
          }
          if (res.d.data.checkProductRelationResults) {
            tableRelationData.value = res.d.data.checkProductRelationResults
            if (!res.d.data.checkOrderItemResults) {
              dialogRelationTableVisible.value = true
            }
          }
        } else {
          ElMessage.error(res.d.msg)
        }
      }
    }
  })
}
const saveHandle = async (tempStorage: number, ruleFormRef: any, isCheck = false) => {
  if (!isRuleForm.value) {
    ElMessage.error('请补全必填信息！')
    return
  }
  formData.tempStorage = tempStorage

  if (formData.week.length && formData.week[0]) {
    formData.contractStart = formData.week[0]
    formData.contractEnd = formData.week[1]
  } else {
    formData.contractStart = ''
    formData.contractEnd = ''
  }
  if (!ruleFormRef) return
  await ruleFormRef.validate(async (valid) => {
    if (valid) {
      const _data = JSON.parse(JSON.stringify(formData))
      if (isAdditional) {
        _data.orderId = _data.id
      }
      if (_data.contractList.length) {
        _data.contractList.forEach((f) => {
          if (f.contractNo.split('_').length) {
            f.contractNo = f.contractNo.split('_')[0]
          }
          if (f.partyFirstList?.length) {
            f.partyFirstList = f.partyFirstList.map((m) => {
              if (m.split('_')[1]) {
                return {
                  id: m.split('_')[0],
                  name: m.split('_')[1],
                }
              }
              return {
                name: m.split('_')[0],
              }
            })
          }
        })
      }
      if (_data.groupids?.length && _data.contractType === 1) {
        _data.groupList = _data.groupids.map((m) => ({ id: m, name: groupidsOptions.find((f) => f.id === m).name }))
        _data.groupids = _data.groupids.join(',')
      } else {
        _data.groupids = ''
        _data.groupList = []
      }
      if (_data.mallList.length) {
        _data.mallList = _data.mallList.map((m) => ({ id: m[1].split('_')[0], name: m[1].split('_')[1] }))
      }
      if (_data.projectList.length) {
        _data.projectList = _data.projectList.map((m) => biOptions.biListOptions.find((f) => f.id === m)).map((i) => ({ id: i.id, name: i.name }))
      }
      if (_data.mallProdList.length) {
        const list = mallProductList.reduce((a, b) => b.children.concat(a), [])
        _data.mallProdList = _data.mallProdList
          .map((m) => list.find((f) => f.id === m))
          .map((i) => {
            const obj: any = { id: i.id, name: i.prodName, disabled: i.disabled }
            if (i.customMade === 1) obj.remark = i.remark
            return obj
          })
        if (isLimit) {
          _data.mallProdList = _data.mallProdList.filter((f) => !f.disabled)
        }
      }
      if (_data.projectProdList.length) {
        const list = biProductList.reduce((a, b) => b.children.concat(a), [])
        _data.projectProdList = _data.projectProdList
          .map((m) => list.find((f) => f.id === m))
          .map((i) => {
            const obj: any = { id: i.id, name: i.prodName, disabled: i.disabled }
            if (i.customMade === 1) obj.remark = i.remark
            return obj
          })
        if (isLimit) {
          _data.mallProdList = _data.mallProdList.filter((f) => !f.disabled)
        }
      }
      if (_data.groupProdList.length) {
        const list = groupProductList.reduce((a, b) => b.children.concat(a), [])
        _data.groupProdList = _data.groupProdList
          .map((m) => list.find((f) => f.id === m))
          .map((i) => {
            const obj: any = { id: i.id, name: i.prodName, disabled: i.disabled }
            if (i.customMade === 1) obj.remark = i.remark
            return obj
          })
        if (isLimit) {
          _data.mallProdList = _data.mallProdList.filter((f) => !f.disabled)
        }
      }
      if (isCheck) {
        _data.checkData = {
          checkOrderItemResults: tableOrderData.value,
        }
      }
      if (isLimit) {
        _data.tempStorage = 3
      }
      let res: any = {}
      if (isAdditional) {
        loadingReplenish.value = true
        delete _data.mallList
        delete _data.mallProdList
        delete _data.projectList
        delete _data.projectProdList
        delete _data.groupProdList
        res = await Replenish(_data)
      } else {
        if (_data.tempStorage === 1 || _data.tempStorage === 3) {
          loadingSubmit.value = true
        } else {
          loadingSave.value = true
        }
        if (_data.id) {
          res = isAddOnly ? await Apupdate(_data) : await Update(_data)
        } else {
          res = await addOrder(_data)
        }
      }
      loadingReplenish.value = false
      loadingSubmit.value = false
      loadingSave.value = false
      if (res.m === 1 && res.d.bizCode === 1) {
        ElMessage.success(res.d.msg)
        router.go(-1)
        //
      } else {
        if (res.d.data && res.d.data.checkOrderItemResults) {
          //tableOrderData.value = res.d.data.checkOrderItemResults
          //dialogOrderTableVisible.value = true
          //isFullNoCheck.value = tableOrderData.value.length === _data.mallProdList.length + _data.projectProdList.length + _data.groupProdList.length
        } else {
          ElMessage.error(res.d.msg)
        }
      }
    }
  })
}
const activate = (ruleFormRef: any) => {
  if (tableRelationData.value.length) {
    dialogRelationTableVisible.value = true
    dialogOrderTableVisible.value = false
    return
  }
  saveHandle(1, ruleFormRef, true)
}
const downloadInterceptList = async () => {
  const res: any = await Exportcheck({ checkOrderItemResults: tableOrderData.value })
  let url: any = window.URL.createObjectURL(new Blob([res], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet;charset=utf-8' }))
  let link = document.createElement('a')
  link.style.display = 'none'
  link.href = url
  link.download = '拦截清单'
  document.body.appendChild(link)
  link.click()
  document.body.removeChild(link)
}

const contractNoList = ref([])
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
const changeContractNo = async (val, index) => {
  if (val && val.split('_')[1]) {
    const id = val.split('_')[1]
    if (!id) return
    const res: any = await GetContractDetail({ id })
    if (res.m === 1 && res.d) {
      const constract = res.d.data
      if (constract.startTime && constract.endTime) {
        constract.week = [constract.startTime, constract.endTime]
      }
      if (constract.fileList?.length) {
        constract.fileList.forEach((f) => (f.cdisabled = true))
      }
      if (constract.partyFirstList?.length) {
        constract.partyFirstList = constract.partyFirstList.map((m) => `${m.id}_${m.name}`)
      }
      constract.cdisabled = true
      delete constract.contractNo
      Object.assign(formData.contractList[index], constract)
    }
  } else {
    const cnst = JSON.parse(JSON.stringify(contract))
    if (formData.signTime) {
      cnst.signTime = formData.signTime
    }
    delete cnst.contractNo
    Object.assign(formData.contractList[index], cnst)
  }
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

let disabledSignType = ref(false)

const getDetail = async () => {
  const id = route.query.id
  if (!id) return
  const res: any = await GetDetail({ id })
  if (res.m === 1 && res.d) {
    const _data: any = res.d?.data || {}
    if (_data.groupids) {
      _data.groupids = _data.groupids.split(',').map((m) => Number(m))
    } else {
      _data.groupids = []
    }
    if (_data.contractStart && _data.contractEnd) {
      _data.week = [_data.contractStart, _data.contractEnd]
    }
    if (_data.contractType === 0) {
      _data.contractType = ''
    }
    if (_data.signType === 1) {
      disabledSignType.value = true
    }
    if (_data.orderRelate) {
      _data.isorderRelate = 1
      handleChangeOrderNo(_data.orderRelate)
    }
    if (isAdditional && !_data.contractType) {
      _data.contractType = 2
    }
    Object.assign(formData, _data)
    getByOrderId(_data.id)
    getByOrder(_data.id)
  }
}

const getByOrderId = async (orderId: string) => {
  const res: any = await GetByOrderId({ orderId })
  if (res.m === 1 && res.d) {
    const _list = res.d?.data || []
    formData.contractList = JSON.parse(JSON.stringify(_list))
    _list.forEach((f: any, i: number) => {
      if (f.startTime && f.endTime) {
        formData.contractList[i].week = [f.startTime, f.endTime]
      }
      formData.contractList[i].contractNo = `${f.contractNo}_${f.id}`
      formData.contractList[i].cdisabled = !f.canEdit
      if (f.partyFirstList?.length) {
        formData.contractList[i].partyFirstList = f.partyFirstList.map((m) => `${m.id}_${m.name}`)
      }
      if (f.fileList && f.fileList.length) {
        formData.contractList[i].fileList.length = 0
        f.fileList.forEach((_f) => {
          formData.contractList[i].fileList.push(_f)
        })
      }
    })
  }
}

const getByOrder = async (orderId: string) => {
  const res: any = await GetByOrder({ orderId, pageSize: 9999 })
  if (res.m === 1 && res.d) {
    const _list = res.d?.data?.data || []
    const prodIds = [...new Set(_list.map((m) => m.prodId))]
    choosedProds.value = prodIds.map((m) => _list.find((f) => f.prodId === m))
    formData.projectList = [...new Set(_list.filter((f) => f.projectId).map((m) => m.projectId))]
    const mallIds = [...new Set(_list.filter((f) => f.mallId).map((m) => m.mallId))]
    choosedMallids = mallIds
    findMallList()
    findProdList()
  }
}

const findMallList = () => {
  formData.mallList = choosedMallids.map((m) => {
    const obj = mallIdsAll.find((f) => f.id === m)
    return obj ? [obj.groupID, `${obj.id}_${obj.name}`] : []
  })
}

const findProdList = () => {
  if (!choosedProds.value.length) return
  if (!mallProductList.length || !biProductList.length || !groupProductList.length) return
  const prods = choosedProds.value.map((m) => m.prodId)
  formData.mallProdList.length = 0
  mallProductList.forEach((f) => {
    const _is = f.children.filter((c) => prods.includes(c.id))
    _is.forEach((s) => {
      const _i = f.children.findIndex((c) => c.id === s.id)
      if (_i > -1) {
        f.children[_i].checked = true
        f.children[_i].remark = choosedProds.value.find((c) => c.prodId === f.children[_i].id).customMadeRemark
        f.children[_i].disabled = isLimit || isAddOnly
        formData.mallProdList.push(f.children[_i].id)
      }
    })
  })
  formData.projectProdList.length = 0
  biProductList.forEach((f) => {
    const _is = f.children.filter((c) => prods.includes(c.id))
    _is.forEach((s) => {
      const _i = f.children.findIndex((c) => c.id === s.id)
      if (_i > -1) {
        f.children[_i].checked = true
        f.children[_i].remark = choosedProds.value.find((c) => c.prodId === f.children[_i].id).customMadeRemark
        f.children[_i].disabled = isLimit || isAddOnly
        formData.projectProdList.push(f.children[_i].id)
      }
    })
  })
  formData.groupProdList.length = 0
  groupProductList.forEach((f) => {
    const _is = f.children.filter((c) => prods.includes(c.id))
    _is.forEach((s) => {
      const _i = f.children.findIndex((c) => c.id === s.id)
      if (_i > -1) {
        f.children[_i].checked = true
        f.children[_i].remark = choosedProds.value.find((c) => c.prodId === f.children[_i].id).customMadeRemark
        f.children[_i].disabled = isLimit || isAddOnly
        formData.groupProdList.push(f.children[_i].id)
      }
    })
  })
}

onMounted(() => {
  getBriList()
  getGroupList()
  getSimpleList()
  getBasicData()
  getCategoryList()
  getMallBriList()
  getProjectBriList()
  getDownList()
  getDetail()
})
</script>

<style lang="scss">
@import './components/applys.scss';
</style>
