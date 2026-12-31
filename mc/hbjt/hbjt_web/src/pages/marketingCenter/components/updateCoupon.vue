/**
* @author houmouren
* @description:优惠券编辑
* @date 2023-07-27 17:23:59
*/
<template>
  <div v-show="changeShow">
    <lz-dialog style="width: 1000px" v-model="changeShow" destroy-on-close title="编辑优惠券" @close="show = false">
      <el-form v-loading="updateBodyLoading" :model="coupon" label-position="right" label-width="250" ref="addCouponFormRef" :rules="rules" style="padding-right: 20px">
        <el-form-item label="优惠方式" prop="couponType">
          <el-select class="w300" placeholder="请选择优惠券种类" v-model.trim="coupon.couponType">
            <el-option v-for="item in couponTypeList" :key="item.value" :label="item.label" :value="item.value" />
          </el-select>
        </el-form-item>
        <el-form-item label="优惠券名称" prop="couponName">
          <el-input class="w300" v-clearEmoij v-model.trim="coupon.couponName" placeholder="请输入优惠券名称" maxlength="20" show-word-limit />
        </el-form-item>
        <el-form-item label="可用业态" prop="businessType">
          <el-select class="w300" placeholder="请选择业态" @change="goGetShopList" v-model.trim="coupon.businessType">
            <el-option v-for="item in businessTypeList" :key="item.id" :label="item.title" :value="item.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="可用商户" prop="useShopIds">
          <el-link type="primary" @click="ifAllTreeList = true">已选({{ coupon.useShopIds.length }})</el-link>
        </el-form-item>
        <el-form-item style="display: flex;" label="消费门槛" prop="min">
          <div>
            <el-radio-group>
              <el-radio>
                <span class="one-font-style-mr">满</span>
                <el-input-number
                  v-model.trim="coupon.min"
                  :min="0.00"
                  class="has-left"
                  :max="99999.99"
                  :precision="2"
                  :controls="false"
                  maxlength="8"
                  clearable
                  placeholder="请输入优惠券消费门槛" />
                <span class="one-font-style">元</span>
              </el-radio>
            </el-radio-group>
            <div>最多输入99999.99</div>
          </div>
        </el-form-item>
        <!-- description: 满减折扣 -->
        <el-form-item v-if="coupon.couponType === 0" label="满减面值" prop="discount">
          <div>
            <div class="center-horizontally">
              <span class="one-font-style-mr">减</span>
              <el-input-number
                v-model.trim="coupon.discount"
                class="has-left"
                :min="0"
                :max="coupon.min > 0 ? Math.floor(coupon.min) : 0"
                :precision="0"
                :controls="false"
                maxlength="5"
                clearable
                style="text-align: left"
                placeholder="请输入优惠券满减面值" />
              <span class="one-font-style">元</span>
              <div v-if="coupon.couponType === 0 && Number(coupon.min) * 0.5 < Number(coupon.discount)"><span style="color: red">请注意，优惠幅度已高于门槛一半！</span></div>
            </div>
            <div>
              优惠{{coupon.discount ? coupon.discount.toFixed(2) : 0}}元
            </div>
          </div>
        </el-form-item>
        <el-form-item v-if="coupon.couponType === 1" label="优惠券折扣" prop="onSale"><!-- -->
          <div>
            <div class="center-horizontally">
              <span class="one-font-style-mr">打</span>
              <el-input-number
                v-model.trim="coupon.onSale"
                class="has-left"
                min="3.0"
                max="9.9"
                :precision="1"
                :controls="false"
                maxlength="8"
                clearable
                placeholder="请输入折扣值" />
              <span class="one-font-style">折</span>
              <div v-if="coupon.couponType === 1 && Number(coupon.onSale) <= 5 "><span style="color: red">请注意，优惠幅度已高于门槛一半！</span></div>
            </div>
            <div>
              优惠{{(coupon.min - coupon.min * parseFloat(coupon.onSale / 10).toFixed(4)).toFixed(2)}}元
            </div>
          </div>

        </el-form-item>
        <!-- description: -->
        <!-- description: 发放方式 -->
        <el-form-item label="发放方式" prop="sendType">
          <div style="width: 100%">
            <el-radio-group style="width: 100%" v-model="coupon.sendType" @change="changeType">
              <el-radio :label=0>全部人群</el-radio>
              <el-radio :label=1>指定人群</el-radio>
              <el-text v-if="coupon.sendType === 1" @click="showPhone" class="link_btn" type="primary" tag="ins">{{ listQuery.successCount }}</el-text>
            </el-radio-group>
          </div>
          <!--          <div style="width: 100%">-->
          <!--            <el-select v-if="coupon.sendType === 1" v-model="coupon.crowdMode" class="m-2" placeholder="请选择" size="small">-->
          <!--              <el-option label="输入手机号" :value='1' />-->
          <!--              <el-option label="手机号批量导入" :value='2' />-->
          <!--            </el-select>-->
          <!--          </div>-->
          <div v-if="coupon.sendType !== 0" style=" display: flex; width: 100%; height: 100px; margin-top: 10px">
            <el-upload
              v-loading="updateLoading"
              ref="upload"
              style="width: 50%"
              :on-error="handleError"
              :http-request="handleUpload"
              :before-upload="beforeUpload"
              :on-remove="beforeRemove"
              :on-exceed="handleExceed"
              :multiple="false"
              :limit="1"
              :file-list="fileList"
              accept=".xls,.xlsx"
              :auto-upload="true">
              <template #trigger>
                <el-button type="primary">上传文件</el-button>
              </template>
              <el-link
                type="primary"
                size="small"
                href="https://jtminio.chudaoyi.com/hbjt-prod/20240520/【模板】手机号码批量导入.xlsx"
                class="link">下载模板
              </el-link>
              <template #tip>
                <div style="font-size: 10px">
                  说明：每次最多支持导入2000条数
                </div>
              </template>
            </el-upload>
          </div>
        </el-form-item>
        <!--        <el-form-item v-if="coupon.crowdMode === 1 && coupon.sendType !== 0" prop="phoneNumberStr">-->
        <!--          <el-input-->
        <!--            style="width: 400px;"-->
        <!--            :autosize="{ minRows: 4, maxRows: 4 }"-->
        <!--            v-model.trim="coupon.phoneNumberStr"-->
        <!--            placeholder="请输入手机号"-->
        <!--            type="textarea" />-->
        <!--          <div style="width: 100%">说明：输入需要发放用户的手机号码，号码之间用英文逗号隔开</div>-->
        <!--        </el-form-item>-->
        <!-- description: -->
        <el-form-item label="领券时间" prop="getStartTime" v-if="coupon.sendType === 0 && coupon.businessType !== 2">
          <div class="w300">
            <el-date-picker
              v-model="timeRange"
              type="datetimerange"
              range-separator="~"
              start-placeholder="领券开始日期"
              @change="receiveTime"
              value-format="YYYY-MM-DD HH:mm:ss"
              end-placeholder="领券结束日期"
            />
          </div>
        </el-form-item>
        <el-form-item label="发行张数" prop="total">
          <div>
            <el-radio-group v-model="totalOption" @change="totalChange">
              <el-radio :label="1">
                <span class="one-font-style-mr">限制</span>
                <el-input-number
                  v-model.trim="coupon.total"
                  :min="0"
                  :max="999999999"
                  :disabled="totalOption === 0 || coupon.sendType === 1"
                  :precision="0"
                  maxlength="8"
                  clearable
                  style="width: 200px"
                  placeholder="请输入数量" />
                <span class="one-font-style">张</span>
              </el-radio>
              <el-radio :label="0" :disabled="coupon.sendType === 1">
                不限制
              </el-radio>
            </el-radio-group>
          </div>
        </el-form-item>
        <el-form-item label="券有效期" prop="useType">
          <div>
            <el-radio-group v-model.trim="coupon.useType">
              <el-radio :label="0">领券后{{ coupon.useDays > 0 ? coupon.useDays : 'X' }}天失效</el-radio>
              <el-radio :label="1">指定时间点</el-radio>
            </el-radio-group>
          </div>
          <div style="width: 100%">
            <template
              v-if="coupon.useType === 0"
            >
              <el-input-number
                v-model.trim="coupon.useDays"
                class="has-left"
                min="1"
                max="999"
                :precision="0"
                :controls="false"
                maxlength="3"
                clearable
                placeholder="请输入天数" />
              <span class="one-font-style">天</span>
            </template>
            <el-date-picker
              v-model.trim="indate"
              type="datetimerange"
              range-separator="~"
              :disabled-date="disabledDate"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              @change="getTime"
              value-format="YYYY-MM-DD HH:mm:ss"
              v-else />
          </div>
        </el-form-item>
        <el-form-item label="使用限制范围" prop="goodsUseType">
          <div>
            <el-radio-group v-model="coupon.goodsUseType" @change="typeChage">
              <el-radio :label="0">无限制</el-radio>
              <template v-if="coupon.businessType === 1">
                <el-radio :label="1">品类</el-radio>
                <el-link
                  v-if="coupon.goodsUseType === 1"
                  style="margin: 0 20px 0 -20px;font-size: 12px"
                  type="primary"
                >已选{{ classifyPitch.length }}件
                </el-link>
                <el-radio :label="2">品牌</el-radio>
                <el-link
                  v-if="coupon.goodsUseType === 2"
                  style="margin: 0 20px 0 -20px;font-size: 12px"
                  type="primary"
                >已选{{ brandPitch.length }}件
                </el-link>
              </template>
              <el-radio :label="3" v-if="coupon.businessType !== 4">指定商品</el-radio>
              <el-link
                v-if="coupon.goodsUseType === 3 && coupon.businessType !== 4"
                style="margin: 0 20px 0 -20px;font-size: 12px"
                type="primary"
              >已选{{ gooodsPitch.length }}件
              </el-link>
            </el-radio-group>
          </div>
        </el-form-item>
        <el-form-item>
          <div style="width: 100%"
          >
            <template v-if="coupon.businessType === 1">
              <div v-show="coupon.goodsUseType === 1">
                <el-row
                  class="advertising-put-in-window"
                  :style="{ boxShadow: `var(--el-box-shadow-lighter)` }">
                  <el-col :span="12" class="put-in-window-row-half has-line">
                    <el-scrollbar class="grid-content ep-bg-purple" height="400px" style="margin-top: 20px">
                      <el-tree
                        :data="goodsCategoryList"
                        ref="goodsCategoryTree"
                        node-key="id"
                        highlight-current
                        accordion
                        @node-click="categoryClick"
                        :props="{ label: 'name', children: 'childNode' }"
                      />
                    </el-scrollbar>
                  </el-col>
                  <el-col :span="12" class="put-in-window-row-half">
                    <el-scrollbar class="put-in-window-scroll" height="400px">
                      <el-tag
                        v-for="(item, index) in classifyPitch"
                        :key="item.id"
                        closable
                        size="medium"
                        style="width: 100%;margin: 5px 0;height:30px;justify-content: space-between"
                        @close='closeTag(item, index)'>
                        {{ item.name }}
                      </el-tag>
                      <div style="text-align: center" v-if="classifyPitch.length < 1">暂无数据</div>
                    </el-scrollbar>
                  </el-col>
                </el-row>
              </div>
              <div v-if="coupon.goodsUseType === 2">
                <el-row
                  class="advertising-put-in-window"
                  :style="{ boxShadow: `var(--el-box-shadow-lighter)` }">
                  <el-col :span="12" class="put-in-window-row-half has-line">
                    <div class="center-horizontally">
                      <el-input
                        v-clearEmoij
                        v-model.trim="brandText"
                        placeholder="请输入品牌名称"
                        maxlength="30"
                        clearable />
                      <el-button @click="getGoodsBrandLists()" style="margin-left: 10px" type="primary" size="small">查询</el-button>
                    </div>

                    <el-scrollbar
                      :infinite-scroll-delay="1000"
                      infinite-scroll-distance="20px"
                      height="400"
                      style="margin-top: 20px"
                    >
                      <el-tree
                        :data="brandTree"
                        ref="brandTrees"
                        node-key="id"
                        highlight-current
                        accordion
                        @node-click="brandPitchClick"
                        :props="{ label: 'value', children: 'childNode' }"
                      />
                      <div class="center-all" v-if="page.total > 0 && page.total > brandTree.length">
                        <el-button type="text" @click="getGoodsBrandLists(1)" class="">加载更多...</el-button>
                      </div>
                    </el-scrollbar>
                  </el-col>
                  <el-col :span="12" class="put-in-window-row-half">
                    <div class="grid-content ep-bg-purple-light">
                      <div>
                        <el-tabs stretch="false">
                          <el-scrollbar class="put-in-window-scroll" height="400px">
                            <el-tag
                              v-for="(item, index) in brandPitch"
                              :key="item"
                              closable
                              size="medium"
                              style="width: 100%;margin: 5px 0;height:30px;justify-content: space-between"
                              @close='closeTag(item, index)'>
                              {{ item.value }}
                            </el-tag>
                            <div style="text-align: center" v-if="brandPitch.length < 1">暂无数据</div>
                          </el-scrollbar>
                        </el-tabs>
                      </div>
                    </div>
                  </el-col>
                </el-row>
              </div>
            </template>

            <div style="margin-left: -100px" v-if="coupon.goodsUseType === 3">
              <el-row
                class="advertising-put-in-window"
                :style="{ boxShadow: `var(--el-box-shadow-lighter)` }">
                <el-col :span="8" class="put-in-window-row-half has-line">
                  <el-input v-clearEmoij v-model="shopText1" placeholder="请输入门店名称" maxlength="30" show-word-limit />
                  <el-scrollbar class="grid-content ep-bg-purple" height="400px" style="margin-top: 20px">
                    <el-tree
                      :data="checkedNodes"
                      ref="shopTrees1"
                      node-key="id"
                      highlight-current
                      empty-text="请先选择可用商户"
                      accordion
                      :filter-node-method="shopTreesNodes1"
                      @node-click="nodeClick"
                      :props="{ label: 'name', children: 'childNode' }"
                    />
                  </el-scrollbar>
                </el-col>
                <el-col :span="8" class="put-in-window-row-half has-line">
                  <div style="display: flex;align-items: center">
                    <el-input v-clearEmoij v-model.trim="goodsPageParams.goodsName" placeholder="请输入商品名称/ID" clearable maxlength="30" />
                    <el-button size="small" type="primary" @click="goodsPageParams.pageNo = 1;getSupermarketLists(1)" style="margin-left: 10px">查询</el-button>
                  </div>
                  <el-scrollbar v-loading="goodsShowLodaing" class="grid-content ep-bg-purple" height="400px" style="margin-top: 20px">
                    <el-tree
                      :data="goodsTree"
                      node-key="value"
                      ref="goodsTreeRef"
                      highlight-current
                      :empty-text="tempNode.id ? (goodsPageParams.goodsName === '' ? '请输入内容后查询' : '暂无数据') : '请选择店铺'"
                      accordion
                      @node-click="nodeGoodsClick"
                      :props="{ label: 'goodsTitle', children: 'childNode' }"
                    />
                    <div class="center-all" v-if="goodsPageParams.total > 0 && goodsPageParams.total > goodsTree.length">
                      <el-button type="text" @click="goodsPageParams.pageNo++; getSupermarketLists()" class="">加载更多...</el-button>
                    </div>
                  </el-scrollbar>
                </el-col>

                <el-col :span="8" class="put-in-window-row-half">
                  <div class="grid-content ep-bg-purple-light">
                    <div>
                      <el-tabs stretch="false">
                        <el-scrollbar class="put-in-window-scroll" height="400px">
                          <el-tag
                            v-for="(item, index) in gooodsPitch"
                            :key="item"
                            closable
                            size="medium"
                            style="min-width: 100%;margin: 5px 0;height:30px;justify-content: space-between"
                            @close='closeTag(item, index)'>
                            {{ `${item.goodsTitle}（${item.goodsCode}）` }}
                          </el-tag>
                          <div style="text-align: center" v-if="gooodsPitch.length < 1">暂无数据</div>
                        </el-scrollbar>
                      </el-tabs>
                    </div>
                  </div>
                </el-col>
              </el-row>
            </div>
          </div>
        </el-form-item>
        <el-form-item prop="useGoodsIds">
          <el-input v-model="coupon.useGoodsIds" v-show="false" />
        </el-form-item>
        <el-form-item label="单一批次每个用户最多可领取" prop="maxGetLimit" v-if="coupon.sendType === 0">
          <div style="display: flex; align-items: center">
            <el-radio-group v-model="maxGetLimitRadio" @change="maxLimitChange">
              <el-radio :label="1">
                <span class="one-font-style-mr">限制</span>
                <el-input-number
                  v-model.trim="coupon.maxGetLimit"
                  min="0"
                  :disabled="maxGetLimitRadio === 0"
                  :max="coupon.total"
                  :precision="0"
                  maxlength="8"
                  clearable
                  style="text-align: left;width: 200px"
                  placeholder="请输入数量" />
                <span class="one-font-style">次</span>
              </el-radio>
              <el-radio :label="0">
                不限制
              </el-radio>
            </el-radio-group>

          </div>
        </el-form-item>

        <el-form-item label="成本分摊比例" prop="costType">
          <el-radio-group v-model="coupon.costType">
            <el-radio :label="1">不分摊</el-radio>
            <el-radio :label="2">分摊</el-radio>
          </el-radio-group>
          <div style="width: 100%;margin-bottom: 20px">
            <!-- description: 不分摊 -->
            <template v-if="coupon.costType === 1">
              <el-select style="width: 120px" v-model="coupon.costId1">
                <el-option v-for="item in costOption" :label="item.label" :value="item.value" :key="item.value" />
              </el-select>
              <span class="m20">:</span>
              <el-input-number
                v-clearEmoij
                :min="0"
                :max="100"
                :precision="0"
                v-model="coupon.costId1Ratio"
                :disabled="coupon.costType === 1"
                :controls="false"
                clearable
                placeholder="请输入比例"
                show-word-limit />
              <span class="one-font-style">%</span>

            </template>
            <!-- description: 分摊-->
            <template v-if="coupon.costType === 2">
              <div>
                <el-select style="width: 120px" v-model="coupon.costId1">
                  <template v-for="item in costOption" :key="item.value">
                    <el-option :label="item.label" :value="item.value" :disabled="item.value === coupon.costId2" />
                  </template>
                </el-select>
                <span class="m20">:</span>
                <el-input-number
                  v-clearEmoij
                  :min="0"
                  :max="100"
                  :precision="0"
                  :controls="false"
                  v-model="coupon.costId1Ratio"
                  clearable
                  placeholder="请输入比例"
                  show-word-limit />
                <span class="one-font-style">%</span>
              </div>

              <div>
                <el-select style="width: 120px" v-model="coupon.costId2">
                  <el-option v-for="item in costOption" :label="item.label" :value="item.value" :key="item.value" :disabled="item.value === coupon.costId1" />
                </el-select>
                <span class="m20">:</span>
                <el-input-number
                  v-clearEmoij
                  :min="0"
                  :max="100"
                  :disabled="true"
                  v-model="coupon.costId2Ratio"
                  :controls="false"
                  :precision="0"
                  clearable
                  placeholder="请输入比例"
                  show-word-limit />
                <span class="one-font-style">%</span>
              </div>
            </template>
          </div>
        </el-form-item>

        <el-form-item label="核销方式" prop="checkType">
          <el-select v-model="coupon.checkType">
            <el-option label="线上" :value="1" />
            <el-option label="线下" :value="2" />
          </el-select>
        </el-form-item>

        <el-form-item label="优惠券使用说明" prop="explain">
          <el-input
            style="width: 400px"
            maxlength="500"
            v-model="coupon.instructions"
            v-clearEmoij
            show-word-limit
            type="textarea" />
        </el-form-item>

      </el-form>
      <template #footer>
        <span style="display: flex; justify-content: center">
          <el-button type="primary" v-debounce @click="saveSetting(addCouponFormRef, 2)">提交审核</el-button>
          <el-button type="primary" v-debounce @click="saveSetting(addCouponFormRef, 1)">保存</el-button>
          <el-button @click="show = false">取消</el-button>
        </span>
      </template>
    </lz-dialog>

    <!-- description: 选择门店-->
    <lz-dialog title="选择商户" destroy-on-close v-model="ifAllTreeList" style="width: 1000px">
      <div style="height: 500px;display: flex">
        <el-card style="flex: 1">
          <div style="display: flex;align-items: center">
            <el-text class="mx-1" style="width: 60px">名称：</el-text>
            <el-input v-clearEmoij v-model.trim="shopText" placeholder="请输入服务区/门店名称" maxlength="30" clearable />
          </div>
          <el-scrollbar max-height="450px" v-loading="shopListLoading">
            <el-tree
              ref="shopTrees"
              :data="allShopList"
              show-checkbox
              :props="{ label: 'name', children: 'childNode' }"
              :expand-on-click-node="true"
              :default-checked-keys="ids"
              node-key="id"
              :filter-node-method="shopTreesNodes"
              @check="check"
            />
          </el-scrollbar>
        </el-card>
        <el-card style="flex: 1;margin-left: 10px">
          <div style="display: flex;align-items: center">
            <el-text class="mx-1" style="width: 60px">名称：</el-text>
            <el-input v-clearEmoij v-model.trim="shopName" placeholder="请输入门店名称" clearable maxlength="30" />
            <el-button size="small" type="primary" @click="searchShop" style="margin-left: 10px">查询</el-button>
          </div>
          <div style="display: flex;justify-content: right;margin: 10px 0;">
            <el-button type="text" @click="clearAll()" size="mini" style="margin-left: 20px">全部清除</el-button>
          </div>
          <el-scrollbar max-height="450px" class="el-s">
            <div v-for="(item, index) in checkedNodes" :kay="index" :key="index">
              <el-tag
                size="large"
                closable
                style="margin: 5px 0;width: 100%;justify-content: space-between"
                @close="delItem(item.id, index)"
                v-if="item.show">
                <div style="display: flex;align-items: center;justify-content: space-between"
                >
                  <div>{{ item.name }}</div>
                </div>
              </el-tag>
            </div>

          </el-scrollbar>
        </el-card>
      </div>
      <div
        class="dialog-footer"
        style="margin-top: 20px">
        <el-button @click="ifAllTreeList = false">取消</el-button>
        <el-button type="primary" @click="configShopList">确定</el-button>
      </div>

    </lz-dialog>

    <!-- description: 上传手机号结果-->
    <lz-dialog title="结果" destroy-on-close v-model="showPhonePop">
      <div class="mt10">
        <span>成功<span>{{listQuery.successCount}}</span>条，
          <template v-if="showThis">
            失败<span>{{listQuery.failCount}}</span>条，
          </template>
          列表如下：</span>
      </div>
      <el-table :data="listAllShow" element-loading-text="正在查询中。。。" border fit highlight-current-row>
        <el-table-column align="center" label="手机号" prop="phoneNumber" />
        <el-table-column align="center" label="失败原因" prop="reason">
          <template v-slot="scope">
            {{scope.row.reason === 5 ? '--' : scope.row.reason === 1 ? '格式错误' : scope.row.reason === 2 ? '号码重复' : '--'}}
          </template>
        </el-table-column>
      </el-table>
      <pagination
        :total="listQuery.total"
        v-model:current-page="listQuery.pageNo"
        v-model:page-size="listQuery.pageSize"
        @pagination="getPageList()" />
      <div
        class="dialog-footer"
        style="margin-top: 20px">
        <el-button type="primary" @click="showPhonePop = false">确定</el-button>
      </div>

    </lz-dialog>
  </div>
