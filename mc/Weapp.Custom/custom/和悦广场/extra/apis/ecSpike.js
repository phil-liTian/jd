import instance from './instance'
const baseUrl = 'api/shopping/'
/**
 * @describe: 获取商场秒杀活动名称列表
 * @user: holmes
 * @date: 2023/11/7
 * @params:
 * @return:
 */
export const getSpikeActivityList = (data) => instance(`${baseUrl}heyue/seckill/get/index`,data)
/**
 * @describe: 获取秒杀活动商品
 * @user: holmes
 * @date: 2023/11/7
 * @params:
 * @return:
 */
export const getSpikeGoodsList = (data) => instance(`${baseUrl}heyue/seckill/get/products`,data)
/**
 * @describe: 获取活动秒杀商品
 * @user: holmes
 * @date: 2023/11/7
 * @params:
 * @return:
 */
export const getActivitySpikeGoodsList = (data) => instance(`${baseUrl}heyue/seckill/get/activity`, data)
