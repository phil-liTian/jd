<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>查询</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form :model="formData" ref="dataForm" label-width="160px">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="商户名称：" prop="ShopNameDesc">
                  <div @click="handleSelectShopData(1)">
                    <el-input v-model="formData.ShopNameDesc" :readonly="true" placeholder="请选择商户" suffix-icon="el-icon-arrow-down"></el-input>
                  </div>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="商户状态：" prop="ShopStatus">
                  <el-select v-model="formData.ShopStatus" clearable placeholder="请选择" style="width: 100%">
                    <el-option v-for="(item, index) in ShopStatusList" :key="index" :label="item.label" :value="item.value"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="买单业务状态：" prop="Status">
                  <el-select v-model="formData.Status" clearable placeholder="请选择" style="width: 100%">
                    <el-option v-for="(item, index) in StatusList" :key="index" :label="item.label" :value="item.value"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="微信收款能力状态：" prop="payWxStatus">
                  <el-select v-model="formData.payWxStatus" clearable placeholder="请选择" style="width: 100%">
                    <el-option v-for="(item, index) in PayWxStatusList" :key="index" :label="item.label" :value="item.value"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="支付宝收款能力状态：" prop="payAliStatus">
                  <el-select v-model="formData.payAliStatus" clearable placeholder="请选择" style="width: 100%">
                    <el-option v-for="(item, index) in PayAliStatusList" :key="index" :label="item.label" :value="item.value"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button type="primary" @click="handleSearch">查询</el-button>
              <el-button type="default" @click="handleResetForm('dataForm')">重置</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>

      <div class="mg-box-title">
        <h1>买单商户列表</h1>
        <div class="act" v-if="isHasEdit">
          <el-button type="primary" icon="el-icon-download" @click="downLoadCode(tableData.data[0], true)">批量导出买单二维码</el-button>
          <el-button type="primary" plain @click="showMiniCodeDialog">设置买单码扫码打开环境</el-button>
          <el-button type="primary" plain @click="showMallPayDialog">支付宝项目付配置</el-button>
        </div>
      </div>

      <div class="mg-con-box">
        <el-table v-loading="tableData.loading" :data="tableData.data" style="width: 100%">
          <el-table-column prop="ShopID" label="商户ID" width="140"></el-table-column>
          <el-table-column prop="ShopName" label="商户名称" width="300"></el-table-column>
          <el-table-column prop="CommercialTypeName" label="业态" width="100"></el-table-column>
          <el-table-column prop="ShopStatusDesc" label="商户状态" width="120"></el-table-column>
          <el-table-column prop="CanUseDesc" label="微信收款能力状态" width="140"></el-table-column>
          <el-table-column prop="AliPayCanUseDesc" label="支付宝收款能力状态" width="140"></el-table-column>
          <el-table-column prop="StatusDesc" show-overflow-tooltip label="买单业务状态" width="120" :render-header="renderHeader"></el-table-column>
          <el-table-column fixed="right" label="操作" min-width="200">
            <template v-if="isHasEdit" slot-scope="scope">
              <el-link type="primary" v-if="scope.row.CanUse || scope.row.AliPayCanUse" @click="downLoadCode(scope.row, false)" style="margin-right: 10px"
                >买单二维码下载</el-link
              >
              <el-link type="primary" v-if="scope.row.Status == 2 || scope.row.Status == 3" @click="editMPayShopInfo(scope.row)">停止业务</el-link>
              <el-link type="primary" v-if="scope.row.Status == 4" @click="editMPayShopInfo(scope.row)">恢复业务</el-link>
            </template>
          </el-table-column>
        </el-table>

        <pagination
          v-show="tableData.total > 0"
          :total="tableData.total"
          :page.sync="tableData.pageIndex"
          :limit.sync="tableData.pageSize"
          :autoScroll="false"
          @pagination="paginationFunc"
          :layout="'total, sizes, prev, pager, next'"
        />
      </div>

      <el-dialog class="loadingDialog" title="买单二维码下载" :visible.sync="dialogCodeVisible" :close-on-click-modal="false" width="1000px">
        <el-form label-width="140px">
          买单二维码样式： <span style="color: red">(上次选择样式{{ lastSelectModeType == 1 ? '一' : lastSelectModeType == 2 ? '二' : '三' }})</span>
          <p style="padding: 15px 0">导出物料素材将按真实信息（项目名称、商户名称、商户icon等）自动生成，以下仅做样式示例</p>
          <el-radio-group style="display: block" v-model="modeType">
            <el-row :gutter="24">
              <el-col :span="8">
                <div class="m-tpl-box">
                  <div class="m-tpl-inner" @click="handleSelectModeType('1')">
                    <div class="m-tpl-one">
                      <div class="tpl-one-header">
                        <div class="tpl-one-header-inner">
                          <div class="s-title">
                            <img v-if="selectDefaultData.ShopLogo" :src="selectDefaultData.ShopLogo" alt="" :style="selectDefaultData.ImgStyle" />
                            <span
                              v-if="selectDefaultData.ShortShopName"
                              class="s-name"
                              :style="selectDefaultData.TextStyle"
                              v-html="selectDefaultData.ShortShopName"
                            ></span>
                          </div>
                          <div class="concat-icon">
                            <span class="concat-icon-line"></span>
                            <span class="concat-icon-line"></span>
                          </div>
                          <div class="m-title">
                            <img v-if="selectDefaultData.MallLogo" :src="selectDefaultData.MallLogo" alt="" />
                            <span v-if="selectDefaultData.MallName" class="m-name">{{ selectDefaultData.MallName }}</span>
                          </div>
                        </div>
                      </div>
                      <div class="tpl-one-body">
                        <img class="scan-title" src="/@pic/sp_mall/73dcl30f-1e1a-4a18-910a-10aa2cd3d4e9.png" alt="" />
                        <div class="scan-box">
                          <template v-if="selectDefaultData.ShopLogo">
                            <vue-qr
                              v-if="selectDefaultData.CodeUrl"
                              :logoMargin="5"
                              :logoCornerRadius="12"
                              :logoSrc="selectDefaultData.ShopLogo + '?cache'"
                              :text="selectDefaultData.CodeUrl"
                              :size="300"
                              :correctLevel="3"
                            ></vue-qr>
                          </template>
                          <template v-else>
                            <vue-qr
                              v-if="selectDefaultData.CodeUrl"
                              :logoMargin="5"
                              :logoCornerRadius="12"
                              :text="selectDefaultData.CodeUrl"
                              :size="300"
                              :correctLevel="3"
                            ></vue-qr>
                          </template>
                        </div>
                      </div>
                      <div class="tpl-one-footer">
                        <img
                          v-if="selectDefaultData.CanUse && selectDefaultData.AliPayCanUse"
                          src="/@pic/sp_mall/76d5l962-76c1-4165-bef0-7ecc4c4a9f2f.png"
                          alt=""
                        />
                        <img v-else-if="selectDefaultData.CanUse" src="/@pic/sp_mall/77d1l178-86d5-4c94-aed0-20f81548a591.png" alt="" />
                        <img v-else-if="selectDefaultData.AliPayCanUse" src="/@pic/sp_mall/7dd4l3b3-b027-4eee-bfeb-287e0a4998f8.png" alt="" />
                      </div>
                    </div>
                    <div class="m-tpl-one m-tpl--hide" id="captureId1">
                      <div class="tpl-one-header">
                        <div class="tpl-one-header-inner">
                          <div class="s-title">
                            <img v-if="selectData.ShopLogo" :src="selectData.ShopLogo" alt="" :style="selectData.ImgStyle" />
                            <span v-if="selectData.ShortShopName" class="s-name" :style="selectData.TextStyle" v-html="selectData.ShortShopName"></span>
                          </div>
                          <div class="concat-icon">
                            <span class="concat-icon-line"></span>
                            <span class="concat-icon-line"></span>
                          </div>
                          <div class="m-title">
                            <img v-if="selectData.MallLogo" :src="selectData.MallLogo" alt="" />
                            <span v-if="selectData.MallName" class="m-name">{{ selectData.MallName }}</span>
                          </div>
                        </div>
                      </div>
                      <div class="tpl-one-body">
                        <img class="scan-title" src="/@pic/sp_mall/73dcl30f-1e1a-4a18-910a-10aa2cd3d4e9.png" alt="" />
                        <div class="scan-box">
                          <template v-if="selectData.ShopLogo">
                            <vue-qr
                              v-if="selectData.CodeUrl"
                              :logoMargin="5"
                              :logoCornerRadius="12"
                              :logoSrc="selectData.ShopLogo + '?cache'"
                              :text="selectData.CodeUrl"
                              :size="300"
                              :correctLevel="3"
                            ></vue-qr>
                          </template>
                          <template v-else>
                            <vue-qr
                              v-if="selectData.CodeUrl"
                              :logoMargin="5"
                              :logoCornerRadius="12"
                              :text="selectData.CodeUrl"
                              :size="300"
                              :correctLevel="3"
                            ></vue-qr>
                          </template>
                        </div>
                      </div>
                      <div class="tpl-one-footer">
                        <img
                          v-if="selectDefaultData.CanUse && selectDefaultData.AliPayCanUse"
                          src="/@pic/sp_mall/76d5l962-76c1-4165-bef0-7ecc4c4a9f2f.png"
                          alt=""
                        />
                        <img v-else-if="selectDefaultData.CanUse" src="/@pic/sp_mall/77d1l178-86d5-4c94-aed0-20f81548a591.png" alt="" />
                        <img v-else-if="selectDefaultData.AliPayCanUse" src="/@pic/sp_mall/7dd4l3b3-b027-4eee-bfeb-287e0a4998f8.png" alt="" />
                      </div>
                    </div>
                  </div>
                  <div class="radio-label" :class="{ 'radio-label--active': modeType == 1 }">
                    <el-radio label="1">样式一</el-radio>
                    <p style="font-size: 12px; margin-top: 10px">*建议模板，有建议买单流程引导，样式美观</p>
                  </div>
                </div>
              </el-col>
              <el-col :span="8">
                <div class="m-tpl-box">
                  <div class="m-tpl-inner" @click="handleSelectModeType('2')">
                    <div class="m-tpl-two">
                      <div class="tpl-two-header">
                        <div class="tpl-two-header-inner">
                          <div class="s-title">
                            <img v-if="selectDefaultData.ShopLogo" :src="selectDefaultData.ShopLogo" alt="" :style="selectDefaultData.ImgStyle" />
                            <span
                              v-if="selectDefaultData.ShortShopName"
                              class="s-name"
                              :style="selectDefaultData.TextStyle"
                              v-html="selectDefaultData.ShortShopName"
                            ></span>
                          </div>
                        </div>
                      </div>
                      <div class="tpl-two-body">
                        <img class="scan-title" src="/@pic/sp_mall/70d8l1db-6237-42cf-b101-d7979e6a0ce5.png" alt="" />
                        <div class="scan-box">
                          <div class="scan-box-title">
                            <template v-if="selectDefaultData.CanUse && selectDefaultData.AliPayCanUse">
                              <img src="/@pic/sp_mall/71del2d4-0470-4f8c-9171-9462627abc84.png" />
                              <img src="/@pic/sp_mall/79d0l971-b35f-4cee-9d6d-c4bcf5612358.png" />
                              <span>微信/支付宝扫码</span>
                            </template>
                            <template v-else-if="selectDefaultData.CanUse">
                              <img src="/@pic/sp_mall/71del2d4-0470-4f8c-9171-9462627abc84.png" />
                              <span>微信扫码</span>
                            </template>
                            <template v-else-if="selectDefaultData.AliPayCanUse">
                              <img src="/@pic/sp_mall/79d0l971-b35f-4cee-9d6d-c4bcf5612358.png" />
                              <span>支付宝扫码</span>
                            </template>
                          </div>
                          <template v-if="selectDefaultData.ShopLogo">
                            <vue-qr
                              v-if="selectDefaultData.CodeUrl"
                              :logoMargin="5"
                              :logoCornerRadius="12"
                              :logoSrc="selectDefaultData.ShopLogo + '?cache'"
                              :text="selectDefaultData.CodeUrl"
                              :size="322"
                              :correctLevel="3"
                            ></vue-qr>
                          </template>
                          <template v-else>
                            <vue-qr
                              v-if="selectDefaultData.CodeUrl"
                              :logoMargin="5"
                              :logoCornerRadius="12"
                              :text="selectDefaultData.CodeUrl"
                              :size="322"
                              :correctLevel="3"
                            ></vue-qr>
                          </template>
                          <div class="m-title">
                            <img v-if="selectDefaultData.MallLogo" :src="selectDefaultData.MallLogo" alt="" />
                            <span v-if="selectDefaultData.MallName" class="m-name">{{ selectDefaultData.MallName }}</span>
                          </div>
                        </div>
                      </div>
                    </div>
                    <div class="m-tpl-two m-tpl--hide" id="captureId2">
                      <div class="tpl-two-header">
                        <div class="tpl-two-header-inner">
                          <div class="s-title">
                            <img v-if="selectData.ShopLogo" :src="selectData.ShopLogo" alt="" :style="selectData.ImgStyle" />
                            <span v-if="selectData.ShortShopName" class="s-name" :style="selectData.TextStyle" v-html="selectData.ShortShopName"></span>
                          </div>
                        </div>
                      </div>
                      <div class="tpl-two-body">
                        <img class="scan-title" src="/@pic/sp_mall/70d8l1db-6237-42cf-b101-d7979e6a0ce5.png" alt="" />
                        <div class="scan-box">
                          <div class="scan-box-title">
                            <template v-if="selectDefaultData.CanUse && selectDefaultData.AliPayCanUse">
                              <img src="/@pic/sp_mall/71del2d4-0470-4f8c-9171-9462627abc84.png" />
                              <img src="/@pic/sp_mall/79d0l971-b35f-4cee-9d6d-c4bcf5612358.png" />
                              <span>微信/支付宝扫码</span>
                            </template>
                            <template v-else-if="selectDefaultData.CanUse">
                              <img src="/@pic/sp_mall/71del2d4-0470-4f8c-9171-9462627abc84.png" />
                              <span>微信扫码</span>
                            </template>
                            <template v-else-if="selectDefaultData.AliPayCanUse">
                              <img src="/@pic/sp_mall/79d0l971-b35f-4cee-9d6d-c4bcf5612358.png" />
                              <span>支付宝扫码</span>
                            </template>
                          </div>
                          <template v-if="selectData.ShopLogo">
                            <vue-qr
                              v-if="selectData.CodeUrl"
                              :logoMargin="5"
                              :logoCornerRadius="12"
                              :logoSrc="selectData.ShopLogo + '?cache'"
                              :text="selectData.CodeUrl"
                              :size="322"
                              :correctLevel="3"
                            ></vue-qr>
                          </template>
                          <template v-else>
                            <vue-qr
                              v-if="selectData.CodeUrl"
                              :logoMargin="5"
                              :logoCornerRadius="12"
                              :text="selectData.CodeUrl"
                              :size="322"
                              :correctLevel="3"
                            ></vue-qr>
                          </template>
                          <div class="m-title">
                            <img v-if="selectData.MallLogo" :src="selectData.MallLogo" alt="" />
                            <span v-if="selectData.MallName" class="m-name">{{ selectData.MallName }}</span>
                          </div>
                        </div>
                      </div>
                    </div>
                  </div>
                  <div class="radio-label" :class="{ 'radio-label--active': modeType == 2 }">
                    <el-radio label="2">样式二</el-radio>
                    <p style="font-size: 12px; margin-top: 10px">项目标准收款码样式，内容简洁</p>
                  </div>
                </div>
              </el-col>
              <el-col :span="8">
                <div class="m-tpl-box">
                  <div class="m-tpl-inner" @click="handleSelectModeType('3')">
                    <div class="m-tpl-three">
                      <div class="scan-box">
                        <template v-if="selectDefaultData.ShopLogo">
                          <vue-qr
                            v-if="selectDefaultData.CodeUrl"
                            :logoMargin="5"
                            :logoCornerRadius="12"
                            :logoSrc="selectDefaultData.ShopLogo + '?cache'"
                            :text="selectDefaultData.CodeUrl"
                            :size="400"
                            :correctLevel="3"
                          ></vue-qr>
                        </template>
                        <template v-else>
                          <vue-qr
                            v-if="selectDefaultData.CodeUrl"
                            :logoMargin="5"
                            :logoCornerRadius="12"
                            :text="selectDefaultData.CodeUrl"
                            :size="400"
                            :correctLevel="3"
                          ></vue-qr>
                        </template>
                      </div>
                    </div>
                    <div class="m-tpl-three m-tpl--hide">
                      <div class="scan-box" id="captureId3">
                        <template v-if="selectData.ShopLogo">
                          <vue-qr
                            v-if="selectData.CodeUrl"
                            :logoMargin="5"
                            :logoCornerRadius="12"
                            :logoSrc="selectData.ShopLogo + '?cache'"
                            :text="selectData.CodeUrl"
                            :size="400"
                            :correctLevel="3"
                          ></vue-qr>
                        </template>
                        <template v-else>
                          <vue-qr
                            v-if="selectData.CodeUrl"
                            :logoMargin="5"
                            :logoCornerRadius="12"
                            :text="selectData.CodeUrl"
                            :size="400"
                            :correctLevel="3"
                          ></vue-qr>
                        </template>
                      </div>
                    </div>
                  </div>
                  <div class="radio-label" :class="{ 'radio-label--active': modeType == 3 }">
                    <el-radio label="3">样式三</el-radio>
                    <p style="font-size: 12px; margin-top: 10px">纯商户买单二维码，需要自行设计物料，以满足差异化</p>
                  </div>
                </div>
              </el-col>
            </el-row>
          </el-radio-group>
          <template v-if="modeType == 1 || modeType == 2">
            <p style="margin-top: 10px">买单物料导出尺寸：</p>
            <div style="padding-top: 15px">
              <el-radio-group v-model="type">
                <el-radio label="0">小型（5.2*7.8cm/300PPI）</el-radio>
                <el-radio label="1">适中（8*12cm/300PPI）</el-radio>
              </el-radio-group>
            </div>
          </template>
          <template v-if="modeType == 3">
            <p style="margin-top: 20px">买单二维码尺寸：</p>
            <div style="padding-top: 15px">
              <el-radio-group v-model="type">
                <el-radio label="0">适中（5*5cm/300PPI）</el-radio>
                <el-radio label="1">自定义（300PPI）</el-radio>
              </el-radio-group>
              <div style="margin-top: 10px" v-if="type == 1">
                请输入正方形二维码自定义边长&nbsp;<el-input style="width: 120px" v-model="inputTypeSize" clearable></el-input>&nbsp;cm
              </div>
            </div>
          </template>
        </el-form>
        <span slot="footer" class="dialog-footer">
          <el-button @click="dialogCodeVisible = false">取消</el-button>
          <el-button type="primary" @click="handleDownLoad">下载</el-button>
        </span>
      </el-dialog>

      <el-dialog title="提示" :visible.sync="dialogVisible" width="30%">
        <span v-if="editData.MPStatus == 4"> 确认停止该商户买单业务 </span>
        <span v-else-if="editData.MPStatus == 2"> 确认恢复该商户买单业务 </span>
        <span slot="footer" class="dialog-footer">
          <el-button @click="handleCancelEdit">取 消</el-button>
          <el-button type="primary" @click="handleConfirmEdit">确 定</el-button>
        </span>
      </el-dialog>

      <select-shop ref="selectShopRef" @select-info="getSelectShop" :data="ShopIDList" :mid="mallId" showClear></select-shop>

      <el-dialog title="设置" :visible.sync="dialogCodeSetting" width="40%">
        <div style="font-size: 14px; margin-bottom: 20px">业务二维码扫码后打开的小程序</div>
        <el-form label-width="100px">
          <el-form-item label="业务：">
            <el-input value="买单" disabled style="width: 215px"></el-input>
          </el-form-item>
          <el-form-item label="打开环境：">
            <el-select v-model="enviromentId" placeholder="请选择打开环境" @change="selectChanged" clearable>
              <el-option v-for="(item, index) in enviromentData" :label="item.Name" :value="item.ID" :key="index"></el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="小程序：" v-if="isShowWX">
            <el-select v-model="miniId" placeholder="请选择小程序" clearable>
              <el-option v-for="(item, index) in appIdData" :label="item.Name" :value="item.MiniId" :key="index"></el-option>
            </el-select>
          </el-form-item>
        </el-form>
        <div style="font-size: 14px; margin-top: 10px">请谨慎操作，涉及支付的业务需要先确认该小程序完成配置后再修改，避免导致业务停摆</div>
        <span slot="footer" class="dialog-footer">
          <el-button @click="dialogCodeSetting = false">取消</el-button>
          <el-button type="primary" @click="handleConfirmCodeSetting">确认</el-button>
        </span>
      </el-dialog>

      <select-shop ref="selectShopRef2" @select-info="getSelectShop" :data="formData2.ShopIDs" :mid="mallId" showClear></select-shop>

      <el-dialog title="支付宝项目付配置" :visible.sync="dialogMallPayVisible" width="920px">
        <div style="line-height: 28px; margin-bottom: 20px; font-size: 14px">
          <p>
            买单业务依托支付宝提供的“项目付”支付能力，实现交易商户无需进件，即可使用户在项目小程序下完成买单交易的同时，享受项目权益。且项目补贴权益资金随交易完成即时结算至商户。如交易发生退款（含部分退款），补贴资金将按退款比例退回
          </p>
          <p style="color: red">
            注：当前无论优惠规则配置的补差比例多少，如使用项目付交易，则项目出资账号都将对优惠部分全额补差至商户。建议在各规则中配置补差比例为100%，并建议使用优惠规则配置中的预算加以控制，否则将出现用户侧因项目支付宝出资账户资金不足而导致交易阻断。
          </p>
        </div>
        <el-form :model="formData2" ref="formData2" label-width="180px">
          <el-form-item label="支付宝项目付支付方式：">
            <el-switch v-model="formData2.IsOpen"></el-switch>
          </el-form-item>
          <template v-if="formData2.IsOpen">
            <template v-if="formData2.AlipayStatusDesc === '已生效' || formData2.AlipayStatusDesc === '已失效'">
              <el-form-item label="优惠出资方：">
                <span v-if="formData2.AlipayStatusDesc === '已生效'">已生效</span>
                <span v-if="formData2.AlipayStatusDesc === '已失效'">已失效</span>
                <el-popover placement="top" width="160" v-model="visiblePopover">
                  <p>是否确认移除授权？</p>
                  <div style="text-align: right; margin: 0">
                    <el-button size="mini" type="text" @click="visiblePopover = false">取消</el-button>
                    <el-button type="primary" size="mini" @click="handleCancelAuth(1)">确定</el-button>
                  </div>
                  <el-link slot="reference" type="primary" style="margin-left: 10px">移除授权</el-link>
                </el-popover>
              </el-form-item>
              <el-form-item label="出资账号PID：">
                <span>{{ formData2.FundPID }}</span>
              </el-form-item>
              <el-form-item label="出资占优惠比例：">
                <span>{{ formData2.DiscountRatio }}%</span>
              </el-form-item>
              <el-form-item label="有效期：">
                <span>{{ formData2.AuthExpireTime }}</span>
              </el-form-item>
            </template>
            <template v-if="formData2.AlipayStatusDesc === '待授权'">
              <el-form-item label="优惠出资方：">
                <span>待确认</span>
                <el-popover placement="top" width="160" v-model="visiblePopover2">
                  <p>是否确认移除？</p>
                  <div style="text-align: right; margin: 0">
                    <el-button size="mini" type="text" @click="visiblePopover2 = false">取消</el-button>
                    <el-button type="primary" size="mini" @click="handleCancelAuth(2)">确定</el-button>
                  </div>
                  <el-link slot="reference" type="primary" style="margin-left: 10px">移除</el-link>
                </el-popover>
              </el-form-item>
              <el-form-item label="出资账号PID：">
                <span>{{ formData2.FundPID }}</span>
              </el-form-item>
              <el-form-item label="出资占优惠比例：">
                <span>{{ formData2.DiscountRatio }}%</span>
              </el-form-item>
              <el-form-item label="有效期：">
                <span>{{ formData2.AuthExpireTime }}</span>
              </el-form-item>
              <el-form-item label="出资人授权链接：">
                <el-link type="primary" :href="formData2.AuthLink" target="_blank">授权链接</el-link>
                <p>出资人支付宝账号通过此链接完成授权后生效</p>
              </el-form-item>
            </template>
            <template v-if="!formData2.AlipayStatusDesc">
              <el-form-item label="优惠出资方：">
                <span>未配置</span>
              </el-form-item>
              <el-form-item
                label="出资账号PID："
                prop="FundPID"
                :rules="[
                  {
                    required: true,
                    message: '请输入出资账号PID',
                    trigger: 'blur',
                  },
                ]"
              >
                <el-input style="width: 320px" v-model="formData2.FundPID" placeholder="请输入" clearable></el-input>
              </el-form-item>
              <el-form-item label="出资占优惠比例：">
                <span>{{ formData2.DiscountRatio }}%</span>
              </el-form-item>
              <el-form-item
                label="有效期："
                prop="AuthExpireTime"
                :rules="[
                  {
                    required: true,
                    message: '请选择有效期',
                    trigger: 'change',
                  },
                ]"
              >
                <el-date-picker
                  v-model="formData2.AuthExpireTime"
                  type="datetime"
                  placeholder="选择有效期"
                  format="yyyy-MM-dd HH:mm"
                  value-format="yyyy-MM-dd HH:mm"
                ></el-date-picker>
                <p>配置完成确认后可再次打开查看出资人授权状态与授权链接</p>
              </el-form-item>
            </template>
            <el-form-item label="协议号：">
              <span>{{ formData2.AgreementNo }}</span>
              <div>
                <p>1. 项目付优惠金额通过该出资方出资，随交易完成一同结算至收款账户账号</p>
                <p>2. 如出资方未授权或失效后，用户将无法在买单（项目付）场景下使用优惠</p>
                <p>
                  3.
                  出资方账户余额需大于1000元方可授权成功，授权后也许保持资金余额大于1000元。所以也请及时关注补充所需的出资资金，或使用支付宝余额提醒功能，资金耗尽后也将影响用户交易
                </p>
              </div>
            </el-form-item>
            <el-form-item label="支付宝项目付可用商户：">
              <el-link type="primary" @click="handleSelectShopData(2)">已选择可用商户{{ formData2.ShopIDs.length }}家></el-link>
              <el-upload
                style="display: inline-block"
                action="/"
                :on-change="uploadXLSChange"
                :auto-upload="false"
                :show-file-list="false"
                accept=".xls, .xlsx"
              >
                <el-link type="primary" style="margin-left: 20px">导入可用商户列表</el-link>
              </el-upload>
              <el-link type="primary" style="margin-left: 20px;" @click="handleDownLoadTemplate">下载模版</el-link>
              <p>此处选择仅代表选中商户可使用“支付宝项目付”完成买单交易，但每个优惠规则可分别在哪些商户使用，在每个优惠规则中配置。</p>
            </el-form-item>
          </template>
        </el-form>
        <span slot="footer" class="dialog-footer">
          <el-button @click="handleCancelEditMallPay">取 消</el-button>
          <el-button type="primary" @click="handleConfirmEditMallPay('formData2')">确 定</el-button>
        </span>
      </el-dialog>

      <el-dialog title="提示" :visible.sync="dialogErrorVisible" width="30%">
        <div>
          <div>导入商户列表失败：表中下列商户id未能匹配到，请校验后重新上传，建议从商户列表下载商户列表</div>
          <div style="margin-top: 15px">
            {{ errorMidMsg }}
          </div>
        </div>
        <span slot="footer" class="dialog-footer">
          <el-button type="primary" @click="dialogErrorVisible = false">确 定</el-button>
        </span>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import Pagination from '@/components/Pagination'
