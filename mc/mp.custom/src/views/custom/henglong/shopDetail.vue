<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ this.$route.meta.title }}</h1>
            </div>
            <div class="mg-con-box">
                <el-steps :active="tab" align-center>
                    <el-step title="商户基础信息"></el-step>
                    <el-step title="商户CRM信息维护"></el-step>
                </el-steps>
                <div class="mg-edit-box">
                    <!-- 步骤一 -->
                    <el-form ref="baseFormData" :rules="rules" :model="formData" label-width="180px" v-if="tab == 1">
                        <el-form-item label="ShopID：" prop="name" class="wd-600">
                            <el-input v-model="formData.shopID" :disabled="true"></el-input>
                        </el-form-item>
                        <el-form-item label="商户名称：" prop="shopName" class="wd-600"
                            :rules="[{ required: true, message: '请填写商户名称', trigger: 'blur' }]">
                            <el-input v-model="formData.shopName" placeholder="请输入"></el-input>
                        </el-form-item>
                        <el-form-item label="商户别名：" prop="secondaryName" class="wd-600"
                            :rules="[{ required: true, message: '请填写商户别名', trigger: 'blur' }]">
                            <el-input v-model="formData.secondaryName" placeholder="请输入"></el-input>
                        </el-form-item>
                        <el-form-item label="商户拼音：" prop="shopPinYin" class="wd-600"
                            :rules="[{ required: true, message: '请填写商户拼音', trigger: 'blur' }]">
                            <el-input v-model="formData.shopPinYin" placeholder="请输入"></el-input>
                        </el-form-item>
                        <el-form-item label="商户自定义编号：" prop="shopCode" class="wd-600"
                            :rules="[{ required: true, message: '请填写商户自定义编号', trigger: 'blur' }]">
                            <el-input v-model="formData.shopCode" placeholder="请输入"></el-input>
                        </el-form-item>
                        <!-- <el-form-item label="街区：" prop="blockID" class="wd-600">
                            <el-select v-model="formData.blockID" clearable placeholder="请选择街区" style="width: 100%"
                                @change="changeBlock">
                                <el-option v-for="item in blockTypes" :key="item.ID" :label="item.Name" :value="item.ID">
                                </el-option>
                            </el-select>
                        </el-form-item> -->
                        <el-form-item label="楼层：" prop="floorID" class="wd-600"
                            :rules="[{ required: true, message: '请选择楼层', trigger: 'change' }]">
                            <el-select v-model="formData.floorID" clearable placeholder="请选择楼层" style="width: 100%"
                                @change="changeFloor">
                                <el-option v-for="item in floorTypes" :key="item.ID" :label="item.Name" :value="item.ID">
                                </el-option>
                            </el-select>
                        </el-form-item>
                        <el-form-item label="铺位号：" prop="doorNo" class="wd-600"
                            :rules="[{ required: true, message: '请填写铺位号', trigger: 'blur' }]">
                            <el-input v-model="formData.doorNo" placeholder="请输入"></el-input>
                        </el-form-item>
                        <el-form-item label="积分比例：" prop="pointsRatio" class="wd-600">
                            <el-input v-model="formData.pointsRatio" placeholder="请输入"></el-input>
                        </el-form-item>

                        <el-form-item label="营业时间：" prop="businessHours" class="wd-600"
                            :rules="[{ required: true, message: '请填写营业时间', trigger: 'blur' }]">
                            <el-input v-model="formData.businessHours" placeholder="请输入"></el-input>
                        </el-form-item>
                        <el-form-item label="联系电话：" prop="telPhoneStr" class="wd-600"
                            :rules="[{ required: true, message: '请填写联系电话', trigger: 'blur' }]">
                            <el-input v-model="formData.telPhoneStr" placeholder="请输入"></el-input>
                        </el-form-item>
                        <el-form-item label="卡优惠：" prop="cardOffer" class="wd-600"
                            :rules="[{ required: true, message: '请填写卡优惠', trigger: 'blur' }]">
                            <el-input v-model="formData.cardOffer" placeholder="请输入"></el-input>
                        </el-form-item>
                        <el-form-item label="一级业态：" prop="commercialTypeID" class="wd-600"
                            :rules="[{ required: true, message: '请选择', trigger: 'blur' }]">
                            <el-select v-model="formData.commercialTypeID" clearable placeholder="请选择" style="width: 100%"
                                @change="changeCommercial($event, 1)">
                                <el-option v-for="item in commercialTypes" :key="item.Code" :label="item.Name"
                                    :value="item.Code">
                                </el-option>
                            </el-select>
                        </el-form-item>

                        <el-form-item label="分类（二级业态）：" prop="subCommercialTypeID" class="wd-600"
                            :rules="[{ required: true, message: '请选择', trigger: 'blur' }]">
                            <el-select v-model="formData.subCommercialTypeID" clearable placeholder="请选择"
                                style="width: 100%" @change="changeCommercial($event, 2)">
                                <el-option v-for="item in subCommercialTypes" :key="item.ID" :label="item.Name"
                                    :value="item.ID">
                                </el-option>
                            </el-select>
                        </el-form-item>

                        <!-- <el-form-item label="主题（三级业态）：" prop="themeCommercialTypeID" class="wd-600"
                            :rules="[{ required: true, message: '请选择', trigger: 'blur' }]">
                            <el-select v-model="formData.themeCommercialTypeID" clearable placeholder="请选择"
                                style="width: 100%" @change="changeCommercial($event, 3)">
                                <el-option v-for="item in themeCommercialTypes" :key="item.id" :label="item.name"
                                    :value="item.id">
                                </el-option>
                            </el-select>
                        </el-form-item> -->

                        <el-form-item label="主题名称：" prop="shopThemeID" class="wd-600">
                            <el-select v-model="formData.shopThemeID" clearable placeholder="请选择" style="width: 100%"
                                @change="changeCommercial($event, 4)">
                                <el-option v-for="item in shopThemeTypes" :key="item.id" :label="item.name"
                                    :value="item.id">
                                </el-option>
                            </el-select>
                        </el-form-item>


                        <el-form-item label="图例：" prop="legendList" class="wd-600">
                            <el-select v-model="formData.legendList" multiple filterable allow-create default-first-option
                                placeholder="请选择" style="width: 100%" @change="changeConfig">
                                <el-option v-for="item in legendTypes" :key="item.id" :label="item.name" :value="item.id">
                                </el-option>
                            </el-select>
                        </el-form-item>
                        <el-form-item label="分类标签：" prop="categoryTagList" class="wd-600">
                            <el-select v-model="formData.categoryTagList" multiple filterable allow-create
                                default-first-option placeholder="请选择" style="width: 100%" @change="changeConfig">
                                <el-option v-for="item in categoryTagTypes" :key="item.id" :label="item.name"
                                    :value="item.id">
                                </el-option>
                            </el-select>
                        </el-form-item>

                        <el-form-item label="商户Logo：" prop="logo" class="wd-600"
                            :rules="[{ required: true, message: '请选择商户Logo', trigger: 'change' }]">
                            <custom-upload :height="150" :width="150" :check="false" :ShowSty="{
                                width: 150,
                                height: 150
                            }" fKey="logo" v-model="formData"></custom-upload>
                            <span class="el-upload__tip"
                                style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">请上传宽、高1:1，建议尺寸200PX*200PX。支持png/jpg/jpeg/gif格式</span>
                        </el-form-item>

                        <el-form-item label="商户Banner图：" prop="bannerList" class="wd-600"
                            :rules="[{ required: true, message: '请选择商户Banner图', trigger: 'change' }]">
                            <el-upload class="upload-demo" action="#" :on-preview="handlePreview" :on-remove="handleRemove"
                                :on-success="receiptHandleSuccess" :file-list="fileList" list-type="picture" :http-request="obj => {
                                    return handleIconSuccess(obj);
                                }">
                                <el-button size="small" type="primary">点击上传</el-button>
                                <div slot="tip" class="el-upload__tip"
                                    style=" color: #f56c6c;background-color: #fef0f0;padding: 2px 10px;border-radius: 4px;">
                                    建议上传图片宽度尺寸为750PX的图片
                                </div>
                            </el-upload>
                        </el-form-item>

                        <el-form-item label="商户介绍：" class="wd-600" prop="desc"
                            :rules="[{ required: true, message: '请填写商户介绍', trigger: 'blur' }]">
                            <quill-editor id="ydg01" ref="text" v-model="formData.desc" class="myQuillEditor wd-600" />
                        </el-form-item>

                        <el-form-item label="相关推广：" prop="recommendActivityList" class="wd-600">
                            <el-button size="small" type="primary" plain @click="showSelectActivity = true">新增活动</el-button>
                        </el-form-item>
                        <el-form-item label="" style="width: 50%">
                            <el-table :data="formData.recommendActivityList" style="width: 100%" empty-text="暂未配置活动">
                                <el-table-column label="活动ID" align="center">
                                    <template slot-scope="{ row }">
                                        <el-form-item style="margin-bottom: 0px" width="50">
                                            {{ row.Id }}
                                        </el-form-item>
                                    </template>
                                </el-table-column>
                                <el-table-column label="活动名称" align="center">
                                    <template slot-scope="{ row }">
                                        <el-form-item style="margin-bottom: 0px">
                                            {{ row.Name }}
                                        </el-form-item>
                                    </template>
                                </el-table-column>
                                <el-table-column label="操作" width="120" align="center">
                                    <template slot-scope="{ $index }">
                                        <el-button type="text" size="small"
                                            @click="formData.recommendActivityList.splice($index, 1)">删除</el-button>
                                    </template>
                                </el-table-column>
                            </el-table>
                        </el-form-item>

                        <el-form-item label="菜色/菜品：" prop="recommendDishes" class="wd-600">
                            <el-button size="small" type="primary" plain @click="addProduct()">新增商品</el-button>
                        </el-form-item>
                        <el-form-item label="" style="width: 50%">
                            <el-table :data="formData.recommendDishes" style="width: 100%" empty-text="暂未配置商品">
                                <el-table-column label="商品ID" align="center">
                                    <template slot-scope="{ $index }">
                                        <el-form-item style="margin-bottom: 0px" width="30">
                                            {{ $index }}
                                        </el-form-item>
                                    </template>
                                </el-table-column>
                                <el-table-column label="商品名称" align="center">
                                    <template slot-scope="{ row }">
                                        <el-form-item style="margin-bottom: 0px">
                                            {{ row.Name }}
                                        </el-form-item>
                                    </template>
                                </el-table-column>
                                <el-table-column label="商品图片" align="center">
                                    <template slot-scope="{ row }">
                                        <el-image style="margin-bottom: 0px" width="60" height="60"
                                            :src="formatImgUrl(row.Photo, 80, 80)"> </el-image>
                                    </template>
                                </el-table-column>
                                <el-table-column label="操作" width="120" align="center">
                                    <template slot-scope="{ $index }">
                                        <el-button type="text" size="small"
                                            @click="formData.recommendDishes.splice($index, 1)">删除</el-button>
                                    </template>
                                </el-table-column>
                            </el-table>
                        </el-form-item>

                        <el-form-item label="关联推荐商户：" class="wd-600" prop="recommendShopList">
                            <el-link @click="selectShop()" type="primary">已选择{{
                                formData.recommendShopList != null ? formData.recommendShopList.length : 0
                            }}家商户，点击修改
                            </el-link>
                        </el-form-item>

                        <el-form-item style="margin-top: 20px">
                            <el-button size="medium" type="primary" @click="nextStep">下一步</el-button>
                        </el-form-item>
                    </el-form>
                    <!-- 步骤二 -->
                    <el-form v-if="tab == 2" ref="formData" :model="formData" label-width="180px">
                        <el-form-item label="客户类型：" prop="customerType" class="wd-600"
                            :rules="[{ required: true, message: '请选择', trigger: 'blur' }]">
                            <el-select v-model="formData.customerType" clearable placeholder="请选择" style="width: 100%"
                                @change="changeConfig">
                                <el-option v-for="item in customerTypes" :key="item.value" :label="item.label"
                                    :value="item.value">
                                </el-option>
                            </el-select>
                        </el-form-item>
                        <el-form-item label="客户名称：" prop="storeName" class="wd-600">
                            <el-input v-model="formData.storeName" placeholder="请输入"></el-input>
                        </el-form-item>
                        <el-form-item label="商户英文名称：" prop="tenantNameEN" class="wd-600">
                            <el-input v-model="formData.tenantNameEN" placeholder="请输入"></el-input>
                        </el-form-item>

                        <el-form-item label="商户简体名称：" prop="tenantNameCH" class="wd-600">
                            <el-input v-model="formData.tenantNameCH" placeholder="请输入"></el-input>
                        </el-form-item>

                        <el-form-item label="商户繁体名称：" prop="tenantNameCHT" class="wd-600">
                            <el-input v-model="formData.tenantNameCHT" placeholder="请输入"></el-input>
                        </el-form-item>

                        <el-form-item label="商户类型：" prop="storeType" class="wd-600">
                            <el-select v-model="formData.storeType" clearable placeholder="请选择" style="width: 100%"
                                @change="changeConfig">
                                <el-option v-for="item in storeTypes" :key="item.value" :label="item.label"
                                    :value="item.value">
                                </el-option>
                            </el-select>
                        </el-form-item>
                        <el-form-item label="品牌类别：" prop="brandCategory" class="wd-600">
                            <el-select v-model="formData.brandCategory" clearable placeholder="请选择" style="width: 100%"
                                @change="changeConfig">
                                <el-option v-for="item in brandCategoryTypes" :key="item.value" :label="item.label"
                                    :value="item.value">
                                </el-option>
                            </el-select>
                        </el-form-item>
                        <el-form-item label="使用SmartPos小票商户：" prop="isSmartPosTenant" class="wd-600"
                            :rules="[{ required: true, message: '请选择', trigger: 'blur' }]">
                            <el-select v-model="formData.isSmartPosTenant" clearable placeholder="请选择" style="width: 100%"
                                @change="changeConfig">
                                <el-option v-for="item in commonTypes" :key="item.value" :label="item.label"
                                    :value="item.value">
                                </el-option>
                            </el-select>
                        </el-form-item>
                        <el-form-item label="允许拍照上传商户：" prop="isMallcooTenant" class="wd-600"
                            :rules="[{ required: true, message: '请选择', trigger: 'blur' }]">
                            <el-select v-model="formData.isMallcooTenant" clearable placeholder="请选择" style="width: 100%"
                                @change="changeConfig">
                                <el-option v-for="item in commonTypes" :key="item.value" :label="item.label"
                                    :value="item.value">
                                </el-option>
                            </el-select>
                        </el-form-item>
                        <el-form-item label="是否复式：" prop="whetherLoft" class="wd-600">
                            <el-select v-model="formData.whetherLoft" clearable placeholder="请选择" style="width: 100%"
                                @change="changeConfig">
                                <el-option v-for="item in commonTypes" :key="item.value" :label="item.label"
                                    :value="item.value">
                                </el-option>
                            </el-select>
                        </el-form-item>
                        <el-form-item label="是否参与活动：" prop="whetherParticipateInTheActivity" class="wd-600"
                            :rules="[{ required: true, message: '请选择', trigger: 'blur' }]">
                            <el-select v-model="formData.whetherParticipateInTheActivity" clearable placeholder="请选择"
                                style="width: 100%" @change="changeConfig">
                                <el-option v-for="item in commonTypes" :key="item.value" :label="item.label"
                                    :value="item.value">
                                </el-option>
                            </el-select>
                        </el-form-item>

                        <el-form-item label="最大积分：" prop="maxPoint" class="wd-600">
                            <el-input v-model="formData.maxPoint" placeholder="请输入"></el-input>
                        </el-form-item>

                        <el-form-item label="（X)元/积分：" prop="perPointMoney" class="wd-600">
                            <el-input v-model="formData.perPointMoney" placeholder="请输入"></el-input>
                        </el-form-item>

                        <el-form-item label="备注：" prop="description" class="wd-600">
                            <el-input v-model="formData.description" placeholder="请输入"></el-input>
                        </el-form-item>

                        <el-form-item v-if="formData.customerType == 100000000" label="传真：" prop="fax" class="wd-600">
                            <el-input v-model="formData.fax" placeholder="请输入"></el-input>
                        </el-form-item>
                        <el-form-item v-if="formData.customerType == 100000000" label="母公司：" prop="parentCompany"
                            class="wd-600">
                            <el-input v-model="formData.parentCompany" placeholder="请输入"></el-input>
                        </el-form-item>
                        <el-form-item v-if="formData.customerType == 100000000" label="网站：" prop="webSiteUrl"
                            class="wd-600">
                            <el-input v-model="formData.webSiteUrl" placeholder="请输入"></el-input>
                        </el-form-item>
                        <el-form-item v-if="formData.customerType == 100000000" label="客户英文名称：" prop="accountEnglish"
                            class="wd-600">
                            <el-input v-model="formData.accountEnglish" placeholder="请输入"></el-input>
                        </el-form-item>
                        <el-form-item v-if="formData.customerType == 100000000" label="电话：" prop="telephone" class="wd-600">
                            <el-input v-model="formData.telephone" placeholder="请输入"></el-input>
                        </el-form-item>


                        <el-form-item style="margin-top: 20px" v-if="!loading">
                            <el-button size="medium" @click="tab--">上一步</el-button>
                            <el-button size="medium" type="primary" @click="submitForm()">保存</el-button>
                            <el-button size="medium" @click="$router.go(-1)">取消</el-button>
                        </el-form-item>
                    </el-form>
                </div>
            </div>
        </div>


        <!-- 弹出视图 -->
        <select-activity :visible="showSelectActivity" v-if="showSelectActivity" @SelectRow="doSelectActivity"
            @Close="showSelectActivity = false"></select-activity>

        <el-dialog :visible.sync="dialogProductVisible" title="编辑商品" v-if="dialogProductVisible">
            <el-form :model="editItemData" label-position="right" label-width="180px" ref="editItemData">

                <el-form-item label="商品名称：" prop="Name" style="width: 85%"
                    :rules="[{ required: true, message: '请输入商品名称', trigger: 'blur' }]">
                    <el-input v-model="editItemData.Name"></el-input>
                </el-form-item>

                <el-form-item label="商品图片：" prop="Photo" :rules="[{ required: true, message: '请选择图片', trigger: 'blur' }]">
                    <custom-upload :height="160" :width="160" :check="false" :ShowSty="{
                        width: 160,
                        height: 160
                    }" fKey="Photo" v-model="editItemData"></custom-upload>
                    <span class="el-upload__tip"
                        style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">建议上传图片宽度尺寸为160PX的图片</span>
                </el-form-item>

                <el-form-item>
                    <el-button type="primary" size="small" @click="saveProductEdit()">保存</el-button>
                    <el-button size="small" @click="dialogProductVisible = false">取消</el-button>
                </el-form-item>
            </el-form>
        </el-dialog>


        <select-shop @OK="selectShopOk" v-model="shops" @Close="selectShopClose" v-if="showSelectShop"
            :filterValue="filterShops"></select-shop>

    </div>
