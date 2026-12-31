<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ pagetitle }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form
            ref="form"
            :model="form"
            :rules="Rules"
            label-width="120px"
            :disabled="isDisabled"
          >
            <div class="portlet-title">基础配置：</div>
            <el-form-item label="任务名称：" prop="taskName">
              <el-input
                clearable
                v-model="form.taskName"
                placeholder="不对外展示，仅区分消息配置"
                maxlength="15"
                class="wd-400"
                show-word-limit
              ></el-input>
            </el-form-item>
            <el-form-item label="任务周期：" prop="periodType">
              <el-radio-group v-model="form.periodType">
                <el-radio :label="1">长期有效</el-radio>
                <el-radio :label="2">自定义时间有效</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="有效时间：" v-if="form.periodType === 2" prop="startTime">
              <el-date-picker
                v-model="dateTimeValue"
                type="datetimerange"
                class="mg-el-datetimerage"
                range-separator="至"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                value-format="yyyy-MM-dd HH:mm:ss"
                format="yyyy-MM-dd HH:mm:ss"
                :default-time="['00:00:00', '23:59:59']"
                :picker-options="pickerOptions"
              >
              </el-date-picker>
            </el-form-item>
            <el-form-item label="通知对象：" prop="notifyRecipients">
              <div>
                <el-table style="width: 800px;" :data="form.notifyRecipients">
                  <el-table-column label="序号" type="index" width="80"> </el-table-column>
                  <el-table-column label="客服经理账号">
                    <template slot-scope="{ row, $index }">
                      <el-form-item
                        style="margin-top: 15px"
                        :prop="'notifyRecipients.' + $index + '.managerId'"
                        :rules="{
                          required: true,
                          message: '客服经理账号为空',
                          trigger: 'change'
                        }"
                      >
                        <el-select
                          v-model="row.managerId"
                          placeholder="请选择"
                          @change="handleChangeManager($event, row)"
                          style="width: 100%;"
                        >
                          <el-option
                            v-for="item in managerArr"
                            :key="item.managerId"
                            :label="item.managerAccount + '(' + item.managerName + ')'"
                            :value="item.managerId"
                          >
                          </el-option>
                        </el-select>
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="关联企微账号" prop="请选择">
                    <template slot-scope="{ row, $index }">
                      <el-form-item
                        style="margin-top: 15px"
                        :prop="'notifyRecipients.' + $index + '.weComId'"
                        :rules="{
                          required: true,
                          message: '关联企微账号为空',
                          trigger: 'change'
                        }"
                      >
                        <el-select
                          v-model="row.weComId"
                          @change="handleChangeWecom($event, row)"
                          style="width: 100%;"
                        >
                          <el-option
                            v-for="item in wecomArr"
                            :key="item.weComId"
                            :label="item.weComAccount"
                            :value="item.weComId"
                          ></el-option>
                        </el-select>
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="操作" width="100">
                    <template slot-scope="{ row, $index }">
                      <el-button type="text" size="large" @click="handleDelTable($index)"
                        >删除</el-button
                      >
                    </template>
                  </el-table-column>
                </el-table>
                <el-row class="top10">
                  <el-button type="primary" plain @click="addRow">＋新增</el-button>
                </el-row>
                <div style="color: #999;">
                  创建对应客户标签对应的企微二维码名称，用户可自行选择对应的客户联系人进行添加
                </div>
              </div>
            </el-form-item>
            <el-form-item label="通知节点：" prop="notifyNode">
              <div>
                <el-row>
                  <el-radio-group v-model="form.notifyNode">
                    <el-radio :label="1">重要客户到店提醒</el-radio>
                  </el-radio-group>
                  <el-link
                    type="primary"
                    style="margin-left: 10px;line-height: 1;font-size: 12px;"
                    :href="linkUrl"
                    target="_blank"
                    >查看重要客户列表</el-link
                  >
                </el-row>
              </div>
              <div style="color: #999;">
                注意：消费提醒基于客户消费积分，在客户进行消费积分录入时触发消息通知；该通知需提前配置客户经理功能，才可以生效
              </div>
            </el-form-item>

            <div class="portlet-title">通知模板配置：</div>
            <el-form-item label="消息通知类型：" prop="templates[0].msgType">
              <el-radio-group v-model="form.templates[0].msgType">
                <el-radio :label="1">文本消息</el-radio>
                <el-radio :label="2">文本卡片消息</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item>
              <template>
                <el-row type="flex" class="card-row">
                  <el-col style="margin-right: 50px; margin-left: -118px;">
                    <template v-if="form.templates[0].msgType === 1">
                      <el-form-item label="通知内容：" prop="templates[0].content">
                        <el-input
                          id="araeNodes"
                          ref="keyinput0"
                          v-model="content1"
                          style="width: 600px"
                          :rows="25"
                          type="textarea"
                          maxlength="1000"
                          placeholder="最多录入1000个字符"
                          show-word-limit
                          clearable
                          @click.native="
                            recordCursorPosition($event, 'keyinput0', 'content1', 'textarea')
                          "
                          @input="recordCursorPosition($event, 'keyinput0', 'content1', 'textarea')"
                        />
                      </el-form-item>
                    </template>

                    <template v-if="form.templates[0].msgType === 2">
                      <el-form-item label="标题：" prop="templates[0].title">
                        <el-input
                          ref="keyinput1"
                          style="width: 600px;"
                          maxlength="128"
                          placeholder="最多录入128个字符"
                          show-word-limit
                          v-model="title"
                          clearable
                          @click.native="
                            recordCursorPosition($event, 'keyinput1', 'title', 'input')
                          "
                          @input="recordCursorPosition($event, 'keyinput1', 'title', 'input')"
                        ></el-input>
                      </el-form-item>
                      <el-form-item label="描述：" prop="templates[0].content">
                        <editor
                          ref="keyinput2"
                          v-model="content"
                          :disabled="isDisabled"
                          maxlength="512"
                          placeholder="最多录入512个字符"
                          @change="getChangeData"
                        ></editor>
                      </el-form-item>
                    </template>
                  </el-col>

                  <el-col v-if="form.templates[0].msgType && !isDisabled">
                    <div class="select-field">
                      <div class="field-title">可选字段变量</div>
                      <div class="field-list">
                        <div
                          v-for="item in selectDataList"
                          class="field-item"
                          @click="selectFieldHandle(item)"
                        >
                          {{ item.label }}
                        </div>
                      </div>
                    </div>
                  </el-col>
                </el-row>
              </template>
            </el-form-item>
            <el-form-item v-if="!isDisabled" label=" ">
              <el-button type="primary" @click="submitData('form')">提交</el-button>
              <el-button @click="$router.go(-1)">取消</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import editor from "./component/editor.vue";
