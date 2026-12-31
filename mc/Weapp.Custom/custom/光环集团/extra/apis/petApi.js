import { customV3Options,customV3BaseUrl } from './apiConfig'
import instance from './instance'

// TODO: 本地测试用，上线前改回 customV3BaseUrl
const LOCAL_BASE = customV3BaseUrl

/**
 * @typedef {Object} BreedItem
 * @property {number} id - 品种ID
 * @property {string} name - 品种名称
 * @property {'dog'|'cat'|'other'} type - 宠物类型
 * @property {number} sort - 排序
 */

/**
 * @typedef {Object} PetItem
 * @property {number} id - 宠物ID
 * @property {string} name - 宠物昵称
 * @property {string} breedName - 品种名称
 * @property {'dog'|'cat'|'other'} type - 宠物类型
 * @property {'boy'|'girl'} gender - 性别
 * @property {string} birthday - 生日 yyyy-MM-dd
 * @property {string} avatar - 头像URL
 * @property {number} status - 状态
 * @property {string} createTime - 创建时间
 */

/**
 * @typedef {Object} PetDetail
 * @property {number} id - 宠物ID
 * @property {string} name - 宠物昵称
 * @property {number} breedId - 品种ID
 * @property {string} breedName - 品种名称
 * @property {'dog'|'cat'|'other'} type - 宠物类型
 * @property {'boy'|'girl'} gender - 性别
 * @property {string} birthday - 生日 yyyy-MM-dd
 * @property {number} [weight] - 体重（kg）
 * @property {string} avatar - 头像URL
 * @property {number} status - 状态
 * @property {string[]} tags - 标签名称列表
 */

/**
 * @typedef {Object} TagItem
 * @property {number} id - 标签ID
 * @property {string} name - 标签名称
 */

/**
 * 获取宠物品种列表
 * @returns {Promise<{m:1, e:string, d:{bizCode:number, msg:string, data:{list:BreedItem[]}}}>}
 * @example res.d.data.list → BreedItem[]
 */
export const getPetBreedList = data => instance(`${LOCAL_BASE}/GHPet/GetBreedList`, data, false, customV3Options)

/**
 * 获取当前会员的宠物列表（需登录）
 * @returns {Promise<{m:1, e:string, d:{bizCode:number, msg:string, data:{list:PetItem[]}}}>}
 * @example res.d.data.list → PetItem[]
 */
export const getPetList = data => instance(`${LOCAL_BASE}/GHPet/GetPetList`, data, false, customV3Options)

/**
 * 获取宠物详情（需登录）
 * @param {{ PetId: number }} data - 宠物ID
 * @returns {Promise<{m:1, e:string, d:{bizCode:number, msg:string, data:PetDetail}}>}
 * @example res.d.data → PetDetail
 */
export const getPetDetail = data => instance(`${LOCAL_BASE}/GHPet/GetPetDetail`, data, false, customV3Options)

/**
 * 添加或编辑宠物（需登录）
 * @param {{
 *   Id?: number,
 *   Name: string,
 *   BreedId?: number,
 *   BreedName: string,
 *   Type: 'dog'|'cat'|'other',
 *   Gender?: 'boy'|'girl',
 *   Birthday?: string,
 *   Weight?: number,
 *   Tags?: number[],
 *   Avatar: string
 * }} data - Id 有值为编辑，无值为新增
 * @returns {Promise<{m:1, e:string, d:{bizCode:number, msg:string, data:boolean}}>}
 * @example res.d.bizCode === 1 → 成功
 */
export const savePet = data => instance(`${LOCAL_BASE}/GHPet/SavePet`, data, true, customV3Options)

/**
 * 删除宠物（需登录）
 * @param {{ PetId: number }} data - 宠物ID
 * @returns {Promise<{m:1, e:string, d:{bizCode:number, msg:string, data:boolean}}>}
 * @example res.d.bizCode === 1 → 成功
 */
export const deletePet = data => instance(`${LOCAL_BASE}/GHPet/DeletePet`, data, true, customV3Options)

/**
 * 获取宠物标签列表
 * @returns {Promise<{m:1, e:string, d:{bizCode:number, msg:string, data:{list:TagItem[]}}}>}
 * @example res.d.data.list → TagItem[]
 */
export const getTagList = data => instance(`${LOCAL_BASE}/GHPet/GetTagList`, data, false, customV3Options)

/**
 * 获取宠物管理服务协议
 * @returns {Promise<{m:1, e:string, d:{bizCode:number, msg:string, data:{title:string, content:string}}}>}
 * @example res.d.data.title / res.d.data.content
 */
export const getPetAgreement = data => instance(`${LOCAL_BASE}/GHPet/GetAgreement`, data, false, customV3Options)
