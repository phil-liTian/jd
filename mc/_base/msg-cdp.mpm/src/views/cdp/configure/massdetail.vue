<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ pagetitle }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form
            ref="pageform"
            :model="form"
            :rules="rules"
            label-width="110px"
            size="large"
            :disabled="isDisabled"
          >
            <el-form-item label="发送任务名称" prop="taskName">
              <el-input
                clearable
                v-model="form.taskName"
                placeholder="请输入发送任务名称"
                maxlength="15"
                class="wd-400"
              ></el-input>
            </el-form-item>
            <el-form-item label="任务内容配置" prop="sendConfig">
              <el-button
                type="primary"
                size="small"
                class=""
                @click="setConfigHandle"
                :disabled="isDisabledSet"
              >
                配置通知内容
              </el-button>
            </el-form-item>
            <el-table
              class="mg-b-20"
              v-loading="table.listLoading"
              :data="table.pageData"
              ref="multipleTable"
              stripe
            >
              <el-table-column prop="moduleName" label="业务" width="120"></el-table-column>
              <el-table-column prop="eventName" label="事件" width="120"></el-table-column>
              <el-table-column prop="firstName" label="首选发送渠道"></el-table-column>
              <el-table-column prop="firstTpl" label="首选发送渠道模板"></el-table-column>
              <el-table-column prop="payName" label="补偿发送渠道"></el-table-column>
              <el-table-column prop="payTpl" label="补偿发送渠道模板"></el-table-column>
              <el-table-column prop="workName" label="并行发送渠道"></el-table-column>
              <el-table-column prop="workTpl" label="并行发送渠道模板"></el-table-column>
              <el-table-column prop="taskName" label="修改时间"></el-table-column>
              <el-table-column prop="taskName" label="修改人"></el-table-column>

              <el-table-column fixed="right" label="操作">
                <template slot-scope="scope" v-if="!table.listLoading">
                  <el-button type="text" size="small" @click="eConfigHandle(scope.row)">
                    编辑
                  </el-button>
                  <el-button type="text" size="small" @click="deleteHandle(scope)">
                    删除
                  </el-button>
                </template>
              </el-table-column>
            </el-table>
            <el-form-item label="群发任务对象" prop="targetGroupType">
              <el-radio-group v-model="form.targetGroupType" @change="targetGroupTypeHandle">
                <el-radio :label="1">全部用户</el-radio>
                <el-radio :label="2">自定义添加</el-radio>
                <el-radio :label="3">按标签添加</el-radio>
                <el-radio :label="4">按企微客户联系人添加</el-radio>
                <el-radio :label="5">按企微客户添加</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="用户身份" prop="userIdentity" v-if="form.targetGroupType == 2">
              <el-radio-group v-model="form.userIdentity" @change="userChangeHandle">
                <el-radio :label="1">依据用户ID</el-radio>
                <el-radio :label="2">依据发送渠道用户ID</el-radio>
              </el-radio-group>
              <el-select
                v-model="form.source"
                placeholder="请选择发送渠道"
                class="wd-700 mg-l-10"
                v-if="form.userIdentity == 2"
              >
                <el-option-group
                  v-for="group in ChannelOptionsData"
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
              <div v-if="form.userIdentity == 1">
                <p class="userid-item">1.依据项目用户ID添加，如用户ID错误将导致用户无法收到通知</p>
                <p class="userid-item">
                  2.如依据用户ID无法查到用户配置的发送渠道ID，将无法收到通知。例如用户未配置邮箱地址，依据用户ID通知，用户将无法接收邮件通知。
                </p>
                <p class="userid-item">
                  3.批量导入情况，默认读取第一列数据。仅支持上传一个附件，重复上传将覆盖已上传的内容。
                </p>
                <div class="upload-btn-container">
                  <el-upload
                    key="userupload"
                    action="#"
                    :file-list="userFileList"
                    :on-remove="uploadRemoveHandle"
                    :on-change="
                      file => {
                        uploadChangeHandle(file, 1);
                      }
                    "
                    :http-request="
                      res => {
                        uploadFileHandle(res, 1);
                      }
                    "
                    ref="uploadEl"
                  >
                    <el-button size="small" type="primary" icon="el-icon-upload2"
                      >点击上传</el-button
                    >
                    <div
                      slot="tip"
                      class="el-upload__tip"
                      style="line-height: normal"
                      v-if="userCount"
                    >
                      合计上传成功{{ userCount }}条
                    </div>
                  </el-upload>
                  <span class="mg-l-20">
                    <a href="/a/msg2/template/用户ID模板.xlsx" download="用户ID模板.xlsx">
                      <el-button size="small" type="primary" icon="el-icon-download">
                        下载模板
                      </el-button>
                    </a>
                    <!-- <el-button
                      size="small"
                      type="primary"
                      icon="el-icon-download"
                      @click="downTplHandle(1)"
                    >
                      下载模板
                    </el-button> -->
                  </span>
                </div>
              </div>
              <template v-if="form.userIdentity == 2">
                <p class="userid-item">
                  1.请根据您选择的发送渠道填写发送渠道用户ID。例如短信或彩信发送渠道，则需填写手机号；邮件渠道需填写邮箱地址；微信或支付宝通知需填写支付宝或微信openid；站内信需添加用户ID等；企微消息渠道则添加企微用户ID。
                </p>
                <p class="userid-item">
                  2.如你配置了多个发送渠道，建议您分成多个发送任务或使用依据用户ID添加方式，否则可能会出现无法通知用户的情况。
                </p>
                <p class="userid-item">
                  3.您填写的发送渠道id，支持对项目注册用户和非项目用户进行通知。如需通知非项目用户，请确认发送模板内容不含项目用户参数，否则将导致内容部分参数缺失。
                </p>
                <p class="userid-item">
                  4.批量导入情况，默认读取第一列数据。仅支持上传一个附件，重复上传将覆盖已上传的内容。
                </p>
                <div class="upload-btn-container">
                  <el-upload
                    key="channeluserupload"
                    action="#"
                    :file-list="channelUserFileList"
                    :before-upload="beforeUploadHandle"
                    :on-remove="uploadRemoveHandle"
                    :on-change="
                      file => {
                        uploadChangeHandle(file, 2);
                      }
                    "
                    :http-request="
                      res => {
                        uploadFileHandle(res, 2);
                      }
                    "
                  >
                    <el-button size="small" type="primary" icon="el-icon-upload2"
                      >点击上传</el-button
                    >
                    <div
                      slot="tip"
                      class="el-upload__tip"
                      style="line-height: normal"
                      v-if="channelUserCount"
                    >
                      合计上传成功{{ channelUserCount }}条
                    </div>
                  </el-upload>
                  <span class="mg-l-20">
                    <a
                      href="/a/msg2/template/发送渠道用户ID模板.xlsx"
                      download="发送渠道用户ID模板.xlsx"
                    >
                      <el-button size="small" type="primary" icon="el-icon-download">
                        下载模板
                      </el-button>
                    </a>
                    <!-- <el-button
                      size="small"
                      type="primary"
                      icon="el-icon-download"
                      @click="downTplHandle(2)"
                    >
                      下载模板
                    </el-button> -->
                  </span>
                </div>
              </template>
            </el-form-item>
            <template v-if="form.targetGroupType == 3">
              <el-form-item label="卡等级" prop="cardLevel" key="cardLevel">
                <el-checkbox-group v-model="form.cardLevel">
                  <el-checkbox :label="item.cardId" v-for="item in CardOptions" :key="item.cardId">
                    {{ item.cardName }}
                  </el-checkbox>
                </el-checkbox-group>
              </el-form-item>
              <el-form-item label="性别" prop="gender" key="gender">
                <el-select v-model="form.gender" placeholder="请选择性别">
                  <el-option value="" label="全部"></el-option>
                  <el-option :value="1" label="男"></el-option>
                  <el-option :value="2" label="女"></el-option>
                </el-select>
              </el-form-item>
              <el-form-item label="年龄" prop="targetage" key="target">
                <el-select
                  v-model="form.targetage"
                  placeholder="请选择年龄"
                  @change="changeAgeHandle"
                >
                  <el-option value="" label="全部"></el-option>
                  <el-option :value="1" label="21岁以下"></el-option>
                  <el-option :value="2" label="22岁至26岁"></el-option>
                  <el-option :value="3" label="27岁至32岁"></el-option>
                  <el-option :value="4" label="自定义"></el-option>
                </el-select>
                <span class="wd-200 mg-l-20" v-show="form.targetage == 4">
                  <el-input
                    v-model="form.ageMin"
                    placeholder=""
                    class="wd-60"
                    maxlength="3"
                  ></el-input>
                  <span class="mg-l-5 mg-r-5">至</span>
                  <el-input
                    v-model="form.ageMax"
                    placeholder=""
                    class="wd-60"
                    maxlength="3"
                  ></el-input>
                  <span class="mg-l-5">岁</span>
                </span>
              </el-form-item>
            </template>
            <template v-if="form.targetGroupType == 5">
              <el-form-item>
                <el-button
                  v-if="!weComType2Data.filterPattern"
                  icon="el-icon-plus"
                  @click="showWecomTpl(1)"
                  >配置企微联系人</el-button
                >
                <div v-if="weComType2Data.filterPattern">
                  <div v-if="weComType2Data.filterPattern == 1">
                    待通知企微客户：全部客户
                    <el-button type="text" @click="showWecomTpl(1)">重新添加</el-button>
                  </div>
                  <div v-if="weComType2Data.filterPattern == 2">
                    待通知企微客户：按标签筛选的客户
                    <el-button @click="showWecomTpl(1)" type="text">重新添加</el-button>
                  </div>
                </div>
              </el-form-item>
            </template>
            <template v-if="form.targetGroupType == 4">
              <el-form-item>
                <el-button
                  v-if="!weComData.filterPattern"
                  icon="el-icon-plus"
                  @click="showWecomTpl(2)"
                  >配置企微客户联系人</el-button
                >
                <div v-if="weComData.filterPattern">
                  <div v-if="weComData.filterPattern == 1">
                    待通知客户联系人：全部客户联系人
                    <el-button type="text" @click="showWecomTpl(2)">重新添加</el-button>
                  </div>
                  <div v-if="weComData.filterPattern == 2">
                    待通知客户联系人：指定客户联系人
                    <el-button @click="showWecomTpl(2)" type="text">重新添加</el-button>
                  </div>
                </div>
              </el-form-item>
            </template>
            <el-form-item label="期望发送时间" prop="expectSendTimeType">
              <el-radio-group
                v-model="form.expectSendTimeType"
                class="mg-r-10"
                @change="expectSendTimeTypeHandle"
              >
                <el-radio :label="1">即时发送</el-radio>
                <el-radio :label="2">指定发送时间</el-radio>
              </el-radio-group>
              <template v-if="form.expectSendTimeType == 2">
                <el-date-picker
                  v-model="form.expectSendTime"
                  format="yyyy-MM-dd HH:mm"
                  value-format="yyyy-MM-dd HH:mm:ss"
                  type="datetime"
                  placeholder="选择日期时间"
                >
                </el-date-picker>
              </template>
            </el-form-item>
          </el-form>
          <el-form label-width="110px" size="large">
            <el-form-item>
              <el-button type="primary" @click.prevent="onSubmit(2, false)" :disabled="isDisabled"
                >创建任务</el-button
              >
              <el-button type="primary" @click.prevent="onSubmit(1, false)" :disabled="isDisabled"
                >保存草稿</el-button
              >
              <el-button @click="$router.go(-1)">取消</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
    <el-dialog title="主动通知模板配置" :visible.sync="isShowDialog" width="1000px">
      <MsgComponent
        v-show="isShowDialog"
        class="mass-msgcomponent"
        :isSubmitNow="false"
        :ispage="false"
        @confirmhandler="confirmhandler"
        @cancelhandler="cancelhandler"
        :mallID="mallId"
        :mopts="mopts"
        :showHide="true"
        :isDisabledMe="true"
        :isActiveNotice="true"
      />
    </el-dialog>
    <el-dialog title="温馨提示" width="700" :visible.sync="isShow">
      您选择的发送渠道含订阅类型消息，需用户完成订阅才可以收到消息通知，当前<el-link
        type="primary"
        :underline="false"
        >{{ form.sendConfig && form.sendConfig.eventName }}</el-link
      >
      <span v-html="subscribeText"></span>
      <p>
        建议先保存草稿并在订阅节点中添加<el-link type="primary" :underline="false">{{
          form.sendConfig && form.sendConfig.eventName
        }}</el-link
        >，等待用户完成订阅后再启用通知。
      </p>
      <span slot="footer" class="dialog-footer">
        <el-button type="primary" @click.prevent="onSubmit(2, true)">确认发送</el-button>
        <el-button type="primary" @click.prevent="onSubmit(1, true)"
          >保存草稿并配置订阅节点</el-button
        >
      </span>
    </el-dialog>
    <wecom
      :weComData="weComData"
      :weComType2Data="weComType2Data"
      :type="form.targetGroupType"
      @close="closeWecom"
      @getWecomData="getWecomData"
      v-if="showWecom"
    />
  </div>
