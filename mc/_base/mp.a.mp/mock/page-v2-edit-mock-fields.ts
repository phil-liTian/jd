import { MockMethod } from 'vite-plugin-mock';
import {
    mockDraftModel,
    mockNewDataListJson,
    mockTemplateDataJson,
    mockActivityTypeDict,
} from './page-v2-edit-mock-data';

// Mock 接口：返回真实接口中为空需要 mock 的字段
// DraftModel / NewDataListJson / TemplateDataJson / ActivityTypeDict
export default [
    {
        url: '/api-mock/mp/PageV2/PageEditMockFields',
        method: 'get',
        response: () => {
            return {
                m: 1,
                e: '',
                d: {
                    DraftModel: mockDraftModel,
                    NewDataListJson: mockNewDataListJson,
                    TemplateDataJson: mockTemplateDataJson,
                    ActivityTypeDict: mockActivityTypeDict,
                },
            };
        },
    },
] as MockMethod[];
