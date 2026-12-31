export enum DownLoadEmum {
  /**
   * 消费满赠追溯列表
   */
  ConsumeTrackRecord = 801, // (801, '消费满赠追溯列表'),

  /**
   * 资源推送明细
   */
  ResourceSendResultDetail = 802, //(802, '资源推送明细'),

  /**
   * 权益发放结果汇总
   */
  PlanSendRightsTotalRecord = 803, //(803, '权益发放结果汇总'),

  /**
   * 消息发放结果汇总
   */
  PlanSendMsgsTotalRecord = 804, //(804, '消息发放结果汇总'),

  /**
   * 权益数据
   */
  PlanSendRightRecord = 805, //(805, '权益数据'),

  /**
   * 消息数据
   */
  PlanSendMsgRecord = 806, //(806, '消息数据'),

  /**
   * 卡券数据总览
   */
  CouponOverviewData = 807, //(807, '卡券数据总览'),

  /**
   * 卡券领取/核销转化率
   */
  CouponConvertRate = 808, //(808, '卡券领取_核销转化率'),

  /**
   * 领券数据
   */
  CouponRecieveData = 809, //(809, '领券数据'),

  /**
   * 核券数据
   */
  CouponUsedData = 810, //(810, '核券数据'),

  /**
   * 券领取/券核销7日留存分析
   */
  CouponRemainData = 811, //(811, '券领取_券核销7日留存分析'),

  /**
   * 券核销-衍生消费
   */
  CouponDerivedData = 812, //(812, '券核销-衍生消费'),

  /**
 * 消费满赠追溯列表
 */
  ConsumeTrackOrderUnitExport = 0, // (0, '消费满赠追溯订单合并导出'),

  /**
   * 消费满赠追溯列表
   */
  ConsumeTrackOrderDisUnitExport = 1, // (1, '消费满赠追溯订单拆分导出'),

  /**
   * 消费满赠追溯列表
   */
  ConsumeTrackCouponDisUnitExport = 2, // (2, '消费满赠追溯券码拆分导出'),

  /**
 * 团购追溯订单合并导出
 */
  TuanTrackOrderUnitExport = 0, // (0, '团购追溯订单合并导出'),

  /**
  * 团购追溯订单拆分导出
  */
  TuanTrackOrderDisUnitExport = 1, // (1, '团购追溯订单拆分导出'),
  
  /**
  * 团购追溯券码拆分导出
  */
  TuanTrackCouponDisUnitExport = 2, // (2, '团购追溯券码拆分导出'),
}