</template>

<script>
import {
  getChannels,
  getModuleEventByMall,
  getModules,
  deleteEventAllTemp,
  saveSendConfig
} from "@/api/message";
import {
  getCardLevelList,
  getUsefulEvent,
  saveTask,
  getTaskDetail,
  analysisExcelSave,
  getEventAuthStatistics
} from "@/api/mass";
import { DownLoad } from "@/api/upload";
import { mapGetters } from "vuex";
import { Message } from "element-ui";
import { parseTime } from "@/utils/index";
import { uploadImg, uploadFile } from "@/utils/img";
import MsgComponent from "@/components/MpMsgCdp";
// import MsgComponent from "/msgmodel/mp.msg";
import wecom from "./wecom.vue";

const validateExpectSendTimeType = $this => {
  return (rule, value, callback) => {
    let { expectSendTime } = $this.form;
    let { taskStatus } = $this;
    //taskStatus=1是保存草稿
    if (taskStatus == 1) {
      callback();
    }

    if (!value) {
      callback(new Error("请选择期望发送时间"));
    } else if (value == 2 && !expectSendTime) {
      callback(new Error("请选择指定发送时间"));
    } else if (value == 2 && new Date(expectSendTime).getTime() < Date.now()) {
      callback(new Error("任务发送时间已过期，请修改后重新提交"));
    } else {
      callback();
    }
  };
};