</template>
<script>
import customUpload from "@/components/customUpload";
import QuillEditor from "@/components/QuillEditor";
import SelectActivity from "@/components/SelectActivity";
import selectShop from "@/components/selectShopV2";

import { formatImgUrl, uploadSuccess } from "@/utils";
import { mapGetters } from "vuex";

import { GetPinYin, GetShopDetail, GetBlockFloorList, GetShopThemeTagList, UpdateShopInfo } from "@/api/henglong-api";
import { getMallCategoryList, getMallCategoryListV2 } from "@/api/common";

export default {
    components: {
        customUpload,
        QuillEditor,
        SelectActivity,
        selectShop
    },
    data() {
        var validateDetailImage = (rule, value, callback) => {
            if (!value) {
                callback(new Error(rule.message));
            } else {
                callback();
            }
        };
        return {
            fileList: [],
            // blockTypes: [],
            floorTypes: [],
            commercialTypes: [],
            subCommercialTypes: [],
            themeCommercialTypes: [],
            shopThemeTypes: [],
            legendTypes: [],
            categoryTagTypes: [],
            commonTypes: [
                {
                    value: 1,
                    label: "是"
                },
                {
                    value: 2,
                    label: "否"
                }
            ],
            customerTypes: [
                {
                    value: 100000000,
                    label: "集团"
                },
                {
                    value: 100000001,
                    label: "商户"
                }
            ],
            storeTypes: [
                {
                    value: 100000000,
                    label: "普通商户"
                },
                {
                    value: 100000001,
                    label: "临时商户"
                },
                {
                    value: 100000002,
                    label: "自助商户"
                },
                {
                    value: 100000003,
                    label: "寄卖商户"
                }
            ],
            brandCategoryTypes: [
                {
                    value: 100000000,
                    label: "Exclusive"
                },
                {
                    value: 100000001,
                    label: "Luxury"
                },
                {
                    value: 100000002,
                    label: "Lifestyle Luxury"
                },
                {
                    value: 100000003,
                    label: "International"
                },
                {
                    value: 100000004,
                    label: "Asian and Chinese"
                },
                {
                    value: 100000005,
                    label: "Fast Fashion"
                },
                {
                    value: 100000006,
                    label: "餐饮"
                },
                {
                    value: 100000007,
                    label: "时尚服饰"
                },
                {
                    value: 100000008,
                    label: "F&B"
                },
                {
                    value: 100000009,
                    label: "Others"
                },
                {
                    value: 1000000010,
                    label: "品牌类别"
                },
                {
                    value: 1000000011,
                    label: "Exclusive Luxury"
                }
            ],
            formData:
            {
                id: 0,
                shopID: 0,
                shopName: null,
                secondaryName: null,
                shopPinYin: null,
                shopCode: null,
                blockID: null,
                blockName: null,
                floorID: null,
                floorName: null,
                doorNo: null,
                shopFloorList: [],
                pointsRatio: null,
                businessHours: null,
                telPhoneStr: null,
                commercialTypeID: null,
                commercialTypeName: null,
                subCommercialTypeID: null,
                subCommercialTypeName: null,
                themeCommercialTypeID: null,
                themeCommercialTypeName: null,
                shopThemeID: null,
                shopThemeName: null,
                legendList: [],
                categoryTagList: [],
                desc: null,
                logo: null,
                bannerList: [],
                recommendShopList: [],
                recommendActivityList: [],
                recommendDishes: [],
                customerType: null,
                accountNumber: null,
                storeName: null,
                tenantNameEN: null,
                tenantNameCH: null,
                tenantNameCHT: null,
                storeType: null,
                brandCategory: null,
                isMallcooTenant: null,
                whetherLoft: null,
                whetherParticipateInTheActivity: null,
                maxPoint: null,
                perPointMoney: null,
                description: null,
                fax: null,
                parentCompany: null,
                websiteUrl: null,
                accountEnglish: null,
                telephone: null,
                cardOffer: null,
            },
            tab: 1,
            showSelectActivity: false,
            dialogProductVisible: false,
            editItemData: {},
            showSelectShop: false,
            filterShops: [],
            rules: {
                bannerList_: [{ validator: validateDetailImage, message: '请选择商户Banner图', trigger: 'change' }],
            },
            loading: false
        };
    },
    mounted() {
        this.formData.id = this.$route.query.id || "0";
        this.getBlockFloorList();
        this.getMallCategory();
        this.getShopThemeTagList();
        this.getShopInfo();
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        async handleIconSuccess(obj) {
            try {
                let res = await uploadSuccess(obj, {
                    width: this.width,
                    height: this.height
                });
                this.imageFile = {
                    uid: obj.file.uid,
                    name: obj.file.name,
                    url: res.prev,
                    urlPath: res.path
                };
                debugger;
            } catch (err) {
                this.imageFile = null;
                this.$message({ message: err, type: "warning" });
            }
        },
        formatImgUrl(path, width, height) {
            return formatImgUrl(path, width, height);
        },
        handleRemove(file, fileList) {
            console.log(file, fileList);
            debugger;
            var imgList = [];
            fileList.forEach(file => {
                // var imageFile = {
                //     name: file.name,
                //     url: file.urlPath
                // };
                imgList.push(file.urlPath);
            });
            this.formData.bannerList = imgList;
            debugger;
        },
        handlePreview(file) {
            console.log(file);
            debugger;
        },
        //上传成功赋值事件
        receiptHandleSuccess(res, file, fileList) {
            debugger;
            if (this.imageFile != null) {
                var imgList = [];
                fileList.forEach(file => {
                    if (file.uid == this.imageFile.uid) {
                        file.urlPath = this.imageFile.urlPath;
                    }
                    var imgFile = {
                        name: file.name,
                        url: file.urlPath
                    };
                    imgList.push(file.urlPath);
                });
                this.formData.bannerList = imgList;
            }
        },
        changeConfig(e) {
            console.log(e);
        },
        changeFloor(e) {
            this.floorTypes.forEach(element => {
                if (element.ID == e) {
                    this.formData.floorName = element.Name;
                }
            });
        },
        // changeBlock(e) {
        //     this.floorTypes = [];
        //     this.formData.floorID = null;
        //     this.formData.floorName = "";
        //     this.blockTypes.forEach(element => {
        //         if (element.ID == e) {
        //             this.formData.blockName = element.Name;
        //             this.floorTypes = element.FloorList;
        //         }
        //     });
        // },
        changeCommercial(e, type) {
            switch (type) {
                case 1:
                    this.subCommercialTypes = [];
                    this.formData.subCommercialTypeID = null;
                    this.formData.subCommercialTypeName = "";
                    this.formData.commercialTypeID = e;
                    this.commercialTypes.forEach(item => {
                        if (item.Code === e) {
                            this.formData.commercialTypeName = item.Name;
                        }
                    })
                    this.getMallCategoryV2();
                    break;
                case 2:
                    this.formData.subCommercialTypeID = e;
                    this.subCommercialTypes.forEach(item => {
                        if (item.ID === e) {
                            this.formData.subCommercialTypeName = item.Name;
                        }
                    })
                    break;
                case 3:
                    this.formData.themeCommercialTypeID = e;
                    this.themeCommercialTypes.forEach(item => {
                        if (item.id === e) {
                            this.formData.themeCommercialTypeName = item.name;
                        }
                    })
                    break;
                case 4:
                    this.formData.shopThemeID = e;
                    this.shopThemeTypes.forEach(item => {
                        if (item.id === e) {
                            this.formData.shopThemeName = item.name;
                        }
                    })
                    break;
            }
        },
        nextStep() {
            console.log(this.formData);
            this.$refs.baseFormData.validate(valid => {
                if (valid) {
                    this.tab++;
                }
            });
        },
        doSelectActivity(row) {
            if (row) {
                console.log(row);
                if (this.formData.recommendActivityList != null) {
                    if (this.formData.recommendActivityList.some(item => item.Id == row.ID)) {
                        this.$message.error("该活动已添加，请勿重复选择");
                        return;
                    }
                }
                if (this.formData.recommendActivityList == null) {
                    this.formData.recommendActivityList = [];
                }
                this.formData.recommendActivityList.push({
                    Id: row.ID,
                    Name: row.Name,
                    Photo: row.Photo
                });
                this.showSelectActivity = false;
            } else {
                this.$message.error("请选择活动");
            }
        },
        addProduct() {
            this.editItemData = _.cloneDeep({
                Id: "",
                Name: "",
                Photo: "",
                Index: null
            });
            this.dialogProductVisible = true;
        },
        editProduct(row, index) {
            this.editItemData = _.cloneDeep({
                ...row,
                Index: index
            });
            this.dialogProductVisible = true;
        },
        saveProductEdit() {
            this.$refs.editItemData.validate(async valid => {
                if (valid) {
                    // var sysData = await this.$refs.editSys.getSysfunctionData();
                    // debugger
                    // this.editItemData.Url = sysData.Url;
                    // this.editItemData.SystemId = sysData.SysId;
                    // this.editItemData.SystemDesc = sysData.ResDesc;
                    var banner = { ...this.editItemData };
                    var banners = this.formData.recommendDishes;
                    if (this.formData.recommendDishes == null) {
                        banners = [];
                    }
                    if (this.editItemData.Index != null) {
                        banners[this.editItemData.Indexndex] = banner;
                    } else {
                        banners.push(banner);
                    }
                    this.formData.recommendDishes = _.cloneDeep(banners);
                    this.dialogProductVisible = false;
                }
            });
        },
        selectShopClose() {
            this.showSelectShop = false;
        },
        selectShop() {
            this.shops = this.formData.recommendShopList || [];
            this.showSelectShop = true;
        },
        selectShopOk(selectShop) {
            this.formData.recommendShopList = selectShop;
            this.showSelectShop = false;
        },

        getShopInfo() {
            var self = this;
            if (self.formData.id > 0) {
                GetShopDetail({ Id: self.formData.id })
                    .then(response => {
                        if (response.m == 1) {
                            if (response.d.bizCode == 1 && response.d.data) {
                                if (response.d.data.telPhoneList != null && response.d.data.telPhoneList.length > 0) {
                                    response.d.data.telPhoneStr = response.d.data.telPhoneList.join(",");
                                } else {
                                    response.d.data.telPhoneStr = "";
                                }
                                self.formData = response.d.data;

                                self.getMallCategoryV2();

                                self.fileList = [];
                                if (self.formData.bannerList != null && self.formData.bannerList.length > 0) {
                                    self.formData.bannerList.forEach(element => {
                                        var file = {
                                            name: "",
                                            urlPath: element,
                                            url: formatImgUrl(element, 70, 70)
                                        };
                                        self.fileList.push(file);
                                    });
                                }
                                //规避 楼层默认0 导致显示楼层名称；
                                if ((self.formData.floorID == null || self.formData.floorID == 0) && self.isNullOrEmpty(self.formData.floorName)) {
                                    self.formData.floorID = null;
                                }
                                // if (self.formData.blockID != null && self.blockTypes) {
                                //     self.blockTypes.forEach(element => {
                                //         if (element.ID == self.formData.blockID) {
                                //             self.formData.blockName = element.Name;
                                //             self.floorTypes = _.cloneDeep(element.FloorList);
                                //         }
                                //     });
                                // }
                            } else {
                                self.$message.error(response.d.msg);
                            }
                        } else {
                            self.$message.error(response.e);
                        }
                    })
                    .catch(() => { });
            }
        },
        getBlockFloorList() {
            var self = this;
            GetBlockFloorList({})
                .then(response => {
                    if (response.m == 1) {
                        if (response.d.bizCode == 1 && response.d.data) {
                            // self.blockTypes = response.d.data.BlockList;
                            self.floorTypes = response.d.data.FloorList;
                            // if(self.formData!=null && self.formData.blockID!= null){
                            //     self.blockTypes.forEach(item =>{
                            //         if(item.ID == self.formData.blockID){
                            //             self.floorTypes = item.FloorList;
                            //         }
                            //     });
                            // }
                        } else {
                            self.$message.error(response.d.msg);
                        }
                    } else {
                        self.$message.error(response.e);
                    }
                })
                .catch(() => { });
        },
        getMallCategory() {
            var self = this;
            getMallCategoryList({})
                .then(response => {
                    if (response.m == 1) {
                        if (response.d.bizCode == 1 && response.d.data) {
                            self.commercialTypes = response.d.data;
                        } else {
                            self.$message.error(response.d.msg);
                        }
                    } else {
                        self.$message.error(response.e);
                    }
                })
                .catch(() => { });
        },
        getMallCategoryV2() {
            var self = this;
            getMallCategoryListV2({ Level: 2, ParentID: self.formData.commercialTypeID })
                .then(response => {
                    if (response.m == 1) {
                        if (response.d.bizCode == 1 && response.d.data) {
                            self.subCommercialTypes = response.d.data;
                        } else {
                            self.$message.error(response.d.msg);
                        }
                    } else {
                        self.$message.error(response.e);
                    }
                })
                .catch(() => { });
        },
        getShopThemeTagList() {
            var self = this;
            GetShopThemeTagList({ type: 6 })
                .then(response => {
                    if (response.m == 1) {
                        if (response.d.bizCode == 1 && response.d.data) {

                            self.themeCommercialTypes = [];
                            self.shopThemeTypes = [];
                            self.legendTypes = [];
                            self.categoryTagTypes = [];
                            const typeMappings = {
                                1: 'shopThemeTypes',
                                2: 'categoryTagTypes',
                                3: 'legendTypes',
                                5: 'themeCommercialTypes'
                            };

                            response.d.data.forEach(element => {
                                const type = typeMappings[element.type];
                                if (type) {
                                    self[type].push(element);
                                }
                            });
                            // response.d.data.forEach(element => {
                            //     switch (type) {
                            //         case 1:
                            //             self.shopThemeTypes.push(element);
                            //             break;
                            //         case 2:
                            //             self.categoryTagTypes.push(element);
                            //             break;
                            //         case 3:
                            //             self.legendTypes.push(element);
                            //             break;
                            //         case 5:
                            //             self.themeCommercialTypes.push(element);
                            //             break;
                            //         default:
                            //     }
                            // });
                        } else {
                            self.$message.error(response.d.msg);
                        }
                    } else {
                        self.$message.error(response.e);
                    }
                })
                .catch(() => { });
        },
        submitForm() {
            this.$refs.formData.validate(valid => {
                debugger;
                if (valid) {
                    this.formData.mallId = this.mallId;
                    var formData = { ...this.formData };
                    if (formData.telPhoneStr != null && formData.telPhoneStr != '') {
                        var phoneStr = formData.telPhoneStr.replace(/^,|,$/g, "");
                        formData.telPhoneList = phoneStr.split(",");
                    }
                    this.loading = true;

                    UpdateShopInfo(formData).then(res => {
                        if (res.m == 1) {
                            if (res.d.bizCode == 1) {
                                this.$message({
                                    message: "保存成功",
                                    type: "success",
                                    onClose: () => {
                                        this.$router.push(`shopList?mallid=${this.mallId}`);
                                    }
                                });
                            } else {
                                this.loading = false;
                                this.$message.error(res.d.msg);
                            }
                        } else {
                            this.loading = false;
                            this.$message.error(res.m);
                        }
                    });
                } else {
                    return false;
                }
            });
        },
        //判断是否为空字符或null
        isNullOrEmpty(value) {
            if (value == null || String.prototype.trim.call(value) === "") {
                return true;
            }
            else {
                return false;
            }
        },


    }
};
</script>
  