<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ pagetitle }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="form" :model="form" :rules="rules" label-width="230px" size="large">
            <el-form-item label="业务" prop="eventInfo.moduleId">
              <el-select
                class="wd-400"
                v-model="form.eventInfo.moduleId"
                clearable
                @change="changeHandle"
                placeholder="请选择业务"
              >
                <el-option
                  v-for="(item, index) in businessOptions"
                  :key="index"
                  :value="item.moduleId"
                  :label="item.moduleName"
                ></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="事件名称" prop="eventInfo.eventName">
              <el-input
                clearable
                v-model="form.eventInfo.eventName"
                placeholder="请输入内容"
                class="wd-400"
              ></el-input>
            </el-form-item>
            <el-form-item label="事件标记" prop="eventInfo.eventLabel">
              <el-input
                clearable
                v-model="form.eventInfo.eventLabel"
                placeholder="请输入内容"
                class="wd-400"
              ></el-input>
            </el-form-item>
            <el-form-item label="是否定制">
              <el-switch
                v-model="form.eventInfo.isCustom"
                :active-value="1"
                :inactive-value="0"
              ></el-switch>
            </el-form-item>
            <el-form-item
              label="定制商场"
              prop="eventInfo.mallIds"
              v-if="form.eventInfo.isCustom == 1"
            >
              <el-select
                class="wd-400"
                v-model="form.eventInfo.mallIdss"
                clearable
                filterable
                multiple
                @change="mallIdHandle"
                placeholder="请选择商场"
              >
                <el-option
                  v-for="(item, index) in mallOptions"
                  :key="index"
                  :value="item.mallId"
                  :label="`${item.mallName}(${item.mallId})`"
                ></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="是否隐藏事件模板配置">
              <el-switch
                v-model="form.eventInfo.showType"
                :active-value="1"
                :inactive-value="0"
              ></el-switch>
            </el-form-item>
            <!-- <el-form-item label="默认跳转地址" prop="redirectInfo.redirectUrl" v-if="isEdit">
              <el-input
                clearable
                v-model="form.redirectInfo.redirectUrl"
                placeholder="请输入内容"
                class="wd-400"
              ></el-input>
              <p
                style="color: #606060"
                v-html="
                  `注：支持占位符：{{mallId}}，和所有业务传入的参数，注意参数占位符区分大小写`
                "
              ></p>
            </el-form-item> -->
            <el-form-item class="is-required" label="默认跳转地址" prop="" >
              <system
                style="width: 100%"
                ref="formOpenUrlRef"
                :iscross="false"
                :isInline="false"
                :sysOption="sysOption"
                :isPianYi="true"
                :sysFuncId="formOpenUrl.funcId"
                :sysRes="formOpenUrl.resList[0]"
                :mallID="0"
                @typeHandle="typeHandle"
                @getResDesc="getResDesc"
                v-if="formOpenUrl.resList && formOpenUrl.resList.length"
                tip="请选择默认跳转地址"
              ></system>
              <p
                style="color: #606060"
                v-html="
                  `注：支持占位符：{{mallId}}，和所有业务传入的参数，注意参数占位符区分大小写`
                "
              ></p>
            </el-form-item>
            <el-form-item label="默认跳转地址标题" prop="redirectInfo.title">
              <el-input
                clearable
                v-model="form.redirectInfo.title"
                placeholder="请输入内容"
                class="wd-400"
              ></el-input>
            </el-form-item>
            <div>
              <div class="mg-operation3-box">
                <el-button type="primary" @click="addBusinessHandle" plain>新增</el-button>
              </div>
              <div class="mg-result-box mg-b-20">
                <el-table
                  v-loading="loading"
                  :data="form.bizArgInfos"
                  :row-class-name="rowHandle"
                  stripe
                >
                  <el-table-column prop="id" label="序号" width=""></el-table-column>
                  <el-table-column prop="argName" label="参数中文名" width=""></el-table-column>
                  <el-table-column prop="argLabel" label="参数标记" width=""></el-table-column>
                  <el-table-column prop="argDesc" label="参数示例值" width=""></el-table-column>
                  <el-table-column label="参数类型" width="">
                    <template slot-scope="scope">
                      {{ argTypeHandle(scope.row.argType) }}
                    </template>
                  </el-table-column>
                  <el-table-column prop="updater" label="修改人" width=""></el-table-column>
                  <el-table-column prop="updateTime" label="修改时间" width=""></el-table-column>
                  <el-table-column prop="operation" label="操作" width="150" fixed="right">
                    <template slot-scope="scope">
                      <el-button type="text" size="small" @click="editHandle(scope)"
                        >编辑</el-button
                      >
                      <el-button type="text" size="small" @click="deleteHandle(scope)"
                        >删除
                      </el-button>
                    </template>
                  </el-table-column>
                </el-table>
                <!-- <div class="row-empty" v-show="isShowEmpty">暂无数据</div> -->
              </div>
            </div>
            <el-form-item>
              <el-button @click="$router.go(-1)">取消</el-button>
              <el-button type="primary" @click.prevent="onSubmit">确定</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
    <el-dialog :title="dTitle" :visible.sync="isShowDDialog" width="700px">
      <el-form
        ref="dform"
        label-width="130px"
        :model="dform"
        size="large"
        :rules="drules"
        v-if="isShowDDialog"
      >
        <el-form-item label="参数中文名" class="mg-b-0" prop="argName">
          <el-input
            v-model="dform.argName"
            clearable
            maxlength="20"
            placeholder="请输入参数中文名"
            class="wd-400"
          ></el-input>
        </el-form-item>
        <el-form-item label="参数标记" class="mg-b-0" prop="argLabel">
          <el-input
            v-model="dform.argLabel"
            maxlength="32"
            clearable
            placeholder="请输入参数标记"
            class="wd-400"
          ></el-input>
        </el-form-item>
        <el-form-item label="参数示例值" class="mg-b-0" prop="argDesc">
          <el-input
            v-model="dform.argDesc"
            maxlength="32"
            clearable
            placeholder="请输入参数示例值"
            class="wd-400"
          ></el-input>
        </el-form-item>
        <el-form-item label="参数类型" prop="argType">
          <el-select
            class="wd-400"
            v-model="dform.argType"
            clearable
            multiple
            placeholder="请选择参数类型"
          >
            <el-option
              v-for="(item, index) in argoptions"
              :key="index"
              :value="item.value"
              :label="item.name"
            ></el-option>
          </el-select>
          <el-popover placement="top-start" width="400" trigger="hover" content="">
            <div>
              <p class="mg-b-5">
                thing: 10个汉字内；纯英文名20个字母内；中文和字母混合按中文名算。
              </p>
              <p class="mg-b-5">number: 仅支持数字数字32位以内，可带小数。</p>
              <p class="mg-b-5">letter: 仅支持英文字母，32位以内。</p>
              <p class="mg-b-5">symbol: 5位以内符号。</p>
              <p class="mg-b-5">character_string: 32位以内数字、字母或符号。</p>
              <p class="mg-b-5">time: 24小时制支持+年月日，时间段则两个时间点之间用“~”符号连接。</p>
              <p class="mg-b-5">date: 年月日，时间段则两个时间点之间用“~”符号连接。</p>
              <p class="mg-b-5">amount: 1个币种符号+10位以内纯数字，可带小数，结尾可带“元”。</p>
              <p class="mg-b-5">phone_number: 17位以内，数字、符号。</p>
              <p class="mg-b-5">
                car_number: 仅支持车牌号，8位以内，第一位与最后一位可为汉字，其余为字母或数字。
              </p>
              <p class="mg-b-5">
                name: 10个汉字内；纯英文名20个字母内；中文和字母混合按中文名算，10个字内。
              </p>
              <p class="mg-b-5">phrase: 5个以内纯汉字。</p>
            </div>

            <i slot="reference" class="el-icon-question mg-l-10"></i>
          </el-popover>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowDDialog = false" size="medium">取 消</el-button>
        <el-button type="primary" @click="addConfirmHandle" size="medium" v-if="isAdd"
          >确 定
        </el-button>
        <el-button type="primary" @click="updateConfirmHandle" size="medium" v-else
          >确 定</el-button
        >
      </div>
    </el-dialog>
  </div>