import { mapGetters } from "vuex";
import {
  getAccountManagers,
  getWeComAccounts,
  getInitSettingData,
  postAMNotifySetting,
  getAMNotifySetting
} from "@/api/xinghe-api";

export default {
  components: {
    editor
  },
  data() {
    const Rules = {
      taskName: [{ required: true, message: "请输入发送任务名称", trigger: "change" }],
      periodType: [{ required: true, message: "请选择任务周期", trigger: "change" }],
      notifyNode: [{ required: true, message: "请选择通知节点", trigger: "change" }],
      startTime: [
        {
          required: true,
          message: "请选择有效时间",
          trigger: "change",
          validator: this.validateTime
        }
      ],
      notifyRecipients: [
        {
          type: "array",
          required: true,
          message: "请配置通知对象",
          trigger: "change",
          validator: this.validateNotifyRecipients
        }
      ],
      "templates[0].msgType": [
        {
          required: true,
          message: "请选择消息通知类型",
          trigger: "change"
        }
      ],
      "templates[0].title": [
        {
          required: true,
          message: "",
          trigger: "blur",
          validator: this.validateTitle
        }
      ],
      "templates[0].content": [
        {
          required: true,
          message: "",
          trigger: "blur",
          validator: this.validateContent
        }
      ]
    };

    return {
      Rules: {
        ...Rules
      },
      linkUrl: "",
      managerArr: [],
      wecomArr: [],
      selectDataList: [],
      form: {
        Id: 0,
        MallID: this.$route.query.mallID,
        notifyNode: 1,
        notifyRecipients: [],
        periodType: "", // 1:长期有效 2:自定义有效期
        startTime: "",
        endTime: "",
        taskName: "",
        templates: [
          {
            channel: 1,
            msgType: "",
            title: "",
            content: ""
          }
        ]
      },
      title: "",
      content: "",
      content1: "",
      cursorPosition: 0,
      inputRef: null,
      inputName: "",
      inputType: "",
      isDisabled: false,
      pickerOptions: {
        disabledDate: time => {
          return time.getTime() < Date.now() - 8.64e7;
        }
      },
    };
  },
  async mounted() {
    let { id, isedit } = this.$route.query;
    if (id) {
      this.isDisabled = isedit == 1 ? false : true;
    } else {
      this.isDisabled = false;
    }
    this.linkUrl = `${process.env.VUE_APP_CMX_MP}/CM/Customer/List?mallID=${this.mallId}&groupID=6`;
    this.getSettingData(() => {
      if (id) {
        this.getDetail();
      }
    });
    this.getAccountManagers();
    this.getWeComAccounts();
  },
  computed: {
    ...mapGetters(["mallId"]),
    pagetitle() {
      return this.isDisabled ? "查看配置" : this.$route.query.id ? "编辑配置" : "新增配置";
    },
    dateTimeValue: {
      get() {
        return this.form.startTime ? [this.form.startTime, this.form.endTime] : [];
      },
      set(value) {
        if (value?.length) {
          this.form.startTime = value[0];
          this.form.endTime = value[1];
        } else {
          this.form.startTime = ''
          this.form.endTime = ''
        }
      }
    }
  },
  methods: {
    getTemplatesValue(name) {
      let newValue = this[name];
      for (let i = 0; i < this.selectDataList.length; i++) {
        const item = this.selectDataList[i];
        let regex = new RegExp(`\\{\\{${item.label}\\}\\}`, "g");
        let name = `{{${item.value}}}`;
        newValue = newValue.replace(regex, name);
      }
      return newValue;
    },
    getTemplatesName(value) {
      let newValue = value;
      for (let i = 0; i < this.selectDataList.length; i++) {
        const item = this.selectDataList[i];
        let regex = new RegExp(`\\{\\{${item.value}\\}\\}`, "g");
        let name = `{{${item.label}}}`;
        newValue = newValue.replace(regex, name);
      }
      return newValue;
    },
    validateTime(rule, value, callback) {
      if (this.form.periodType === 2 && value === "") {
        callback(new Error(rule.message));
      } else {
        callback();
      }
    },
    validateNotifyRecipients(rule, value, callback) {
      if (!value.length) {
        callback(new Error(rule.message));
      } else {
        if (this.hasDuplicateSampleTypeId(value, "managerId", "weComId")) {
          callback(new Error("通知对象存在重复的配置项"));
        } else {
          callback();
        }
      }
    },
    validateTitle(rule, value, callback) {
      if (!value.length) {
        if (this.form.templates[0].msgType === 2) {
          callback(new Error("请输入标题"));
        } else {
          callback();
        }
      } else {
        callback();
      }
    },
    validateContent(rule, value, callback) {
      if (!value.length) {
        if (this.form.templates[0].msgType === 1) {
          callback(new Error("请输入内容"));
        } else if (this.form.templates[0].msgType === 2) {
          callback(new Error("请输入描述"));
        }
      } else {
        if (this.form.templates[0].msgType === 2) {
          if (value.length > 512) {
            callback(new Error("最多输入512字符"));
          } else {
            callback();
          }
        } else {
          callback();
        }
      }
    },
    async getDetail() {
      let { id: id } = this.$route.query;
      let res = await getAMNotifySetting({ id });
      if (res.d?.bizCode === 1) {
        this.form = res.d.data;
        const { msgType, title, content } = this.form.templates[0];
        if (msgType === 1) {
          this.content1 = this.getTemplatesName(content);
        } else if (msgType === 2) {
          this.title = this.getTemplatesName(title);
          this.content = this.getTemplatesName(content);
        }
      }
    },
    addRow() {
      this.form.notifyRecipients.push({
        managerAccount: "",
        managerId: "",
        managerMobile: "",
        managerName: "",
        weComAccount: "",
        weComId: "",
        weComName: ""
      });
    },
    //客户经理通知 页面初始化数据
    async getSettingData(cb) {
      try {
        let res = await getInitSettingData({});
        if (res.d?.bizCode === 1) {
          const result = res.d.data.fieldArgs;
          this.selectDataList = result.map(item => {
            return {
              label: item.key,
              value: item.val
            };
          });
        }
      } catch (e) {}
      cb && cb();
    },
    //获取客户经理账号
    async getAccountManagers() {
      let res = await getAccountManagers({});
      if (res.d?.bizCode === 1) {
        this.managerArr = res.d.data || [];
      }
    },
    //获取企微账号
    async getWeComAccounts() {
      let res = await getWeComAccounts({});
      if (res.d?.bizCode === 1) {
        this.wecomArr = res.d.data || [];
      }
    },
    //删除表格的当前行
    handleDelTable(index) {
      this.form.notifyRecipients.splice(index, 1);
    },
    recordCursorPosition(event, inputRef, inputName, inputType) {
      if (inputRef) {
        this.inputRef = this.$refs[inputRef];
        this.inputName = inputName;
        this.inputType = inputType;
        const inputElement = this.inputRef.$refs[inputType];
        this.cursorPosition = inputElement.selectionStart;
        console.log("光标起始位置:", inputElement.selectionStart);
      }
    },
    insertValue(inputRef, inputName, inputValue, inputType) {
      const currentValue = this[inputName];
      const start = this.cursorPosition;
      // 插入值
      this[inputName] = currentValue.slice(0, start) + inputValue + currentValue.slice(start);
      // 更新光标位置
      this.$nextTick(() => {
        setTimeout(() => {
          const input = inputRef.$refs[inputType];
          const newPosition = start + inputValue.length;
          input.setSelectionRange(newPosition, newPosition);
          input.focus();
        }, 100);
      });
    },
    insertValue2(inputRef, inputName, inputValue) {
      inputRef.setEditData(inputValue);
    },
    selectFieldHandle(item) {
      if (this.inputRef) {
        if (this.inputName === "content") {
          this.insertValue2(this.inputRef, this.inputName, `{{${item.label}}}`);
        } else {
          this.insertValue(this.inputRef, this.inputName, `{{${item.label}}}`, this.inputType);
        }
      }
    },
    // 检测是否存在重复的项
    hasDuplicateSampleTypeId(arr, p1, p2) {
      return arr.some((item, index, array) => {
        return (
          array.filter(innerItem => innerItem[p1] === item[p1] && innerItem[p2] === item[p2])
            .length > 1
        );
      });
    },
    // 保存数据
    submitData(formName) {
      const { msgType } = this.form.templates[0];
      if (msgType === 1) {
        this.form.templates[0].title = "";
        this.form.templates[0].content = this.getTemplatesValue("content1");
      } else if (msgType === 2) {
        this.form.templates[0].title = this.getTemplatesValue("title");
        this.form.templates[0].content = this.getTemplatesValue("content");
      }
      if (this.form.periodType === 1) {
        this.form.startTime = "";
        this.form.endTime = "";
      }
      this.$refs[formName].validate(async valid => {
        if (valid) {
          let res = await postAMNotifySetting({ ...this.form });
          if (res.d?.bizCode === 1) {
            this.$message.success("提交成功");
            this.$router.go(-1);
          }
        } else {
          console.log("验证失败");
          return false;
        }
      });
    },
    handleChangeManager(value, row) {
      const { managerAccount, managerMobile, managerName } = this.managerArr.find(
        item => item.managerId === value
      );
      row.managerAccount = managerAccount;
      row.managerMobile = managerMobile;
      row.managerName = managerName;
    },
    handleChangeWecom(value, row) {
      const { weComAccount, weComName } = this.wecomArr.find(item => item.weComId === value);
      row.weComAccount = weComAccount;
      row.weComName = weComName;
    },
    // 获取富文本光标位置
    getChangeData(e) {
      // console.log('e.content:', e.content)
      // console.log('e.content:', e.content.length)
      this.content = e.content;
      this.inputRef = this.$refs["keyinput2"];
      this.inputName = "content";
    }
  }
};
</script>

<style lang="scss" scoped>
.top10 {
  margin-top: 10px;
}

.portlet-title {
  margin-bottom: 10px;
  font-size: 16px;
  line-height: 40px;
  font-weight: bold;
}

::v-deep .select-field {
  padding: 0 15px;
  width: 240px;
  background-color: #f6f8f9;
  text-align: center;
  border-radius: 6px;
  position: relative;
  &::before {
    content: "";
    position: absolute;
    width: 0;
    height: 0;
    top: 40px;
    left: -30px;
    border: 15px solid transparent;
    border-color: transparent #f6f8f9 transparent transparent;
    z-index: 2;
  }
  .field-title {
    font-size: 15px;
    padding: 10px 0;
    font-weight: 550;
  }
  .field-list {
    height: 450px;
    overflow-y: scroll;
    overflow-x: hidden;
    &::-webkit-scrollbar-track-piece {
      background-color: transparent;
    }
    .field-item {
      font-size: 14px;
      padding: 12px 0;
      line-height: 1.5;
      text-overflow: ellipsis;
      white-space: nowrap;
      overflow: hidden;
      cursor: pointer;
      user-select: none;
      &:hover {
        background: rgba(#000, 0.03);
      }
    }
  }
}
</style>
