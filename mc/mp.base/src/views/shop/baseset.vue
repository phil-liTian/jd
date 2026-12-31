<template>
  <div class="mg-con-box wd-800">
    <el-form ref="rform" label-width="170px" size="large" :model="form" :rules="rules">
      <el-form-item label="商户名称" prop="name">
        <el-input v-model="form.name" maxlength="30" show-word-limit placeholder="请输入商户名称" clearable class="wd-400" @blur="nameBlurHandle"></el-input>
      </el-form-item>
      <el-form-item label="商户别名" prop="secondaryName">
        <el-input v-model="form.secondaryName" placeholder="请输入商户别名" maxlength="30" clearable class="wd-400"></el-input>
      </el-form-item>
      <el-form-item label="商户拼音" prop="pinyin">
        <el-input v-model="form.pinyin" placeholder="请输入商户拼音" clearable class="wd-400"></el-input>
        <el-button type="primary" class="mg-l-10" @click="getPinYinHandle">获取拼音</el-button>
      </el-form-item>
      <el-form-item label="商户自定义编号" prop="shopCode">
        <el-input v-model="form.shopCode" placeholder="请输入商户自定义编号" clearable class="wd-400"></el-input>
      </el-form-item>
      <el-form-item label="商户主数据系统ID" prop="thirdShopId">
        <el-input v-model="form.thirdShopId" placeholder="请输入商户主数据系统ID" clearable class="wd-400"></el-input>
      </el-form-item>
      <el-form-item label="营业状态" prop="businessStatus">
        <el-select class="wd-400" v-model="form.businessStatus" clearable placeholder="请选择营业状态" :disabled="isEdit">
          <el-option :value="1" label="装修中"></el-option>
          <el-option :value="2" label="营业中"></el-option>
          <el-option :value="3" label="暂停营业"></el-option>
          <el-option :value="4" label="闭店"></el-option>
        </el-select>
        <el-popover placement="top-start" width="500px" trigger="hover">
          <div>
            指商户营业状态，串联商户整个营业生命周期，从开店装修到退租闭店。

            <p>装修中：指商户尚未开业经营；</p>

            <p>营业中：指商户处于正常经营状态；</p>

            <p>暂停营业：指商户因特殊原因暂时停止营业，包括因疫情、节庆等状况暂时停止营业的情况；</p>

            <p>闭店：指商户彻底停止营业，如退租撤店、欠租关店等情况；</p>
          </div>
          <template #reference>
            <el-icon class="el-icon-question mg-l-10"><QuestionFilled /></el-icon>
          </template>
        </el-popover>
      </el-form-item>
      <el-form-item label="商户街区">
        <el-select class="wd-400" v-model="form.blockId" clearable filterable placeholder="请选择街区" @change="blockChangeHandle" @clear="blockClearHandle">
          <el-option :value="item.blockId" :label="item.name" v-for="item in oo.blockoptions" :key="item.id"> </el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="楼层及铺位号">
        <el-button type="primary" class="mg-b-10" @click="addFloorHandle">添加</el-button>
        <el-table :data="form.floorAndDoorNo" ref="multipleTable" stripe>
          <el-table-column prop="" label="楼层" width="">
            <template v-slot="scope">
              <el-select style="width: 100%" v-model="scope.row.floorId" clearable filterable placeholder="请选择楼层">
                <el-option :value="item.floorId" :label="item.name" v-for="item in oo.flooroptions" :key="item.id"> </el-option>
              </el-select>
            </template>
          </el-table-column>
          <el-table-column prop="doorNo" label="铺位号" width="">
            <template v-slot="scope">
              <el-input v-model="scope.row.doorNo" placeholder="请输入铺位号" clearable></el-input>
            </template>
          </el-table-column>
          <el-table-column>
            <template v-slot="scope">
              <el-button type="primary" class="mg-l-10" @click="deleteFloorHandle(scope.row)">删除</el-button>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label="地址" prop="address">
        <el-input v-model="form.address" placeholder="请输入商户名称" clearable class="wd-400"></el-input>
      </el-form-item>
      <el-form-item label="快速查询号" prop="searchNum">
        <el-input v-model="form.searchNum" show-word-limit placeholder="请输入商户名称" clearable class="wd-400"></el-input>
      </el-form-item>
      <el-form-item label="商户简介">
        <div class="wd-700 live-snippet2">
          <ckeditor
            :editor="editor"
            v-model="form.bizDesc"
            :config="editorConfig"
            @focus="onEditorFocus"
            @input="onEditorInput"
            @ready="onEditorReady"
          ></ckeditor>
        </div>
      </el-form-item>
      <el-form-item label="一级业态" prop="commercialTypeId">
        <el-select class="wd-400" v-model="form.commercialTypeId" clearable filterable placeholder="请选择一级业态" @change="categoryChangeHandle">
          <el-option :value="item.code" :label="item.name" v-for="item in oo.categoryoptions" :key="item.code"> </el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="二级业态" prop="subCommercialTypeId">
        <el-select class="wd-400" v-model="form.subCommercialTypeId" clearable filterable placeholder="请选择二级业态">
          <el-option :value="item.code" :label="item.name" v-for="item in oo.subcategoryoptions" :key="item.code"> </el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="商户类型" prop="shopType">
        <el-radio-group v-model="form.shopType">
          <el-radio :label="item.id" v-for="item in oo.shopoptions" :key="item.id">{{ item.name }}</el-radio>
        </el-radio-group>
      </el-form-item>

      <el-form-item label="租赁方式" prop="shopLeaseType">
        <el-select class="wd-400" v-model="form.shopLeaseType" clearable placeholder="请选择租赁方式">
          <el-option :value="1" label="固定租金"></el-option>
          <el-option :value="2" label="抽成比例"></el-option>
          <el-option :value="3" label="固定+抽成"></el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="营业时间" prop="businessHours">
        <el-input v-model="form.businessHours" placeholder="请输入营业时间" clearable class="wd-400"></el-input>
      </el-form-item>
      <el-form-item label="营业面积" prop="area">
        <el-input v-model="form.area" placeholder="请输入营业面积" class="wd-400">
          <template #append>平方米</template>
        </el-input>
      </el-form-item>
      <el-form-item label="商户logo " prop="logo">
        <div class="project-logo-item">
          <mcCropper @submit="uploadLogoHandle" :options="logooptions" :key="uploadlogkey" />
          <div>
            <p style="color: #909399; margin: 0px"></p>
          </div>
        </div>
      </el-form-item>
      <el-form-item label="商户头图" prop="photo">
        <mcCropper @submit="uploadImgHandle" :options="prooptions" :key="uploadimgkey" />
      </el-form-item>
      <el-form-item label="联系电话" prop="telPhoneList">
        <el-input v-model="form.phoneRemark" placeholder="号码说明" clearable class="wd-100"></el-input>
        <el-input v-model="form.phone" placeholder="区号-主号码#分机号" clearable class="wd-200 mg-l-10"></el-input>
        <el-button type="primary" class="mg-l-10" @click="addPhoneHandle">确认添加</el-button>
        <el-popover placement="top-start" width="400" trigger="hover">
          <div>
            <p>1.号码说明为选填。</p>
            <p>2.号码部分格式如下：</p>
            <p>情景1：固定电话：“区号-主号码#分机号”。若无区号或无分机号，则去掉此部分。如“区号-主号码”。</p>
            <p>情景2：手机：“手机号”（纯数字）</p>
          </div>
          <template #reference>
            <el-icon class="el-icon-question mg-l-10"><QuestionFilled /></el-icon>
          </template>
        </el-popover>

        <div style="width: 100%">
          <el-tag type="info" closable v-for="(item, index) in form.telPhoneList" :key="item.phone" class="mg-r-10" @close="removePhoneHandle(index)">
            {{ item.phoneRemark }}:{{ item.phone }}
          </el-tag>
        </div>
      </el-form-item>
      <el-form-item label="人均消费（元）" prop="perCost">
        <el-input v-model="form.perCost" placeholder="请输人均消费" clearable class="wd-400"></el-input>
      </el-form-item>
      <el-form-item label="排序权重" prop="weight">
        <el-input v-model="form.weight" placeholder="请输排序权重" clearable class="wd-400"></el-input>
      </el-form-item>
      <el-form-item label="点赞数" prop="praiseSum">
        <el-input v-model="form.praiseSum" placeholder="请输点赞数" clearable class="wd-400"></el-input>
      </el-form-item>
      <el-form-item label="标签" prop="tagList">
        <el-select v-model="form.tagList" placeholder="一级分类" class="wd-400" multiple>
          <el-option v-for="item in oo.tagoptions" :key="item.tagName" :label="item.tagName" :value="item.tagName" />
        </el-select>
        <el-button type="primary" class="mg-l-10" @click="setTagHandle">设置标签</el-button>
      </el-form-item>
      <el-form-item label="角标" prop="corner">
        <el-input v-model="form.corner" placeholder="请输入角标，不超过3个字" clearable class="wd-400" maxlength="3"></el-input>
      </el-form-item>
      <el-form-item label="角标底色" prop="cornerColor">
        <el-input v-model="form.cornerColor" placeholder="请选择角标底色" clearable class="wd-400 mg-r-10"></el-input>
        <el-color-picker v-model="form.cornerColor" />
      </el-form-item>

      <el-form-item label="卡优惠结束时间" prop="promotionEndTime">
        <el-date-picker v-model="form.promotionEndTime" type="datetime" placeholder="请选择卡优惠结束时间" class="wd-400" />
      </el-form-item>
      <el-form-item label="卡优惠" prop="promotionInfo">
        <el-input v-model="form.promotionInfo" :autosize="{ minRows: 2, maxRows: 4 }" type="textarea" placeholder="请输入" class="wd-400" />
      </el-form-item>

      <el-form-item class="mg-t-30">
        <el-button type="primary" @click="saveShopHandle">保存</el-button>
        <el-button plain @click="router.go(-1)">取消</el-button>
      </el-form-item>
    </el-form>
  </div>
  <el-dialog title="设置标签" v-model="isShowTagDialog" width="60%" @close="closeHandle">
    <el-dialog :title="isShowAddTagTitle" v-model="isShowAddTagDialog" width="30%" @close="closeHandle" append-to-body>
      <div class="mg-b-20">
        <el-form ref="rsearch" label-width="90px" size="large" :model="addtagform">
          <el-form-item label="标签名称">
            <el-input v-model="addtagform.tagName" placeholder="请输入标签名称" clearable class="wd-300"></el-input>
          </el-form-item>
        </el-form>
      </div>
      <template #footer class="dialog-footer">
        <el-button @click="isShowAddTagDialog = false">取消</el-button>
        <el-button type="primary" @click="confirmAddTagHandle">确认</el-button>
      </template>
    </el-dialog>

    <div class="mg-b-20">
      <el-form ref="rsearch" label-width="90px" size="large" :model="searchData">
        <el-row>
          <el-col :span="8">
            <el-form-item label="">
              <el-input v-model="searchData.tagName" placeholder="请输入标签名称" clearable></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="2">
            <el-form-item label="">
              <el-button type="primary" @click="searchTagHandle">搜索</el-button>
            </el-form-item>
          </el-col>
          <el-col :span="2">
            <el-form-item label="">
              <el-button type="primary" @click="addTagHandle">新建标签</el-button>
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
      <div class="mg-result-box">
        <el-table :data="table.pageData" ref="multipleTable" stripe v-loading="table.listLoading" @selection-change="selectionHandle">
          <el-table-column prop="id" label="编号" width=""></el-table-column>
          <el-table-column prop="tagName" label="标签名称" width=""></el-table-column>

          <el-table-column prop="operation" label="操作">
            <template v-slot="scope">
              <el-button type="text" size="small" @click="editTagHandle(scope.row)">编辑</el-button>
              <el-button type="text" size="small" @click="deleteTagHandle(scope.row)">删除</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <el-pagination
          v-show="table.total > 0"
          :total="table.total"
          :current-page="table.pageIndex"
          :page-size="table.pageSize"
          layout="total, prev, pager, next, jumper"
          @current-change="paginationFunc"
        />
      </div>
    </div>
    <template #footer class="dialog-footer">
      <el-button @click="isShowTagDialog = false">取消</el-button>
      <el-button type="primary" @click="confirmMapHandle">确认</el-button>
    </template>
  </el-dialog>

  <el-dialog title="温馨提示" v-model="isShowChangeDialog" width="40%" @close="closeHandle" center :close-on-click-modal="false" :show-close="false">
    <div style="line-height: normal">
      请确认商户主体是否发生变更，若商户主体发生变更，“点击确认主体变更”按钮后本条商户数据将自动处理为冻结、闭店且下架，同时跳转至新增商户页面；
    </div>
    <div style="line-height: normal">若商户主体未发生变更，点击“仅更名”按钮，可继续更名。</div>
    <template #footer class="dialog-footer">
      <el-button type="primary" @click="confirmChangHandle">确认主体变更</el-button>
      <el-button type="primary" @click="isShowChangeDialog = false">纯更名</el-button>
    </template>
    <el-link type="danger" :underline="false" class="el-link-tip"
      >注：冻结状态下，商户账号无法再登录、用户端不再展示该商户（无论展示状态是否为上架），且商户数据不可被接口查询或更改；
    </el-link>
  </el-dialog>