</template>

<script>
import System from "mp.sys";
import { updateRes, getRes } from "@/api/system";
import {
  getModules,
  saveBizEventConfig,
  getBizEventAllConfig,
  getAllMallList,
  getResNewUrl
} from "@/api/message";
import { argoptions } from "@/utils/common";
const dform = { argName: "", argLabel: "", argDesc: "", argType: [] };
const sysOption = [
  { value: 1, text: "系统功能页面选择", show: true },
  { value: 2, text: "自定义地址输入", show: true }
];
export default {
  data() {
    return {
      form: {
        eventInfo: { moduleId: "", mallIds: "" },
        redirectInfo: {
          title: '',
          funcId: ''
        },
        bizArgInfos: []
      },
      formOpenUrl: {
        funcId: "",
        resList: [{}]
      },
      loading: false,
      isAdd: false,
      dTitle: "新增参数",
      isShowDDialog: false,
      dform: { ...dform },
      argoptions,
      businessOptions: [],
      mallOptions: [],
      rules: {
        "eventInfo.moduleId": [{ required: true, message: "请选择业务", trigger: "change" }],
        "eventInfo.eventName": [{ required: true, message: "请输入事件名称", trigger: "blur" }],
        "eventInfo.eventLabel": [{ required: true, message: "请输入事件标记", trigger: "blur" }],
        "eventInfo.mallIds": [{ required: true, message: "请选择定制商场", trigger: "blur" }],
        "redirectInfo.title": [
          { required: true, message: "请输入默认跳转地址标题", trigger: "blur" }
        ],
        "redirectInfo.redirectUrl": [
          { required: true, message: "请输入默认跳转地址", trigger: "blur" }
        ]
      },
      drules: {
        argName: [{ required: true, message: "请输入参数中文名", trigger: "blur" }],
        argLabel: [{ required: true, message: "请输入参数标记", trigger: "blur" }],
        argDesc: [{ required: true, message: "请输入参数示例值", trigger: "blur" }],
        argType: [{ required: true, message: "请选择参数类型", trigger: "change" }]
      },
      sysOption: [...sysOption],
      isEdit: this.$route.query.eventId ? true : false
    };
  },
  components: {
    System
  },
  mounted() {
    this.getModules();
    this.getAllMallList();
    this.getBizEventAllConfig();
  },
  computed: {
    isShowEmpty() {
      return this.form.bizArgInfos.every(item => item.isDelete == 1);
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-25 16:03:53
     * @Desc: 新增和编辑的页面title
     */
    pagetitle() {
      return this.$route.query.eventId ? "编辑事件" : "新增事件";
    }
  },
  methods: {
    /**
     * @Author: fdb
     * @Date: 2021-08-25 16:04:24
     * @Desc: 参数列表隐藏标记删除的一行数据
     */
    rowHandle({ row }) {
      let { isDelete } = row;
      return isDelete == 1 ? "row-hide" : "";
    },
    mallIdHandle(val) {
      this.form.eventInfo.mallIds = val.join();
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-25 14:27:59
     * @Desc:  业务下拉框切换
     * @val:业务moduleId
     */
    changeHandle(val) {
      let { businessOptions, form } = this;
      let opt = businessOptions.find(item => item.moduleId == val);
      this.form.eventInfo = { ...form.eventInfo, ...opt };
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-25 15:57:15
     * @Desc: 获取商场列表
     */
    getAllMallList() {
      getAllMallList().then(res => {
        let { m, d } = res;
        if (m == 1) {
          this.mallOptions = d || [];
        }
      });
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-25 15:57:43
     * @Desc: 获取事件参数配置详细信息
     */
    getBizEventAllConfig() {
      let { eventId } = this.$route.query;
      if (eventId) {
        getBizEventAllConfig({ eventId }).then(res => {
          let { m, d } = res;
          let { eventInfo, redirectInfo, bizArgInfos } = d;
          if (m == 1) {
            let { mallIds } = eventInfo;
            let mallIdss = mallIds ? mallIds.split(",") : [];
            eventInfo.mallIdss = mallIdss.map(item => {
              return Number(item);
            });
            this.form = { eventInfo, redirectInfo, bizArgInfos };
            if(redirectInfo.funcId) {
              this.setSysfunc(redirectInfo.funcId)
            }
          }
        });
      }
    },
    setSysfunc(sysFuncId) {
      if (sysFuncId == -1) {
        this.formOpenUrl.funcId = -1;
      } else {
        let resIDList = [sysFuncId];
        getRes({ resIDList }).then(res => {
          const data = res?.d || [{}];
          this.formOpenUrl.resList = data;
        });
      }
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-25 15:58:23
     * @Desc: 获取业务下拉框数据
     */
    async getModules() {
      let { d } = await getModules({});
      this.businessOptions = d || [];
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-25 15:58:59
     * @Desc:  参数类型转换 1->thing
     * @argtype:  参数类型值
     */
    argTypeHandle(argtype = []) {
      let { argoptions } = this;
      let newarr = argtype.map(value => {
        let o = argoptions.filter(item => item.value == value)[0] || {};
        return o.name;
      });
      return newarr.join();
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-25 15:59:58
     * @Desc: 新增参数
     */
    addBusinessHandle() {
      this.isShowDDialog = true;
      this.isAdd = true;
      this.dTitle = "新增参数";
      this.dform = { ...dform };
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-25 16:00:10
     * @Desc: 编辑参数
     * @scope: 列表每行对应列字段的数据
     */
    editHandle(scope) {
      let { $index, row } = scope;
      this.dform = { ...row, $index };
      this.isShowDDialog = true;
      this.isAdd = false;
      this.dTitle = "编辑参数";
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-25 16:01:07
     * @Desc: 删除参数
     * @scope: 列表每行对应列字段的数据
     */
    deleteHandle(scope) {
      let { $index, row } = scope;
      let { isDelete } = row;
      if (isDelete == 0) {
        row.isDelete = 1;
      } else {
        this.form.bizArgInfos.splice($index, 1);
      }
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
    async onSubmit() {
      this.$refs.form.validate((valid, error) => {
        this.$refs.formOpenUrlRef.getRefForm().validate(async (svalid, error) => {
          if (!valid || !svalid) {
            return;
          }
          let openUrlData = this.$refs.formOpenUrlRef.getData();
          openUrlData = { ...openUrlData, MallID: 0 };
          let updateList = [openUrlData];
          let res = await updateRes({ updateList });
          let [sysFuncId] = res.d || [];
          this.form.redirectInfo.funcId = sysFuncId;
          this.saveHandle();
        });
      });
    },
    saveHandle() {
      let form = this.form;
      if(form.eventInfo.isCustom !== 1) form.eventInfo.mallIds = ''
      let { bizArgInfos: biz } = form;
      let bizArgInfos = _.cloneDeep(biz);
      bizArgInfos.forEach(item => {
        item.argType = item.argType.reduce(function(prev, curr) {
          return prev + curr;
        });
      });

      let data = { ...form, bizArgInfos };

      saveBizEventConfig(data).then(res => {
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
        }
      });
    },
    typeHandle(val) {
      if(val == 2) {
        this.form.redirectInfo.title = '自定义地址'
      }
    },
    getResDesc(val) {
      if(val) {
        this.form.redirectInfo.title = val
      }
    },
  }
};
</script>
<style>
.row-hide {
  display: none;
}
.row-empty {
  text-align: center;
  color: #909399;
  line-height: 60px;
}
</style>