</template>·

<script lang="ts" setup>
import { computed, reactive, ref, watch } from 'vue';
import { getAllCategories } from '@/api/check';
import { saveCoupon, getSupermarketList, shopTree, getGoodsBrandList, importPhone, getCouponInfoById, getCouponRelevance, redactCoupon } from '@/api/coupon';
import type { FormInstance, FormRules } from 'element-plus';
import { ElMessage, ElTree, UploadInstance } from 'element-plus';

const props: any = defineProps({
  show: {
    type: Boolean,
    default: false,
  },
  id: {
    type: String,
    default: '',
  },

});
const addCouponFormRef = ref<FormInstance>();
const emit = defineEmits(['update:show', 'refresh']);

// ------------------------------------------>起始处 description：变量
const fileList:any = reactive([]);
const upload = ref<UploadInstance>();

// 添加的优惠券对象
const coupon = reactive<any>({
  couponType: 0, // 优惠券类型，0是满减券，1是折扣券B
  couponName: '', // 优惠券名称
  getStartTime: '', // 领券开始时间
  getEndTime: '', // 领券截至时间
  businessType: 1, //  可用业态 1：自营便利店 3：能源加油站
  shopId: undefined, // 可用商户 门店 的shopid
  min: 0, // 最少消费金额才能使用优惠券-消费门槛
  discount: 0, // 满减面值
  onSale: 0.00, // 折扣值
  sendType: 0, // 0：全部人群， 除了0就存指定人群的id
  total: 0, // 优惠券发放张数，如果是0，则是无限量
  limit: 0, // 用户领券限制数量，如果是0，则是不限制；默认是1，限领一张.
  useType: 0, // 有效时间限制，如果是0，则基于领取时间的有效天数days；如果是1，则start_time和end_time是优惠券有效期；
  useDays: undefined, // 基于领取时间的有效天数days。
  useStartTime: '', // 可用开始时间
  useEndTime: '', // 可用结束时间
  couponStatus: undefined, // 优惠券状态，如果是0则是正常可用；如果是1则是过期; 如果是2则是下架。
  goodsUseType: 0, // 商品限制类型，如果0则全商品，如果是1则是类目限制，如果是2则是商品限制。
  everydayGetLimit: 0, // 每个用户单日最多可领取数量 0不限制
  maxGetLimit: 0, // 单一批次每个用户最多领取 0不限制
  costType: 1, // 成本归属 1：不分摊 2：分摊
  costId1: 1, // 分摊的id1
  costId2: 2, // 分摊的id2
  costId1Ratio: 100, // 分摊的id1的比率
  costId2Ratio: 0, // 分摊的id2的比率
  checkType: 1, // 核销方式 1：线上 2：线下
  instructions: '', // 说明
  useShopIds: [], // 可用商户的list
  useGoodsIds: [], // 如果选择了除了0以外的范围就把idlist传入这个字段
  btnType: 0, // 1点击的保存按钮， 2点击的提交审核
  crowdMode: 1, //  指定人群时选择输入手机号的方式
  phoneCount: 0,
  phoneNumberStr: '',
  sendTempCode: '',
});
const updateLoading = ref(false);
const timeRange:any = ref('');
// 优惠券类型选择数据
const couponTypeList = reactive([
  {
    value: 0,
    label: '满减券',
  },
  {
    value: 1,
    label: '折扣券',
  }]);
