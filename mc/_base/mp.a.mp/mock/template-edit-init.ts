import { MockMethod } from 'vite-plugin-mock';

export default [
  // 模板编辑页面初始化接口
  {
    url: '/api-mock/mp/Template/EditInit',
    method: 'get',
    response: ({ query }) => {
      const { id } = query;

      // 如果有id，返回编辑数据
      const mockTemplate = id ? {
        ID: parseInt(id as string),
        TemplateID: 'T001',
        Title: '默认模板',
        TempContent: '<div>原始模板内容</div>',
        Content: '<div>模板内容</div>',
        CreaterID: 1,
        Creater: '管理员',
        CreateTime: '2024-01-01 10:00:00',
        UpdatorID: 1,
        Updator: '管理员',
        UpdateTime: '2024-01-15 15:30:00'
      } : {
        ID: 0,
        TemplateID: '',
        Title: '',
        TempContent: '',
        Content: ''
      };

      return {
        m: 1,
        e: '',
        d: {
          template: mockTemplate
        }
      };
    }
  },
  // 模板保存接口
  {
    url: '/api-mock/mp/Template/TemplateDoEdit',
    method: 'post',
    response: ({ query, body }) => {
      const { model, similarTemplateID } = body;

      // 模拟保存成功
      return {
        m: 1,
        e: '',
        d: {
          success: true,
          templateDict: {
            ID: model.ID || 1,
            TemplateID: model.TemplateID,
            Title: model.Title
          }
        }
      };
    }
  }
] as MockMethod[];