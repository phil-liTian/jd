import { defineStore } from 'pinia';
import { store } from '@s/index';
import { requestGetAllOperator } from '@a/role/tableStructure';

// 操作符数据类型定义
export interface OperatorItem {
  /** 操作符名称 */
  fieldTypeName: string;
  /** 操作符编码 */
  fieldTypeCode: number;
  operators?: {code: string, name: string}[];
}

interface FieldTypeMap {
  options?: Partial<OperatorItem>[],
  value?: string,
  name?: string,
}

interface RoleState {
  // 操作符列表
  operators: OperatorItem[];
  // 操作符加载状态
  isOperatorsLoading: boolean;
  // 操作符错误信息
  operatorsError: string | null;
  fieldTypeMap: Record<string, Partial<OperatorItem>>
}

export const useRoleStore = defineStore('role', {
  state: (): RoleState => ({
    operators: [],
    isOperatorsLoading: false,
    operatorsError: null,
    fieldTypeMap: {},
  }),
  
  getters: {
    /**
     * 获取所有操作符
     */
    getOperators(state): OperatorItem[] {
      return state.operators;
    },
    
    /**
     * 获取操作符加载状态
     */
    getOperatorsLoading(state): boolean {
      return state.isOperatorsLoading;
    },
  },
  
  actions: {
    /**
     * 设置操作符列表
     */
    setOperators(operators: OperatorItem[]) {

      this.fieldTypeMap = operators.reduce((pre, cur) => {
        pre[cur.fieldTypeCode] = {
          value: cur.fieldTypeCode,
          name: cur.fieldTypeName,
          description: cur.fieldTypeName,
          options: cur.operators?.map(item => {
            return {
              ...item,
              value: item.code,
              label: item.name,
              type: ['is null', 'is not null'].includes(item.code) ? 'none' : [3, 4].includes(cur.fieldTypeCode) ? 'date' : [5].includes(cur.fieldTypeCode) ? 'datetime' : ''
            }
          }),
        }

        return pre
      }, {});

      return this.fieldTypeMap as FieldTypeMap
    },
    
    /**
     * 设置操作符加载状态
     */
    setOperatorsLoading(isLoading: boolean) {
      this.isOperatorsLoading = isLoading;
    },
    
    /**
     * 获取所有操作符数据
     */
    async fetchAllOperators() {
      this.setOperatorsLoading(true);
      this.operatorsError = null;
      
      try {
        const response = await requestGetAllOperator();
        // 假设接口返回的数据结构
        if (response && response.data) {
          this.setOperators(response.data);
        } else if (Array.isArray(response)) {
          // 如果直接返回数组
          this.setOperators(response);
        } else {
          console.warn('操作符数据格式异常:', response);
          this.setOperators([]);
        }
        
        return response;
      } catch (error) {
        const errorMessage = error instanceof Error ? error.message : '获取操作符数据失败';
        this.operatorsError = errorMessage;
        console.error('获取操作符数据失败:', error);
        throw error;
      } finally {
        this.setOperatorsLoading(false);
      }
    },
  },
});

// 导出带store的hook函数
export function useRoleStoreWithOut() {
  return useRoleStore(store);
}