import SelectShop from '@/components/SelectShop'
import common from '@/utils/common'
import _ from 'lodash'
import html2canvas from 'html2canvas'
import VueQr from 'vue-qr'
import JSZip from 'jszip'
import * as XLSX from 'xlsx'
import FileSaver from 'file-saver'
import { formatImgUrl } from '@/utils/img'
import { Loading } from 'element-ui'
import fileUrl from '@/static/file/template.xlsx'
import {
  getPayShopList,
  editMPayShopInfo,
  getAppIdList,
  getBusinessDefault,
  setBusinessDefaultApp,
  getCommonCode,
  getAliPayMallSetInfo,
  editAliPayMallSetInfo,
  getShopList,
} from '@/api/pay'

let totalTabelData = []

export default {
  components: {
    Pagination,
    VueQr,
    SelectShop,
  },
  data() {
    return {
      mallId: 0,
      formData: {
        ShopNameDesc: '',
        ShopStatus: '',
        Status: '',
        payAliStatus: '',
        payWxStatus: '',
      },
      ShopIDList: [],
      ShopStatusList: [
        {
          value: 1,
          label: '正常',
        },
        {
          value: 0,
          label: '冻结',
        },
        {
          value: -1,
          label: '删除',
        },
      ],
      PayAliStatusList: [
        {
          value: 10000,
          label: '项目付',
        },
        {
          value: -1,
          label: '不可收款',
        },
      ],
      PayWxStatusList: [
        {
          value: 33,
          label: '微信收付通',
        },
        {
          value: 47,
          label: '微信商圈收付通',
        },
        {
          value: -1,
          label: '不可收款',
        },
      ],
      StatusList: [
        {
          value: 1,
          label: '未开通',
        },
        {
          value: 2,
          label: '待激活',
        },
        {
          value: 3,
          label: '已激活',
        },
        {
          value: 4,
          label: '业务停止',
        },
      ],
      tableData: {
        total: 0,
        loading: false,
        pageIndex: 1,
        pageSize: 10,
        data: [],
      },
      enviromentId: '',
      enviromentData: [
        {
          Name: 'H5',
          ID: '1',
        },
        {
          Name: '微信小程序',
          ID: '2',
        },
      ],
      appIdData: [],
      modeType: '1',
      lastSelectModeType: '1',
      type: '0',
      size: '',
      selectData: {},
      selectDefaultData: {},
      dialogCodeVisible: false,
      inputTypeSize: '',
      isBulkDownload: false,
      loadingInstance: null,
      editData: {},
      dialogVisible: false,
      dialogCodeSetting: false,
      miniId: '',
      isHasEdit: false,
      isShowWX: false,
      isSetBusiness: false,
      formData2: {
        IsOpen: false,
        AlipayStatusDesc: '',
        FundPID: '',
        DiscountRatio: 0,
        AuthExpireTime: '',
        AgreementNo: '',
        AuthLink: '',
        ShopIDs: [],
      },
      dialogMallPayVisible: false,
      selectShopType: 0,
      visiblePopover: false,
      visiblePopover2: false,
      shopList: [],
      dialogErrorVisible: false,
      errorMidMsg: '',
    }
  },
  created() {
    let { mallID, MallID } = this.$route.query
    this.mallId = mallID || MallID
    this.getBusinessDefault()
    this.getList()
    this.getShopList()
  },
  mounted() {},
  methods: {
    selectChanged(e) {
      this.isShowWX = e == 2
    },
    async getBusinessDefault() {
      let res = await getBusinessDefault({
        MallID: this.mallId,
      })
      if (res.m == 1) {
        if (res.d) {
          this.isSetBusiness = true
          this.enviromentId = (res.d.UseEnvironmentType || '') + ''
          this.miniId = res.d.MiniId || ''
          this.isShowWX = this.enviromentId == 2
        }
      }
    },
    async getAppIdList() {
      let res = await getAppIdList({
        MallID: this.mallId,
      })
      if (res.m == 1) {
        if (res.d) {
          this.appIdData = res.d
        }
      }
    },
    async setBusinessDefaultApp() {
      let res = await setBusinessDefaultApp({
        MallID: this.mallId,
        MiniId: this.enviromentId == 1 ? 0 : this.miniId,
        EnvironmentId: this.enviromentId,
      })
      if (res.m == 1) {
        this.$message({
          type: 'success',
          message: '保存成功',
        })
        this.dialogCodeSetting = !this.dialogCodeSetting
        this.getList()
      } else {
        this.$message({
          type: 'fail',
          message: '保存失败，请重试',
        })
      }
    },
    async editMPayShopInfo(row) {
      let { ID, ShopID, MallID, Status } = row
      let MPStatus = 0
      if (Status == 2 || Status == 3) {
        MPStatus = 4
      } else if (Status == 4) {
        MPStatus = 2
      }
      this.editData = {
        ID,
        ShopID,
        MallID,
        MPStatus,
      }
      this.dialogVisible = !this.dialogVisible
    },
    async downLoadCode(e, isBulkDownload) {
      if (!this.isSetBusiness) {
        this.$message({
          type: 'fail',
          message: '请先设置买单码扫码打开环境后，再进行下载！',
          offset: 80,
        })
        return
      }
      this.selectData = []
      this.selectDefaultData = []

      if (e) {
        let d = _.cloneDeep(e)
        let { ShopID, MallID } = d
        let ShopIDList = []
        this.type = '0'
        this.modeType = '1'
        this.isBulkDownload = isBulkDownload

        if (isBulkDownload) {
          ShopIDList = totalTabelData.map(item => item.ShopID)
        } else {
          ShopIDList = [ShopID]
        }

        let res = await getCommonCode({
          MallID,
          ShopIDList,
        })

        if (res.m == 1) {
          if (res.d && res.d.length) {
            let obj = {}
            if (isBulkDownload) {
              totalTabelData.forEach((item, index) => {
                item.CodeUrl = res.d[index].Url
              })
              obj = totalTabelData[0]
            } else {
              d.CodeUrl = res.d[0].Url
              obj = d
            }
            this.selectData = _.cloneDeep(obj)
            this.selectDefaultData = _.cloneDeep(obj)

            this.dialogCodeVisible = !this.dialogCodeVisible
          } else {
            this.$message({
              type: 'error',
              message: '买单二维码暂时无法下载！',
            })
          }
        }
      }
    },
    async handleConfirmEdit() {
      let res = await editMPayShopInfo(this.editData)
      if (res.m == 1) {
        this.dialogVisible = !this.dialogVisible
        this.$message({
          type: 'success',
          message: '操作成功！',
          offset: 80,
        })
        this.getList()
      }
    },
    preload(imgList) {
      let images = []
      for (let i = 0; i < imgList.length; i++) {
        if (imgList[i]) {
          images[i] = new Image()
          images[i].src = imgList[i]
        }
      }
    },
    async getList() {
      let { ShopStatus, Status, payAliStatus, payWxStatus } = this.formData
      let { ShopIDList } = this
      this.tableData.loading = true
      let res = await getPayShopList({
        MallID: this.mallId,
        ShopIDList,
        ShopStatus,
        Status: Status || 0,
        payAliStatus: payAliStatus || '',
        payWxStatus: payWxStatus || '',
      })
      if (res.m == 1) {
        if (res.d && res.d != null) {
          let imgList = []
          res.d.List.forEach(item => {
            item.CodeUrl = ''
            item.ShopLogo = item.ShopLogo ? formatImgUrl(item.ShopLogo, 56, 56, 1, 100, '_raw') : ''
            item.MallLogo = item.MallLogo ? formatImgUrl(item.MallLogo, 120, 120, 1, 100, '_raw') : ''
            item.ImgStyle = ''
            item.TextStyle = ''
            item.ShortShopName = item.ShopName
            if (item.ShopName) {
              if (item.ShopName.length < 15) {
                item.ImgStyle = 'width: 23px;height: 23px;'
                item.TextStyle = 'font-size: 16px;line-height: 23px;'
              } else if (item.ShopName.length < 31) {
                item.ShortShopName = item.ShopName.slice(0, 15) + '<br/>' + item.ShopName.slice(15)
                item.ImgStyle = 'width: 30px;height: 30px;'
                item.TextStyle = 'font-size: 12px;line-height: 15px;'
              } else {
                item.ShortShopName = item.ShopName.slice(0, 15) + '<br/>' + item.ShopName.slice(15, 30) + '...'
                item.ImgStyle = 'width: 30px;height: 30px;'
                item.TextStyle = 'font-size: 12px;line-height: 15px;'
              }
            }
            imgList.push(item.ShopLogo)
          })

          this.preload(imgList)
          totalTabelData = res.d.List
          this.isHasEdit = res.d.IsHasEdit
          this.tableData.total = totalTabelData.length
          this.tableData.data = _.cloneDeep(totalTabelData).splice((this.tableData.pageIndex - 1) * this.tableData.pageSize, this.tableData.pageSize)
          this.tableData.loading = false
        }
      } else if (res.m == 320) {
        this.$router.push({ name: 'noauthIndex', query: { mallID: this.mallId } })
      }
    },
    async handleDownLoad() {
      const zip = new JSZip()
      let count = 0
      let scale = 2

      if (this.modeType == 1 || this.modeType == 2) {
        if (this.type == 0) {
          scale = 614 / 300
        } else if (this.type == 1) {
          scale = 945 / 300
        }
      } else if (this.modeType == 3) {
        if (this.type == 0) {
          scale = 591 / 200
        } else if (this.type == 1) {
          if (this.inputTypeSize) {
            scale = ((this.inputTypeSize / 5) * 591) / 200
          } else {
            this.$message.error('请先输入二维码自定义边长！')
            return
          }
        }
      }

      this.loadingInstance = Loading.service({
        text: '下载中...',
        background: 'rgba(0,0,0,0.8)',
        target: document.querySelector('.el-dialog'),
      })

      let d = []
      if (this.isBulkDownload) {
        d = _.cloneDeep(totalTabelData)
      } else {
        d = _.cloneDeep([this.selectData])
      }
      for (let i = 0, len = d.length; i < len; i++) {
        this.selectData = _.cloneDeep(d[i])
        let blob = await this.drawCodePic(scale)
        zip.file(`${d[i].ShopName}-样式${this.modeType}.png`, blob, {
          binary: true,
        })
        count++
        this.loadingInstance.setText(`已下载:${count}/${len}`)
      }
      this.loadingInstance.setText('下载完成，正在导出...')
      //打包下载
      zip
        .generateAsync({
          type: 'blob',
        })
        .then(blobData => {
          this.loadingInstance.setText('导出成功')
          setTimeout(() => {
            FileSaver.saveAs(blobData, `买单商户二维码（${count}个）${common.dateFormat(new Date(), 'yyyy.M.dd')}.zip`)
            this.loadingInstance.close()
            this.dialogCodeVisible = !this.dialogCodeVisible
            this.lastSelectModeType = this.modeType
          }, 300)
        })
    },
    showMiniCodeDialog() {
      this.getBusinessDefault()
      this.getAppIdList()
      this.dialogCodeSetting = !this.dialogCodeSetting
    },
    handleCancelEdit() {
      this.dialogVisible = !this.dialogVisible
    },
    handleConfirmCodeSetting() {
      if (this.enviromentId == '' || (this.enviromentId == 2 && this.miniId == '')) {
        this.$message.error('请正确选择配置信息！')
        return
      }
      this.setBusinessDefaultApp()
    },
    handleSelectShopData(type) {
      this.selectShopType = type
      if (type === 1) {
        this.$refs.selectShopRef.show()
      } else if (type === 2) {
        this.$refs.selectShopRef2.show()
      }
    },
    getSelectShop(e) {
      const shopIds = e.map(item => item.ID)
      if (this.selectShopType === 1) {
        this.ShopIDList = shopIds
        this.formData.ShopNameDesc = e.map(item => item.Name).join(';')
      } else if (this.selectShopType === 2) {
        this.formData2.ShopIDs = shopIds
      }
    },
    drawCodePic(scale) {
      return new Promise(resolve => {
        const element = document.querySelector(`#captureId${this.modeType}`)
        let canvas = document.createElement('canvas')
        let w = element.offsetWidth
        let h = element.offsetHeight
        canvas.width = w * scale * 2
        canvas.height = h * scale * 2
        setTimeout(() => {
          html2canvas(element, {
            canvas,
            scale: scale * 2,
            logging: true,
            useCORS: true,
            backgroundColor: null,
            scrollY: 0,
            scrollX: 0,
          })
            .then(canvas => {
              let context = canvas.getContext('2d')
              context.mozImageSmoothingEnabled = false
              context.webkitImageSmoothingEnabled = false
              context.msImageSmoothingEnabled = false
              context.imageSmoothingEnabled = false
              context.imageSmoothingQuality = 'high'

              let extra_canvas = document.createElement('canvas')
              let ctx = extra_canvas.getContext('2d')
              extra_canvas.width = w * scale
              extra_canvas.height = h * scale
              ctx.drawImage(canvas, 0, 0, canvas.width, canvas.height, 0, 0, extra_canvas.width, extra_canvas.height)
              extra_canvas.toBlob(blob => {
                resolve(blob)
              })
            })
            .catch(e => {
              console.log(e)
            })
        }, 1500)
      })
    },
    renderHeader(h, { column }) {
      let tooltipContent = [
        h(
          'div',
          {
            slot: 'content',
            style: {
              width: '250px',
              whiteSpace: 'normal',
              'margin-bottom': '5px',
              'line-height': '1.5',
            },
          },
          '1. 未开通：商户尚未通过开通买单业务的协议',
        ),
        h(
          'div',
          {
            slot: 'content',
            style: {
              width: '250px',
              whiteSpace: 'normal',
              'margin-bottom': '5px',
              'line-height': '1.5',
            },
          },
          '2. 待激活：该商户尚未有一笔（任意金额）通过二维码扫码买单完成的交易',
        ),
        h(
          'div',
          {
            slot: 'content',
            style: {
              width: '250px',
              whiteSpace: 'normal',
              'margin-bottom': '5px',
              'line-height': '1.5',
            },
          },
          '3. 已激活：业务处于随时可用',
        ),
        h(
          'div',
          {
            slot: 'content',
            style: {
              width: '250px',
              whiteSpace: 'normal',
              'line-height': '1.5',
            },
          },
          '4. 业务停止：手动停止该商户买单业务，用户不可在c端发起买单',
        ),
        h('i', {
          class: 'el-icon-warning-outline',
          style: 'color:black;margin-left:5px;font-size: 14px;',
        }),
      ]

      return h('div', [
        h('span', column.label),
        h(
          'el-tooltip',
          {
            props: {
              placement: 'top',
            },
          },
          tooltipContent,
        ),
      ])
    },
    handleSearch() {
      this.tableData.total = 0
      this.tableData.pageIndex = 1
      this.tableData.pageSize = 10
      this.tableData.loading = true
      this.getList()
    },
    handleResetForm(formName) {
      this.ShopIDList = []
      this.$refs[formName].resetFields()
    },
    paginationFunc(e) {
      let { page, limit } = e
      this.tableData.pageIndex = page
      this.tableData.pageSize = limit
      this.tableData.data = _.cloneDeep(totalTabelData).splice((this.tableData.pageIndex - 1) * this.tableData.pageSize, this.tableData.pageSize)
    },
    handleSelectModeType(modeType) {
      this.modeType = modeType
      this.type = '0'
    },
    showMallPayDialog() {
      this.getAliPayMallSetInfo(() => {
        this.dialogMallPayVisible = true
      })
    },
    handleCancelEditMallPay() {
      this.dialogMallPayVisible = false
    },
    handleConfirmEditMallPay(formName) {
      this.$refs[formName].validate(valid => {
        if (valid) {
          let editData = {}
          if (!this.formData2.AlipayStatusDesc) {
            editData = {
              ...this.formData2,
              IsAuthApply: true,
            }
          } else {
            editData = {
              ...this.formData2,
            }
          }
          this.editAliPayMallSetInfo(editData, () => {
            this.dialogMallPayVisible = false
          })
        } else {
          this.$message({
            type: 'error',
            message: '保存失败，请检查数据填写是否正确！',
            offset: 80,
          })
        }
      })
    },
    async getShopList() {
      let res = await getShopList({
        MallID: this.mallId,
      })
      if (res.m == 1) {
        let result = res.d || []
        this.shopList = result.map(item => item.ID)
      }
    },
    handleCancelAuth(type) {
      let editData = { ...this.formData2, IsAuthApply: false, IsRemoveAuth: true }
      if (type === 1) {
        this.visiblePopover = false
      } else if (type === 2) {
        this.visiblePopover2 = false
      }
      this.editAliPayMallSetInfo(editData, () => {
        this.dialogMallPayVisible = false
      })
    },
    async getAliPayMallSetInfo(cb) {
      try {
        const res = await getAliPayMallSetInfo({
          MallID: this.mallId,
        })
        if (res.m === 1 && res.d) {
          if (!res.d.ShopIDs) {
            res.d.ShopIDs = []
          }
          this.formData2 = res.d
          cb && cb()
        }
      } catch (e) {
        this.$message.error('数据获取失败，请重试')
      }
    },
    async editAliPayMallSetInfo(editData, cb) {
      const res = await editAliPayMallSetInfo({
        MallID: this.mallId,
        ...editData,
      })
      if (res.m === 1) {
        this.$message({
          type: 'success',
          message: '操作成功！',
          offset: 80,
        })
        this.getAliPayMallSetInfo()
        cb && cb()
      }
    },
    uploadXLSChange(file) {
      if (!file) return
      if (!/\.(xls|xlsx|xlc|xlm|xlt|xlw|csv)$/.test(file.name.toLowerCase())) {
        this.$message.error('上传文件格式不正确,仅支持xls、xlsx、xlc、xlm、xlt、xlw、csv等格式，请重新选择！')
        return false
      }
      const fileReader = new FileReader()
      fileReader.onload = ev => {
        try {
          const data = ev.target.result
          const workbook = XLSX.read(data, {
            type: 'binary',
          })
          const wsname = workbook.SheetNames[0] //取第一张表
          const ws = XLSX.utils.sheet_to_json(workbook.Sheets[wsname])
          let outputs = []
          for (let i = 0; i < ws.length; i++) {
            outputs.push(ws[i]['shopid'])
          }
          if (outputs.length) {
            // 筛选，排除重复项，有错误项提示错误
            let successData = []
            let errorData = []
            for (let j = 0; j < outputs.length; j++) {
              if (this.shopList.includes(outputs[j])) {
                if (!successData.includes(outputs[j])) {
                  successData.push(outputs[j])
                }
              } else {
                if (!errorData.includes(outputs[j])) {
                  errorData.push(outputs[j])
                }
              }
            }
            if (successData.length) {
              if (errorData.length) {
                this.dialogErrorVisible = true
                this.errorMidMsg = errorData.join('、')
              } else {
                this.formData2.ShopIDs = successData
                const repeatDataLength = outputs.length - successData.length
                this.$message({
                  type: 'success',
                  message: `导入数据成功${repeatDataLength > 0 ? '，已排除' + repeatDataLength + '条重复数据，实际导入' + successData.length + '条' : ''}`,
                  offset: 80,
                })
              }
            } else {
              this.dialogErrorVisible = true
              this.errorMidMsg = errorData.join('、')
            }
          } else {
            this.$message.error('导入商户列表失败，导入文件未检测到表头名称为shopid的列')
          }
        } catch (e) {}
      }
      fileReader.readAsBinaryString(file.raw)
    },
    handleDownLoadTemplate() {
      const link = document.createElement('a')
      link.href = fileUrl
      link.download = '商户列表上传模版.xlsx'
      document.body.appendChild(link)
      link.click()
      link.remove()
    },
  },
}
</script>

