<template>
  <customLayout :customTitle="`定制页面配置:${templateDetail.name}`">
    <div>
      <el-row>
        <el-col :span="8" class="content templateImgdiv">
          <el-image v-if="showImg" class="templateImg" :src="formatImgUrl(showImg)"></el-image>
        </el-col>
        <el-col :span="16" class="content">
          <div class="moduleContent">
            <vuedraggable v-model="templateDetail.modules">
              <div v-for="(module, index) in templateDetail.modules" @mouseleave="moduleout($event)"
                @mouseenter="moduleover(module)" :key="index" class="module">
                <div class="module-head">
                  <el-row>
                    <el-col :span="20" class="module-head-col">
                      <el-tooltip effect="dark" :content="`${module.show ? '展示' : '隐藏'}模块`" placement="top-start">
                        <el-switch v-model="module.show"> </el-switch>
                      </el-tooltip>
                      <el-tooltip effect="dark" :content="`模块id:${module.moduleId}`" placement="top-start">
                        <div>
                          <span v-if="!module.nameEdit" @click="module.nameEdit = true" class="module-name">{{
    module.name }}</span>
                          <el-input class="input" v-if="module.nameEdit" placeholder="请输入模块名" :style="{ width: '50%' }"
                            v-model="module.name">
                            <el-button slot="append" @click="nameEditClick(module)"
                              icon="el-icon-circle-check"></el-button>
                          </el-input>
                        </div>
                      </el-tooltip>
                    </el-col>

                    <el-col :span="2">
                      <el-tooltip v-if="module.showAddEle" class="item" effect="dark"
                        content="每个模块可包含多个元素,建议同一模块元素的结构相同" placement="top">
                        <el-button type="primary" @click="addelement(module)">添加元素</el-button>
                      </el-tooltip>
                    </el-col>
                    <el-col :span="2">
                      <el-link class="more_setting" v-if="checkPermission('CustomPageUpdate')" icon="el-icon-setting"
                        @click="more_setting(module)">更多设置
                      </el-link>
                    </el-col>
                  </el-row>
                </div>
                <div class="table">
                  <div class="table-header">
                    <div class="table-row">
                      <div class="table-col table-title" style="width: 50px;">
                      </div>
                      <div class="table-col table-title" style="width: 180px;">
                        元素名称
                      </div>
                      <div class="table-col table-title" style="width: 480px;">
                        {{ module.showLink ? "跳转链接" : "" }}
                      </div>
                      <div class="table-col table-title" style="width: 210px;">
                        操作
                      </div>
                    </div>
                  </div>
                  <vuedraggable v-model="module.elementList">
                    <div class="table-item" v-for="(row, $index) of module.elementList" :key="index + '_' + $index">
                      <div class="table-row">
                        <div class="table-col" style="width: 50px;" @click="$set(row, 'extend', !row.extend)">
                          <i class="el-icon-arrow-right" :class="{
    'down': row.extend
  }"></i>
                        </div>
                        <div class="table-col" style="width: 180px;">
                          <el-input v-model="module.elementList[$index].name" :id="`${module.moduleId}_${computeWeight(
    row,
    module.elementList.length - $index
  )}`
    " autocomplete="off" placeholder="请输入元素名称">
                          </el-input>
                        </div>
                        <div class="table-col" style="width: 480px;">
                          <el-tooltip v-if="module.showLink" class="item" effect="dark"
                            :disabled="row.linkConfig && row.linkConfig.Url == null || row.linkConfig && row.linkConfig.Url == ''"
                            :content="row.linkConfig && row.linkConfig.ResDesc" placement="top">
                            <el-link @click="editLink(index, $index)" type="primary">{{ row.linkConfig &&
    row.linkConfig.Url ? row.linkConfig.Url : "选择链接" }}
                            </el-link>
                          </el-tooltip>
                        </div>
                        <div class="tabel-col" style="width: 210px;">
                          <el-link v-if="module.showDelEle" @click="delElement(index, $index)" type="primary">
                            删除元素
                          </el-link>
                        </div>
                      </div>
                      <div class="table-extend" v-if="row.extend">
                        <el-link v-if="checkPermission('CustomPageUpdate')" class="addMateLink"
                          @click="addMeta(index, $index)" icon="el-icon-document-add">添加属性
                        </el-link>
                        <el-table class="module-meta" :data="row.metaDatas" style="width: 100%"
                          :row-class-name="tableRowClassName">
                          <el-table-column prop="name" label="属性名" width="180">
                          </el-table-column>
                          <el-table-column prop="type" label="属性类型" width="180">
                            <template slot-scope="{ row }">
                              {{ gettypeName(row.type) }}
                            </template>
                          </el-table-column>
                          <el-table-column prop="value" label="属性值" width="280">
                            <template slot-scope="{ row }">
                              <el-tooltip :content="row.explain" placement="top">
                                <el-image v-if="row.type === 4" :src="formatImgUrl(row.value, 100, 100)" fit="fill">
                                </el-image>
                                <el-color-picker v-else-if="row.type === 5" v-model="row.value"
                                  show-alpha></el-color-picker>
                                <div v-else-if="row.type === 7" v-html="row.value"></div>
                                <span v-else>
                                  {{ row.value }}
                                </span>
                              </el-tooltip>
                            </template>
                          </el-table-column>
                          <el-table-column label="操作">
                            <template slot-scope="slotProps">
                              <el-link @click="editMeta(slotProps.row, index, $index, slotProps.$index)"
                                type="primary">编辑
                              </el-link>
                              <el-divider v-if="checkPermission('CustomPageUpdate')" direction="vertical"></el-divider>
                              <el-link v-if="checkPermission('CustomPageUpdate')"
                                @click="delMeta(index, $index, slotProps.$index)" type="primary">删除
                              </el-link>
                              <el-divider v-if="CustomPageUpdate" direction="vertical"></el-divider>
                              <el-tooltip v-if="CustomPageUpdate" content="是否权限控制" placement="top">
                                <el-switch
                                  @change="PermissionChange(module.elementList, slotProps.row, slotProps.$index)"
                                  v-model="slotProps.row.hasPermission">
                                </el-switch>
                              </el-tooltip>
                            </template>
                          </el-table-column>
                        </el-table>
                      </div>
                    </div>
                  </vuedraggable>
                </div>
              </div>
            </vuedraggable>
          </div>
        </el-col>
      </el-row>
      <el-row type="flex" justify="end">
        <el-col :span="6">
          <el-button type="primary" @click="Save">保存</el-button>
        </el-col>
      </el-row>

    </div>
    <el-dialog title="选择链接" :visible.sync="showlinkConfig">
      <system ref="editSys" :sysRes="linkConfig" :isEdit="false" :mallID="mallId" :isSelect="false"></system>
      <div slot="footer" class="dialog-footer">
        <el-button @click="showlinkConfig = false">取 消</el-button>
        <el-button type="primary" @click="linkConfigOk">确 定</el-button>
      </div>
    </el-dialog>

    <el-dialog @close="MateDataclose" @open="MateDataOpen" title="编辑属性" width="600px" :visible.sync="showMateData">
      <el-form :model="mateData" ref="mateData" label-width="100px" class="mateData">
        <el-form-item label="属性英文名">
          <el-tooltip class="item" effect="dark" content="属性英文名为该属性的唯一标识，同一元素请勿使用相同的英文名" placement="top">
            <el-input v-if="checkPermission('CustomPageUpdate')" v-model="mateData.en_name" filterable clearable
              autocomplete="off" placeholder="请输入属性英文名称">
            </el-input>
            <span v-else>{{ mateData.en_name }}</span>
          </el-tooltip>
        </el-form-item>
        <el-form-item label="属性名">
          <el-input v-model="mateData.name" filterable clearable autocomplete="off" placeholder="请输入属性名称">
          </el-input>
        </el-form-item>
        <el-form-item label="类型">
          <el-select :style="{ width: '100%' }" @change="mateDataTypeChange" v-model="mateData.type" filterable
            placeholder="请选择">
            <el-option v-for="item in mateDataType" :key="item.txt" :label="item.txt" :value="item.val">
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="值">
          <el-input v-if="mateData.type === 1" v-model="mateData.value" filterable clearable autocomplete="off"
            placeholder="请输入属性值">
          </el-input>
          <el-input v-if="mateData.type === 2" type="textarea" :rows="3" v-model="mateData.value" filterable clearable
            autocomplete="off" placeholder="请输入属性值">
          </el-input>
          <el-date-picker v-if="mateData.type === 3" :style="{ width: '100%' }" value-format="yyyy-MM-dd HH:mm:ss"
            format="yyyy-MM-dd HH:mm:ss" v-model="mateData.value" type="datetime" placeholder="选择日期时间" align="right"
            :picker-options="pickerOptions">
          </el-date-picker>
          <div v-if="mateData.type === 4">
            <customUpload :Iconfontsize="48" :customOnload="customOnload" :ShowSty="mateImgSty" :check="false"
              fKey="value" v-model="mateData">
            </customUpload>
          </div>
          <el-color-picker :style="{ width: '100%' }" v-if="mateData.type === 5" v-model="mateData.value"
            show-alpha></el-color-picker>
          <el-date-picker :style="{ width: '100%' }" v-if="mateData.type === 6" value-format="yyyy-MM-dd HH:mm:ss"
            v-model="mateData.value" type="datetimerange" range-separator="至" start-placeholder="开始日期"
            end-placeholder="结束日期">
          </el-date-picker>
          <quill-editor id="ydg01" ref="text" v-if="mateData.type === 7" v-model="mateData.value"
            class="myQuillEditor wd-450" :height="220"></quill-editor>
        </el-form-item>
        <el-form-item label="属性说明">
          <el-input v-if="checkPermission('CustomPageUpdate')" type="textarea" :rows="3" v-model="mateData.explain"
            filterable clearable autocomplete="off" placeholder="请输入属性说明">
          </el-input>
          <span v-else>{{ mateData.explain }}</span>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="showMateData = false">取 消</el-button>
        <el-button type="primary" @click="MateDataOk">确 定</el-button>
      </div>
    </el-dialog>

    <el-dialog title="更多设置" :visible.sync="more_setting_show" width="30%">
      <el-form :model="currmore_setting">
        <el-form-item label="模块ID">
          <el-input class="input" placeholder="模块ID" :style="{ width: '50%' }"
            v-model="currmore_setting.moduleId"></el-input>
        </el-form-item>
        <el-form-item label="是否展示链接">
          <el-switch v-model="currmore_setting.showLink"></el-switch>
        </el-form-item>
        <el-form-item label="是否展示添加元素按钮">
          <el-switch v-model="currmore_setting.showAddEle"></el-switch>
        </el-form-item>
        <el-form-item label="是否展示删除元素按钮">
          <el-switch v-model="currmore_setting.showDelEle"></el-switch>
        </el-form-item>
        <el-form-item label="模块样图">
          <customUpload :Iconfontsize="48" :ShowSty="mateImgSty" :check="false" fKey="moduleImg"
            v-model="currmore_setting">
          </customUpload>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="more_setting_show = false">确 定</el-button>
      </div>
    </el-dialog>
  </customLayout>
</template>
<script>
import customLayout from "@/components/customLayout"
import { GetSysfunctionUrlByObj } from "@/api/mall-api";
import customUpload from "@/components/customUpload";
import QuillEditor from "@/components/QuillEditor";
import Sortable from "sortablejs";
import System from "mp.sys";
import { formatImgUrl } from "@/utils";
import vuedraggable from "vuedraggable";
import { mapGetters } from "vuex";
import { templateDetail, saveTemplateModule } from "@/api/custompage-api";

export default {
  components: {
    customUpload,
    System,
    QuillEditor,
    vuedraggable,
    customLayout
    // customDateTime
  },
  watch: {
    "mateData.en_name": function (newval, oldval) {
      if (!/^[a-z,A-Z]+[0-9 , a-z,A-Z]*$/.test(newval)) {
        this.mateData.en_name = newval.match(/[a-z,A-Z]+[0-9 , a-z,A-Z]*/)?.[0] || '';
      }
      if (this.mateDataIndex != null && !isNaN(this.mateDataIndex.metaIndex)) {
        for (let item of this.templateDetail.modules[this.mateDataIndex.moduleIndex].elementList) {
          item.metaDatas[this.mateDataIndex.metaIndex].en_name = this.mateData.en_name;
        }
      }
    },
    "mateData.explain": function (newval, oldval) {
      if (this.mateDataIndex != null && !isNaN(this.mateDataIndex.metaIndex)) {
        for (let item of this.templateDetail.modules[this.mateDataIndex.moduleIndex].elementList) {
          item.metaDatas[this.mateDataIndex.metaIndex].explain = this.mateData.explain;
        }
      }
    }
  },
  data() {
    return {
      CustomPageUpdate: false,
      pickerOptions: {
        shortcuts: [
          {
            text: "今天",
            onClick(picker) {
              picker.$emit("pick", new Date());
            }
          },
          {
            text: "昨天",
            onClick(picker) {
              const date = new Date();
              date.setTime(date.getTime() - 3600 * 1000 * 24);
              picker.$emit("pick", date);
            }
          },
          {
            text: "一周前",
            onClick(picker) {
              const date = new Date();
              date.setTime(date.getTime() - 3600 * 1000 * 24 * 7);
              picker.$emit("pick", date);
            }
          }
        ]
      },
      showlinkConfig: false,
      templateDetail: {
        templateImg: null,
        name:""
      },
      linkConfig: null,
      linkConfigIndex: {
        moduleIndex: 0,
        elementIndex: 0
      },
      mateDataIndex: null,
      mateData: {
        en_name: null,
        name: null,
        type: null,
        value: null,
        explain: null
      },
      showMateData: false,
      mateDataType: [
        {
          txt: "文本框",
          val: 1
        },
        {
          txt: "多行文本",
          val: 2
        },
        {
          txt: "时间",
          val: 3
        },
        {
          txt: "图片",
          val: 4
        },
        {
          txt: "颜色",
          val: 5
        },
        {
          txt: "时间区间",
          val: 6
        },
        {
          txt: "富文本框",
          val: 7
        }
      ],
      mateImgSty: { width: 400, height: 200 },
      more_setting_show: false,
      currmore_setting: {},
      moduleImg: ""
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    showImg() {
      let tempImg = null;
      if (this.templateDetail.defaultTemplateImg) {
        tempImg = "https://i1.mallcoo.cn/sp_mall/73r2u7d1-4e8b-403c-abe9-c86131e4ed0b.jpg";
      } else {
        tempImg = this.moduleImg || this.templateDetail.templateImg;
      }
      return tempImg;
    }
  },
  mounted() {
    this.CustomPageUpdate = this.checkPermission("CustomPageUpdate");
    if (!this.$route.query.id) {
      this.$router.go(-1);
    }
    templateDetail({ id: this.$route.query.id }).then(res => {
      for (let item of res.d.data.modules) {
        item.nameEdit = false;
      }
      this.templateDetail = res.d.data;
      this.$nextTick(() => {
        // this.rowDrop()
      });
    });
  },
  methods: {
    // rowDrop() {
    //   const tbodys = document.querySelectorAll('.el-table__body-wrapper tbody')
    //   tbodys.forEach((n, i) => {
    //     Sortable.create(n, {
    //       draggable: ".el-table__row",
    //       onEnd: ({newIndex, oldIndex,to,...r}) => {
    //         const realList = Array.from(to.children).map(n => JSON.parse(JSON.stringify(n.__vue__.row)))
    //         this.templateDetail.modules[i].elementList = realList
    //       },
    //     })
    //   })
    // },
    PermissionChange(elementList, row, index) {
      for (let i = 0; i < elementList.length; i++) {
        if (index == i) {
          continue;
        }
        for (let item of elementList[i].metaDatas) {
          console.info(item);
          if (item.en_name === row.en_name) {
            item.hasPermission = row.hasPermission;
          }
        }
      }
    },
    tableRowClassName: function (row, index) {
      if (row.row.hasPermission && !this.CustomPageUpdate) {
        return "hidden-row";
      }
      return "";
    },
    gettypeName(typeid) {
      let t = this.mateDataType.filter(x => {
        return x.val == typeid;
      });
      if (t.length == 1) {
        return t[0].txt;
      }
      return "";
    },
    formatImgUrl: formatImgUrl,
    addelement(module) {
      let metaDatas = [];
      if (module.elementList.length > 0) {
        metaDatas = JSON.parse(JSON.stringify(module.elementList[0].metaDatas));
        for (let item of metaDatas) {
          item.value = null;
        }
      }
      module.elementList.unshift({
        expand: [],
        linkConfig: {
          ID: null,
          MallID: null,
          CmsType: null,
          Url: null,
          OptionType: null,
          OptionTypeName: null,
          OptionLevel1: null,
          OptionLevel1Name: null,
          OptionLevel2: null,
          OptionLevel2Name: null,
          CategoryID: null,
          SubCategoryID: null,
          RefID: null,
          RefName: null,
          JsEvent: null,
          CategoryValue: null,
          Miniprogram: {
            AppID: null,
            Path: null,
            ExtraData: null
          }
        },
        metaDatas: metaDatas,
        name: null,
        weight: null
      });
    },
    editLink(moduleIndex, elementIndex) {
      this.linkConfigIndex.moduleIndex = moduleIndex;
      this.linkConfigIndex.elementIndex = elementIndex;
      this.linkConfig = this.templateDetail.modules[this.linkConfigIndex.moduleIndex].elementList[
        this.linkConfigIndex.elementIndex
      ].linkConfig;
      this.showlinkConfig = true;
    },
    linkConfigOk() {
      let config = this.$refs.editSys.getData();
      config.MallID = this.mallId;
      GetSysfunctionUrlByObj(config).then(res => {
        if (res.success) {
          config.Url = res.data.Url;
        } else {
          config.Url = "";
        }
        this.showlinkConfig = false;
        this.templateDetail.modules[this.linkConfigIndex.moduleIndex].elementList[
          this.linkConfigIndex.elementIndex
        ].linkConfig = { ...config };
      });
    },
    delElement(moduleIndex, elementIndex) {
      this.templateDetail.modules[moduleIndex].elementList.splice(elementIndex, 1);
    },
    addMeta(moduleIndex, elementIndex) {
      let en_name =
        this.templateDetail.modules[moduleIndex].moduleId +
        "ele" +
        this.templateDetail.modules[moduleIndex].elementList[elementIndex].metaDatas.length;
      this.mateData = {
        en_name: en_name,
        name: null,
        type: null,
        value: null
      };
      this.mateDataIndex = {
        moduleIndex: moduleIndex,
        elementIndex: elementIndex
      };
      this.showMateData = true;
    },
    editMeta(row, moduleIndex, elementIndex, metaIndex) {
      this.mateData = row;
      this.mateDataIndex = {
        moduleIndex: moduleIndex,
        elementIndex: elementIndex,
        metaIndex: metaIndex
      };
      if (this.mateData.type == 6 && this.mateData.value) {
        this.mateData.value = this.mateData.value.split("~");
      }
      this.showMateData = true;
    },
    delMeta(moduleIndex, elementIndex, metaIndex) {
      for (let item of this.templateDetail.modules[moduleIndex].elementList) {
        item.metaDatas.splice(metaIndex, 1);
      }
    },
    MateDataOk() {
      if (!this.mateData.value) {
        this.showMateData = false;
      }
      if (this.mateDataIndex != null) {
        for (let index in this.templateDetail.modules[this.mateDataIndex.moduleIndex].elementList[
          this.mateDataIndex.elementIndex
        ].metaDatas) {
          if (index != this.mateDataIndex.metaIndex) {
            let item = this.templateDetail.modules[this.mateDataIndex.moduleIndex].elementList[
              this.mateDataIndex.elementIndex
            ].metaDatas[index];
            if (item.en_name == this.mateData.en_name) {
              this.$message.warning(`已存在${item.en_name}属性,同一元素中属性英文名不可重复`);
              return;
            }
          }
        }
        if (isNaN(this.mateDataIndex.metaIndex)) {
          this.templateDetail.modules[this.mateDataIndex.moduleIndex].elementList[
            this.mateDataIndex.elementIndex
          ].metaDatas.push(this.mateData);
        }
        for (let index in this.templateDetail.modules[this.mateDataIndex.moduleIndex].elementList) {
          if (index != this.mateDataIndex.elementIndex && isNaN(this.mateDataIndex.metaIndex)) {
            this.templateDetail.modules[this.mateDataIndex.moduleIndex].elementList[
              index
            ].metaDatas.push({
              en_name: this.mateData.en_name,
              name: this.mateData.name,
              type: this.mateData.type,
              explain: this.mateData.explain
            });
          }
        }
      }
      this.showMateData = false;
    },
    mateDataTypeChange() {
      this.mateData.value = null;
    },
    Save() {
      if (this.validate()) {
        const { modules, ...rest } = this.templateDetail;
        const templateDetail = {
          ...rest,
          modules: modules.map(({ elementList, ...r }, i) => ({
            ...r,
            elementList: elementList.map((m, j) => ({
              ...m,
              weight: elementList.length - j
            })),
            index: i
          }))
        };
        saveTemplateModule(templateDetail).then(res => {
          if (res.d.bizCode == 1 && res.d.data) {
            this.$message.success("保存成功");
            setTimeout(() => {
              this.$router.go(-1);
            }, 500);
          } else {
            this.$message.warning(res.d.msg);
          }
        });
      }
    },
    validate() {
      for (let mo of this.templateDetail.modules) {
        if (!mo.name) {
          this.$message.error(`ID为${mo.moduleId}的模块名称为空`);
          return;
        }
        let eleIndex = 0;
        for (let ele of mo.elementList) {
          eleIndex += 1;
          if (!ele.name) {
            this.$message.error(`${mo.name}模块中第${eleIndex}个元素名称为空`);
            return;
          }
          for (let mate of ele.metaDatas) {
            let tempele = ele.metaDatas.filter(x => mate.en_name == x.en_name);
            if (tempele.length > 1) {
              this.$message.error(
                `${mo.name}模块中第${eleIndex + 1}个元素包含重复的英文属性名${mate.en_name}`
              );
            }
          }
        }
      }
      return true;
    },
    nameEditClick(m) {
      if (m.name) {
        m.nameEdit = false;
      } else {
        this.$message.error("请输入模块名称");
      }
    },
    customOnload(img, resolve) {
      if (img.width < this.mateImgSty.width) {
        this.mateImgSty.width = img.width;
      }
      if (img.height < this.mateImgSty.height) {
        this.mateImgSty.height = img.height;
      }
      resolve(true);
    },
    MateDataOpen() {
      this.mateImgSty = { width: 400, height: 200 };
    },
    MateDataclose() {
      if (this.mateData.type == 6) {
        this.mateData.value = this.mateData.value[0] + "~" + this.mateData.value[1];
      }
    },
    computeWeight(row, weight) {
      row.weight = weight;
      return row.weight;
    },
    spliceWeight(module, x, y) {
      module.elementList.splice(
        x - 1,
        1,
        ...module.elementList.splice(y - 1, 1, module.elementList[x - 1])
      );
    },
    more_setting(module) {
      this.currmore_setting = module;
      this.more_setting_show = true;
    },
    moduleout(e) {
      if (!this.showMateData) {
        this.moduleImg = "";
      }
    },
    moduleover(module) {
      if (this.moduleImg !== module.moduleImg) {
        this.moduleImg = module.moduleImg;
      }
    }
  }
};
</script>
<style lang="scss" scoped>
.templateImgdiv {
  overflow-y: scroll;
  height: 720px;
}

.content {
  .templateImg {
    margin: 20px;
    width: 88%;
  }

  .moduleContent {
    height: 720px;
    overflow-y: scroll;
    margin: 20px;

    .module {
      margin-top: 16px;

      .module-head {
        margin: 6px;
      }

      .module-head-col {
        display: flex;
      }

      .addMateLink {
        margin-bottom: 8px;
      }

      .module-name {
        font-size: 18px;
      }

      .el-divider--horizontal {
        margin-top: 3px;
        margin-bottom: 3px;
      }

      .more_setting {
        position: absolute;
        top: 6px;
      }

      .module-content {
        .module-meta {
          .hidden-row {
            display: none;
          }
        }
      }
    }
  }
}

.module-head-col {
  display: flex;
  align-items: center;
  height: 32px;

  .input,
  .module-name {
    min-width: 200px;
    margin-left: 10px;
  }
}
</style>
<style>
.module-meta .hidden-row {
  display: none;
}

.table {
  border-bottom: 1px solid #dcdfe6;
}

.table-item {
  border-top: 1px solid #dcdfe6;
}

.table-col {
  display: flex;
  min-height: 50px;
  align-items: center;
  text-align: left;
  padding-left: 20px;
}

.table-header .table-col {
  justify-content: unset;
}

.table-row {
  display: flex;
  height: 50px;
  align-items: center;
  border-left: 1px solid #dcdfe6;
  border-right: 1px solid #dcdfe6;
}

.table-extend {
  border-top: 1px solid #dcdfe6;
  /* border-bottom: 1px solid #dcdfe6; */
  border-left: 1px solid #dcdfe6;
  border-right: 1px solid #dcdfe6;
  padding: 20px;
}

.table-header {
  background: #f5f7fa;
  border-top: 1px solid #dcdfe6;
}

.el-icon-arrow-right {
  transition: all 0.3s ease;
  margin: auto;
}

.down {
  transform: rotate(90deg);
}
</style>
