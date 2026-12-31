/**
 * @describe: 北京国贸办公页优惠楼层
 * @user: Holmes
 * @date: 2026/11/23
 */
import { createOfficePromotionBehavior } from '../officePromotion.behavior.js'

Component({
  behaviors: [createOfficePromotionBehavior(2, 10)],
})
