<template>
  <div>
    <div class="app-container">
      <div class="pg-box">
        <div class="pg-tit-bar">
          <h1>{{ this.$route.meta.title }}</h1>
        </div>
        <div class="pg-con-box">
          <div class="pg-operation-box-scope">
            <el-button
              type="primary"
              plain
              @click="handleAddRowClick"
              v-if="checkPermission('UserInfoFieldSetting')"
              >新增</el-button
            >
          </div>
          <div class="pg-result-box hasloading">
            <el-form :model="form" ref="form">
              <LoadingArea v-show="loading" />
              <transition name="fade">
                <el-table v-if="form.tableData.length" :data="form.tableData" class="table" stripe>
                  <el-table-column type="index" width="50">
                    <template slot-scope="scope">
                      <el-form-item>
                        {{ scope.$index + 1 }}
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="字段名称" width="150px">
                    <template slot="header">
                      <span style="color: red">*</span>
                      <span>字段名称</span>
                    </template>
                    <template slot-scope="scope">
                      <el-form-item
                        label=""
                        :prop="'tableData.' + scope.$index + '.codeName'"
                        :rules="rules.codeName"
                      >
                        <el-select v-model="scope.row.codeName" placeholder="请选择">
                          <el-option
                            v-for="item in userInfoFieldsFilter"
                            :key="item[0]"
                            :value="item[0]"
                            :label="item[1]"
                          ></el-option>
                        </el-select>
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="页面显示名称" width="180px">
                    <template slot="header">
                      <span style="color: red">*</span>
                      <span>页面显示名称</span>
                    </template>
                    <template slot-scope="scope">
                      <el-form-item
                        label=""
                        :prop="'tableData.' + scope.$index + '.displayName'"
                        :rules="rules.displayName"
                      >
                        <el-input
                          v-model="scope.row.displayName"
                          placeholder="请输入页面显示名称"
                        ></el-input>
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="输入类型" width="160px">
                    <template slot="header">
                      <span style="color: red">*</span>
                      <span>输入类型</span>
                    </template>
                    <template slot-scope="scope">
                      <el-form-item
                        label=""
                        :prop="'tableData.' + scope.$index + '.fieldType'"
                        :rules="rules.fieldType"
                      >
                        <el-select
                          v-model="scope.row.fieldType"
                          placeholder="请选择"
                          @change="inputTypeChange(scope.$index)"
                        >
                          <el-option
                            v-for="item in fieldInputTypeFilter"
                            :key="item[0]"
                            :value="Number(item[0])"
                            :label="item[1]"
                          ></el-option>
                        </el-select>
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="字段内容设置">
                    <el-table-column label="操作" width="60px">
                      <template slot-scope="scope">
                        <el-form-item
                          label=""
                          v-show="isShowFieldContentSetting(scope.row.fieldType)"
                        >
                          <el-button
                            type="text"
                            size="small"
                            @click="handleFiledContentClick(scope.$index)"
                            >设置</el-button
                          >
                        </el-form-item>
                      </template>
                    </el-table-column>
                    <el-table-column
                      label="选项内容"
                      class-name="field-content"
                      :show-overflow-tooltip="true"
                    >
                      <template slot-scope="scope">
                        <span class="mg-l-10 mg-b-18">{{ scope.row.fieldContent }}</span>
                      </template>
                    </el-table-column>
                  </el-table-column>
                  <!-- <el-table-column label="是否显示" width="120px">
                    <template slot="header">
                      <span style="color: red">*</span>
                      <span>是否显示</span>
                    </template>
                    <template slot-scope="scope">
                      <el-form-item
                        label=""
                        :prop="'tableData.' + scope.$index + '.isDisplay'"
                        :rules="rules.isDisplay"
                      >
                        <el-select v-model="scope.row.isDisplay" placeholder="请选择">
                          <el-option
                            v-for="item in yesNoOptions"
                            :key="item.value"
                            :value="item.value"
                            :label="item.label"
                          ></el-option>
                        </el-select>
                      </el-form-item>
                    </template>
                  </el-table-column> -->
                  <el-table-column label="是否必填" width="120px">
                    <template slot="header">
                      <span style="color: red">*</span>
                      <span>是否必填</span>
                    </template>
                    <template slot-scope="scope">
                      <el-form-item
                        label=""
                        :prop="'tableData.' + scope.$index + '.isRequired'"
                        :rules="rules.isRequired"
                      >
                        <el-select v-model="scope.row.isRequired" placeholder="请选择">
                          <el-option
                            v-for="item in yesNoOptions"
                            :key="item.value"
                            :value="item.value"
                            :label="item.label"
                          ></el-option>
                        </el-select>
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <!-- <el-table-column label="是否可修改" width="120px">
                    <template slot="header">
                      <span style="color: red">*</span>
                      <span>是否可修改</span>
                    </template>
                    <template slot-scope="scope">
                      <el-form-item
                        label=""
                        :prop="'tableData.' + scope.$index + '.isModified'"
                        :rules="rules.isModified"
                      >
                        <el-select v-model="scope.row.isModified" placeholder="请选择">
                          <el-option
                            v-for="item in yesNoOptions"
                            :key="item.value"
                            :value="item.value"
                            :label="item.label"
                          ></el-option>
                        </el-select>
                      </el-form-item>
                    </template>
                  </el-table-column> -->
                  <el-table-column label="最小长度" width="80px">
                    <template slot-scope="scope">
                      <el-form-item label="">
                        <el-input
                          v-model="scope.row.minLength"
                          onkeyup="this.value = this.value.replace(/[^\d.]/g,'');"
                          placeholder=""
                          style="width: 100%"
                          v-if="isShowLength(scope.row.fieldType)"
                        ></el-input>
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="最大长度" width="80px">
                    <template slot-scope="scope">
                      <el-form-item label="">
                        <el-input
                          v-model="scope.row.maxLength"
                          onkeyup="this.value = this.value.replace(/[^\d.]/g,'');"
                          placeholder=""
                          style="width: 100%"
                          v-if="isShowLength(scope.row.fieldType)"
                        ></el-input>
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="输入提示" width="200px">
                    <template slot-scope="scope">
                      <el-form-item label="">
                        <el-input v-model="scope.row.placeHolder" placeholder=""></el-input>
                      </el-form-item>
                    </template>
                  </el-table-column>
                  <el-table-column label="操作" fixed="right" width="80px">
                    <template slot-scope="scope">
                      <el-form-item>
                        <el-button
                          type="text"
                          size="small"
                          @click="handleRemoveRowClick(scope.$index)"
                          >删除
                        </el-button>
                      </el-form-item>
                    </template>
                  </el-table-column>
                </el-table>
              </transition>
              <EmptyArea v-show="!loading && !form.tableData.length" />
              <el-form-item v-if="form.tableData.length" label="" class="mg-t-20">
                <el-button
                  type="primary"
                  @click="handleSaveClick"
                  v-if="checkPermission('UserInfoFieldSetting')"
                  :disabled="saveDisable"
                  >保存</el-button
                >
              </el-form-item>
            </el-form>
          </div>
        </div>
      </div>
    </div>

    <el-dialog
      title="字段内容设置"
      :visible.sync="dialog.visible"
      :close-on-click-modal="false"
      :show-close="false"
      ref="dialog"
      :destroy-on-close="true"
    >
      <div>
        <el-form ref="dialogForm" :model="dialog" label-width="110px" :rules="rules">
          <!-- 单选 -->
          <div v-if="dialog.fieldType == 5">
            <el-form-item label="选项内容：" prop="form.fieldContent">
              <el-input
                v-model="dialog.form.fieldContent"
                placeholder=""
                type="textarea"
                :rows="10"
                @blur="handleFieldContentBlur"
              ></el-input>
            </el-form-item>
            <el-form-item label="选项设置说明：">
              <ul>
                <li>1、请输入对应选项，多个选项之间请用英文逗号“,”隔开；</li>
                <li>
                  2、若为第三方crm，请输入传入crm的枚举值和展示在用户端的选项值，枚举值和选项值之间用英文冒号“:”隔开，多个枚举值和选项值之间用英文逗号“,”隔开，格式为“枚举值1:选项值1,枚举值2:选项值2”，如“male:男,female:女”；
                </li>
                <li>
                  3、若为第三方crm，请保证第三方接口中有此字段，且选项顺序与接口中的枚举顺序相同。
                </li>
              </ul>
            </el-form-item>
          </div>
          <!-- 多选类 -->
          <div v-if="dialog.fieldType == 6">
            <el-form-item label="选项值：" prop="form.fieldContent">
              <el-input
                v-model="dialog.form.fieldContent"
                placeholder=""
                type="textarea"
                :rows="10"
                @blur="handleFieldContentBlur"
              ></el-input>
            </el-form-item>
            <el-form-item label="选项设置说明：">
              <ul>
                <li>1、请输入对应选项，多个选项之间请用英文逗号“,”隔开；</li>
                <li>
                  2、若为第三方crm，请输入传入crm的枚举值和展示在用户端的选项值，枚举值和选项值之间用英文冒号“:”隔开，多个枚举值和选项值之间用英文逗号“,”隔开，格式为“枚举值1:选项值1,枚举值2:选项值2”，如“male:男,female:女”；
                </li>
                <li>
                  3、若为第三方crm，请保证第三方接口中有此字段，且选项顺序与接口中的枚举顺序相同。
                </li>
              </ul>
            </el-form-item>
          </div>
          <!-- 多级下拉 -->
          <div v-if="dialog.fieldType == 10">
            <el-form-item label="选项值：" prop="form.fieldContent">
              <el-input
                v-model="dialog.form.fieldContent"
                placeholder=""
                type="textarea"
                :rows="15"
              ></el-input>
            </el-form-item>
            <el-form-item label="选项设置说明：">
              <ul>
                <li>1、请在框内输入选项内容，本控件类型最多支持三级选项结构；</li>
                <li>2、选项内容输入格式为json数组结构，请勿随意填写或修改此类型字段；</li>
                <li>
                  3、若为第三方CRM，请保证第三方接口中有此字段，且选项顺序与接口中的枚举顺序相。
                </li>
                <el-collapse>
                  <el-collapse-item name="json-format">
                    <template slot="title">
                      <span style="color: blue">选项格式如下（点击展开）</span>
                    </template>
                    <pre>{{ JSON.parse(jsonFormat) }} </pre>
                  </el-collapse-item>
                </el-collapse>
              </ul>
            </el-form-item>
          </div>
          <!-- 证件类 -->
          <div v-if="dialog.fieldType == 11">
            <el-form-item label="选项值：">
              <el-select
                v-model="dialog.form.fieldContentArray"
                multiple
                placeholder="请选择"
                style="width: 500px"
              >
                <el-option
                  v-for="item in customCredentialOptions"
                  :key="item.value"
                  :label="item.label"
                  :value="item.value"
                ></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="字段说明：">
              <ul>
                <li>
                  1、C端填入“身份证”、“港澳居民通行证”、“台湾居民通行证”、“护照”类型的证件号时会做格式判断；
                </li>
                <li>2、C端填入“其他”类型的证件号时，不做格式判断。</li>
              </ul>
            </el-form-item>
          </div>
        </el-form>
      </div>
      <div slot="footer" class="dialog-footer">
        <el-button @click="handleDialogFieldContentCancel">取 消</el-button>
        <el-button type="primary" @click="handleDialogFieldContentSubmit">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { userInfoFields, fieldInputType } from "@/utils/enum";