const availableMerchantOptions = reactive([
  {
    value: null,
    label: '请选择可使用门店',
  },
  {
    value: 0,
    label: '自营便利店',
  },
  {
    value: 1,
    label: '能源便利店',
  }]);
const list = reactive([]);

const ifAllTreeList = ref(false);
const shopName = ref('');

const businessTypeList = reactive([
  {
    id: 1,
    title: '自营便利店',
  },
  {
    id: 2,
    title: '能源加油站',
  }, {
  //   id: 3,
  //   title: '充电桩',
  // }, {
    id: 101,
    title: '能源便利店',
  }
]);

// ------>起始处 description:商品选择
const checkedNodes: any = reactive([]);
// ======>结束处 description:商品选择

const totalOption = ref(1); // 0不限制，1：限制
const maxGetLimitRadio = ref(1);

const indate:any = ref([]);
const costOption = reactive([
  {
    value: 1,
    label: '交投实业',
  }, {
    value: 2,
    label: '交投商业',
  }, {
    value: 3,
    label: '能源公司',
  },
]);

// ------>起始处 description:使用限制：品类
const goodsCategoryList = reactive<Array<any>>([]);// 品类源列表
const classifyPitch:any[] = reactive([]);
// ======>结束处 description:使用限制：品类

// ------>起始处 description:使用限制：品牌
const brandTree:any[] = reactive([]);
const brandOptions: any = reactive([]);
const brandObj:any = reactive({});
const brandPitch:any[] = reactive([]);
// ======>结束处 description:使用限制：品牌

