/**
 * @fileoverview MP 业务服务 - 非模块化版本
 * @description 提供各业务模块的 API 服务封装，使用全局变量方式，适用于 Nunjucks 项目
 * @version 1.0.0
 * @author Holmes
 * @requires mp-api.js
 */

/**
 * MP 业务服务对象
 * @namespace MpService
 */
var MpService = {
  /**
   * ==================== 签到管理模块 ====================
   */
  
  /**
   * 签到管理服务
   * @namespace MpService.Checkin
   */
  Checkin: {
    /**
     * 获取签到记录列表视图
     * @memberof MpService.Checkin
     * @param {Object} params - 请求参数
     * @param {number} params.mallid - 项目ID
     * @param {string} [params.nickName] - 昵称
     * @param {string} [params.mobile] - 手机号
     * @param {string} [params.cardno] - 卡号
     * @param {string} [params.checkintimestart] - 签到开始时间
     * @param {string} [params.checkintimeend] - 签到结束时间
     * @param {number} [params.pageindex] - 页码
     * @param {number} [params.pagesize] - 每页数量
     * @param {number} [params.getStatus] - 领取状态
     * @param {number} [params.giveStatus] - 发放状态
     * @returns {Promise<{Code: number, Message: string, Data: {Total: number, PageIndex: number, PageSize: number, Items: Array<{ID: number, MallID: number, NickName: string, Mobile: string, CardNo: string, CheckInTime: string, GiveStatus: number, GetStatus: number}>}}>} 签到记录列表数据
     * @example
     * MpService.Checkin.getRecordListView({
     *   mallid: 1,
     *   pageindex: 1,
     *   pagesize: 20
     * }).then(function(data) {
     *   console.log(data);
     * });
     */
    getRecordListView: function(params) {
      return MpAPI.postFormUrlEncoded('/checkin/checkInRecordListView', params);
    },

    /**
     * 导出签到记录
     * @memberof MpService.Checkin
     * @param {Object} params - 导出参数
     * @param {number} params.mallid - 项目ID
     * @returns {Promise<Blob>} 文件流，自动触发下载
     * @example
     * MpService.Checkin.exportRecords({ mallid: 1 });
     */
    exportRecords: function(params) {
      return MpAPI.download('/checkin/exportCheckInRecordByCondition', params)
        .then(function(blob) {
          MpAPI.downloadBlob(blob, '签到记录_' + new Date().toISOString().split('T')[0] + '.xlsx');
        });
    },

    /**
     * 编辑签到活动
     * @memberof MpService.Checkin
     * @param {number} mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: {MallID: number, ActivityName: string, StartTime: string, EndTime: string, RewardPlanList: Array<Object>, MemberCardList: Array<Object>}}>} 签到活动配置信息
     * @example
     * MpService.Checkin.edit(1).then(function(data) {
     *   console.log(data);
     * });
     */
    edit: function(mallID) {
      return MpAPI.get('/checkin/edit', { mallID: mallID });
    },

    /**
     * 保存签到活动
     * @memberof MpService.Checkin
     * @param {Object} params - 签到活动配置数据
     * @param {string} params.formData - 表单数据
     * @param {string} params.rewardPlanData - 奖励计划数据
     * @param {string} params.checkinActivityRemark - 活动备注
     * @returns {Promise<{Code: number, Message: string, Data: {ID: number}}>} 保存结果
     */
    saveEdit: function(params) {
      return MpAPI.postFormUrlEncoded('/checkin/doEdit', params);
    },

    /**
     * 补发签到奖励
     * @memberof MpService.Checkin
     * @param {Object} params - 补发参数
     * @param {number} params.mallId - 项目ID
     * @param {number} params.checkInId - 签到记录ID
     * @returns {Promise<{Code: number, Message: string, Data: {Success: boolean}}>} 补发结果
     */
    reward: function(params) {
      return MpAPI.postFormUrlEncoded('/checkin/checkInReward', params);
    },

    /**
     * 获取抽奖活动列表
     * @memberof MpService.Checkin
     * @param {number} mallid - 项目ID
     * @returns {Promise<{Code: number, Message: string, LotteryList: Array<{ID: number, Name: string, StartTime: string, EndTime: string}>}>} 抽奖活动列表
     */
    getLotteryList: function(mallid) {
      return MpAPI.post('/checkin/getLotteryList', { mallid: mallid });
    }
  },

  /**
   * ==================== 消费管理模块 ====================
   */
  
  /**
   * 消费管理服务
   * @namespace MpService.Consume
   */
  Consume: {
    /**
     * 获取奖励配置视图（GET）
     * @memberof MpService.Consume
     * @param {Object} params - 请求参数
     * @param {number} params.mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: object}>} 奖励配置视图数据
     */
    getBonusConfigView: function(params) {
      return MpAPI.get('/consume/bonusConfig', params);
    },

    /**
     * 保存奖励配置（POST）
     * @memberof MpService.Consume
     * @param {Object} params - 请求参数
     * @param {number} params.Type - 配置类型（1:C端自助积分页, 2:积分有效期设置, 3:拍照积分设置）
     * @param {number} params.MallID - 项目ID
     * @param {number} [params.ID] - 配置ID
     * @param {boolean} [params.IsScanBonus] - 是否扫码积分
     * @param {boolean} [params.IsPhotoBonus] - 是否拍照积分
     * @param {string} [params.BonusGuide] - 积分指南
     * @param {string} [params.ConsumeDesc] - 消费说明
     * @param {string} [params.ConsumeCenterDesc] - 消费中心说明
     * @param {string} [params.ConsumeCenterDescURL] - 消费中心说明URL
     * @param {string} [params.GuideCopy] - 引导文案
     * @param {boolean} [params.IsBonusGuideOpencard] - 是否开启开卡积分引导
     * @param {number} [params.BonusGuideOpencardDay] - 开卡积分引导天数
     * @param {number} [params.ConsumeDay] - 消费天数
     * @param {number} [params.ConsumeDayAfter] - 消费后天数
     * @param {Array} [params.StrongSerialNumberShopList] - 强单号模式商户列表
     * @param {Array} [params.UsersJudgedRepeatShopList] - 多用户判重模式商户列表
     * @param {Array} [params.NotPosTicketBonusShopList] - 不参与拍照积分商户列表
     * @param {boolean} [params.IsUserInfo] - 是否需要用户信息
     * @param {Array} [params.PosTicketBonusDataList] - 拍照积分数据列表
     * @param {boolean} [params.IsManyPhoto] - 是否多张照片
     * @param {string} [params.PhotoNumber] - 照片数量
     * @param {string} [params.PosTicketBonusBottomDesc] - 拍照积分底部说明
     * @param {number} [params.ConsumeAmountRemind] - 消费金额提醒值
     * @param {boolean} [params.IsOpenGetUserBonusHistory] - 是否开启查询积分变更记录
     * @param {boolean} [params.IsCsTicketBonusAboveAmountUploadImage] - 客服台积分是否需要上传图片
     * @param {number} [params.CsTicketBonusAboveAmount] - 客服台积分超限金额
     * @param {boolean} [params.IsOpenCsTicketBonusAboveLimit] - 客服台积分是否参与超上限管理
     * @returns {Promise<{Code: number, Message: string, Data: {ID: number}}>} 保存结果
     */
    saveBonusConfig: function(params) {
      return MpAPI.postFormUrlEncoded('/consume/bonusConfig', params);
    },

    /**
     * 获取高级积分配置视图（GET）
     * @memberof MpService.Consume
     * @param {Object} params - 请求参数
     * @param {number} params.mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: object}>} 高级积分配置视图数据
     */
    getAdvancedBonusConfigView: function(params) {
      return MpAPI.get('/consume/advancedBonusConfig', params);
    },

    /**
     * 保存高级积分配置（POST）
     * @memberof MpService.Consume
     * @param {Object} params - 请求参数
     * @param {string} [params.postData] - 高级配置数据
     * @param {string} [params.postReturnData] - 返还配置数据
     * @param {string} [params.forceReturnChannelList] - 强制退货渠道列表
     * @param {string} [params.postAdvanceConfigData] - 进阶配置数据
     * @returns {Promise<{Code: number, Message: string, Data: object}>} 保存结果
     */
    saveAdvancedBonusConfig: function(params) {
      return MpAPI.postFormData('/consume/advancedBonusConfig', params);
    },

    /**
     * 刷新强制退货渠道配置数据
     * @memberof MpService.Consume
     * @returns {Promise<{Code: number, Message: string, Data: object}>} 配置数据
     */
    refreshForceReturnChannelConfig: function() {
      return MpAPI.post('/consume/refreshForceReturnChannelConfigData');
    },

    /**
     * 获取用户消费添加页面数据
     * @memberof MpService.Consume
     * @param {Object} params - 请求参数
     * @param {number} params.mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: object}>} 页面数据
     */
    getUserConsumeAdd: function(params) {
      return MpAPI.postFormUrlEncoded('/consume/userConsumeAdd', params);
    },

    /**
     * 获取用户历史列表视图
     * @memberof MpService.Consume
     * @param {Object} params - 请求参数
     * @param {number} params.mallId - 项目ID
     * @param {number} params.consBonusOrigin - 消费积分来源
     * @param {string} [params.cardno] - 卡号
     * @param {string} [params.mobile] - 手机号
     * @param {string} [params.applytimestart] - 申请开始时间
     * @param {string} [params.applytimeend] - 申请结束时间
     * @param {string} [params.tradeSerialNo] - 交易单号
     * @param {string} [params.shopName] - 商户名称
     * @param {number} [params.payType] - 支付类型
     * @param {number} [params.bonusVerifyStatus] - 积分审核状态
     * @param {number} [params.amountStart] - 金额开始
     * @param {number} [params.amountEnd] - 金额结束
     * @param {number} [params.cardtypeid] - 卡类型ID
     * @param {string} [params.createTimeStart] - 创建开始时间
     * @param {string} [params.createTimeEnd] - 创建结束时间
     * @param {number} [params.pageIndex] - 页码
     * @param {number} [params.pageSize] - 每页数量
     * @returns {Promise<{Code: number, Message: string, Data: {Total: number, PageIndex: number, PageSize: number, Items: Array}}>} 用户历史列表数据
     */
    getUserHistoryListView: function(params) {
      return MpAPI.postFormUrlEncoded('/consume/userHistoryListView', params);
    },

    /**
     * 导出用户消费积分
     * @memberof MpService.Consume
     * @param {Object} params - 导出参数
     * @param {number} params.mallId - 项目ID
     * @param {number} params.consBonusOrigin - 消费积分来源
     * @param {string} [params.cardno] - 卡号
     * @param {string} [params.mobile] - 手机号
     * @param {string} [params.applytimestart] - 申请开始时间
     * @param {string} [params.applytimeend] - 申请结束时间
     * @param {string} [params.tradeSerialNo] - 交易单号
     * @param {string} [params.shopName] - 商户名称
     * @param {number} [params.payType] - 支付类型
     * @param {number} [params.bonusVerifyStatus] - 积分审核状态
     * @param {number} [params.amountStart] - 金额开始
     * @param {number} [params.amountEnd] - 金额结束
     * @param {number} [params.cardtypeid] - 卡类型ID
     * @param {string} [params.createTimeStart] - 创建开始时间
     * @param {string} [params.createTimeEnd] - 创建结束时间
     * @param {number} [params.exportCount] - 导出数量
     * @returns {Promise<Blob>} 文件流，自动触发下载
     */
    exportUserHistoryList: function(params) {
      return MpAPI.download('/consume/userHistoryListExpor', params)
        .then(function(blob) {
          MpAPI.downloadBlob(blob, '消费积分_' + new Date().toISOString().split('T')[0] + '.xlsx');
        });
    },

    /**
     * 获取奖励配置模型（撤销修改时使用）
     * @memberof MpService.Consume
     * @param {Object} params - 请求参数
     * @param {number} params.ID - 配置ID
     * @param {number} [params.mallID] - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: string}>} 配置模型
     */
    getBonusConfigModel: function(params) {
      return MpAPI.post('/consume/getBonusConfigModel', params);
    },

    /**
     * 消费积分检查（积分补登前检查）
     * @memberof MpService.Consume
     * @param {Object} params - 请求参数
     * @param {number} params.mallcardid - 会员卡ID
     * @param {string} params.postData - 消费数据
     * @returns {Promise<{Code: number, Message: string, Data: object}>} 检查结果
     */
    checkUserConsumeAdd: function(params) {
      return MpAPI.post('/consume/checkUserConsumeAdd', params);
    }
  },

  /**
   * ==================== POS 管理模块 ====================
   */
  
  /**
   * POS 管理服务
   * @namespace MpService.Pos
   */
  Pos: {
    /**
     * 获取小票拍照积分列表视图
     * @memberof MpService.Pos
     * @param {Object} params - 请求参数
     * @param {number} params.mallID - 项目ID
     * @param {number} [params.pageindex] - 页码
     * @param {number} [params.pagesize] - 每页数量
     * @param {number} [params.status] - 状态
     * @returns {Promise<{Code: number, Message: string, Data: {Total: number, PageIndex: number, PageSize: number, Items: Array<{ID: number, MallID: number, CardNo: string, Mobile: string, ShopName: string, Amount: number, Bonus: number, Status: number, ApplyTime: string, TradeTime: string, ApprovedTime: string, Approver: string}>}}>} 小票拍照积分列表数据
     */
    getTicketListView: function(params) {
      return MpAPI.post('/Pos/PosTicketBonusListView', params);
    },

    /**
     * 获取小票拍照积分详情
     * @memberof MpService.Pos
     * @param {number} id - 小票ID
     * @param {number} mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: {ID: number, MallID: number, CardNo: string, Mobile: string, ShopID: number, ShopName: string, Amount: number, Bonus: number, Status: number, ApplyTime: string, TradeTime: string, PhotoList: Array<string>, VerifyErrCode: number, Remarks: string}}>} 小票详情数据
     */
    getTicketDetail: function(id, mallID) {
      return MpAPI.post('/Pos/PosTicketBonusDetail', { id: id, mallID: mallID });
    },

    /**
     * 编辑小票拍照积分
     * @memberof MpService.Pos
     * @param {number} id - 小票ID（可选，新增时不传）
     * @param {number} mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: {ID: number, MallID: number, ShopList: Array<{ID: number, Name: string}>, CardTypeList: Array<Object>, PayTypeList: Array<Object>}}>} 编辑页面数据
     */
    editTicket: function(id, mallID) {
      return MpAPI.post('/Pos/PosTicketBonusEdit', { id: id, mallID: mallID });
    },

    /**
     * 登记拍照积分
     * @memberof MpService.Pos
     * @param {number} mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: {MallID: number, ShopList: Array<{ID: number, Name: string}>, CardTypeList: Array<Object>}}>} 登记页面数据
     */
    registerTicket: function(mallID) {
      return MpAPI.post('/Pos/RegisterPosTicketBonus', { mallID: mallID });
    },

    /**
     * 执行登记拍照积分
     * @memberof MpService.Pos
     * @param {Object} params - 登记数据
     * @param {string} params.cardNoMobile - 卡号或手机号
     * @param {string} params.postData - 消费数据
     * @returns {Promise<{Code: number, Message: string, Data: null}>} 登记结果
     */
    doRegisterTicket: function(params) {
      return MpAPI.post('/Pos/DoRegisterPosTicketBonus', params);
    },

    /**
     * 小票拍照积分编辑提交
     * @memberof MpService.Pos
     * @param {Object} params - 提交数据
     * @param {string} params.op - 操作类型
     * @param {string} params.postData - 表单数据
     * @returns {Promise<{Code: number, Message: string, Data: {ID: number, Status: number, Bonus: number}}>} 提交结果
     */
    doEditTicket: function(params) {
      return MpAPI.post('/Pos/DoPosTicketBonusEdit', params);
    },

    /**
     * 小票拍照积分重试
     * @memberof MpService.Pos
     * @param {number} id - 小票ID
     * @param {number} mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: {ID: number, Status: number, Bonus: number}}>} 重试结果
     */
    reSubmitTicket: function(id, mallID) {
      return MpAPI.post('/Pos/DoPosTicketBonusReSubmit', { id: id, mallID: mallID });
    },

    /**
     * 小票拍照积分批量重试
     * @memberof MpService.Pos
     * @param {Array<number>} idList - 小票ID列表
     * @param {number} mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: {SuccessCount: number, FailCount: number}}>} 批量重试结果
     */
    batchReSubmitTicket: function(idList, mallID) {
      return MpAPI.post('/Pos/DoPosTicketBonusBatchReSubmit', { idList: idList, mallID: mallID });
    },

    /**
     * 小票拍照积分批量驳回
     * @memberof MpService.Pos
     * @param {Array<number>} idList - 小票ID列表
     * @param {string} reason - 驳回原因
     * @param {number} mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: {SuccessCount: number, FailCount: number}}>} 批量驳回结果
     */
    batchRejectTicket: function(idList, reason, mallID) {
      return MpAPI.post('/Pos/DoPosTicketBonusBatchRejectSubmit', { 
        idList: idList, 
        reason: reason, 
        mallID: mallID 
      });
    },

    /**
     * AI 小票识别
     * @memberof MpService.Pos
     * @param {string} photo - 图片路径
     * @param {number} mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: {ShopName: string, Amount: number, TradeTime: string, TradeSerialNo: string, DiscernStatus: number, DiscernResult: Object}}>} AI 识别结果
     */
    aiRecognize: function(photo, mallID) {
      return MpAPI.post('/Pos/DoReceiptDiscern', { photo: photo, mallID: mallID });
    },

    /**
     * 导出拍照积分列表
     * @memberof MpService.Pos
     * @param {Object} params - 导出参数
     * @param {number} params.mallId - 项目ID
     * @returns {Promise<Blob>} 文件流，自动触发下载
     */
    exportTickets: function(params) {
      return MpAPI.download('/Pos/ExportPosTicketBonusByCondition', params)
        .then(function(blob) {
          MpAPI.downloadBlob(blob, '小票记录_' + new Date().toISOString().split('T')[0] + '.xlsx');
        });
    },

    /**
     * 获取客服台积分列表视图
     * @memberof MpService.Pos
     * @param {Object} params - 请求参数
     * @param {number} params.mallID - 项目ID
     * @param {number} [params.pageindex] - 页码
     * @param {number} [params.pagesize] - 每页数量
     * @returns {Promise<{Code: number, Message: string, Data: {Total: number, PageIndex: number, PageSize: number, Items: Array<{ID: number, MallID: number, CardNo: string, Mobile: string, Amount: number, Bonus: number, Status: number, ApplyTime: string, VerifyErrCode: number}>}}>} 客服台积分列表数据
     */
    getCsTicketListView: function(params) {
      return MpAPI.post('/Pos/CsTicketBonusListView', params);
    },

    /**
     * 获取客服台积分详情
     * @memberof MpService.Pos
     * @param {number} id - 客服台积分ID
     * @param {number} mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: {ID: number, MallID: number, CardNo: string, Mobile: string, Amount: number, Bonus: number, Status: number, ApplyTime: string, PhotoList: Array<string>, VerifyErrCode: number, Remarks: string}}>} 客服台积分详情数据
     */
    getCsTicketDetail: function(id, mallID) {
      return MpAPI.post('/Pos/CsTicketBonusDetail', { id: id, mallID: mallID });
    },

    /**
     * 编辑客服台积分
     * @memberof MpService.Pos
     * @param {number} id - 客服台积分ID（可选，新增时不传）
     * @param {number} mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: {ID: number, MallID: number, CardTypeList: Array<Object>, PayTypeList: Array<Object>, QuickReplyList: Array<Object>}}>} 编辑页面数据
     */
    editCsTicket: function(id, mallID) {
      return MpAPI.post('/Pos/CsTicketBonusEdit', { id: id, mallID: mallID });
    },

    /**
     * 客服台积分编辑提交
     * @memberof MpService.Pos
     * @param {Object} params - 提交数据
     * @param {number} params.userID - 用户ID
     * @param {number} params.mallID - 项目ID
     * @param {string} params.cardNoMobile - 卡号或手机号
     * @param {string} params.postData - 表单数据
     * @param {string} [params.checkCode] - 验证码
     * @returns {Promise<{Code: number, Message: string, Data: null}>} 提交结果
     */
    doEditCsTicket: function(params) {
      return MpAPI.post('/Pos/DoCsTicketBonusEdit', params);
    },

    /**
     * 客服台积分重试
     * @memberof MpService.Pos
     * @param {number} id - 客服台积分ID
     * @param {number} mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: {ID: number, Status: number, Bonus: number}}>} 重试结果
     */
    reSubmitCsTicket: function(id, mallID) {
      return MpAPI.post('/Pos/DoCsTicketBonusReSubmit', { id: id, mallID: mallID });
    },

    /**
     * 导出客服台积分列表
     * @memberof MpService.Pos
     * @param {Object} params - 导出参数
     * @param {number} params.mallId - 项目ID
     * @returns {Promise<Blob>} 文件流，自动触发下载
     */
    exportCsTickets: function(params) {
      return MpAPI.download('/Pos/ExportCsTicketBonusByCondition', params)
        .then(function(blob) {
          MpAPI.downloadBlob(blob, '客服台积分_' + new Date().toISOString().split('T')[0] + '.xlsx');
        });
    },

    /**
     * 获取快捷回复列表
     * @memberof MpService.Pos
     * @param {Object} params - 请求参数
     * @param {number} params.mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: {Total: number, PageIndex: number, PageSize: number, Items: Array<{ID: number, MallID: number, ReplyType: string, Content: string, IsEnable: boolean}>}}>} 快捷回复列表数据
     */
    getQuickReplyList: function(params) {
      return MpAPI.post('/Pos/QuickReplyListView', params);
    },

    /**
     * 保存快捷回复
     * @memberof MpService.Pos
     * @param {string} postData - 快捷回复数据
     * @returns {Promise<{Code: number, Message: string, Data: null}>} 保存结果
     */
    saveQuickReply: function(postData) {
      return MpAPI.post('/Pos/DoQuickReplySave', { postData: postData });
    },

    /**
     * 删除快捷回复
     * @memberof MpService.Pos
     * @param {number} id - 快捷回复ID
     * @param {number} mallId - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: null}>} 删除结果
     */
    deleteQuickReply: function(id, mallId) {
      return MpAPI.post('/Pos/DoDelQuickReply', { id: id, mallId: mallId });
    }
  },

  /**
   * ==================== 消费审计管理模块 ====================
   */
  
  /**
   * 消费审计服务
   * @namespace MpService.ConsumeAudit
   */
  ConsumeAudit: {
    /**
     * 消费积分审计任务列表视图
     * @memberof MpService.ConsumeAudit
     * @param {Object} params - 请求参数
     * @param {number} params.mallID - 项目ID
     * @param {number} [params.groupID] - 分组ID
     * @param {string} [params.taskName] - 任务名称
     * @param {number} [params.status] - 状态
     * @param {string} [params.startTimeStart] - 开始时间起
     * @param {string} [params.startTimeEnd] - 开始时间止
     * @param {string} [params.endTimeStart] - 结束时间起
     * @param {string} [params.endTimeEnd] - 结束时间止
     * @param {string} [params.createTimeStart] - 创建时间起
     * @param {string} [params.createTimeEnd] - 创建时间止
     * @param {number} [params.pageIndex] - 页码
     * @param {number} [params.pageSize] - 每页数量
     * @returns {Promise<{Code: number, Message: string, Data: {Total: number, PageIndex: number, PageSize: number, Items: Array}}>} 审计任务列表数据
     */
    getTaskListView: function(params) {
      return MpAPI.post('/consumeAudit/consumeBonusAuditTaskListView', params);
    },

    /**
     * 消费积分审计任务编辑页面数据准备
     * @memberof MpService.ConsumeAudit
     * @param {Object} params - 请求参数
     * @param {number} [params.id] - 任务ID（新增时不传）
     * @param {number} params.mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: object}>} 编辑页面数据
     */
    getTaskEdit: function(params) {
      return MpAPI.post('/consumeAudit/consumeBonusAuditTaskEdit', params);
    },

    /**
     * 消费积分审计商户列表
     * @memberof MpService.ConsumeAudit
     * @param {Object} params - 请求参数
     * @param {number} [params.id] - 任务ID
     * @param {number} params.mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: object}>} 商户列表数据
     */
    getAuditShopList: function(params) {
      return MpAPI.post('/consumeAudit/consumeBonusAuditShopList', params);
    },

    /**
     * 执行消费积分审计任务新增编辑
     * @memberof MpService.ConsumeAudit
     * @param {Object} params - 请求参数
     * @param {string} params.postData - 任务数据
     * @returns {Promise<{Code: number, Message: string, Data: {ID: number}}>} 编辑结果
     */
    doTaskEdit: function(params) {
      return MpAPI.postFormData('/consumeAudit/doConsumeBonusAuditTaskEdit', params);
    },

    /**
     * 删除消费积分审计任务
     * @memberof MpService.ConsumeAudit
     * @param {Object} params - 请求参数
     * @param {number} params.id - 任务ID
     * @param {number} params.mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: object}>} 删除结果
     */
    doDelTask: function(params) {
      return MpAPI.post('/consumeAudit/doDelConsBonusAuditTask', params);
    },

    /**
     * 消费积分审计页面数据获取
     * @memberof MpService.ConsumeAudit
     * @param {Object} params - 请求参数
     * @param {number} [params.mallID] - 项目ID
     * @param {number} params.taskID - 任务ID
     * @returns {Promise<{Code: number, Message: string, Data: object}>} 审计页面数据
     */
    getAuditPage: function(params) {
      return MpAPI.post('/consumeAudit/consumeBonusAudit', params, {query:params});
    },

    /**
     * 执行消费积分审计
     * @memberof MpService.ConsumeAudit
     * @param {Object} params - 请求参数
     * @param {string} params.postData - 审计数据
     * @returns {Promise<{Code: number, Message: string, Data: object}>} 审计结果
     */
    doAudit: function(params) {
      return MpAPI.post('/consumeAudit/doConsumeBonusAudit', params);
    },

    /**
     * 消费积分审计错误类型新增编辑
     * @memberof MpService.ConsumeAudit
     * @param {Object} params - 请求参数
     * @param {number} params.mallID - 项目ID
     * @param {string} params.errorTypeData - 错误类型数据
     * @returns {Promise<{Code: number, Message: string, Data: object}>} 编辑结果
     */
    doErrorTypeEdit: function(params) {
      return MpAPI.post('/consumeAudit/doConsBonusAuditErrorTypeEdit', params);
    },

    /**
     * 获取消费积分审计错误类型列表
     * @memberof MpService.ConsumeAudit
     * @param {Object} params - 请求参数
     * @param {number} params.mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: object}>} 错误类型列表
     */
    getErrorTypeList: function(params) {
      return MpAPI.post('/consumeAudit/getConsBonusAuditErrorTypeList', params);
    },

    /**
     * 根据ID获取消费积分审计任务详情
     * @memberof MpService.ConsumeAudit
     * @param {Object} params - 请求参数
     * @param {number} params.id - 任务ID
     * @param {number} params.mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: object}>} 审计任务详情
     */
    getConsBonusAuditTaskByID: function(params) {
      return MpAPI.post('/consumeAudit/getConsBonusAuditTaskByID', null, {query: { id: params.id, mallID: params.mallID }});
    },

    /**
     * 消费积分审计记录列表视图
     * @memberof MpService.ConsumeAudit
     * @param {Object} params - 请求参数
     * @param {number} params.taskID - 任务ID
     * @param {number} params.mallID - 项目ID
     * @param {string} [params.cardno] - 卡号
     * @param {string} [params.mobile] - 手机号
     * @param {number} [params.status] - 状态
     * @param {number} [params.errorType] - 错误类型
     * @param {string} [params.applyTimeStart] - 申请开始时间
     * @param {string} [params.applyTimeEnd] - 申请结束时间
     * @param {number} [params.pageIndex] - 页码
     * @param {number} [params.pageSize] - 每页数量
     * @returns {Promise<{Code: number, Message: string, Data: {Total: number, PageIndex: number, PageSize: number, Items: Array}}>} 审计记录列表数据
     */
    getRecordListView: function(params) {
      return MpAPI.post('/consumeAudit/consumeBonusAuditRecordListView', params);
    },

    /**
     * 根据ID查询消费积分审计记录信息
     * @memberof MpService.ConsumeAudit
     * @param {Object} params - 请求参数
     * @param {number} params.id - 记录ID
     * @param {number} params.mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: object}>} 审计记录详情
     */
    getRecordByID: function(params) {
      return MpAPI.post('/consumeAudit/getConsBonusHistoryByID', params);
    },

    /**
     * 消费积分审计完成
     * @memberof MpService.ConsumeAudit
     * @param {Object} params - 请求参数
     * @param {number} [params.mallID] - 项目ID
     * @param {number} params.taskID - 任务ID
     * @returns {Promise<{Code: number, Message: string, ConsumeBonusAuditTask: object, AuditCount: number, MallId: number, CurrentUser: string}>} 完成结果
     */
    doComplete: function(params) {
      return MpAPI.post('/consumeAudit/consumeBonusAuditComplete', null, {query: params});
    },

    /**
     * 终止消费积分审计任务
     * @memberof MpService.ConsumeAudit
     * @param {Object} params - 请求参数
     * @param {number} params.id - 任务ID
     * @param {number} params.mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: object}>} 终止结果
     */
    doEndTask: function(params) {
      return MpAPI.post('/consumeAudit/doEndConsBonusAuditTask', params);
    },

    /**
     * 返还消费积分审计
     * @memberof MpService.ConsumeAudit
     * @param {Object} params - 请求参数
     * @param {number} params.id - 审计记录ID
     * @param {number} params.mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: object}>} 返还结果
     */
    returnBonus: function(params) {
      return MpAPI.post('/consumeAudit/returnConsumeBonusAudit', params, {query: params});
    },

    /**
     * 消费积分审计记录列表导出
     * @memberof MpService.ConsumeAudit
     * @param {Object} params - 导出参数
     * @param {number} [params.mallID] - 项目ID
     * @param {number} [params.taskID] - 任务ID
     * @param {number} [params.exportCount] - 导出数量
     * @returns {Promise<Blob>} 文件流，自动触发下载
     */
    exportRecords: function(params) {
      return MpAPI.download('/consumeAudit/consBonusAuditRecordExpor', params)
        .then(function(blob) {
          MpAPI.downloadBlob(blob, '审计记录_' + new Date().toISOString().split('T')[0] + '.xlsx');
        });
    }
  },

  /**
   * ==================== AI 小票 SaaS 管理模块 ====================
   */
  
  /**
   * AI 小票 SaaS 服务
   * @namespace MpService.AiReceiptSaaS
   */
  AiReceiptSaaS: {
    /**
     * 获取商户规则列表页面配置
     * @memberof MpService.AiReceiptSaaS
     * @param {Object} params - 请求参数
     * @param {number} params.mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: {isHasBatchUpload: boolean, isShopRuleExport: boolean, siteDomain_MallMp: string}}>} 页面配置数据
     */
    getShopRuleConfigListConfig: function(params) {
      return MpAPI.post('/AiReceiptSaaS/ReceiptShopRuleConfig', null, { query: params });
    },

    /**
     * 获取小票规则配置-项目规则（含完整页面渲染数据）
     * @memberof MpService.AiReceiptSaaS
     * @param {number} mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: {
     *   mall: {ID: number, Name: string},
     *   rvMallRuleConfig: Object,
     *   baseQuickReplyList: Array<{ID: number, ReplyType: string, ReplyMaxType: number, ReplyContent: string}>,
     *   rvMallQuickReplyList: Array<{ID: number, ReplyType: string, ReplyMaxType: number, ReplyContent: string}>,
     *   currentDate: string
     * }}>} 项目规则配置完整数据
     */
    getMallRuleConfig: function(mallID) {
      return MpAPI.post('/AiReceiptSaaS/ReceiptMallRuleConfig', { mallID: mallID });
    },

    /**
     * 获取小票规则配置-商户层
     * @memberof MpService.AiReceiptSaaS
     * @param {number|Object} idOrParams - 商户规则ID 或 包含 id/mallID 的参数对象
     * @param {number} [idOrParams.id] - 商户规则ID
     * @param {number} [idOrParams.mallID] - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: {ID: number, MallID: number, ShopID: number, ShopName: string, RuleConfig: Object, IsEnable: boolean}}>} 商户规则配置数据
     */
    getShopRuleConfig: function(idOrParams) {
      var params = (idOrParams && typeof idOrParams === 'object')
        ? idOrParams
        : { id: idOrParams };
      return MpAPI.post('/AiReceiptSaaS/ReceiptShopRuleConfig', params, { query: params });
    },

    /**
     * 获取小票商户层规则列表
     * @memberof MpService.AiReceiptSaaS
     * @param {Object} params - 请求参数
     * @param {number} params.mallID - 项目ID
     * @param {number} [params.pageindex] - 页码
     * @param {number} [params.pagesize] - 每页数量
     * @returns {Promise<{Code: number, Message: string, Data: {Total: number, PageIndex: number, PageSize: number, Items: Array<{ID: number, MallID: number, ShopID: number, ShopName: string, IsEnable: boolean, CreateTime: string}>}}>} 商户层规则列表数据
     */
    getShopRuleList: function(params) {
      return MpAPI.post('/AiReceiptSaaS/ReceiptShopRuleConfigListView', params);
    },

    /**
     * 获取小票审核用量统计
     * @memberof MpService.AiReceiptSaaS
     * @param {number} mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: {MallID: number, TotalCount: number, UsedCount: number, RemainingCount: number, StatisticList: Array<Object>}}>} 用量统计数据
     */
    getDosageStatistic: function(mallID) {
      return MpAPI.post('/AiReceiptSaaS/ReceiptDosageStatistic', { mallID: mallID });
    },

    /**
     * 获取小票审核用量统计列表
     * @memberof MpService.AiReceiptSaaS
     * @param {Object} params - 请求参数
     * @param {number} params.mallID - 项目ID
     * @param {number} [params.pageindex] - 页码
     * @param {number} [params.pagesize] - 每页数量
     * @returns {Promise<{Code: number, Message: string, Data: {Total: number, PageIndex: number, PageSize: number, Items: Array<{MallID: number, StatDate: string, TotalCount: number, UsedCount: number, RemainingCount: number}>}}>} 用量统计列表数据
     */
    getDosageStatisticList: function(params) {
      return MpAPI.post('/AiReceiptSaaS/ReceiptDosageStatisticListView', params);
    },

    /**
     * 小票抽样复审
     * @memberof MpService.AiReceiptSaaS
     * @param {number} mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: {MallID: number, SampleList: Array<Object>, ReVerifyConfig: Object}}>} 抽样复审页面数据
     */
    sampleReVerify: function(mallID) {
      return MpAPI.post('/AiReceiptSaaS/ReceiptSampleReVerifyEdit', { mallID: mallID });
    },

    /**
     * 获取小票审核编辑页面完整配置（含拍照积分单数据、OCR识别结果、快捷回复列表等）
     * @memberof MpService.AiReceiptSaaS
     * @param {Object} params - 请求参数
     * @param {number} params.mallID - 项目ID
     * @param {number} [params.id] - 小票ID（可选，不传则自动分配一条待审核单）
     * @returns {Promise<{Code: number, Message: string, Data: {
     *   posTicketBonus: Object,
     *   rdResult: Object,
     *   ocrShop: Object,
     *   ocrShopID: number,
     *   nextID: number,
     *   isShowResult: number,
     *   currentuser: string,
     *   qrlist: Array<{ReplyType: string, ReplyContent: string, ReplyMaxType: number}>,
     *   shopBonusRuleTypeDict: Array<{Key: number, Value: string}>,
     *   defaultPhotoSrc: string,
     *   SiteDomain_Res: string
     * }>>} 页面完整配置数据
     */
    getPosTicketBonusEditConfig: function(params) {
      return MpAPI.post('/AiReceiptSaaS/PosTicketBonusEdit', params);
    }
  },

  /**
   * ==================== 支付宝配置管理模块 ====================
   */
  
  /**
   * 支付宝配置服务
   * @namespace MpService.AliPay
   */
  AliPay: {
    /**
     * 获取支付宝会员卡配置
     * @memberof MpService.AliPay
     * @param {Object} params - 请求参数
     * @param {number} params.mallID - 项目ID
     * @param {number} [params.groupID] - 分组ID
     * @returns {Promise<{Code: number, Message: string, Data: {ID: number, MallID: number, DiyCardTitle: string, RedirectUrl: string, CloudMallRedirectUrl: string, OpenCardGuide: string, CardBgImage: string, IsDiyCardTitile: boolean, CardNoShowWays: number, IsShowInfoBar: boolean, InfoShowContent: Array<number>, SysFunctionResList: Array<Object>, SysFunctionResActionList: Array<Object>, SysFunctionResPrivilegeList: Array<Object>}}>} 会员卡配置数据
     */
    getMemberCardConfig: function(params) {
      return MpAPI.postFormData('/aliPay/aliPayMemberCardConfig', params);
    },

    /**
     * 获取支付宝会员卡配置（旧版）
     * @memberof MpService.AliPay
     * @param {number} mallId - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: {MallID: number, TemplateID: string, AppID: string, MCCSNSDataList: Array<Object>, IsEnable: boolean}}>} 会员卡配置数据
     */
    getCardConfig: function(mallId) {
      return MpAPI.post('/aliPay/aliPayMemberCardConfig', { mallId: mallId });
    },

    /**
     * 支付宝 CRM 配置编辑
     * @memberof MpService.AliPay
     * @param {Object} params - 配置数据
     * @param {string} params.formData - 表单数据
     * @param {string} [params.resListData] - 资源列表数据
     * @param {string} [params.resActionListData] - 资源动作列表数据
     * @param {string} [params.resPrivilegeListData] - 权益列表数据
     * @returns {Promise<{Code: number, Message: string, Data: null}>} 编辑结果
     */
    saveCardConfig: function(params) {
      return MpAPI.post('/aliPay/aliPayCRMConfigDoEdit', params);
    },

    /**
     * 获取支付宝开卡配置
     * @memberof MpService.AliPay
     * @param {number} data - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: {MallID: number, AppID: string, OpenCardURL: string, FormFieldList: Array<Object>}}>} 开卡配置数据
     */
    getOpenCardConfig: function(data) {
      return MpAPI.postFormData('/aliPay/aliPayOpenCardConfig', data);
    },

    /**
     * 支付宝开卡配置编辑
     * @memberof MpService.AliPay
     * @param {string} formData - 表单数据
     * @returns {Promise<{Code: number, Message: string, Data: null}>} 编辑结果
     */
    saveOpenCardConfig: function(formData) {
      return MpAPI.post('/aliPay/aliPayOpenCardConfigDoEdit', { formData: formData });
    }
  },

  /**
   * ==================== 积分管理模块 ====================
   */
  
  /**
   * 积分管理服务
   * @namespace MpService.Bonus
   */
  Bonus: {
    /**
     * 获取积分清零配置
     * @memberof MpService.Bonus
     * @param {Object} params - 查询参数
     * @param {number} params.mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: {ID: number, MallID: number, DisplayMonthCount: number}}>} 清零配置数据
     */
    getClearConfig: function(params) {
      return MpAPI.postFormData('/Bonus/BonusClearConfig', params);
    },

    /**
     * 保存积分清零配置
     * @memberof MpService.Bonus
     * @param {Object} params - 配置数据
     * @param {number} params.MallID - 项目ID
     * @param {number} [params.ID] - 配置ID
     * @param {number} [params.DisplayMonthCount] - 显示月数
     * @returns {Promise<{Code: number, Message: string, Data: null}>} 保存结果
     */
    saveClearConfig: function(params) {
      return MpAPI.postFormData('/bonus/doEditBonusClearConfig', {
        postData: JSON.stringify(params)
      });
    },

    /**
     * 保存积分清零规则
     * @memberof MpService.Bonus
     * @param {Array<Object>} formdata - 规则列表
     * @param {number} formdata[].ID - 规则ID
     * @param {number} formdata[].MallID - 项目ID
     * @param {string} formdata[].ClearTime - 清零开始时间(MM-dd格式)
     * @param {number} formdata[].ClearYear - 清零年份
     * @param {string} formdata[].ClearEndTime - 清零结束时间(MM-dd格式)
     * @returns {Promise<{Code: number, Message: string, Data: null}>} 保存结果
     */
    saveClearRule: function(formdata) {
      return MpAPI.postFormUrlEncoded('/bonus/doEditBonusClearRule', formdata, {query: {mallId: Menu.mallID}});
    },

    /**
     * 获取积分清零规则页面数据
     * @memberof MpService.Bonus
     * @param {Object} params - 查询参数
     * @param {number} params.mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: {hasPermission: boolean, bonusClearRuleList: Array, bonusClearYearDict: Object}}>} 页面数据
     */
    getClearRuleData: function(params) {
      return MpAPI.post('/Bonus/BonusClearRule', params);
    },

    /**
     * 验证积分清零规则
     * @memberof MpService.Bonus
     * @param {Array<Object>} formdata - 规则列表
     * @returns {Promise<{code: number, err: string}>} 验证结果
     */
    verifyClearRule: function(formdata) {
      return MpAPI.postFormUrlEncoded('/bonus/doEditBonusClearRuleVerify', formdata, {query: {mallId: Menu.mallID}});
    },

    /**
     * 删除积分清零规则
     * @memberof MpService.Bonus
     * @param {number} id - 规则ID
     * @param {number} mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: null}>} 删除结果
     */
    deleteClearRule: function(id, mallID) {
      return MpAPI.post('/bonus/updateStatusBonusClearRule', { id: id, status: -1 });
    },

    /**
     * 获取积分清除历史列表
     * @memberof MpService.Bonus
     * @param {Object} params - 查询参数
     * @param {number} params.mallId - 项目ID
     * @param {string} [params.batchID] - 外部单据号
     * @param {string} [params.bonusStartTime] - 开始时间
     * @param {string} [params.bonusEndTime] - 结束时间
     * @param {number} [params.pageIndex] - 页码
     * @param {number} [params.pageSize] - 每页数量
     * @returns {Promise<{Code: number, Message: string, Data: {Total: number, PageIndex: number, PageSize: number, Items: Array<{ID: number, BatchID: string, ClearTime: string, ClearCount: number, ClearBonus: number, Status: number, CreateTime: string}>}}>} 清除历史列表数据
     */
    getClearHistoryList: function(params) {
      return MpAPI.post('/bonus/bonusClearHistoryListView', params);
    },

    /**
     * 导出积分清除历史
     * @memberof MpService.Bonus
     * @param {Object} params - 导出参数
     * @param {number} params.mallId - 项目ID
     * @param {string} [params.batchID] - 外部单据号
     * @param {string} [params.bonusStartTime] - 开始时间
     * @param {string} [params.bonusEndTime] - 结束时间
     * @returns {Promise<Blob>} 文件流，自动触发下载
     */
    exportClearHistory: function(params) {
      return MpAPI.download('/bonus/bonusClearHistoryExport', params)
        .then(function(blob) {
          MpAPI.downloadBlob(blob, '积分清除历史_' + new Date().toISOString().split('T')[0] + '.xlsx');
        });
    },

    /**
     * 获取退货退积分规则
     * @memberof MpService.Bonus
     * @param {Object} params - 查询参数
     * @param {number} params.mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: {ID: number, MallID: number, CanByReturnDay: number, LowerLimitBonus: number, IsOpenReturnCoupon: boolean}}>} 规则数据
     */
    getReturnBonusRule: function(params) {
      return MpAPI.postFormData('/bonus/returnBonusRule', params);
    },

    /**
     * 保存返积分规则
     * @memberof MpService.Bonus
     * @param {Object} params - 规则数据
     * @param {number} params.MallID - 项目ID
     * @param {number} [params.ID] - 规则ID
     * @param {number} params.CanByReturnDay - 可退积分天数(1-30)
     * @param {number} params.LowerLimitBonus - 积分下限
     * @param {boolean} [params.IsOpenReturnCoupon] - 是否退券
     * @returns {Promise<{Code: number, Message: string, Data: null}>} 保存结果
     */
    saveReturnBonusRule: function(params) {
      return MpAPI.postFormData('/bonus/doEditReturnBonusRule', {
        postData: JSON.stringify(params)
      });
    },

    /**
     * 退货退积分
     * @memberof MpService.Bonus
     * @param {Object} params - 退货参数
     * @param {number} params.mallID - 项目ID
     * @param {number} params.cid - 消费记录ID
     * @param {number} params.uid - 用户ID
     * @param {number} params.returnAmount - 退货金额
     * @param {number} [params.returnAmountDifference] - 差价金额
     * @param {number} [params.currentReturnID] - 当前退货ID
     * @param {boolean} [params.isAmountDifference] - 是否有差价
     * @param {number} params.tradeID - 交易ID
     * @param {string} [params.selRewardList] - 选择的奖励列表(JSON字符串)
     * @param {string} [params.remarks] - 备注
     * @returns {Promise<{Code: number, Message: string, Data: {CurrentReturnID: number}}>} 退货结果
     */
    returnConsume: function(params) {
      return MpAPI.postFormUrlEncoded('/bonus/returnConsume', params);
    },

    /**
     * 获取返积分历史列表
     * @memberof MpService.Bonus
     * @param {Object} params - 查询参数
     * @param {number} params.mallid - 项目ID
     * @param {string} [params.cardNo] - 会员卡号
     * @param {string} [params.mobile] - 手机号
     * @param {string} [params.tradeStartTime] - 消费开始时间
     * @param {string} [params.tradeEndTime] - 消费结束时间
     * @param {string} [params.returnBonusStartTime] - 退积分开始时间
     * @param {string} [params.returnBonusEndTime] - 退积分结束时间
     * @param {string} [params.tradeSerialNo] - 消费单号
     * @param {string} [params.shopName] - 商户名称
     * @param {boolean} [params.bonusNeedDifference] - 补差提交状态
     * @param {number} [params.bonusSyncState] - 异步处理状态
     * @param {number} [params.status] - 状态
     * @param {number} [params.pageIndex] - 页码
     * @param {number} [params.pageSize] - 每页数量
     * @returns {Promise<{Code: number, Message: string, Data: {Total: number, PageIndex: number, PageSize: number, Items: Array}}>} 返积分历史列表数据
     */
    getReturnBonusHistoryList: function(params) {
      return MpAPI.postFormUrlEncoded('/bonus/returnBonusHistoryListView', params);
    },

    /**
     * 获取返积分历史详情
     * @memberof MpService.Bonus
     * @param {Object} params - 查询参数
     * @param {number} params.rid - 记录ID
     * @param {number} params.mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: {ReturnBonusHistory: Object, ReturnConsumeRewardList: Array}}>} 返积分历史详情数据
     */
    getReturnBonusHistoryDetail: function(params) {
      return MpAPI.postFormUrlEncoded('/bonus/returnBonusHistoryDetail', params);
    },

    /**
     * 获取退货退积分页面数据
     * @memberof MpService.Bonus
     * @param {Object} params - 查询参数
     * @param {number} params.mallID - 项目ID
     * @param {number} params.cid - 消费记录ID
     * @param {number} [params.currentReturnID] - 当前退货ID
     * @param {number} [params.groupID] - 分组ID
     * @param {number} [params.tab] - 标签页索引
     * @returns {Promise<{Code: number, Message: string, Data: Object}>} 退货退积分页面数据
     */
    getReturnCommodityBonusData: function(params) {
      return MpAPI.post('/bonus/ReturnCommodityBonus', params, {query: params});
    },

    /**
     * 导出返积分历史
     * @memberof MpService.Bonus
     * @param {Object} params - 导出参数
     * @returns {Promise<Blob>} 文件流，自动触发下载
     */
    exportReturnBonusHistory: function(params) {
      return MpAPI.download('/bonus/exportReturnBonusHistoryByCondition', params)
        .then(function(blob) {
          MpAPI.downloadBlob(blob, '返积分历史_' + new Date().toISOString().split('T')[0] + '.xlsx');
        });
    },

    /**
     * 返积分差价处理
     * @memberof MpService.Bonus
     * @param {Object} params - 差价参数
     * @param {number} params.mallID - 项目ID
     * @param {number} params.cid - 消费记录ID
     * @param {number} params.returnAmountDifference - 差价金额
     * @returns {Promise<{Code: number, Message: string, Data: null}>} 处理结果
     */
    saveReturnBonusDifference: function(params) {
      return MpAPI.post('/bonus/returnBonusDifference', params);
    },

    /**
     * 检查用户积分添加
     * @memberof MpService.Bonus
     * @param {string} cardNoMobile - 会员卡号或手机号
     * @param {number} mallId - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: {userID: number, CardNo: string, Mobile: string, CardTitle: string, bonus: number, CreateTime: string, ApplyTime: string, MallID: number}}>} 用户信息
     */
    checkUserBonusAdd: function(cardNoMobile, mallId) {
      return MpAPI.postFormUrlEncoded('/bonus/checkUserBonusAdd', { cardNoMobile: cardNoMobile, mallId: mallId });
    },

    /**
     * 用户积分添加
     * @memberof MpService.Bonus
     * @param {Object} params - 积分数据
     * @param {number} params.UserID - 用户ID
     * @param {number} params.MallID - 项目ID
     * @param {string} params.BonusTime - 积分时间
     * @param {number} params.Bonus - 积分值（正数为增加，负数为减少）
     * @param {string} [params.Desc] - 描述
     * @returns {Promise<{Code: number, Message: string, Data: null}>} 操作结果
     */
    saveUserBonusAdd: function(params) {
      return MpAPI.post('/bonus/doUserBonusAdd', params);
    },

    /**
     * 获取会员积分操作页面配置
     * @memberof MpService.Bonus
     * @param {Object} params - 查询参数
     * @param {number} params.mallID - 项目ID
     * @returns {Promise<{Code: number, Message: string, Data: {mallName: string, creatorID: string, creator: string, bonusRemarkConfig: Object}}>} 页面配置数据
     */
    getUserBonusAddConfig: function(params) {
      return MpAPI.postFormData('/bonus/userBonusAdd', params);
    },

    /**
     * 获取用户积分历史列表
     * @memberof MpService.Bonus
     * @param {Object} params - 查询参数
     * @param {number} params.mallId - 项目ID
     * @param {string} [params.cardNo] - 会员卡号
     * @param {string} [params.mobile] - 手机号
     * @param {number} [params.bonusType] - 积分类型
     * @param {string} [params.bonusstartTime] - 积分开始时间
     * @param {string} [params.bonusendTime] - 积分结束时间
     * @param {number} [params.bonusVerifyStatus] - 积分状态
     * @param {number} [params.bonusAsyncStatus] - 异步处理状态
     * @param {number} [params.pageIndex] - 页码
     * @param {number} [params.pageSize] - 每页数量
     * @returns {Promise<{Code: number, Message: string, Data: {Total: number, PageIndex: number, PageSize: number, Items: Array}}>} 用户积分历史列表数据
     */
    getUserHistoryList: function(params) {
      return MpAPI.postFormUrlEncoded('/bonus/userHistoryListView', params);
    },

    /**
     * 获取会员积分查询页面配置
     * @memberof MpService.Bonus
     * @param {Object} params - 查询参数
     * @param {number} params.mallID - 项目ID
     * @param {number} [params.groupID] - 分组ID
     * @returns {Promise<{Code: number, Message: string, Data: {mallName: string, hasEditPermission: boolean, hasExportPermission: boolean, bonusActionDict: Array, bonusVerifyStatusDict: Array, bonusAsyncStatusDict: Array, cmsUser: Object, siteDomain_MallMp: string}}>} 页面配置数据
     */
    getUserHistoryListConfig: function(params) {
      return MpAPI.post('/bonus/userHistoryListConfig', params);
    },

    /**
     * 导出用户积分历史
     * @memberof MpService.Bonus
     * @param {Object} params - 导出参数
     * @returns {Promise<Blob>} 文件流，自动触发下载
     */
    exportUserHistory: function(params) {
      return MpAPI.download('/bonus/userHistoryExport', params)
        .then(function(blob) {
          MpAPI.downloadBlob(blob, '用户积分历史_' + new Date().toISOString().split('T')[0] + '.xlsx');
        });
    }
  },

  /**
   * ==================== 基础配置管理模块 ====================
   */
  
  /**
   * 基础配置服务
   * @namespace MpService.BaseConfig
   */
  BaseConfig: {
    /**
     * 获取积分备注配置
     * @memberof MpService.BaseConfig
     * @param {Object} params - 请求参数
     * @param {number} params.mallID - 项目ID
     * @param {number} [params.groupID] - 分组ID
     * @returns {Promise<{Code: number, Message: string, Data: {ID: number, MallID: number, OnlyBonusRemark: boolean, OnlyKfRemark: boolean, BonusRemarkList: Array<{Content: string, IsDisplay: number}>, BonusKfRemarkList: Array<{Content: string, IsDisplay: number}>}}>} 积分备注配置数据
     */
    getBonusRemarkConfig: function(params) {
      return MpAPI.postFormData('/baseConfig/bonusRemarkConfig', params);
    },

    /**
     * 保存积分备注配置
     * @memberof MpService.BaseConfig
     * @param {Object} params - 请求参数
     * @param {number} params.mallID - 项目ID
     * @param {string} params.postData - 配置数据
     * @returns {Promise<{Code: number, Message: string, Data: {MallID: number, RemarkList: Array<{ID: number, RemarkType: number, RemarkContent: string, IsEnable: boolean}>}}>} 保存结果
     */
    saveBonusRemarkConfig: function(params) {
      return MpAPI.post('/baseConfig/doBonusRemarkConfig', params);
    }
  }
};

// 导出全局对象
window.MpService = MpService;