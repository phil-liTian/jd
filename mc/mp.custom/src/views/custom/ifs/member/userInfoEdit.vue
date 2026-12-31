<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box" v-loading="loading">
          <el-form ref="formData" :model="formData" label-width="180px" v-if="!loading">
            <span style="color: #666666; font-size: 20px">用户信息</span>
            <el-divider></el-divider>
            <el-form-item label="用户ID：" prop="UserId" class="wd-600">
              {{ formData.UserId }}
            </el-form-item>
            <el-form-item label="手机：" prop="Mobile" class="wd-600">
              {{ formData.Mobile }}
            </el-form-item>
            <el-form-item label="用户昵称：" prop="NickName" class="wd-600">
              {{ formData.NickName }}
            </el-form-item>
            <el-form-item label="微信OpenID：" prop="OpenID" class="wd-600">
              {{ formData.OpenID }}
            </el-form-item>
            <el-form-item label="头像：" prop="Avatar" class="wd-600">
              <img :src="formatImgUrl(formData.Avatar)" width="60" />
            </el-form-item>
            <template v-for="(item, index) in mallcardfieldssettinglist">
              <template v-if="item.Type != 11">
                <template v-if="item.Type == 16">
                  <el-form-item :prop="item.Name">
                    <template #label>
                      <span style="color: #e02222" v-if="item.IsMust">*</span>{{ item.Desc }}：
                    </template>
                    <el-input
                      :placeholder="item.Placeholder"
                      v-model="formData.Credentials"
                      class="input-with-select wd-600"
                    >
                      <el-select
                        v-model="formData.CredentialsType"
                        slot="prepend"
                        placeholder="请选择"
                        style="width: 200px;"
                      >
                        <el-option label="请选择" :value="0"></el-option>
                        <el-option
                          v-for="optionItem in item.SelectOptions"
                          :key="optionItem.Key"
                          :label="optionItem.Value"
                          :value="optionItem.Key"
                        >
                        </el-option>
                      </el-select>
                    </el-input>
                  </el-form-item>
                </template>
                <template
                  v-if="item.Type == 0 || item.Type == 1 || item.Type == 13 || item.Type == 2"
                >
                  <el-form-item :prop="item.Name">
                    <template #label>
                      <span style="color: #e02222" v-if="item.IsMust">*</span>{{ item.Desc }}：
                    </template>
                    <el-input
                      :placeholder="item.PlaceHolder"
                      v-model="formData[item.Name]"
                      clearable
                      v-if="item.Type == 2"
                      type="textarea"
                      class="wd-600"
                    >
                    </el-input>
                    <el-input
                      :placeholder="item.PlaceHolder"
                      v-model="formData[item.Name]"
                      clearable
                      v-else
                      class="wd-600"
                    >
                    </el-input>
                  </el-form-item>
                </template>
                <template v-if="item.Type == 7 || item.Type == 4">
                  <el-form-item :prop="item.Name">
                    <template #label>
                      <span style="color: #e02222" v-if="item.IsMust">*</span>{{ item.Desc }}：
                    </template>
                    <el-select v-model="formData[item.Name]" placeholder="请选择" class="wd-600">
                      <el-option label="请选择" :value="null"></el-option>
                      <el-option
                        v-for="item in item.SelectOptions"
                        :key="item.Key"
                        :label="item.Value"
                        :value="item.Key"
                      >
                      </el-option>
                    </el-select>
                  </el-form-item>
                </template>
                <template v-if="item.Type == 6">
                  <el-form-item :prop="item.Name">
                    <template #label>
                      <span style="color: #e02222" v-if="item.IsMust">*</span>{{ item.Desc }}：
                    </template>
                    <el-date-picker
                      v-model="formData[item.Name]"
                      type="date"
                      placeholder="选择日期"
                      class="wd-600"
                      format="yyyy-MM-dd"
                      value-format="yyyy-MM-dd"
                    >
                    </el-date-picker>
                  </el-form-item>
                </template>
                <template v-if="item.Type == 9">
                  <el-form-item :prop="item.Name">
                    <template #label>
                      <span style="color: #e02222" v-if="item.IsMust">*</span>{{ item.Desc }}：
                    </template>
                    <el-input-number
                      v-model="formData[item.Name]"
                      label="item.PlaceHolder"
                      clearable
                    ></el-input-number>
                  </el-form-item>
                </template>
                <template v-if="item.Type == 5 || item.Type == 14">
                  <el-form-item :prop="item.Name">
                    <template #label>
                      <span style="color: #e02222" v-if="item.IsMust">*</span>{{ item.Desc }}：
                    </template>
                    <el-checkbox-group v-model="formData[item.Name]" class="wd-600">
                      <el-checkbox
                        v-for="optionItem in item.SelectOptions"
                        :key="optionItem.Key"
                        :label="optionItem.Key"
                        :value="optionItem.Key"
                        >{{ optionItem.Value }}</el-checkbox
                      >
                    </el-checkbox-group>
                  </el-form-item>
                </template>
                <template v-if="item.Type == 12">
                  <el-form-item prop="ProvincialAreas_Obj">
                    <template #label>
                      <span style="color: #e02222" v-if="item.IsMust">*</span>{{ item.Desc }}：
                    </template>
                    <el-select
                      v-model="formData.ProvincialAreas_Obj.ProvinceID"
                      placeholder="请选择"
                      @change="getRegion($event, 1)"
                    >
                      <el-option
                        v-for="optionItem in provinceList"
                        :key="optionItem.ID"
                        :label="optionItem.Name"
                        :value="optionItem.ID"
                      >
                      </el-option>
                    </el-select>
                    <el-select
                      v-model="formData.ProvincialAreas_Obj.CityID"
                      placeholder="请选择"
                      @change="getRegion($event, 2)"
                    >
                      <el-option
                        v-for="optionItem in cityList"
                        :key="optionItem.ID"
                        :label="optionItem.Name"
                        :value="optionItem.ID"
                      >
                      </el-option>
                    </el-select>
                    <el-select
                      v-model="formData.ProvincialAreas_Obj.DistrictsID"
                      placeholder="请选择"
                      @change="getRegion($event, 3)"
                    >
                      <el-option
                        v-for="optionItem in districtsList"
                        :key="optionItem.ID"
                        :label="optionItem.Name"
                        :value="optionItem.ID"
                      >
                      </el-option>
                    </el-select>
                  </el-form-item>
                </template>
                <template v-if="item.Type == 10">
                  <el-form-item :prop="item.Name">
                    <template #label>
                      <span style="color: #e02222" v-if="item.IsMust">*</span>{{ item.Desc }}：
                    </template>
                    <custom-upload
                      :height="140"
                      :width="300"
                      :fKey="item.Name"
                      v-model="formData"
                    ></custom-upload>
                  </el-form-item>
                </template>
                <template v-if="item.Type == 15">
                  <el-form-item :prop="item.Name + '_Obj'">
                    <template #label>
                      <span style="color: #e02222" v-if="item.IsMust">*</span>{{ item.Desc }}：
                    </template>
                    <el-select
                      v-model="formData[item.Name + '_Obj'].ProvinceID"
                      placeholder="请选择"
                      @change="getOptions(item.SelectOptions, $event, 1, item.Name)"
                    >
                      <el-option
                        v-for="optionItem in item.SelectOptions[0]"
                        :key="optionItem.code"
                        :label="optionItem.name"
                        :value="optionItem.code"
                      >
                      </el-option>
                    </el-select>
                    <el-select
                      v-model="formData[item.Name + '_Obj'].CityID"
                      placeholder="请选择"
                      @change="getOptions(item.SelectOptions, $event, 2, item.Name)"
                    >
                      <el-option
                        v-for="optionItem in item.SelectOptions[1]"
                        :key="optionItem.code"
                        :label="optionItem.name"
                        :value="optionItem.code"
                      >
                      </el-option>
                    </el-select>
                    <el-select
                      v-model="formData[item.Name + '_Obj'].DistrictsID"
                      placeholder="请选择"
                      @change="getOptions(item.SelectOptions, $event, 3, item.Name)"
                    >
                      <el-option
                        v-for="optionItem in item.SelectOptions[2]"
                        :key="optionItem.code"
                        :label="optionItem.name"
                        :value="optionItem.code"
                      >
                      </el-option>
                    </el-select>
                  </el-form-item>
                </template>
              </template>
            </template>
            <el-form-item label="标签：" prop="MemberTagIDList">
              <el-select
                v-model="formData.MemberTagIDList"
                multiple
                placeholder="请选择"
                class="wd-500"
              >
                <el-option
                  v-for="item in tagList"
                  :key="item.ID"
                  :label="item.TagName"
                  :value="item.ID"
                >
                </el-option>
              </el-select>
              <el-button type="primary" style="margin-left: 20px;">管理标签</el-button>
            </el-form-item>
            <span style="color: #666666; font-size: 20px">其他信息</span>
            <el-divider></el-divider>
            <template v-for="(item, index) in noMallcardfieldssettinglist">
              <template v-if="item.Type != 11">
                <template v-if="item.Type == 16">
                  <el-form-item :prop="item.Name">
                    <template #label>
                      <span style="color: #e02222" v-if="item.IsMust">*</span>{{ item.Desc }}：
                    </template>
                    <el-input
                      :placeholder="item.Placeholder"
                      v-model="formData.Credentials"
                      class="input-with-select wd-600"
                    >
                      <el-select
                        v-model="formData.CredentialsType"
                        slot="prepend"
                        placeholder="请选择"
                        style="width: 200px;"
                      >
                        <el-option label="请选择" :value="0"></el-option>
                        <el-option
                          v-for="optionItem in item.SelectOptions"
                          :key="optionItem.Key"
                          :label="optionItem.Value"
                          :value="optionItem.Key"
                        >
                        </el-option>
                      </el-select>
                    </el-input>
                  </el-form-item>
                </template>
                <template
                  v-if="item.Type == 0 || item.Type == 1 || item.Type == 13 || item.Type == 2"
                >
                  <el-form-item :prop="item.Name">
                    <template #label>
                      <span style="color: #e02222" v-if="item.IsMust">*</span>{{ item.Desc }}：
                    </template>
                    <el-input
                      :placeholder="item.PlaceHolder"
                      v-model="formData[item.Name]"
                      clearable
                      v-if="item.Type == 2"
                      type="textarea"
                      class="wd-600"
                    >
                    </el-input>
                    <el-input
                      :placeholder="item.PlaceHolder"
                      v-model="formData[item.Name]"
                      clearable
                      v-else
                      class="wd-600"
                    >
                    </el-input>
                  </el-form-item>
                </template>
                <template v-if="item.Type == 7 || item.Type == 4">
                  <el-form-item :prop="item.Name">
                    <template #label>
                      <span style="color: #e02222" v-if="item.IsMust">*</span>{{ item.Desc }}：
                    </template>
                    <el-select v-model="formData[item.Name]" placeholder="请选择" class="wd-600">
                      <el-option label="请选择" :value="null"></el-option>
                      <el-option
                        v-for="item in item.SelectOptions"
                        :key="item.Key"
                        :label="item.Value"
                        :value="item.Key"
                      >
                      </el-option>
                    </el-select>
                  </el-form-item>
                </template>
                <template v-if="item.Type == 6">
                  <el-form-item :prop="item.Name">
                    <template #label>
                      <span style="color: #e02222" v-if="item.IsMust">*</span>{{ item.Desc }}：
                    </template>
                    <el-date-picker
                      v-model="formData[item.Name]"
                      type="date"
                      placeholder="选择日期"
                      class="wd-600"
                      format="yyyy-MM-dd"
                      value-format="yyyy-MM-dd"
                    >
                    </el-date-picker>
                  </el-form-item>
                </template>
                <template v-if="item.Type == 9">
                  <el-form-item :prop="item.Name">
                    <template #label>
                      <span style="color: #e02222" v-if="item.IsMust">*</span>{{ item.Desc }}：
                    </template>
                    <el-input-number
                      v-model="formData[item.Name]"
                      label="item.PlaceHolder"
                      clearable
                    ></el-input-number>
                  </el-form-item>
                </template>
                <template v-if="item.Type == 5 || item.Type == 14">
                  <el-form-item :prop="item.Name">
                    <template #label>
                      <span style="color: #e02222" v-if="item.IsMust">*</span>{{ item.Desc }}：
                    </template>
                    <el-checkbox-group v-model="formData[item.Name]" class="wd-600">
                      <el-checkbox
                        v-for="optionItem in item.SelectOptions"
                        :key="optionItem.Key"
                        :label="optionItem.Key"
                        :value="optionItem.Key"
                        >{{ optionItem.Value }}</el-checkbox
                      >
                    </el-checkbox-group>
                  </el-form-item>
                </template>
                <template v-if="item.Type == 12">
                  <el-form-item prop="ProvincialAreas_Obj">
                    <template #label>
                      <span style="color: #e02222" v-if="item.IsMust">*</span>{{ item.Desc }}：
                    </template>
                    <el-select
                      v-model="formData.ProvincialAreas_Obj.ProvinceID"
                      placeholder="请选择"
                      @change="getRegion($event, 1)"
                    >
                      <el-option
                        v-for="optionItem in provinceList"
                        :key="optionItem.ID"
                        :label="optionItem.Name"
                        :value="optionItem.ID"
                      >
                      </el-option>
                    </el-select>
                    <el-select
                      v-model="formData.ProvincialAreas_Obj.CityID"
                      placeholder="请选择"
                      @change="getRegion($event, 2)"
                    >
                      <el-option
                        v-for="optionItem in cityList"
                        :key="optionItem.ID"
                        :label="optionItem.Name"
                        :value="optionItem.ID"
                      >
                      </el-option>
                    </el-select>
                    <el-select
                      v-model="formData.ProvincialAreas_Obj.DistrictsID"
                      placeholder="请选择"
                      @change="getRegion($event, 2)"
                    >
                      <el-option
                        v-for="optionItem in districtsList"
                        :key="optionItem.ID"
                        :label="optionItem.Name"
                        :value="optionItem.ID"
                      >
                      </el-option>
                    </el-select>
                  </el-form-item>
                </template>
                <template v-if="item.Type == 10">
                  <el-form-item :prop="item.Name">
                    <template #label>
                      <span style="color: #e02222" v-if="item.IsMust">*</span>{{ item.Desc }}：
                    </template>
                    <custom-upload
                      :height="140"
                      :width="300"
                      :fKey="item.Name"
                      v-model="formData"
                    ></custom-upload>
                  </el-form-item>
                </template>
                <template v-if="item.Type == 15">
                  <el-form-item :prop="item.Name + '_Obj'">
                    <template #label>
                      <span style="color: #e02222" v-if="item.IsMust">*</span>{{ item.Desc }}：
                    </template>
                    <el-select
                      v-model="formData[item.Name + '_Obj'].ProvinceID"
                      placeholder="请选择"
                      @change="getOptions(item.SelectOptions, $event, 1, item.Name)"
                    >
                      <el-option
                        v-for="optionItem in item.SelectOptions[0]"
                        :key="optionItem.code"
                        :label="optionItem.name"
                        :value="optionItem.code"
                      >
                      </el-option>
                    </el-select>
                    <el-select
                      v-model="formData[item.Name + '_Obj'].CityID"
                      placeholder="请选择"
                      @change="getOptions(item.SelectOptions, $event, 2, item.Name)"
                    >
                      <el-option
                        v-for="optionItem in item.SelectOptions[1]"
                        :key="optionItem.code"
                        :label="optionItem.name"
                        :value="optionItem.code"
                      >
                      </el-option>
                    </el-select>
                    <el-select
                      v-model="formData[item.Name + '_Obj'].DistrictsID"
                      placeholder="请选择"
                      @change="getOptions(item.SelectOptions, $event, 3, item.Name)"
                    >
                      <el-option
                        v-for="optionItem in item.SelectOptions[2]"
                        :key="optionItem.code"
                        :label="optionItem.name"
                        :value="optionItem.code"
                      >
                      </el-option>
                    </el-select>
                  </el-form-item>
                </template>
              </template>
            </template>
            <el-form-item>
              <el-button type="primary" @click="submitForm">保存</el-button>
              <el-button @click="resetForm">重置</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import customUpload from "@/components/customUpload3";