// ------>起始处 description:获取选取数据
const goodsCategoryObj = reactive<any>({});

// ======>结束处 description:获取选取数据

// ------>起始处 description:获取门店
const allShopList: any = reactive<Array<any>>([]);
const chooseIds: any = reactive([]);
const ids: any = reactive([]);

// ======>结束处 description:获取门店

// ==========================================>结束处 description：变量

// ------>起始处 description:根据服务区店铺获取商品列表
const goodsShopTree:any[] = reactive([]);
const goodsTree:any[] = reactive([]);
const gooodsPitch:any[] = reactive([]);
const tempNode:any = reactive({});
const goodsParams:any = reactive({
  pageNo: 1,
  pageSize: 30,
});
const goodsPageParams:any = reactive({
  goodsName: '',
  pageNo: 1,
  pageSize: 20,
  status: 3,
  total: 0,
});
const goodsShowLodaing = ref(false);
const shopId = ref(0);
const goodsObj:any = reactive({});

const pageParams = reactive<any>({
  pageNo: 1,
  pageSize: 10,
  total: 0,
});
/**
 * @description: 获取商品接口
 * @date: 2023-08-07 15:46:15
 * @params:
 */
function getSupermarketLists(type:number) {
  if (goodsPageParams.goodsName === '') {
    return;
  }
  goodsShowLodaing.value = true;
  const param = {
    ...goodsPageParams,
    shopId: shopId.value,
  };
  getSupermarketList(param).then((res:any) => {
    if (res.data.errno === 0) {
      if (type === 1) {
        goodsTree.length = 0;
      }
      goodsPageParams.total = res.data.data.total;
      if (res.data.data.records.length > 0) {
        goodsTree.push(...res.data.data.records);
        goodsTree.forEach((item:any) => {
          item.shopId = shopId.value;
        });
      } else {
        goodsPageParams.pageNo -= 1;
      }
      goodsShowLodaing.value = false;
    }
  }).catch(() => {
    goodsShowLodaing.value = false;
  });
}