</template>
<script lang="ts">
import { defineComponent, reactive, onMounted, ref, toRefs } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useStore } from 'vuex'
import { ElMessage, ElMessageBox } from 'element-plus'
import { QuestionFilled } from '@element-plus/icons-vue'
import { mcCropper } from 'mc_cropper_v3'

import CKEditor from '@ckeditor/ckeditor5-vue'
import ClassicEditor from '@/components/InEditor/core/ckeditor'
import MyUploadAdapter from '@/components/InEditor/core/uploadadapter'

import _ from 'lodash'
import { getBaseData } from '@/api/project'
import { getBlockList, floorList, blockFloorList } from '@/api/configure'
import { getCategoryList, updateShopStatus, getTagList, addTag, deleteTag, getPinYin, saveShop, getTagSelect, getShop } from '@/api/shop'

import { parseFilePath, editorconfig } from '@/utils/index'

const initform = {
  name: '',
  secondaryName: '',
  pjName: '',
  pinyin: '',
  shopCode: '',
  thirdShopId: '',
  businessStatus: 2,
  blockId: '',
  blockName: '',
  floorAndDoorNo: [],
  address: '',
  searchNum: '',
  bizDesc: '',
  commercialTypeId: '',
  subCommercialTypeId: '',
  shopType: '',
  shopLeaseType: '',
  businessHours: '',
  area: '',
  logo: '',
  photo: '',
  phoneRemark: '',
  phone: '',
  telPhoneList: [],
  perCost: '',
  weight: '',
  praiseSum: '',
  tagList: [],
  corner: '',
  cornerColor: '#409eff',
  promotionEndTime: '',
  promotionInfo: '',
}
export default defineComponent({
  components: {
    ckeditor: CKEditor.component,
    QuestionFilled,
    mcCropper,
  },
  setup() {
    const store = useStore()
    const route = useRoute()
    const router = useRouter()
    const projectId = store.getters.projectId

    let shopid = route.query.id || ''

    let isEdit: boolean = shopid ? true : false

    const editor = ClassicEditor
    let refEditor = null
    let editorConfig = reactive(editorconfig)

    let onEditorReady = (editor: any) => {
      refEditor = editor

      //editor.ui.getEditableElement().parentElement.insertBefore(editor.ui.view.toolbar.element, editor.ui.getEditableElement())
      editor.plugins.get('FileRepository').createUploadAdapter = (loader: any) => {
        return new MyUploadAdapter(loader)
      }
    }

    let shopdetail = reactive({
      form: {
        projectId,
        name: '',
        secondaryName: '',
        pjName: '',
        pinyin: '',
        shopCode: '',
        thirdShopId: '',
        businessStatus: 2,
        blockId: '',
        blockName: '',
        floorAndDoorNo: [],
        address: '',
        searchNum: '',
        bizDesc: '',
        commercialTypeId: '',
        subCommercialTypeId: '',
        shopType: '',
        shopLeaseType: '',
        businessHours: '',
        area: '',
        logo: '',
        photo: '',
        phoneRemark: '',
        phone: '',
        telPhoneList: [],
        perCost: '',
        weight: '',
        praiseSum: '',
        tagList: [],
        corner: '',
        cornerColor: '#409eff',
        promotionEndTime: '',
        promotionInfo: '',
      },
    })

    let searchData = reactive({
      tagName: '',
    })

    let table = reactive({
      pageIndex: 1,
      pageSize: 10,
      total: 0,
      pageData: [],
      listLoading: true,
    })

    let rules = reactive({
      name: [{ required: true, message: '请填写商户名称', trigger: 'blur' }],
      pinyin: [{ required: true, message: '请填写商户拼音', trigger: 'blur' }],
      businessStatus: [{ required: true, message: '请选择营业状态', trigger: 'change' }],
      commercialTypeId: [{ required: true, message: '请选择一级业态', trigger: 'change' }],
      subCommercialTypeId: [{ required: true, message: '请选择二级业态', trigger: 'change' }],
    })

    //商户Logo
    let logooptions = reactive({
      //上传图片展示的样式
      uploadType: 'topBottom',
      //是否固定图片尺寸(固定图片尺寸后就会按比例裁剪，否则就自由裁剪)
      fixed: true,
      //说明
      maxSize: 4,
      content: '请上传宽、高1:1，最小宽度200PX,大小4M以内的图片。建议尺寸200PX*200PX。支持png/jpg/jpeg/gif格式，RGB模式。',
      // autoCrop: true,

      canMoveBox: true,
      autoCropWidth: 200,
      autoCropHeight: 200,
      initImgUrl: '',
    })
    let uploadlogkey = ref(Date.now())
    //上传商户Logo
    let uploadLogoHandle = (res: any) => {
      logooptions.initImgUrl = res.fullPath
      shopdetail.form.logo = res.filePath
      uploadlogkey.value = Date.now()
    }

    //商户头图
    let prooptions = reactive({
      //上传图片展示的样式
      uploadType: 'topBottom',
      fixed: true,
      //是否固定图片尺寸(固定图片尺寸后就会按比例裁剪，否则就自由裁剪)
      //说明
      maxSize: 4,
      content: '请上传宽、高125:94，最小宽度750PX,大小4M以内的图片。建议尺寸750PX*564PX。支持png/jpg/jpeg/gif格式，RGB模式。',
      // autoCrop: true,
      fixedNumber: [750, 564],
      canMoveBox: true,
      autoCropWidth: 750,
      autoCropHeight: 564,
      initImgUrl: '',
    })
    let uploadimgkey = ref(Date.now())

    //上传商户头图
    let uploadImgHandle = (res: any) => {
      prooptions.initImgUrl = res.fullPath
      shopdetail.form.photo = res.filePath
      uploadimgkey.value = Date.now()
    }

    let region = reactive({
      provinceList: [],
      cityList: [],
      districtList: [],
      firstOptions: [],
      secOptions: [],
      groupList: [],
    })

    const oo = reactive({
      flooroptions: [],
      blockoptions: [],
      categoryoptions: [],
      subcategoryoptions: [],
      shopoptions: [],
      tagoptions: [],
    })

    //查询街区
    let getBlockListHandle = async () => {
      let res: any = await getBlockList({ projectId })
      if (res.m == 1) {
        oo.blockoptions = res?.d?.data || []
      }
    }

    //获取商户类型
    let getBaseDataHandle = async () => {
      let res: any = await getBaseData({ code: 3 })
      if (res.m == 1) {
        oo.shopoptions = res.d.data || []
      }
    }

    //查询指定街区的楼层
    let blockFloorListHandle = async (blockID: number) => {
      let data = { projectId, blockID }
      let res: any = await blockFloorList(data)
      if (res.m == 1) {
        oo.flooroptions = res.d.data || []
      }
    }

    //选择街区
    let blockChangeHandle = (blockId: number) => {
      if (!blockId) {
        return
      }
      let o: any = oo.blockoptions.find((item: any) => item.blockId == blockId)
      shopdetail.form.blockName = o.name
      shopdetail.form.floorAndDoorNo = []
      blockFloorListHandle(blockId)
    }

    //清空商户街区
    let blockClearHandle = () => {
      floorListHandle()
    }

    //查询楼层
    let floorListHandle = async () => {
      let res: any = await floorList({ projectId })
      if (res.m == 1) {
        oo.flooroptions = res?.d?.data || []
      }
    }

    //添加楼层
    let addFloorHandle = () => {
      ;(shopdetail.form.floorAndDoorNo as any).push({
        doorNo: '',
        floorId: '',
        floorName: '',
      })
    }

    //删除楼层
    let deleteFloorHandle = (row: any) => {
      let { index } = row
      ;(shopdetail.form.floorAndDoorNo as any).splice(index, 1)
    }

    //获取一级业态
    let getCategoryListHandle = async (data = { projectId, code: 0 }) => {
      let res: any = await getCategoryList(data)
      if (res.m == 1) {
        if (data.code == 0) {
          oo.categoryoptions = res?.d?.data || []
        } else {
          shopdetail.form.subCommercialTypeId = ''
          oo.subcategoryoptions = res?.d?.data || []
        }
      }
    }

    //获取二级业态
    let categoryChangeHandle = (code: number) => {
      if (!code) {
        return
      }
      let data = { projectId, code }
      getCategoryListHandle(data)
    }

    //添加联系电话
    let addPhoneHandle = () => {
      let { phone, phoneRemark } = shopdetail.form
      if (phone && phoneRemark) {
        let item = { phone, phoneRemark }
        ;(shopdetail.form.telPhoneList as any).push(item)
      }
    }

    //移除电话
    let removePhoneHandle = (index: number) => {
      let { telPhoneList } = shopdetail.form
      telPhoneList.splice(index, 1)
    }

    let isShowTagDialog = ref(false)

    //查询标签列表
    let getTagListHandle = async () => {
      let { pageIndex, pageSize } = table

      table.listLoading = true
      let res: any = await getTagList({ ...searchData, pageIndex, pageSize, projectId })
      table.listLoading = false
      if (res.m == 1) {
        table.pageData = res?.d?.data?.list
        table.total = res?.d?.data?.totalCount
      }
    }

    //搜索标签列表
    let searchTagHandle = () => {
      table.pageIndex = 1
      getTagListHandle()
    }

    //标签分页
    let paginationFunc = (cur: number) => {
      table.pageIndex = cur
      getTagListHandle()
    }

    //设置标签
    let setTagHandle = () => {
      isShowTagDialog.value = true
      getTagListHandle()
    }

    let isShowAddTagDialog = ref(false)
    let isShowAddTagTitle = ref('新增标签')
    let addtagform = reactive({
      tagName: '',
      id: '',
      projectId,
    })

    //新增标签
    let addTagHandle = () => {
      addtagform.id = ''
      addtagform.tagName = ''
      isShowAddTagTitle.value = '新增标签'
      isShowAddTagDialog.value = true
    }

    //编辑标签
    let editTagHandle = (row: any) => {
      let { tagName, id } = row
      isShowAddTagDialog.value = true
      addtagform.tagName = tagName
      addtagform.id = id
      isShowAddTagTitle.value = '编辑标签'
    }

    //删除标签
    let deleteTagHandle = async (row: any) => {
      let { id } = row
      ElMessageBox.confirm('确定要删除该标签吗?', '温馨提示', {
        confirmButtonText: '确认',
        cancelButtonText: '取消',
      })
        .then(async () => {
          let res: any = await deleteTag({ id })
          if (res.m != 1) {
            return
          }
          let { bizCode, msg } = res?.d
          if (bizCode == 1) {
            ElMessage.success({
              message: '操作成功',
              type: 'success',
              duration: 1000,
              onClose: () => {
                getTagListHandle()
              },
            })
          } else {
            ElMessage({
              message: msg,
              type: 'error',
              duration: 1500,
            })
          }
        })
        .catch(() => {})
    }

    //获取标签下拉集合
    let getTagSelectHandle = async () => {
      let res: any = await getTagSelect({ projectId })
      if (res.m == 1) {
        oo.tagoptions = res?.d?.data || []
      }
    }

    //确认新增标签
    let confirmAddTagHandle = async () => {
      let { id } = addtagform
      let res: any = await addTag(addtagform)
      if (res.m == 1) {
        ElMessage.success({
          message: id ? '修改成功' : '新增成功',
          type: 'success',
          duration: 1000,
          onClose: () => {
            isShowAddTagDialog.value = false
            getTagListHandle()
            getTagSelectHandle()
          },
        })
      }
    }

    //获取拼音
    let getPinYinHandle = async () => {
      let { name: chinese } = shopdetail.form
      if (!chinese) {
        ElMessage({
          message: '请输入商户名称',
          type: 'warning',
          offset: 200,
        })
        return
      }
      let res: any = await getPinYin({ chinese })
      if (res.m == 1) {
        let data = res?.d?.data
        shopdetail.form.pinyin = data.join()
      }
    }

    const rform = ref(null)

    //保存商户
    let saveShopHandle = async () => {
      ;(rform as any).value.validate(async (rvalid: boolean) => {
        if (!rvalid) {
          return
        }

        let { floorAndDoorNo } = shopdetail.form
        let ids = floorAndDoorNo.map((item: any) => item.floorId)
        let setids = new Set(ids)
        if (setids.size !== ids.length) {
          ElMessage({
            message: '添加的楼层存在重复',
            type: 'warning',
            offset: 200,
          })
          return
        }

        let res: any = await saveShop(shopdetail.form)
        if (res.m != 1) {
          return
        }
        let { bizCode, msg } = res?.d
        if (bizCode == 1) {
          ElMessage.success({
            message: '保存成功',
            type: 'success',
            duration: 1000,
            onClose: () => {
              router.push({
                name: 'ShopList',
              })
            },
          })
        } else {
          ElMessage({
            message: msg,
            type: 'error',
            duration: 1500,
          })
        }
      })
    }

    let oname = ref('')
    // 获取商户
    let getShopHandle = async () => {
      let { id } = route.query
      if (!id) {
        return
      }
      let res: any = await getShop({ id })
      if (res.m == 1) {
        let data = res?.d?.data || {}
        let { name, logo, photo } = data
        if (logo) {
          logooptions.initImgUrl = parseFilePath(logo).prev
        }
        uploadlogkey.value = Date.now()
        if (photo) {
          prooptions.initImgUrl = parseFilePath(photo).prev
        }

        uploadimgkey.value = Date.now()
        shopdetail.form = data
        oname.value = name
      }
    }

    let isShowChangeDialog = ref(false)

    //编辑的时候商户名有修改，失焦触发
    let nameBlurHandle = (e: any) => {
      let value = e.target.value
      if (value != oname.value && shopid) {
        isShowChangeDialog.value = true
      }
    }

    //确认主体变更
    let confirmChangHandle = async () => {
      let data = { id: shopid, bizStatus: 2, businessStatus: 4, showStatus: 2 }
      let res: any = await updateShopStatus(data)
      if (res.m == 1) {
        isShowChangeDialog.value = false
        router.push({
          name: 'ShopDetail',
        })
        shopdetail.form = { ...initform, projectId }
      }
    }

    onMounted(async () => {
      await getBlockListHandle()
      await getTagSelectHandle()
      await getBaseDataHandle()
      await getCategoryListHandle()
      await floorListHandle()
      await getShopHandle()
    })

    return {
      editor,
      refEditor,
      editorConfig,
      onEditorReady,
      oo,
      router,
      uploadlogkey,
      logooptions,
      uploadLogoHandle,
      uploadimgkey,
      prooptions,
      uploadImgHandle,
      rform,
      region,
      blockChangeHandle,
      addFloorHandle,
      deleteFloorHandle,
      blockFloorListHandle,
      categoryChangeHandle,
      getPinYinHandle,
      saveShopHandle,
      blockClearHandle,
      addPhoneHandle,
      removePhoneHandle,
      isShowTagDialog,
      searchData,
      setTagHandle,
      searchTagHandle,
      isShowAddTagDialog,
      isShowAddTagTitle,
      deleteTagHandle,
      confirmAddTagHandle,
      getTagSelectHandle,
      addtagform,
      editTagHandle,
      addTagHandle,
      shopid,
      isEdit,
      ...toRefs(shopdetail),
      table,
      paginationFunc,
      rules,
      nameBlurHandle,
      isShowChangeDialog,
      confirmChangHandle,
    }
  },
})
</script>
<style lang="scss" scoped>
:deep(.isDelete-row) {
  display: none;
}
.tip-text {
  color: #606266;
}
.market-title {
  padding: 20px;
  font-size: 16px;
  color: #303133;
  line-height: 18px;
}
.project-logo-item {
  display: flex;
  .mccropper {
    width: 500px;
  }
}
:deep(.activity-uploader) {
  line-height: normal;
  .el-upload {
    border: 1px dashed #d9d9d9;
    border-radius: 6px;
    cursor: pointer;
    position: relative;
    overflow: hidden;
    &:hover {
      border-color: #409eff;
    }
    .el-icon.avatar-uploader-icon {
      font-size: 28px;
      color: #8c939d;
      width: 150px;
      height: 150px;
      line-height: 150px;
      text-align: center;
    }
  }
  .el-upload__tip {
    color: #c8c9cc;
  }
  .avatar {
    width: 150px;
    height: 150px;
    display: block;
  }
}
</style>
