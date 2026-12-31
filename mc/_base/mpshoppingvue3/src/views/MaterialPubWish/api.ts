import axios from 'axios';
import type { WishSearchParams, WishPageResponse, WishDetailResponse, WishFormData } from './etypes';

/**
 * 获取寄语分页列表
 * 
 * @param {WishSearchParams} params - 查询参数
 * @param {number} params.MallID - 商场ID
 * @param {number} params.LabelBackID - 标签背景ID
 * @param {number} params.TitleID - 标题ID
 * @param {number} params.TemplateID - 模板ID
 * @param {number} params.PageIndex - 页码
 * @param {number} params.PageSize - 每页条数
 * @returns {Promise<{ Code: number; Data: WishPageResponse; Message: string }>} 返回分页数据
 */
export async function MaterialPubWishGetPageListAPI(params: WishSearchParams): Promise<{ Code: number; Data: WishPageResponse; Message: string }> {
  return axios.get('/api/shopping/MaterialPubWish/GetPageList', { params });
}

/**
 * 获取单条寄语记录
 * 
 * @param {number} id - 寄语ID
 * @returns {Promise<{ Code: number; Data: WishDetailResponse; Message: string }>} 返回寄语详情
 */
export async function MaterialPubWishGetOneAPI(id: number): Promise<{ Code: number; Data: WishDetailResponse; Message: string }> {
  return axios.get('/api/shopping/MaterialPubWish/GetOne', { params: { id } });
}

/**
 * 保存寄语（新增或编辑）
 * 
 * @param {WishFormData} data - 寄语数据
 * @param {number} data.ID - 寄语ID（新增时为0）
 * @param {number} data.MallID - 商场ID
 * @param {number} data.Type - 类型
 * @param {number} data.LabelBackID - 标签背景ID
 * @param {string} data.Content - 寄语内容
 * @param {number} data.Sort - 排序值
 * @returns {Promise<{ Code: number; Data: any; Message: string }>} 返回操作结果
 */
export async function MaterialPubWishDoEditAPI(data: WishFormData): Promise<{ Code: number; Data: any; Message: string }> {
  return axios.post('/api/shopping/MaterialPubWish/DoEdit', data);
}

/**
 * 删除寄语
 * 
 * @param {number} id - 寄语ID
 * @returns {Promise<{ Code: number; Data: any; Message: string }>} 返回操作结果
 */
export async function MaterialPubWishDoDeleteAPI(id: number): Promise<{ Code: number; Data: any; Message: string }> {
  return axios.post('/api/shopping/MaterialPubWish/DoDelete', { id });
}