function clearTree() {
  allShopList.length = 0;
  checkedNodes.length = 0;
  coupon.useShopIds.length = 0;
  goodsTree.length = 0;
  gooodsPitch.length = 0;
  coupon.useGoodsIds.length = 0;
  ids.length = 0;
}
/**
 * @description: 获取门店下拉列
 * @date: 2023-08-03 15:43:00
 * @params:
 */
const shopListLoading = ref(false);
function getShopList(type:number, clear = true) {
  shopListLoading.value = true;
  shopTree({
    shopType: type,
  }).then((res:any) => {
    if (clear) {
      clearTree();
    }

    allShopList.push(...[{
      childNode: [...res.data.data],
      id: '1s',
      name: '店铺',
    }]);
    Object.assign(goodsShopTree, res.data.data);
    shopListLoading.value = false;

    allShopList[0].childNode.forEach((item:any) => {
      if (item.childNode == null) {
        item.disabled = true;
      }
    });
  }).catch(() => {
    shopListLoading.value = false;
  });
}

/**
 * @description: 根据业态获取商户
 * @date: 2023-08-22 20:45:00
 * @params:
 */

function goGetShopList(e:any) {
  // {
  //   id: 1,
  //     title: '自营便利店',
  // },
  // {
  //   id: 2,
  //     title: '能源加油站',
  // },
  coupon.businessType = e;
  if (e === 1) {
    getShopList(2);
  } else {
    getShopList(1);
  }

  if(e === 4) {
    getShopList(1);
    coupon.checkType = 2;
    coupon.goodsUseType = 0;
  }
}

/**
 * @description: 点击节点
 * @date: 2023-08-07 15:55:12
 * @params:
 */
function nodeClick(e:any) {
  if (tempNode.id === e.id) {
    return;
  }
  goodsTree.length = 0;
  goodsPageParams.total = 0;
  Object.assign(tempNode, e);
  goodsPageParams.pageNo = 1;
  shopId.value = e.id;
}
/**
 * @description: 点击节点-商品
 * @date: 2023-08-07 15:55:12
 * @params:
 */
function nodeGoodsClick(e: any) {
  gooodsPitch.push(e);
  const tempArr = [...new Set(gooodsPitch)];
  gooodsPitch.length = 0;
  gooodsPitch.push(...tempArr);
}
// ======>结束处 description:根据服务区店铺获取商品列表

// 使用范围-品牌
const brandText:any = ref('');
const brandTrees:any = ref<InstanceType<typeof ElTree>>();

// 可用商品
const shopText = ref('');
const shopTrees:any = ref<InstanceType<typeof ElTree>>();
watch(shopText, (val) => {
  shopTrees.value!.filter(val);
});
watch(coupon, (val:any) => {
  if (coupon.costType === 2) {
    coupon.costId2Ratio = 100 - coupon.costId1Ratio;
  } else {
    coupon.costId1Ratio = 100;
    coupon.costId2Ratio;
  }
});
function changeType(e:any) {
  coupon.sendType = e;
  addCouponFormRef.value?.clearValidate('sendType');
  if (coupon.sendType === 0) {
    coupon.total = 1;
    maxGetLimitRadio.value = 1;
  }
  if (coupon.sendType === 1) {
    maxGetLimitRadio.value = 0;
  }
}

function shopTreesNodes(value: any, data: any) {
  if (!value) return true;
  return data.name?.indexOf(value) !== -1;
}

// ------------------------------------------>起始处 description：函数

function ilterRow(val: any) {
  const newDate = new Date().getTime();
  const selectDate = new Date(val).getTime();
  if (newDate > selectDate) {
    return '已发布';
  }
  return '待发布';
}

// 文件超出个数限制时的钩子
function handleExceed(files: any) {
  console.log('1');
  // $message.warning(
  //   `只能选择 ${1} 个文件导入，共选择了 ${files.length + fileList.length} 个文件`,
  // );
}

function beforeUpload(file: any) {
  const acceptList = ['xlsx', 'xls'];
  const fileType = file.name.split('.').pop().toLowerCase();
  if (acceptList.indexOf(fileType) === -1) {
    ElMessage.error('只能上传xls/xlsx格式的文件！');
    return false;
  }
}
function handleError() {
  // updateLoading = false;
  console.log('伟大时代阿松大数据恢复到·1');
}

function chaifenStr() {
  const aaaaa = 'sssss,asdsad,ffasd,gggasds,ggcxsx,dasafgkasdf.';
  const aaa = aaaaa.split(',');
}

/**
 * @description: 领券时间
 * @date: 2023-07-31 16:57:08
 * @params:
 */
