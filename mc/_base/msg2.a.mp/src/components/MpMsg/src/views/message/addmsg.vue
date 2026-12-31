<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar" v-show="showHead">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="form" :model="form" :rules="rules" label-width="120px" size="large">
            <el-form-item label="选择业务事件" prop="businessevent" style="padding-left: 20px">
              <el-cascader
                :disabled="isDisabledMe || isEdit"
                v-model="form.businessevent"
                :options="eventoptions"
                @change="eventChangeHandle"
                class="wd-300"
              ></el-cascader>
            </el-form-item>
            <el-form-item
              label="消息免打扰"
              prop="extConfig.sendTimeType"
              style="padding-left: 20px"
            >
              <el-radio-group v-model="form.extConfig.sendTimeType" @change="timeTypeHandle">
                <el-radio :label="1">无发送时间段</el-radio>
                <el-radio :label="2">只在此时间段发送</el-radio>
              </el-radio-group>
              <template v-if="form.extConfig.sendTimeType == 2">
                <el-time-picker
                  class="mg-l-10"
                  v-model="form.extConfig.startTime"
                  format="HH:mm"
                  :picker-options="startOptions"
                  placeholder="请选择开始时间"
                >
                </el-time-picker>
                <span class="mg-l-10 mg-r-10">~</span>
                <el-time-picker
                  format="HH:mm"
                  v-model="form.extConfig.endTime"
                  :picker-options="endOptions"
                  placeholder="请选择结束时间"
                >
                </el-time-picker>
              </template>
              <p class="datalist-bottip mg-t-5">
                如选择“只在此时间段发送”，则在发送时间以外的消息，将会延后至指定时间范围内再发送，避免在休息时段打扰用户。例如: 配置为10:00~20:00时，21
                时触发的消息，将在次日10时后发
              </p>
            </el-form-item>
            <div
              v-for="(item, channelindex) in form.eventSendConfigList"
              :key="item.priorityType + Math.random()"
            >
              <el-card class="box-card mg-b-20" v-if="item.isDelete != '1'">
                <div slot="header" class="clearfix">
                  <span class="box-cardtit">{{ ftitle[item.priorityType] }}</span>
                  <el-button
                    icon="el-icon-delete"
                    class="fr"
                    type="danger"
                    v-if="item.priorityType == 2 || item.priorityType == 3"
                    @click="deleteChannelHandle(channelindex)"
                    >删除
                  </el-button>
                </div>
                <el-form-item label="发送渠道" :prop="'eventSendConfigList.'+channelindex+'.channelId'" :rules='{required: true, message: "请选择发送渠道", trigger: "change"}'>
                  <el-select
                    v-model="item.channelId"
                    placeholder="请选择"
                    class="wd-700"
                    @change="channelChangeHandle($event, { channelindex })"
                  >
                    <el-option-group
                      v-for="group in item.channeloptions"
                      :key="group.platformName"
                      :label="`${group.platformName}\xa0\xa0\xa0\xa0\xa0\xa0${group.platformDesc}`"
                      :title="group.platformDesc"
                    >
                      <el-option
                        v-for="item in group.options"
                        :key="item.channelId"
                        :label="`${item.channelName}\xa0\xa0\xa0\xa0\xa0\xa0(${item.channelDesc})`"
                        :title="item.channelDesc"
                        :value="item.channelId"
                        :disabled="item.disabled"
                      >
                      </el-option>
                    </el-option-group>
                  </el-select>
                </el-form-item>
                <el-form-item
                  label="主体小程序"
                  :prop="'eventSendConfigList.'+channelindex+'.appId'" 
                  :rules='{required: true, message: "请选择主体小程序", trigger: "change"}'
                  v-if="item.channelId == 2"
                >
                  <el-select
                    v-model="item.appId"
                    placeholder="请选择"
                    class="wd-300"
                    @change="appletChangeHandle($event, channelindex)"
                  >
                    <el-option
                      v-for="(item, index) in appletoptions"
                      :key="index"
                      :label="`${item.name} (${item.appId}) `"
                      :value="item.appId"
                    >
                    </el-option> </el-select
                ></el-form-item>
                <el-form-item label="" prop="">
                  <div class="clearfix mg-b-20">
                    <span
                      class="fl datalist-title"
                      v-show="
                        (item.channelId == 2 && item.appId) ||
                          (item.channelId && item.channelId != 2)
                      "
                      >已配置的模板</span
                    >
                    <span class="fr"
                      ><el-button
                        type="primary"
                        v-show="
                          (item.channelId == 2 && item.appId) ||
                            (item.channelId && item.channelId != 2)
                        "
                        icon="el-icon-plus"
                        @click="addTplHandle(channelindex)"
                        >添加模板</el-button
                      >
                    </span>
                  </div>
                  <div class="mp-right datalist-toptip" v-if="item.channelId == '2' && item.appId">
                    此业务事件还可添加{{ item.tpllength }}个模板
                    <!-- ，所有业务事件合计还可添加{{
                      item.totalcount
                    }}个模板 -->
                  </div>
                  <el-table
                    class="el-msg-table"
                    :data="item.templateConfigs"
                    stripe
                    v-show="item.channelId == '2' && item.appId"
                    :row-class-name="rowStyleHandle"
                    key="tpla"
                  >
                    <el-table-column prop="title" label="模板标题" width="180"></el-table-column>
                    <el-table-column prop="keywords" label="关键词" width="180"></el-table-column>
                    <el-table-column prop="sysFuncTitle" label="跳转地址"> </el-table-column>
                    <el-table-column prop="templateStatus" label="模板状态">
                      <template slot-scope="{row}">
                        {{ { '-1': '已删除', '1': '正常' }[row.templateStatus] }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="createTime" label="添加时间">
                      <template slot-scope="scope">
                        {{ scope.row.createTime ? parseTime(scope.row.createTime) : "" }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="operation" label="操作">
                      <template slot-scope="scope">
                        <el-button
                          type="text"
                          size="small"
                          @click="editTplHandle(channelindex, scope.$index)"
                          v-show="scope.row.templateStatus !== -1"
                          >编辑</el-button
                        ><el-button
                          type="text"
                          size="small"
                          @click="deleteTplHandle(channelindex, scope.$index)"
                        >
                          删除
                        </el-button>
                      </template>
                    </el-table-column>
                  </el-table>
                  <el-table
                    class="el-msg-table"
                    :data="item.templateConfigs"
                    stripe
                    v-show="item.channelId == '3'"
                    :row-class-name="rowStyleHandle"
                    key="tplb"
                  >
                    <el-table-column prop="title" label="模板标题" width="180"></el-table-column>
                    <el-table-column prop="keywords" label="关键词" width="180"></el-table-column>
                    <el-table-column prop="sysFuncTitle" label="跳转地址"> </el-table-column>
                    <el-table-column prop="templateStatus" label="模板状态">
                      <template slot-scope="{row}">
                        {{ { '-1': '已删除', '1': '正常' }[row.templateStatus] }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="updateTime" label="最后修改时间">
                      <template slot-scope="scope">
                        {{ scope.row.updateTime ? parseTime(scope.row.updateTime) : "" }}
                      </template></el-table-column
                    >
                    <el-table-column prop="operation" label="操作" width="180">
                      <template slot-scope="scope">
                        <el-button
                          type="text"
                          size="small"
                          @click="editTplHandle(channelindex, scope.$index)"
                          v-show="scope.row.templateStatus !== -1"
                          >编辑</el-button
                        >
                        <el-button
                          type="text"
                          size="small"
                          @click="deleteTplHandle(channelindex, scope.$index)"
                        >
                          删除
                        </el-button>
                      </template>
                    </el-table-column>
                  </el-table>
                  <el-table
                    class="el-msg-table"
                    :data="item.templateConfigs"
                    stripe
                    v-if="item.channelId == '4'"
                    :row-class-name="rowStyleHandle"
                    key="tplc"
                  >
                    <el-table-column prop="title" label="模板标题" width="180">
                      <template slot-scope="scope">
                        {{
                          scope.row.title
                            ? inputTransText(
                                labelTransKeyWords(scope.row.title, labelfields),
                                fields
                              )
                            : ""
                        }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="dataMap" label="内容预览" width="180">
                      <template slot-scope="scope">
                        {{
                          scope.row.dataMap
                            ? inputTransText(
                                labelTransKeyWords(scope.row.dataMap, labelfields),
                                fields
                              )
                            : ""
                        }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="createTime" label="添加时间">
                      <template slot-scope="scope">
                        {{ scope.row.createTime ? parseTime(scope.row.createTime) : "" }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="operation" label="操作" width="180">
                      <template slot-scope="scope">
                        <el-button
                          type="text"
                          size="small"
                          @click="editTplHandle(channelindex, scope.$index)"
                          >编辑</el-button
                        >
                        <el-button
                          type="text"
                          size="small"
                          @click="deleteTplHandle(channelindex, scope.$index)"
                        >
                          删除
                        </el-button>
                      </template>
                    </el-table-column>
                  </el-table>

                  <el-table
                    class="el-msg-table"
                    :data="item.templateConfigs"
                    stripe
                    v-if="item.channelId == '5'"
                    :row-class-name="rowStyleHandle"
                    key="tpld"
                  >
                    <el-table-column prop="title" label="模板标题" width="180">
                      <template slot-scope="scope">
                        {{
                          scope.row.title
                            ? inputTransText(
                                labelTransKeyWords(scope.row.title, labelfields),
                                fields
                              )
                            : ""
                        }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="note" label="备注" width="180"> </el-table-column>
                    <el-table-column prop="createTime" label="添加时间">
                      <template slot-scope="scope">
                        {{ scope.row.createTime ? parseTime(scope.row.createTime) : "" }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="operation" label="操作" width="180">
                      <template slot-scope="scope">
                        <el-button
                          type="text"
                          size="small"
                          @click="editTplHandle(channelindex, scope.$index)"
                          >编辑</el-button
                        >
                        <el-button
                          type="text"
                          size="small"
                          @click="deleteTplHandle(channelindex, scope.$index)"
                        >
                          删除
                        </el-button>
                      </template>
                    </el-table-column>
                  </el-table>
                  <el-table
                    class="el-msg-table"
                    :data="item.templateConfigs"
                    stripe
                    v-if="item.channelId == '6'"
                    :row-class-name="rowStyleHandle"
                    key="tpld"
                  >
                    <el-table-column prop="title" label="模板标题" width="180">
                      <template slot-scope="scope">
                        {{
                          scope.row.title
                            ? inputTransText(
                                labelTransKeyWords(scope.row.title, labelfields),
                                fields
                              )
                            : ""
                        }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="mmsTemplateNo" label="彩信模板编号" width="180">
                    </el-table-column>
                    <el-table-column prop="mmsTemplateStatus" label="模板状态" width="180">
                      <template slot-scope="scope">
                        {{ mmsStatus[scope.row.mmsTemplateStatus] }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="createTime" label="添加时间">
                      <template slot-scope="scope">
                        {{ scope.row.createTime ? parseTime(scope.row.createTime) : "" }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="operation" label="操作" width="180">
                      <template slot-scope="scope">
                        <el-button
                          type="text"
                          size="small"
                          @click="editTplHandle(channelindex, scope.$index)"
                          >修改</el-button
                        >
                        <el-button
                          type="text"
                          size="small"
                          @click="deleteTplHandle(channelindex, scope.$index)"
                        >
                          删除
                        </el-button>
                      </template>
                    </el-table-column>
                  </el-table>
                  <el-table
                    class="el-msg-table"
                    :data="item.templateConfigs"
                    stripe
                    v-if="item.channelId == '7'"
                    :row-class-name="rowStyleHandle"
                    key="tpld"
                  >
                    <el-table-column prop="title" label="模板标题">
                      <template slot-scope="scope">
                        {{
                          scope.row.title
                            ? inputTransText(
                                labelTransKeyWords(scope.row.title, labelfields),
                                fields
                              )
                            : ""
                        }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="messageType" label="模板类型">
                      <template slot-scope="scope">
                        <span>{{ { 2: '文字消息', 3: '图片消息', 1: '图文消息'}[scope.row.messageType] }}</span>
                      </template>
                    </el-table-column>
                    <el-table-column prop="templateStatus" label="模板状态">
                      <template slot-scope="{row}">
                        {{ { '-1': '已删除', '1': '正常' }[row.templateStatus] }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="createTime" label="添加时间">
                      <template slot-scope="scope">
                        {{ scope.row.createTime ? parseTime(scope.row.createTime) : "" }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="operation" label="操作" width="180">
                      <template slot-scope="scope">
                        <el-button
                          type="text"
                          size="small"
                          @click="editTplHandle(channelindex, scope.$index)"
                          >编辑</el-button
                        >
                        <el-button
                          type="text"
                          size="small"
                          @click="deleteTplHandle(channelindex, scope.$index)"
                        >
                          删除
                        </el-button>
                      </template>
                    </el-table-column>
                  </el-table>
                  <el-table
                    class="el-msg-table"
                    :data="item.templateConfigs"
                    stripe
                    v-if="item.channelId == '8'"
                    :row-class-name="rowStyleHandle"
                    key="tpld"
                  >
                    <el-table-column prop="title" label="模板标题" width="200">
                      <template slot-scope="scope">
                        {{
                          scope.row.title
                            ? inputTransText(
                                labelTransKeyWords(scope.row.title, labelfields),
                                fields
                              )
                            : ""
                        }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="messageType" label="消息类型" width="120">
                      <template slot-scope="scope">
                        {{ messageTypeStatus[scope.row.messageType] }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="sysFuncTitle" label="跳转地址" width="180">
                    </el-table-column>
                    <el-table-column prop="createTime" label="添加时间">
                      <template slot-scope="scope">
                        {{ scope.row.createTime ? parseTime(scope.row.createTime) : "" }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="operation" label="操作" width="180">
                      <template slot-scope="scope">
                        <el-button
                          type="text"
                          size="small"
                          @click="editTplHandle(channelindex, scope.$index)"
                          >编辑</el-button
                        >
                        <el-button
                          type="text"
                          size="small"
                          @click="deleteTplHandle(channelindex, scope.$index)"
                        >
                          删除
                        </el-button>
                      </template>
                    </el-table-column>
                  </el-table>
                  <el-table
                    class="el-msg-table"
                    :data="item.templateConfigs"
                    stripe
                    v-if="item.channelId == '9'"
                    :row-class-name="rowStyleHandle"
                    key="tpld"
                  >
                    <el-table-column prop="title" label="模板标题" width="600">
                      <template slot-scope="scope">
                        {{
                          scope.row.title
                            ? inputTransText(
                                labelTransKeyWords(scope.row.title, labelfields),
                                fields
                              )
                            : ""
                        }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="createTime" label="添加时间">
                      <template slot-scope="scope">
                        {{ scope.row.createTime ? parseTime(scope.row.createTime) : "" }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="operation" label="操作" width="180">
                      <template slot-scope="scope">
                        <el-button
                          type="text"
                          size="small"
                          @click="editTplHandle(channelindex, scope.$index)"
                          >编辑</el-button
                        >
                        <el-button
                          type="text"
                          size="small"
                          @click="deleteTplHandle(channelindex, scope.$index)"
                        >
                          删除
                        </el-button>
                      </template>
                    </el-table-column>
                  </el-table>
                  <el-table
                    class="el-msg-table"
                    :data="item.templateConfigs"
                    stripe
                    v-if="item.channelId == '10'"
                    :row-class-name="rowStyleHandle"
                    key="tpld"
                  >
                    <el-table-column prop="title" label="模板标题" width="600">
                      <template slot-scope="scope">
                        {{
                          scope.row.title
                            ? inputTransText(
                                labelTransKeyWords(scope.row.title, labelfields),
                                fields
                              )
                            : ""
                        }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="createTime" label="添加时间">
                      <template slot-scope="scope">
                        {{ scope.row.createTime ? parseTime(scope.row.createTime) : "" }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="operation" label="操作" width="180">
                      <template slot-scope="scope">
                        <el-button
                          type="text"
                          size="small"
                          @click="editTplHandle(channelindex, scope.$index)"
                          >编辑</el-button
                        >
                        <el-button
                          type="text"
                          size="small"
                          @click="deleteTplHandle(channelindex, scope.$index)"
                        >
                          删除
                        </el-button>
                      </template>
                    </el-table-column>
                  </el-table>
                  <el-table
                    class="el-msg-table"
                    :data="item.templateConfigs"
                    stripe
                    v-if="item.channelId == '11'"
                    :row-class-name="rowStyleHandle"
                    key="tpld"
                  >
                    <el-table-column prop="title" label="模板标题" width="600">
                      <template slot-scope="scope">
                        {{
                          scope.row.title
                            ? inputTransText(
                                labelTransKeyWords(scope.row.title, labelfields),
                                fields
                              )
                            : ""
                        }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="createTime" label="添加时间">
                      <template slot-scope="scope">
                        {{ scope.row.createTime ? parseTime(scope.row.createTime) : "" }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="operation" label="操作" width="180">
                      <template slot-scope="scope">
                        <el-button
                          type="text"
                          size="small"
                          @click="editTplHandle(channelindex, scope.$index)"
                          >编辑</el-button
                        >
                        <el-button
                          type="text"
                          size="small"
                          @click="deleteTplHandle(channelindex, scope.$index)"
                        >
                          删除
                        </el-button>
                      </template>
                    </el-table-column>
                  </el-table>
                  <el-table
                    class="el-msg-table"
                    :data="item.templateConfigs"
                    stripe
                    v-if="item.channelId == '12'"
                    :row-class-name="rowStyleHandle"
                    key="tpld"
                  >
                    <el-table-column prop="title" label="模板标题" width=""></el-table-column>
                    <el-table-column prop="templateName" label="话术模板标题" width="">
                      <template slot-scope="{ row }">
                        <span>{{ row.keywords?row.keywords.split('##')[0]:'' }}</span>
                      </template>
                    </el-table-column>
                    <el-table-column prop="smsTemplateName" label="短信模板标题" width="">
                      <template slot-scope="{ row }">
                        <span>{{ row.keywords?row.keywords.split('##')[1]:'' }}</span>
                      </template>
                    </el-table-column>
                    <el-table-column prop="createTime" label="添加时间">
                      <template slot-scope="scope">
                        {{ scope.row.createTime ? parseTime(scope.row.createTime) : "" }}
                      </template>
                    </el-table-column>
                    <el-table-column prop="operation" label="操作" width="">
                      <template slot-scope="scope">
                        <el-button
                          type="text"
                          size="small"
                          @click="editTplHandle(channelindex, scope.$index)"
                          >编辑</el-button
                        >
                        <el-button
                          type="text"
                          size="small"
                          @click="deleteTplHandle(channelindex, scope.$index)"
                        >
                          删除
                        </el-button>
                      </template>
                    </el-table-column>
                  </el-table>
                  <div
                    class="mp-left datalist-bottip pd-t-5 mg-t-5"
                    v-show="
                      (item.channelId == 2 && item.appId) || (item.channelId && item.channelId != 2)
                    "
                  >
                    <p v-for="(word, index) in item.bottip" :key="index">{{ word }}</p>
                  </div>
                </el-form-item>
              </el-card>
            </div>
            <div>
              <div class="card-bottom mg-b-20" style="padding: 0px 140px">
                <div
                  class="card-bottom-button mp-center mg-t-30 pd-b-20"
                  v-if="form.eventSendConfigList.length"
                >
                  <div class="mg-r-120">
                    <el-button
                      type="primary"
                      icon="el-icon-plus"
                      size="medium"
                      class="el-pay-button"
                      @click="addChannelHandle(2)"
                      :disabled="isDisablePay || (form.eventSendConfigList[0].channelId === 7)"
                    >
                      添加补偿发送渠道
                    </el-button>
                    <p class="datalist-bottip pd-t-5">
                      添加后如首选渠道任意模板发送失败，则将尝试通过补偿渠道向该用户再次发送消息
                    </p>
                  </div>

                  <div>
                    <el-button
                      type="primary"
                      icon="el-icon-plus"
                      size="medium"
                      class="el-work-button"
                      @click="addChannelHandle(3)"
                      :disabled="isDisableWork || (form.eventSendConfigList[0].channelId === 7)"
                    >
                      添加并行发送渠道
                    </el-button>
                    <p class="datalist-bottip pd-t-5">
                      无论第一发送渠道发送结果成功与否，都通过并行发送渠道给用户同时发送消息
                    </p>
                  </div>
                </div>
              </div>
              <div v-show="showBottom">
                <div style="padding: 0px 140px" class="page-op-btn" v-if="ispage">
                  <el-button
                    type="primary"
                    @click.prevent="onSubmit"
                    :disabled="isDisabled"
                    size="medium"
                    >提交</el-button
                  >
                  <el-button @click="cancelHandler" size="medium">取消</el-button>
                </div>

                <div style="text-align: right; padding-top: 20px" class="page-op-btn" v-else>
                  <el-button @click="cancelHandler" size="medium">取消</el-button>
                  <el-button
                    type="primary"
                    @click.prevent="onSubmit"
                    :disabled="isDisabled"
                    size="medium"
                  >
                    确定
                  </el-button>
                </div>
              </div>
            </div>
          </el-form>
        </div>
      </div>
    </div>
    <AddSubTpl
      ref="addSubtplCom"
      :iscross="iscross"
      :eventId="form.eventId"
      :channelId="channelId"
      :mallID="mallID || mallId"
      @getInfo="getInfo"
      @closeDialog="closeDialog"
      :baseargs="baseargs"
      :eventargs="eventargs"
    />
    <AiautoTpl
      ref="aiautotplCom"
      :iscross="iscross"
      @getInfo="getInfo"
      @closeDialog="closeDialog"
      :isEditMsg="isEditMsg"
      :appletoptions="appletoptions"
      :baseargs="baseargs"
      :eventargs="eventargs"
      :mallID="mallID || mallId"
      :isAioutcallChannel="isAioutcallChannel"
      :channelId="channelId"
    />
    <EditSubTpl
      ref="subtplCom"
      :iscross="iscross"
      @getInfo="getInfo"
      @closeDialog="closeDialog"
      :isEditSub="isEditSub"
      :eventId="form.eventId"
      :mallID="mallID || mallId"
      :channelId="channelId"
      :baseargs="baseargs"
      :eventargs="eventargs"
    />
    <TemTpl
      ref="temtplCom"
      :iscross="iscross"
      @getInfo="getInfo"
      @closeDialog="closeDialog"
      :isEditTem="isEditTem"
      :eventId="form.eventId"
      :channelId="channelId"
      :mallID="mallID || mallId"
      :appletoptions="appletoptions"
      :baseargs="baseargs"
      :eventargs="eventargs"
    />
    <MmsTpl
      ref="mmstplCom"
      :iscross="iscross"
      @getInfo="getMmsInfo"
      @closeDialog="closeDialog"
      :isEditMsg="isEditMsg"
      :sysOption="msgSysOption"
      :appletoptions="appletoptions"
      :baseargs="baseargs"
      :eventargs="eventargs"
      :mallID="mallID || mallId"
    />
    <MsgTpl
      ref="msgtplCom"
      :iscross="iscross"
      @getInfo="getInfo"
      @closeDialog="closeDialog"
      :isEditMsg="isEditMsg"
      :sysOption="msgSysOption"
      :appletoptions="appletoptions"
      :baseargs="baseargs"
      :eventargs="eventargs"
      :mallID="mallID || mallId"
      :smsAccountType="smsAccountType"
    />
    <EmailTpl
      ref="emailtplCom"
      @getInfo="getInfo"
      @closeDialog="closeDialog"
      :baseargs="baseargs"
      :eventargs="eventargs"
      :emailoptions="emailoptions"
      :mallID="mallID || mallId"
    />
    <InnerMsgTpl
      ref="innerMsgTplCom"
      :iscross="iscross"
      @getInfo="getInnerInfo"
      @closeDialog="closeDialog"
      :isEditTem="isEditTem"
      :eventId="form.eventId"
      :channelId="channelId"
      :mallID="mallID || mallId"
      :appletoptions="appletoptions"
      :baseargs="baseargs"
      :eventargs="eventargs"
    />
    <QWCustomTpl
      ref="QWCustomTpl"
      :iscross="iscross"
      @getInfo="getQWCustominfo"
      @closeDialog="closeDialog"
      :isEditTem="isEditTem"
      :eventId="form.eventId"
      :channelId="channelId"
      :mallID="mallID || mallId"
      :appletoptions="appletoptions"
      :baseargs="baseargs"
      :eventargs="eventargs"
    />
    <QWToMoments
      ref="QWToMoments"
      :iscross="iscross"
      @getInfo="getQWCustominfo"
      @closeDialog="closeDialog"
      :isEditTem="isEditTem"
      :eventId="form.eventId"
      :channelId="channelId"
      :mallID="mallID || mallId"
      :appletoptions="appletoptions"
      :baseargs="baseargs"
      :eventargs="eventargs"
    />    
    <MsgGroupTpl
      ref="msgGroupTplCom"
      :iscross="iscross"
      @getInfo="getInnerInfo"
      @closeDialog="closeDialog"
      :isEditTem="isEditTem"
      :eventId="form.eventId"
      :channelId="channelId"
      :mallID="mallID || mallId"
      :appletoptions="appletoptions"
      :baseargs="baseargs"
      :eventargs="eventargs"
    />

  </div>
</template>

<script>
import { mapGetters } from "vuex";
import "@/components/MpMsgShared/utils/iconfont.js";
import AddSubTpl from "../../components/AddSubTpl";
import EditSubTpl from "../../components/EditSubTpl";
import TemTpl from "../../components/TemTpl";
import MsgTpl from "../../components/MsgTpl";
import QWCustomTpl from "../../components/QWCustomTpl";
import QWToMoments from "../../components/QWToMoments";
import MmsTpl from "../../components/MmsTpl";
import EmailTpl from "../../components/EmailTpl";
import InnerMsgTpl from "../../components/InnerMsgTpl";
import AiautoTpl from "../../components/AIautoTpl.vue"
import MsgGroupTpl from "../../components/MsgGroupTpl.vue"
import { getRes } from "../../api/system";
import {
  getMiniAppList,
  getBaseEventArgs,
  getArgByEventId,
  getChannels,
  getModuleEventByMall,
  getEventAllConfig,
  saveSendConfig,
  getMiniPriTempCount
} from "../../api/message";
import { param2Obj, parseTime } from "@/components/MpMsgShared/utils";
import {
  inputTransText,
  labelTransKeyWords,
  getFieldsHandle,
} from "@/components/MpMsgShared/utils/message";

const mmsStatus = {
  '-3': '审核失败',
  '-2': '失效',
  '-1': '审核失败',
  '0': '审核中',
  '1': '审核中',
  '2': '审核通过'
}
export default {
  components: {
    AddSubTpl,
    EditSubTpl,
    TemTpl,
    MsgTpl,
    EmailTpl,
    MmsTpl,
    InnerMsgTpl,
    QWCustomTpl,
    QWToMoments,
    AiautoTpl,
    MsgGroupTpl,
  },
  props: {
    emailoptions: {
      type: Object,
      default: () => ({})
    },
    //是在页面中使用还是在弹框中使用
    ispage: {
      type: Boolean,
      default: true
    },
    //是否在跨站点中使用
    iscross: {
      type: Boolean,
      default: false
    },
    //页面的话这个值必须要传null
    mopts: {
      type: Object,
      default: () => ({ moduleId: "", eventId: "", route: "" })
    },
    mallID: {
      type: String | Number,
      default: ""
    },
    //是否禁止业务事件下拉框
    isDisabledMe: {
      type: Boolean,
      default: false
    },
    //是否禁止业务事件下拉框
    isSubmitNow: {
      type: Boolean,
      default: true
    },
    //是否去掉业务事件下拉框里的主动推送选项
    showHide: {
      type: Boolean,
      default: false
    },
    showHead: {
      type: Boolean,
      default: true
    },
    showBottom: {
      type: Boolean,
      default: true
    }
  },
  computed: {
    ...mapGetters(["mallId"]),
    startOptions() {
      let { endTime } = this.form.extConfig;
      if (endTime) {
        let end = new Date(endTime).getTime() - 60 * 1000;
        endTime = new Date(end);
      }
      return {
        selectableRange: `00:00:00-${endTime ? endTime : "23:59:59"}`
      };
    },
    endOptions() {
      let { startTime } = this.form.extConfig;
      if (startTime) {
        let start = new Date(startTime).getTime() + 60 * 1000;
        startTime = new Date(start);
      }
      return {
        selectableRange: `${startTime ? startTime : "00:00:00"}-23:59:59`
      };
    }
  },
  data() {
    const validateTime = (rule, value, callback) => {
      let { startTime, endTime, sendTimeType } = this.form.extConfig;
      if (value == "") {
        callback(new Error("请选择消息发送时段"));
      } else if (sendTimeType == 2 && (!startTime || !endTime)) {
        callback(new Error("请选择开始和结束时间"));
      } else {
        callback();
      }
    };
    return {
      mmsStatus,
      messageTypeStatus: {
        1: "图文消息",
        2: "文字消息",
        3: "图片消息"
      },
      fname: { 1: "first", 2: "pay", 3: "work" },
      ftitle: { 1: "首选发送渠道", 2: "补偿发送渠道", 3: "并行发送渠道" },
      isDisabled: false,
      //发送渠道（获取系统跳转地址的默认选项专用）
      channelId: "",
      form: {
        businessevent: [],
        eventId: "",
        moduleId: "",
        extConfig: { sendTimeType: 1, startTime: '1970-01-01 10:00:00', endTime: '1970-01-01 20:00:00' },
        first: { channelId: "", appId: "", templateConfigs: [] },
        pay: { channelId: "", appId: "", templateConfigs: [] },
        work: { channelId: "", appId: "", templateConfigs: [] },
        eventSendConfigList: []
      },
      channelIdObj: {},
      appIdObj: {},
      //一个渠道可以设置的模板数量
      totalCanSetTempCount: "",
      //当前小程序剩余可配置私有模板数量
      surplusMiniTempCount: 0,
      firstAddTpl: {
        channelId: "",
        appId: "",
        priorityType: 1,
        templateConfigs: [],
        channeloptions: [],
        bottip: ""
      },
      //添加补偿发送渠道模板
      payAddTpl: {
        channelId: "",
        appId: "",
        priorityType: 2,
        templateConfigs: [],
        channeloptions: [],
        bottip: ""
      },
      //添加并行发送渠道模板
      workAddTpl: {
        channelId: "",
        appId: "",
        priorityType: 3,
        templateConfigs: [],
        channeloptions: [],
        toptip: "",
        bottip: ""
      },
      //主体小程序appId
      appId: "",
      //并行发送渠道按钮
      isDisableWork: false,
      //补偿发送渠道按钮
      isDisablePay: false,
      //是否是编辑订阅消息模板选择和配置,不是编辑就是添加
      isEditSub: false,
      //是否是编辑模板消息模板选择和配置,不是编辑就是添加
      isEditTem: false,
      //是否是编辑短信
      isEditMsg: false,
      //是否显示模板消息选择
      isShowTemTpl: false,
      //是否显示短信模板选择
      isShowMessageTpl: false,
      //业务事件
      eventoptions: [],

      //发送渠道
      channeloptions: [],
      //编辑的时候copy的一份配置数据(已存在未删除的和标记已删除的数据)
      eventSendConfigListCopy: [],
      //主体小程序
      appletoptions: [],
      channelindex: 0,
      templateConfigsindex: 0,
      isEdit: false,
      eventId: 1,
      baseargs: [],
      eventargs: [],
      fields: [],
      labelfields: [],
      msgSysOption: [
        // { value: -1, text: "默认详情", show: false },
        { value: 0, text: "无", show: false },
        { value: 1, text: "系统功能页面选择", show: true },
        { value: 2, text: "自定义地址输入（仅限场内域名页面）", show: true },
        { value: 3, text: "小程序跳转", show: false }
      ],
      rules: {
        businessevent: [{ required: true, message: "请选择业务事件", trigger: "change" }],
        "extConfig.sendTimeType": [
          {
            validator: validateTime,
            required: true,
            trigger: "blur"
          }
        ],
        "first.channelId": [{ required: true, message: "请选择发送渠道", trigger: "change" }],
        "first.appId": [{ required: true, message: "请选择主体小程序", trigger: "change" }],
        "pay.channelId": [{ required: true, message: "请选择发送渠道", trigger: "change" }],
        "pay.appId": [{ required: true, message: "请选择主体小程序", trigger: "change" }],
        "work.channelId": [{ required: true, message: "请选择发送渠道", trigger: "change" }],
        "work.appId": [{ required: true, message: "请选择主体小程序", trigger: "change" }]
      },
      isAioutcallChannel: false,
      smsAccountType: 0,
    };
  },
  async mounted() {
    //&moduleId=4&eventId=8
    //&moduleId=2&eventId=1
    //this.getRes();

    await this.getMiniAppList();
    await this.getChannels();
    await this.getModuleEventByMall();

    //编辑的时候获取编辑数据
    this.getEventAllConfig();

    // this.getArgByEventId();
    //this.getArgs();
  },
  methods: {
    parseTime,
    inputTransText,
    labelTransKeyWords,

    timeTypeHandle(val) {
      if (val == 1) {
        this.form.extConfig.startTime = "1970-01-01 10:00:00";
        this.form.extConfig.endTime = "1970-01-01 20:00:00";
      }
    },
    countHandle(totalCanSetTempCount, surplusMiniTempCount, isEditQuery) {
      let { eventSendConfigList } = this.form;

      //总共
      let arr = eventSendConfigList.filter(config => config.isDelete != 1 && config.channelId == 2);
      let tplarr = arr.reduce(
        (total, item) =>
          total.length ? total.templateConfigs.concat(item.templateConfigs) : item.templateConfigs,
        []
      );

      eventSendConfigList.forEach((item, channelindex) => {
        if (item.channelId == 2) {
          //单个渠道下面的模板数量
          item.tpllength =
            totalCanSetTempCount -
            item.templateConfigs.filter(config => config.isDelete != 1).length;
          item.totalcount = isEditQuery
            ? surplusMiniTempCount
            : surplusMiniTempCount - tplarr.length;
        }
      });

      this.form.eventSendConfigList = [...eventSendConfigList];
    },
    rowStyleHandle({ row }) {
      let { isDelete } = row;
      if (isDelete == 1) {
        return "isDelete-row";
      }
      return "";
    },
    getEventAllConfig(selectmoduleId, selecteventId) {
      let moduleId = "";
      let eventId = "";
      let _moduleLabel = "";
      let _eventLabel = "";
      let _route = this.$route.query.route || "";
      let { mallId, mallID, mopts } = this;
      mallId = mallID ? mallID : mallId;
      if (selecteventId) {
        moduleId = selectmoduleId;
        eventId = selecteventId;
      } else {
        let { moduleId: urlmoduleId, eventId: urleventId, route, moduleLabel, eventLabel } =
          mopts || param2Obj(location.href);
        moduleId = +urlmoduleId || "";
        eventId = +urleventId || "";
        if (route) {
          _route = route;
        }
        _moduleLabel = moduleLabel;
        _eventLabel = eventLabel;
      }

      this.smsAccountType = mopts?.smsAccountType || param2Obj(location.href).smsAccountType || 0

      this.form.moduleId = moduleId;
      this.form.eventId = eventId;

      this.isEdit = eventId || _eventLabel ? true : false;
      //编辑的时候初始化按钮
      this.isDisableWork = moduleId ? true : false;
      this.isDisablePay = moduleId ? true : false;

      let data = {
        eventId,
        mallId,
        route: _route,
        moduleLabel: _moduleLabel,
        eventLabel: _eventLabel
      };

      if (!selecteventId && !eventId && !_eventLabel) {
        this.getBaseEventArgs();
        return;
      }
      getEventAllConfig(data).then(res => {
        let { m, d } = res;

        if (m == 1) {
          let { fname, channeloptions } = this;
          let {
            eventSendConfigList = [],
            totalCanSetTempCount,
            surplusMiniTempCount,
            extConfig,
            moduleId,
            eventId
          } = d;
          
          let { startTime = "", endTime = "" } = extConfig;
          let time = startTime && endTime ? [startTime, endTime] : "";
          this.form.extConfig = { ...extConfig, time };
          this.form.moduleId = moduleId;
          this.form.eventId = eventId;
          eventSendConfigList = eventSendConfigList ? eventSendConfigList : [];

          //没有配置的业务事件
          if (!eventSendConfigList.length) {
            this.form.businessevent = [0, moduleId, eventId];
            this.eventChangeHandle([0, moduleId, eventId]);
            this.getBaseEventArgs();
            return;
          }
          this.form.businessevent = moduleId ? [1, moduleId, eventId] : "";

          totalCanSetTempCount = totalCanSetTempCount ? totalCanSetTempCount : 5;
          surplusMiniTempCount = surplusMiniTempCount ? surplusMiniTempCount : 50;

          this.totalCanSetTempCount = totalCanSetTempCount;
          this.surplusMiniTempCount = surplusMiniTempCount;
          // this.form.eventSendConfigList = eventSendConfigList
          //   ? _.cloneDeep(eventSendConfigList)
          //   : [];

          //发送渠道options合并,方便查找channelRemark
          let channelarr = channeloptions.reduce(
            (total, item) => (total ? total.concat(item.options) : item.options),
            []
          );

          //排序
          eventSendConfigList.sort(function(a, b) {
            return a.priorityType - b.priorityType;
          });
          //初始化不同发送渠道里的发送渠道和主体小程序校验
          eventSendConfigList &&
            eventSendConfigList.forEach((item, channelindex) => {
              let type = item.priorityType,
                field = fname[type];
              item.channeloptions = [...channeloptions];
              item.ids = item.templateConfigs.reduce(
                (total, second) => (total.length ? [total.id].concat(second.id) : [second.id]),
                []
              );

              //编辑页面的时候,备份已配置的模板
              item[`${type}-${item.channelId}-${item.appId}`] = _.cloneDeep(item);
              this.channelIdObj[channelindex] = item.channelId;
              this.appIdObj[channelindex] = item.appId;
              this.form[field].channelId = item.channelId;
              this.form[field].appId = item.appId;
              //初始化channelRemark
              channelarr.forEach(channel => {
                if (item.channelId == channel.channelId) {
                  item.bottip = channel.channelRemark.split("||");
                }
              });
              if(item.channelId === 12) {
                this.isAioutcallChannel = true
              }
            });
          this.form.eventSendConfigList = [...eventSendConfigList];
          this.isDisableAddHandle();
          this.muHandle();
          this.countHandle(totalCanSetTempCount, surplusMiniTempCount, true);

          // this.eventSendConfigListCopy = eventSendConfigList
          //   ? _.cloneDeep(eventSendConfigList)
          //   : [];
          this.getBaseEventArgs();
        }
      });
    },
    //获取业务事件
    getModuleEventByMall() {
      return new Promise((resolve, reject) => {
        let { mallId, mallID, mopts } = this;
        mallId = mallID ? mallID : mallId;
        let { urlmoduleId } = mopts || param2Obj(location.href);
        let _moduleId = this.$route.query.moduleId || urlmoduleId || "";
        let _route = this.$route.query.route || "";
        if(this.mopts?.route) _route = this.mopts.route

        let data = { mallId, showHide: this.showHide, route: _route };

        getModuleEventByMall(data).then(res => {
          let { m, d, e } = res;
          if (m == 1) {
            let eventoptions = [
              { value: 0, label: "未配置", children: [] },
              { value: 1, label: "已配置", children: [] }
            ];
            let arr = d.filter(item => item.sendConfigId);
            let noarr = d.filter(item => !item.sendConfigId);
            let configed = this.moduleEventHandle(arr);
            let noconfiged = this.moduleEventHandle(noarr);
            eventoptions[0].children = noconfiged;
            eventoptions[1].children = configed;
            this.eventoptions = eventoptions;
            resolve();
          } else {
            reject();
          }
        });
      });
    },
    moduleEventHandle(data) {
      let obj = {};
      data.forEach(item => {
        let { modelId, moduleName, sendConfigId, sendConfigVersion } = item;
        let { eventId: value, eventName: label } = item;
        if (obj[item.modelId]) {
          obj[item.modelId].children.push({
            value,
            label,
            sendConfigId,
            sendConfigVersion
          });
        } else {
          obj[modelId] = { value: modelId, label: moduleName };
          obj[modelId].children = [{ value, label, sendConfigId, sendConfigVersion }];
        }
      });
      return Object.values(obj);
    },
    //获取发送渠道
    getChannels() {
      return new Promise((resolve, reject) => {
        let { mallId, mallID } = this;
        mallId = mallID ? mallID : mallId;
        const channelSpecialTypes = this.isActiveNotice ? [0, 1] : [0];
        getChannels({ mallId, channelSpecialTypes }).then(res => {
          let { m, d, e } = res,
            obj = {};
          if (m == 1) {
            d.forEach(item => {
              let { platformId, platformName, platformDesc, platformSort } = item;
              if (obj[item.platformId]) {
                obj[item.platformId].options.push({
                  ...item,
                  disabled: false
                });
              } else {
                obj[platformId] = { platformId, platformName, platformDesc, platformSort };
                obj[platformId].options = [{ ...item, disabled: false }];
              }
            });
            this.channeloptions = Object.values(obj);
            this.channeloptions.sort((a, b) => a.platformSort - b.platformSort);
            console.log(this.channeloptions);
            resolve();
          } else {
            reject();
          }
        });
      });
    },

    //业务事件切换
    eventChangeHandle(val) {
      let [configId, moduleId, eventId] = val;
      this.form.moduleId = moduleId;
      this.form.eventId = eventId;
      if (configId == 0) {
        this.form.eventSendConfigList = [];
        this.eventSendConfigListCopy = [];
        this.addChannelHandle(1);
      }
      if (configId == 1) {
        this.getEventAllConfig(moduleId, eventId);
      }
      this.isDisableAddHandle();
      this.getArgByEventId();
    },
    //发送渠道下拉框
    channelChangeHandle(val, { channelindex }) {
      this.isAioutcallChannel = val === 12
      let { eventSendConfigList } = this.form;
      let { channeloptions, fname, isEdit, appletoptions } = this;
      let { priorityType, channelId, appId, isDelete } = eventSendConfigList[channelindex];
      let field = fname[priorityType];
      let key = `${priorityType}-${channelId}-${appId}`;
      this.form[field].channelId = channelId;
      this.form[field].appId = "";
      this.form.eventSendConfigList[channelindex].appId = "";

      if (appletoptions.length == 1 && val == 2) {
        let appId = appletoptions[0].appId;
        this.form[field].appId = appId;
        this.form.eventSendConfigList[channelindex].appId = appId;
        this.getMiniPriTempCount(appId);
      }

      if (!isEdit) {
        this.form.eventSendConfigList[channelindex].channelId = val;
        this.form.eventSendConfigList[channelindex].templateConfigs = [];
      } else {
        //编辑的时候删除已存在的数据只是添加标识，不能从eventSendConfigListCopy删除
        if (isDelete === 0) {
          let newlist = _.cloneDeep(eventSendConfigList[channelindex]);
          newlist.ids = [];
          newlist.isDelete = ""; //必须置空
          newlist.sendConfigId = ""; //新增的sendConfigId要置为空就视为新增
          //newlist.channelId=val;
          newlist.templateConfigs = [];

          //之前的数据被标识为删除
          eventSendConfigList[channelindex].isModify = true;
          eventSendConfigList[channelindex].isDelete = 1;

          eventSendConfigList[channelindex].channelId = this.channelIdObj[channelindex];
          eventSendConfigList[channelindex].appId = this.appIdObj[channelindex];
          eventSendConfigList.splice(channelindex, 0, newlist);
        }

        //编辑的时候不是已存在的渠道(新增的渠道),切换发送渠道，可以把eventSendConfigListCopy的数据置空
        if (isDelete !== 0) {
          eventSendConfigList[channelindex].templateConfigs = [];
        }

        //代码位置不能动,不能放在上面判断之前(编辑的时候,如果切换到原来的数据,恢复以配置模板的数据)
        let originTpl = eventSendConfigList.filter(item => item[key] && item.isDelete != 1);
        if (originTpl.length) {
          eventSendConfigList.forEach(item => {
            if (item.isDelete == 1) {
              item.isDelete = 0;
              item.channelId = val;
              item.isModify = null;
            }
          });
          let index = eventSendConfigList.findIndex(item => !item.isDelete && item[key]);
          eventSendConfigList.splice(index, 1);
        }
      }

      //表格底部文案
      channeloptions.forEach(item => {
        item.options.forEach(option => {
          if (option.channelId == val) {
            eventSendConfigList[channelindex].bottip = option.channelRemark.split("||");
          }
        });
      });

      this.muHandle();
      this.form.eventSendConfigList = [...eventSendConfigList];
    },
    //主体小程序下拉框
    appletChangeHandle(val, channelindex) {
      let { fname, isEdit } = this;
      let { eventSendConfigList } = this.form;
      let { priorityType, channelId, appId, isDelete } = eventSendConfigList[channelindex];
      let field = fname[priorityType];
      let key = `${priorityType}-${channelId}-${appId}`;
      this.form[field].appId = appId;

      if (!isEdit) {
        this.form.eventSendConfigList[channelindex].appId = val;
        this.form.eventSendConfigList[channelindex].templateConfigs = [];
      } else {
        //编辑的时候删除已存在的数据只是添加标识，不能从eventSendConfigListCopy删除
        if (isDelete === 0) {
          let newlist = _.cloneDeep(eventSendConfigList[channelindex]);
          newlist.ids = [];
          newlist.isDelete = ""; //必须置空
          newlist.sendConfigId = ""; //新增的sendConfigId要置为空就视为新增
          //newlist.appId = val;
          newlist.templateConfigs = [];

          //之前的数据被标识为删除
          eventSendConfigList[channelindex].isModify = true;
          eventSendConfigList[channelindex].isDelete = 1;
          eventSendConfigList[channelindex].appId = this.appIdObj[channelindex];
          eventSendConfigList.splice(channelindex, 0, newlist);
        }

        //编辑的时候不是已存在的渠道(新增的渠道),切换发送渠道，可以把eventSendConfigListCopy的数据置空
        if (isDelete !== 0) {
          eventSendConfigList[channelindex].templateConfigs = [];
        }

        //代码位置不能动,不能放在上面判断之前(编辑的时候,如果切换到原来的数据,恢复以配置模板的数据)
        let originTpl = eventSendConfigList.filter(item => item[key] && item.isDelete != 1);
        if (originTpl.length) {
          eventSendConfigList.forEach(item => {
            if (item.isDelete == 1) {
              item.isDelete = 0;
              item.channelId = channelId;
              item.appId = val;
              item.isModify = null;
            }
          });
          let index = eventSendConfigList.findIndex(item => !item.isDelete && item[key]);
          eventSendConfigList.splice(index, 1);
        }

        this.form.eventSendConfigList = [...eventSendConfigList];
      }

      this.getMiniPriTempCount(val);
    },
    //禁止其他选项已选的
    muHandle() {
      let { eventSendConfigList } = this.form;
      let copyList = _.cloneDeep(eventSendConfigList);
      copyList = copyList.filter(item => item.isDelete != 1);
      let arr = copyList.reduce(
        (total, item) => (total ? total.concat(item.channelId) : [item.channelId]),
        []
      );
      eventSendConfigList.forEach((item, index) => {
        if (item.isDelete != 1) {
          item.channeloptions.forEach(option => {
            option.options.forEach(channel => {
              //disabled已经设置为true的不要进来

              if (arr.includes(channel.channelId)) {
                channel.disabled = true;
              } else {
                channel.disabled = false;
              }
            });
          });
        }
      });
      this.form.eventSendConfigList = [...eventSendConfigList];
    },

    //获取模板数量
    getMiniPriTempCount(appId) {
      let { mallId, mallID } = this;
      mallId = mallID ? mallID : mallId;
      getMiniPriTempCount({ appId, mallId }).then(res => {
        let { m, d } = res;
        let { totalCanSetTempCount = 0, surplusMiniTempCount = 0 } = d || {};
        if (m == 1) {
          this.totalCanSetTempCount = totalCanSetTempCount || 5;
          this.surplusMiniTempCount = surplusMiniTempCount || 50;
        }
        this.countHandle(totalCanSetTempCount, surplusMiniTempCount);
      });
    },
    isDisableAddHandle() {
      let { eventSendConfigList } = this.form;
      this.isDisablePay = eventSendConfigList.some(
        item => item.priorityType == 2 && item.isDelete != 1
      ); //2是补偿发送渠道
      this.isDisableWork = eventSendConfigList.some(
        item => item.priorityType == 3 && item.isDelete != 1
      ); //3是并行发送渠道
    },
    //删除渠道
    deleteChannelHandle(channelindex) {
      let { eventSendConfigList } = this.form;
      let { isEdit, totalCanSetTempCount, surplusMiniTempCount } = this;

      //页面是添加的时候
      if (!isEdit) {
        eventSendConfigList.splice(channelindex, 1);
      } else {
        let isDelete = eventSendConfigList[channelindex].isDelete;
        //编辑页面的时候，删除已存在的数据，添加标识
        if (isDelete === 0) {
          eventSendConfigList[channelindex].isModify = true;
          eventSendConfigList[channelindex].isDelete = 1;
        }
        //编辑页面的时候，删除新增的渠道，不需要添加标识，直接删除
        if (isDelete !== 0) {
          eventSendConfigList.splice(channelindex, 1);
        }
      }

      this.isDisableAddHandle();
      this.muHandle();
      this.countHandle(totalCanSetTempCount, surplusMiniTempCount);
      this.form.eventSendConfigList = [...eventSendConfigList];
    },
    //获取基础业务字段和业务字段
    getArgs() {
      Promise.all([getBaseEventArgs(), getArgByEventId()]).then(result => {
        let [a, b] = result;
        let baseargs = a.d || [];
        let eventargs = b.d || [];
        this.baseargs = baseargs;
        this.eventargs = eventargs;
        let { fields, labelfields } = getFieldsHandle(eventargs, baseargs);
        this.fields = fields;
        this.labelfields = labelfields;
      });
    },
    //获取业务字段
    getArgByEventId() {
      let { eventId } = this.form;
      let { baseargs, mallId, mallID } = this;
      mallId = mallID ? mallID : mallId;
      eventId &&
        getArgByEventId({ eventId, mallId }).then(res => {
          let { m, d } = res;
          if (m == 1) {
            this.eventargs = d || [];
            let { fields, labelfields } = getFieldsHandle(d, baseargs);
            this.fields = fields;
            this.labelfields = labelfields;
          }
        });
    },
    //获取基础字段
    getBaseEventArgs() {
      let { mallId, mallID } = this;
      mallId = mallID ? mallID : mallId;
      getBaseEventArgs({ mallId }).then(res => {
        let { m, d } = res;
        if (m == 1) {
          this.baseargs = d || [];
          this.getArgByEventId();
        }
      });
    },
    //获取微信小程序
    getMiniAppList() {
      return new Promise((resolve, reject) => {
        let { mallId, mallID } = this;
        mallId = mallID ? mallID : mallId;
        let data = { mallId, publish: true };
        getMiniAppList(data).then(res => {
          let { m, d } = res;
          if (m == 1) {
            this.appletoptions = d;
            resolve();
          } else {
            reject();
          }
        });
      });
    },
    getRes() {
      let data = { resIDList: this.resIDList };
      getRes(data).then(res => {
        this.resList = res?.d || [{}];
      });
    },
    //获取订阅，模板，短信信息模板选择结果
    getInfo(res) {
      this.$emit('msgDialogClose')
      res = res || {};
      let { eventSendConfigList } = this.form;
      let { channelindex, isEdit, totalCanSetTempCount, surplusMiniTempCount } = this;
      let { channelindex: editchannelindex = "", templateConfigsindex = "" } = res;

      if (!isEdit) {
        //新增的时候，点击‘编辑’按钮
        if (editchannelindex !== "" || templateConfigsindex !== "") {
          let { templateConfigs } = eventSendConfigList[editchannelindex];
          templateConfigs.splice(templateConfigsindex, 1, res);
        } else {
          let { templateConfigs } = eventSendConfigList[channelindex];
          templateConfigs.push(res);
        }
      } else {
        //编辑，templateConfigsindex没有就是添加新的模板
        if (templateConfigsindex !== "") {
          let isDelete =
            eventSendConfigList[editchannelindex].templateConfigs[templateConfigsindex].isDelete;

          //编辑，不管是“编辑”已存在的数据还是“编辑”新增的数据，都对eventSendConfigList里的templateConfigs操作
          eventSendConfigList[editchannelindex].templateConfigs.splice(
            templateConfigsindex,
            1,
            res
          );

          //给已存在数据添加编辑标识
          if (isDelete === 0) {
            eventSendConfigList[editchannelindex].isModify = true;
            eventSendConfigList[editchannelindex].templateConfigs[
              templateConfigsindex
            ].isModify = true;
          }
        } else {
          //编辑页面的时候,templateConfigs为空,添加需设置外面的isModify=true
          eventSendConfigList[channelindex].isModify = true;

          let { templateConfigs } = eventSendConfigList[channelindex];
          templateConfigs.push(res);
        }
      }
      this.countHandle(totalCanSetTempCount, surplusMiniTempCount);
    },
    getGroupInfo(res) {
      res = res || {};
      let { eventSendConfigList } = this.form;
      let { channelindex, isEdit, totalCanSetTempCount, surplusMiniTempCount } = this;
      let { channelindex: editchannelindex = "", templateConfigsindex = "" } = res;

      if (!isEdit) {
        //新增的时候，点击‘编辑’按钮
        if (editchannelindex !== "" || templateConfigsindex !== "") {
          let { templateConfigs } = eventSendConfigList[editchannelindex];
          templateConfigs.splice(templateConfigsindex, 1, res);
        } else {
          let { templateConfigs } = eventSendConfigList[channelindex];
          templateConfigs.push(res);
        }
      } else {
        //编辑，templateConfigsindex没有就是添加新的模板
        if (templateConfigsindex !== "") {
          let isDelete =
            eventSendConfigList[editchannelindex].templateConfigs[templateConfigsindex].isDelete;

          //给已存在数据添加编辑标识（彩信编辑已有的数据，把现有的数据删掉，重新插入一条数据）
          if (isDelete === 0) {
            eventSendConfigList[editchannelindex].templateConfigs[
              templateConfigsindex
            ].isDelete = 1;
            eventSendConfigList[editchannelindex].templateConfigs[
              templateConfigsindex
            ].isModify = true;
            eventSendConfigList[editchannelindex].templateConfigs.splice(
              templateConfigsindex,
              0,
              res
            );
            eventSendConfigList[editchannelindex].isModify = true;
            eventSendConfigList[editchannelindex].templateConfigs[
              templateConfigsindex
            ].isModify = true;
          } else {
            //编辑，不管是“编辑”已存在的数据还是“编辑”新增的数据，都对eventSendConfigList里的templateConfigs操作
            eventSendConfigList[editchannelindex].templateConfigs.splice(
              templateConfigsindex,
              1,
              res
            );
          }
        } else {
          //编辑页面的时候,templateConfigs为空,添加需设置外面的isModify=true
          eventSendConfigList[channelindex].isModify = true;

          let { templateConfigs } = eventSendConfigList[channelindex];
          templateConfigs.push(res);
        }
      }
      this.countHandle(totalCanSetTempCount, surplusMiniTempCount);
    },

    //获取彩信信息模板选择结果
    getMmsInfo(res) {
      this.$emit('msgDialogClose')
      res = res || {};
      let { eventSendConfigList } = this.form;
      let { channelindex, isEdit, totalCanSetTempCount, surplusMiniTempCount } = this;
      let { channelindex: editchannelindex = "", templateConfigsindex = "" } = res;

      if (!isEdit) {
        //新增的时候，点击‘编辑’按钮
        if (editchannelindex !== "" || templateConfigsindex !== "") {
          let { templateConfigs } = eventSendConfigList[editchannelindex];
          templateConfigs.splice(templateConfigsindex, 1, res);
        } else {
          let { templateConfigs } = eventSendConfigList[channelindex];
          templateConfigs.push(res);
        }
      } else {
        //编辑，templateConfigsindex没有就是添加新的模板
        if (templateConfigsindex !== "") {
          let isDelete =
            eventSendConfigList[editchannelindex].templateConfigs[templateConfigsindex].isDelete;

          //给已存在数据添加编辑标识（彩信编辑已有的数据，把现有的数据删掉，重新插入一条数据）
          if (isDelete === 0) {
            eventSendConfigList[editchannelindex].templateConfigs[
              templateConfigsindex
            ].isDelete = 1;
            eventSendConfigList[editchannelindex].templateConfigs[
              templateConfigsindex
            ].isModify = true;
            eventSendConfigList[editchannelindex].templateConfigs.splice(
              templateConfigsindex,
              0,
              res
            );
            eventSendConfigList[editchannelindex].isModify = true;
            eventSendConfigList[editchannelindex].templateConfigs[
              templateConfigsindex
            ].isModify = true;
          } else {
            //编辑，不管是“编辑”已存在的数据还是“编辑”新增的数据，都对eventSendConfigList里的templateConfigs操作
            eventSendConfigList[editchannelindex].templateConfigs.splice(
              templateConfigsindex,
              1,
              res
            );
          }
        } else {
          //编辑页面的时候,templateConfigs为空,添加需设置外面的isModify=true
          eventSendConfigList[channelindex].isModify = true;

          let { templateConfigs } = eventSendConfigList[channelindex];
          templateConfigs.push(res);
        }
      }
      this.countHandle(totalCanSetTempCount, surplusMiniTempCount);
    },
    getQWCustominfo(res) {
      this.$emit('msgDialogClose')
      res = res || {};
      let { eventSendConfigList } = this.form;
      let { channelindex, isEdit, totalCanSetTempCount, surplusMiniTempCount } = this;
      let { channelindex: editchannelindex = "", templateConfigsindex = "" } = res;

      if (!isEdit) {
        //新增的时候，点击‘编辑’按钮
        if (editchannelindex !== "" || templateConfigsindex !== "") {
          let { templateConfigs } = eventSendConfigList[editchannelindex];
          templateConfigs.splice(templateConfigsindex, 1, res);
        } else {
          let { templateConfigs } = eventSendConfigList[channelindex];
          templateConfigs.push(res);
        }
      } else {
        //编辑，templateConfigsindex没有就是添加新的模板
        if (templateConfigsindex !== "") {
          let isDelete =
            eventSendConfigList[editchannelindex].templateConfigs[templateConfigsindex].isDelete;

          //编辑，不管是“编辑”已存在的数据还是“编辑”新增的数据，都对eventSendConfigList里的templateConfigs操作
          eventSendConfigList[editchannelindex].templateConfigs.splice(
            templateConfigsindex,
            1,
            res
          );

          //给已存在数据添加编辑标识
          if (isDelete === 0) {
            eventSendConfigList[editchannelindex].isModify = true;
            eventSendConfigList[editchannelindex].templateConfigs[
              templateConfigsindex
            ].isModify = true;
          }
        } else {
          //编辑页面的时候,templateConfigs为空,添加需设置外面的isModify=true
          eventSendConfigList[channelindex].isModify = true;

          let { templateConfigs } = eventSendConfigList[channelindex];
          templateConfigs.push(res);
        }
      }
      this.countHandle(totalCanSetTempCount, surplusMiniTempCount);
    },
    getInnerInfo(res) {
      this.$emit('msgDialogClose')
      res = res || {};
      let { eventSendConfigList } = this.form;
      let { channelindex, isEdit, totalCanSetTempCount, surplusMiniTempCount } = this;
      let { channelindex: editchannelindex = "", templateConfigsindex = "" } = res;

      if (!isEdit) {
        //新增的时候，点击‘编辑’按钮
        if (editchannelindex !== "" || templateConfigsindex !== "") {
          let { templateConfigs } = eventSendConfigList[editchannelindex];
          templateConfigs.splice(templateConfigsindex, 1, res);
        } else {
          let { templateConfigs } = eventSendConfigList[channelindex];
          templateConfigs.push(res);
        }
      } else {
        //编辑，templateConfigsindex没有就是添加新的模板
        if (templateConfigsindex !== "") {
          let isDelete =
            eventSendConfigList[editchannelindex].templateConfigs[templateConfigsindex].isDelete;

          //编辑，不管是“编辑”已存在的数据还是“编辑”新增的数据，都对eventSendConfigList里的templateConfigs操作
          eventSendConfigList[editchannelindex].templateConfigs.splice(
            templateConfigsindex,
            1,
            res
          );

          //给已存在数据添加编辑标识
          if (isDelete === 0) {
            eventSendConfigList[editchannelindex].isModify = true;
            eventSendConfigList[editchannelindex].templateConfigs[
              templateConfigsindex
            ].isModify = true;
          }
        } else {
          //编辑页面的时候,templateConfigs为空,添加需设置外面的isModify=true
          eventSendConfigList[channelindex].isModify = true;

          let { templateConfigs } = eventSendConfigList[channelindex];
          templateConfigs.push(res);
        }
      }
      this.countHandle(totalCanSetTempCount, surplusMiniTempCount);
    },

    //添加模板
    addTplHandle(channelindex) {
      this.$emit('msgDialogOpen')
      let { totalCanSetTempCount, surplusMiniTempCount } = this;
      let { eventSendConfigList, eventId } = this.form;
      this.channelindex = channelindex;
      let channelId = eventSendConfigList[channelindex].channelId; //1-2微信小程序订阅信息模板；1-3微信模板模板信息模板；2-4短信信息模板
      let appId = eventSendConfigList[channelindex].appId;

      //添加模板的时候每个发送渠道获取的跳转系统功能组件的默认选项是不一样的；
      this.channelId = channelId;
      
      if (!channelId) {
        this.$message({
          message: `请选择发送渠道`,
          type: "warning",
          offset: 350,
          duration: 2000
        });
        return;
      }

      if (channelId == 2 && !appId) {
        this.$message({
          message: `请选择主体小程序`,
          type: "warning",
          offset: 350,
          duration: 3000
        });
        return;
      }

      if (channelId == 2) {
        let length = eventSendConfigList[channelindex].templateConfigs.filter(
          item => item.isDelete != 1
        ).length;
        if (length == totalCanSetTempCount) {
          eventSendConfigList[channelindex].isAddDisabled = true;
          this.$message({
            message: `最多只能添加${totalCanSetTempCount}个模板`,
            type: "warning",
            offset: 350,
            duration: 2000
          });
          return;
        }
      }
      if (channelId == 7) {
        let length = eventSendConfigList[channelindex].templateConfigs.filter(
          item => item.isDelete != 1
        ).length;
        if (length == 1) {
          eventSendConfigList[channelindex].isAddDisabled = true;
          this.$message({
            message: `最多只能添加1个模板`,
            type: "warning",
            offset: 350,
            duration: 2000
          });
          return;
        }
      }
      const templateConfigs = eventSendConfigList[channelindex].templateConfigs.filter(
        item => item.isDelete != 1
      )
      switch (channelId) {
        case 2:
          this.$refs.addSubtplCom.show(false, { appId, eventId, channelId, surplusMiniTempCount });
          break;
        case 3:
          this.$refs.temtplCom.show(false, { appId, eventId, channelId, surplusMiniTempCount });
          break;
        case 4:
          this.$refs.msgtplCom.show(false, { appId, eventId, channelId, surplusMiniTempCount });
          break;
        case 5:
          this.$refs.emailtplCom.show(false, { appId, eventId, channelId, surplusMiniTempCount });
          break;
        case 6:
          this.$refs.mmstplCom.show(false, { appId, eventId, channelId, surplusMiniTempCount, templateConfigs });
          break;
        case 7:
          this.$refs.msgGroupTplCom.show(false, { appId, eventId, channelId, surplusMiniTempCount });
          break;

        case 8:
          this.$refs.innerMsgTplCom.show(false, {
            appId,
            eventId,
            channelId,
            surplusMiniTempCount
          });
          break;
        case 9:
          this.$refs.QWCustomTpl.show(false, { appId, eventId, channelId, surplusMiniTempCount });
          break;
        case 10:
          this.$refs.QWCustomTpl.show(false, { appId, eventId, channelId, surplusMiniTempCount });
          break;
        case 11:
          this.$refs.QWToMoments.show(false, { appId, eventId, channelId, surplusMiniTempCount });
          break;
        case 12:
          this.$refs.aiautotplCom.show(false, { appId, eventId, channelId, surplusMiniTempCount });
          break;
      }
    },
    //编辑修改模板
    editTplHandle(channelindex, templateConfigsindex) {
      this.$emit('msgDialogOpen')
      let { isEdit, surplusMiniTempCount } = this;
      let { eventSendConfigList, eventId } = this.form;
      this.channelindex = channelindex; //首选，补偿，还是并行
      this.templateConfigsindex = templateConfigsindex; //编辑的是哪条数据
      let appId = eventSendConfigList[channelindex].appId;
      let channelId = eventSendConfigList[channelindex].channelId; //1-2订阅信息模板；1-3模板信息模板；2-3短信信息模板(发送渠道)
      let dataitem = eventSendConfigList[channelindex].templateConfigs[templateConfigsindex];
      let templateConfigs = eventSendConfigList[channelindex].templateConfigs.filter(
        item => item.isDelete != 1
      )
      switch (channelId) {
        case 2:
          this.$refs.subtplCom.show(true, {
            dataitem,
            channelindex,
            templateConfigsindex,
            appId,
            eventId,
            channelId,
            isEdit
          });
          break;
        case 3:
          this.$refs.temtplCom.show(true, {
            dataitem,
            eventId,
            channelId,
            channelindex,
            templateConfigsindex
          });
          break;
        case 4:
          this.$refs.msgtplCom.show(true, {
            dataitem,
            channelindex,
            eventId,
            channelId,
            templateConfigsindex
          });
          break;
        case 5:
          this.$refs.emailtplCom.show(true, {
            dataitem,
            channelindex,
            eventId,
            channelId,
            templateConfigsindex
          });
          break;
        case 6:
          this.$refs.mmstplCom.show(true, {
            dataitem,
            channelindex,
            eventId,
            channelId,
            templateConfigsindex,
            templateConfigs
          });
          break;
        case 7:
        this.$refs.msgGroupTplCom.show(true, {
          dataitem,
          channelindex,
          eventId,
          channelId,
          templateConfigsindex
        });
        break;
        case 8:
          this.$refs.innerMsgTplCom.show(true, {
            dataitem,
            channelindex,
            eventId,
            channelId,
            templateConfigsindex
          });
          break;
        case 9:
          console.log(true, {
            dataitem,
            channelindex,
            eventId,
            channelId,
            templateConfigsindex
          });
          this.$refs.QWCustomTpl.show(true, {
            dataitem,
            channelindex,
            eventId,
            channelId,
            templateConfigsindex
          });
          break;
        case 10:
          this.$refs.QWCustomTpl.show(true, {
            dataitem,
            channelindex,
            eventId,
            channelId,
            templateConfigsindex
          });
          break;
        case 11:
          this.$refs.QWToMoments.show(true, {
            dataitem,
            channelindex,
            eventId,
            channelId,
            templateConfigsindex
          });
          break;
        case 12:
          this.$refs.aiautotplCom.show(true, {
            dataitem,
            channelindex,
            eventId,
            channelId,
            templateConfigsindex
          });
          break;
      }
    },
    //删除模板
    deleteTplHandle(channelindex, templateConfigsindex) {
      let { eventSendConfigList } = this.form;
      let { isEdit, totalCanSetTempCount, surplusMiniTempCount } = this;

      if (!isEdit) {
        //编辑和添加的时候都对form.eventSendConfigList删除
        eventSendConfigList[channelindex].templateConfigs.splice(templateConfigsindex, 1);
      } else {
        let isDelete =
          eventSendConfigList[channelindex].templateConfigs[templateConfigsindex].isDelete;
        //编辑，删除已存在的数据需要添加标识
        if (isDelete === 0) {
          eventSendConfigList[channelindex].isModify = true;
          eventSendConfigList[channelindex].templateConfigs[templateConfigsindex].isModify = true;
          eventSendConfigList[channelindex].templateConfigs[templateConfigsindex].isDelete = 1;
        }
        //编辑，新增的数据可直接删除
        //undefined!==0,0!==0都是true
        if (!isDelete && isDelete != 0) {
          eventSendConfigList[channelindex].templateConfigs.splice(templateConfigsindex, 1);
        }
      }
      this.countHandle(totalCanSetTempCount, surplusMiniTempCount);
    },

    //添加渠道
    addChannelHandle(priorityType) {
      let { payAddTpl, workAddTpl, firstAddTpl, channeloptions } = this;
      let { eventSendConfigList = [] } = this.form;

      if (priorityType == 1) {
        firstAddTpl.channeloptions = [...channeloptions];
        this.form.eventSendConfigList = _.cloneDeep([firstAddTpl]); //特别注意，如果不copy,对this.form.eventSendConfigList操作数据会影响到firstAddTpl
        //编辑的时候添加渠道不能往eventSendConfigListCopypush数据,因为到最后提交的数据是eventSendConfigListCopy里标识的和eventSendConfigList里的数据
        //!isEdit && eventSendConfigListCopy.push(firstAddTpl); //新增模板的时候也会push，在这里没有区分了，因为只有在编辑模板的时候最终提交的数据是用eventSendConfigListCopy
      }
      //2补偿
      else if (priorityType == 2) {
        payAddTpl.channeloptions = [...channeloptions];
        eventSendConfigList.push(_.cloneDeep(payAddTpl));
        //!isEdit && eventSendConfigListCopy.push(payAddTpl);
      } else if (priorityType == 3) {
        workAddTpl.channeloptions = [...channeloptions];
        eventSendConfigList.push(_.cloneDeep(workAddTpl));
        //!isEdit && eventSendConfigListCopy.push(workAddTpl);
        //并行
      }
      //this.form.eventSendConfigList = [...eventSendConfigList];
      this.isDisableAddHandle();
      this.muHandle();
    },
    cancelHandler() {
      if (this.ispage) {
        this.$router.go(-1);
      } else {
        this.$emit("cancelhandler");
      }
    },
    onSubmit(isCheck = true) {
      let { mallId, mallID, isEdit, eventSendConfigListCopy, isSubmitNow } = this;
      mallId = mallID ? mallID : mallId;
      let { eventId, moduleId, eventSendConfigList, extConfig } = this.form;
      this.$refs.form.validate(async (valid, error) => {
        if (!valid && isCheck) {
          return;
        }
        //编辑提交的时候把eventSendConfigListCopy里标识的数据和eventSendConfigList里之前没有的数据一起提交(特别重要)
        if (isEdit) {
          if(!extConfig.revision) {
            eventSendConfigList = eventSendConfigList.filter(f => f.isDelete !== 1)
          }
          let delStatus = []
          eventSendConfigList.forEach((item, index) => {
            let { isDelete, ids, templateConfigs, channelId } = item;
            if (isDelete === 0 && ids.length != templateConfigs.length) {
              item.isModify = true;
            }
            if(isDelete === 1) {
              item.revision = extConfig.revision
            }else {
              if(![2, 3].includes(channelId)) return
              templateConfigs?.length && templateConfigs.forEach((f, i) => {
                if(f.isDelete !== 1 && f.templateStatus !== 1 && f.id) {
                  delStatus.push({ index, i, title: f.title })
                }
              })
            }
          });
          if(delStatus.length) {
            const r = await this.handleDelStatus(delStatus)
            if(r === 1) {
              delStatus.forEach(f => {
                const { index, i } = f
                eventSendConfigList[index].templateConfigs[i].isDelete = 1
              })
            }else {
              return
            }
          }
        }
        let { startTime, endTime } = extConfig;
        startTime = startTime ? parseTime(startTime) : "";
        endTime = endTime ? parseTime(endTime) : "";
        extConfig = { ...extConfig, startTime, endTime };
        let route = this.$route.query.route || "";
        if(this.mopts?.route) route = this.mopts.route
        let data = { mallId, eventId, moduleId, eventSendConfigList, extConfig, route };
        data.eventSendConfigList = data.eventSendConfigList.filter(f => f.channelId)
        if (!isSubmitNow) {
          this.$emit("confirmhandler", data);
          return;
        }

        this.isDisabled = true;
        saveSendConfig(data).then(res => {
          let { m, d } = res;
          if (m == 1) {
            this.$message({
              message: "提交成功",
              type: "success",
              offset: 350,
              duration: 1500,
              onClose: () => {
                //this.isDisabled = false;
                if (this.ispage) {
                  this.$router.go(-1);
                } else {
                  this.isDisabled = false;
                  this.$emit("confirmhandler", data);
                }
              }
            });
          } else {
            this.isDisabled = false;
          }
        });
      });
    },
    onConfirm(isCheck = true) {
      let { mallId, mallID, isEdit, eventSendConfigListCopy, isSubmitNow } = this;
      mallId = mallID ? mallID : mallId;
      let { eventId, moduleId, eventSendConfigList, extConfig } = this.form;
      this.$refs.form.validate((valid, error) => {
        if (!valid && isCheck) {
          return;
        }
        if (isEdit) {
          eventSendConfigList.forEach(item => {
            let { isDelete, ids, templateConfigs } = item;
            if (isDelete === 0 && ids.length != templateConfigs.length) {
              item.isModify = true;
            }
            if(isDelete === 1) {
              item.revision = extConfig.revision
            }
          });
        }
        let { startTime, endTime } = extConfig;
        startTime = startTime ? parseTime(startTime) : "";
        endTime = endTime ? parseTime(endTime) : "";
        extConfig = { ...extConfig, startTime, endTime };
        let route = this.$route.query.route || ''
        if(this.mopts?.route) route = this.mopts.route
        let data = { mallId, eventId, moduleId, eventSendConfigList, extConfig, route };
        data.eventSendConfigList = data.eventSendConfigList.filter(f => f.channelId)
        this.$emit("confirmhandler", data);
      });
    },
    onClear() {
      this.form.eventSendConfigList.forEach(item => {
        item.isDelete = 1
      })
      if(this.isEdit) {
        let { payAddTpl, workAddTpl, firstAddTpl, channeloptions } = this;
        firstAddTpl.channeloptions = [...channeloptions]
        this.form.eventSendConfigList.unshift(_.cloneDeep(firstAddTpl))
        this.isDisableAddHandle();
        this.muHandle();
      }else {
        this.addChannelHandle(1)
      }
    },
    handleDelStatus(arr) {
      return new Promise((resolve, reject) => {
        this.$confirm(
          `当前{${arr.map(m => m.title).join('，')}}模板已在微信模板库内删除，确认是否删除此模板后提交？`,
          "温馨提示",
          {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          }
        )
          .then(() => {
            resolve(1)
          })
          .catch(() => resolve(0));
      })
    },
    closeDialog() {
      this.$emit('msgDialogClose')
    }
  }
};
</script>
<style lang="scss">
@import "~@/components/MpMsgShared/styles/message.scss";
</style>
<style lang="scss" scoped>
::v-deep .el-select-dropdown__item {
  padding-left: 32px;
}
::v-deep .isDelete-row {
  display: none;
}
.box-cardtit,
.datalist-title {
  font-size: 16px;
}
.datalist-toptip {
  font-size: 15px;
  color: #707979;
}
.datalist-bottip {
  font-size: 13px;
  color: #707979;
  line-height: normal;
}
.card-bottom {
  border-bottom: 1px solid #ddd;
}
.card-bottom-button {
  display: flex;
  .el-button {
    width: 101%;
  }
  .el-work-button {
    background: #fff;
    color: #409eff;
    &:hover {
      background: #ecf5ff;
      //color: #fff;
    }
    &.is-disabled {
      color: #fff;
      background: #c0c4cc;
      border-color: #ccc;
    }
  }
  .el-pay-button {
    &.is-disabled {
      color: #fff;
      background: #c0c4cc;
      border-color: #ccc;
    }
  }
}
.dialog-search-area {
  display: flex;
  align-items: center;
}
.dialog-sub-title {
  font-size: 18px;
}
.box-card {
  box-shadow: none;
  border: 1px solid #e1e1e1;
  border-radius: 12px;
}
.card-hide {
  display: none;
}
.box-card-title {
  display: flex;
  justify-content: space-between;
}

.el-card__body {
  padding: 20px 20px 20px 0;
}
.pg-pagination-box {
  text-align: right;
}
</style>
