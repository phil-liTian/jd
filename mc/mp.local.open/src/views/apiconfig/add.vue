<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <el-steps :active="stepActive" finish-status="success" simple style="margin-top: 20px">
        <el-step title="基础设置" icon="el-icon-edit"></el-step>
        <el-step title="参数配置" icon="el-icon-edit"></el-step>
        <el-step title="其他配置" icon="el-icon-edit"></el-step>
      </el-steps>
      <div class="mg-con-box">
        <el-form
          ref="formData"
          :model="formData"
          :rules="formRules"
          label-width="170px"
          size="large"
        >
          <div class="mg-edit-box wd-1000" v-show="stepActive == 0">
            <el-form-item prop="bizId" label="接口业务类别">
              <el-select
                v-model="formData.bizId"
                class="wd-400"
                clearable
                placeholder="请选择"
                @change="selectBizIdHadle"
                filterable
              >
                <el-option
                  v-for="item in bizList"
                  :key="item.id"
                  :label="item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item prop="useType" label="使用属性">
              <el-select v-model="formData.useType" class="wd-400" clearable placeholder="请选择">
                <el-option value="1" label="标准"></el-option>
                <el-option value="2" label="定制"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item prop="apiName" label="接口名称">
              <el-input
                v-model="formData.apiName"
                class="wd-400"
                clearable
                placeholder="请输入"
                maxlength="16"
                show-word-limit
              />
            </el-form-item>
            <el-form-item prop="desc" label="接口描述">
              <el-input
                v-model="formData.desc"
                class="wd-400"
                type="textarea"
                :autosize="{ minRows: 2, maxRows: 10 }"
                clearable
                placeholder="请输入"
              />
            </el-form-item>
            <el-form-item prop="innerApiUrl" label="内部请求地址">
              <el-input
                v-model="formData.innerApiUrl"
                class="wd-400"
                clearable
                placeholder="请输入"
              />
              <el-popover placement="top-start" width="400" trigger="hover" content="">
                <div>
                  <p>请优先使用http协议，如需使用https，请提前和管理员确认</p>
                </div>
                <i slot="reference" class="el-icon-question mg-l-10"></i>
              </el-popover>
            </el-form-item>
            <el-form-item prop="innerApiVersion" label="当前版本">
              <el-select
                v-model="formData.innerApiVersion"
                class="wd-400"
                clearable
                placeholder="请选择"
              >
                <el-option value="V1" label="V1"></el-option>
                <el-option value="V2" label="V2"></el-option>
                <el-option value="V3" label="V3"></el-option>
                <el-option value="V4" label="V4"></el-option>
                <el-option value="V5" label="V5"></el-option>
                <el-option value="V6" label="V6"></el-option>
                <el-option value="V7" label="V7"></el-option>
                <el-option value="V8" label="V8"></el-option>
                <el-option value="V9" label="V9"></el-option>
                <el-option value="V10" label="V10"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item prop="readTimeout" label="超时时间（秒）">
              <el-input
                v-model.number="formData.readTimeout"
                class="wd-400"
                clearable
                placeholder="请输入"
              />
            </el-form-item>
            <el-form-item prop="apiUrl" label="外部请求地址">
              <el-button type="primary" plain @click="generateUrl">生成地址</el-button>
              <span class="mg-l-10">{{ formData.apiUrl }}</span>
              <el-popover placement="top-start" width="500" trigger="hover" content="">
                <div>
                  <p>1.外部请求地址由固定前缀、业务、版本和接口名拼接生成</p>
                  <p>2.路由命名除域名小写外，接口地址统一用帕斯卡命名，即首字母大写</p>
                  <p>3.示例：https://openapi-midend.mallcoo.net/open/Main/Test/V1/GetList</p>
                </div>
                <i slot="reference" class="el-icon-question mg-l-10"></i>
              </el-popover>
            </el-form-item>
            <el-form-item prop="prefix" class="mg-l-30" label="固定前缀">
              <el-select v-model="formData.prefix" class="wd-400" filterable>
                <el-option
                  key="openapi-midend.mallcoo.net/open"
                  value="https://openapi-midend.mallcoo.net"
                  label="openapi-midend.mallcoo.net"
                ></el-option>
              </el-select>
            </el-form-item>
            <el-form-item prop="bizPath" class="mg-l-30" label="业务">
              <el-input v-model="formData.bizPath" class="wd-400" clearable placeholder="请输入" />
              <el-popover placement="top-start" width="500" trigger="hover" content="">
                <div>
                  <p>1.业务字段标识接口所属业务类别，例如券接口对应业务为Coupon</p>
                  <p>2.必须以Main开头</p>
                  <p>3.示例：Main/Coupon</p>
                </div>
                <i slot="reference" class="el-icon-question mg-l-10"></i>
              </el-popover>
            </el-form-item>
            <el-form-item prop="versionPath" class="mg-l-30" label="版本">
              <el-select
                v-model="formData.versionPath"
                class="wd-400"
                clearable
                placeholder="请选择"
              >
                <el-option value="V1" label="V1"></el-option>
                <el-option value="V2" label="V2"></el-option>
                <el-option value="V3" label="V3"></el-option>
                <el-option value="V4" label="V4"></el-option>
                <el-option value="V5" label="V5"></el-option>
                <el-option value="V6" label="V6"></el-option>
                <el-option value="V7" label="V7"></el-option>
                <el-option value="V8" label="V8"></el-option>
                <el-option value="V9" label="V9"></el-option>
                <el-option value="V10" label="V10"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item prop="actPath" class="mg-l-30" label="接口名">
              <el-input v-model="formData.actPath" class="wd-400" clearable placeholder="请输入" />
              <el-popover placement="top-start" width="400" trigger="hover" content="">
                <div>
                  <p>开放平台接口名，例如：GetList、Get/ByVCode</p>
                </div>
                <i slot="reference" class="el-icon-question mg-l-10"></i>
              </el-popover>
            </el-form-item>
            <el-form-item prop="requestType" label="请求类型">
              <el-select v-model="formData.requestType" class="wd-400" clearable>
                <el-option key="1" :value="1" label="POST"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item prop="paramType" label="数据格式">
              <el-select v-model="formData.paramType" class="wd-400">
                <el-option :key="1" :value="1" label="JSON"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item prop="contentType" label="参数类型">
              <el-select v-model="formData.contentType" class="wd-400">
                <el-option
                  key="application/json; charset=utf-8"
                  value="application/json; charset=utf-8"
                ></el-option>
              </el-select>
            </el-form-item>
            <el-form-item prop="isNeedCallback" label="是否存在回调">
              <el-radio-group v-model="formData.isNeedCallback" @change="selectNeedCallback">
                <el-radio :label="true">是</el-radio>
                <el-radio :label="false">否</el-radio>
              </el-radio-group>
            </el-form-item>

            <el-form-item>
              <el-button type="primary" @click="setStep(1)">下一步</el-button>
            </el-form-item>
          </div>

          <div class="mg-edit-box" v-show="stepActive == 1">
            <div class="mg-tit-bar">
              <h1>参数配置</h1>
            </div>
            <div class="mg-edit-box">
              <el-form-item label="请求入参">
                <el-button type="primary" plain @click="showImportForm()">导入</el-button>
                <el-button type="primary" plain @click="showRequestForm()">添加参数</el-button>
                <el-button
                  type="primary"
                  plain
                  @click="showCallbackParamForm()"
                  :disabled="hasAddedCallbackParam"
                  v-if="formData.isNeedCallback"
                  >添加回调入参</el-button
                >
              </el-form-item>
              <el-form-item label="">
                <el-table
                  :data="formData.requestParamsList"
                  row-key="indexNum"
                  border
                  default-expand-all
                  :tree-props="{ children: 'children', hasChildren: 'hasChildren' }"
                  style="width: 100%"
                >
                  <el-table-column prop="indexNum" label="序号"> </el-table-column>
                  <el-table-column prop="innerName" label="内部参数" width="150">
                    <template slot-scope="scope">
                      <p>{{ scope.row.isCallbackParam ? "-" : scope.row.innerName }}</p>
                    </template>
                  </el-table-column>
                  <el-table-column prop="name" label="开放平台参数" width="150"> </el-table-column>
                  <el-table-column prop="dataType" label="数据类型" width="100"> </el-table-column>
                  <el-table-column prop="isRequire" label="是否必填" width="100">
                    <template slot-scope="scope">
                      <p>{{ scope.row.isRequire ? "是" : "否" }}</p>
                    </template>
                  </el-table-column>
                  <el-table-column prop="defaultVal" label="默认值" width="80"> </el-table-column>
                  <el-table-column prop="needUrlDecoder" label="是否要urldecoder解码" width="80">
                    <template slot-scope="scope">
                      <p>{{ scope.row.needUrlDecoder ? "是" : "否" }}</p>
                    </template>
                  </el-table-column>
                  <el-table-column prop="desc" label="参数说明" width="200"> </el-table-column>
                  <el-table-column label="操作">
                    <template slot-scope="scope">
                      <el-button type="text" size="small" @click="showEditRequestRow(scope.row)"
                        >编辑</el-button
                      >
                      <el-button
                        type="text"
                        size="small"
                        v-if="!scope.row.isCallbackParam"
                        @click="addRequestChildRow(scope.row)"
                        >添加子结构</el-button
                      >
                      <el-button type="text" size="small" @click="deleteRequestRow(scope.row)"
                        >删除</el-button
                      >
                    </template>
                  </el-table-column>
                </el-table>
              </el-form-item>
              <el-form-item label="返回参数">
                <el-button type="primary" plain @click="showResponseForm">添加参数</el-button>
              </el-form-item>
              <el-form-item label="">
                <el-table
                  :data="formData.responseParamsList"
                  row-key="indexNum"
                  border
                  default-expand-all
                  :tree-props="{ children: 'children', hasChildren: 'hasChildren' }"
                >
                  <el-table-column prop="indexNum" label="序号"> </el-table-column>
                  <el-table-column prop="innerName" label="内部参数" width="150"> </el-table-column>
                  <el-table-column prop="name" label="开放平台参数" width="150"> </el-table-column>
                  <el-table-column prop="dataType" label="数据类型" width="90"> </el-table-column>
                  <el-table-column prop="isRequire" label="是否必填" width="80">
                    <template slot-scope="scope">
                      <p>{{ scope.row.isRequire ? "是" : "否" }}</p>
                    </template>
                  </el-table-column>
                  <el-table-column prop="isSensitive" label="是否敏感字段" width="80">
                    <template slot-scope="scope">
                      <p>{{ scope.row.isSensitive ? "是" : "否" }}</p>
                    </template>
                  </el-table-column>
                  <el-table-column prop="needConvertImgPath" label="是否需转换图片路径" width="80">
                    <template slot-scope="scope">
                      <p>{{ scope.row.needConvertImgPath ? "是" : "否" }}</p>
                    </template>
                  </el-table-column>
                  <el-table-column prop="desc" label="参数说明" width="150"> </el-table-column>
                  <el-table-column label="操作">
                    <template slot-scope="scope">
                      <el-button
                        type="text"
                        size="small"
                        @click="showEditResponseRow(scope.row, scope.$index)"
                        >编辑</el-button
                      >
                      <el-button type="text" size="small" @click="addResponseChildRow(scope.row)"
                        >添加子结构</el-button
                      >
                      <el-button type="text" size="small" @click="deleteResponseRow(scope.row)"
                        >删除</el-button
                      >
                    </template>
                  </el-table-column>
                </el-table>
              </el-form-item>
            </div>

            <div class="mg-tit-bar">
              <h1>其他配置</h1>
            </div>
            <div class="mg-edit-box">
              <el-form-item prop="requestEnum" label="请求入参枚举">
                <el-select-tree
                  style="width: 400px"
                  placeholder="请选择"
                  :data="formData.requestParamsList"
                  :props="defaultReqProps"
                  node-key="indexNum"
                  default-expand-all
                  v-model="requestTreeDataValue"
                  @change="pushRequestEnumFormTables"
                ></el-select-tree>
              </el-form-item>
              <div
                v-for="(actualEnumDataItem, itemIndex) in requestEnumFormTables"
                :key="actualEnumDataItem.indexNum + 'request'"
                v-show="requestEnumFormTables.length"
              >
                <el-form-item label="">
                  所属参数：{{ actualEnumDataItem.name }}
                  <el-button
                    type="primary"
                    class="mg-l-10"
                    plain
                    @click="showEnumForm(actualEnumDataItem)"
                    >添加</el-button
                  >
                  <el-button
                    type="primary"
                    plain
                    @click="deleteEnum(1, itemIndex, actualEnumDataItem)"
                    >删除</el-button
                  >
                </el-form-item>
                <el-form-item label=""> 参数说明：{{ actualEnumDataItem.desc }} </el-form-item>
                <el-form-item label="">
                  <el-table :data="actualEnumDataItem.enumData" border style="width: 100%">
                    <el-table-column prop="name" label="枚举名" width="150"> </el-table-column>
                    <el-table-column prop="value" label="枚举值" width="150"> </el-table-column>
                    <el-table-column prop="desc" label="描述" width="300"> </el-table-column>
                    <el-table-column label="操作">
                      <template slot-scope="scope">
                        <el-button
                          type="text"
                          size="small"
                          @click="showEnumForm(actualEnumDataItem, scope.row, scope.$index)"
                          >编辑</el-button
                        >
                        <el-button
                          type="text"
                          size="small"
                          @click="deleteEnumRow(scope.$index, actualEnumDataItem)"
                          >删除</el-button
                        >
                      </template>
                    </el-table-column>
                  </el-table>
                </el-form-item>
              </div>
              <el-form-item prop="responseEnum" label="返回参数枚举">
                <el-select-tree
                  style="width: 400px"
                  placeholder="请选择"
                  :data="formData.responseParamsList"
                  :props="defaultRespProps"
                  node-key="indexNum"
                  default-expand-all
                  v-model="responseTreeDataValue"
                  @change="pushResponseEnumFormTables"
                ></el-select-tree>
              </el-form-item>
              <div
                v-for="(actualEnumDataItem, itemIndex) in responseEnumFormTables"
                :key="actualEnumDataItem.indexNum + 'response'"
                v-show="responseEnumFormTables.length"
              >
                <el-form-item label="">
                  所属参数：{{ actualEnumDataItem.name }}
                  <el-button
                    type="primary"
                    class="mg-l-10"
                    plain
                    @click="showEnumForm(actualEnumDataItem)"
                    >添加</el-button
                  >
                  <el-button
                    type="primary"
                    plain
                    @click="deleteEnum(2, itemIndex, actualEnumDataItem)"
                    >删除</el-button
                  >
                </el-form-item>
                <el-form-item label=""> 参数说明：{{ actualEnumDataItem.desc }} </el-form-item>
                <el-form-item label="">
                  <el-table :data="actualEnumDataItem.enumData" border style="width: 100%">
                    <el-table-column prop="name" label="枚举名" width="150"> </el-table-column>
                    <el-table-column prop="value" label="枚举值" width="150"> </el-table-column>
                    <el-table-column prop="desc" label="描述" width="300"> </el-table-column>
                    <el-table-column label="操作">
                      <template slot-scope="scope">
                        <el-button
                          type="text"
                          size="small"
                          @click="showEnumForm(actualEnumDataItem, scope.row, scope.$index)"
                          >编辑</el-button
                        >
                        <el-button
                          type="text"
                          size="small"
                          @click="deleteEnumRow(scope.$index, actualEnumDataItem)"
                          >删除</el-button
                        >
                      </template>
                    </el-table-column>
                  </el-table>
                </el-form-item>
              </div>
              <el-form-item prop="returnCode" label="返回码">
                <el-button type="primary" plain @click="showReturnCodeForm()">添加</el-button>
              </el-form-item>
              <el-form-item label="">
                <el-table :data="formData.returnCodeList" border style="width: 100%">
                  <el-table-column prop="code" label="返回码" width="150"> </el-table-column>
                  <el-table-column prop="desc" label="说明" width="200"> </el-table-column>
                  <el-table-column prop="isPublic" label="是否公共" width="100">
                    <template slot-scope="scope">
                      <p>{{ scope.row.isPublic ? "是" : "否" }}</p>
                    </template>
                  </el-table-column>
                  <el-table-column prop="innerCode" label="内部返回码" width="150">
                  </el-table-column>
                  <el-table-column label="操作">
                    <template slot-scope="scope">
                      <el-button
                        type="text"
                        size="small"
                        @click="showReturnCodeForm(scope.row, scope.$index)"
                        >编辑</el-button
                      >
                      <el-button type="text" size="small" @click="deleteReturnCodeRow(scope.$index)"
                        >删除</el-button
                      >
                    </template>
                  </el-table-column>
                </el-table>
              </el-form-item>
            </div>

            <el-form-item>
              <el-button type="primary" @click="setStep(0)">上一步</el-button>
              <el-button type="primary" @click="setStep(2)">下一步</el-button>
            </el-form-item>
          </div>

          <div class="mg-edit-box" v-show="stepActive == 2">
            <div class="mg-tit-bar">
              <h1>示例参数</h1>
            </div>
            <div class="mg-edit-box">
              <el-form-item prop="requestStr" label="请求示例">
                <el-input
                  v-model="formData.requestStr"
                  type="textarea"
                  :autosize="{ minRows: 2, maxRows: 10 }"
                  class="wd-400"
                  clearable
                ></el-input>
              </el-form-item>
              <el-form-item prop="returnStr" label="返回示例">
                <el-input
                  v-model="formData.returnStr"
                  type="textarea"
                  :autosize="{ minRows: 2, maxRows: 10 }"
                  class="wd-400"
                  clearable
                ></el-input>
              </el-form-item>
              <el-form-item prop="exceptionStr" label="异常示例">
                <el-input
                  v-model="formData.exceptionStr"
                  type="textarea"
                  :autosize="{ minRows: 2, maxRows: 10 }"
                  class="wd-400"
                  clearable
                ></el-input>
              </el-form-item>
            </div>

            <div class="mg-tit-bar">
              <h1>注意事项</h1>
            </div>
            <div class="mg-edit-box">
              <el-form-item prop="remark" label="注意事项">
                <el-input
                  v-model="formData.remark"
                  type="textarea"
                  :autosize="{ minRows: 2, maxRows: 10 }"
                  class="wd-400"
                  clearable
                ></el-input>
              </el-form-item>
            </div>

            <CallbackEditor
              ref="CallbackEditor"
              v-if="formData.isNeedCallback"
              :opt="opt"
            ></CallbackEditor>

            <el-form-item>
              <el-button type="primary" @click="setStep(1)">上一步</el-button>
              <el-button type="primary" @click="preCheck()">保存</el-button>
            </el-form-item>
          </div>

          <!-- 请求入参弹窗 -->
          <el-dialog
            title="请求入参"
            :visible.sync="requestDialogVisible"
            width="50%"
            @close="cancelRequestForm()"
          >
            <div class="mg-con-box">
              <div class="mg-edit-box">
                <el-form
                  :model="requestForm"
                  ref="requestForm"
                  :rules="requestFormRules"
                  label-width="150px"
                >
                  <el-form-item prop="innerName" label="内部参数名">
                    <el-input
                      v-model="requestForm.innerName"
                      class="wd-400"
                      placeholder="请输入内部参数名"
                      clearable
                    ></el-input>
                  </el-form-item>
                  <el-form-item prop="isPublic" label="是否公共参数">
                    <el-radio-group @change="selectRequestPublic" v-model="requestForm.isPublic">
                      <el-radio :label="true">是</el-radio>
                      <el-radio :label="false">否</el-radio>
                    </el-radio-group>
                  </el-form-item>
                  <el-form-item prop="name" label="开放平台参数名" v-show="requestForm.isPublic">
                    <el-select
                      v-model="requestForm.name"
                      class="wd-400"
                      clearable
                      placeholder="请选择"
                    >
                      <el-option
                        v-for="item in commonParamList"
                        :key="item.id"
                        :label="item.name + '-' + item.desc"
                        :value="item.name"
                      />
                    </el-select>
                  </el-form-item>
                  <el-form-item prop="name" label="开放平台参数名" v-show="!requestForm.isPublic">
                    <el-input
                      v-model="requestForm.name"
                      class="wd-400"
                      placeholder="请输入开放平台参数名"
                      clearable
                    ></el-input>
                  </el-form-item>
                  <el-form-item prop="dataType" label="数据类型">
                    <el-select v-model="requestForm.dataType" placeholder="请选择">
                      <el-option value="String" key="String"></el-option>
                      <el-option value="Long" key="Long"></el-option>
                      <el-option value="Json" key="Json"></el-option>
                      <el-option value="Integer" key="Integer"></el-option>
                      <el-option value="Double" key="Double"></el-option>
                      <el-option value="DateTime" key="DateTime"></el-option>
                      <el-option value="Boolean" key="Boolean"></el-option>
                      <el-option value="List" key="List"></el-option>
                      <el-option value="Enum" key="Enum"></el-option>
                    </el-select>
                  </el-form-item>
                  <el-form-item prop="isRequire" label="是否必填">
                    <el-select v-model="requestForm.isRequire" placeholder="请选择">
                      <el-option label="是" :value="true" key="1"></el-option>
                      <el-option label="否" :value="false" key="0"></el-option>
                    </el-select>
                  </el-form-item>
                  <el-form-item prop="defaultVal" label="默认值">
                    <el-input v-model="requestForm.defaultVal" class="wd-400" clearable> </el-input>
                  </el-form-item>
                  <el-form-item prop="needUrlDecoder" label="是否要urldecoder解码">
                    <el-select v-model="requestForm.needUrlDecoder" placeholder="请选择">
                      <el-option label="是" :value="true" key="1"></el-option>
                      <el-option label="否" :value="false" key="0"></el-option>
                    </el-select>
                  </el-form-item>
                  <el-form-item prop="desc" label="参数说明">
                    <el-input
                      v-model="requestForm.desc"
                      class="wd-400"
                      placeholder="请输入参数说明"
                      clearable
                      type="textarea"
                      :autosize="{ minRows: 2, maxRows: 5 }"
                    ></el-input>
                  </el-form-item>
                  <el-form-item>
                    <el-button type="primary" @click="cancelRequestForm()">取消</el-button>
                    <el-button type="primary" @click="saveRequestFormTable()">保存</el-button>
                  </el-form-item>
                </el-form>
              </div>
            </div>
          </el-dialog>

          <!-- 返回参数弹窗 -->
          <el-dialog
            title="返回参数"
            :visible.sync="responseDialogVisible"
            width="50%"
            @close="cancelResponseForm()"
          >
            <div class="mg-con-box">
              <div class="mg-edit-box">
                <el-form
                  :model="responseForm"
                  ref="responseForm"
                  :rules="responseFormRules"
                  label-width="180px"
                >
                  <el-form-item prop="innerName" label="内部参数名">
                    <el-input v-model="responseForm.innerName" class="wd-400" clearable></el-input>
                  </el-form-item>
                  <el-form-item prop="name" label="是否公共参数">
                    <el-radio-group @change="selectResponsePublic" v-model="responseForm.isPublic">
                      <el-radio :label="true">是</el-radio>
                      <el-radio :label="false">否</el-radio>
                    </el-radio-group>
                  </el-form-item>
                  <el-form-item prop="name" label="开放平台参数名" v-show="!responseForm.isPublic">
                    <el-input
                      v-model="responseForm.name"
                      class="wd-400"
                      placeholder="请输入开放平台参数名"
                      clearable
                    ></el-input>
                  </el-form-item>
                  <el-form-item prop="name" label="开放平台参数名" v-show="responseForm.isPublic">
                    <el-select
                      v-model="responseForm.name"
                      class="wd-400"
                      clearable
                      placeholder="请选择"
                    >
                      <el-option
                        v-for="item in commonParamList"
                        :key="item.id"
                        :label="item.name + '-' + item.desc"
                        :value="item.name"
                      />
                    </el-select>
                  </el-form-item>
                  <el-form-item prop="dataType" label="数据类型">
                    <el-select v-model="responseForm.dataType" placeholder="请选择">
                      <el-option value="String" key="String"></el-option>
                      <el-option value="Long" key="Long"></el-option>
                      <el-option value="Json" key="Json"></el-option>
                      <el-option value="Integer" key="Integer"></el-option>
                      <el-option value="Double" key="Double"></el-option>
                      <el-option value="DateTime" key="DateTime"></el-option>
                      <el-option value="Boolean" key="Boolean"></el-option>
                      <el-option value="List" key="List"></el-option>
                      <el-option value="Enum" key="Enum"></el-option>
                    </el-select>
                  </el-form-item>
                  <el-form-item prop="isRequire" label="是否必填">
                    <el-select v-model="responseForm.isRequire" placeholder="请选择">
                      <el-option label="是" :value="true" key="1"></el-option>
                      <el-option label="否" :value="false" key="0"></el-option>
                    </el-select>
                  </el-form-item>
                  <el-form-item prop="isSensitive" label="是否敏感字段">
                    <el-select v-model="responseForm.isSensitive" placeholder="请选择">
                      <el-option label="是" :value="true" key="1"></el-option>
                      <el-option label="否" :value="false" key="0"></el-option>
                    </el-select>
                  </el-form-item>
                  <el-form-item prop="needConvertImgPath" label="是否需转换图片路径">
                    <el-select v-model="responseForm.needConvertImgPath" placeholder="请选择">
                      <el-option label="是" :value="true" key="1"></el-option>
                      <el-option label="否" :value="false" key="0"></el-option>
                    </el-select>
                  </el-form-item>
                  <el-form-item prop="desc" label="参数说明">
                    <el-input
                      v-model="responseForm.desc"
                      class="wd-400"
                      clearable
                      type="textarea"
                      :autosize="{ minRows: 2, maxRows: 5 }"
                    ></el-input>
                  </el-form-item>
                  <el-form-item>
                    <el-button type="primary" @click="cancelResponseForm()">取消</el-button>
                    <el-button type="primary" @click="saveResponseFormTable()">保存</el-button>
                  </el-form-item>
                </el-form>
              </div>
            </div>
          </el-dialog>

          <!-- 返回码弹窗 -->
          <el-dialog
            title="返回码"
            :visible.sync="returnCodeDialogVisible"
            width="50%"
            @close="cancelReturnCodeForm()"
          >
            <div class="mg-con-box">
              <div class="mg-edit-box">
                <el-form
                  :model="returnCodeForm"
                  ref="returnCodeForm"
                  :rules="returnCodeFormRules"
                  label-width="150px"
                >
                  <el-form-item prop="isPublic" label="是否公共">
                    <el-radio-group
                      @change="selectReturnCodePublic"
                      v-model="returnCodeForm.isPublic"
                    >
                      <el-radio :label="true">是</el-radio>
                      <el-radio :label="false">否</el-radio>
                    </el-radio-group>
                  </el-form-item>
                  <el-form-item prop="code" label="返回码" v-show="!returnCodeForm.isPublic">
                    <el-input
                      v-model.number="returnCodeForm.code"
                      class="wd-400"
                      placeholder="请输入返回码"
                      clearable
                    ></el-input>
                  </el-form-item>
                  <el-form-item prop="code" label="返回码" v-show="returnCodeForm.isPublic">
                    <el-select
                      v-model.number="returnCodeForm.code"
                      class="wd-400"
                      clearable
                      placeholder="请选择"
                    >
                      <el-option
                        v-for="item in commomReturnCodeList"
                        :key="item.id"
                        :label="item.code + '-' + item.desc"
                        :value="item.code"
                      />
                    </el-select>
                  </el-form-item>
                  <el-form-item prop="desc" label="说明">
                    <el-input v-model="returnCodeForm.desc" class="wd-400" clearable></el-input>
                  </el-form-item>
                  <el-form-item prop="innerCode" label="内部返回码">
                    <el-input
                      v-model.number="returnCodeForm.innerCode"
                      class="wd-400"
                      clearable
                    ></el-input>
                  </el-form-item>
                  <el-form-item>
                    <el-button type="primary" @click="cancelReturnCodeForm()">取消</el-button>
                    <el-button type="primary" @click="saveReturnCodeForm()">保存</el-button>
                  </el-form-item>
                </el-form>
              </div>
            </div>
          </el-dialog>

          <!-- 枚举值弹窗 -->
          <el-dialog
            title="枚举值"
            :visible.sync="enumCodeDialogVisible"
            width="60%"
            @close="cancelEnumForm()"
          >
            <div class="mg-con-box">
              <div class="mg-edit-box">
                <el-form
                  :model="enumForm"
                  ref="enumForm"
                  :rules="enumFormRules"
                  label-width="150px"
                >
                  <el-form-item prop="name" label="枚举名">
                    <el-input v-model="enumForm.name" class="wd-400" clearable></el-input>
                  </el-form-item>
                  <el-form-item prop="value" label="枚举值">
                    <el-input v-model="enumForm.value" class="wd-400" clearable></el-input>
                  </el-form-item>
                  <el-form-item prop="desc" label="描述">
                    <el-input v-model="enumForm.desc" class="wd-400" clearable></el-input>
                  </el-form-item>
                  <el-form-item>
                    <el-button type="primary" @click="cancelEnumForm()">取消</el-button>
                    <el-button type="primary" @click="saveEnumForm()">保存</el-button>
                  </el-form-item>
                </el-form>
              </div>
            </div>
          </el-dialog>

          <!-- 导入配置弹窗 -->
          <el-dialog
            title="导入接口配置"
            :visible.sync="importDialogVisible"
            width="50%"
            @close="closeImportDialog()"
          >
            <div class="mg-con-box">
              <div class="mg-edit-box">
                <el-form
                  :model="importForm"
                  ref="importForm"
                  :rules="importFormRules"
                  label-width="150px"
                >
                  <el-form-item prop="methodName" label="方法uri">
                    <el-input v-model="importForm.methodName" class="wd-400" clearable></el-input>
                    <el-popover placement="top-start" width="250" trigger="hover" content="">
                      <div>
                        <p>例：/coupon/v1/freeze</p>
                      </div>
                      <i slot="reference" class="el-icon-question mg-l-10"></i>
                    </el-popover>
                  </el-form-item>
                  <el-form-item prop="url" label="swagger内部地址">
                    <el-input v-model="importForm.url" class="wd-400" clearable></el-input>
                    <el-popover placement="top-start" width="400" trigger="hover" content="">
                      <div>
                        <p>
                          注意：这里不是swagger文档地址，而是在swagger文档正标题下方的一串链接。目前只支持导入POST方法。
                        </p>
                        <p class="mg-b-10"></p>
                        <p>swagger内部地址示例：http://xxxx.com/v2/api-docs</p>
                      </div>
                      <i slot="reference" class="el-icon-question mg-l-10"></i>
                    </el-popover>
                  </el-form-item>
                  <el-form-item>
                    <el-button type="primary" @click="closeImportDialog()">取消</el-button>
                    <el-button type="primary" @click="importApiConfig()">确认</el-button>
                  </el-form-item>
                </el-form>
              </div>
            </div>
          </el-dialog>

          <!-- 内部请求地址检测提醒弹窗 -->
          <el-dialog
            title="温馨提示"
            :visible.sync="innerHttpsDialogVisible"
            width="30%"
            @close="innerHttpsDialogVisible = false"
          >
            <span>检测到内部请求地址协议为https，请提前和管理员确认</span>
            <span slot="footer" class="dialog-footer">
              <el-button @click="innerHttpsDialogVisible = false">修改</el-button>
              <el-button type="primary" @click="add()">已确认</el-button>
            </span>
          </el-dialog>

          <!-- 回调入参弹窗 -->
          <el-dialog
            title="回调入参"
            :visible.sync="callbackParamDialogVisible"
            width="50%"
            @close="cancelCallbackParamForm()"
          >
            <div class="mg-con-box">
              <div class="mg-edit-box">
                <el-form
                  :model="callbackParamForm"
                  ref="callbackParamForm"
                  :rules="callbackParamFormRules"
                  label-width="150px"
                >
                  <el-form-item prop="name" label="开放平台参数名">
                    <span>CallbackUrl</span>
                  </el-form-item>
                  <el-form-item prop="dataType" label="数据类型">
                    <span>String</span>
                  </el-form-item>
                  <el-form-item prop="isRequire" label="是否必填">
                    <el-select v-model="callbackParamForm.isRequire" placeholder="请选择">
                      <el-option label="是" :value="true" key="1"></el-option>
                      <el-option label="否" :value="false" key="0"></el-option>
                    </el-select>
                  </el-form-item>
                  <el-form-item prop="desc" label="参数说明">
                    <el-input
                      v-model="callbackParamForm.desc"
                      class="wd-400"
                      placeholder="回调URL必须为直接可访问的URL，不允许携带查询串，要求必须为https地址。
                      格式：
                      URL示例值：(需业务研发填写）"
                      clearable
                      type="textarea"
                      :autosize="{ minRows: 2, maxRows: 5 }"
                    ></el-input>
                  </el-form-item>
                  <el-form-item>
                    <el-button type="primary" @click="cancelCallbackParamForm()">取消</el-button>
                    <el-button type="primary" @click="saveCallbackParamForm()">保存</el-button>
                  </el-form-item>
                </el-form>
              </div>
            </div>
          </el-dialog>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script>
import Editor from "@/components/Editor";
import { getMutilBasicDataList } from "@/api/basic";
import { addApiConfig, importApiConfig } from "@/api/apiconfig";
import ElSelectTree from "el-select-tree";
import CallbackEditor from "./components/callback";
export default {
  name: "addApiConfig",
  components: { ElSelectTree, Editor, CallbackEditor },
  data() {
    let checkReadTimeout = (rule, value, callback) => {
      if (!Number.isInteger(value)) {
        callback(new Error("请输入整数"));
      }
      if (value < 1 || value > 60) {
        callback(new Error("超时时间应介于1到60秒之间"));
      }
      callback();
    };
    let checkInteger = (rule, value, callback) => {
      if (!Number.isInteger(value)) {
        callback(new Error("请输入整数"));
      }
      callback();
    };
    return {
      defaultReqProps: {
        value: "indexNum",
        children: "children",
        label: "name"
      },
      defaultRespProps: {
        value: "indexNum",
        children: "children",
        label: "name"
      },
      requestFormRules: {
        innerName: [
          { required: true, message: "请输入内部参数名", trigger: "blur" },
          {
            pattern: /^[0-9a-zA-Z_]{1,}$/,
            message: "参数名只能包含字母、数字或下划线"
          }
        ],
        isPublic: [{ required: true, message: "请选择是否公共参数", trigger: "blur" }],
        name: [
          { required: true, message: "请输入开放平台参数名", trigger: "blur" },
          {
            pattern: /^[0-9a-zA-Z_]{1,}$/,
            message: "参数名只能包含字母、数字或下划线"
          }
        ],
        dataType: [{ required: true, message: "请选择数据类型", trigger: "blur" }],
        isRequire: [{ required: true, message: "请选择是否必填", trigger: "blur" }],
        desc: [{ required: true, message: "请输入参数说明", trigger: "blur" }]
      },
      responseFormRules: {
        innerName: [
          { required: true, message: "请输入内部参数名", trigger: "blur" },
          {
            pattern: /^[0-9a-zA-Z_]{1,}$/,
            message: "参数名只能包含字母、数字或下划线"
          }
        ],
        isPublic: [{ required: true, message: "请选择是否公共参数", trigger: "blur" }],
        name: [
          { required: true, message: "请输入开放开放平台参数名", trigger: "blur" },
          {
            pattern: /^[0-9a-zA-Z_]{1,}$/,
            message: "参数名只能包含字母、数字或下划线"
          }
        ],
        dataType: [{ required: true, message: "请选择数据类型", trigger: "blur" }],
        isRequire: [{ required: true, message: "请选择是否必填", trigger: "blur" }],
        isSensitive: [{ required: true, message: "请选择是否敏感字段", trigger: "blur" }],
        needConvertImgPath: [
          { required: true, message: "请选择是否需转换图片路径", trigger: "blur" }
        ],
        desc: [{ required: true, message: "请输入参数说明", trigger: "blur" }]
      },
      returnCodeFormRules: {
        isPublic: [{ required: true, message: "请选择是否公共", trigger: "blur" }],
        code: [
          { required: true, message: "请输入返回码", trigger: "blur" },
          { validator: checkInteger, trigger: "blur" }
        ],
        innerCode: [
          { required: true, message: "请输入内部返回码", trigger: "blur" },
          { validator: checkInteger, trigger: "blur" }
        ],
        desc: [{ required: true, message: "请输入描述", trigger: "blur" }]
      },
      enumFormRules: {
        name: [{ required: true, message: "请输入枚举名", trigger: "blur" }],
        value: [{ required: true, message: "请输入枚举值", trigger: "blur" }],
        desc: [{ required: true, message: "请输入描述", trigger: "blur" }]
      },
      bizList: [],
      commonParamList: [],
      commomReturnCodeList: [],
      formData: {
        requestType: 1,
        paramType: 1,
        prefix: "https://openapi-midend.mallcoo.net/open",
        contentType: "application/json; charset=utf-8",
        requestParamsList: [],
        responseParamsList: [],
        returnCodeList: [],
        readTimeout: 5,
        bizPath: "Main/",
        isNeedCallback: false
      },
      formRules: {
        bizId: [{ required: true, message: "请选择接口业务类别", trigger: "blur" }],
        useType: [{ required: true, message: "请选择使用属性", trigger: "blur" }],
        apiName: [{ required: true, message: "请输入接口名称", trigger: "blur" }],
        desc: [{ required: true, message: "请输入接口描述", trigger: "blur" }],
        innerApiUrl: [
          { required: true, message: "请输入内部请求地址", trigger: "blur" },
          {
            pattern:
              /^((http|https):\/\/[\w\-_]+([\w\-_]+)+([\w\-\.,@?^=%&:/~\+#]*[\w\-\@?^=%&/~\+#])?)$/,
            message: "请输入正确的内部请求地址"
          }
        ],
        innerApiVersion: [{ required: true, message: "请输入当前版本", trigger: "blur" }],
        apiUrl: [{ required: true, message: "请完善外部请求地址", trigger: "blur" }],
        bizPath: [
          { required: true, message: "请输入业务", trigger: "blur" },
          {
            pattern: /^[\/a-zA-Z0-9]+$/,
            message: "只能输入字母、数字和/"
          }
        ],
        versionPath: [{ required: true, message: "请输入版本", trigger: "blur" }],
        actPath: [
          { required: true, message: "请输入接口名", trigger: "blur" },
          {
            pattern: /^[\/a-zA-Z0-9]+$/,
            message: "只能输入字母、数字和/"
          }
        ],
        requestType: [{ required: true, message: "请选择请求类型", trigger: "blur" }],
        paramType: [{ required: true, message: "请选择数据格式", trigger: "blur" }],
        contentType: [{ required: true, message: "请选择参数类型", trigger: "blur" }],
        requestStr: [{ required: true, message: "请输入请求示例", trigger: "blur" }],
        returnStr: [{ required: true, message: "请输入返回示例", trigger: "blur" }],
        exceptionStr: [{ required: true, message: "请输入异常示例", trigger: "blur" }],
        readTimeout: [
          { required: true, message: "请输入超时时间", trigger: "blur" },
          { type: "number", message: "超时时间必须为数字值", trigger: "blur" },
          { validator: checkReadTimeout, trigger: "blur" }
        ],
        isNeedCallback: [{ required: true, message: "请选择是否存在回调", trigger: "blur" }]
      },
      stepActive: 0,
      // 请求参数相关字段
      requestTreeDataValue: null,
      addRequestChildFlag: false,
      isEditRequestParamFlag: false,
      editRequestRow: {
        innerName: "",
        isPublic: false,
        name: "",
        dataType: "",
        isRequire: false,
        desc: "",
        indexNum: "",
        defaultVal: "",
        needUrlDecoder: false
      },
      parentRequestRow: {},
      requestForm: {
        innerName: "",
        isPublic: false,
        name: "",
        dataType: "",
        isRequire: false,
        desc: "",
        indexNum: "",
        defaultVal: "",
        needUrlDecoder: false
      },
      requestDialogVisible: false,
      requestIndexNum: 1,
      // 返回参数相关字段
      responseTreeDataValue: null,
      responseIndexNum: 1,
      addResponseChildFlag: false,
      isEditResponseParamFlag: false,
      editResponseRow: {
        innerName: "",
        isPublic: false,
        name: "",
        dataType: "",
        isRequire: false,
        isSensitive: false,
        needConvertImgPath: false,
        desc: "",
        indexNum: ""
      },
      parentResponseRow: {},
      responseForm: {
        innerName: "",
        isPublic: false,
        name: "",
        dataType: "",
        isRequire: false,
        isSensitive: false,
        needConvertImgPath: false,
        desc: "",
        indexNum: ""
      },
      responseDialogVisible: false,
      // 返回码相关字段
      returnCodeDialogVisible: false,
      editReturnCodeForm: false,
      editReturnCodeTableIndex: 0,
      returnCodeForm: {
        code: "",
        isPublic: false,
        innerCode: "",
        desc: ""
      },
      // 枚举相关字段
      isEditEnum: false,
      // 正在编辑的枚举index下标
      editActualEnumDataIndex: "",
      actualEnumData: { name: null, enumData: [] },
      requestEnumFormTables: [],
      responseEnumFormTables: [],
      enumCodeDialogVisible: false,
      enumForm: {
        name: "",
        value: "",
        desc: ""
      },
      importDialogVisible: false,
      importForm: {
        url: "",
        methodName: ""
      },
      importFormRules: {
        methodName: [{ required: true, message: "请输入方法uri", trigger: "blur" }],
        url: [{ required: true, message: "请输入swagger文档地址", trigger: "blur" }]
      },
      innerHttpsDialogVisible: false,
      callbackParamForm: {
        type: 1,
        name: "CallbackUrl",
        dataType: "String",
        isRequire: false,
        desc: "",
        isCallbackParam: true
      },
      editCallbackRow: {
        type: 1,
        name: "CallbackUrl",
        dataType: "String",
        isRequire: false,
        desc: "",
        isCallbackParam: true
      },
      isEditCallbackRow: false,
      callbackParamFormRules: {
        isRequire: [{ required: true, message: "请选择是否必填", trigger: "blur" }],
        desc: [{ required: true, message: "请输入参数说明", trigger: "blur" }]
      },
      callbackParamDialogVisible: false,
      hasAddedCallbackParam: false,
      opt: "add"
    };
  },
  created() {},
  mounted() {
    this.getMutilBasicDataList();
  },
  methods: {
    selectBizIdHadle(bizId) {
      let bizItem = this.bizList.find(item => item.id == bizId);
      this.formData.bizName = bizItem.name;
    },
    preCheck() {
      var pattern = /^https/i;
      if (pattern.test(this.formData.innerApiUrl)) {
        this.innerHttpsDialogVisible = true;
      } else {
        this.innerHttpsDialogVisible = false;
        this.add();
      }
    },
    async add() {
      if (this.formData.isNeedCallback) {
        let result = this.$refs.CallbackEditor.validateForm();
        if (!result) {
          return;
        }
        let innerForm = this.$refs.CallbackEditor.form;
        Object.assign(this.formData, innerForm);
      }

      this.generateUrl();
      this.$refs.formData.validate(async valid => {
        if (!valid) {
          return;
        }
        await addApiConfig(this.formData).then(res => {
          let { bizCode, msg } = res.d || {};
          if (bizCode == 1) {
            this.$message.success("成功");
            this.$router.go(-1);
          } else {
            this.$message.error(msg);
          }
        });
      });
    },
    async getMutilBasicDataList() {
      var req = { codeArray: ["1", "2", "3"] };
      await getMutilBasicDataList(req).then(res => {
        let { bizCode, msg, data } = res.d || {};
        if (bizCode == 1) {
          this.bizList = data["1"] || {};
          this.commonParamList = data["2"] || {};
          this.commomReturnCodeList = data["3"] || {};
        } else {
          this.$message.error(msg);
        }
      });
    },
    setStep(e) {
      this.stepActive = e;
    },
    generateUrl() {
      if (
        this.formData.prefix &&
        this.formData.bizPath &&
        this.formData.versionPath &&
        this.formData.actPath
      ) {
        let apiUrl =
          this.formData.prefix +
          "/" +
          this.formData.bizPath +
          "/" +
          this.formData.versionPath +
          "/" +
          this.formData.actPath;
        this.$set(this.formData, "apiUrl", apiUrl);
      } else {
        this.$message.error("请先完善外部请求地址相关信息");
      }
    },
    // 删除请求/返回参数
    findActualRowAndDelete(indexNum, paramsList) {
      let index = paramsList.findIndex(function (item) {
        return item.indexNum == indexNum;
      });

      if (index == -1) {
        for (let param of paramsList) {
          if (param && param.children && param.children.length > 0) {
            this.findActualRowAndDelete(indexNum, param.children);
          }
        }
      } else {
        paramsList.splice(index, 1);
        return;
      }

      return;
    },
    findActualEditRow(indexNum, paramsList) {
      let index = paramsList.findIndex(function (item) {
        return item.indexNum == indexNum;
      });

      if (index == -1) {
        for (let param of paramsList) {
          if (param && param.children && param.children.length > 0) {
            let obj = this.findActualEditRow(indexNum, param.children);
            if (obj) {
              return obj;
            }
          }
        }
      } else {
        return paramsList[index];
      }

      return;
    },
    // 请求参数相关方法 start
    selectRequestPublic() {
      this.requestForm.name = "";
    },
    // 添加请求参数
    showRequestForm() {
      this.requestDialogVisible = true;
      this.addRequestChildFlag = false;
      this.isEditRequestParamFlag = false;
    },
    // 关闭弹窗
    cancelRequestForm() {
      this.requestDialogVisible = false;
      this.addRequestChildFlag = false;
      this.isEditRequestParamFlag = false;
      // 还原默认值
      this.requestForm = this.$options.data().requestForm;
    },
    // 添加/编辑请求参数或子节点
    saveRequestFormTable() {
      this.$refs.requestForm.validate(async valid => {
        if (!valid) {
          return;
        }

        if (this.addRequestChildFlag) {
          // 添加子节点
          if (this.parentRequestRow.hasOwnProperty("children") && this.parentRequestRow.children) {
            let target = JSON.parse(JSON.stringify(this.requestForm));
            this.$set(target, "indexNum", this.requestIndexNum++);
            this.parentRequestRow.children.push(target);
          } else {
            let children = [];
            let target = JSON.parse(JSON.stringify(this.requestForm));
            this.$set(target, "indexNum", this.requestIndexNum++);
            children.push(target);
            this.$set(this.parentRequestRow, "children", children);
          }
        } else {
          if (this.isEditRequestParamFlag) {
            this.$set(this.editRequestRow, "innerName", this.requestForm.innerName);
            this.$set(this.editRequestRow, "name", this.requestForm.name);
            this.$set(this.editRequestRow, "dataType", this.requestForm.dataType);
            this.$set(this.editRequestRow, "isRequire", this.requestForm.isRequire);
            this.$set(this.editRequestRow, "desc", this.requestForm.desc);
            this.$set(this.editRequestRow, "isPublic", this.requestForm.isPublic);
            this.$set(this.editRequestRow, "defaultVal", this.requestForm.defaultVal);
            this.$set(this.editRequestRow, "needUrlDecoder", this.requestForm.needUrlDecoder);
          } else {
            let target = JSON.parse(JSON.stringify(this.requestForm));
            if (target.children == "") {
              target.children = [];
            }
            if (target.enumData == "") {
              target.enumData = [];
            }
            this.$set(target, "indexNum", this.requestIndexNum++);
            this.formData.requestParamsList.push(target);
          }
        }
        // 还原默认值
        this.requestForm = this.$options.data().requestForm;
        this.requestDialogVisible = false;
      });
    },
    deleteRequestRow(row) {
      let indexNum = row.indexNum;
      // 根据indexNum找到真正的行索引
      this.findActualRowAndDelete(indexNum, this.formData.requestParamsList);

      // 删除枚举
      let enumIndex = this.requestEnumFormTables.findIndex(function (item) {
        return item.indexNum == indexNum;
      });
      if (enumIndex >= 0) {
        this.requestEnumFormTables.splice(enumIndex, 1);
      }
      if (row.isCallbackParam) {
        this.hasAddedCallbackParam = false;
        this.callbackParamForm = this.$options.data().callbackParamForm;
      }
    },
    // 打开编辑窗口
    showEditRequestRow(row) {
      // 回调参数
      if (row.isCallbackParam) {
        this.callbackParamForm = { ...row };
        this.callbackParamDialogVisible = true;
        this.isEditCallbackRow = true;
        this.editCallbackRow = this.formData.requestParamsList.find(
          item => item.indexNum == row.indexNum
        );
        return;
      }

      this.requestForm = { ...row };
      this.isEditRequestParamFlag = true;
      this.requestDialogVisible = true;
      // 找到真实的编辑的那一行
      this.editRequestRow = this.findActualEditRow(row.indexNum, this.formData.requestParamsList);
    },
    addRequestChildRow(row) {
      this.parentRequestRow = row;
      this.addRequestChildFlag = true;
      this.requestDialogVisible = true;
    },
    // 请求参数table行上移
    requestFormTableMoveUp(item, index) {
      this.formData.requestParamsList.splice(index - 1, 0, item); // 定位到点击位置的上一行，0即不删除元素，在此位置插入item
      this.formData.requestParamsList.splice(index + 1, 1); // 此时数组中有重复元素，把原来被挤下去的元素删除
    },
    // 请求参数table行下移
    requestFormTableMoveDown(item, index) {
      this.formData.requestParamsList.splice(index + 2, 0, item);
      this.formData.requestParamsList.splice(index, 1);
    },
    // 控制下移按钮的显示于隐藏
    getRequestFormTableFormLength(index) {
      if (index === this.formData.requestParamsList.length - 1) {
        return true;
      } else {
        return false;
      }
    },
    // 返回参数相关方法 start
    showResponseForm() {
      this.responseDialogVisible = true;
      this.addResponseChildFlag = false;
      this.isEditResponseParamFlag = false;
    },
    selectResponsePublic() {
      this.responseForm.name = "";
    },
    showEditResponseRow(row) {
      this.responseForm = { ...row };
      this.isEditResponseParamFlag = true;
      this.responseDialogVisible = true;
      // 找到真实的编辑的那一行
      this.editResponseRow = this.findActualEditRow(row.indexNum, this.formData.responseParamsList);
    },
    // 返回参数table行上移
    responseFormTableMoveUp(item, index) {
      this.formData.responseParamsList.splice(index - 1, 0, item); // 定位到点击位置的上一行，0即不删除元素，在此位置插入item
      this.formData.responseParamsList.splice(index + 1, 1); // 此时数组中有重复元素，把原来被挤下去的元素删除
    },
    // 返回参数table行下移
    responseFormTableMoveDown(item, index) {
      this.formData.responseParamsList.splice(index + 2, 0, item);
      this.formData.responseParamsList.splice(index, 1);
    },
    // 控制下移按钮的显示于隐藏
    getResponseFormTableFormLength(index) {
      if (index === this.formData.responseParamsList.length - 1) {
        return true;
      } else {
        return false;
      }
    },
    cancelResponseForm() {
      this.responseDialogVisible = false;
      this.addResponseChildFlag = false;
      this.isEditResponseParamFlag = false;
      // 还原默认值
      this.responseForm = this.$options.data().responseForm;
    },
    // 添加/编辑返回参数或者子节点
    saveResponseFormTable() {
      this.$refs.responseForm.validate(async valid => {
        if (!valid) {
          return;
        }

        if (this.addResponseChildFlag) {
          // 添加子节点
          if (
            this.parentResponseRow.hasOwnProperty("children") &&
            this.parentResponseRow.children
          ) {
            let target = JSON.parse(JSON.stringify(this.responseForm));
            this.$set(target, "indexNum", this.responseIndexNum++);
            this.parentResponseRow.children.push(target);
          } else {
            let children = [];
            let target = JSON.parse(JSON.stringify(this.responseForm));
            this.$set(target, "indexNum", this.responseIndexNum++);
            children.push(target);
            this.$set(this.parentResponseRow, "children", children);
          }
        } else {
          if (this.isEditResponseParamFlag) {
            this.$set(this.editResponseRow, "innerName", this.responseForm.innerName);
            this.$set(this.editResponseRow, "name", this.responseForm.name);
            this.$set(this.editResponseRow, "dataType", this.responseForm.dataType);
            this.$set(this.editResponseRow, "isRequire", this.responseForm.isRequire);
            this.$set(this.editResponseRow, "desc", this.responseForm.desc);
            this.$set(this.editResponseRow, "isPublic", this.responseForm.isPublic);
            this.$set(this.editResponseRow, "isSensitive", this.responseForm.isSensitive);
            this.$set(
              this.editResponseRow,
              "needConvertImgPath",
              this.responseForm.needConvertImgPath
            );
          } else {
            let target = JSON.parse(JSON.stringify(this.responseForm));
            if (target.children == "") {
              target.children = [];
            }
            if (target.enumData == "") {
              target.enumData = [];
            }
            this.$set(target, "indexNum", this.responseIndexNum++);
            this.formData.responseParamsList.push(target);
          }
        }
        // 还原默认值
        this.responseForm = this.$options.data().responseForm;
        this.responseDialogVisible = false;
      });
    },
    addResponseChildRow(row) {
      this.parentResponseRow = row;
      this.addResponseChildFlag = true;
      this.responseDialogVisible = true;
    },
    deleteResponseRow(row) {
      let indexNum = row.indexNum;
      // 根据indexNum找到真正的行索引
      this.findActualRowAndDelete(indexNum, this.formData.responseParamsList);

      // 删除枚举
      let enumIndex = this.responseEnumFormTables.findIndex(function (item) {
        return item.indexNum == indexNum;
      });
      if (enumIndex >= 0) {
        this.responseEnumFormTables.splice(enumIndex, 1);
      }
    },
    // 返回码相关方法 start
    showReturnCodeForm(row, index) {
      // 打开添加返回码弹窗
      this.returnCodeDialogVisible = true;
      if (row) {
        this.returnCodeForm = { ...row };
        this.editReturnCodeForm = true;
        this.editReturnCodeTableIndex = index;
      }
    },
    cancelReturnCodeForm() {
      // 关闭弹窗，清空returnCodeForm中的值
      this.returnCodeDialogVisible = false;
      // 还原默认值
      this.returnCodeForm = this.$options.data().returnCodeForm;
    },
    selectReturnCodePublic() {
      // 是否公共
      this.returnCodeForm.code = "";
    },
    deleteReturnCodeRow(index) {
      // 删除
      this.formData.returnCodeList.splice(index, 1);
    },
    // 保存返回码
    saveReturnCodeForm() {
      this.$refs.returnCodeForm.validate(async valid => {
        if (!valid) {
          return;
        }

        if (this.editReturnCodeForm) {
          // 编辑
          this.$set(
            this.formData.returnCodeList[this.editReturnCodeTableIndex],
            "code",
            this.returnCodeForm.code
          );
          this.$set(
            this.formData.returnCodeList[this.editReturnCodeTableIndex],
            "innerCode",
            this.returnCodeForm.innerCode
          );
          this.$set(
            this.formData.returnCodeList[this.editReturnCodeTableIndex],
            "isPublic",
            this.returnCodeForm.isPublic
          );
          this.$set(
            this.formData.returnCodeList[this.editReturnCodeTableIndex],
            "desc",
            this.returnCodeForm.desc
          );
        } else {
          // 添加
          let target = JSON.parse(JSON.stringify(this.returnCodeForm));
          this.formData.returnCodeList.push(target);
        }
        // 还原默认值
        this.returnCodeForm = this.$options.data().returnCodeForm;
        this.returnCodeDialogVisible = false;
      });
    },
    // 枚举相关方法 start
    pushRequestEnumFormTables(indexNum) {
      let rowData = this.findActualEditRow(indexNum, this.formData.requestParamsList);
      this.handleRequestNodeClick(rowData);
    },
    pushResponseEnumFormTables(indexNum) {
      let rowData = this.findActualEditRow(indexNum, this.formData.responseParamsList);
      this.handleResponseNodeClick(rowData);
    },
    handleRequestNodeClick(treeData) {
      let indexNum = treeData.indexNum;
      let index = this.requestEnumFormTables.findIndex(function (item) {
        return item.indexNum == indexNum;
      });
      if (index == -1) {
        this.requestEnumFormTables.push(treeData);
      }
    },
    handleResponseNodeClick(treeData) {
      let indexNum = treeData.indexNum;
      let index = this.responseEnumFormTables.findIndex(function (item) {
        return item.indexNum == indexNum;
      });
      if (index == -1) {
        this.responseEnumFormTables.push(treeData);
      }
    },
    showEnumForm(actualEnumDataItem, row, index) {
      this.enumCodeDialogVisible = true;
      this.actualEnumData = actualEnumDataItem;
      if (row) {
        // 编辑
        this.isEditEnum = true;
        this.editActualEnumDataIndex = index;
        this.enumForm = { ...row };
      }
    },
    deleteEnum(type, index, actualEnumDataItem) {
      // type 1-request 2-response
      if (1 == type) {
        actualEnumDataItem.enumData = [];
        this.requestEnumFormTables.splice(index, 1);
      } else {
        actualEnumDataItem.enumData = [];
        this.responseEnumFormTables.splice(index, 1);
      }
    },
    deleteEnumRow(index, actualEnumDataItem) {
      actualEnumDataItem.enumData.splice(index, 1);
    },
    // 保存枚举
    saveEnumForm() {
      this.$refs.enumForm.validate(async valid => {
        if (!valid) {
          return;
        }
        if (this.isEditEnum) {
          // 编辑
          this.$set(
            this.actualEnumData.enumData[this.editActualEnumDataIndex],
            "name",
            this.enumForm.name
          );
          this.$set(
            this.actualEnumData.enumData[this.editActualEnumDataIndex],
            "value",
            this.enumForm.value
          );
          this.$set(
            this.actualEnumData.enumData[this.editActualEnumDataIndex],
            "desc",
            this.enumForm.desc
          );
        } else {
          // 添加
          if (this.actualEnumData.hasOwnProperty("enumData") && this.actualEnumData.enumData) {
            let target = JSON.parse(JSON.stringify(this.enumForm));
            this.actualEnumData.enumData.push(target);
          } else {
            this.$set(this.actualEnumData, "enumData", []);
            let target = JSON.parse(JSON.stringify(this.enumForm));
            this.actualEnumData.enumData.push(target);
          }
        }
        // 还原默认值
        this.enumForm = this.$options.data().enumForm;
        this.enumCodeDialogVisible = false;
      });
    },
    // 关闭添加/编辑枚举弹窗
    cancelEnumForm() {
      this.enumCodeDialogVisible = false;
      this.isEditEnum = false;
      // 还原默认值
      this.enumForm = this.$options.data().enumForm;
    },
    showImportForm() {
      this.importDialogVisible = true;
    },
    closeImportDialog() {
      this.importDialogVisible = false;
      this.importForm.url = "";
    },
    async importApiConfig() {
      var req = {
        swaggerUrl: this.importForm.url,
        methodName: this.importForm.methodName
      };

      this.$refs.importForm.validate(async valid => {
        if (!valid) {
          return;
        }
        await importApiConfig(req).then(res => {
          let { bizCode, msg, data } = res.d || {};
          if (bizCode == 1) {
            if (data.requestParamsList) {
              this.handelRequestParams(data.requestParamsList);
              this.formData.requestParamsList = this.formData.requestParamsList.concat(
                data.requestParamsList
              );
            }
            if (data.responseParamsList) {
              this.handelResponseParams(data.responseParamsList);
              this.formData.responseParamsList = this.formData.responseParamsList.concat(
                data.responseParamsList
              );
            }
            this.importDialogVisible = false;
          } else {
            this.$message.error(msg);
          }
        });
      });
    },
    handelRequestParams(requestParamsList) {
      for (let requestParam of requestParamsList) {
        if (requestParam) {
          this.$set(requestParam, "indexNum", this.requestIndexNum++);
        }
        if (requestParam && requestParam.children && requestParam.children.length > 0) {
          this.handelRequestParams(requestParam.children);
        }
      }
    },
    handelResponseParams(responseParamsList) {
      for (let responseParam of responseParamsList) {
        if (responseParam) {
          this.$set(responseParam, "indexNum", this.responseIndexNum++);
        }
        if (responseParam && responseParam.children && responseParam.children.length > 0) {
          this.handelResponseParams(responseParam.children);
        }
      }
    },
    cancelCallbackParamForm() {
      this.callbackParamDialogVisible = false;
    },
    saveCallbackParamForm() {
      this.$refs.callbackParamForm.validate(async valid => {
        if (!valid) {
          return;
        }

        if (this.isEditCallbackRow) {
          this.$set(this.editCallbackRow, "isRequire", this.callbackParamForm.isRequire);
          this.$set(this.editCallbackRow, "desc", this.callbackParamForm.desc);
        } else {
          this.callbackParamForm.indexNum = this.requestIndexNum;
          this.requestIndexNum++;
          this.formData.requestParamsList.push(this.callbackParamForm);
          this.hasAddedCallbackParam = true;
        }

        this.callbackParamDialogVisible = false;
        this.callbackParamForm = this.$options.data().callbackParamForm;
      });
    },
    showCallbackParamForm() {
      this.callbackParamDialogVisible = true;
    },
    selectNeedCallback(isNeedCallback) {
      if (!isNeedCallback) {
        let index = (this.editCallbackRow = this.formData.requestParamsList.findIndex(function (
          item
        ) {
          return item.isCallbackParam;
        }));
        if (index != -1) {
          this.hasAddedCallbackParam = false;
          this.formData.requestParamsList.splice(index, 1);
        }
      }
    }
  }
};
</script>
<style lang="scss" scoped>
.select-c-title {
  font-weight: bold;
}
.select-c-context {
  padding-left: 28px;
}
.success-over {
  font-size: 18px;
  text-align: center;
  color: #67c23a;
}
</style>