function receiveTime(e: any) {
  console.log(timeRange);
  if (e !== null) {
    coupon.getStartTime = e[0].toString();
    coupon.getEndTime = e[1].toString();
  } else {
    coupon.getStartTime = '';
    coupon.getEndTime = '';
  }
  if (new Date(coupon.getStartTime).getTime() > new Date(coupon.useStartTime).getTime()) {
    coupon.useStartTime = coupon.getStartTime;
    indate.value[0] = coupon.getStartTime;
  }
}

const changeShow:any = computed({
  get() {
    return props.show;
  },
  set(val: number) {
    emit('update:show', val);
  },
});

/**
 * @description: 有效期限制时间
 * @date: 2023-08-01 09:26:45
 * @params:e
 */
function getTime(e: any) {
  if (e !== null) {
    coupon.useStartTime = e[0].toString();
    coupon.useEndTime = e[1].toString();
  } else {
    coupon.useStartTime = '';
    coupon.useEndTime = '';
  }
}

/**
 * @description: 获取品类
 * @date: 2023-07-29 10:46:17
 * @params:
 */
function getClassify() {
  const param = {
    pageNo: 1,
    pageSize: 10000,
    goodsType: 2,
  };
  getAllCategories(param).then((res) => {
    if (res.data.errno === 0) {
      Object.assign(goodsCategoryList, res.data.data);
      goodsCategoryList.forEach((item) => {
        goodsCategoryObj[item.id] = item.name;
      });
    }
  });
}

/**
 * @description: 获取选中的品类ids
 * @date: 2023-08-04 16:54:37
 * @params:
 */
function categoryClick(e: any) {
  classifyPitch.push(e);
  const tempArr = [...new Set(classifyPitch)];
  classifyPitch.length = 0;
  classifyPitch.push(...tempArr);
}

/**
 * @description: 获取选中的品牌ids
 * @date: 2023-08-04 16:54:37
 * @params:
 */
function brandPitchClick(e:any) {
  brandPitch.push(e);
  const tempArr = [...new Set(brandPitch)];
  brandPitch.length = 0;
  brandPitch.push(...tempArr);
}

/**
 * @description: 点击单选
 * @date: 2023-08-04 15:32:46
 * @params:
 */
function check(data: any, allData: any) {
  console.log(allData);
  checkedNodes.length = 0;
  ids.length = 0;
  allData.checkedNodes.forEach((item:any) => {
    if (item.type === 4) {
      item.show = true;
      checkedNodes.push(item);
      ids.push(item.id);
    }
  });
}
function delItem(id:number, index:number) {
  checkedNodes.splice(index, 1);
  shopTrees.value.setChecked(id, false, true);

  ids.forEach((item:any, idx:number) => {
    if (item === id) {
      return ids.splice(idx, 1);
    }
  });
  const tempArr:any[] = gooodsPitch.filter((item:any) => item.shopId !== id);
  gooodsPitch.length = 0;
  gooodsPitch.push(...tempArr);
}
/**
 * @description: 确认选中店铺
 * @date: 2023-08-04 16:29:34
 * @params:
 */
function configShopList() {
  coupon.useShopIds = [...ids];
  ifAllTreeList.value = false;
  addCouponFormRef.value?.validateField('useShopIds');
}

const goodsCategoryTree:any = ref<InstanceType<typeof ElTree>>();
const goodsTreeRef:any = ref<InstanceType<typeof ElTree>>();

/**
 * @description: 删除选中的标签
 * @date: 2023-08-04 17:10:26
 * @params:
 */
function closeTag(id:any, index:number) {
  switch (coupon.goodsUseType) {
    case 1:
      // classifyPitch
      // goodsCategoryTree
      classifyPitch.splice(index, 1);
      // goodsCategoryTree.value.setChecked(id, false, true);
      break;
    case 2:
      // brandPitch
      // brandTrees
      brandPitch.splice(index, 1);
      // brandTrees.value.setChecked(id, false, true);

      break;
    case 3:
      // gooodsPitch
      // goodsTreeRef
      gooodsPitch.splice(index, 1);
      // goodsTreeRef.value.setChecked(id, false, true);
      break;
    default:
      break;
  }
}

/**
 * @description: 更改适用范围
 * @date: 2023-08-04 17:17:23
 * @params:
 */
function typeChage() {
  coupon.useGoodsIds.length = 0;
}

/**
 * @description: 保存优惠券
 * @date: 2023-08-04 18:04:21
 * @params:
 */
function saveSetting(formEl: FormInstance | undefined, type: number) {
  if (!formEl) return;
  formEl.validate((valid, fields) => {
    if (valid) {
      switch (coupon.goodsUseType) {
        case 1: // 品类
          Object.assign(coupon.useGoodsIds, classifyPitch.map((item:any) => item.id));
          break;
        case 2: // 品牌
          Object.assign(coupon.useGoodsIds, brandPitch.map((item:any) => item.id));
          break;
        case 3: // 指定商品
          Object.assign(coupon.useGoodsIds, gooodsPitch.map((item:any) => item.id));
          break;
        default:
          break;
      }
      // coupon.phoneNumberStr = coupon.phoneNumberStr.split(',');
      // if (coupon.sendType === 0) { // 全部人群
      //   coupon.phoneNumberStr = [];
      // }
      coupon.btnType = type;
      coupon.costId2Ratio = (coupon.costId2Ratio / 100).toFixed(2);
      coupon.costId1Ratio = (coupon.costId1Ratio / 100).toFixed(2);
      coupon.onSale = (coupon.onSale / 10).toFixed(2);

      redactCoupon(coupon).then((res) => {
        if (res.data.errno === 0) {
          ElMessage.success('保存成功');
          emit('refresh');
          changeShow.value = false;
          formEl.resetFields();
        }
      });
    } else {
      console.log('error submit!', fields);
    }
  });
}

/**
 * @description: 改变发行张数
 * @date: 2023-08-05 11:24:15
 * @params:
 */
function totalChange(e: any) {
  totalOption.value === 0 ? coupon.total = undefined : false;
}

/**
 * @description: 改变但一批次最多领取
 * @date: 2023-08-05 11:24:15
 * @params:
 */
function maxLimitChange(e: any) {
  maxGetLimitRadio.value === 0 ? coupon.maxGetLimit = undefined : false;
}

const page:any = reactive({
  pageNo: 1,
  pageSize: 20,
  total: 0,
});
/**
 * @description: 获取品牌
 * @date: 2023-08-07 15:21:45
 * @params:
 */
function getGoodsBrandLists(type:number) {
  if (brandText.value === '') {
    return;
  }
  brandTree.length = 0;
  if (type === 1) {
    page.pageNo += 1;
  } else {
    page.pageNo = 1;
  }
  getGoodsBrandList({
    brandName: brandText.value,
    ...page,
  }).then((res:any) => {
    if (res.data.errno === 0) {
      page.total = res.data.data.total;
      if (type === 1 && res.data.data.records.length > 0) {
        brandTree.push(...res.data.data.records);
      } else {
        brandTree.length = 0;
        if (type === 1) {
          page.pageNo -= 1;
        }
        brandTree.push(...res.data.data.records);
      }
    }
  });
}
function getArrayByName(lists:any, keyWord:string) {
  const result = [];
  for (const key in list) {
    if ((lists[key].name).indexOf(keyWord) >= 0) {
      lists[key].show = true;
    } else {
      lists[key].show = false;
    }
  }
}