<style lang="scss" scoped>
.radio-label {
  margin-top: 5px;
  padding: 10px 5px;
  text-align: center;
  border: 1px solid #ddd;
  min-height: 74px;
  &--active {
    border-color: #409eff;
  }
}

.m-tpl-box {
  width: 300px;
}

.m-tpl-inner {
  position: relative;
  cursor: pointer;
}

.m-tpl-one {
  height: 450px;
  background: #fff;
  .tpl-one-header {
    position: relative;
    background: #cca775;
    border-radius: 0 0 100% 100%/50%;
    height: 100px;
    .tpl-one-header-inner {
      position: absolute;
      top: 50%;
      left: 0;
      width: 100%;
      transform: translateY(-50%);
    }
    .s-title {
      display: flex;
      justify-content: center;
      padding: 0 10px;
      img {
        margin-right: 6px;
        border-radius: 5px;
        vertical-align: middle;
      }
      .s-name {
        font-size: 21px;
        color: #fff;
        vertical-align: middle;
        text-overflow: clip;
        overflow: hidden;
        white-space: nowrap;
      }
    }
    .concat-icon {
      position: relative;
      font-size: 14px;
      color: #fff;
      transform: rotate(-45deg);
      margin: 6px auto;
      width: 16px;
      height: 16px;
      .concat-icon-line {
        &:nth-child(1) {
          position: absolute;
          top: 50%;
          left: 50%;
          width: 12px;
          height: 1px;
          transform: translate(-50%, -50%);
          background: #fff;
        }
        &:nth-child(2) {
          position: absolute;
          top: 50%;
          left: 50%;
          width: 1px;
          height: 12px;
          transform: translate(-50%, -50%);
          background: #fff;
        }
      }
    }

    .m-title {
      padding: 0 10px;
      word-break: break-all;
      text-align: center;
      img {
        width: 12px;
        height: 12px;
        margin-right: 3px;
        vertical-align: middle;
      }
      .m-name {
        font-size: 11px;
        vertical-align: middle;
        color: #fff;
      }
    }
  }
  .tpl-one-body {
    padding-top: 30px;
    text-align: center;
    .scan-title {
      width: 229px;
    }
    .scan-box {
      display: inline-block;
      margin-top: 27px;
      position: relative;
      padding: 14px;
      background-image: url('/@pic/sp_mall/79d6lf44-43dc-47ec-872f-40ee3d650a97.png');
      background-size: cover;
      img {
        width: 160px;
        height: 160px;
      }
    }
  }
  .tpl-one-footer {
    margin-top: 24px;
    text-align: center;
    img {
      height: 34px;
      object-fit: contain;
    }
  }
}