import { mapGetters } from "vuex";

import { getMallCardSetting, getRegionListByParentID, getMemberTagList } from "@/api/common";
import { getUser, updateUser } from "@/api/ifs-api";

export default {
  components: {
    customUpload
  },
  data() {
    return {
      loading: true,
      formData: null,
      mallcardfieldssettinglist: [],
      fieldssettinglist: [
        {
          _id: "NumberLong(1)",
          Field: "NULL",
          Name: "UserName",
          OpenMallCardField: 0,
          Desc: "姓名",
          Type: 1,
          Icon: "sp_mall/af/f0/60/52-cf7e-45e7-bddf-94828d7777c5.png",
          PlaceHolder: "请输入姓名",
          MinLength: 2,
          MaxLength: 10,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 1,
          IsPre: true
        },
        {
          _id: "NumberLong(2)",
          Field: "NULL",
          Name: "Gender",
          OpenMallCardField: 2,
          Desc: "性别",
          Type: 7,
          Icon: "sp_mall/f5/bf/11/d8-4a8d-41f9-a3b7-16255b66453d.png",
          PlaceHolder: "请输入性别",
          MinLength: 0,
          MaxLength: 0,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 2,
          IsPre: true,
          SelectOptions: [
            {
              Key: 1,
              Value: "男"
            },
            {
              Key: 2,
              Value: "女"
            }
          ]
        },
        {
          _id: "NumberLong(3)",
          Field: "NULL",
          Name: "Age",
          OpenMallCardField: 8,
          Desc: "年龄",
          Type: 9,
          Icon: "sp_mall/32/f5/b4/bb-2aff-4deb-b604-306cfd2248e7.png",
          PlaceHolder: "请输入年龄",
          MinLength: 1,
          MaxLength: 2,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 3,
          IsPre: true
        },
        {
          _id: "NumberLong(4)",
          Field: "NULL",
          Name: "Birthday",
          OpenMallCardField: 4,
          Desc: "出生日期",
          Type: 6,
          Icon: "sp_mall/46/59/34/be-bce7-403a-bb21-fecdb5c1d0dd.png",
          PlaceHolder: "请选择出生日期",
          MinLength: 0,
          MaxLength: 0,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 4,
          IsPre: true
        },
        {
          _id: "NumberLong(5)",
          Field: "NULL",
          Name: "IDNum",
          OpenMallCardField: 3,
          Desc: "身份证",
          Type: 1,
          Icon: "sp_mall/28/6c/ac/83-8234-42ee-9ffb-07f64a532bee.png",
          PlaceHolder: "请输入身份证号",
          MinLength: 8,
          MaxLength: 18,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 5,
          IsPre: true
        },
        {
          _id: "NumberLong(6)",
          Field: "NULL",
          Name: "Email",
          OpenMallCardField: 9,
          Desc: "邮箱",
          Type: 1,
          Icon: "sp_mall/d4/a3/1f/d4-5ca2-486f-99fd-7f1659c9bb45.png",
          PlaceHolder: "请输入邮箱",
          MinLength: 2,
          MaxLength: 40,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 6,
          IsPre: true
        },
        {
          _id: "NumberLong(7)",
          Field: "NULL",
          Name: "Education",
          OpenMallCardField: 10,
          Desc: "学历",
          Type: 7,
          Icon: "sp_mall/56/01/d4/de-95f8-4a56-ab70-a755b7123489.png",
          PlaceHolder: "请选择学历",
          MinLength: 0,
          MaxLength: 0,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 7,
          IsPre: true,
          SelectOptions: [
            {
              Key: 0,
              Value: "初中"
            },
            {
              Key: 1,
              Value: "高中"
            },
            {
              Key: 3,
              Value: "专科"
            },
            {
              Key: 2,
              Value: "本科"
            },
            {
              Key: 4,
              Value: "研究生"
            },
            {
              Key: 5,
              Value: "博士"
            },
            {
              Key: 6,
              Value: "保密"
            }
          ]
        },
        {
          _id: "NumberLong(8)",
          Field: "NULL",
          Name: "Marital",
          OpenMallCardField: 11,
          Desc: "婚姻状况",
          Type: 7,
          Icon: "sp_mall/ad/23/93/e1-05aa-4c2c-b4f7-5f11e69dd168.png",
          PlaceHolder: "请选择婚姻状况",
          MinLength: 0,
          MaxLength: 0,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 8,
          IsPre: true,
          SelectOptions: [
            {
              Key: 0,
              Value: "未婚"
            },
            {
              Key: 1,
              Value: "已婚"
            },
            {
              Key: 2,
              Value: "保密"
            }
          ]
        },
        {
          _id: "NumberLong(9)",
          Field: "NULL",
          Name: "HasChildren",
          OpenMallCardField: 12,
          Desc: "是否有子女",
          Type: 7,
          Icon: "sp_mall/0c/25/f9/2f-47e4-436d-9bb5-d2f49d176a39.png",
          PlaceHolder: "请选择子女信息",
          MinLength: 0,
          MaxLength: 0,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 9,
          IsPre: true,
          SelectOptions: [
            {
              Key: 1,
              Value: "有子女"
            },
            {
              Key: 0,
              Value: "无子女"
            },
            {
              Key: 2,
              Value: "保密"
            }
          ]
        },
        {
          _id: "NumberLong(10)",
          Field: "NULL",
          Name: "ChildrenCount",
          OpenMallCardField: 13,
          Desc: "子女个数",
          Type: 9,
          Icon: "sp_mall/5f/17/99/83-7127-462b-a0e7-c00c6d068310.png",
          PlaceHolder: "请输入子女个数",
          MinLength: 1,
          MaxLength: 2,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 10,
          IsPre: true
        },
        {
          _id: "NumberLong(11)",
          Field: "NULL",
          Name: "ProvincialAreas",
          OpenMallCardField: 14,
          Desc: "省市区",
          Type: 12,
          Icon: "sp_mall/87/12/5a/d5-9bab-4c62-8631-e6d0415a47af.png",
          PlaceHolder: "请选择省份/城市/区",
          MinLength: 0,
          MaxLength: 0,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 11,
          IsPre: true
        },
        {
          _id: "NumberLong(12)",
          Field: "NULL",
          Name: "Address",
          OpenMallCardField: 5,
          Desc: "详细地址",
          Type: 1,
          Icon: "sp_mall/b5/7e/b0/d7-1bbd-4a83-97c2-386ff7adf1b7.png",
          PlaceHolder: "请输入详细地址",
          MinLength: 2,
          MaxLength: 60,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 12,
          IsPre: true
        },
        {
          _id: "NumberLong(13)",
          Field: "NULL",
          Name: "Business",
          OpenMallCardField: 6,
          Desc: "职业",
          Type: 1,
          Icon: "sp_mall/1d/20/cb/c4-703f-4bcc-b944-544992a7c2c3.png",
          PlaceHolder: "请输入职业信息",
          MinLength: 2,
          MaxLength: 10,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 13,
          IsPre: true
        },
        {
          _id: "NumberLong(14)",
          Field: "NULL",
          Name: "Income",
          OpenMallCardField: 15,
          Desc: "收入",
          Type: 7,
          Icon: "sp_mall/e7/58/59/a6-b034-40d1-96fc-87a8b26c90db.png",
          PlaceHolder: "请选择收入范围",
          MinLength: 0,
          MaxLength: 0,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 14,
          IsPre: true,
          SelectOptions: [
            {
              Key: 0,
              Value: "3000以下"
            },
            {
              Key: 1,
              Value: "3000-5000"
            },
            {
              Key: 2,
              Value: "5000-8000"
            },
            {
              Key: 3,
              Value: "8000-15000"
            },
            {
              Key: 4,
              Value: "15000-25000"
            },
            {
              Key: 5,
              Value: "25000以上"
            },
            {
              Key: 6,
              Value: "保密"
            }
          ]
        },
        {
          _id: "NumberLong(15)",
          Field: "NULL",
          Name: "Conveyance",
          OpenMallCardField: 16,
          Desc: "交通工具",
          Type: 7,
          Icon: "sp_mall/f2/0e/50/ef-7155-4357-b928-6aca97592b0f.png",
          PlaceHolder: "请选择常用交通方式",
          MinLength: 0,
          MaxLength: 0,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 15,
          IsPre: true,
          SelectOptions: [
            {
              Key: 0,
              Value: "地铁"
            },
            {
              Key: 1,
              Value: "公交"
            },
            {
              Key: 2,
              Value: "自驾"
            },
            {
              Key: 3,
              Value: "骑行"
            },
            {
              Key: 4,
              Value: "步行"
            }
          ]
        },
        {
          _id: "NumberLong(16)",
          Field: "NULL",
          Name: "Wechat",
          OpenMallCardField: 17,
          Desc: "微信号",
          Type: 1,
          Icon: "sp_mall/d6/9d/76/8e-67bd-4d5e-b7ab-bfdceaf89fb9.png",
          PlaceHolder: "请输入微信号",
          MinLength: 2,
          MaxLength: 20,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 16,
          IsPre: true
        },
        {
          _id: "NumberLong(17)",
          Field: "NULL",
          Name: "Reference",
          OpenMallCardField: 18,
          Desc: "推荐人",
          Type: 1,
          Icon: "sp_mall/73/72/cf/e4-5f72-49b3-8a3c-d2828a33625a.png",
          PlaceHolder: "请输入推荐人信息",
          MinLength: 1,
          MaxLength: 10,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 17,
          IsPre: true
        },
        {
          _id: "NumberLong(18)",
          Field: "NULL",
          Name: "InviteCode",
          OpenMallCardField: 19,
          Desc: "邀请码",
          Type: 1,
          Icon: "sp_mall/7b/4a/35/9c-6719-4dfd-9864-d555c5133a5e.png",
          PlaceHolder: "请输入邀请码",
          MinLength: 1,
          MaxLength: 20,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 18,
          IsPre: true
        },
        {
          _id: "NumberLong(19)",
          Field: "NULL",
          Name: "Hobby",
          OpenMallCardField: 20,
          Desc: "业余爱好",
          Type: 5,
          Icon: "sp_mall/2f/a8/0a/2b-72ef-46d0-8716-7656f1878daf.png",
          PlaceHolder: "请选择业余爱好",
          MinLength: 0,
          MaxLength: 0,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 19,
          IsPre: true,
          SelectOptions: [
            {
              Key: 0,
              Value: "运动健身"
            },
            {
              Key: 1,
              Value: "手工diy"
            },
            {
              Key: 2,
              Value: "看电影"
            },
            {
              Key: 3,
              Value: "吃美食"
            },
            {
              Key: 4,
              Value: "美容护肤"
            },
            {
              Key: 5,
              Value: "逛街购物"
            },
            {
              Key: 6,
              Value: "摄影"
            },
            {
              Key: 7,
              Value: "旅行"
            }
          ]
        },
        {
          _id: "NumberLong(20)",
          Field: "NULL",
          Name: "ThirdCardNo",
          OpenMallCardField: 21,
          Desc: "第三方卡号",
          Type: 1,
          Icon: "sp_mall/9d/ad/d9/13-c94b-4718-bdde-87ba8b42bb46.png",
          PlaceHolder: "请输入第三方卡号",
          MinLength: 2,
          MaxLength: 40,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 20,
          IsPre: true
        },
        {
          _id: "NumberLong(21)",
          Field: "NULL",
          Name: "IsPostal",
          OpenMallCardField: 22,
          Desc: "是否接受邮递",
          Type: 7,
          Icon: "sp_mall/cc/65/74/d2-0c71-46b1-b242-9be6bedb191f.png",
          PlaceHolder: "是否接受邮递",
          MinLength: 0,
          MaxLength: 0,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 21,
          IsPre: true,
          SelectOptions: [
            {
              Key: true,
              Value: "是"
            },
            {
              Key: false,
              Value: "否"
            }
          ]
        },
        {
          _id: "NumberLong(22)",
          Field: "NULL",
          Name: "FocusInfo",
          OpenMallCardField: 23,
          Desc: "关注信息",
          Type: 5,
          Icon: "sp_mall/80/37/d7/43-251c-48de-b5f9-ce021fb5ee1b.png",
          PlaceHolder: "请选择关注的信息类型",
          MinLength: 0,
          MaxLength: 0,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 22,
          IsPre: true,
          SelectOptions: [
            {
              Key: 0,
              Value: "衣服"
            },
            {
              Key: 1,
              Value: "箱包鞋履"
            },
            {
              Key: 2,
              Value: "化妆护肤"
            },
            {
              Key: 3,
              Value: "珠宝首饰"
            },
            {
              Key: 4,
              Value: "数码产品"
            },
            {
              Key: 5,
              Value: "家居个护"
            },
            {
              Key: 6,
              Value: "美食"
            },
            {
              Key: 7,
              Value: "配饰"
            },
            {
              Key: 8,
              Value: "母婴"
            },
            {
              Key: 9,
              Value: "亲子"
            }
          ]
        },
        {
          _id: "NumberLong(23)",
          Field: "NULL",
          Name: "AcceptInfoType",
          OpenMallCardField: 24,
          Desc: "接收信息方式",
          Type: 5,
          Icon: "sp_mall/d4/89/a7/91-f747-4621-98d8-c61254ab3ee9.png",
          PlaceHolder: "请选择接收信息的方式",
          MinLength: 0,
          MaxLength: 0,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 23,
          IsPre: true,
          SelectOptions: [
            {
              Key: 0,
              Value: "邮件"
            },
            {
              Key: 1,
              Value: "邮递"
            },
            {
              Key: 2,
              Value: "短信"
            },
            {
              Key: 3,
              Value: "微信"
            }
          ]
        },
        {
          _id: "NumberLong(24)",
          Field: "NULL",
          Name: "ShoppingInterest",
          OpenMallCardField: 25,
          Desc: "购物喜好",
          Type: 5,
          Icon: "sp_mall/9f/54/2b/e1-e1e2-4a46-9cd2-493f7a1025ac.png",
          PlaceHolder: "请选择购物喜好",
          MinLength: 0,
          MaxLength: 0,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 24,
          IsPre: true,
          SelectOptions: [
            {
              Key: 0,
              Value: "衣服"
            },
            {
              Key: 1,
              Value: "箱包鞋履"
            },
            {
              Key: 2,
              Value: "化妆护肤"
            },
            {
              Key: 3,
              Value: "珠宝首饰"
            },
            {
              Key: 4,
              Value: "数码产品"
            },
            {
              Key: 5,
              Value: "家居个护"
            },
            {
              Key: 6,
              Value: "家居个护"
            },
            {
              Key: 7,
              Value: "配饰"
            },
            {
              Key: 8,
              Value: "母婴"
            },
            {
              Key: 9,
              Value: "亲子"
            }
          ]
        },
        {
          _id: "NumberLong(25)",
          Field: "NULL",
          Name: "ActiveInterest",
          OpenMallCardField: 26,
          Desc: "活动喜好",
          Type: 5,
          Icon: "sp_mall/cc/ef/5e/d0-57c1-4aa1-b802-e003866613d7.png",
          PlaceHolder: "请选择活动喜好",
          MinLength: 0,
          MaxLength: 0,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 25,
          IsPre: true,
          SelectOptions: [
            {
              Key: 0,
              Value: "美容养生"
            },
            {
              Key: 1,
              Value: "K歌"
            },
            {
              Key: 2,
              Value: "聚餐"
            },
            {
              Key: 3,
              Value: "看电影"
            }
          ]
        },
        {
          _id: "NumberLong(26)",
          Field: "NULL",
          Name: "CarNO",
          OpenMallCardField: 27,
          Desc: "车牌号",
          Type: 13,
          Icon: "sp_mall/c6/59/02/c0-1023-4262-90aa-18db0bdc8f52.png",
          PlaceHolder: "请输入车牌号",
          MinLength: 7,
          MaxLength: 8,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 26,
          IsPre: true
        },
        {
          _id: "NumberLong(27)",
          Field: "NULL",
          Name: "Remark1",
          OpenMallCardField: 28,
          Desc: "备注1",
          Type: 1,
          Icon: "sp_mall/50/59/5d/66-2e26-4648-a4c6-9960a7b24f52.png",
          PlaceHolder: "请输入备注1",
          MinLength: 1,
          MaxLength: 20,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 31,
          IsPre: false
        },
        {
          _id: "NumberLong(28)",
          Field: "NULL",
          Name: "Remark2",
          OpenMallCardField: 29,
          Desc: "备注2",
          Type: 1,
          Icon: "sp_mall/50/59/5d/66-2e26-4648-a4c6-9960a7b24f52.png",
          PlaceHolder: "请输入备注2",
          MinLength: 1,
          MaxLength: 20,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 32,
          IsPre: false
        },
        {
          _id: "NumberLong(29)",
          Field: "NULL",
          Name: "Remark3",
          OpenMallCardField: 30,
          Desc: "备注3",
          Type: 1,
          Icon: "sp_mall/50/59/5d/66-2e26-4648-a4c6-9960a7b24f52.png",
          PlaceHolder: "请输入备注3",
          MinLength: 1,
          MaxLength: 20,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 33,
          IsPre: false
        },
        {
          _id: "NumberLong(30)",
          Field: "NULL",
          Name: "Remark4",
          OpenMallCardField: 31,
          Desc: "备注4",
          Type: 0,
          Icon: "sp_mall/50/59/5d/66-2e26-4648-a4c6-9960a7b24f52.png",
          PlaceHolder: "请输入备注4",
          MinLength: 1,
          MaxLength: 20,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 34,
          IsPre: false,
          Options: "NULL"
        },
        {
          _id: "NumberLong(31)",
          Field: "NULL",
          Name: "Remark5",
          OpenMallCardField: 32,
          Desc: "备注5",
          Type: 0,
          Icon: "sp_mall/50/59/5d/66-2e26-4648-a4c6-9960a7b24f52.png",
          PlaceHolder: "请输入备注5",
          MinLength: 1,
          MaxLength: 20,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 35,
          IsPre: false,
          Options: "NULL"
        },
        {
          _id: "NumberLong(32)",
          Field: "NULL",
          Name: "Remark6",
          OpenMallCardField: 33,
          Desc: "备注6",
          Type: 0,
          Icon: "sp_mall/50/59/5d/66-2e26-4648-a4c6-9960a7b24f52.png",
          PlaceHolder: "请输入备注6",
          MinLength: 1,
          MaxLength: 20,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 36,
          IsPre: false,
          Options: "NULL"
        },
        {
          _id: "NumberLong(33)",
          Field: "NULL",
          Name: "Remark7",
          OpenMallCardField: 34,
          Desc: "备注7",
          Type: 0,
          Icon: "sp_mall/50/59/5d/66-2e26-4648-a4c6-9960a7b24f52.png",
          PlaceHolder: "请输入备注7",
          MinLength: 1,
          MaxLength: 20,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 37,
          IsPre: false,
          Options: "NULL"
        },
        {
          _id: "NumberLong(34)",
          Field: "NULL",
          Name: "Remark8",
          OpenMallCardField: 35,
          Desc: "备注8",
          Type: 0,
          Icon: "sp_mall/50/59/5d/66-2e26-4648-a4c6-9960a7b24f52.png",
          PlaceHolder: "请输入备注8",
          MinLength: 1,
          MaxLength: 20,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 38,
          IsPre: false,
          Options: "NULL"
        },
        {
          _id: "NumberLong(35)",
          Field: "NULL",
          Name: "Remark9",
          OpenMallCardField: 36,
          Desc: "备注9",
          Type: 0,
          Icon: "sp_mall/50/59/5d/66-2e26-4648-a4c6-9960a7b24f52.png",
          PlaceHolder: "请输入备注9",
          MinLength: 1,
          MaxLength: 20,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 39,
          IsPre: false,
          Options: "NULL"
        },
        {
          _id: "NumberLong(36)",
          Field: "NULL",
          Name: "Remark10",
          OpenMallCardField: 37,
          Desc: "备注10",
          Type: 0,
          Icon: "sp_mall/50/59/5d/66-2e26-4648-a4c6-9960a7b24f52.png",
          PlaceHolder: "请输入备注10",
          MinLength: 1,
          MaxLength: 20,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 40,
          IsPre: false,
          Options: "NULL"
        },
        {
          _id: "NumberLong(37)",
          Field: "NULL",
          Name: "Remark11",
          OpenMallCardField: 38,
          Desc: "备注11",
          Type: 0,
          Icon: "sp_mall/50/59/5d/66-2e26-4648-a4c6-9960a7b24f52.png",
          PlaceHolder: "请输入备注11",
          MinLength: 1,
          MaxLength: 20,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 41,
          IsPre: false,
          Options: "NULL"
        },
        {
          _id: "NumberLong(38)",
          Field: "NULL",
          Name: "Remark12",
          OpenMallCardField: 39,
          Desc: "备注12",
          Type: 0,
          Icon: "sp_mall/50/59/5d/66-2e26-4648-a4c6-9960a7b24f52.png",
          PlaceHolder: "请输入备注12",
          MinLength: 1,
          MaxLength: 20,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 42,
          IsPre: false,
          Options: "NULL"
        },
        {
          _id: "NumberLong(39)",
          Field: "NULL",
          Name: "Remark13",
          OpenMallCardField: 40,
          Desc: "备注13",
          Type: 0,
          Icon: "sp_mall/50/59/5d/66-2e26-4648-a4c6-9960a7b24f52.png",
          PlaceHolder: "请输入备注13",
          MinLength: 1,
          MaxLength: 20,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 43,
          IsPre: false,
          Options: "NULL"
        },
        {
          _id: "NumberLong(40)",
          Field: "NULL",
          Name: "Remark14",
          OpenMallCardField: 41,
          Desc: "备注14",
          Type: 0,
          Icon: "sp_mall/50/59/5d/66-2e26-4648-a4c6-9960a7b24f52.png",
          PlaceHolder: "请输入备注14",
          MinLength: 1,
          MaxLength: 20,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 44,
          IsPre: false,
          Options: "NULL"
        },
        {
          _id: "NumberLong(41)",
          Field: "NULL",
          Name: "Remark15",
          OpenMallCardField: 42,
          Desc: "备注15",
          Type: 0,
          Icon: "sp_mall/50/59/5d/66-2e26-4648-a4c6-9960a7b24f52.png",
          PlaceHolder: "请输入备注15",
          MinLength: 1,
          MaxLength: 20,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 45,
          IsPre: false,
          Options: "NULL"
        },
        {
          _id: "NumberLong(42)",
          Field: "NULL",
          Name: "Remark16",
          OpenMallCardField: 43,
          Desc: "备注16",
          Type: 0,
          Icon: "sp_mall/50/59/5d/66-2e26-4648-a4c6-9960a7b24f52.png",
          PlaceHolder: "请输入备注16",
          MinLength: 1,
          MaxLength: 20,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 46,
          IsPre: false,
          Options: "NULL"
        },
        {
          _id: "NumberLong(43)",
          Field: "NULL",
          Name: "Remark17",
          OpenMallCardField: 44,
          Desc: "备注17",
          Type: 0,
          Icon: "sp_mall/50/59/5d/66-2e26-4648-a4c6-9960a7b24f52.png",
          PlaceHolder: "请输入备注17",
          MinLength: 1,
          MaxLength: 20,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 47,
          IsPre: false,
          Options: "NULL"
        },
        {
          _id: "NumberLong(44)",
          Field: "NULL",
          Name: "Remark18",
          OpenMallCardField: 45,
          Desc: "备注18",
          Type: 0,
          Icon: "sp_mall/50/59/5d/66-2e26-4648-a4c6-9960a7b24f52.png",
          PlaceHolder: "请输入备注18",
          MinLength: 1,
          MaxLength: 20,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 48,
          IsPre: false,
          Options: "NULL"
        },
        {
          _id: "NumberLong(45)",
          Field: "NULL",
          Name: "Remark19",
          OpenMallCardField: 46,
          Desc: "备注19",
          Type: 0,
          Icon: "sp_mall/50/59/5d/66-2e26-4648-a4c6-9960a7b24f52.png",
          PlaceHolder: "请输入备注19",
          MinLength: 1,
          MaxLength: 20,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 49,
          IsPre: false,
          Options: "NULL"
        },
        {
          _id: "NumberLong(46)",
          Field: "NULL",
          Name: "Remark20",
          OpenMallCardField: 47,
          Desc: "备注20",
          Type: 0,
          Icon: "sp_mall/50/59/5d/66-2e26-4648-a4c6-9960a7b24f52.png",
          PlaceHolder: "请输入备注20",
          MinLength: 1,
          MaxLength: 20,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 50,
          IsPre: false,
          Options: "NULL"
        },
        {
          _id: "NumberLong(70)",
          Field: "NULL",
          Name: "Credentials",
          OpenMallCardField: 48,
          Desc: "证件",
          Type: 16,
          Icon: "sp_mall/28/6c/ac/83-8234-42ee-9ffb-07f64a532bee.png",
          PlaceHolder: "请输入证件号",
          MinLength: 0,
          MaxLength: 0,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 27,
          IsPre: true,
          Options: "NULL",
          IsDisplay: true,
          IsDefaultValue: false,
          DefaultValue: "NULL",
          SelectOptions: [
            {
              Key: 1,
              Value: "身份证"
            },
            {
              Key: 2,
              Value: "军官证"
            },
            {
              Key: 3,
              Value: "护照"
            },
            {
              Key: 4,
              Value: "港澳居民通行证"
            },
            {
              Key: 5,
              Value: "台湾居民通行证"
            },
            {
              Key: 6,
              Value: "其他"
            }
          ]
        },
        {
          _id: "NumberLong(71)",
          Field: "NULL",
          Name: "ChildrenBirthday1",
          OpenMallCardField: 49,
          Desc: "子女生日1",
          Type: 6,
          Icon: "sp_mall/46/59/34/be-bce7-403a-bb21-fecdb5c1d0dd.png",
          PlaceHolder: "请选择子女生日",
          MinLength: 0,
          MaxLength: 0,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 28,
          IsPre: true,
          Options: "NULL",
          IsDisplay: true,
          IsDefaultValue: false,
          DefaultValue: "NULL"
        },
        {
          _id: "NumberLong(72)",
          Field: "NULL",
          Name: "ChildrenBirthday2",
          OpenMallCardField: 50,
          Desc: "子女生日2",
          Type: 6,
          Icon: "sp_mall/46/59/34/be-bce7-403a-bb21-fecdb5c1d0dd.png",
          PlaceHolder: "请选择子女生日",
          MinLength: 0,
          MaxLength: 0,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 29,
          IsPre: true,
          Options: "NULL",
          IsDisplay: true,
          IsDefaultValue: false,
          DefaultValue: "NULL"
        },
        {
          _id: "NumberLong(73)",
          Field: "NULL",
          Name: "ChildrenBirthday3",
          OpenMallCardField: 51,
          Desc: "子女生日3",
          Type: 6,
          Icon: "sp_mall/46/59/34/be-bce7-403a-bb21-fecdb5c1d0dd.png",
          PlaceHolder: "请选择子女生日",
          MinLength: 0,
          MaxLength: 0,
          IsCard: false,
          IsMust: false,
          IsModify: false,
          Sort: 30,
          IsPre: true,
          Options: "NULL",
          IsDisplay: true,
          IsDefaultValue: false,
          DefaultValue: "NULL"
        }
      ],
      noMallcardfieldssettinglist: [],
      tagList: [],
      regionList: [],
      provinceList: [],
      cityList: [],
      districtsList: []
    };
  },
  mounted() {
    this.initData();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    resetForm() {
      this.loading = true;
      this.initData();
    },
    submitForm() {
      this.loading = true;
      var isReturn = false;
      var formData = this.formData;
      this.mallcardfieldssettinglist.forEach(item => {
        if (item.Type == 12 || item.Type == 15) {
          if (formData[item.Name + "_Obj"] && formData[item.Name + "_Obj"].ProvinceID) {
            //省市区和多级下拉
            formData[item.Name] = JSON.stringify(formData[item.Name + "_Obj"]);
          } else {
            formData[item.Name] = null;
          }
        }
        if (item.Type == 5 || item.type == 14) {
          //多选
          formData[item.Name + "List"] = formData[item.Name] ?? [];
        }
        if (
          item.IsMust &&
          (formData[item.Name] == null || formData[item.Name] == "" || formData[item.Name] == [])
        ) {
          isReturn = true;
        }
      });
      this.noMallcardfieldssettinglist.forEach(item => {
        if (item.Type == 12 || item.Type == 15) {
          if (formData[item.Name + "_Obj"] && formData[item.Name + "_Obj"].ProvinceID) {
            //省市区和多级下拉
            formData[item.Name] = JSON.stringify(formData[item.Name + "_Obj"]);
          } else {
            formData[item.Name] = null;
          }
        }
        if (item.Type == 5 || item.type == 14) {
          //多选
          formData[item.Name + "List"] = formData[item.Name] ?? [];
        }
      });
      if (formData.Birthday) {
        formData.Birthday = this.$moment(formData.Birthday).format("YYYY-MM-DD 00:00:00");
      }
      if (formData.ChildrenBirthday1) {
        formData.ChildrenBirthday1 = this.$moment(formData.ChildrenBirthday1).format(
          "YYYY-MM-DD 00:00:00"
        );
      }
      if (formData.ChildrenBirthday2) {
        formData.ChildrenBirthday2 = this.$moment(formData.ChildrenBirthday2).format(
          "YYYY-MM-DD 00:00:00"
        );
      }
      if (formData.ChildrenBirthday3) {
        formData.ChildrenBirthday3 = this.$moment(formData.ChildrenBirthday3).format(
          "YYYY-MM-DD 00:00:00"
        );
      }
      if (isReturn) {
        this.$confirm("必填字段没有填写完整，是否继续？", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
          .then(() => {
            updateUser({ ...formData }).then(res => {
              if (res.m == 1 && res.d.bizCode == 1) {
                this.$message.success("保存成功");
                this.resetForm();
              } else {
                this.loading = false;
                this.$message.error(res.d?.msg || res.e);
              }
            });
          })
          .catch(() => {
            this.loading = false;
          });
      } else {
        updateUser({ ...formData }).then(res => {
          if (res.m == 1 && res.d.bizCode == 1) {
            this.$message.success("保存成功");
            this.resetForm();
          } else {
            this.loading = false;
            this.$message.error(res.d?.msg || res.e);
          }
        });
      }
    },
    initData() {
      this.fieldssettinglist = this.fieldssettinglist.sort((a, b) => a.Sort - b.Sort);
      Promise.all([
        getUser({ MallID: this.mallId, UserId: this.$route.query.userid }),
        getMallCardSetting({ MallID: this.mallId, IncludeUnDiplay: true }),
        getMemberTagList({ MallID: this.mallId })
      ])
        .then(results => {
          var userRes = results[0];
          var formData = userRes.d.data;
          var mallCardSettingRes = results[1];
          if (mallCardSettingRes.d != null && mallCardSettingRes.d.data != null) {
            var mallCardSetting = mallCardSettingRes.d.data;
            var mallCardOptionsList = mallCardSetting.MallCardOptionsList ?? [];
            var mallcardfieldssettinglist = [];
            if (mallCardSetting.RequiredFieldsList) {
              mallcardfieldssettinglist.push(...mallCardSetting.RequiredFieldsList);
            }
            if (mallCardSetting.ProfileFieldsList) {
              mallcardfieldssettinglist.push(...mallCardSetting.ProfileFieldsList);
            }
            var noMallcardfieldssettinglist = this.fieldssettinglist.filter(item => {
              // 检查新数组中是否存在当前项
              var mallcardfieldssetting = mallcardfieldssettinglist.find(
                newItem => newItem.OpenMallCardField == item.OpenMallCardField
              );
              if (mallcardfieldssetting != null) {
                var selectOptions = [];
                var mallCardOptions = mallCardOptionsList.find(
                  newItem =>
                    mallcardfieldssetting.Name == newItem.Name ||
                    mallcardfieldssetting.Name == newItem.Name + "List"
                );
                if (
                  mallcardfieldssetting.Type == 7 ||
                  mallcardfieldssetting.Type == 4 ||
                  mallcardfieldssetting.Type == 5 ||
                  mallcardfieldssetting.Type == 14 ||
                  mallcardfieldssetting.Type == 16
                ) {
                  //单选和多选
                  if (mallCardOptions != null) {
                    selectOptions = Object.entries(mallCardOptions.OptionsRelations).map(
                      ([key, value]) => ({
                        Key:
                          mallcardfieldssetting.OpenMallCardField >= 28 &&
                          mallcardfieldssetting.OpenMallCardField <= 47
                            ? key
                            : parseInt(key),
                        Value: value
                      })
                    );
                  } else {
                    selectOptions = item.SelectOptions;
                  }
                  console.log(selectOptions ?? [], "selectOptions ?? []");
                  mallcardfieldssetting.SelectOptions = selectOptions ?? [];
                } else if (mallcardfieldssetting.Type == 15) {
                  mallcardfieldssetting.SelectOptions = [
                    JSON.parse(mallCardOptions.OptionsRelations.Json),
                    [],
                    []
                  ];
                  if (formData[item.Name + "_Obj"]) {
                    if (formData[item.Name + "_Obj"].ProvinceID) {
                      var provinceSetting = mallcardfieldssetting.SelectOptions[0].find(
                        optionItem => optionItem.code == formData[item.Name + "_Obj"].ProvinceID
                      );
                      if (provinceSetting) {
                        mallcardfieldssetting.SelectOptions[1] = provinceSetting.sub ?? [];
                      } else {
                        formData[item.Name + "_Obj"] = {
                          CityID: "",
                          City: "",
                          DistrictsID: "",
                          Districts: "",
                          ProvinceID: "",
                          Province: ""
                        };
                      }
                    }
                    if (formData[item.Name + "_Obj"].CityID) {
                      var citySettting = mallcardfieldssetting.SelectOptions[1].find(
                        optionItem => optionItem.code == formData[item.Name + "_Obj"].CityID
                      );
                      if (citySettting) {
                        mallcardfieldssetting.SelectOptions[2] = citySettting.sub ?? [];
                      } else {
                        formData[item.Name + "_Obj"].DistrictsID = "";
                        formData[item.Name + "_Obj"].Districts = "";
                        formData[item.Name + "_Obj"].CityID = "";
                        formData[item.Name + "_Obj"].City = "";
                      }
                    }
                    if (formData[item.Name + "_Obj"].DistrictsID) {
                      var districtsSettting = mallcardfieldssetting.SelectOptions[2].find(
                        optionItem => optionItem.code == formData[item.Name + "_Obj"].DistrictsID
                      );
                      if (!districtsSettting) {
                        formData[item.Name + "_Obj"].DistrictsID = "";
                        formData[item.Name + "_Obj"].Districts = "";
                      }
                    }
                  }
                }
              }
              if (item.Type == 5 || item.type == 14) {
                var dataList = formData[item.Name + "List"] ?? [];
                if (dataList.length > 0) {
                  dataList.filter(dataItem =>
                    item.SelectOptions.some(optionsItem => {
                      optionsItem.Key == dataItem;
                    })
                  );
                }
                formData[item.Name] = dataList;
              }
              if (item.Type == 7 || item.type == 4) {
                formData[item.Name] = formData[item.Name] ?? null;
                if (
                  formData[item.Name] &&
                  !item.SelectOptions.some(optionsItem => {
                    optionsItem.Key == formData[item.Name];
                  })
                ) {
                  formData[item.Name] == null;
                }
              }
              if (item.Name == "Age" || item.Name == "ChildrenCount") {
                formData[item.Name] = formData[item.Name] ?? undefined;
              }
              if (item.Type == 12) {
                console.log(formData, "formData");
                this.getRegionInfo(0, 0);
                try {
                  if (formData["ProvincialAreas_Obj"]) {
                    if (formData["ProvincialAreas_Obj"].ProvinceID) {
                      this.getRegionInfo(formData["ProvincialAreas_Obj"].ProvinceID, 1);
                    }
                    if (formData["ProvincialAreas_Obj"].CityID) {
                      this.getRegionInfo(formData["ProvincialAreas_Obj"].CityID, 2);
                    }
                  }
                } catch {}
              }
              return mallcardfieldssetting == null; // 如果新数组中不存在当前项，则返回true
            });
            this.mallcardfieldssettinglist = mallcardfieldssettinglist;
            this.noMallcardfieldssettinglist = noMallcardfieldssettinglist;
            if (formData.Birthday) {
              formData.Birthday = this.$moment(formData.Birthday).format("YYYY-MM-DD");
            }
            if (formData.ChildrenBirthday1) {
              formData.ChildrenBirthday1 = this.$moment(formData.ChildrenBirthday1).format(
                "YYYY-MM-DD"
              );
            }
            if (formData.ChildrenBirthday2) {
              formData.ChildrenBirthday2 = this.$moment(formData.ChildrenBirthday2).format(
                "YYYY-MM-DD"
              );
            }
            if (formData.ChildrenBirthday3) {
              formData.ChildrenBirthday3 = this.$moment(formData.ChildrenBirthday3).format(
                "YYYY-MM-DD"
              );
            }
            this.formData = _.cloneDeep(formData);
            console.log(this.formData,"this.formData")
          }
          var tagRes = results[2];
          if (tagRes.d && tagRes.d.data) {
            this.tagList = tagRes.d.data;
          }
          this.loading = false;
        })
        .catch(error => {
          console.error("有一个 Promise 失败:", error);
        });
    },
    getOptions(selectOptions, value, index, name) {
      console.log(selectOptions);
      console.log(value);
      console.log(name);
      console.log(index);
      var data = selectOptions[index - 1].find(x => x.code == value);
      if (index == 1) {
        if (data) {
          selectOptions[index] = data.sub ?? [];
          this.formData[name + "_Obj"].Province = data.name;
        } else {
          this.formData[name + "_Obj"].Province = "";
          selectOptions[index] = [];
        }
        this.formData[name + "_Obj"].CityID = "";
        this.formData[name + "_Obj"].City = "";
        this.formData[name + "_Obj"].DistrictsID = "";
        this.formData[name + "_Obj"].Districts = "";
        selectOptions[index + 1] = [];
      } else if (index == 2) {
        if (data) {
          this.formData[name + "_Obj"].City = data.name;
          selectOptions[index] = data.sub ?? [];
        } else {
          this.formData[name + "_Obj"].City = "";
          selectOptions[index] = [];
        }
        this.formData[name + "_Obj"].DistrictsID = "";
        this.formData[name + "_Obj"].Districts = "";
      } else if (index == 3) {
        if (data) {
          this.formData[name + "_Obj"].Districts = data.name;
        } else {
          this.formData[name + "_Obj"].Districts = "";
        }
      }
    },
    getRegionInfo(value, index) {
      if (value || index == 0) {
        getRegionListByParentID({ ParentID: value }).then(regionRes => {
          if (index == 0) {
            this.provinceList =
              regionRes.d && regionRes.d.d
                ? regionRes.d.d.map(item => ({
                    ID: item.ID.toString(),
                    Name: item.Name
                  }))
                : [];
          }
          if (index == 1) {
            this.cityList =
              regionRes.d && regionRes.d.d
                ? regionRes.d.d.map(item => ({
                    ID: item.ID.toString(),
                    Name: item.Name
                  }))
                : [];
          } else if (index == 2) {
            this.districtsList =
              regionRes.d && regionRes.d.d
                ? regionRes.d.d.map(item => ({
                    ID: item.ID.toString(),
                    Name: item.Name
                  }))
                : [];
          }
        });
      }
    },
    getRegion(value, index) {
      if (index == 1) {
        var province = this.provinceList.find(item => item.ID == value);
        if (province) {
          this.formData["ProvincialAreas_Obj"].Province = province.Name;
        } else {
          this.formData["ProvincialAreas_Obj"].Province = "";
        }
        this.formData["ProvincialAreas_Obj"].CityID = "";
        this.formData["ProvincialAreas_Obj"].City = "";
        this.formData["ProvincialAreas_Obj"].DistrictsID = "";
        this.formData["ProvincialAreas_Obj"].Districts = "";
        this.cityList = [];
        this.districtsList = [];
      } else if (index == 2) {
        var city = this.cityList.find(item => item.ID == value);
        if (city) {
          this.formData["ProvincialAreas_Obj"].City = city.Name;
        } else {
          this.formData["ProvincialAreas_Obj"].City = "";
        }
        this.formData["ProvincialAreas_Obj"].DistrictsID = "";
        this.formData["ProvincialAreas_Obj"].Districts = "";
        this.districtsList = [];
      } else if (index == 3) {
        console.log(value, index);
        console.log(this.formData, " this.formData");
        var districts = this.districtsList.find(item => item.ID == value);
        if (districts) {
          this.formData["ProvincialAreas_Obj"].Districts = districts.Name;
        } else {
          this.formData["ProvincialAreas_Obj"].Districts = "";
        }
      }
      if (value && (index == 1 || index == 2)) {
        getRegionListByParentID({ ParentID: value }).then(regionRes => {
          if (index == 1) {
            this.cityList =
              regionRes.d && regionRes.d.d
                ? regionRes.d.d.map(item => ({
                    ID: item.ID.toString(),
                    Name: item.Name
                  }))
                : [];
          } else if (index == 2) {
            this.districtsList =
              regionRes.d && regionRes.d.d
                ? regionRes.d.d.map(item => ({
                    ID: item.ID.toString(),
                    Name: item.Name
                  }))
                : [];
          }
        });
      }
    }
  }
};
</script>