function searchShop() {
  getArrayByName(checkedNodes, shopName.value);
}

// ==========================================>结束处 description：函数

// ------>起始处 description:所有的树图查询
/**
 * @description: 节点过滤
 * @date: 2023-08-04 15:31:33
 * @params:
 */

// 使用范围-指定商品-商铺
const shopText1 = ref('');
const shopTrees1:any = ref<InstanceType<typeof ElTree>>();
watch(shopText1, (val) => {
  shopTrees1.value!.filter(val);
});
function shopTreesNodes1(value: any, data: any) {
  if (!value) return true;
  return data.name.indexOf(value) !== -1;
}
// ======>结束处 description:所有的树图查询

// ------>起始处 description：form校验

/**
 * @description: 指定商户
 * @date: 2023-08-05 16:43:13
 * @params:
 */
function validateUseShopIds(rule: any, value: any, callback: any) {
  if (coupon.useShopIds.length < 1) {
    callback(new Error('请选择可用商户'));
    return;
  }
  callback();
}

// ------>起始处 description：校验
// 表情校验
function verify(value: any) {
  const patt = /[\ud800-\udbff][\udc00-\udfff]/g; // 检测utf16字符正则
  if (patt.test(value)) {
    return true;
  }
  return false;
}

const phoneList:any = reactive([]);
// 自定义优惠方式验证
function validatePhoneNumberStr(rule: any, value: any, callback: any) {
  phoneList.length = 0;
  if (coupon.sendType === 0) { // 全部人群
    callback();
  // } else if (coupon.phoneNumberStr === '') {
  //   callback(new Error('请输入指定人群手机号'));
  // } else {
  //   phoneList.push(...coupon.phoneNumberStr.split(','));
  //   let errStr:any[] = [];
  //   const phone = /^1[3-9]\d{9}$/;
  //   phoneList.forEach((item:any, index:number) => {
  //     if (!phone.test(item)) {
  //       errStr.push(item.toString());
  //     }
  //     if (phoneList.some((it:string, idx:number) => it === item && idx !== index)) {
  //       errStr.push(phoneList.filter((it:string, idx:number) => it === item && idx !== index)[0].toString());
  //     }
  //   });
  //   errStr = [...new Set(errStr)];
  //   coupon.phoneCount = phoneList.length - errStr.length;
  //
  //   if (errStr.length > 0) {
  //     callback(new Error(`${errStr.join(',')}:以上号码有误或重复，请修正`));
  //   } else {
  //     callback();
  //   }
  } else if (fileList.length < 1) {
    callback(new Error('请上传指定人群号码文件'));
  }
  callback();
}

function validateSendType(rule: any, value: any, callback: any) {
  if (coupon.sendType !== 0) {
    console.log(fileList);

    if (coupon.total && coupon.sendType === 1 && coupon.sendTempCode === '') {
      callback();
      console.log('---------sssss-----234-----sssss');
    } else if (fileList.length < 1) {
      callback(new Error('请上传文件'));
    }
  }
  callback();
}

function validateUseType(rule: any, value: any, callback: any) {
  if (coupon.useType === 0) {
    if (coupon.useDays === undefined || coupon.useDays < 1) {
      callback(new Error('请输入天数'));
    }
  } else if (coupon.useStartTime === '' || coupon.useEndTime === '') {
    callback(new Error('请输入时间范围'));
  }
  callback();
}

function validateGoodsType(rule: any, value: any, callback: any) {
  switch (coupon.goodsUseType) {
    case 1: // 品类
      classifyPitch.length < 1 ? callback(new Error('请选择品类')) : false;
      break;
    case 2: // 品牌
      brandPitch.length < 1 ? callback(new Error('请选择品牌')) : false;
      break;
    case 3: // 指定商品
      gooodsPitch.length < 1 ? callback(new Error('请选择商品')) : false;
      break;
    default:
      break;
  }
  callback();
}

function validateMaxGetLimit(rule: any, value: any, callback: any) {
  if (maxGetLimitRadio.value === 0) {
    callback();
  } else if (coupon.maxGetLimit === undefined || coupon.maxGetLimit < 1) {
    callback('请输入数量');
  }
  callback();
}

function validateTotal(rule: any, value: any, callback: any) {
  console.log(totalOption);
  if (totalOption.value === 0) {
    callback();
  } else if (coupon.total === undefined || coupon.total < 1) {
    callback('请输入数量');
  } else {
    coupon.maxGetLimit > coupon.total ? coupon.maxGetLimit = coupon.total : null;
  }
  callback();
}
function validateDiscount(rule: any, value: any, callback: any) {
  if (coupon.discount >= coupon.min) {
    callback(new Error('满减面值不能大于或等于消费门槛'));
  }
  callback();
}

// ======>结束处 description：校验
const rules = reactive({
  couponType: [
    { required: true, message: '优惠方式不能为空', trigger: ['blur', 'change'] },
  ],
  couponName: [
    { required: true, message: '优惠券名称不能为空', trigger: ['blur', 'change'] },
  ],
  getStartTime: [
    { required: true, message: '领券时间不能为空', trigger: ['blur'] },
  ],
  businessType: [
    { required: true, message: '可用业态不能为空', trigger: ['blur', 'change'] },
  ],
  useShopIds: [
    { required: true, validator: validateUseShopIds, trigger: ['blur', 'change'] },
  ],
  min: [
    { required: true, message: '消费门槛不能为空', trigger: ['blur', 'change'] },
  ],
  discount: [
    { required: true, validator: validateDiscount, trigger: ['blur', 'change'] },
  ],
  onSale: [
    { required: true, message: '优惠券折扣不能为空', trigger: ['blur', 'change'] },
  ],
  sendType: [
    { required: true, validator: validateSendType, trigger: ['blur', 'chagne'] },
  ],
  total: [
    { required: true, validator: validateTotal, trigger: ['change'] },
  ],
  useType: [
    { required: true, validator: validateUseType, trigger: ['blur', 'change'] },
  ],
  goodsUseType: [
    { required: true, message: '限制范围不能为空', trigger: ['blur', 'change'] },
  ],
  maxGetLimit: [
    { required: true, validator: validateMaxGetLimit, trigger: ['blur', 'change'] },
  ],
  useGoodsIds: [
    { required: true, validator: validateGoodsType, trigger: ['blur', 'change'] },
  ],
  costType: [
    { required: true, message: '使用限制范围不能为空', trigger: ['blur', 'change'] },
  ],
  checkType: [
    { required: true, message: '核销方式不能为空', trigger: ['blur', 'change'] },
  ],

  // phoneNumberStr: [
  //   { required: true, validator: validatePhoneNumberStr, trigger: ['blur'] },
  // ],
});
// ======>结束处 description：form校验