const validateWeCom = $this => {
  return (rule, value, callback) => {
    let { targetGroupType } = $this.form;
    let { taskStatus } = $this;
    //taskStatus=1是保存草稿
    if (taskStatus == 1) {
      callback();
    }

    if (targetGroupType == 4 && !$this.weComData.id) {
      callback(new Error("请配置企微客户联系人"));
    } else if (targetGroupType == 5 && !$this.weComType2Data.id) {
      callback(new Error("请配置企微联系人"));
    } else {
      callback();
    }
  };
};

export default {
  components: {
    MsgComponent,
    wecom
  },
  data() {
    const validateAge = (rule, value, callback) => {
      let { ageMin, ageMax, targetage } = this.form;
      let { taskStatus } = this;

      //taskStatus=1是保存草稿
      if (targetage != 4 || taskStatus == 1) {
        callback();
      }

      if (ageMin === "" || ageMax === "") {
        callback(new Error("请输入完自定义年龄"));
      } else if (!/^\d+$/.test(ageMin) || !/^\d+$/.test(ageMax)) {
        callback("请输入正确的自定义年龄");
      } else if (ageMin >= ageMax) {
        callback(new Error("开始年龄要小于结束年龄"));
      } else {
        callback();
      }
    };

    const validateUser = (rule, value, callback) => {
      let { fileName, source, userIdentity } = this.form;
      let { taskStatus } = this;

      //taskStatus=1是保存草稿
      if (taskStatus == 1) {
        callback();
      }

      if (!value) {
        callback(new Error("请选择用户身份"));
      } else if (userIdentity == 1 && !fileName) {
        callback("请点击上传模板");
      } else if (userIdentity == 2 && !fileName) {
        callback(new Error("请选择发送渠道，然后点击上传模板"));
      } else {
        callback();
      }
    };

    const Rules = {
      taskName: [{ required: true, message: "请输入发送任务名称", trigger: "change" }],
      sendConfig: [{ required: true, message: "请配置任务内容", trigger: "change" }],
      targetGroupType: [{ required: true, message: "请选择群发任务对象", trigger: "change" },{
        validator: validateWeCom(this), trigger: "change"
      }],
      expectSendTimeType: [
        {
          required: true,
          validator: validateExpectSendTimeType(this),
          trigger: "blur"
        }
      ],
      userIdentity: [{ required: false, validator: validateUser, trigger: "blur" }],
      cardLevel: [{ required: true, message: "请选择卡等级", trigger: "blur" }],
      targetage: [{ required: false, validator: validateAge, trigger: "blur" }]
    };

    return {
      showWecom: false,
      Rules,
      form: {
        taskName: "",
        sendConfig: null,

        targetGroupType: "",

        expectSendTimeType: "",
        expectSendTime: null,

        userIdentity: "",
        source: "",
        fileName: "",
        fileUrl: "",

        cardLevel: [],
        gender: "",
        targetage: "",
        ageMin: "",
        ageMax: ""
      },
      isShowDialog: false,
      mopts: { moduleId: "", eventId: "" },
      CardOptions: [{}],
      table: {
        pageIndex: 1,
        pageSize: 20,
        total: 10,
        pageData: this.$route.query.id ? [{}] : [],
        listLoading: this.$route.query.id ? true : false
      },
      AgeOptions: {
        1: [0, 21],
        2: [22, 26],
        3: [27, 32]
      },
      AgeTargetOptions: {
        "0~21": 1,
        "22~26": 2,
        "27~32": 3,
        "~": 4
      },
      ChannelsOptions: [],
      ModuleOptions: [],
      task: {},
      target: {},
      userCount: "",
      channelUserCount: "",
      userFileList: [],
      channelUserFileList: [],
      deleteSubmitData: {},
      //是否禁止配置通知内容
      isDisabledSet: false,
      //保存事件提交的数据
      saveEventSubmitData: {},
      selectableRange: "00:00:00 - 24:59:59",
      ChannelsOptionsData: [],
      isShow: false,
      //任务状态是否能修改
      isDisabled: "",
      subscribeText: "",
      rules: {
        ...Rules
      },
      weComData: {
        filterPattern: "",
        id: 0
      },
      weComType2Data: {
        filterPattern: "",
        id: 0
      },
      weComType: 1
    };
  },
  async mounted() {
    let { id, isedit } = this.$route.query;
    if (id) {
      this.isDisabled = isedit == 1 ? false : true;
    } else {
      this.isDisabled = false;
    }

    await this.getCardList();

    //await this.getUsefulEvent();
    await this.getModuleEventByMall();
    await this.getChannels();

    this.getDetail();
  },
  computed: {
    ...mapGetters(["mallId"]),
    isShowEmpty() {
      return this.form.bizArgInfos.every(item => item.isDelete == 1);
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-25 16:03:53
     * @Desc: 新增和编辑的页面title
     */
    pagetitle() {
      return this.$route.query.id ? "编辑配置" : "新增配置";
    }
  },
  methods: {
    closeWecom() {
      this.showWecom = false;
    },
    getWecomData(data) {
      if (this.form.targetGroupType == 4) {
        this.weComData = {
          ...data
        };
      } else {
        this.weComType2Data = {
          ...data
        };
      }

      this.closeWecom();
    },
    showWecomTpl(type) {
      //1 按照客户添加 2 按照客户群添加
      this.showWecom = true;
    },
    /**
     * @Author: fdb
     * @Date: 2022-03-11 14:21:35
     * @Desc: 群发任务对象切换
     */
    targetGroupTypeHandle() {
      this.form.cardLevel = [];
      this.form.gender = "";
      this.form.targetage = "";
      this.form.ageMax = "";
      this.form.ageMin = "";
      this.userChangeHandle();
    },
    /**
     * @Author: fdb
     * @Date: 2022-03-11 11:03:08
     * @Desc: 用户身份切换
     * @Params: 用户身份切换
     */
    userChangeHandle() {
      this.form.fileName = "";
      this.form.fileUrl = "";
      this.form.source = "";
      this.userCount = "";

      this.channelUserCount = "";
      this.userFileList = [];
      this.channelUserFileList = [];
      this.$refs.pageform.clearValidate("userIdentity");
    },
    downTplHandle(userIdentity) {
      let url =
        userIdentity == 1
          ? `${process.env.VUE_APP_OSS_USERID}`
          : `${process.env.VUE_APP_OSS_CHANNELUSERID}`;
      let name = userIdentity == 1 ? "用户ID模板" : "发送渠道用户ID模板";
      DownLoad({
        url: url,
        params: { AuthType: 3 },
        responseType: "blob"
      }).then(res => {
        let href = window.URL.createObjectURL(
          new Blob([res.data], {
            type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
          })
        );

        let link = document.createElement("a");
        link.style.display = "none";
        link.href = href;
        link.download = name;
        document.body.appendChild(link);
        link.click();
        link.remove();
        URL.revokeObjectURL(url); // 释放内存
      });
    },
    beforeUploadHandle() {
      let { userIdentity, source = "" } = this.form;

      if (userIdentity == 2 && !source) {
        Message({
          offset: 200,
          message: "请选择发送渠道",
          type: "error"
        });
        return false;
      }
    },
    uploadRemoveHandle() {
      this.userCount = "";
      this.channelUserCount = "";
    },
    uploadChangeHandle(file, type) {
      let { userIdentity, source = "" } = this.form;

      switch (type) {
        case 1:
          this.userFileList = [file];
          break;
        case 2:
          //如果选择发送渠道用户ID,先提示选择发送渠道，不然不显示fileList
          if (userIdentity != 2 && source) {
            this.channelUserFileList = [file];
          }

          break;
        default:
          break;
      }
    },
    async uploadFileHandle(obj, type) {
      let { userIdentity, source = "" } = this.form;
      let { mallId } = this;

      let fileName = obj.file.name;

      let res = await uploadImg(obj);
      let fileUrl = res.fullPath || "";
      this.$refs.pageform.clearValidate("userIdentity");

      let data = { fileName, fileUrl, userIdentity, source, mallId };
      let result = await analysisExcelSave(data);
      let { m } = result;

      if (m != 1) {
        this.channelUserFileList = [];
        this.userFileList = [];
        return;
      }

      let { targetGroupId: id, userCount } = result.d || {};
      this.target = { ...this.target, id };
      this.form = { ...this.form, fileName, fileUrl };

      if (type == 1) {
        this.userCount = userCount;
      } else if (type == 2) {
        this.channelUserCount = userCount;
      }
    },
    async initUserFile() {
      let { fileName, fileUrl, userIdentity, source } = this.form;
      let { mallId } = this;
      let data = { fileName, fileUrl, userIdentity, source, mallId };
      let result = await analysisExcelSave(data);
      if (result.m == 1) {
        let { userCount } = result.d || {};
        if (userIdentity == 1) {
          this.userCount = userCount;
          this.userFileList = [{ name: fileName }];
        } else if (userIdentity == 2) {
          this.channelUserCount = userCount;
          this.channelUserFileList = [{ name: fileName }];
        }
      }
    },
    async getDetail() {
      let { id: pushTaskId } = this.$route.query;
      this.isDisabledSet = pushTaskId ? true : false;

      if (!pushTaskId) {
        return;
      }

      let { mallId, AgeTargetOptions } = this;

      this.table.listLoading = true;
      let res = await getTaskDetail({ mallId, pushTaskId });
      let { msgSendConfigInfo, pushTaskInfo: task, targetGroupInfo: target } = res.d || {};

      if (res.m != 1) {
        this.table.pageData = [];
        this.table.listLoading = false;
        return;
      }

      this.task = task;
      this.target = target;

      let { taskName, expectSendTimeType, expectSendTime } = task;
      let {
        taskId,
        targetGroupType,
        fileName,
        fileUrl,
        cardLevel,
        gender,
        ageMin,
        ageMax,
        userIdentity,
        source,
        totalUserCount
      } = target;
      if (targetGroupType == 4) {
        this.weComData = {
          filterPattern: target.thirdDesc,
          id: target.thirdId
        };
      }
      if (targetGroupType == 5) {
        this.weComType2Data = {
          filterPattern: target.thirdDesc,
          id: target.thirdId
        };
      }
      cardLevel = cardLevel.split(",").map(item => Number(item));

      let age = `${ageMin}~${ageMax}`;
      let targetage = AgeTargetOptions[age];
      targetage = !targetage && age ? 4 : targetage;
      targetage = !ageMin && !ageMax ? "" : targetage;

      this.userIdentityCopy = userIdentity;
      this.fileUrlCopy = fileUrl;

      this.form = {
        taskId,
        targetGroupType,
        fileName,
        fileUrl,
        userIdentity,
        source,
        cardLevel,
        gender: gender ? gender : "",
        targetage,
        ageMin,
        ageMax,
        taskName,
        expectSendTimeType,
        expectSendTime
      };

      this.saveEventSubmitData = { ...msgSendConfigInfo };
      this.initTableHandle(msgSendConfigInfo);

      //群发任务对象是自定义添加
      if (targetGroupType == 2) {
        if (userIdentity == 1) {
          this.userCount = totalUserCount;
          this.userFileList = [{ name: fileName }];
        } else if (userIdentity == 2) {
          this.channelUserCount = totalUserCount;
          this.channelUserFileList = [{ name: fileName }];
        }

        //this.initUserFile();
      }
    },
    /**
     * @Author: fdb
     * @Date: 2022-03-03 16:23:39
     * @Desc: 获取发送渠道
     */
    async getChannels() {
      let { mallId } = this;
      let res = await getChannels({ mallId, channelSpecialTypes: [0, 1] });
      let { m, d } = res;
      let obj = {};
      if (m == 1) {
        this.ChannelsOptions = res.d || [];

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

        this.ChannelOptionsData = Object.values(obj);
      }
    },
    /**
     * @Author: fdb
     * @Date: 2022-03-03 16:23:39
     * @Desc: 获取业务事件
     */
    async getModuleEventByMall() {
      let { mallId } = this;
      let res = await getModuleEventByMall({ mallId, route: this.$route.query.route || "" });
      if (res.m == 1) {
        this.ModuleOptions = res.d || [];
      }
    },
    /**
     * @Author: fdb
     * @Date: 2022-03-03 16:22:41
     * @Desc: 获取可用事件
     */
    getUsefulEvent() {
      let id = this.$route.query.id;
      if (id) {
        return;
      }
      let { mallId } = this;
      let res = getUsefulEvent({ mallId });
      if (res.m == 1) {
        let { moduleId, eventId } = res.d || {};
        this.mopts = { moduleId, eventId };
      }
    },
    /**
     * @Author: fdb
     * @Date: 2022-03-01 17:38:22
     * @Desc: 切换年龄
     * @Params: 切换年龄
     */
    changeAgeHandle(val) {
      let { form, AgeOptions } = this;
      if (val == 4) {
        return;
      }
      let [ageMin = "", ageMax = ""] = val ? AgeOptions[val] : ["", ""];
      this.form = { ...form, ageMin, ageMax };
    },
    async getCardList() {
      let mallId = this.mallId;
      let res = await getCardLevelList({ mallId });
      let { m, d } = res;

      if (m == 1) {
        this.CardOptions = d;
      }
    },
    /**
     * @Author: fdb
     * @Date: 2022-03-01 11:36:47
     * @Desc: 设置配置内容
     * @Params: 设置配置内容
     */
    async setConfigHandle() {
      let { mallId } = this;
      let res = await getUsefulEvent({ mallId });
      if (res.m == 1) {
        let { moduleId, eventId } = res.d || {};
        this.mopts = { moduleId, eventId };
        this.isShowDialog = true;
      }
    },
    /**
     * @Author: fdb
     * @Date: 2022-03-04 16:45:43
     * @Desc: 编辑业务事件
     */
    eConfigHandle(row) {
      let { moduleId, eventId } = row || {};
      this.mopts = { moduleId, eventId };
      this.isShowDialog = true;
    },
    /**
     * @Author: fdb
     * @Date: 2022-03-03 17:46:38
     * @Desc: 处理成表格所需数据
     */
    moduleEventHandle(res, type) {
      let { eventSendConfigList } = res;
      let channel = eventSendConfigList.find(item => item.priorityType == type);
      let { channelId = "", templateConfigs = [] } = channel || {};

      let ch = this.ChannelsOptions.find(item => item.channelId == channelId);
      let { channelName = "" } = ch || {};

      let channelTpl = templateConfigs.reduce(
        (init, item) => (init ? init + "、" + item.title : item.title),
        ""
      );

      return {
        channelName,
        channelTpl
      };
      /**
       * @Author: fdb
       * @Date: 2022-03-04 16:03:04
       * @Desc: 格式化表格列表数据
       */
    },
    initTableHandle(res) {
      console.log(res);
      let { eventId, moduleId } = res;
      let mo = this.ModuleOptions.find(item => item.eventId == eventId && item.modelId == moduleId);
      let { moduleName, eventName, eventLabel, moduleLabel } = mo || {};

      let { channelName: firstName, channelTpl: firstTpl } = this.moduleEventHandle(res, 1);
      let { channelName: payName, channelTpl: payTpl } = this.moduleEventHandle(res, 2);
      let { channelName: workName, channelTpl: workTpl } = this.moduleEventHandle(res, 3);

      this.form.sendConfig = {
        eventId,
        moduleId,
        eventName,
        eventLabel,
        moduleName,
        moduleLabel
      };

      this.table.pageData = [
        {
          eventId,
          moduleId,
          moduleName,
          eventName,
          firstName,
          firstTpl,
          payName,
          payTpl,
          workName,
          workTpl
        }
      ];

      this.table.listLoading = false;
    },
    confirmhandler(res) {
      console.log(res);
      this.saveEventSubmitData = { ...res };
      this.initTableHandle(res);
      this.isShowDialog = false;
    },
    cancelhandler() {
      this.isShowDialog = false;
    },
    expectSendTimeTypeHandle() {
      this.form.expectSendTime = null;
      this.$refs.pageform.clearValidate("expectSendTimeType");
    },
    //发送可选时间
    disabledDateHandle(v) {
      const time = new Date(v).getTime();

      let { expectSendTime } = this.form;
      let sdate = new Date(expectSendTime).getDate();
      let snow = new Date(Date.now()).getDate();
      let t = parseTime(Date.now() + 60 * 1000);
      let arr = t.split(" ");

      this.$nextTick(() => {
        this.selectableRange = sdate > snow ? `00:00:00 - 23:59:00` : `${arr[1]} - 23:59:00`;
      });
      //当天可以选
      const n = Date.now() - 24 * 60 * 60 * 1000;
      return time < n;
    },
    focusHandle(v) {
      let { expectSendTime } = this.form;
      let sdate = new Date(expectSendTime).getDate();
      let snow = new Date(Date.now()).getDate();

      //当前时间+1分钟

      let t = parseTime(Date.now() + 60 * 1000);
      let arr = t.split(" ");

      this.$nextTick(() => {
        this.selectableRange = sdate > snow ? `00:00:00 - 23:59:00` : `${arr[1]} - 23:59:00`;
      });
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-25 16:01:07
     * @Desc: 删除参数
     * @scope: 列表每行对应列字段的数据
     */
    deleteHandle(scope) {
      let id = this.$route.query.id;
      let { $index, row } = scope;
      this.table.pageData.splice($index, 1);
      this.deleteSubmitData = id ? row : null;

      this.form.sendConfig = null;
      this.saveEventSubmitData = {};

      this.isDisabledSet = false;
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-25 16:01:44
     * @Desc: 新增参数弹框里的‘确定’按钮事件
     */
    addConfirmHandle() {
      this.$refs.dform.validate((valid, error) => {
        if (!valid) {
          return;
        }
        let data = this.dform;
        this.form.bizArgInfos.unshift(data);
        this.isShowDDialog = false;
      });
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-25 16:02:36
     * @Desc: 编辑参数里的‘确定’按钮事件
     */
    updateConfirmHandle() {
      this.$refs.dform.validate((valid, error) => {
        if (!valid) {
          return;
        }
        let { $index, ...data } = this.dform;
        this.form.bizArgInfos.splice($index, 1, data);
        this.isShowDDialog = false;
      });
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-25 16:03:14
     * @Desc: 保存事件参数配置
     */
    onSubmit(taskStatus, isWant) {
      this.taskStatus = taskStatus;
      if (taskStatus == 1) {
        this.rules = {
          ...this.rules,
          sendConfig: [{ required: false, message: "请配置任务内容", trigger: "change" }],
          targetGroupType: [{ required: false, message: "请选择群发任务对象", trigger: "change" }],
          cardLevel: [{ required: false, message: "请选择卡等级", trigger: "blur" }],
          expectSendTimeType: [
            {
              required: false,
              validator: validateExpectSendTimeType(this),
              trigger: "change"
            }
          ]
        };
      } else {
        this.rules = { ...this.Rules };
      }
      this.$nextTick(() => {
        this.$refs.pageform.validate(async (valid, error) => {
          if (!valid) {
            this.isShow = false;
            return;
          }

          let { saveEventSubmitData, mallId } = this;

          let { eventSendConfigList = [], eventId } = saveEventSubmitData;
          let arr = eventSendConfigList.map(item => item.channelId);
          if (arr.includes(2) && !isWant) {
            let result = await getEventAuthStatistics({ eventId, mallId });
            let { m, d = [] } = result;
            if (m == 1) {
              let textarr = d.map(
                item =>
                  `共计${item.authCount}人订阅了模板<span style="color:#f56c6c">${item.templateTitle}</span>`
              );
              this.subscribeText = textarr.join();
            }

            this.isShow = true;
            return;
          }

          if (eventSendConfigList.length) {
            let res = await saveSendConfig(saveEventSubmitData);
            if (res.m != 1) {
              return;
            }
          }
          let specialType = "";
          if (eventSendConfigList && eventSendConfigList.length) {
            const _item = eventSendConfigList.find(f => f.isDelete !== 1);
            if (_item && _item.channelId) {
              this.ChannelOptionsData.forEach(f => {
                const i = f.options.find(ff => ff.channelId === _item.channelId);
                if (i) {
                  specialType = i.specialType;
                }
              });
            }
          }

          let {
            target: targetData,
            task: taskData,
            form: {
              taskId,
              sendConfig,
              targetGroupType,
              userIdentity,
              fileName,
              fileUrl,
              cardLevel,
              gender,
              ageMin,
              ageMax,
              taskName,
              expectSendTimeType,
              expectSendTime
            }
          } = this;
          let target = {
            ...targetData,
            targetGroupType,
            userIdentity,
            fileName,
            fileUrl,
            cardLevel: cardLevel.join(),
            gender,
            ageMin,
            ageMax
          };
          if (specialType === 1) {
            target.specialType = 1;
          }
          //重新上传文件或者用户身份变了
          if (fileUrl != this.fileUrlCopy || userIdentity != this.userIdentityCopy) {
            taskId = "";
          }
          target = { ...target, taskId };
          let task = {
            ...taskData,
            taskName,
            taskStatus,
            expectSendTimeType,
            expectSendTime: expectSendTime ? expectSendTime : "",
            channelSource: 'InitiativePush'
          };
          if (target.targetGroupType == 4) {
            target.thirdId = this.weComData.id;
            target.thirdDesc = this.weComData.filterPattern;
          }
          if (target.targetGroupType == 5) {
            target.thirdId = this.weComType2Data.id;
            target.thirdDesc = this.weComType2Data.filterPattern;
          }

          let data = { mallId, sendConfig, target, task };
          saveTask(data).then(res => {
            let { m, d } = res;
            if (m == 1) {
              this.$message({
                message: "提交成功",
                type: "success",
                offset: 70,
                duration: 2000,
                onClose: () => {
                  this.$router.go(-1);
                }
              });
            } else {
              let { isedit } = this.$route.query;
              let { eventId } = saveEventSubmitData;
              if (!isedit && eventId) {
                deleteEventAllTemp({
                  eventId,
                  mallId
                }).then(res => {});
              }
            }
          });
        });
      });
    }
  }
};
</script>
<style lang="scss" scoped>
div {
  color: #606266;
}
::v-deep .mass-msgcomponent {
  .mg-box {
    min-height: auto;
  }
  .mg-tit-bar {
    display: none;
  }
  .mg-edit-box {
    padding: 0px;
  }
}
.userid-item {
  color: #707979;
  font-size: 13px;
  line-height: 1.5;
  padding: 2px 0px;
}
.upload-btn-container {
  display: flex;
}
</style>