.m-tpl-two {
  height: 450px;
  background: #cca775;
  .tpl-two-header {
    position: relative;
    background: #fff;
    height: 61px;
    .tpl-two-header-inner {
      position: absolute;
      top: 50%;
      left: 0;
      width: 100%;
      transform: translateY(-50%);
    }
    .s-title {
      display: flex;
      justify-content: center;
      padding: 0 10px;
      img {
        margin-right: 10px;
        vertical-align: middle;
        border-radius: 5px;
      }
      .s-name {
        font-size: 18px;
        color: #333;
        vertical-align: middle;
        text-overflow: clip;
        white-space: nowrap;
        overflow: hidden;
      }
    }
  }
  .tpl-two-body {
    padding-top: 38px;
    text-align: center;
    .scan-title {
      width: 227px;
    }
    .scan-box {
      display: inline-block;
      vertical-align: middle;
      padding: 15px 13px;
      margin-top: 27px;
      background: #fff;
      width: 200px;
      > img {
        width: 161px;
        height: 161px;
      }
      .scan-box-title {
        text-align: center;
        margin-top: 9px;
        margin-bottom: 8px;
        img {
          display: inline-block;
          vertical-align: middle;
          width: 20px;
          height: 20px;
          & + img {
            margin-left: 6px;
          }
        }
        span {
          display: inline-block;
          vertical-align: middle;
          font-size: 14px;
          font-weight: 600;
          margin-left: 6px;
          height: 20px;
          line-height: 20px;
        }
      }

      .m-title {
        margin-top: 8px;
        max-width: 161px;
        word-break: break-all;
        img {
          width: 14px;
          height: 14px;
          margin-right: 5px;
          vertical-align: middle;
        }
        .m-name {
          font-size: 13px;
          font-weight: 500;
          color: #333;
          vertical-align: middle;
        }
      }
    }
  }
  .tpl-two-footer {
    margin-top: 22px;
    text-align: center;
    img {
      width: 20px;
      vertical-align: middle;
      margin-right: 4px;
    }
    span {
      font-size: 14px;
      color: #fff;
      vertical-align: middle;
    }
  }
}

.m-tpl-three {
  position: relative;
  height: 450px;
  .scan-box {
    position: absolute;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%);
    width: 200px;
    height: 200px;
    img {
      width: 100%;
      height: 100%;
    }
  }
}

.m-tpl--hide {
  position: absolute;
  top: 0;
  left: 0;
  bottom: 0;
  right: 0;
  z-index: -1;
}

.setting-iframe {
  width: 100%;
  height: 100%;
}
</style>