// ------>起始处 description:手机号结果
const listAll:any[] = reactive([]);// 源数据
const listAllShow:any[] = reactive([]);// 展示数据
const showPhonePop = ref(false);

const listQuery:any = reactive({
  total: 0,
  pageNo: 1,
  pageSize: 10,
  failCount: 0,
  successCount: 0,
});
function getPageList() {
  listAllShow.length = 0;
  listAllShow.push(...listAll.filter((item, index) => (listQuery.pageNo - 1) * listQuery.pageSize <= index && index < listQuery.pageNo * listQuery.pageSize));
}

const showThis = ref(false);

function beforeRemove(file: any) {
  ElMessage.success('删除成功');
  listAll.length = 0;
  listQuery.failCount = 0;
  listQuery.successCount = 0;
  listQuery.total = 0;
  coupon.total = 0;
  fileList.length = 0;
  coupon.sendTempCode = '';
}

// 自定义上传
const handleUpload = (file: any) => {
  updateLoading.value = true;

  const fileData = new FormData();
  fileData.append('file', file);
  importPhone(file).then((res:any) => {
    ElMessage.success('上传成功');
    listAll.length = 0;
    listQuery.failCount = 0;
    listQuery.successCount = 0;
    listQuery.total = 0;
    coupon.total = 0;
    fileList.length = 0;
    coupon.sendTempCode = '';

    listAll.push(...res.data.data.failList);
    listAll.push(...res.data.data.successList.map((item:any) => ({
      phoneNumber: item,
      reason: 5,
    })));
    listQuery.failCount = res.data.data.failCount;
    listQuery.successCount = res.data.data.successCount;

    coupon.total = listQuery.successCount;
    showThis.value = true;
    fileList.length = 0;
    fileList.push(file);
    coupon.sendTempCode = res.data.data.uuid;
    getPageList();
    addCouponFormRef.value?.clearValidate('sendType');
  }).catch((res) => {
    upload.value!.clearFiles();
    ElMessage.error(res.data.errmsg);
  }).finally(() => {
    updateLoading.value = false;
  });
};

function showPhone() {
  if (listQuery.successCount > 0) {
    showPhonePop.value = true;
  }
}

// ======>结束处 description:手机号结果

// ------------------------------------------>起始处 description:修改新增
const updateBodyLoading:any = ref(false);

/**
 * @description: 根据优惠券id获取信息
 * @date: 2023-08-10 15:04:00
 * @params:
 */
function getCouponRelevanceList() {
  getCouponRelevance({
    couponId: props.id,
  }).then((res:any) => {
    const request = res.data.data;
    if (request.classifyList && request.classifyList.length > 0) {
      Object.assign(classifyPitch, request.classifyList.map((item:any) => ({
        id: item.categoryId,
        name: item.categoryName,
      })));
    }
    if (request.brandScopeList && request.brandScopeList.length > 0) {
      Object.assign(brandPitch, request.brandScopeList.map((item:any) => ({
        id: item.brandId,
        value: item.brandName,
      })));
    }
    if (request.designatedGoodsList && request.designatedGoodsList.length > 0) {
      Object.assign(gooodsPitch, request.designatedGoodsList.map((item:any) => ({
        id: item.goodsId,
        goodsCode: item.goodsCode,
        goodsSkuId: item.goodsSkuId,
        goodsTitle: item.goodsTitle,
        shopId: item.shopId,
      })));
    }
    checkedNodes.push(...request.shopList.map((item:any) => ({
      id: item.shopId,
      name: item.shopName,
      serviceId: item.serviceAreaId,
      serviceAreaName: item.serviceAreaName,
      show: true,
    })));
  });
}

/**
 * @description: 获取详情
 * @date: 2023-08-08 16:57:54
 * @params:
 */
function getInfo() {
  updateBodyLoading.value = true;
  getCouponInfoById({
    couponId: props.id,
  }).then((res:any) => {
    const resTemp = res.data.data;
    Object.assign(coupon, resTemp.couponInfo);
    if (coupon.businessType === 1) {
      getShopList(2, false);
    } else {
      getShopList(1, false);
    }
    if (resTemp.phoneList && resTemp.phoneList.length > 0) {
      listAll.push(...resTemp.phoneList);
    }
    coupon.phoneCount = listAll.length;
    listQuery.total = listAll.length;
    listQuery.successCount = listAll.length;
    if (resTemp.shopIds && resTemp.shopIds.length > 0) {
      coupon.useShopIds.push(...resTemp.shopIds);
      ids.push(...resTemp.shopIds);
    }

    coupon.costId2Ratio = Number(coupon.costId2Ratio) * 100;
    coupon.costId1Ratio = Number(coupon.costId1Ratio) * 100;

    coupon.onSale = (coupon.onSale * 10).toFixed(1);
    timeRange.value = [coupon.getStartTime, coupon.getEndTime];
    indate.value = [coupon.useStartTime, coupon.useEndTime];

    getPageList();
    updateBodyLoading.value = false;
  }).catch((res) => {
    console.log(res);
    updateBodyLoading.value = false;
  });
}
function disabledDate(time:Date) {
  return time.getTime() < new Date(coupon.getStartTime).getTime();
}

function clearAll() {
  checkedNodes.length = 0;
  shopTrees.value.setCheckedKeys([]);
  gooodsPitch.length = 0;
  coupon.useShopIds = [];
  ids.length = 0;
}
// ==========================================>结束处 description:修改新增

onMounted(() => {
  chaifenStr();
  getClassify();
  getCouponRelevanceList();
  getInfo();
});

</script>

<style scoped lang="scss">
.m20 {
  margin: 10px;
}

.mt10{
  margin-bottom: 10px;
}
.w300 {
  width: 300px;
}

.addNew_btn {
  display: flex;
  margin: 10px 20px 20px 10px;
}

:deep(input::-webkit-outer-spin-button),
:deep(input::-webkit-inner-spin-button) {
  -webkit-appearance: none !important;
  margin: 0;
}
:deep(.el-scrollbar__view){
  min-width: 100%;
  width: fit-content;
}
:deep(.el-scrollbar){
  height: auto;
}
.link {
  margin: -2px 0 0 30px;
}

.link_btn {
  margin-left: -20px;
  line-height: 20px;
  cursor: pointer;

}

.advertising-put-in-window {
  padding: 10px;

  .put-in-window-row-half {
    padding: 10px;
  }

  .has-line {
    border-right: 2px solid #ccc;
  }

}

.has-left {
  :deep(.el-input__inner) {
    text-align: left;
  }
}

.one-font-style {
  margin: 0 10px;
  color: #1C50AB;

}

.one-font-style-mr {
  margin-right: 10px;
  color: #1C50AB;
}

.pos-abs {
  position: absolute;
}
.pos-rlt {
  position: relative;
}
//水平居中
.center-horizontally {
  display: flex;
  align-items: center;
}
//垂直居中
.centre-horizontal {
  display: flex;
  flex-direction: column;
  align-items: center;
}
//水平垂直居中
.center-all {
  display: flex;
  align-items: center;
  justify-content: center;
}
//底部对齐
.bottom-align {
  display: flex;
  align-items: baseline;
}
</style>