import { formatSelectContent, parseCascader, parseCity } from "@/utils/index";
import {
  getFieldSettingList,
  batchUpdateFieldSetting,
  deleteFieldSetting
} from "@/api/userinfo/index";
import { getCity } from "@/api/project/index";
import CityArea from "@/components/user/city";
import { mapGetters } from "vuex";

const fieldContentDialogFormData = {
  hasDefaultValue: 0,
  defaultValue: null
};

const rowData = {
  codeName: null,
  displayName: null,
  fieldType: null,
  hasDefaultValue: 0,
  defaultValue: null,
  isDisplay: null,
  isModified: null,
  isRequired: null,
  maxLength: null,
  minLength: null,
  placeHolder: null
};

export default {
  name: "UserInfoSetting",
  props: {},
  components: {
    CityArea
  },
  data() {
    var validateCodeName = (rule, value, callback) => {
      if (value === "" || value == null) {
        callback(new Error("请选择"));
      } else {
        let array = this.form.tableData.filter(t => t.codeName == value);
        if (array && array.length > 1) {
          callback(new Error("当前字段配置已存在"));
        } else {
          callback();
        }
      }
    };

    var validateDisplayName = (rule, value, callback) => {
      let array = this.form.tableData.filter(t => t.displayName == value);
      if (array && array.length > 1) {
        callback(new Error("页面显示名称重复"));
      } else {
        callback();
      }
    };

    var validateFieldContent = (rule, value, callback) => {
      if (this.dialog.fieldType == 5 || this.dialog.fieldType == 6) {
        let regex = RegExp(/[\"\”\“\&]/);
        if (regex.test(value)) {
          callback(new Error('请勿输入(",”，&)等特殊字符'));
        } else {
          let op = value
            .replace(/，/g, ",")
            .replace(/\n/g, "")
            .replace(/：/g, ":")
            .replace(/\s+/g, "");
          if (op.length == 0) {
            callback(new Error("请至少输入两个选项"));
            return;
          }
          let arr = value.split(",");
          if (arr.length < 2 || arr.length > 50) {
            callback(new Error("请输入2-50个选项"));
            return;
          }

          let arrTemp = this.unique(arr);
          if (arrTemp.length != arr.length) {
            callback(new Error("请勿输入重复选项"));
            return;
          }

          var isOne = false;
          var isTwo = false;
          var dictList = [];
          var isNnll = false;
          var isErr = false;
          for (var i = 0; i < arr.length; i++) {
            if (arr[i].length < 1 || arr[i].length > 30) {
              callback(new Error("每个选项的长度为1-30"));
              return;
            }

            var dict = arr[i].split(":");
            if (dict.length == 1) {
              isOne = true;
            } else if (dict.length == 2) {
              isTwo = true;
              dictList.push(dict[0]);
              if (dict[0] == "" || dict[1] == "") {
                isNnll = true;
              }
            } else {
              isErr = true;
            }
          }

          if (isErr) {
            callback(new Error("输入的数据格式错误！"));
            return;
          }

          if (isOne && isTwo) {
            callback(new Error("只能选择一种输入格式"));
            return;
          } else if (!isOne && isTwo) {
            var dicttemp = this.unique(dictList);
            if (dicttemp.length != arr.length) {
              callback(new Error("请勿输入重复枚举值"));
              return;
            }
          }

          if (isNnll) {
            callback(new Error("请输入完整信息"));
            return;
          }

          callback();
        }
      } else if (this.dialog.fieldType == 10) {
        try {
          if (!isNaN(value)) {
            callback("请输入正确的json格式");
          } else {
            JSON.parse(value);
            callback();
          }
        } catch (e) {
          callback("请输入正确的json格式");
        }
      } else {
        callback();
      }
    };

    return {
      form: {
        tableData: [],
        type: []
      },
      loading: true,
      dialog: {
        tableIndex: null,
        form: {
          hasDefaultValue: 0,
          defaultValue: null,
          fieldContent: null
        },
        visible: false,
        defaultValueOptions: null,
        fieldType: ""
      },
      userInfoFieldsFilter: Object.entries(userInfoFields),
      fieldInputTypeFilter: Object.entries(fieldInputType),
      yesNoOptions: [
        { label: "是", value: 1 },
        { label: "否", value: 0 }
      ],
      cityAddress: {},
      cascaderOptions: {},
      customCredentialOptions: [
        { label: "身份证", value: "身份证" },
        { label: "军官证", value: "军官证" },
        { label: "护照", value: "护照" },
        { label: "港澳居民通行证", value: "港澳居民通行证" },
        { label: "台湾居民通行", value: "台湾居民通行" },
        { label: "其他", value: "其他" }
      ],
      saveDisable: false,
      props: {
        value: "id",
        label: "name",
        lazy: true,
        lazyLoad(node, resolve) {
          const { value = 0, level } = node;
          getCity({ parentId: value }).then(result => {
            let data = result.data;
            data = data.map(item => {
              return { ...item, leaf: level >= 2 };
            });
            resolve(data);
          });
        }
      },
      rules: {
        codeName: [
          { required: true, trigger: "change", message: "请选择字段名称" },
          { validator: validateCodeName, trigger: "change" }
        ],
        displayName: [
          { required: true, trigger: "blur", message: "请输入页面显示名称" },
          { validator: validateDisplayName, trigger: "blur" }
        ],
        fieldType: [{ required: true, trigger: "change", message: "请选择输入类型" }],
        isDisplay: [{ required: true, trigger: "change", message: "请选择" }],
        isRequired: [{ required: true, trigger: "change", message: "请选择" }],
        isModified: [{ required: true, trigger: "change", message: "请选择" }],
        "form.fieldContent": [
          { required: true, trigger: "blur", message: "请输入选项内容" },
          { validator: validateFieldContent, trigger: "blur" }
        ],
        "form.defaultValue": [{ required: true, trigger: "change", message: "请选择默认值" }]
      },
      jsonFormat:
        '[{"code":1,"name":"1值名称","sub":[{"code":11,"name":"11值名称","sub":[{"code":111,"name":"111值名称"},{"code":112,"name":"112值名称"}]},{"code":12,"name":"12 值名称 ","sub":[{"code":121,"name":"121值名称"},{"code":122,"name":"122值名称"}]}]},{"code":2,"name":"2 值名称 ","sub":[{"code":21,"name":"21值名称"}]}]'
    };
  },
  watch: {},
  activated() {},
  created() {
    this.getFieldSettingList();
  },
  computed: {
    ...mapGetters(["groupId"])
  },
  mounted() {},
  methods: {
    // 查询列表
    getFieldSettingList() {
      this.loading = true;
      getFieldSettingList({ groupId: this.$store.getters.groupId }).then(res => {
        if (res && res.bizCode == 1) {
          this.form.tableData = res.data.map(item => {
            if (item.fieldType == 11) {
              item.fieldContentArray = item.fieldContent.split(",");
            }

            return item;
          });
        }
        this.loading = false;
      });
    },
    // 是否显示字段内容 “设置” 按钮
    isShowFieldContentSetting(val) {
      let array = [5, 6, 10, 11];
      return array.includes(val);
    },
    isShowLength(type) {
      return [1, 2, 3, 4, 11].includes(type);
    },
    inputTypeChange(index) {
      let currentData = this.form.tableData[index];
      currentData.fieldContent = null;
    },
    handleFiledContentClick(index) {
      let currentData = this.form.tableData[index];
      this.dialog.form = {
        hasDefaultValue: currentData.hasDefaultValue,
        defaultValue: currentData.defaultValue,
        fieldContent: currentData.fieldContent,
        fieldContentArray: currentData.fieldContentArray
      };
      this.dialog.fieldType = currentData.fieldType;

      // 省市区时
      if (this.dialog.fieldType == 9) {
        this.cityAddress = currentData.defaultValue;
        //this.dialog.form.defaultValue = this.parseCity(currentData.defaultValue);
      } else if (this.dialog.fieldType == 5) {
        this.handleFieldContentBlur();
      } else if (this.dialog.fieldType == 6) {
        if (currentData.defaultValue != null && currentData.defaultValue != "") {
          //this.dialog.form.defaultValue = currentData.defaultValue.split(",");
        }
        this.handleFieldContentBlur();
      } else if (this.dialog.fieldType == 10) {
        this.cascaderOptions = JSON.parse(currentData.fieldContent);
        //this.dialog.form.defaultValue = parseCascader(currentData.defaultValue);
        this.dialog.form.selectedCustomCascaderValue = currentData.defaultValue;
      }

      this.dialog.tableIndex = index;
      this.dialog.visible = true;
    },
    handleDialogFieldContentCancel() {
      this.dialog.form = fieldContentDialogFormData;
      this.dialog.visible = false;
    },
    // 切换选项时
    handleRadioGroupChange(val) {
      // 无默认选项初始化
      if (val == 0) {
        this.dialog.form.defaultValue = "";
        // this.cityAddress = {};
        this.dialog.defaultValueOptions = [];
      } else {
        this.handleFieldContentBlur();
      }
    },
    // 转换选项值格式为elementui控件需要的格式
    handleFieldContentBlur() {
      let content = this.dialog.form.fieldContent;
      let tempContent = formatSelectContent(content);

      this.dialog.defaultValueOptions = tempContent;
    },
    // 字段内容设置
    handleDialogFieldContentSubmit() {
      this.$refs.dialogForm.validate((valid, error) => {
        if (!valid) {
          return false;
        }

        let index = this.dialog.tableIndex;
        let currentData = this.form.tableData[index];

        if (currentData.fieldType == 10) {
          try {
            JSON.parse(this.dialog.form.fieldContent);
          } catch (e) {
            this.$message.error("请输入正确的json格式");
            return;
          }
        }

        currentData.hasDefaultValue = this.dialog.form.hasDefaultValue;
        currentData.defaultValue = this.dialog.form.defaultValue;
        currentData.fieldContent = this.dialog.form.fieldContent;

        if (currentData.fieldType == 6 && currentData.defaultValue != null) {
          if (currentData.hasDefaultValue) {
            currentData.defaultValue = currentData.defaultValue.toString();
          } else {
            currentData.defaultValue = "";
          }
        } else if (currentData.fieldType == 9) {
          if (currentData.hasDefaultValue) {
            currentData.defaultValue = this.cityAddress;
          } else {
            currentData.defaultValue = "";
          }
        } else if (currentData.fieldType == 10) {
          if (currentData.hasDefaultValue) {
            currentData.defaultValue = this.dialog.form.selectedCustomCascaderValue;
          } else {
            currentData.defaultValue = "";
          }
        } else if (currentData.fieldType == 11) {
          currentData.fieldContent = this.dialog.form.fieldContentArray.toString();
        }

        this.$set(this.form.tableData, index, currentData);

        this.dialog.form = fieldContentDialogFormData;
        this.dialog.visible = false;
      });
    },
    // 删除行
    handleRemoveRowClick(index) {
      let currentData = this.form.tableData[index];
      if (!currentData.id) {
        this.form.tableData.splice(index, 1);
        return;
      }

      this.$confirm("此操作将永久删除该配置，是否继续？", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          deleteFieldSetting(currentData.id).then(res => {
            if (res.bizCode == 1) {
              this.form.tableData.splice(index, 1);
              this.$message.success("删除成功");
            } else {
              this.$message.error(res.msg);
            }
          });
        })
        .catch(() => {
          this.$message({
            type: "info",
            message: "已取消删除"
          });
        });
    },
    // 新增行
    handleAddRowClick() {
      this.form.tableData.push({ groupId: this.$store.getters.groupId, ...rowData });
    },
    handleCascaderChange(val) {
      let node = this.$refs.customCascader.getCheckedNodes(),
        cityarea = {};
      if (!node.length) {
        return;
      }
      let { path, pathLabels } = node[0];
      let customArray = [];
      for (let index = 0; index < path.length; index++) {
        customArray.push(`${path[index]}:${pathLabels[index]}`);
      }

      cityarea = {
        provinceId: path[0],
        cityId: path[1],
        districtsId: path[2],
        province: pathLabels[0],
        city: pathLabels[1],
        districts: pathLabels[2]
      };
      this.dialog.form.defaultValue = val.toString();
      this.dialog.form.selectedCustomCascaderValue = customArray.toString();
    },
    // 保存
    handleSaveClick() {
      this.$refs.form.validate((valid, error) => {
        if (!valid) {
          return false;
        }

        let submitData = JSON.parse(JSON.stringify(this.form.tableData));

        let specialFieldTypes = [5, 6, 10, 11];
        let errorMsgs = [];
        let checkData = submitData.filter(t => specialFieldTypes.includes(t.fieldType));
        for (let item of checkData) {
          if (item.fieldContent == null || item.fieldContent == "") {
            errorMsgs.push(`${item.displayName}`);
            continue;
          }
        }

        if (errorMsgs.length > 0) {
          this.$message.error(`${errorMsgs.toString()} 没有配置可选项`);
          return;
        }

        this.saveDisable = true;

        batchUpdateFieldSetting(submitData)
          .then(res => {
            if (res.bizCode == 1) {
              this.$message.success("保存成功");

              this.getFieldSettingList();
            } else {
              this.$message.error(res.msg);
            }
          })
          .finally(() => {
            this.saveDisable = false;
          });
      });
    },
    cityChangeHandle(result) {
      let node = this.$refs.cascader.getCheckedNodes(),
        timer = null,
        cityarea = {};
      if (!node.length) {
        return;
      }

      let { path, pathLabels } = node[0];

      cityarea = {
        provinceId: path[0],
        cityId: path[1],
        districtsId: path[2],
        province: pathLabels[0],
        city: pathLabels[1],
        districts: pathLabels[2]
      };
      this.cityAddress = JSON.stringify(cityarea);
      //this.dialog.form.defaultValue = JSON.stringify(cityarea);
    },
    unique(arr) {
      var result = [],
        hash = {};
      for (var i = 0, elem; (elem = arr[i]) != null; i++) {
        if (!hash[elem.toLowerCase()]) {
          result.push(elem);
          hash[elem.toLowerCase()] = true;
        }
      }
      return result;
    },
    parseCity
  }
};
</script>
<style scoped>
.table >>> .el-form-item--small.el-form-item {
  margin-top: 18px;
}
.table >>> .el-tooltip {
  /* margin-bottom: 18px; */
}
.pg-operation-box-scope {
  margin: 0px 20px 20px 20px;
  padding-top: 20px;
}
pre {
  white-space: pre-wrap;
  word-wrap: break-word;
  font: 13px arial, sans-serif;
  line-height: 15px;
  border-collapse: collapse;
  font-family: serif;
  /* color: #080; */
}
</style>